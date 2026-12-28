// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Claude, 27/12/2026, sinh toàn bộ tệp (dải tab theo chủ đề B, E, A, Biến dạng; hàng ô số đo; 4 nút chế độ hiển thị; dải 5 giai đoạn đường ống đồ họa), đã kiểm chứng: build và chụp giao diện từng tab.
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using Tuyen.Core.Drawing;
using Tuyen.Core.Pipeline;

namespace Tuyen;

/// <summary>Các tab ở đầu cửa sổ, mỗi tab ứng với một chủ đề của bài.</summary>
public enum Workspace { Display, Performance, Model, Deform }

public partial class MainWindow
{
    private static readonly (Workspace Id, string Topic, string Name, string Hint)[] Workspaces =
    {
        (Workspace.Display, "B", "Hiển thị", "Bấm 4 nút dưới khung 3D để đổi chế độ hiển thị."),
        (Workspace.Performance, "E", "Hiệu năng", "Bật/tắt 3 tối ưu và xoay camera để đo FPS trên mô hình 5.000–20.000 cấu kiện."),
        (Workspace.Model, "A", "Mô hình", "Chọn công cụ ở cột bên trái để dựng cấu kiện; sửa tham số thì 2D và 3D cùng cập nhật."),
        (Workspace.Deform, "", "Biến dạng", "Kéo thanh trượt k để phóng đại chuyển vị; bật bản đồ màu để xem |u|."),
    };

    private static readonly (DisplayStyle Style, string Name, string Hint)[] Styles =
    {
        (DisplayStyle.Wireframe, "Wireframe", "Khung dây: chỉ vẽ trục thanh và biên sàn"),
        (DisplayStyle.HiddenLine, "Hidden Line", "Khử nét khuất bằng Z-Buffer"),
        (DisplayStyle.Shaded, "Shaded", "Đùn khối và chiếu sáng Lambert"),
        (DisplayStyle.Realistic, "Realistic", "Phong: phản chiếu, 2 đèn, sàn trong suốt"),
    };

    private readonly Dictionary<Workspace, RadioButton> _tabs = new();
    private readonly Dictionary<DisplayStyle, ToggleButton> _styleButtons = new();
    private readonly Dictionary<string, TextBlock> _metric = new();
    private Workspace _ws = Workspace.Display;
    private bool _planNeedsFit = true;
    private Grid _main;
    private FrameworkElement _levelGroup, _metricRow, _styleBar, _pipelineBar;

