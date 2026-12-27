// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (bảng điều khiển bên phải: chế độ, kiểu vẽ, Set Limits, thuộc tính, biến dạng), đã sửa/kiểm chứng: biên dịch thử với thư viện WPF tham chiếu; chạy thật do sinh viên kiểm trong Visual Studio. 26/12/2026: thêm nhóm sao chép/di chuyển, chiều dày sàn/tường; danh sách tầng lấy theo mô hình.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Khuyen.Core;
using Khuyen.Core.Drawing;

namespace Khuyen;

public partial class MainWindow
{
    private StackPanel BuildRightPanel()
    {
        var panel = new StackPanel();

        _rbModel = new RadioButton { Content = "Mô hình công trình (Extrude / Wireframe)", IsChecked = true, Margin = new Thickness(2) };
        _rbDeform = new RadioButton { Content = "Biến dạng khung phẳng, tô màu chuyển vị", Margin = new Thickness(2) };
        _rbModel.Checked += (_, _) => { if (_scene != null) SetMode(false); };
        _rbDeform.Checked += (_, _) => { if (_scene != null) SetMode(true); };
        panel.Children.Add(Group("Chế độ", _rbModel, _rbDeform));

        panel.Children.Add(_pnlModel = BuildModelPanel());
        panel.Children.Add(_pnlDeform = BuildDeformPanel());
        return panel;
    }

