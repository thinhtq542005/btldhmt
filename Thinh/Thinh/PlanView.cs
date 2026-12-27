// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (mặt bằng tầng 2D vẽ bằng DrawingContext: lưới trục, cột/dầm/sàn đúng kích thước, chọn Window/Crossing, bắt điểm lưới, vẽ dầm), đã sửa/kiểm chứng: logic chọn và biến đổi toạ độ nằm trong Core và có kiểm thử; phần vẽ do sinh viên kiểm bằng mắt khi chạy. 26/12/2026: thay chế độ vẽ dầm bằng bộ công cụ vẽ chung (DrawController), thêm vẽ tường, lỗ sàn, xem trước. 27/12/2026: báo kiểu chọn và điểm bắt cho dải thông tin, chừa chỗ cho tiêu đề.
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using EtabsMini.Core;
using EtabsMini.Core.Drawing;
using EtabsMini.Core.Interaction;

namespace btl_thinh_khuyen_tuyen;

/// <summary>Mặt bằng một tầng (2D) như cửa sổ Plan của ETABS. Mọi phép tính hình học nằm ở Core (PlanMapper, PlanQuery, SelectionBox).</summary>
public sealed class PlanView : FrameworkElement
{
    public StructuralModel Model { get; set; }
    public ViewLimits Limits { get; set; } = new();
    public ISet<StructuralElement> Selected { get; set; } = new HashSet<StructuralElement>();
    public double Level { get; set; }
    public string LevelName { get; set; } = "";
    /// <summary>Máy trạng thái của lệnh vẽ (Core); null hoặc Tool = Select: chế độ chọn.</summary>
    public DrawController Draw { get; set; }
    private bool Drawing => Draw != null && Draw.Tool != DrawTool.Select;
    public PlanMapper Map { get; } = new();

    public event Action<List<StructuralElement>, bool> SelectionMade;      // (các cấu kiện, có cộng thêm vào vùng chọn không)
    public event Action<EditOutcome> DrawDone;                             // một lệnh vẽ vừa đủ điểm (thành công hoặc lỗi)
    public event Action<string> Hover;                                      // chuỗi toạ độ cho thanh trạng thái
    public event Action HoverEnded;                                         // con trỏ rời mặt bằng
    public event Action<bool?> Gesture;                                     // kiểu chọn đang dùng: null = bấm, true = Crossing, false = Window
    /// <summary>Điểm vừa bắt được dưới con trỏ.</summary>
    public SnapResult Snap => _snap;

    private const double SnapPixels = 15, DragPixels = 4, TitleSpace = 40;
    private Point _down, _now, _panFrom; private bool _leftDown, _panning, _hasHover, _userView, _needFit = true;                   // _userView: người dùng đã tự zoom hoặc pan, không tự canh lại nữa
    private SnapResult _snap; private P2 _raw;

