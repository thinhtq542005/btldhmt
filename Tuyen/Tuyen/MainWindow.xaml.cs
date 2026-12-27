// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (cửa sổ chính: trạng thái, làm tươi cảnh, nối các thành phần), đã sửa/kiểm chứng: biên dịch thử với thư viện WPF tham chiếu; chạy thật do sinh viên kiểm trong Visual Studio. 26/12/2026: thêm FitToScreen() và thu kích thước cửa sổ để không tràn màn hình; thêm cập nhật khi lưới/tầng đổi, phím tắt mở/lưu và phím của lệnh vẽ. 27/12/2026: thanh trạng thái đếm đúng mô hình lớn ở tab Hiệu năng.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using System.Windows.Input;
using System.Windows.Threading;
using Tuyen.Core;
using Tuyen.Core.Interaction;

namespace Tuyen;

/// <summary>
/// Cửa sổ chính, chia thành các tệp partial: (Ui) dựng giao diện bằng mã, (View3D) chuột và camera 3D,
/// (Draw) công cụ vẽ, (Actions) chọn và lệnh sửa mô hình, (File) mới/mở/lưu và sửa lưới, (Deform) biến dạng và CSV, (Panels) bảng bên phải, (Performance) hiệu năng, (Workspaces) tab chủ đề và số đo.
/// </summary>
public partial class MainWindow : Window
{
    // ----- mô hình và trạng thái (không phụ thuộc giao diện) -----
    private readonly StructuralModel _model = ModelFactory.CreateHouse3x4();
    private readonly UndoStack _undo = new();
    private readonly ViewLimits _limits = new();
    private readonly HashSet<StructuralElement> _selected = new();
    private readonly OrbitCamera _cam = new();
    private List<FramePlane> _planes;
    private DisplacementField _field;
    private DeformStats _stats;
    private bool _deformMode, _refreshPending, _needZoom = true, _modelChanged;

    // ----- thành phần giao diện (được tạo trong MainWindow.Ui.cs) -----
    private Viewport3D _vp;
    private Grid _vpHost;
    private SceneBuilder _scene;
    private PlanView _plan;

    public MainWindow()
    {
        InitializeComponent();
        FitToScreen();
        _planes = FramePlane.All(_model.Grid);
        _field = DisplacementField.Synthetic(_model);
        _limits.ResetTo(_model);
        InitDrawing();
        BuildUi();
        InitPerformanceMonitor();
        _cam.SetView("3D");
        _model.ElementAdded += _ => OnModelChanged();
        _model.ElementRemoved += _ => OnModelChanged();
        _model.ElementChanged += _ => OnModelChanged();
        _model.StructureChanged += OnStructureChanged;
        PreviewKeyDown += OnWindowKeyDown;
        Closing += (_, e) => { if (!ConfirmDiscard()) e.Cancel = true; };
        UpdateTitle();
        Loaded += (_, _) => { FitPlanIfNeeded(); RefreshAll(); };
    }

    /// <summary>Thu cửa sổ cho vừa vùng làm việc của màn hình rồi canh giữa.
    /// Nếu cửa sổ lớn hơn màn hình thì thanh tiêu đề và nút X bị đẩy ra ngoài mép.</summary>
    private void FitToScreen()
    {
        var wa = SystemParameters.WorkArea;               // đơn vị WPF (DIP), đã trừ thanh Taskbar
        Width = Math.Min(Width, wa.Width * 0.92);
        Height = Math.Min(Height, wa.Height * 0.92);
        MinWidth = Math.Min(MinWidth, Width);
        MinHeight = Math.Min(MinHeight, Height);
        Left = wa.Left + (wa.Width - Width) / 2;
        Top = wa.Top + (wa.Height - Height) / 2;
    }

    private void OnModelChanged() { _modelChanged = true; ScheduleRefresh(); }

