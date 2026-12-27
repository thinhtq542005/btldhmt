// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Claude, 27/12/2026, sinh toàn bộ tệp (dải tab theo chủ đề F, A, Biến dạng và quy tắc vùng nào hiện ở tab nào), đã kiểm chứng: build và chụp giao diện từng tab.
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Khuyen.Core.Drawing;

namespace Khuyen;

/// <summary>Các tab ở đầu cửa sổ, mỗi tab ứng với một chủ đề của bài.</summary>
public enum Workspace { Section, Elevation, Plan, Deform }

public partial class MainWindow
{
    private static readonly (Workspace Id, string Topic, string Name, string Hint)[] Workspaces =
    {
        (Workspace.Section, "F", "Mặt cắt", "Kéo thanh cao độ bên trái để dời mặt phẳng cắt; bấm vào hình cắt để chọn cấu kiện."),
        (Workspace.Elevation, "F", "Mặt đứng", "Chọn trục lưới để sinh mặt đứng; lăn chuột để phóng to, kéo chuột phải để dịch."),
        (Workspace.Plan, "A", "Mặt bằng & vẽ", "Chọn công cụ ở cột bên trái để dựng cấu kiện; sửa tham số thì 2D và 3D cùng cập nhật."),
        (Workspace.Deform, "", "Biến dạng", "Kéo thanh trượt k để phóng đại chuyển vị; bật bản đồ màu để xem |u|."),
    };

    private readonly Dictionary<Workspace, RadioButton> _tabs = new();
    private readonly HashSet<Workspace> _needFit = new() { Workspace.Section, Workspace.Elevation, Workspace.Plan };
    private Workspace _ws = Workspace.Section;
    private Grid _main, _rightPane;
    private FrameworkElement _secArea, _elevArea, _planArea, _levelGroup, _split1, _split2, _deformSide, _bottomPane;
    private GridLength _bottomHeight = new(1, GridUnitType.Star);

    private Border BuildTabs()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 5, 8, 0) };
        foreach (var (id, topic, name, hint) in Workspaces)
        {
            var text = new TextBlock();
            if (topic != "") text.Inlines.Add(new System.Windows.Documents.Run(topic + "   ") { FontWeight = FontWeights.Bold });
            text.Inlines.Add(new System.Windows.Documents.Run(name));
            var tab = new RadioButton { Content = text, ToolTip = topic == "" ? $"Minh họa đặc trưng của Đề 1. {hint}" : $"Chủ đề {topic}. {hint}", GroupName = "Workspace", Style = (Style)FindResource("WorkspaceTab") };
            AutomationProperties.SetName(tab, topic == "" ? name : $"{topic} – {name}");
            tab.Checked += (_, _) => ShowWorkspace(id);
            _tabs[id] = tab; row.Children.Add(tab);
        }
        return new Border { Child = row, Background = Theme("Header") };
    }

    /// <summary>Mở một tab. Đây là nơi duy nhất quyết định vùng nào của cửa sổ được hiện.</summary>
    private void ShowWorkspace(Workspace ws)
    {
        if (_tabs[ws].IsChecked != true) { _tabs[ws].IsChecked = true; return; }   // sự kiện Checked của tab sẽ gọi lại hàm này
        if (ws != Workspace.Plan && _draw.Tool != DrawTool.Select) { _draw.Cancel(); SetTool(DrawTool.Select); }   // rời tab vẽ: bỏ hình đang vẽ dở
        _ws = ws;

        static Visibility V(bool on) => on ? Visibility.Visible : Visibility.Collapsed;
        bool deform = ws == Workspace.Deform;
        _secArea.Visibility = V(ws == Workspace.Section);
        _elevArea.Visibility = V(ws == Workspace.Elevation);
        _planArea.Visibility = _levelGroup.Visibility = _pnlModel.Visibility = V(ws == Workspace.Plan);
        _pnlCamera.Visibility = V(ws is Workspace.Section or Workspace.Elevation);

        // Biến dạng: khung 3D chiếm chỗ của bản vẽ, bảng hệ số k nằm bên phải
        _split1.Visibility = _split2.Visibility = _bottomPane.Visibility = V(!deform);
        _deformSide.Visibility = V(deform);
        _main.ColumnDefinitions[0].MinWidth = deform ? 0 : 300;
        _main.ColumnDefinitions[0].Width = deform ? new GridLength(0) : new GridLength(1.25, GridUnitType.Star);
        RowDefinition bottom = _rightPane.RowDefinitions[2];
        if (deform && bottom.Height.Value > 0) _bottomHeight = bottom.Height;
        bottom.MinHeight = deform ? 0 : 110;
        bottom.Height = deform ? new GridLength(0) : _bottomHeight;
        _main.UpdateLayout();                                      // để zoom toàn bộ tính theo cỡ khung nhìn mới

        if (_deformMode != deform) SetMode(deform);
        UpdateCutPlaneVisual();
        FitIfNeeded();
        SetStatus(Workspaces.First(w => w.Id == ws).Hint);
    }

    /// <summary>Canh bản vẽ vừa khung khi tab được mở lần đầu hoặc sau khi lưới, tầng thay đổi; các lần khác giữ mức zoom của người dùng.</summary>
    private void FitIfNeeded() { if (_needFit.Remove(_ws)) FitDrawing(); }

    private void FitDrawing()
    {
        if (_ws == Workspace.Section) _sectionView.FitToContent();
        else if (_ws == Workspace.Elevation) _elevView.FitToContent();
        else if (_ws == Workspace.Plan) _plan.FitToModel();
    }

    private Brush Theme(string key) => (Brush)FindResource("Theme." + key);
}
