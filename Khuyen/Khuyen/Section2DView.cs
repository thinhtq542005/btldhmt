// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề F: FrameworkElement vẽ Canvas 2D cho Mặt cắt cao độ bất kỳ z_cut với nét cắt đậm + Hatch + nét thấy mảnh và Mặt đứng Elevation chiếu song song), đã biên dịch & kiểm chứng.
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Khuyen.Core;
using Khuyen.Core.Interaction;
using Khuyen.Core.Section2D;

namespace Khuyen;

/// <summary>
/// Khung nhìn bản vẽ 2D chuyên sâu cho Chủ đề F:
/// - Chế độ CutPlan: vẽ mặt cắt ngang tại z_cut (lưới trục, nét thấy mảnh phía dưới, nét cắt đậm + Hatch 45°, nhãn tiết diện).
/// - Chế độ Elevation: vẽ mặt đứng chiếu song song theo trục lưới (cột, dầm, tường, cao độ tầng, nhãn).
/// </summary>
public sealed class Section2DView : FrameworkElement
{
    public bool IsElevationMode { get; set; }
    public bool ShowOverhead { get; set; }
    public bool ShowLabels { get; set; } = true;
    public StructuralModel Model { get; set; }
    public SectionDrawing2D SectionData { get; set; }
    public ElevationDrawing2D ElevationData { get; set; }
    public ISet<StructuralElement> Selected { get; set; } = new HashSet<StructuralElement>();
    public PlanMapper Map { get; } = new();

    public event Action<StructuralElement> ElementClicked;

    private const double TitleSpace = 40;                 // chừa chỗ cho tiêu đề ở đầu tờ bản vẽ
    private bool _panning, _needFit = true;
    private Point _panFrom;

    private static readonly Brush Paper = Frozen(new SolidColorBrush(Colors.White));
    private static readonly Brush CutMaskFill = Frozen(new SolidColorBrush(Color.FromArgb(235, 255, 255, 255)));
    private static readonly Brush CutColTint = Frozen(new SolidColorBrush(Color.FromArgb(35, 25, 65, 120)));
    private static readonly Brush CutWallTint = Frozen(new SolidColorBrush(Color.FromArgb(40, 170, 50, 40)));
    private static readonly Brush CutSlabTint = Frozen(new SolidColorBrush(Color.FromArgb(30, 60, 140, 50)));
    private static readonly Brush SelFill = Frozen(new SolidColorBrush(Color.FromArgb(140, 255, 195, 30)));
    private static readonly Brush BelowFill = Frozen(new SolidColorBrush(Color.FromArgb(40, 190, 200, 212)));
    private static readonly Brush ElevColFill = Frozen(new SolidColorBrush(Color.FromRgb(120, 144, 156)));
    private static readonly Brush ElevBeamFill = Frozen(new SolidColorBrush(Color.FromRgb(239, 138, 60)));
    private static readonly Brush ElevWallFill = Frozen(new SolidColorBrush(Color.FromRgb(188, 108, 96)));

