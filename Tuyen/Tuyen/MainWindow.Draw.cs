// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (menu, cột công cụ vẽ, thanh thông số cấu kiện đang vẽ, nhận kết quả lệnh vẽ), đã sửa/kiểm chứng: logic vẽ nằm ở Core (DrawController, ElementBuilder) có kiểm thử; phần giao diện biên dịch thử, chạy thật do sinh viên kiểm. 27/12/2026: chọn công cụ vẽ thì tự mở tab Mô hình.
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Tuyen.Core;
using Tuyen.Core.Drawing;

namespace Tuyen;

public partial class MainWindow
{
    private DrawSettings _drawSettings;
    private DrawController _draw;
    private readonly Dictionary<DrawTool, ToggleButton> _toolButtons = new();
    private TextBox _tbP1, _tbP2;
    private TextBlock _lblP1, _lblP2, _lblUnit;
    private ComboBox _cbStories;
    private bool _fillingBar;

    /// <summary>Tên, hướng dẫn của từng công cụ (dùng chung cho cột công cụ và menu Vẽ).</summary>
    private static readonly (DrawTool Tool, string Name, string Hint)[] Tools =
    {
        (DrawTool.Select, "Chọn", "Bấm hoặc kéo khung để chọn cấu kiện."),
        (DrawTool.Column, "Cột", "Bấm vào nút lưới: cột đi từ tầng dưới lên tầng đang xem."),
        (DrawTool.Beam, "Dầm", "Bấm điểm đầu và điểm cuối."),
        (DrawTool.Wall, "Tường 2 điểm", "Bấm điểm đầu và điểm cuối: tường cao đúng một tầng."),
        (DrawTool.WallOnGrid, "Tường trên trục", "Bấm gần một đoạn trục giữa hai nút lưới: tường phủ kín đoạn đó."),
        (DrawTool.SlabPolygon, "Sàn đa giác", "Bấm lần lượt các đỉnh; bấm lại điểm đầu, bấm đúp, chuột phải hoặc Enter để khép kín."),
        (DrawTool.SlabRect, "Sàn chữ nhật", "Bấm hai góc đối diện."),
        (DrawTool.SlabBay, "Sàn theo ô", "Bấm vào trong một ô lưới: sàn phủ kín ô đó."),
        (DrawTool.OpeningRect, "Lỗ chữ nhật", "Bấm hai góc của lỗ, lỗ phải nằm trọn trong một tấm sàn."),
        (DrawTool.OpeningPolygon, "Lỗ đa giác", "Bấm lần lượt các đỉnh của lỗ; bấm lại điểm đầu, bấm đúp, chuột phải hoặc Enter để khép kín."),
    };

    private void InitDrawing()
    {
        _drawSettings = new DrawSettings();
        _draw = new DrawController(new ElementBuilder(_model, _drawSettings));
    }