    private static readonly Brush Paper = Frozen(new SolidColorBrush(Colors.White));
    private static readonly Brush SlabFill = Frozen(new SolidColorBrush(Color.FromArgb(70, 140, 200, 90)));
    private static readonly Brush BeamFill = Frozen(new SolidColorBrush(Color.FromArgb(190, 239, 138, 60)));
    private static readonly Brush ColFill = Frozen(new SolidColorBrush(Color.FromRgb(96, 120, 134)));
    private static readonly Brush SelFill = Frozen(new SolidColorBrush(Color.FromRgb(255, 200, 40)));
    private static readonly Brush WallFill = Frozen(new SolidColorBrush(Color.FromRgb(188, 108, 96)));
    private static readonly Brush DrawFill = Frozen(new SolidColorBrush(Color.FromArgb(60, 21, 101, 192)));
    private static readonly Pen HolePen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(90, 140, 60)), 1));
    private static readonly Pen Thin = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(70, 70, 70)), 1));
    private static readonly Pen SelPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(210, 90, 0)), 2.2));
    private static readonly Pen GridPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(150, 165, 185)), 1) { DashStyle = DashStyles.DashDot });
    private static readonly Pen SnapPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(220, 30, 30)), 2));
    private static readonly Pen DrawPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(21, 101, 192)), 3));
    private static Brush Frozen(Brush b) { b.Freeze(); return b; }
    private static Pen FrozenPen(Pen p) { p.Freeze(); return p; }

    public PlanView() { Focusable = true; ClipToBounds = true; Cursor = Cursors.Cross; SizeChanged += (_, _) => { if (_needFit || !_userView) FitToModel(); }; }

    public void FitToModel()
    {
        if (Model == null || ActualWidth < 10 || ActualHeight < 10) return;
        var (lo, hi) = Model.FullBounds();
        Map.Fit(lo.X - 2.5, lo.Y - 2.5, hi.X + 2.5, hi.Y + 2.5, ActualWidth, Math.Max(10, ActualHeight - TitleSpace), 10);
        Map.Pan(0, TitleSpace);                                             // chừa chỗ cho hai dòng tiêu đề, không để bóng trục đè lên chữ
        _needFit = _userView = false; InvalidateVisual();
    }

    public void CancelDraw() { Draw?.Cancel(); InvalidateVisual(); }
    /// <summary>Kết thúc đa giác đang vẽ (Enter, bấm đúp, chuột phải).</summary>
    public void FinishDraw() { if (Draw?.Finish(Level) is { } r) DrawDone?.Invoke(r); InvalidateVisual(); }

    private Point S(double x, double y) { var p = Map.ToScreen(x, y); return new Point(p.X, p.Y); }
    private IEnumerable<StructuralElement> Visible() => Model == null ? Enumerable.Empty<StructuralElement>() : PlanQuery.AtLevel(Model, Level).Where(Limits.Allows);

    private FormattedText Text(string s, double size, Brush b, bool bold = false)
        => new(s, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, bold ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal),
               size, b, VisualTreeHelper.GetDpi(this).PixelsPerDip);

    /// <summary>Đa giác có thể kèm lỗ: quy tắc chẵn–lẻ làm phần nằm trong lỗ không được tô.</summary>
    private static StreamGeometry Poly(IList<Point> pts, IEnumerable<IList<Point>> holes = null)
    {
        var g = new StreamGeometry { FillRule = FillRule.EvenOdd };
        using (var c = g.Open())
            foreach (var f in new[] { pts }.Concat(holes ?? Array.Empty<IList<Point>>())) { c.BeginFigure(f[0], true, true); c.PolyLineTo(f.Skip(1).ToList(), true, false); }
        g.Freeze(); return g;
    }
    private List<Point> S(IEnumerable<P2> pts) => pts.Select(p => S(p.X, p.Y)).ToList();

    protected override void OnRender(DrawingContext dc)
    {
        var area = new Rect(0, 0, ActualWidth, ActualHeight);
        dc.DrawRectangle(Paper, null, area);
        if (Model == null) return;
        dc.PushClip(new RectangleGeometry(area));
        var items = Visible().ToList();

        foreach (var s in items.OfType<Slab>())
            dc.DrawGeometry(Selected.Contains(s) ? new SolidColorBrush(Color.FromArgb(130, 255, 200, 40)) : SlabFill, Selected.Contains(s) ? SelPen : HolePen,
                            Poly(S(s.Boundary), s.Openings.Select(o => (IList<Point>)S(o))));

        var g = Model.Grid;
        double x0 = g.X.Min() - 1.5, x1 = g.X.Max() + 1.5, y0 = g.Y.Min() - 1.5, y1 = g.Y.Max() + 1.5;
        foreach (double x in g.X) dc.DrawLine(GridPen, S(x, y0), S(x, y1));
        foreach (double y in g.Y) dc.DrawLine(GridPen, S(x0, y), S(x1, y));

        foreach (var b in items.OfType<Beam>())
        {
            double ax = b.I.Position.X, ay = b.I.Position.Y, bx = b.J.Position.X, by = b.J.Position.Y;
            double len = Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)); if (len < 1e-9) continue;
            double hw = ElementInfo.BeamPlanWidth(b) / 2, nx = -(by - ay) / len * hw, ny = (bx - ax) / len * hw;
            bool sel = Selected.Contains(b);
            dc.DrawGeometry(sel ? SelFill : BeamFill, sel ? SelPen : Thin,
                            Poly(new[] { S(ax + nx, ay + ny), S(bx + nx, by + ny), S(bx - nx, by - ny), S(ax - nx, ay - ny) }));
        }
        foreach (var w in items.OfType<Wall>())
        {
            bool sel = Selected.Contains(w);
            dc.DrawGeometry(sel ? SelFill : WallFill, sel ? SelPen : Thin, Poly(S(w.PlanOutline(w.Thickness))));
        }
        foreach (var c in items.OfType<Column>())
        {
            var (sx, sy) = ElementInfo.ColumnPlanSize(c); double cx = c.J.Position.X, cy = c.J.Position.Y;
            Point p1 = S(cx - sx / 2, cy + sy / 2), p2 = S(cx + sx / 2, cy - sy / 2);
            bool sel = Selected.Contains(c);
            dc.DrawRectangle(sel ? SelFill : ColFill, sel ? SelPen : Thin, new Rect(p1, p2));
        }

        // Bóng trục: số ở đầu trên các trục đứng, chữ ở đầu trái các trục ngang
        for (int i = 0; i < g.X.Count; i++) Bubble(dc, S(g.X[i], y1), GridSystem.XLabel(i));
        for (int j = 0; j < g.Y.Count; j++) Bubble(dc, S(x0, g.Y[j]), GridSystem.YLabel(j));

        dc.DrawText(Text($"Mặt bằng {LevelName}  (cao độ +{Level.ToString("0.00", CultureInfo.InvariantCulture)} m)", 14, Brushes.DimGray, true), new Point(8, 6));
        dc.DrawText(Text(Drawing ? "ĐANG VẼ · Esc: hủy hình đang vẽ, Esc lần nữa: về chế độ chọn" : "Kéo khung để chọn · Ctrl: cộng dồn · lăn chuột: zoom · chuột giữa: pan", 11, Brushes.Gray), new Point(8, 26));

        if (_leftDown && !Drawing && (_now - _down).Length >= DragPixels)
        {
            bool window = _now.X >= _down.X;
            var pen = new Pen(window ? Brushes.RoyalBlue : Brushes.SeaGreen, 1.5) { DashStyle = window ? DashStyles.Solid : DashStyles.Dash };
            var fill = new SolidColorBrush(window ? Color.FromArgb(40, 65, 105, 225) : Color.FromArgb(40, 46, 139, 87));
            dc.DrawRectangle(fill, pen, new Rect(_down, _now));
        }
        if (Drawing) DrawPreview(dc);
        if (_hasHover) DrawSnap(dc);
        dc.Pop();
    }

    private void Bubble(DrawingContext dc, Point c, string label)
    {
        dc.DrawEllipse(Brushes.White, new Pen(Brushes.SlateGray, 1.3), c, 11, 11);
        var t = Text(label, 12, Brushes.Black, true);
        dc.DrawText(t, new Point(c.X - t.Width / 2, c.Y - t.Height / 2));
    }

    /// <summary>Hình xem trước của lệnh đang vẽ: đoạn trục hoặc ô lưới dưới con trỏ, đường/đa giác nối các điểm đã bấm với con trỏ, kèm kích thước.</summary>
    private void DrawPreview(DrawingContext dc)
    {
        if (_hasHover && Draw.Tool == DrawTool.WallOnGrid && PlanSnap.GridSegment(Model.Grid, _raw.X, _raw.Y, SnapPixels / Map.Scale, out P2 ga, out P2 gb))
            dc.DrawLine(new Pen(DrawPen.Brush, 6), S(ga.X, ga.Y), S(gb.X, gb.Y));
        if (_hasHover && Draw.Tool == DrawTool.SlabBay && PlanSnap.GridBay(Model.Grid, _raw.X, _raw.Y, out P2[] bay))
            dc.DrawGeometry(DrawFill, DrawPen, Poly(S(bay)));
        if (!Draw.Started) return;
        var cur = _hasHover ? new P2(_snap.X, _snap.Y) : Draw.Points[^1];
        var (pts, closed) = Draw.Preview(cur);
        var scr = S(pts);
        if (closed) dc.DrawGeometry(DrawFill, DrawPen, Poly(scr));
        else for (int k = 0; k + 1 < scr.Count; k++) dc.DrawLine(DrawPen, scr[k], scr[k + 1]);
        foreach (P2 p in Draw.Points) dc.DrawEllipse(Brushes.White, DrawPen, S(p.X, p.Y), 4, 4);

        P2 last = Draw.Points[^1]; double dx = cur.X - last.X, dy = cur.Y - last.Y;
        string size = Draw.Tool is DrawTool.SlabRect or DrawTool.OpeningRect
            ? FormattableString.Invariant($"{Math.Abs(dx):0.00} × {Math.Abs(dy):0.00} m")
            : FormattableString.Invariant($"L = {Math.Sqrt(dx * dx + dy * dy):0.00} m   góc {Math.Atan2(dy, dx) * 180 / Math.PI:0.#}°");
        Point at = S(cur.X, cur.Y); var t = Text(size, 12, Brushes.White, true);
        var box = new Rect(Math.Min(at.X + 11, Math.Max(0, ActualWidth - t.Width - 10)), Math.Min(at.Y + 10, Math.Max(0, ActualHeight - t.Height - 6)), t.Width + 8, t.Height + 4);
        dc.DrawRectangle(DrawPen.Brush, null, box); dc.DrawText(t, new Point(box.X + 4, box.Y + 2));
    }

    private void DrawSnap(DrawingContext dc)
    {
        Point p = S(_snap.X, _snap.Y);
        if (_snap.Kind == SnapKind.GridPoint)
        {
            dc.DrawEllipse(null, SnapPen, p, 7, 7);
            dc.DrawLine(SnapPen, new Point(p.X - 11, p.Y), new Point(p.X + 11, p.Y));
            dc.DrawLine(SnapPen, new Point(p.X, p.Y - 11), new Point(p.X, p.Y + 11));
        }
        else if (_snap.Kind == SnapKind.ElementPoint) dc.DrawRectangle(null, SnapPen, new Rect(p.X - 6, p.Y - 6, 12, 12));
        else if (_snap.Kind == SnapKind.GridLine) { dc.DrawLine(SnapPen, new Point(p.X - 6, p.Y - 6), new Point(p.X + 6, p.Y + 6)); dc.DrawLine(SnapPen, new Point(p.X - 6, p.Y + 6), new Point(p.X + 6, p.Y - 6)); }
        bool snapped = _snap.Kind != SnapKind.None;
        string label = FormattableString.Invariant($"({_snap.X:0.00}; {_snap.Y:0.00})") + (snapped ? "  ● " + _snap.Label : "");
        var t = Text(label, 12, snapped ? Brushes.Firebrick : Brushes.DimGray, snapped);
        var at = new Point(Math.Min(p.X + 14, Math.Max(0, ActualWidth - t.Width - 6)), Math.Max(p.Y - 22, 2));
        dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(215, 255, 255, 255)), null, new Rect(at.X - 3, at.Y - 1, t.Width + 6, t.Height + 2));
        dc.DrawText(t, at);
    }

    // ---------------- chuột ----------------
    private void UpdateHover(Point pos)
    {
        var (wx, wy) = Map.ToWorld(pos.X, pos.Y); _raw = new P2(wx, wy);
        _snap = PlanSnap.Find(Model.Grid, SnapPoints(), wx, wy, SnapPixels / Map.Scale); _hasHover = true;
        Hover?.Invoke(FormattableString.Invariant($"x = {_snap.X:0.00} m   y = {_snap.Y:0.00} m   z = {Level:0.00} m") + (_snap.Kind != SnapKind.None ? $"   (bắt {_snap.Label})" : ""));
    }

    /// <summary>Các điểm có thể bắt: đầu cấu kiện, góc sàn, góc lỗ ở tầng đang xem và các điểm đã bấm của hình đang vẽ.</summary>
    private IEnumerable<P2> SnapPoints()
    {
        foreach (var e in Visible())
        {
            foreach (Vec3 v in ElementInfo.Shape(e).Points) yield return new P2(v.X, v.Y);
            if (e is Slab s) foreach (var o in s.Openings) foreach (P2 q in o) yield return q;
        }
        if (Draw != null) foreach (P2 q in Draw.Points) yield return q;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (Model == null) return;
        Point pos = e.GetPosition(this); _now = pos;
        if (_panning) { _userView = true; Map.Pan(pos.X - _panFrom.X, pos.Y - _panFrom.Y); _panFrom = pos; }
        if (_leftDown && !Drawing && (pos - _down).Length >= DragPixels) Gesture?.Invoke(pos.X < _down.X);
        UpdateHover(pos); InvalidateVisual();
    }

    protected override void OnMouseLeave(MouseEventArgs e) { _hasHover = false; HoverEnded?.Invoke(); InvalidateVisual(); }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        if (Model == null) return;
        Focus(); Point pos = e.GetPosition(this);
        if (e.ChangedButton == MouseButton.Middle) { _panning = true; _panFrom = pos; CaptureMouse(); return; }
        if (e.ChangedButton == MouseButton.Right) { if (Draw is { IsPolygon: true }) FinishDraw(); else CancelDraw(); return; }
        if (e.ChangedButton != MouseButton.Left) return;
        UpdateHover(pos);
        if (Drawing)
        {
            if (e.ClickCount == 2 && Draw.IsPolygon) { FinishDraw(); return; }                    // bấm đúp: lần bấm đầu đã thêm điểm cuối
            if (Draw.Click(_raw, new P2(_snap.X, _snap.Y), SnapPixels / Map.Scale, Level) is { } r) DrawDone?.Invoke(r);
            InvalidateVisual(); return;
        }
        _leftDown = true; _down = _now = pos; CaptureMouse();
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        if (Model == null) return;
        if (e.ChangedButton == MouseButton.Middle) { _panning = false; ReleaseMouseCapture(); return; }
        if (e.ChangedButton != MouseButton.Left || !_leftDown) return;
        _leftDown = false; ReleaseMouseCapture();
        Point pos = e.GetPosition(this);
        bool additive = (Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) != 0;
        var items = Visible().ToList();
        if ((pos - _down).Length < DragPixels)
        {
            var (wx, wy) = Map.ToWorld(pos.X, pos.Y);
            StructuralElement hit = PlanQuery.Pick(items, wx, wy, 4 / Map.Scale);
            Gesture?.Invoke(null);
            SelectionMade?.Invoke(hit == null ? new List<StructuralElement>() : new List<StructuralElement> { hit }, additive);
        }
        else
        {
            var (ax, ay) = Map.ToWorld(_down.X, _down.Y); var (bx, by) = Map.ToWorld(pos.X, pos.Y);
            bool crossing = pos.X < _down.X;                                  // phải → trái = Crossing
            SelectionMade?.Invoke(SelectionBox.SelectPlan(items, ax, ay, bx, by, crossing), additive);
        }
        InvalidateVisual();
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        Point pos = e.GetPosition(this);
        _userView = true; Map.ZoomAt(pos.X, pos.Y, e.Delta > 0 ? 1.15 : 1 / 1.15);
        UpdateHover(pos); InvalidateVisual();
    }
}
