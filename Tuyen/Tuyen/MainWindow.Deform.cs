// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (chế độ biến dạng khung phẳng: thanh trượt k, bản đồ màu, chú giải, nạp/xuất CSV, khung nhìn preset), đã sửa/kiểm chứng: logic chuyển vị/màu ở Core có kiểm thử; phần giao diện biên dịch thử, chạy thật do sinh viên kiểm.
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Tuyen.Core;
using Tuyen.Core.Interaction;

namespace Tuyen;

public partial class MainWindow
{
    private string _fieldFile = "";

    private void SetMode(bool deform)
    {
        _deformMode = deform;
        _pnlModel.Visibility = deform ? Visibility.Collapsed : Visibility.Visible;
        _pnlDeform.Visibility = deform ? Visibility.Visible : Visibility.Collapsed;
        _selected.Clear();
        if (!deform) { _legend.Visibility = Visibility.Collapsed; _overlayTitle.Text = "Mô hình công trình"; }
        RefreshAll();
        if (deform) AlignToPlane();
        else { _cam.SetView("3D"); SyncProjectionButton(); ZoomExtentsNow(); }
        SetStatus(deform ? "Chế độ biến dạng: kéo thanh trượt k để phóng đại chuyển vị; bật bản đồ màu để xem |u|." : "Chế độ mô hình công trình.");
    }

    private void AlignToPlane()
    {
        if (_cbFrame.SelectedIndex < 0) return;
        FramePlane plane = _planes[_cbFrame.SelectedIndex];
        _cam.SetView("Elevation");                                  // khung y = hằng: nhìn theo +Y
        if (plane.Axis == 'X') _cam.Theta = 0;                      // khung x = hằng: nhìn theo −X
        SyncProjectionButton();
        ZoomExtentsNow();
    }

    private void SyncProjectionButton() { if (_btnOrtho != null) _btnOrtho.IsChecked = _cam.Orthographic; }

    private void OnFrameChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_scene == null || !_deformMode) return;
        RebuildDeform(); AlignToPlane();
    }

    private void OnKChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        _lblK.Text = FormattableString.Invariant($"k = {_slK.Value:0}");
        if (_scene != null && _deformMode) { RebuildDeform(); ApplyCameraNow(); }
    }

    private void OnDeformOptionChanged(object sender, RoutedEventArgs e)
    {
        if (_scene != null && _deformMode) RebuildDeform();
    }

    private void RebuildDeform()
    {
        if (_cbFrame.SelectedIndex < 0) return;
        FramePlane plane = _planes[_cbFrame.SelectedIndex];
        bool color = _chkColor.IsChecked == true;
        bool shell = _chkShellContour?.IsChecked == true;
        bool stepped = _chkSteppedShell?.IsChecked == true;
        _stats = DeformScene.Build(_scene.DeformGroup, _model, _field, plane, _slK.Value, _chkGhost.IsChecked == true, color, shell, stepped);

        var ic = CultureInfo.InvariantCulture;
        _legend.Visibility = (color || shell) ? Visibility.Visible : Visibility.Collapsed;
        _legendTitle.Text = shell ? "|u| khung & vỏ sàn (mm)" : "|u| trong mặt phẳng khung (mm)";
        _legendMax.Text = _stats.MaxMm.ToString("0.0", ic) + " mm";
        _overlayTitle.Text = $"{plane.Label} · k = {_slK.Value.ToString("0", ic)}" + (shell ? $" · Contour vỏ ({_stats.ShellQuads} ô con)" : "");
        _lblSource.Text = _field.IsSynthetic ? "Nguồn: SỐ LIỆU MÔ PHỎNG – tự sinh để trình diễn đồ họa, KHÔNG phải kết quả tính kết cấu." : $"Nguồn: tệp {_fieldFile} ({_field.Count} nút có dữ liệu).";
        _lblStats.Text = $"{_stats.Members} thanh trong khung.\n|u| lớn nhất = {_stats.MaxMm.ToString("0.00", ic)} mm tại ({_stats.MaxAt.X.ToString("0.##", ic)}; {_stats.MaxAt.Y.ToString("0.##", ic)}; {_stats.MaxAt.Z.ToString("0.##", ic)}).\n"
                       + $"Với k = {_slK.Value.ToString("0", ic)}, độ dời được vẽ lớn nhất ≈ {(_stats.MaxMm * _slK.Value / 1000).ToString("0.00", ic)} m. Chuyển vị giữa hai nút được nội suy tuyến tính.";
    }

    // ---------------- CSV ----------------
    private void OnLoadCsv(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Title = "Nạp chuyển vị nút (CSV)", Filter = "CSV / văn bản (*.csv;*.txt)|*.csv;*.txt|Tất cả (*.*)|*.*" };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            DisplacementField f = DisplacementField.LoadCsv(dlg.FileName, _model, out int unmatched);
            _field = f; _fieldFile = Path.GetFileName(dlg.FileName);
            SetStatus($"Đã nạp {f.Count} nút từ {_fieldFile}" + (unmatched > 0 ? $"; bỏ qua {unmatched} dòng không khớp nút nào." : "."));
            if (_deformMode) RebuildDeform();
            UpdateProperties();
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            SetStatus("Không nạp được CSV: " + ex.Message, true);
            MessageBox.Show(ex.Message, "Lỗi tệp CSV", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OnSaveCsv(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Title = "Xuất chuyển vị nút (CSV)", Filter = "CSV (*.csv)|*.csv", FileName = "chuyen_vi_nut.csv" };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            File.WriteAllText(dlg.FileName, _field.ToCsv(_model), new UTF8Encoding(true));
            SetStatus($"Đã xuất {_model.Nodes.Count} nút ra {Path.GetFileName(dlg.FileName)} (tọa độ m, chuyển vị mm).");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus("Không ghi được tệp: " + ex.Message, true);
            MessageBox.Show(ex.Message, "Lỗi ghi tệp", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OnUseSynthetic(object sender, RoutedEventArgs e)
    {
        _field = DisplacementField.Synthetic(_model); _fieldFile = "";
        if (_deformMode) RebuildDeform();
        UpdateProperties();
        SetStatus("Đã dùng lại số liệu mô phỏng.");
    }

    // ---------------- khung nhìn ----------------
    private void ViewPreset(string name)
    {
        _cam.SetView(name);
        if (name == "Elevation" && _deformMode && _cbFrame.SelectedIndex >= 0 && _planes[_cbFrame.SelectedIndex].Axis == 'X') _cam.Theta = 0;
        SyncProjectionButton();
        ZoomExtentsNow();
    }

    private void OnProjectionToggle(object sender, RoutedEventArgs e)
    {
        _cam.SetProjection(_btnOrtho.IsChecked == true);
        ApplyCameraNow();
    }
}
