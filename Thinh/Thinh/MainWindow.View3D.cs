// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: bố cục xử lý chuột (kéo giữa = xoay, Shift = pan, lăn = zoom, kéo trái = khung chọn) theo MainWindow của Lab 12–14 (ThS. Nguyễn Văn Hải); đã viết lại để xoay quanh vùng chọn, zoom tại con trỏ và chọn khung theo hình học.
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (chuột và camera 3D), đã sửa/kiểm chứng: thuật toán camera/chọn khung ở Core có kiểm thử; phần xử lý chuột biên dịch thử, chạy thật do sinh viên kiểm. 27/12/2026: báo kiểu khung chọn cho dải thông tin.
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using EtabsMini.Core;
using EtabsMini.Core.Interaction;

namespace btl_thinh_khuyen_tuyen;

public partial class MainWindow
{
    private enum VpDrag { None, Select, Orbit, Pan }
    private VpDrag _vpDrag = VpDrag.None;
    private Point _vpDown, _vpLast;
    private Vec3 _pivot;

    private void OnVpSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_needZoom && e.NewSize.Width > 80 && e.NewSize.Height > 80) { _needZoom = false; ZoomExtentsNow(); }
        else ApplyCameraNow();
    }

    private void OnVpMouseDown(object sender, MouseButtonEventArgs e)
    {
        _vpHost.Focus();
        Point pos = e.GetPosition(_vpHost); _vpDown = _vpLast = pos;
        bool shift = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;
        if (e.ChangedButton == MouseButton.Left && !_deformMode) _vpDrag = VpDrag.Select;
        else if (e.ChangedButton is MouseButton.Middle or MouseButton.Right or MouseButton.Left)
        {
            _vpDrag = shift ? VpDrag.Pan : VpDrag.Orbit;
            _pivot = SelectionCenter() ?? _cam.Target;                 // xoay quanh tâm vùng chọn; không chọn gì thì quanh tâm nhìn
        }
        else return;
        _vpHost.CaptureMouse();
        e.Handled = true;
    }

    private void OnVpMouseMove(object sender, MouseEventArgs e)
    {
        if (_vpDrag == VpDrag.None) return;
        Point pos = e.GetPosition(_vpHost); double dx = pos.X - _vpLast.X, dy = pos.Y - _vpLast.Y;
        var (w, _) = ViewSize();
        switch (_vpDrag)
        {
            case VpDrag.Orbit: _cam.OrbitAbout(_pivot, dx, dy); ApplyCameraNow(); break;
            case VpDrag.Pan: _cam.Pan(dx, dy, w); ApplyCameraNow(); break;
            case VpDrag.Select: UpdateRubber(pos); break;
        }
        _vpLast = pos;
    }

    private void UpdateRubber(Point pos)
    {
        if ((pos - _vpDown).Length < 4) { _rubber.Visibility = Visibility.Collapsed; return; }
        bool window = pos.X >= _vpDown.X;
        ShowGesture(!window);
        _rubber.Visibility = Visibility.Visible;
        _rubber.Stroke = window ? Brushes.RoyalBlue : Brushes.SeaGreen;
        _rubber.StrokeDashArray = window ? null : new DoubleCollection { 4, 3 };
        _rubber.Fill = new SolidColorBrush(window ? Color.FromArgb(40, 65, 105, 225) : Color.FromArgb(40, 46, 139, 87));
        System.Windows.Controls.Canvas.SetLeft(_rubber, Math.Min(pos.X, _vpDown.X));
        System.Windows.Controls.Canvas.SetTop(_rubber, Math.Min(pos.Y, _vpDown.Y));
        _rubber.Width = Math.Abs(pos.X - _vpDown.X); _rubber.Height = Math.Abs(pos.Y - _vpDown.Y);
    }

    private void OnVpMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_vpDrag == VpDrag.None) return;
        VpDrag drag = _vpDrag; _vpDrag = VpDrag.None;
        _vpHost.ReleaseMouseCapture(); _rubber.Visibility = Visibility.Collapsed;
        if (drag != VpDrag.Select) return;
        Point pos = e.GetPosition(_vpHost); var (w, h) = ViewSize();
        bool additive = (Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) != 0;
        if ((pos - _vpDown).Length < 4) { PickClick(pos, additive, w, h); return; }
        bool crossing = pos.X < _vpDown.X;                                        // kéo phải → trái = Crossing
        var hits = SelectionBox.Select3D(_cam, _scene.MeshOf.Keys, w, h, _vpDown.X, _vpDown.Y, pos.X, pos.Y, crossing);
        ApplySelection(hits, additive);
        SetStatus($"{(crossing ? "Crossing (chạm khung)" : "Window (nằm trọn trong khung)")}: chọn {hits.Count} cấu kiện.");
    }

    private void PickClick(Point pos, bool additive, double w, double h)
    {
        ShowGesture(null);
        Ray ray = _cam.RayFromPixel(pos.X, pos.Y, w, h);
        if (_cam.Orthographic) ray = new Ray(ray.Origin - 400 * ray.Direction.Normalized(), ray.Direction);      // lùi gốc tia ra xa để không bỏ sót vật sau mắt
        var (hit, _) = CameraTools.PickHit(ray, _scene.MeshOf.Select(kv => (kv.Key, kv.Value)));
        ApplySelection(hit == null ? Array.Empty<StructuralElement>() : new[] { hit }, additive);
        SetStatus(hit == null ? "Không trúng cấu kiện nào." : $"Đã bấm chọn {hit.TypeName} {hit.Name}.");
    }

    private void OnVpWheel(object sender, MouseWheelEventArgs e)
    {
        Point pos = e.GetPosition(_vpHost); var (w, h) = ViewSize();
        _cam.ZoomAtCursor(pos.X, pos.Y, w, h, e.Delta > 0 ? 0.88 : 1 / 0.88);
        _cam.R = Math.Min(_cam.R, 3000); _cam.OrthoWidth = Math.Min(_cam.OrthoWidth, 3000);
        ApplyCameraNow();
        e.Handled = true;
    }
}
