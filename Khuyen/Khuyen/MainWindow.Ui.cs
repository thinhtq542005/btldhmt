// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (dựng bố cục cửa sổ bằng mã: thanh công cụ, mặt bằng 2D, khung nhìn 3D, thanh trạng thái), đã sửa/kiểm chứng: biên dịch thử với thư viện WPF tham chiếu; chạy thật do sinh viên kiểm trong Visual Studio. 26/12/2026: thêm menu, cột công cụ vẽ, thanh thông số cấu kiện đang vẽ. 27/12/2026: bố cục theo tab chủ đề (bản vẽ bên trái, 3D và bảng điều khiển bên phải), chú giải màu đặt cạnh khung 3D.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Khuyen.Core;
using Khuyen.Core.Drawing;

namespace Khuyen;

public partial class MainWindow
{
    private RadioButton _rbSolid, _rbWire;
    private ComboBox _cbLevel, _cbFrame, _cbLimitStory;
    private Slider _slK;
    private TextBlock _lblK, _lblStats, _lblSource, _lblInfo, _statusMsg, _statusModel, _statusSel, _statusCoord, _overlayTitle, _legendMax, _legendTitle;
    private CheckBox _chkGhost, _chkColor, _chkLimits, _chkGrid;
    private readonly TextBox[] _tbLim = new TextBox[6];
    private TextBox _tbB, _tbH, _tbT, _tbDx, _tbDy, _tbCount;
    private Button _btnApplySection, _btnApplyThickness, _btnFillHoles;
    private ToggleButton _btnOrtho;
    private FrameworkElement _pnlModel, _pnlCamera;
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

