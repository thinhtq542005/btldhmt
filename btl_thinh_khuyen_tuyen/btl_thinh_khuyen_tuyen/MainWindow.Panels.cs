// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Sinh viên: [ĐIỀN HỌ TÊN – MSSV]
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (bảng điều khiển bên phải: chế độ, kiểu vẽ, Set Limits, thuộc tính, biến dạng), đã sửa/kiểm chứng: biên dịch thử với thư viện WPF tham chiếu; chạy thật do sinh viên kiểm trong Visual Studio.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EtabsMini.Core;

namespace btl_thinh_khuyen_tuyen;

public partial class MainWindow
{
    private StackPanel BuildRightPanel()
    {
        var panel = new StackPanel();

        _rbModel = new RadioButton { Content = "Mô hình công trình (Extrude / Wireframe)", IsChecked = true, Margin = new Thickness(2) };
        _rbDeform = new RadioButton { Content = "Biến dạng khung phẳng (DT1) + bản đồ màu (DT2)", Margin = new Thickness(2) };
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
        var story = Row(Lbl("Chỉ tầng:"), Btn("T1", (_, _) => OnStoryLimit(0)), Btn("T2", (_, _) => OnStoryLimit(1)), Btn("T3", (_, _) => OnStoryLimit(2)));
        p.Children.Add(Group("Giới hạn hiển thị (Set Limits)", _chkLimits, g,
            Row(Btn("Áp dụng", OnApplyLimits), Btn("Đặt lại (hiện tất cả)", OnResetLimits)), story,
            Lbl("Lọc đối tượng như ETABS: chỉ hiện cấu kiện nằm TRỌN trong hộp; cấu kiện nằm một phần bị ẩn hẳn, không bị cắt cụt.", false, 11)));

        _lblInfo = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2), FontSize = 12 };
        _tbB = Tb("300", 55); _tbH = Tb("300", 55);
        _btnApplySection = Btn("Đổi tiết diện", OnApplySection, "Áp dụng B × H cho mọi cột/dầm đang chọn (một bước Undo)");
        p.Children.Add(Group("Thuộc tính cấu kiện đang chọn", _lblInfo,
            Row(Lbl("B ="), _tbB, Lbl("mm   H ="), _tbH, Lbl("mm")), _btnApplySection));
        return p;
    }

    private StackPanel BuildDeformPanel()
    {
        var p = new StackPanel();

        _cbFrame = new ComboBox { Margin = new Thickness(2) };
        foreach (FramePlane f in _planes) _cbFrame.Items.Add(f.Label);
        _cbFrame.SelectedIndex = Math.Min(1, _planes.Count - 1);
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

    private void FillLimitBoxes()
    {
        string F(double v) => double.IsInfinity(v) ? "" : v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        double[] v = { _limits.XMin, _limits.XMax, _limits.YMin, _limits.YMax, _limits.ZMin, _limits.ZMax };
        for (int i = 0; i < 6; i++) _tbLim[i].Text = F(v[i]);
    }
}
