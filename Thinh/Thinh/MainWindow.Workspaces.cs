// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 27/12/2026, sinh toàn bộ tệp (dải tab theo chủ đề D, A, C, Biến dạng và quy tắc vùng nào hiện ở tab nào), đã kiểm chứng: build và chụp giao diện từng tab.
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using EtabsMini.Core.Drawing;

namespace btl_thinh_khuyen_tuyen;

/// <summary>Các tab ở đầu cửa sổ, mỗi tab ứng với một chủ đề của bài.</summary>
public enum Workspace { Select, Model, Camera, Deform }

public partial class MainWindow
{
    private static readonly (Workspace Id, string Topic, string Name, string Hint)[] Workspaces =
    {
        (Workspace.Select, "D", "Chọn & bắt điểm", "Rê chuột trên mặt bằng để bắt điểm; kéo sang phải là Window, kéo sang trái là Crossing."),
        (Workspace.Model, "A", "Dựng hình", "Chọn công cụ ở cột bên trái để dựng cấu kiện; sửa tham số thì 2D và 3D cùng cập nhật."),
        (Workspace.Camera, "C", "Camera & giới hạn", "Kéo chuột giữa hoặc phải để xoay, Shift+kéo để dịch, lăn chuột để zoom tại con trỏ."),
        (Workspace.Deform, "", "Biến dạng", "Kéo thanh trượt k để phóng đại chuyển vị; bật bản đồ màu để xem |u|."),
    };

    private readonly Dictionary<Workspace, RadioButton> _tabs = new();
    private Workspace _ws = Workspace.Select;
    private bool _planNeedsFit = true;
    private Grid _main;
    private FrameworkElement _planBox, _split1, _drawStrip, _drawBar, _levelGroup;

    private Border BuildTabs()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 6, 8, 6) };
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
        if (_tabs[ws].IsChecked != true) { _tabs[ws].IsChecked = true; return; }   // sự kiện Checked của tab sẽ gọi lại hàm này
        if (ws != Workspace.Model && _draw.Tool != DrawTool.Select) { _draw.Cancel(); SetTool(DrawTool.Select); }   // rời tab vẽ: bỏ hình đang vẽ dở
        double oldWidth = _vpHost.ActualWidth, oldHeight = _vpHost.ActualHeight;
        _ws = ws;

        static Visibility V(bool on) => on ? Visibility.Visible : Visibility.Collapsed;
        bool plan = ws is Workspace.Select or Workspace.Model, deform = ws == Workspace.Deform;
        _planBox.Visibility = _split1.Visibility = _levelGroup.Visibility = _interactionBar.Visibility = _pnlSelect.Visibility = V(plan);
        _drawStrip.Visibility = _drawBar.Visibility = _pnlEdit.Visibility = V(ws == Workspace.Model);
        _pnlCamera.Visibility = V(ws == Workspace.Camera);
        _pnlDeform.Visibility = V(deform);
        _main.ColumnDefinitions[0].MinWidth = plan ? 260 : 0;                    // không có mặt bằng: 3D chiếm cả bề ngang
        _main.ColumnDefinitions[0].Width = plan ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        _main.UpdateLayout();                                                    // để zoom toàn bộ tính theo cỡ khung nhìn mới
        KeepModelSize(oldWidth, oldHeight);

        if (_deformMode != deform) SetMode(deform);
        FitPlanIfNeeded();
        SetStatus(Workspaces.First(w => w.Id == ws).Hint);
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

    private Brush Theme(string key) => (Brush)FindResource("Theme." + key);
}