    /// <summary>Lưới hoặc tầng vừa đổi (mở tệp, sửa lưới, hoàn tác việc sửa lưới): nạp lại mọi danh sách phụ thuộc vào chúng.</summary>
    private void OnStructureChanged()
    {
        _selected.Clear(); _draw.Cancel();
        _planes = FramePlane.All(_model.Grid);
        if (!_field.IsSynthetic) _note = " Số liệu chuyển vị từ CSV không còn khớp với nút mới nên đã chuyển về số liệu mô phỏng.";
        _field = DisplacementField.Synthetic(_model); _fieldFile = "";
        _limits.Enabled = false; _limits.ResetTo(_model); _chkLimits.IsChecked = false; FillLimitBoxes();
        FillStructureLists();
        _planNeedsFit = true; FitPlanIfNeeded();
        OnModelChanged();
        if (_deformMode) RebuildDeform();
        ZoomExtentsNow();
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
        if (_perfMode) { RebuildPerformanceNow(); return; }
        _selected.RemoveWhere(e => !_model.Elements.Contains(e));
        if (_modelChanged) { _modelChanged = false; if (_field.IsSynthetic) _field = DisplacementField.Synthetic(_model); UpdateTitle(); }
        _scene.RebuildInteractive(_model, _limits, _selected, _renderOpts, !_deformMode);
        if (_deformMode) RebuildDeform(); else _scene.DeformGroup.Children.Clear();
        _plan.Model = _model; _plan.Selected = _selected; _plan.Limits = _limits;
        _plan.InvalidateVisual();
        UpdateProperties(); UpdateStatus(); UpdateHud();
        ApplyCameraNow();
    }

    private void ApplyCameraNow()
    {
        if (_vp == null) return;
        SceneBuilder.ApplyCamera(_vp, _cam);
        if (_perfMode && CurrentOptFlags().UseFrustumCulling)
        {
            var (w, h) = ViewSize();
            _scene.ApplyFrustumCulling(_cam, w, h);
        }
    }

    private (double W, double H) ViewSize() => (Math.Max(_vpHost.ActualWidth, 10), Math.Max(_vpHost.ActualHeight, 10));

    private void ZoomExtentsNow()
    {
        var (w, h) = ViewSize();
        (Vec3 lo, Vec3 hi) = _perfMode && _perfModel != null ? _perfModel.FullBounds()
            : (_deformMode && _stats != null ? (_stats.Min, _stats.Max) : _model.FullBounds());
        _cam.ZoomExtents(lo, hi, w / h);
        ApplyCameraNow();
    }

    private string _note = "";                           // lời nhắc gắn thêm vào thông báo kế tiếp
    private void SetStatus(string text, bool error = false)
    {
        _statusMsg.Text = text + _note; _note = "";
        _statusMsg.Foreground = error ? System.Windows.Media.Brushes.LightSalmon : Theme("Ink");
    }

    private void UpdateStatus()
    {
        var sm = ModelFactory.Summarize(_perfMode && _perfModel != null ? _perfModel : _model);
        _statusModel.Text = FormattableString.Invariant($"Mô hình: {sm.Columns} cột · {sm.Beams} dầm · {sm.Walls} tường · {sm.Slabs} sàn · {sm.Nodes} nút · V = {sm.VolumeTotal:0.00} m³");
        _statusSel.Text = $"Đang chọn: {_selected.Count}";
    }

    private void OnWindowKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) != 0;
        if (ctrl && e.Key is (Key.S or Key.O or Key.N))                  // phím tắt tệp dùng được cả khi đang ở ô nhập
        {
            if (e.Key == Key.S) SaveModel(false); else if (e.Key == Key.O) OpenModel(); else NewModel();
            e.Handled = true; return;
        }
        if (Keyboard.FocusedElement is TextBox && e.Key == Key.Escape) { _plan.Focus(); e.Handled = true; return; }
        if (Keyboard.FocusedElement is TextBox) return;                        // đang gõ số: không bắt các phím còn lại
        if (e.Key == Key.Delete) { DeleteSelected(); e.Handled = true; }
        else if (e.Key == Key.Escape) { OnEscape(); e.Handled = true; }
        else if (e.Key == Key.Enter && _draw.Started) { _plan.FinishDraw(); e.Handled = true; }
        else if (ctrl && e.Key == Key.Z) { DoUndo(); e.Handled = true; }
        else if (ctrl && e.Key == Key.Y) { DoRedo(); e.Handled = true; }
        else if (ctrl && e.Key == Key.A && !_deformMode) { SelectAll(); e.Handled = true; }
    }
}
