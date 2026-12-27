// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (dựng bố cục cửa sổ bằng mã: thanh công cụ, mặt bằng 2D, khung nhìn 3D, thanh trạng thái), đã sửa/kiểm chứng: biên dịch thử với thư viện WPF tham chiếu; chạy thật do sinh viên kiểm trong Visual Studio. 26/12/2026: thêm menu, cột công cụ vẽ, thanh thông số cấu kiện đang vẽ.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Tuyen.Core;
using Tuyen.Core.Drawing;

namespace Tuyen;

public partial class MainWindow
{
    private RadioButton _rbModel, _rbDeform;
    private ComboBox _cbLevel, _cbFrame, _cbLimitStory;
    private Slider _slK;
    private TextBlock _lblK, _lblStats, _lblSource, _lblInfo, _statusMsg, _statusModel, _statusSel, _statusCoord, _overlayTitle, _legendMax, _legendTitle;
    private CheckBox _chkGhost, _chkColor, _chkLimits, _chkGrid;
    private readonly TextBox[] _tbLim = new TextBox[6];
    private TextBox _tbB, _tbH, _tbT, _tbDx, _tbDy, _tbCount;
    private Button _btnApplySection, _btnApplyThickness, _btnFillHoles;
    private ToggleButton _btnOrtho;
    private StackPanel _pnlDeform, _pnlModel;
    private Border _legend;
    private Canvas _rubberCanvas;
    private Rectangle _rubber;

