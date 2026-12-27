// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (chọn, xóa/hoàn tác, vẽ dầm, đổi tiết diện hàng loạt, Set Limits, bảng thuộc tính), đã sửa/kiểm chứng: lệnh và logic chọn nằm ở Core có kiểm thử; phần giao diện biên dịch thử, chạy thật do sinh viên kiểm. 26/12/2026: chuyển phần vẽ sang MainWindow.Draw.cs; thêm đổi chiều dày, lấp lỗ, sao chép, di chuyển.
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using EtabsMini.Core;
using EtabsMini.Core.Drawing;

namespace btl_thinh_khuyen_tuyen;

public partial class MainWindow
{
    private static bool TryNum(string s, out double v)
        => double.TryParse((s ?? "").Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !double.IsNaN(v) && !double.IsInfinity(v);

    // ---------------- chọn ----------------
    private void ApplySelection(IEnumerable<StructuralElement> items, bool additive)
    {
        var list = items.ToList();
        if (!additive) { _selected.Clear(); foreach (var e in list) _selected.Add(e); }
        else if (list.Count == 1) { if (!_selected.Remove(list[0])) _selected.Add(list[0]); }       // Ctrl + bấm: bật/tắt
        else foreach (var e in list) _selected.Add(e);                                               // Ctrl + khung: cộng dồn
        SyncSectionBoxes();
        ScheduleRefresh();
    }

    private void OnPlanSelect(List<StructuralElement> items, bool additive) => ApplySelection(items, additive);
    private void ClearSelection() { _selected.Clear(); ScheduleRefresh(); }
    private void SelectAll() { ApplySelection(_model.Elements.Where(_limits.Allows), false); SetStatus($"Đã chọn {_selected.Count} cấu kiện."); }

    private Vec3? SelectionCenter()
    {
        var pts = _selected.SelectMany(e => ElementInfo.Shape(e).Points).ToList();
        if (pts.Count == 0) return null;
        return new Vec3(pts.Average(p => p.X), pts.Average(p => p.Y), pts.Average(p => p.Z));
    }

    // ---------------- lệnh sửa mô hình (đều qua Command + UndoStack) ----------------
    private void DoUndo() { if (_undo.CanUndo) { _undo.Undo(); SetStatus("Đã hoàn tác."); } else SetStatus("Không còn gì để hoàn tác."); }
    private void DoRedo() { if (_undo.CanRedo) { _undo.Redo(); SetStatus("Đã làm lại."); } else SetStatus("Không còn gì để làm lại."); }

    private void DeleteSelected()
    {
        var targets = _selected.ToList();
        if (targets.Count == 0) { SetStatus("Chưa chọn cấu kiện để xóa."); return; }
        _undo.Do(new BatchCommand(targets.Select(t => (IUndoableCommand)new RemoveElementCommand(_model, t))));
        _selected.Clear();
        SetStatus($"Đã xóa {targets.Count} cấu kiện (Ctrl+Z để hoàn tác).");
    }

    /// <summary>Thực hiện một thao tác dựng hình qua UndoStack rồi chọn các cấu kiện vừa tạo/sửa; lỗi thì chỉ báo.</summary>
    private bool Commit(EditOutcome r)
    {
        if (!r.Ok) { SetStatus(r.Message, true); return false; }
        _undo.Do(r.Command);
        _selected.Clear(); foreach (var e in r.Affected) _selected.Add(e);
        SyncSectionBoxes();
        SetStatus(r.Message + (_limits.Enabled && !r.Affected.All(_limits.Allows) ? " Có cấu kiện đang bị ẩn bởi Set Limits." : ""));
        return true;
    }

    // ---------------- sao chép, di chuyển ----------------
    private bool ReadOffset(out double dx, out double dy)
    {
        dy = 0;
        if (TryNum(_tbDx.Text, out dx) && TryNum(_tbDy.Text, out dy) && Math.Abs(dx) <= 1000 && Math.Abs(dy) <= 1000) return true;
        SetStatus("dx, dy phải là số trong khoảng ±1000 (m).", true); return false;
    }

    private void OnMove(object sender, RoutedEventArgs e) { if (ReadOffset(out double dx, out double dy)) Commit(EditTools.Move(_model, _selected.ToList(), dx, dy)); }

    private void OnCopy(object sender, RoutedEventArgs e)
    {
        if (!ReadOffset(out double dx, out double dy)) return;
        if (!int.TryParse(_tbCount.Text.Trim(), out int n)) { SetStatus("Số bản sao phải là số nguyên.", true); return; }
        Commit(EditTools.Copy(_model, _selected.ToList(), dx, dy, n));
    }

    private void OnCopyToAllStories(object sender, RoutedEventArgs e) => Commit(EditTools.CopyToStories(_model, _selected.ToList(), _model.Stories));

    // ---------------- chiều dày, lỗ sàn ----------------
    private void OnApplyThickness(object sender, RoutedEventArgs e)
    {
        var targets = _selected.Where(x => x is Slab or Wall).ToList();
        if (targets.Count == 0) { SetStatus("Chưa chọn sàn hoặc tường nào.", true); return; }
        if (!TryNum(_tbT.Text, out double t) || t < 50 || t > 2000) { SetStatus("Chiều dày phải là số trong khoảng 50 … 2000 (mm).", true); return; }
        _undo.Do(new BatchCommand(targets.Select(x => (IUndoableCommand)new ChangeThicknessCommand(_model, x, t / 1000))));
        SetStatus(FormattableString.Invariant($"Đã đổi chiều dày {targets.Count} cấu kiện thành {t:0.#} mm."));
    }

    private void OnFillHoles(object sender, RoutedEventArgs e)
    {
        var targets = _selected.OfType<Slab>().Where(s => s.Openings.Count > 0).ToList();
        if (targets.Count == 0) { SetStatus("Sàn đang chọn không có lỗ.", true); return; }
        _undo.Do(new BatchCommand(targets.Select(s => (IUndoableCommand)new ChangeOpeningsCommand(_model, s, Array.Empty<P2[]>()))));
        SetStatus($"Đã lấp hết lỗ của {targets.Count} tấm sàn.");
    }

    private void OnLevelChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_plan == null || _cbLevel.SelectedIndex < 0) return;
        Story s = _model.Stories[_cbLevel.SelectedIndex];
        _plan.Level = s.Elevation; _plan.LevelName = s.Name; _plan.CancelDraw();
        _plan.InvalidateVisual();
    }

    // ---------------- đổi tiết diện hàng loạt ----------------
    private void SyncSectionBoxes()
    {
        if (_tbT != null && _selected.FirstOrDefault(x => x is Slab or Wall) is { } shell)
            _tbT.Text = ((shell is Slab sl ? sl.Thickness : ((Wall)shell).Thickness) * 1000).ToString("0.#", CultureInfo.InvariantCulture);
        var first = _selected.Select(ElementInfo.SectionOf).FirstOrDefault(s => s != null);
        if (first == null || _tbB == null) return;
        var o = first.Outline();
        _tbB.Text = ((o.Max(p => p.X) - o.Min(p => p.X)) * 1000).ToString("0.#", CultureInfo.InvariantCulture);
        _tbH.Text = ((o.Max(p => p.Y) - o.Min(p => p.Y)) * 1000).ToString("0.#", CultureInfo.InvariantCulture);
    }

    private void OnApplySection(object sender, RoutedEventArgs e)
    {
        var targets = _selected.Where(x => x is Column or Beam).ToList();
        if (targets.Count == 0) { SetStatus("Chưa chọn cột hoặc dầm nào.", true); return; }
        if (!TryNum(_tbB.Text, out double b) || !TryNum(_tbH.Text, out double h) || b < 50 || h < 50 || b > 3000 || h > 3000)
        {
            SetStatus("B và H phải là số trong khoảng 50 … 3000 (mm).", true);
            MessageBox.Show("B và H phải là số trong khoảng 50 … 3000 (đơn vị mm).", "Tiết diện không hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var sec = new RectSection(b / 1000, h / 1000);
        _undo.Do(new BatchCommand(targets.Select(t => (IUndoableCommand)new ChangeSectionCommand(_model, t, sec))));
        SetStatus($"Đã đổi {targets.Count} cấu kiện sang tiết diện {sec.Name} mm (một bước Undo).");
    }

    // ---------------- giới hạn hiển thị ----------------
    private void OnApplyLimits(object sender, RoutedEventArgs e)
    {
        var v = new double[6];
        for (int i = 0; i < 6; i++)
            if (!TryNum(_tbLim[i].Text, out v[i])) { SetStatus("Giới hạn phải là số (m). Ô trống hoặc sai định dạng.", true); return; }
        _limits.SetBox(v[0], v[1], v[2], v[3], v[4], v[5]);
        _limits.Enabled = _chkLimits.IsChecked == true;
        FillLimitBoxes();
        ScheduleRefresh();
        SetStatus(_limits.Enabled ? $"Set Limits: hiện {_model.Elements.Count(_limits.Allows)}/{_model.Elements.Count} cấu kiện nằm trọn trong hộp." : "Giới hạn đang tắt: tích \"Bật giới hạn hiển thị\" để áp dụng.");
    }

    private void OnResetLimits(object sender, RoutedEventArgs e)
    {
        _limits.Enabled = false; _limits.ResetTo(_model); _chkLimits.IsChecked = false;
        FillLimitBoxes(); ScheduleRefresh(); SetStatus("Đã đặt lại giới hạn: hiện tất cả cấu kiện.");
    }

    private void OnStoryLimit(int i)
    {
        if (i < 0 || i >= _model.Stories.Count) return;
        var (lo, hi) = _model.FullBounds();
        double z1 = _model.Stories[i].Elevation, z0 = i == 0 ? 0 : _model.Stories[i - 1].Elevation;
        _limits.SetBox(lo.X, hi.X, lo.Y, hi.Y, z0, z1);
        _limits.Enabled = true; _chkLimits.IsChecked = true;
        FillLimitBoxes(); ScheduleRefresh();
        SetStatus($"Set Limits: chỉ tầng {_model.Stories[i].Name} (z từ {z0:0.##} đến {z1:0.##} m), hiện {_model.Elements.Count(_limits.Allows)} cấu kiện.");
    }

    private void OnStyleChanged(object sender, RoutedEventArgs e)
    {
        if (_scene == null) return;
        _wireframe = _rbWire.IsChecked == true; _showGrid = _chkGrid.IsChecked == true;
        ScheduleRefresh();
    }

    // ---------------- thuộc tính ----------------
    private void UpdateProperties()
    {
        if (_lblInfo == null) return;
        var sel = _selected.ToList(); var sb = new StringBuilder(); var ic = CultureInfo.InvariantCulture;
        if (sel.Count == 0) sb.Append("Chưa chọn cấu kiện nào.\nBấm chuột hoặc kéo khung ở 3D / mặt bằng 2D để chọn.");
        else if (sel.Count == 1)
        {
            StructuralElement el = sel[0];
            sb.AppendLine($"{el.TypeName} {el.Name}");
            sb.AppendLine($"Kích thước: {ElementInfo.Dims(el)}  ·  vật liệu {el.Material.Name}");
            switch (el)
            {
                case Column c: sb.AppendLine($"Chiều dài: {c.Length.ToString("0.###", ic)} m"); break;
                case Beam b: sb.AppendLine($"Chiều dài: {b.Length.ToString("0.###", ic)} m"); break;
                case Slab s: sb.AppendLine($"Diện tích: {s.Area.ToString("0.##", ic)} m²" + (s.Openings.Count > 0 ? $" (đã trừ {s.Openings.Count} lỗ)" : "")); break;
                case Wall w: sb.AppendLine($"Dài × cao: {w.Length.ToString("0.###", ic)} × {w.Height.ToString("0.###", ic)} m  ·  diện tích {w.Area.ToString("0.##", ic)} m²"); break;
            }
            sb.AppendLine($"Thể tích: {el.Volume.ToString("0.####", ic)} m³  ·  khối lượng: {(el.Weight / 1000).ToString("0.###", ic)} tấn");
            double u = _field.MaxMagnitudeOf(el, _model) * 1000;
            sb.Append($"|u| lớn nhất tại các nút: {u.ToString("0.0", ic)} mm" + (_field.IsSynthetic ? " (số liệu mô phỏng)" : ""));
        }
        else
        {
            sb.AppendLine($"{sel.Count} cấu kiện: {sel.OfType<Column>().Count()} cột, {sel.OfType<Beam>().Count()} dầm, {sel.OfType<Wall>().Count()} tường, {sel.OfType<Slab>().Count()} sàn.");
            sb.Append($"Tổng thể tích {sel.Sum(x => x.Volume).ToString("0.###", ic)} m³ · tổng khối lượng {(sel.Sum(x => x.Weight) / 1000).ToString("0.#", ic)} tấn");
        }
        _lblInfo.Text = sb.ToString();
        _btnApplySection.IsEnabled = sel.Any(x => x is Column or Beam);
        _btnApplyThickness.IsEnabled = sel.Any(x => x is Slab or Wall);
        _btnFillHoles.IsEnabled = sel.OfType<Slab>().Any(s => s.Openings.Count > 0);
    }
}