    /// <summary>Thẻ có tiêu đề, chứa một nhóm điều khiển.</summary>
    private Border Group(string header, params UIElement[] kids)
    {
        var sp = new StackPanel { Margin = new Thickness(8, 6, 8, 8) };
        sp.Children.Add(new TextBlock { Text = header, FontWeight = FontWeights.SemiBold, FontSize = 12.5, Foreground = Theme("Accent"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2, 0, 2, 4) });
        foreach (var k in kids) sp.Children.Add(k);
        return new Border { Child = sp, Background = Theme("Card"), BorderBrush = Theme("Line"), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 0, 6) };
    }

    /// <summary>Hai cột thẻ đặt cạnh nhau; khi vùng chứa hẹp thì cột thứ hai xuống dưới.</summary>
    private static Grid TwoColumns(UIElement[] left, UIElement[] right)
    {
        var a = new StackPanel(); var b = new StackPanel();
        foreach (var u in left) a.Children.Add(u);
        foreach (var u in right) b.Children.Add(u);
        var g = new Grid();
        g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition());
        g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        g.Children.Add(a); g.Children.Add(b);
        void Arrange(double width)
        {
            bool wide = width >= 480;
            Grid.SetColumn(b, wide ? 1 : 0); Grid.SetRow(b, wide ? 0 : 1);
            Grid.SetColumnSpan(a, wide ? 1 : 2); Grid.SetColumnSpan(b, wide ? 1 : 2);
            b.Margin = new Thickness(wide ? 6 : 0, 0, 0, 0);
        }
        Arrange(double.MaxValue);
        g.SizeChanged += (_, e) => { if (e.WidthChanged) Arrange(e.NewSize.Width); };
        return g;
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
        var tabs = BuildTabs(); DockPanel.SetDock(tabs, Dock.Top); root.Children.Add(tabs);
        var tool = BuildToolbar(); DockPanel.SetDock(tool, Dock.Top); root.Children.Add(tool);
        var status = BuildStatusBar(); DockPanel.SetDock(status, Dock.Bottom); root.Children.Add(status);

        _main = new Grid { Margin = new Thickness(6) };
        _main.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.25, GridUnitType.Star), MinWidth = 300 });
        _main.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _main.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 300 });
        _main.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        Story first = _model.Stories[0];
        _plan = new PlanView { Model = _model, Limits = _limits, Selected = _selected, Level = first.Elevation, LevelName = first.Name, Draw = _draw };
        _plan.SelectionMade += OnPlanSelect;
        _plan.DrawDone += OnDrawDone;
        _plan.Hover += s => _statusCoord.Text = s;
        var planArea = new DockPanel();
        var strip = BuildDrawStrip(); DockPanel.SetDock(strip, Dock.Left); planArea.Children.Add(strip);
        var props = BuildDrawBar(); DockPanel.SetDock(props, Dock.Top); planArea.Children.Add(props);
        planArea.Children.Add(_plan);

        // Bên trái: tờ bản vẽ 2D, mỗi tab một bản vẽ
        var sheet = new Grid();
        sheet.Children.Add(_secArea = BuildSectionCutTab());
        sheet.Children.Add(_elevArea = BuildElevationTab());
        sheet.Children.Add(_planArea = planArea);
        _main.Children.Add(new Border { Child = sheet, Background = Brushes.White, BorderBrush = Theme("Line"), BorderThickness = new Thickness(1) });

        _split1 = new GridSplitter { Width = 6, HorizontalAlignment = HorizontalAlignment.Stretch, Background = Brushes.Transparent };
        Grid.SetColumn(_split1, 1); _main.Children.Add(_split1);

        // Bên phải: khung nhìn 3D ở trên, bảng điều khiển ở dưới
        _rightPane = new Grid();
        _rightPane.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.15, GridUnitType.Star), MinHeight = 120 });
        _rightPane.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        _rightPane.RowDefinitions.Add(new RowDefinition { Height = _bottomHeight });
        _rightPane.Children.Add(BuildViewport());
        _split2 = new GridSplitter { Height = 6, HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Center, Background = Brushes.Transparent };
        Grid.SetRow(_split2, 1); _rightPane.Children.Add(_split2);
        var panels = new StackPanel();
        panels.Children.Add(_pnlCamera = BuildCameraPanel());
        panels.Children.Add(_pnlModel = BuildModelPanel());
        _bottomPane = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = panels };
        Grid.SetRow(_bottomPane, 2); _rightPane.Children.Add(_bottomPane);
        Grid.SetColumn(_rightPane, 2); _main.Children.Add(_rightPane);

        _deformSide = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = BuildDeformPanel(), Width = 320, Margin = new Thickness(6, 0, 0, 0) };
        Grid.SetColumn(_deformSide, 3); _main.Children.Add(_deformSide);

        root.Children.Add(_main);
        Content = root;
        FillStructureLists();
        SetTool(DrawTool.Select);
        ShowWorkspace(Workspace.Section);
    }

    private Border BuildToolbar()
    {
        _cbLevel = new ComboBox { Width = 120, Margin = new Thickness(2), ToolTip = "Tầng của mặt bằng 2D (cao độ mặt sàn)" };
        _cbLevel.SelectionChanged += OnLevelChanged;

        _btnOrtho = new ToggleButton { Content = "Trực giao", ToolTip = "Chuyển phối cảnh ↔ trực giao (giữ nguyên cỡ hình)", Padding = new Thickness(8, 3, 8, 3), Margin = new Thickness(2) };
        _btnOrtho.Click += OnProjectionToggle;
        _levelGroup = Row(Lbl("Tầng mặt bằng:", true), _cbLevel);
        var bar = new WrapPanel { Margin = new Thickness(4, 2, 4, 2) };
        foreach (UIElement u in new UIElement[]
        {
            Lbl("Khung nhìn:", true), Btn("3D", (_, _) => ViewPreset("3D")), Btn("Plan", (_, _) => ViewPreset("Plan")), Btn("Elevation", (_, _) => ViewPreset("Elevation")),
            Btn("Zoom Extents", (_, _) => ZoomExtentsNow()), _btnOrtho, Sep(),
            _levelGroup, Btn("Sửa lưới, tầng…", (_, _) => EditGrid(), "Thêm, xóa, dời trục; thêm, xóa tầng, đổi chiều cao tầng"), Sep(),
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

    private DockPanel BuildViewport()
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

        _overlayTitle = new TextBlock { Text = "Mô hình công trình", Margin = new Thickness(8, 6, 8, 0), FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Brushes.DimGray, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        _vpHost.Children.Add(_overlayTitle);
        _legendTitle = new TextBlock { FontSize = 11, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) };
        _legendMax = new TextBlock { FontSize = 11, HorizontalAlignment = HorizontalAlignment.Right };
        var bar = new Rectangle { Width = 22, Height = 180, Fill = DeformScene.GradientBrush(vertical: true), Stroke = Brushes.Gray, StrokeThickness = 0.5 };
        var labels = new Grid { Height = 180, Margin = new Thickness(4, 0, 0, 0) };
        labels.Children.Add(new TextBlock { Text = "max", FontSize = 11, VerticalAlignment = VerticalAlignment.Top });
        _legendMax.VerticalAlignment = VerticalAlignment.Top; _legendMax.HorizontalAlignment = HorizontalAlignment.Left; _legendMax.Margin = new Thickness(0, 14, 0, 0);
        labels.Children.Add(_legendMax);
        labels.Children.Add(new TextBlock { Text = "0 mm", FontSize = 11, VerticalAlignment = VerticalAlignment.Bottom });
        var body = new StackPanel { Orientation = Orientation.Horizontal }; body.Children.Add(bar); body.Children.Add(labels);
        var sp = new StackPanel { Margin = new Thickness(8) }; sp.Children.Add(_legendTitle); sp.Children.Add(body);
        _legend = new Border { Child = sp, Background = Brushes.White, BorderBrush = Theme("Line"), BorderThickness = new Thickness(1), Width = 118, Margin = new Thickness(6, 0, 0, 0), Visibility = Visibility.Collapsed };

        _vpHost.MouseDown += OnVpMouseDown;
        _vpHost.MouseMove += OnVpMouseMove;
        _vpHost.MouseUp += OnVpMouseUp;
        _vpHost.MouseWheel += OnVpWheel;
        _vpHost.SizeChanged += OnVpSizeChanged;
        _vpHost.LostMouseCapture += (_, _) => { _vpDrag = VpDrag.None; _rubber.Visibility = Visibility.Collapsed; };

        // Chú giải và hướng dẫn nằm cạnh khung nhìn, không đè lên hình
        var area = new DockPanel();
        var hint = new TextBlock
        {
            Text = "Trái: chọn bằng khung (→ Window, ← Crossing; Ctrl cộng dồn) · Giữa/Phải: xoay quanh vùng chọn · Shift+kéo: pan · Lăn chuột: zoom tại con trỏ",
            Margin = new Thickness(4, 3, 4, 2), FontSize = 11, Foreground = Theme("Muted"), TextWrapping = TextWrapping.Wrap
        };
        DockPanel.SetDock(hint, Dock.Bottom); area.Children.Add(hint);
        DockPanel.SetDock(_legend, Dock.Right); area.Children.Add(_legend); area.Children.Add(_vpHost);
        return area;
    }
}