    // ---------------- giao diện ----------------
    private Border BuildDrawStrip()
    {
        var sp = new StackPanel();
        foreach (var (tool, name, hint) in Tools)
        {
            var b = new ToggleButton { Content = name, ToolTip = hint, Focusable = false, Padding = new Thickness(6, 4, 6, 4), Margin = new Thickness(2, 1, 2, 1), HorizontalContentAlignment = HorizontalAlignment.Left };
            b.Click += (_, _) => SetTool(tool);
            _toolButtons[tool] = b; sp.Children.Add(b);
        }
        return new Border { Child = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = sp }, Background = Theme("Card"), BorderBrush = Theme("Line"), BorderThickness = new Thickness(0, 0, 1, 0) };
    }

    private Border BuildDrawBar()
    {
        _lblP1 = Lbl(""); _lblP2 = Lbl(""); _lblUnit = Lbl("mm");
        _tbP1 = Tb("", 46); _tbP2 = Tb("", 46);
        _tbP1.TextChanged += OnDrawValueChanged; _tbP2.TextChanged += OnDrawValueChanged;
        _cbStories = new ComboBox { Margin = new Thickness(2), ToolTip = "Như One Story / All Stories của ETABS: vẽ ở tầng đang xem hoặc cùng lúc ở mọi tầng" };
        _cbStories.Items.Add("Một tầng"); _cbStories.Items.Add("Mọi tầng"); _cbStories.SelectedIndex = 0;
        _cbStories.SelectionChanged += (_, _) => _drawSettings.AllStories = _cbStories.SelectedIndex == 1;
        // Một hàng, chiều cao cố định: đổi công cụ không được làm mặt bằng xê dịch dưới con trỏ
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4, 0, 4, 0) };
        foreach (FrameworkElement f in new FrameworkElement[] { _lblP1, _tbP1, _lblP2, _tbP2, _lblUnit, Lbl("Vẽ cho:"), _cbStories }) { f.VerticalAlignment = VerticalAlignment.Center; row.Children.Add(f); }
        return new Border { Child = row, Height = 32, ClipToBounds = true, Background = Theme("Card"), BorderBrush = Theme("Line"), BorderThickness = new Thickness(0, 0, 0, 1) };
    }

    private Menu BuildMenu()
    {
        static MenuItem Item(string text, string key, Action act) { var i = new MenuItem { Header = text, InputGestureText = key, Foreground = Brushes.Black }; i.Click += (_, _) => act(); return i; }
        MenuItem Top(string text, params object[] kids) { var i = new MenuItem { Header = text, Foreground = Theme("Ink") }; foreach (var k in kids) i.Items.Add(k); return i; }
        var m = new Menu { Background = Theme("Header") };
        m.Items.Add(Top("Tệp", Item("Mô hình mới…", "Ctrl+N", NewModel), Item("Mở…", "Ctrl+O", OpenModel), Item("Lưu", "Ctrl+S", () => SaveModel(false)), Item("Lưu thành tệp khác…", "", () => SaveModel(true)),
            new Separator(), Item("Mở lại nhà mẫu 3 tầng", "", OpenSample), new Separator(), Item("Thoát", "Alt+F4", Close)));
        m.Items.Add(Top("Sửa", Item("Hoàn tác", "Ctrl+Z", DoUndo), Item("Làm lại", "Ctrl+Y", DoRedo), new Separator(), Item("Xóa cấu kiện đang chọn", "Del", DeleteSelected),
            Item("Chọn tất cả", "Ctrl+A", SelectAll), Item("Bỏ chọn", "Esc", ClearSelection), new Separator(), Item("Sửa lưới, tầng…", "", EditGrid)));
        m.Items.Add(Top("Vẽ", Tools.Select(t => (object)Item(t.Name, "", () => SetTool(t.Tool))).ToArray()));
        m.Items.Add(Top("Xem", Item("3D", "", () => ViewPreset("3D")), Item("Mặt bằng (nhìn từ trên)", "", () => ViewPreset("Plan")), Item("Mặt đứng", "", () => ViewPreset("Elevation")),
            Item("Zoom toàn bộ", "", () => { ZoomExtentsNow(); _planNeedsFit = true; FitPlanIfNeeded(); })));
        return m;
    }

    // ---------------- chọn công cụ ----------------
    private void SetTool(DrawTool tool)
    {
        if (tool != DrawTool.Select && _ws != Workspace.Model)                             // công cụ vẽ chỉ dùng được ở tab Mô hình
        {
            ShowWorkspace(Workspace.Model);
            if (_ws != Workspace.Model) return;                                            // đang chạy Benchmark nên chưa đổi tab được
        }
        _draw.SetTool(tool);
        foreach (var (t, b) in _toolButtons) b.IsChecked = t == tool;
        FillDrawBar();
        _plan.Focus();                                                                     // để Esc, Enter, Del tác động lên mặt bằng ngay
        _plan.InvalidateVisual();
        SetStatus(tool == DrawTool.Measure ? "Bấm hai điểm trên mặt bằng để lấy khoảng dời dx, dy." : $"{Tools.First(t => t.Tool == tool).Name}: {Tools.First(t => t.Tool == tool).Hint}");
    }

    private void OnEscape()
    {
        if (_draw.Started) { _plan.CancelDraw(); SetStatus("Đã hủy hình đang vẽ."); }
        else if (_draw.Tool != DrawTool.Select) SetTool(DrawTool.Select);
        else ClearSelection();
    }

    /// <summary>Hiện đúng các ô kích thước của công cụ đang dùng: cột/dầm B × H, tường/sàn chiều dày.</summary>
    private void FillDrawBar()
    {
        var s = _drawSettings; string F(double v) => (v * 1000).ToString("0.#", CultureInfo.InvariantCulture);
        (string a, double va, string b, double vb) = _draw.Tool switch
        {
            DrawTool.Column => ("B", s.ColumnB, "H", s.ColumnH),
            DrawTool.Beam => ("B", s.BeamB, "H", s.BeamH),
            DrawTool.Wall or DrawTool.WallOnGrid => ("dày", s.WallThickness, null, 0.0),
            DrawTool.SlabPolygon or DrawTool.SlabRect or DrawTool.SlabBay => ("dày", s.SlabThickness, null, 0.0),
            _ => (null, 0.0, null, 0.0)
        };
        static Visibility V(bool on) => on ? Visibility.Visible : Visibility.Collapsed;
        _fillingBar = true;
        _tbP1.ToolTip = _draw.Tool == DrawTool.Column ? "Cạnh cột theo phương Y" : null; _tbP2.ToolTip = _draw.Tool == DrawTool.Column ? "Cạnh cột theo phương X" : null;
        _lblP1.Text = a ?? ""; _lblP2.Text = b ?? "";
        _tbP1.Text = a == null ? "" : F(va); _tbP2.Text = b == null ? "" : F(vb);
        _lblP1.Visibility = _tbP1.Visibility = _lblUnit.Visibility = V(a != null); _lblP2.Visibility = _tbP2.Visibility = V(b != null);
        _fillingBar = false;
        OnDrawValueChanged(null, null);
    }

    private void OnDrawValueChanged(object sender, TextChangedEventArgs e)
    {
        if (_fillingBar) return;
        bool Read(TextBox tb, double min, double max, out double metres)
        {
            metres = 0; if (tb.Visibility != Visibility.Visible) return true;
            bool ok = TryNum(tb.Text, out double v) && v >= min && v <= max; metres = v / 1000;
            tb.Background = ok ? Brushes.White : Brushes.MistyRose; return ok;
        }
        var s = _drawSettings; bool frame = _draw.Tool is DrawTool.Column or DrawTool.Beam; double max = frame ? 3000 : 2000;
        bool ok1 = Read(_tbP1, 50, max, out double a), ok2 = Read(_tbP2, 50, max, out double b);
        _draw.Blocked = ok1 && ok2 ? null : $"Kích thước phải là số trong khoảng 50 … {max:0} mm: hãy sửa ô màu hồng rồi vẽ tiếp.";
        if (_draw.Blocked != null) return;
        switch (_draw.Tool)
        {
            case DrawTool.Column: s.ColumnB = a; s.ColumnH = b; break;
            case DrawTool.Beam: s.BeamB = a; s.BeamH = b; break;
            case DrawTool.Wall: case DrawTool.WallOnGrid: s.WallThickness = a; break;
            case DrawTool.SlabPolygon: case DrawTool.SlabRect: case DrawTool.SlabBay: s.SlabThickness = a; break;
        }
    }

    // ---------------- kết quả lệnh vẽ ----------------
    private void OnDrawDone(EditOutcome r)
    {
        if (r.Vector is Vec3 v)
        {
            _tbDx.Text = v.X.ToString("0.###", CultureInfo.InvariantCulture); _tbDy.Text = v.Y.ToString("0.###", CultureInfo.InvariantCulture);
            SetTool(DrawTool.Select); SetStatus(r.Message + " Bấm \"Di chuyển\" hoặc \"Sao chép\" để áp dụng.");
            return;
        }
        Commit(r);
    }
}
