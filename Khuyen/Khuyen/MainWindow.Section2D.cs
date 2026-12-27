// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề C & F: điều khiển Mặt cắt cao độ z_cut, Mặt đứng Elevation, Xuất DXF R12, hiển thị mặt phẳng cắt 3D, Slider FOV Aperture và bảng ma trận LookAt 4×4), đã biên dịch & kiểm chứng. Claude, 27/12/2026: bỏ TabControl bên trái, dùng tab chủ đề ở MainWindow.Workspaces.cs.
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Khuyen.Core;
using Khuyen.Core.Interaction;
using Khuyen.Core.Section2D;

namespace Khuyen;

public partial class MainWindow
{
    private Section2DView _sectionView, _elevView;
    private Slider _slCutZ, _slFov;
    private TextBlock _lblCutZ, _lblCutStats, _lblFov, _lblCameraMatrix;
    private CheckBox _chkShowCutPlane3D, _chkOverhead, _chkCutLabels;
    private ComboBox _cbElevAxis;
    private double _cutZ = 5.40;
    private SectionDrawing2D _lastSection;
    private ElevationDrawing2D _lastElevation;

    private FrameworkElement BuildSectionCutTab()
    {
        var dock = new DockPanel();

        // Thanh điều khiển trên cho Mặt cắt Z (Chủ đề F)
        _chkShowCutPlane3D = new CheckBox { Content = "Hiện mặt phẳng cắt ở 3D", IsChecked = true, Margin = new Thickness(4, 2, 4, 2), VerticalAlignment = VerticalAlignment.Center };
        _chkOverhead = new CheckBox { Content = "Hiện dầm trên (nét đứt)", IsChecked = false, Margin = new Thickness(4, 2, 4, 2), VerticalAlignment = VerticalAlignment.Center };
        _chkCutLabels = new CheckBox { Content = "Nhãn tiết diện", IsChecked = true, Margin = new Thickness(4, 2, 4, 2), VerticalAlignment = VerticalAlignment.Center };
        _chkShowCutPlane3D.Checked += (_, _) => UpdateCutPlaneVisual();
        _chkShowCutPlane3D.Unchecked += (_, _) => UpdateCutPlaneVisual();
        _chkOverhead.Checked += (_, _) => RefreshSection2D();
        _chkOverhead.Unchecked += (_, _) => RefreshSection2D();
        _chkCutLabels.Checked += (_, _) => RefreshSection2D();
        _chkCutLabels.Unchecked += (_, _) => RefreshSection2D();

        var top = new WrapPanel { Margin = new Thickness(4, 3, 4, 3), Background = System.Windows.Media.Brushes.White };
        foreach (UIElement u in new UIElement[]
        {
            Btn("z=1.80 (Giữa T1)", (_, _) => SetCutZ(1.80)),
            Btn("z=5.40 (Giữa T2)", (_, _) => SetCutZ(5.40)),
            Btn("z=6.95 (Dầm T2)", (_, _) => SetCutZ(6.95)),
            Btn("z=7.14 (Sàn T2)", (_, _) => SetCutZ(7.14)),
            Btn("Fit 2D", (_, _) => _sectionView.FitToContent()),
            Btn("Xuất DXF…", (_, _) => ExportSectionDxf(), "Xuất bản vẽ mặt cắt hiện tại ra tệp .DXF chuẩn AutoCAD R12"),
            _chkShowCutPlane3D, _chkOverhead, _chkCutLabels
        }) top.Children.Add(u);
        var topBorder = new Border { Child = top, BorderBrush = (System.Windows.Media.Brush)Application.Current.Resources["Brush.Border"], BorderThickness = new Thickness(0, 0, 0, 1) };
        DockPanel.SetDock(topBorder, Dock.Top);
        dock.Children.Add(topBorder);

        // Thanh thống kê dưới
        _lblCutStats = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(6, 3, 6, 3), FontSize = 11, Foreground = System.Windows.Media.Brushes.DimGray };
        var botBorder = new Border { Child = _lblCutStats, Background = System.Windows.Media.Brushes.White, BorderBrush = (System.Windows.Media.Brush)Application.Current.Resources["Brush.Border"], BorderThickness = new Thickness(0, 1, 0, 0) };
        DockPanel.SetDock(botBorder, Dock.Bottom);
        dock.Children.Add(botBorder);