    private Border BuildTabs()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 6, 0) };
        foreach (var (id, topic, name, hint) in Workspaces)
        {
            var text = new TextBlock();
            if (topic != "") text.Inlines.Add(new Run(topic + "   ") { FontWeight = FontWeights.Bold });
            text.Inlines.Add(new Run(name));
            var tab = new RadioButton
            {
                Content = text, GroupName = "Workspace", Style = (Style)FindResource("WorkspaceTab"),
                ToolTip = topic == "" ? $"Minh họa đặc trưng của Đề 1. {hint}" : $"Chủ đề {topic}. {hint}"
            };
            AutomationProperties.SetName(tab, topic == "" ? name : $"{topic} – {name}");
            tab.Checked += (_, _) => ShowWorkspace(id);
            _tabs[id] = tab; row.Children.Add(tab);
        }
        return new Border { Child = row, Background = Theme("Header"), BorderBrush = Theme("Line"), BorderThickness = new Thickness(0, 0, 0, 1) };
    }

    /// <summary>Mở một tab. Đây là nơi duy nhất quyết định vùng nào của cửa sổ được hiện.</summary>
    private void ShowWorkspace(Workspace ws)
    {
        if (_benchRunning && ws != _ws)                                          // đang đo tự động: đổi cảnh giữa chừng sẽ làm sai số đo
        {
            _tabs[_ws].IsChecked = true;
            SetStatus("Đang chạy Benchmark, hãy đợi đo xong rồi đổi tab.", true);
            return;
        }
        if (_tabs[ws].IsChecked != true) { _tabs[ws].IsChecked = true; return; }   // sự kiện Checked của tab sẽ gọi lại hàm này
        if (ws != Workspace.Model && _draw.Tool != DrawTool.Select) { _draw.Cancel(); SetTool(DrawTool.Select); }   // rời tab vẽ: bỏ hình đang vẽ dở
        double oldWidth = _vpHost.ActualWidth, oldHeight = _vpHost.ActualHeight;
        _ws = ws;

        static Visibility V(bool on) => on ? Visibility.Visible : Visibility.Collapsed;
        bool model = ws == Workspace.Model, perf = ws == Workspace.Performance, deform = ws == Workspace.Deform;
        _planBox.Visibility = _split1.Visibility = _levelGroup.Visibility = _pnlModel.Visibility = V(model);
        _pipelineBar.Visibility = _pnlDisplay.Visibility = V(ws == Workspace.Display);
        _metricRow.Visibility = V(ws == Workspace.Display || perf);
        _pnlPerf.Visibility = V(perf);
        _pnlDeform.Visibility = V(deform);
        _styleBar.Visibility = V(ws is Workspace.Display or Workspace.Model);      // cảnh 5.000+ cấu kiện không vẽ được Hidden Line
        _main.ColumnDefinitions[0].MinWidth = model ? 260 : 0;                   // không có mặt bằng: 3D chiếm cả bề ngang
        _main.ColumnDefinitions[0].Width = model ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        _main.UpdateLayout();                                                    // để zoom toàn bộ tính theo cỡ khung nhìn mới

        SetStatus(Workspaces.First(w => w.Id == ws).Hint);
        bool leavingPerf = _perfMode && !perf;
        if (perf != _perfMode) SetPerfMode(perf);
        if (!perf && (leavingPerf || deform != _deformMode)) SetMode(deform);
        else if (!perf) KeepModelSize(oldWidth, oldHeight);
        FitPlanIfNeeded();
    }

    /// <summary>FOV của camera tính theo bề ngang, nên khung 3D rộng ra thì hình phình theo và bị cắt mép.
    /// Dời camera để hình luôn chiếm cùng một phần cạnh ngắn của khung.</summary>
    private void KeepModelSize(double oldWidth, double oldHeight)
    {
        double w = _vpHost.ActualWidth, h = _vpHost.ActualHeight;
        if (Math.Min(oldWidth, oldHeight) < 10 || Math.Min(w, h) < 10) return;
        double f = w / oldWidth * Math.Min(oldWidth, oldHeight) / Math.Min(w, h);
        _cam.R *= f; _cam.OrthoWidth *= f;
        ApplyCameraNow();
    }

    /// <summary>Canh mặt bằng vừa khung sau khi lưới, tầng thay đổi; nếu mặt bằng đang ẩn thì đợi đến khi nó hiện.</summary>
    private void FitPlanIfNeeded()
    {
        if (!_planNeedsFit || _planBox.Visibility != Visibility.Visible) return;
        _planNeedsFit = false; _plan.FitToModel();
    }

    // ---------------- hàng ô số đo ----------------
    private UniformGrid BuildMetricRow()
    {
        var g = new UniformGrid { Rows = 1, Margin = new Thickness(6, 6, 6, 0) };
        foreach (var (key, label, tip) in new[]
        {
            ("fps", "FPS", "Trung bình trượt 30 khung hình"), ("frame", "ms / khung", "Thời gian một khung hình"), ("build", "Build (ms)", "Thời gian dựng lại cảnh lần gần nhất"),
            ("calls", "Draw calls", "Số lần gọi vẽ"), ("shown", "Cấu kiện vẽ", "Số cấu kiện đang được vẽ"), ("culled", "Culled", "Tỉ lệ cấu kiện bị loại vì nằm ngoài khối nhìn"),
            ("tris", "Tam giác", "Số tam giác đang vẽ"), ("ram", "RAM (MB)", "Bộ nhớ quản lý của .NET")
        })
        {
            var value = new TextBlock { Text = "–", FontSize = 18, FontWeight = FontWeights.SemiBold, Foreground = Theme(key == "fps" ? "Accent" : "Ink"), TextTrimming = TextTrimming.CharacterEllipsis };
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = label, FontSize = 11, Foreground = Theme("Muted") });
            sp.Children.Add(value);
            _metric[key] = value;
            g.Children.Add(new Border { Child = sp, ToolTip = tip, Background = Theme("Card"), BorderBrush = Theme("Line"), BorderThickness = new Thickness(1), Padding = new Thickness(9, 4, 6, 5), Margin = new Thickness(0, 0, 4, 0) });
        }
        return g;
    }

    private void UpdateHud()
    {
        if (_scene == null || _metric.Count == 0 || _metricRow.Visibility != Visibility.Visible) return;
        var m = _scene.LastMetrics; var ic = CultureInfo.InvariantCulture;
        _metric["fps"].Text = _fps.CurrentFps.ToString("0.0", ic);
        _metric["frame"].Text = _fps.CurrentFrameMs.ToString("0.0", ic);
        _metric["build"].Text = m.BuildMs.ToString("0.0", ic);
        _metric["calls"].Text = m.DrawCalls.ToString("N0");
        _metric["shown"].Text = m.VisibleElements.ToString("N0");
        _metric["shown"].ToolTip = $"{m.VisibleElements:N0} trên tổng số {m.TotalElements:N0} cấu kiện";
        _metric["culled"].Text = m.CulledPercent.ToString("0.0", ic) + "%";
        _metric["tris"].Text = m.TrianglesDrawn.ToString("N0");
        _metric["ram"].Text = _fps.MemoryMb.ToString("0.0", ic);
    }

    // ---------------- 4 chế độ hiển thị ----------------
    private UniformGrid BuildStyleBar()
    {
        var g = new UniformGrid { Rows = 1, Margin = new Thickness(-2, 4, -2, 0) };
        foreach (var (style, name, hint) in Styles)
        {
            var b = new ToggleButton { Content = name, ToolTip = hint, Focusable = false, Padding = new Thickness(1, 6, 1, 6), Margin = new Thickness(2) };
            b.Click += (_, _) => SetDisplayStyle(style);
            _styleButtons[style] = b; g.Children.Add(b);
        }
        return g;
    }

    private void SetDisplayStyle(DisplayStyle style)
    {
        foreach (var (s, b) in _styleButtons) b.IsChecked = s == style;
        if (_benchRunning || _renderOpts.Style == style) { foreach (var (s, b) in _styleButtons) b.IsChecked = s == _renderOpts.Style; return; }
        _renderOpts.Style = style;
        RefreshPipelineStagePanel();
        RebuildActiveScene();
    }

    // ---------------- dải 5 giai đoạn đường ống đồ họa ----------------
    private Border BuildPipelineBar()
    {
        _pipelineStages = new UniformGrid { Rows = 1, Margin = new Thickness(6, 5, 2, 6) };
        RefreshPipelineStagePanel();
        return new Border { Child = _pipelineStages, Background = Theme("Header"), BorderBrush = Theme("Line"), BorderThickness = new Thickness(0, 1, 0, 0) };
    }

    private void RefreshPipelineStagePanel()
    {
        if (_pipelineStages == null) return;
        _pipelineStages.Children.Clear();
        foreach (PipelineStageInfo st in DisplayPipeline.GetStages(_renderOpts.Style))
        {
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = (st.Active ? "● " : "○ ") + st.Stage, FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = Theme(st.Active ? "Accent" : "Muted"), TextTrimming = TextTrimming.CharacterEllipsis });
            sp.Children.Add(new TextBlock { Text = st.Detail, FontSize = 11, TextWrapping = TextWrapping.Wrap, Foreground = Theme(st.Active ? "Ink" : "Muted") });
            _pipelineStages.Children.Add(new Border
            {
                Child = sp, ToolTip = st.Active ? "Đang chạy" : "Đang bỏ qua", Background = st.Active ? Theme("Card") : Brushes.Transparent,
                BorderBrush = Theme(st.Active ? "Accent" : "Line"), BorderThickness = new Thickness(0, 2, 0, 0), Padding = new Thickness(8, 4, 6, 5), Margin = new Thickness(0, 0, 4, 0)
            });
        }
    }

    private Brush Theme(string key) => (Brush)FindResource("Theme." + key);
}