    private static readonly Pen GridPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(155, 170, 190)), 1.0) { DashStyle = DashStyles.DashDot });
    private static readonly Pen VisiblePen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(110, 122, 138)), 1.0));
    private static readonly Pen OverheadPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(130, 140, 155)), 1.0) { DashStyle = DashStyles.Dash });
    private static readonly Pen HatchPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(80, 95, 115)), 0.9));
    private static readonly Pen CutPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(15, 32, 68)), 2.4));
    private static readonly Pen CutWallPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(140, 28, 22)), 2.4));
    private static readonly Pen SelPen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(220, 95, 0)), 2.8));
    private static readonly Pen ElevEdgePen = FrozenPen(new Pen(new SolidColorBrush(Color.FromRgb(35, 45, 60)), 1.5));

    private static Brush Frozen(Brush b) { b.Freeze(); return b; }
    private static Pen FrozenPen(Pen p) { p.Freeze(); return p; }

    public Section2DView()
    {
        Focusable = true; ClipToBounds = true; Cursor = Cursors.Cross;
        SizeChanged += (_, _) => { if (_needFit) FitToContent(); };
    }

    public void FitToContent()
    {
        if (ActualWidth < 10 || ActualHeight < 10) return;
        if (IsElevationMode && ElevationData != null)
        {
            double u0 = ElevationData.CrossCoords.Length > 0 ? ElevationData.CrossCoords.Min() : 0;
            double u1 = ElevationData.CrossCoords.Length > 0 ? ElevationData.CrossCoords.Max() : 18;
            double z1 = ElevationData.Stories.Length > 0 ? ElevationData.Stories.Max(s => s.Elevation) : 10.8;
            Map.Fit(u0 - 5.0, -1.2, u1 + 2.5, z1 + 1.8, ActualWidth, Math.Max(10, ActualHeight - TitleSpace), 12);
        }
        else if (Model != null)
        {
            var (lo, hi) = Model.FullBounds();
            Map.Fit(lo.X - 2.5, lo.Y - 2.5, hi.X + 2.5, hi.Y + 2.5, ActualWidth, Math.Max(10, ActualHeight - TitleSpace), 12);
        }
        Map.Pan(0, TitleSpace);
        _needFit = false;
        InvalidateVisual();
    }

    private Point S(double x, double y) { var p = Map.ToScreen(x, y); return new Point(p.X, p.Y); }

    private FormattedText Text(string s, double size, Brush b, bool bold = false)
        => new(s, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, bold ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal),
            size, b, VisualTreeHelper.GetDpi(this).PixelsPerDip);

    private static StreamGeometry MakePoly(IEnumerable<IReadOnlyList<Point>> loops)
    {
        var g = new StreamGeometry { FillRule = FillRule.EvenOdd };
        using (var ctx = g.Open())
        {
            foreach (var pts in loops)
            {
                if (pts.Count < 3) continue;
                ctx.BeginFigure(pts[0], true, true);
                ctx.PolyLineTo(pts.Skip(1).ToList(), true, false);
            }
        }
        g.Freeze();
        return g;
    }

    private void DrawBubble(DrawingContext dc, Point c, string label)
    {
        dc.DrawEllipse(Brushes.White, new Pen(Brushes.SlateGray, 1.3), c, 11, 11);
        var t = Text(label, 11, Brushes.Black, true);
        dc.DrawText(t, new Point(c.X - t.Width / 2, c.Y - t.Height / 2));
    }

    protected override void OnRender(DrawingContext dc)
    {
        var area = new Rect(0, 0, ActualWidth, ActualHeight);
        dc.DrawRectangle(Paper, null, area);
        dc.PushClip(new RectangleGeometry(area));
        if (IsElevationMode) RenderElevation(dc);
        else RenderSectionPlan(dc);
        dc.Pop();
    }

    private void RenderSectionPlan(DrawingContext dc)
    {
        if (Model == null || SectionData == null) return;
        var g = Model.Grid;
        double x0 = (g.X.Count > 0 ? g.X.Min() : SectionData.MinX) - 1.5;
        double x1 = (g.X.Count > 0 ? g.X.Max() : SectionData.MaxX) + 1.5;
        double y0 = (g.Y.Count > 0 ? g.Y.Min() : SectionData.MinY) - 1.5;
        double y1 = (g.Y.Count > 0 ? g.Y.Max() : SectionData.MaxY) + 1.5;

        // 1. Lưới trục
        foreach (double x in g.X) dc.DrawLine(GridPen, S(x, y0), S(x, y1));
        foreach (double y in g.Y) dc.DrawLine(GridPen, S(x0, y), S(x1, y));

        // 2. Nét thấy mảnh phía dưới mặt phẳng cắt (vẽ trước theo thứ tự độ sâu Z)
        foreach (ProjectedElement2D item in SectionData.VisibleBelow)
        {
            var scrLoops = item.Outlines.Select(o => (IReadOnlyList<Point>)o.Select(p => S(p.X, p.Y)).ToList()).ToList();
            bool sel = Selected.Contains(item.Element);
            dc.DrawGeometry(sel ? SelFill : BelowFill, sel ? SelPen : VisiblePen, MakePoly(scrLoops));
        }

        // 3. Nét đứt phía trên mặt phẳng cắt (nếu bật Overhead)
        if (ShowOverhead)
        {
            foreach (ProjectedElement2D item in SectionData.OverheadItems)
            {
                var scrLoops = item.Outlines.Select(o => (IReadOnlyList<Point>)o.Select(p => S(p.X, p.Y)).ToList()).ToList();
                dc.DrawGeometry(null, OverheadPen, MakePoly(scrLoops));
            }
        }

        // 4. Nét cắt đậm + vùng nền che nét thấy + ký hiệu vật liệu Hatch 45°
        foreach (CutElement2D item in SectionData.CutItems)
        {
            var scrLoops = item.Loops.Select(l => (IReadOnlyList<Point>)l.Points.Select(p => S(p.X, p.Y)).ToList()).ToList();
            StreamGeometry geo = MakePoly(scrLoops);
            bool sel = Selected.Contains(item.Element);

            // Che nét thấy phía dưới bằng nền trắng đục trước khi vẽ màu phủ và Hatch
            dc.DrawGeometry(CutMaskFill, null, geo);
            Brush tint = sel ? SelFill : item.Element switch
            {
                Wall => CutWallTint,
                Slab => CutSlabTint,
                _ => CutColTint
            };
            dc.DrawGeometry(tint, null, geo);

            foreach (Segment2D seg in item.HatchLines)
                dc.DrawLine(HatchPen, S(seg.A.X, seg.A.Y), S(seg.B.X, seg.B.Y));

            Pen border = sel ? SelPen : (item.Element is Wall ? CutWallPen : CutPen);
            dc.DrawGeometry(null, border, geo);
        }

        // 5. Nhãn tiết diện tự cập nhật (Chủ đề F)
        if (ShowLabels && Map.Scale > 10)
        {
            foreach (CutElement2D item in SectionData.CutItems)
            {
                Point p = S(item.LabelPos.X, item.LabelPos.Y);
                var t = Text(item.Label, 10, Brushes.MidnightBlue, true);
                double x = p.X + 6 + t.Width > ActualWidth - 4 ? p.X - 6 - t.Width : p.X + 6;     // sát mép phải: đặt nhãn sang trái
                dc.DrawText(t, new Point(x, p.Y - 14));
            }
        }

        // 6. Bóng lưới trục
        for (int i = 0; i < g.X.Count; i++) DrawBubble(dc, S(g.X[i], y1), GridSystem.XLabel(i));
        for (int j = 0; j < g.Y.Count; j++) DrawBubble(dc, S(x0, g.Y[j]), GridSystem.YLabel(j));

        string header = FormattableString.Invariant($"Mặt cắt hình học tại z = +{SectionData.CutZ:0.00} m  (nhìn xuống {SectionData.ViewDepth:0.0} m)");
        dc.DrawText(Text(header, 13, Brushes.MidnightBlue, true), new Point(8, 6));
        string sub = $"Nét cắt đậm + Hatch: {SectionData.CutItems.Count} cấu kiện ({SectionData.TotalHatchLines} nét hatch) · Nét thấy mảnh phía dưới: {SectionData.VisibleBelow.Count}";
        dc.DrawText(Text(sub, 11, Brushes.DimGray), new Point(8, 25));
    }

    private void RenderElevation(DrawingContext dc)
    {
        if (ElevationData == null) return;
        double uMin = (ElevationData.CrossCoords.Length > 0 ? ElevationData.CrossCoords.Min() : 0) - 1.5;
        double uMax = (ElevationData.CrossCoords.Length > 0 ? ElevationData.CrossCoords.Max() : 18) + 1.5;
        double zMax = (ElevationData.Stories.Length > 0 ? ElevationData.Stories.Max(s => s.Elevation) : 10.8) + 1.0;

        for (int i = 0; i < ElevationData.CrossCoords.Length; i++)
        {
            double u = ElevationData.CrossCoords[i];
            dc.DrawLine(GridPen, S(u, -0.4), S(u, zMax));
            DrawBubble(dc, S(u, zMax), ElevationData.CrossLabels[i]);
        }

        // Tên tầng nằm ngoài đường trục, canh phải, không chạm bóng trục
        void LevelLabel(string s, double z, Brush b, bool bold)
        {
            var t = Text(s, 11, b, bold); Point p = S(uMin, z);
            dc.DrawText(t, new Point(p.X - t.Width - 5, p.Y - t.Height / 2));
        }
        dc.DrawLine(GridPen, S(uMin, 0), S(uMax, 0));
        LevelLabel("Base (+0.00)", 0, Brushes.DimGray, false);
        foreach (Story st in ElevationData.Stories)
        {
            dc.DrawLine(GridPen, S(uMin, st.Elevation), S(uMax, st.Elevation));
            LevelLabel(FormattableString.Invariant($"{st.Name} (+{st.Elevation:0.00})"), st.Elevation, Brushes.MidnightBlue, true);
        }

        foreach (ElevationItem2D it in ElevationData.Items)
        {
            Point p1 = S(it.U0, it.Z1), p2 = S(it.U1, it.Z0);
            bool sel = Selected.Contains(it.Element);
            Brush fill = sel ? SelFill : it.Element switch { Column => ElevColFill, Wall => ElevWallFill, _ => ElevBeamFill };
            dc.DrawRectangle(fill, sel ? SelPen : ElevEdgePen, new Rect(p1, p2));
            if (ShowLabels && Map.Scale > 12)
            {
                var t = Text(it.Label, 9.5, Brushes.Black);
                double x = it.Element is not Column ? (p1.X + p2.X - t.Width) / 2                 // cột mảnh hơn chữ: đặt nhãn cạnh cột
                    : p2.X + 5 + t.Width > ActualWidth - 4 ? p1.X - 5 - t.Width : p2.X + 5;
                dc.DrawText(t, new Point(x, (p1.Y + p2.Y - t.Height) / 2));
            }
        }

        dc.DrawText(Text($"Mặt đứng (Elevation) — {ElevationData.AxisLabel}  ({ElevationData.Items.Count} cấu kiện)", 13, Brushes.MidnightBlue, true), new Point(8, 6));
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        Focus();
        Point pos = e.GetPosition(this);
        if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
        {
            _panning = true; _panFrom = pos; CaptureMouse(); return;
        }
        if (e.ChangedButton == MouseButton.Left && !IsElevationMode && SectionData != null)
        {
            var (wx, wy) = Map.ToWorld(pos.X, pos.Y);
            foreach (CutElement2D c in SectionData.CutItems)
            {
                if (c.Loops.Any(l => PointInLoop(wx, wy, l.Points)))
                {
                    ElementClicked?.Invoke(c.Element);
                    return;
                }
            }
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (!_panning) return;
        Point pos = e.GetPosition(this);
        Map.Pan(pos.X - _panFrom.X, pos.Y - _panFrom.Y);
        _panFrom = pos;
        InvalidateVisual();
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        if (_panning) { _panning = false; ReleaseMouseCapture(); }
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        Point pos = e.GetPosition(this);
        Map.ZoomAt(pos.X, pos.Y, e.Delta > 0 ? 1.15 : 1 / 1.15);
        InvalidateVisual();
    }

    private static bool PointInLoop(double x, double y, IReadOnlyList<P2> pts)
    {
        bool inside = false;
        for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
        {
            if (((pts[i].Y > y) != (pts[j].Y > y)) &&
                (x < (pts[j].X - pts[i].X) * (y - pts[i].Y) / (pts[j].Y - pts[i].Y) + pts[i].X))
                inside = !inside;
        }
        return inside;
    }
}