        // Thanh trượt cao độ z_cut dọc bên trái
        _lblCutZ = new TextBlock { Text = "+5.40 m", FontWeight = FontWeights.Bold, FontSize = 11, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(2, 4, 2, 4) };
        _slCutZ = new Slider
        {
            Orientation = Orientation.Vertical, Minimum = 0.10, Maximum = 10.75, Value = _cutZ,
            TickFrequency = 0.6, IsSnapToTickEnabled = false, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(6, 4, 6, 8)
        };
        _slCutZ.ValueChanged += (_, _) =>
        {
            _cutZ = Math.Round(_slCutZ.Value, 2);
            _lblCutZ.Text = FormattableString.Invariant($"+{_cutZ:0.00} m");
            RefreshSection2D();
            UpdateCutPlaneVisual();
        };
        var leftStrip = new DockPanel { Width = 58, Background = System.Windows.Media.Brushes.White };
        DockPanel.SetDock(_lblCutZ, Dock.Top); leftStrip.Children.Add(_lblCutZ);
        var lblZTitle = new TextBlock { Text = "Cao độ\nz_cut", TextAlignment = TextAlignment.Center, FontSize = 10, Foreground = System.Windows.Media.Brushes.Gray, Margin = new Thickness(2) };
        DockPanel.SetDock(lblZTitle, Dock.Bottom); leftStrip.Children.Add(lblZTitle);
        leftStrip.Children.Add(_slCutZ);
        var stripBorder = new Border { Child = leftStrip, BorderBrush = (System.Windows.Media.Brush)Application.Current.Resources["Brush.Border"], BorderThickness = new Thickness(0, 0, 1, 0) };
        DockPanel.SetDock(stripBorder, Dock.Left);
        dock.Children.Add(stripBorder);