    // ----- tiện ích dựng giao diện -----
    private static TextBlock Lbl(string s, bool bold = false, double size = 12)
        => new() { Text = s, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal, FontSize = size, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2, 1, 2, 1) };

    private static Button Btn(string text, RoutedEventHandler click, string tip = null)
    {
        var b = new Button { Content = text, ToolTip = tip, Padding = new Thickness(8, 3, 8, 3), Margin = new Thickness(2) };
        b.Click += click; return b;
    }

    private static GroupBox Group(string header, params UIElement[] kids)
    {
        var sp = new StackPanel { Margin = new Thickness(4) };
        foreach (var k in kids) sp.Children.Add(k);
        return new GroupBox { Header = new TextBlock { Text = header, FontWeight = FontWeights.Bold, Foreground = (Brush)Application.Current.Resources["Brush.Primary"] }, Content = sp, Margin = new Thickness(0, 0, 0, 6) };
    }

    private static WrapPanel Row(params UIElement[] kids)
    {
        var w = new WrapPanel { Orientation = Orientation.Horizontal };
        foreach (var k in kids) { if (k is FrameworkElement f) f.VerticalAlignment = VerticalAlignment.Center; w.Children.Add(k); }
        return w;
    }

    private static TextBox Tb(string text, double width) => new() { Text = text, Width = width, Margin = new Thickness(2), VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(2) };

    private static Border Sep() => new() { Width = 1, Background = (Brush)Application.Current.Resources["Brush.Border"], Margin = new Thickness(6, 2, 6, 2) };

    // ----- bố cục -----
    private void BuildUi()
    {
        var root = new DockPanel();
        var menu = BuildMenu(); DockPanel.SetDock(menu, Dock.Top); root.Children.Add(menu);
        var tool = BuildToolbar(); DockPanel.SetDock(tool, Dock.Top); root.Children.Add(tool);
        var status = BuildStatusBar(); DockPanel.SetDock(status, Dock.Bottom); root.Children.Add(status);

        var main = new Grid { Margin = new Thickness(4) };
        _colPlan = new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 260 };
        _colSplit1 = new ColumnDefinition { Width = GridLength.Auto };
        main.ColumnDefinitions.Add(_colPlan);
        main.ColumnDefinitions.Add(_colSplit1);
        main.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star), MinWidth = 260 });
        main.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        main.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330), MinWidth = 240 });

        Story first = _model.Stories[0];
        _plan = new PlanView { Model = _model, Limits = _limits, Selected = _selected, Level = first.Elevation, LevelName = first.Name, Draw = _draw };
        _plan.SelectionMade += OnPlanSelect;
        _plan.DrawDone += OnDrawDone;
        _plan.Hover += s => _statusCoord.Text = s;
        var planArea = new DockPanel();
        var strip = BuildDrawStrip(); DockPanel.SetDock(strip, Dock.Left); planArea.Children.Add(strip);
        var props = BuildDrawBar(); DockPanel.SetDock(props, Dock.Top); planArea.Children.Add(props);
        planArea.Children.Add(_plan);
        var planBox = new Border { Child = planArea, BorderBrush = (Brush)Application.Current.Resources["Brush.Border"], BorderThickness = new Thickness(1) };
        _planBox = planBox;
        Grid.SetColumn(planBox, 0); main.Children.Add(planBox);

        var split1 = new GridSplitter { Width = 5, HorizontalAlignment = HorizontalAlignment.Stretch, Background = Brushes.Transparent };
        _split1El = split1;
        Grid.SetColumn(split1, 1); main.Children.Add(split1);

        var view = BuildViewport();
        Grid.SetColumn(view, 2); main.Children.Add(view);

        var split2 = new GridSplitter { Width = 5, HorizontalAlignment = HorizontalAlignment.Stretch, Background = Brushes.Transparent };
        Grid.SetColumn(split2, 3); main.Children.Add(split2);

        var right = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = BuildRightPanel(), Padding = new Thickness(4, 0, 4, 0) };
        Grid.SetColumn(right, 4); main.Children.Add(right);

        root.Children.Add(main);
        Content = root;
        FillStructureLists();
        SetTool(DrawTool.Select);
        SetMode(false);
    }

    private Border BuildToolbar()
    {
        _cbLevel = new ComboBox { Width = 120, Margin = new Thickness(2), ToolTip = "Tầng của mặt bằng 2D (cao độ mặt sàn)" };
        _cbLevel.SelectionChanged += OnLevelChanged;

        _btnOrtho = new ToggleButton { Content = "Trực giao", ToolTip = "Chuyển phối cảnh ↔ trực giao (giữ nguyên cỡ hình)", Padding = new Thickness(8, 3, 8, 3), Margin = new Thickness(2) };
        _btnOrtho.Click += OnProjectionToggle;
        var bar = new WrapPanel { Margin = new Thickness(4, 2, 4, 2) };
        foreach (UIElement u in new UIElement[]
        {
            Lbl("Khung nhìn:", true), Btn("3D", (_, _) => ViewPreset("3D")), Btn("Plan", (_, _) => ViewPreset("Plan")), Btn("Elevation", (_, _) => ViewPreset("Elevation")),
            Btn("Zoom Extents", (_, _) => ZoomExtentsNow()), _btnOrtho, Sep(),
            Lbl("Tầng mặt bằng:", true), _cbLevel, Btn("Sửa lưới, tầng…", (_, _) => EditGrid(), "Thêm, xóa, dời trục; thêm, xóa tầng, đổi chiều cao tầng"), Sep(),
            Btn("Hoàn tác (Ctrl+Z)", (_, _) => DoUndo()), Btn("Làm lại (Ctrl+Y)", (_, _) => DoRedo()), Btn("Xóa (Del)", (_, _) => DeleteSelected()),
        }) { if (u is TextBlock l) l.VerticalAlignment = VerticalAlignment.Center; bar.Children.Add(u); }
        return new Border { Child = bar, Background = Brushes.White, BorderBrush = (Brush)Application.Current.Resources["Brush.Border"], BorderThickness = new Thickness(0, 0, 0, 1) };
    }

    private StatusBar BuildStatusBar()
    {
        _statusMsg = new TextBlock { Text = "Sẵn sàng. Mô hình mẫu: nhà khung bê tông 3 nhịp × 4 nhịp × 3 tầng." };
        _statusCoord = new TextBlock { Text = "" };
        _statusSel = new TextBlock();
        _statusModel = new TextBlock();
        var sb = new StatusBar();
        sb.Items.Add(new StatusBarItem { Content = _statusMsg });
        sb.Items.Add(new Separator());
        sb.Items.Add(new StatusBarItem { Content = _statusCoord });
        sb.Items.Add(new Separator());
        sb.Items.Add(new StatusBarItem { Content = _statusSel });
        sb.Items.Add(new Separator());
        sb.Items.Add(new StatusBarItem { Content = _statusModel });
        return sb;
    }

    private Grid BuildViewport()
    {
        _vp = new Viewport3D { ClipToBounds = true, IsHitTestVisible = false };
        _scene = new SceneBuilder(_vp);
        _vpHost = new Grid
        {
            Background = new LinearGradientBrush(Color.FromRgb(248, 250, 253), Color.FromRgb(208, 220, 236), 90),
            ClipToBounds = true, Focusable = true
        };
        _vpHost.Children.Add(_vp);

        _rubber = new Rectangle { Visibility = Visibility.Collapsed, StrokeThickness = 1.5 };
        _rubberCanvas = new Canvas { IsHitTestVisible = false };
        _rubberCanvas.Children.Add(_rubber);
        _vpHost.Children.Add(_rubberCanvas);

        _overlayTitle = new TextBlock { Margin = new Thickness(8, 6, 8, 0), FontSize = 13, FontWeight = FontWeights.Bold, Foreground = Brushes.DimGray, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        _vpHost.Children.Add(_overlayTitle);

        _lblHud = new TextBlock { FontFamily = new FontFamily("Consolas"), FontSize = 11, Foreground = Brushes.White };
        var hudBox = new Border
        {
            Child = _lblHud,
            Background = new SolidColorBrush(Color.FromArgb(195, 18, 28, 44)),
            BorderBrush = new SolidColorBrush(Color.FromArgb(180, 70, 130, 180)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(8, 5, 8, 5),
            Margin = new Thickness(8, 28, 8, 8),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false
        };
        _vpHost.Children.Add(hudBox);
        _vpHost.Children.Add(new TextBlock
        {
            Text = "Trái: chọn bằng khung (→ Window, ← Crossing; Ctrl cộng dồn) · Giữa/Phải: xoay quanh vùng chọn · Shift+kéo: pan · Lăn chuột: zoom tại con trỏ",
            Margin = new Thickness(8, 0, 8, 6), FontSize = 11, Foreground = Brushes.Gray, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom
        });

        _legendTitle = new TextBlock { FontSize = 11, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center };
        _legendMax = new TextBlock { FontSize = 11, HorizontalAlignment = HorizontalAlignment.Right };
        var bar = new Rectangle { Width = 22, Height = 180, Fill = DeformScene.GradientBrush(vertical: true), Stroke = Brushes.Gray, StrokeThickness = 0.5 };
        var labels = new Grid { Height = 180, Margin = new Thickness(4, 0, 0, 0) };
        labels.Children.Add(new TextBlock { Text = "max", FontSize = 11, VerticalAlignment = VerticalAlignment.Top });
        _legendMax.VerticalAlignment = VerticalAlignment.Top; _legendMax.HorizontalAlignment = HorizontalAlignment.Left; _legendMax.Margin = new Thickness(0, 14, 0, 0);
        labels.Children.Add(_legendMax);
        labels.Children.Add(new TextBlock { Text = "0 mm", FontSize = 11, VerticalAlignment = VerticalAlignment.Bottom });
        var body = new StackPanel { Orientation = Orientation.Horizontal }; body.Children.Add(bar); body.Children.Add(labels);
        var sp = new StackPanel { Margin = new Thickness(8) }; sp.Children.Add(_legendTitle); sp.Children.Add(body);
        _legend = new Border { Child = sp, Background = new SolidColorBrush(Color.FromArgb(225, 255, 255, 255)), BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(4), Margin = new Thickness(8), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Visibility = Visibility.Collapsed };
        _vpHost.Children.Add(_legend);

        _vpHost.MouseDown += OnVpMouseDown;
        _vpHost.MouseMove += OnVpMouseMove;
        _vpHost.MouseUp += OnVpMouseUp;
        _vpHost.MouseWheel += OnVpWheel;
        _vpHost.SizeChanged += OnVpSizeChanged;
        _vpHost.LostMouseCapture += (_, _) => { _vpDrag = VpDrag.None; _rubber.Visibility = Visibility.Collapsed; };
        return _vpHost;
    }
}
