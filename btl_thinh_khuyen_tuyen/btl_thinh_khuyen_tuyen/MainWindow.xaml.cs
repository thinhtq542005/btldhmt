// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Sinh viên: [ĐIỀN HỌ TÊN – MSSV]
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (cửa sổ chính: trạng thái, làm tươi cảnh, nối các thành phần), đã sửa/kiểm chứng: biên dịch thử với thư viện WPF tham chiếu; chạy thật do sinh viên kiểm trong Visual Studio.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using System.Windows.Input;
using System.Windows.Threading;
using EtabsMini.Core;
using EtabsMini.Core.Interaction;

namespace btl_thinh_khuyen_tuyen;

/// <summary>
/// Cửa sổ chính, chia thành các tệp partial: (Ui) dựng giao diện bằng mã, (View3D) chuột và camera 3D,
/// (Actions) chọn, lệnh sửa mô hình, biến dạng, giới hạn hiển thị, CSV.
/// </summary>
public partial class MainWindow : Window
{
    // ----- mô hình và trạng thái (không phụ thuộc giao diện) -----
    private readonly StructuralModel _model = ModelFactory.CreateHouse3x4();
    private readonly UndoStack _undo = new();
    private readonly ViewLimits _limits = new();
    private readonly HashSet<StructuralElement> _selected = new();
    private readonly OrbitCamera _cam = new();
    private readonly List<FramePlane> _planes;
    private DisplacementField _field;
    private DeformStats _stats;
    private bool _deformMode, _wireframe, _showGrid = true, _refreshPending, _needZoom = true;

    // ----- thành phần giao diện (được tạo trong MainWindow.Ui.cs) -----
    private Viewport3D _vp;
    private Grid _vpHost;
    private SceneBuilder _scene;
    private PlanView _plan;

    public MainWindow()
    {
        InitializeComponent();
        _planes = FramePlane.All(_model.Grid);
        _field = DisplacementField.Synthetic(_model);
        _limits.ResetTo(_model);
        BuildUi();
        _cam.SetView("3D");
        _model.ElementAdded += _ => ScheduleRefresh();
        _model.ElementRemoved += _ => ScheduleRefresh();
        _model.ElementChanged += _ => ScheduleRefresh();
        PreviewKeyDown += OnWindowKeyDown;
        Loaded += (_, _) => { _plan.FitToModel(); RefreshAll(); };
    }

    /// <summary>Gộp nhiều thay đổi liên tiếp (ví dụ đổi tiết diện 60 cột) thành một lần dựng lại cảnh.</summary>
    private void ScheduleRefresh()
    {
        if (_refreshPending) return;
        _refreshPending = true;
        Dispatcher.BeginInvoke(new Action(() => { _refreshPending = false; RefreshAll(); }), DispatcherPriority.Background);
    }

    private void RefreshAll()
    {
        if (_scene == null) return;
        _selected.RemoveWhere(e => !_model.Elements.Contains(e));
        _scene.Rebuild(_model, _limits, _selected, _wireframe, !_deformMode, _showGrid);
        if (_deformMode) RebuildDeform(); else _scene.DeformGroup.Children.Clear();
        _plan.Model = _model; _plan.Selected = _selected; _plan.Limits = _limits;
        _plan.InvalidateVisual();
        UpdateProperties(); UpdateStatus();
        ApplyCameraNow();
    }

    private void ApplyCameraNow()
    {
        if (_vp == null) return;
        SceneBuilder.ApplyCamera(_vp, _cam);
    }

    private (double W, double H) ViewSize() => (Math.Max(_vpHost.ActualWidth, 10), Math.Max(_vpHost.ActualHeight, 10));

    private void ZoomExtentsNow()
    {
        var (w, h) = ViewSize();
        (Vec3 lo, Vec3 hi) = _deformMode && _stats != null ? (_stats.Min, _stats.Max) : _model.Bounds();
        _cam.ZoomExtents(lo, hi, w / h);
        ApplyCameraNow();
    }

    private void SetStatus(string text, bool error = false)
    {
        _statusMsg.Text = text;
        _statusMsg.Foreground = error ? System.Windows.Media.Brushes.Firebrick : System.Windows.Media.Brushes.Black;
    }

    private void UpdateStatus()
    {
        var sm = ModelFactory.Summarize(_model);
        _statusModel.Text = FormattableString.Invariant($"Mô hình: {sm.Columns} cột · {sm.Beams} dầm · {sm.Slabs} sàn · {sm.Nodes} nút · V = {sm.VolumeTotal:0.00} m³");
        _statusSel.Text = $"Đang chọn: {_selected.Count}";
    }

    private void OnWindowKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (Keyboard.FocusedElement is TextBox) return;                        // đang gõ số: không bắt phím tắt
        bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) != 0;
        if (e.Key == Key.Delete) { DeleteSelected(); e.Handled = true; }
        else if (e.Key == Key.Escape) { _plan.CancelDraw(); ClearSelection(); e.Handled = true; }
        else if (ctrl && e.Key == Key.Z) { DoUndo(); e.Handled = true; }
        else if (ctrl && e.Key == Key.Y) { DoRedo(); e.Handled = true; }
        else if (ctrl && e.Key == Key.A && !_deformMode) { SelectAll(); e.Handled = true; }
    }
}