        _sectionView = new Section2DView { IsElevationMode = false, Model = _model, Selected = _selected };
        _sectionView.ElementClicked += el => { ApplySelection(new[] { el }, false); SetStatus($"Đã chọn {el.TypeName} {el.Name} trên mặt cắt z = +{_cutZ:0.00} m."); };
        dock.Children.Add(_sectionView);
        return dock;
    }

    private FrameworkElement BuildElevationTab()
    {
        var dock = new DockPanel();
        _cbElevAxis = new ComboBox { Width = 170, Margin = new Thickness(4, 2, 4, 2) };
        _cbElevAxis.SelectionChanged += (_, _) => RefreshElevation2D();

        var top = new WrapPanel { Margin = new Thickness(4, 3, 4, 3), Background = System.Windows.Media.Brushes.White };
        top.Children.Add(Row(Lbl("Trục mặt đứng:", true), _cbElevAxis));
        top.Children.Add(Btn("Fit 2D", (_, _) => _elevView.FitToContent()));
        top.Children.Add(Btn("Xuất DXF Mặt đứng…", (_, _) => ExportElevationDxf()));
        var topBorder = new Border { Child = top, BorderBrush = (System.Windows.Media.Brush)Application.Current.Resources["Brush.Border"], BorderThickness = new Thickness(0, 0, 0, 1) };
        DockPanel.SetDock(topBorder, Dock.Top);
        dock.Children.Add(topBorder);

        _elevView = new Section2DView { IsElevationMode = true, Model = _model, Selected = _selected };
        dock.Children.Add(_elevView);
        return dock;
    }

    private void SetCutZ(double z)
    {
        double maxZ = Math.Max(1.0, _model.Stories.Select(s => s.Elevation).DefaultIfEmpty(10.8).Max() - 0.05);
        _slCutZ.Maximum = maxZ;
        _slCutZ.Value = Math.Clamp(z, _slCutZ.Minimum, maxZ);
    }

    private void RefreshSection2D()
    {
        if (_sectionView == null) return;
        double maxZ = Math.Max(1.0, _model.Stories.Select(s => s.Elevation).DefaultIfEmpty(10.8).Max() - 0.05);
        _slCutZ.Maximum = maxZ;
        if (_cutZ > maxZ) _cutZ = maxZ;
        _lastSection = SectionPlanBuilder.Build(_model, _cutZ, viewDepth: 3.8, limits: _limits);
        _sectionView.Model = _model;
        _sectionView.Selected = _selected;
        _sectionView.SectionData = _lastSection;
        _sectionView.ShowOverhead = _chkOverhead?.IsChecked == true;
        _sectionView.ShowLabels = _chkCutLabels?.IsChecked != false;
        _sectionView.InvalidateVisual();

        if (_lblCutStats != null)
        {
            int cCol = _lastSection.CutItems.Count(x => x.Element is Column);
            int cBeam = _lastSection.CutItems.Count(x => x.Element is Beam);
            int cWall = _lastSection.CutItems.Count(x => x.Element is Wall);
            int cSlab = _lastSection.CutItems.Count(x => x.Element is Slab);
            _lblCutStats.Text = FormattableString.Invariant(
                $"Tại z = +{_cutZ:0.00} m: cắt {cCol} cột, {cBeam} dầm, {cWall} tường, {cSlab} sàn ({_lastSection.TotalCutLoops} vòng kín, {_lastSection.TotalHatchLines} nét hatch) · Nét thấy phía dưới: {_lastSection.VisibleBelow.Count}.");
        }
    }

    private void RefreshElevation2D()
    {
        if (_elevView == null || _cbElevAxis == null || _cbElevAxis.SelectedIndex < 0 || _cbElevAxis.SelectedIndex >= _planes.Count) return;
        _lastElevation = ElevationBuilder.Build(_model, _planes[_cbElevAxis.SelectedIndex], _limits);
        _elevView.Model = _model;
        _elevView.Selected = _selected;
        _elevView.ElevationData = _lastElevation;
        _elevView.InvalidateVisual();
    }

    private void UpdateCutPlaneVisual()
    {
        if (_scene == null) return;
        bool show = _chkShowCutPlane3D?.IsChecked == true && !_deformMode && _ws == Workspace.Section;
        _scene.ShowCutPlane(_model, _cutZ, show);
    }

    private void UpdateCameraMatrixPanel()
    {
        if (_lblCameraMatrix == null || _vpHost == null) return;
        var (w, _) = ViewSize();
        var snap = CameraMatrixInfo.Inspect(_cam, w);
        _lblCameraMatrix.Text = CameraMatrixInfo.FormatPanelText(snap);
        _scene?.ShowPivotMarker(SelectionCenter() ?? _cam.Target, !_deformMode);
    }

    private void OnExperimentC7Limits(object sender, RoutedEventArgs e)
    {
        var (lo, hi) = _model.FullBounds();
        _limits.SetBox(0, 9, lo.Y, hi.Y, lo.Z, hi.Z);
        _limits.Enabled = true;
        _chkLimits.IsChecked = true;
        FillLimitBoxes();
        ScheduleRefresh();
        SetStatus($"Thí nghiệm C7 (X ∈ [0..9 m] cắt giữa nhịp): hiện {_model.Elements.Count(_limits.Allows)}/{_model.Elements.Count} cấu kiện nằm trọn trong hộp.");
    }

    private void ExportSectionDxf()
    {
        if (_lastSection == null) RefreshSection2D();
        var dlg = new SaveFileDialog
        {
            Title = "Xuất bản vẽ mặt cắt 2D sang DXF (AutoCAD R12)",
            Filter = "AutoCAD DXF (*.dxf)|*.dxf",
            FileName = FormattableString.Invariant($"MatCat_Z{_cutZ:0.00}_Khuyen.dxf")
        };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            string dxf = DxfExporter.ExportSectionPlan(_lastSection, _model.Grid);
            File.WriteAllText(dlg.FileName, dxf, Encoding.ASCII);
            SetStatus($"Đã xuất DXF mặt cắt z = +{_cutZ:0.00} m ra {Path.GetFileName(dlg.FileName)} (mở được trực tiếp trong AutoCAD).");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus("Lỗi xuất DXF: " + ex.Message, true);
        }
    }

    private void ExportElevationDxf()
    {
        if (_lastElevation == null) RefreshElevation2D();
        if (_lastElevation == null) return;
        var dlg = new SaveFileDialog
        {
            Title = "Xuất mặt đứng Elevation sang DXF (AutoCAD R12)",
            Filter = "AutoCAD DXF (*.dxf)|*.dxf",
            FileName = $"MatDung_{_lastElevation.AxisLabel.Replace(' ', '_')}_Khuyen.dxf"
        };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            string dxf = DxfExporter.ExportElevation(_lastElevation);
            File.WriteAllText(dlg.FileName, dxf, Encoding.ASCII);
            SetStatus($"Đã xuất DXF mặt đứng {_lastElevation.AxisLabel} ra {Path.GetFileName(dlg.FileName)}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus("Lỗi xuất DXF: " + ex.Message, true);
        }
    }
}