    private StackPanel BuildModelPanel()
    {
        var p = new StackPanel();

        _lblInfo = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2), FontSize = 12 };
        _tbB = Tb("300", 50); _tbH = Tb("300", 50); _tbT = Tb("120", 50);
        _btnApplySection = Btn("Đổi tiết diện", OnApplySection, "Áp dụng B × H cho mọi cột/dầm đang chọn (một bước Undo)");
        _btnApplyThickness = Btn("Đổi chiều dày", OnApplyThickness, "Áp dụng cho mọi sàn/tường đang chọn (một bước Undo)");
        _btnFillHoles = Btn("Lấp lỗ sàn", OnFillHoles, "Bỏ mọi lỗ của các tấm sàn đang chọn");
        p.Children.Add(Group("Thuộc tính cấu kiện đang chọn", _lblInfo,
            Row(Lbl("Cột, dầm: B"), _tbB, Lbl("H"), _tbH, Lbl("mm"), _btnApplySection),
            Row(Lbl("Sàn, tường: dày"), _tbT, Lbl("mm"), _btnApplyThickness, _btnFillHoles)));

        _tbDx = Tb("6", 50); _tbDy = Tb("0", 50); _tbCount = Tb("1", 34);
        p.Children.Add(Group("Sao chép / di chuyển vùng chọn",
            Row(Lbl("dx"), _tbDx, Lbl("dy"), _tbDy, Lbl("m"), Btn("Bấm 2 điểm", (_, _) => SetTool(DrawTool.Measure), "Lấy dx, dy bằng cách bấm hai điểm trên mặt bằng")),
            Row(Btn("Di chuyển", OnMove), Btn("Sao chép", OnCopy), Lbl("số bản"), _tbCount),
            Row(Btn("Nhân lên mọi tầng", OnCopyToAllStories, "Sao chép vùng chọn sang các tầng còn lại; vị trí đã có cấu kiện giống hệt thì bỏ qua"))));

        _rbSolid = new RadioButton { Content = "Extrude (đùn tiết diện)", IsChecked = true, Margin = new Thickness(2), ToolTip = "Cột/dầm/sàn dạng khối đúng kích thước tiết diện" };
        _rbWire = new RadioButton { Content = "Wireframe (khung dây)", Margin = new Thickness(2), ToolTip = "Chỉ vẽ trục thanh và biên sàn" };
        _chkGrid = new CheckBox { Content = "Hiện lưới trục (z = 0)", IsChecked = true, Margin = new Thickness(2) };
        _rbSolid.Checked += OnStyleChanged; _rbWire.Checked += OnStyleChanged;
        _chkGrid.Checked += OnStyleChanged; _chkGrid.Unchecked += OnStyleChanged;
        p.Children.Add(Group("Kiểu vẽ 3D", Row(_rbSolid, _rbWire), _chkGrid));

        _chkLimits = new CheckBox { Content = "Bật giới hạn hiển thị", Margin = new Thickness(2) };
        var g = new Grid { Margin = new Thickness(0, 2, 0, 2) };
        for (int c = 0; c < 5; c++) g.ColumnDefinitions.Add(new ColumnDefinition { Width = c is 1 or 3 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
        string[] axis = { "X", "Y", "Z" };
        for (int r = 0; r < 3; r++)
        {
            g.RowDefinitions.Add(new RowDefinition());
            var l = Lbl(axis[r] + " từ", true); Grid.SetRow(l, r); Grid.SetColumn(l, 0); g.Children.Add(l);
            _tbLim[2 * r] = Tb("", 60); Grid.SetRow(_tbLim[2 * r], r); Grid.SetColumn(_tbLim[2 * r], 1); g.Children.Add(_tbLim[2 * r]);
            var l2 = Lbl("đến"); Grid.SetRow(l2, r); Grid.SetColumn(l2, 2); g.Children.Add(l2);
            _tbLim[2 * r + 1] = Tb("", 60); Grid.SetRow(_tbLim[2 * r + 1], r); Grid.SetColumn(_tbLim[2 * r + 1], 3); g.Children.Add(_tbLim[2 * r + 1]);
            var u = Lbl("m"); Grid.SetRow(u, r); Grid.SetColumn(u, 4); g.Children.Add(u);
        }
        FillLimitBoxes();
        _cbLimitStory = new ComboBox { Width = 90, Margin = new Thickness(2) };
        var story = Row(Lbl("Tầng:"), _cbLimitStory, Btn("Chỉ hiện tầng này", (_, _) => OnStoryLimit(_cbLimitStory.SelectedIndex)));
        p.Children.Add(Group("Giới hạn hiển thị (Set Limits – C)", _chkLimits, g,
            Row(Btn("Áp dụng", OnApplyLimits), Btn("Đặt lại", OnResetLimits), Btn("Thí nghiệm C7: X∈[0..9]", OnExperimentC7Limits, "Cắt giữa nhịp 2 để kiểm chứng lọc đối tượng như ETABS")), story,
            Lbl("Lọc đối tượng như ETABS: chỉ hiện cấu kiện nằm TRỌN trong hộp; cấu kiện nằm một phần bị ẩn hẳn, không bị cắt cụt.", false, 11)));

        _slFov = new Slider { Minimum = 20, Maximum = 90, Value = 60, TickFrequency = 10, Margin = new Thickness(2) };
        _lblFov = Lbl("FOV (Aperture) = 60°", true);
        _slFov.ValueChanged += (_, _) =>
        {
            _cam.FovH = Math.Round(_slFov.Value, 0);
            _lblFov.Text = $"FOV (Aperture) = {_cam.FovH:0}°";
            ApplyCameraNow();
        };
        _lblCameraMatrix = new TextBlock { FontFamily = new FontFamily("Consolas"), FontSize = 10.5, TextWrapping = TextWrapping.NoWrap, Margin = new Thickness(2) };
        p.Children.Add(Group("Camera, Phép chiếu & Ma trận View (Chủ đề C)",
            _lblFov, _slFov, _lblCameraMatrix,
            Lbl("Khối chữ thập vàng ở 3D đánh dấu tâm xoay Pivot (trọng tâm vùng chọn hoặc Target).", false, 11)));

        return p;
    }

    private StackPanel BuildDeformPanel()
    {
        var p = new StackPanel();

        _cbFrame = new ComboBox { Margin = new Thickness(2) };
        _cbFrame.SelectionChanged += OnFrameChanged;
        p.Children.Add(Group("Khung phẳng (chọn theo trục lưới)", _cbFrame));

        _slK = new Slider { Minimum = 0, Maximum = 200, Value = 50, TickFrequency = 10, TickPlacement = System.Windows.Controls.Primitives.TickPlacement.BottomRight, Margin = new Thickness(2) };
        _lblK = Lbl("k = 50", true);
        _slK.ValueChanged += OnKChanged;
        _chkGhost = new CheckBox { Content = "Hiện khung gốc (xám mảnh)", IsChecked = true, Margin = new Thickness(2) };
        _chkColor = new CheckBox { Content = "Bản đồ màu theo |u| (xanh → đỏ)", Margin = new Thickness(2) };
        _chkGhost.Checked += OnDeformOptionChanged; _chkGhost.Unchecked += OnDeformOptionChanged;
        _chkColor.Checked += OnDeformOptionChanged; _chkColor.Unchecked += OnDeformOptionChanged;
        p.Children.Add(Group("Hệ số phóng đại k  (hình = vị trí gốc + k·u)", _slK, _lblK, _chkGhost, _chkColor));

        _lblSource = Lbl("", false, 11);
        p.Children.Add(Group("Số liệu chuyển vị nút", _lblSource,
            Row(Btn("Nạp CSV…", OnLoadCsv), Btn("Xuất CSV…", OnSaveCsv), Btn("Dùng số liệu mô phỏng", OnUseSynthetic)),
            Lbl("CSV: tiêu đề X,Y,Z,Ux,Uy,Uz (m hoặc có hậu tố (mm)); phân cách , ; hoặc Tab.", false, 11)));

        _lblStats = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2), FontSize = 12 };
        p.Children.Add(Group("Kết quả hiển thị", _lblStats));
        return p;
    }

    /// <summary>Nạp lại các danh sách chọn theo lưới và tầng hiện tại, giữ vị trí đang chọn nếu còn.</summary>
    private void FillStructureLists()
    {
        static void Fill(ComboBox box, IEnumerable<string> items, int fallback)
        {
            int keep = box.SelectedIndex < 0 ? fallback : box.SelectedIndex;
            box.Items.Clear(); foreach (string s in items) box.Items.Add(s);
            box.SelectedIndex = Math.Min(keep, box.Items.Count - 1);
        }
        Fill(_cbLevel, _model.Stories.Select(s => FormattableString.Invariant($"{s.Name}  (+{s.Elevation:0.00} m)")), 0);
        Fill(_cbLimitStory, _model.Stories.Select(s => s.Name), 0);
        Fill(_cbFrame, _planes.Select(f => f.Label), 1);
        if (_cbElevAxis != null) Fill(_cbElevAxis, _planes.Select(f => f.Label), 1);
    }

    private void FillLimitBoxes()
    {
        string F(double v) => double.IsInfinity(v) ? "" : v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        double[] v = { _limits.XMin, _limits.XMax, _limits.YMin, _limits.YMax, _limits.ZMin, _limits.ZMax };
        for (int i = 0; i < 6; i++) _tbLim[i].Text = F(v[i]);
    }
}
