// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D (bản mẫu của giảng viên)
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using MiniProject3D.Core;
using MiniProject3D.Core.Interaction;
using MiniProject3D.Core.IO;

namespace MiniProject3D.App;

public partial class MainWindow : Window
{
    private StructuralModel _model = new();
    private UndoStack _undo = new();
    private readonly OrbitCamera _cam = new() { FovH = 60 };
    private SceneBuilder _scene;
    private ToolContext _ctx;
    private ITool _tool;                         // null: công cụ Chọn
    private Point _last, _down;                  // vị trí chuột lần trước / lúc nhấn
    private bool _boxSelecting, _syncing;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            _scene = new SceneBuilder(Viewport);
            SetModel(SampleFrame());
        };
        ViewHost.SizeChanged += (_, _) => { if (_scene != null) SceneBuilder.ApplyCamera(Viewport, _cam); };
    }

    // ------------------------------------------------------------------ mô hình
    private static StructuralModel SampleFrame()
    {
        var m = new StructuralModel();
        m.Grid.X.AddRange(new[] { 0.0, 5, 10 }); m.Grid.Y.AddRange(new[] { 0.0, 4 });
        m.Stories.Add(new Story("T1", 3.3)); m.Stories.Add(new Story("T2", 6.6));
        m.BuildFrameFromGrid(new RectSection(0.3, 0.3), new RectSection(0.22, 0.4));
        return m;
    }

    private void SetModel(StructuralModel m)
    {
        _model = m; _undo = new UndoStack();
        _ctx = new ToolContext { Model = m, Undo = _undo, ShowPreview = mesh => _scene.ShowPreview(mesh), BaseElevation = BaseElevation };
        // Mô hình chỉ phát sự kiện; tầng hiển thị tự cập nhật đúng cấu kiện bị đổi
        m.ElementAdded += e => { _scene.Add(e); RefreshList(); };
        m.ElementRemoved += e => { _scene.Remove(e); RefreshList(); };
        m.ElementChanged += e => { _scene.Update(e); RefreshList(); ShowProperties(); };
        _scene.Rebuild(m);
        StoryBox.ItemsSource = m.Stories.OrderBy(s => s.Elevation).ToList();
        StoryBox.SelectedIndex = m.Stories.Count > 0 ? 0 : -1;
        ToolSelect.IsChecked = true; _tool = null;
        RefreshList(); ShowProperties(); DoZoomExtents();
    }

    private double WorkElevation => (StoryBox.SelectedItem as Story)?.Elevation ?? 0;
    private double BaseElevation()
        => _model.Stories.Select(s => s.Elevation).Where(z => z < WorkElevation - 1e-6).DefaultIfEmpty(0).Max();

    private void RefreshList()
    {
        _syncing = true;
        ElementList.ItemsSource = _model.Elements.Select(e => new ElementRow(e)).ToList();
        foreach (ElementRow r in ElementList.Items) if (_scene.Selected.Contains(r.Element)) ElementList.SelectedItems.Add(r);
        _syncing = false;
        SummaryText.Text = string.Format(CultureInfo.InvariantCulture, "{0} cột, {1} dầm, {2} sàn – {3} nút\nTổng thể tích: {4:0.00} m³",
            _model.Elements.OfType<Column>().Count(), _model.Elements.OfType<Beam>().Count(), _model.Elements.OfType<Slab>().Count(),
            _model.Nodes.Count, _model.TotalVolume);
    }

    private sealed record ElementRow(StructuralElement Element)
    {
        public override string ToString() => $"{Element.TypeName} {Element.Name}";
    }

    // ------------------------------------------------------------------ tệp
    private void NewFrame_Click(object sender, RoutedEventArgs e) => SetModel(SampleFrame());

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Mô hình MiniProject3D (*.json)|*.json" };
        if (dlg.ShowDialog() != true) return;
        try { SetModel(ModelSerializer.Load(dlg.FileName)); StatusText.Text = "Đã mở " + Path.GetFileName(dlg.FileName); }
        catch (Exception ex) when (ex is InvalidDataException or IOException)
        { MessageBox.Show(this, ex.Message, "Không mở được tệp", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "Mô hình MiniProject3D (*.json)|*.json", FileName = "mohinh.json" };
        if (dlg.ShowDialog() != true) return;
        ModelSerializer.Save(_model, dlg.FileName); StatusText.Text = "Đã lưu " + Path.GetFileName(dlg.FileName);
    }

    private void ExportGltf_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "glTF 2.0 (*.gltf)|*.gltf", FileName = "khung.gltf" };
        if (dlg.ShowDialog() != true) return;
        GltfExporter.Export(_model, dlg.FileName); StatusText.Text = "Đã xuất " + Path.GetFileName(dlg.FileName) + " (+ .bin)";
    }

    // ------------------------------------------------------------------ navigation
    private double W => Math.Max(ViewHost.ActualWidth, 1);
    private double H => Math.Max(ViewHost.ActualHeight, 1);
    private void UpdateCamera() => SceneBuilder.ApplyCamera(Viewport, _cam);

    private void DoZoomExtents()
    {
        var (lo, hi) = _model.Bounds();
        _cam.ZoomExtents(lo, hi, W / H); UpdateCamera();
    }
    private void ZoomExtents_Click(object sender, RoutedEventArgs e) => DoZoomExtents();

    private void View_Click(object sender, RoutedEventArgs e)
    {
        _cam.SetView((string)((Button)sender).Tag); DoZoomExtents();
    }

    private void View_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        Point m = e.GetPosition(ViewHost);
        Ray ray = _cam.RayFromPixel(m.X, m.Y, W, H);
        // Điểm dưới con trỏ: giao với mặt phẳng tầng làm việc; không có thì zoom về tâm xoay
        Vec3 p = Picking.HitHorizontalPlane(ray, WorkElevation, out Vec3 hit) && (hit - _cam.Target).Length < 20 * _cam.R ? hit : _cam.Target;
        _cam.ZoomAt(p, e.Delta > 0 ? 0.85 : 1 / 0.85); UpdateCamera();
    }

    // ------------------------------------------------------------------ chuột
    /// <summary>Điểm 3D dưới con trỏ trên mặt phẳng tầng làm việc, đã bắt điểm lưới trục.</summary>
    private bool WorkPoint(Point m, out Vec3 p, out bool snapped)
    {
        snapped = false;
        if (!Picking.HitHorizontalPlane(_cam.RayFromPixel(m.X, m.Y, W, H), WorkElevation, out p)) return false;
        double tol = 12 * _cam.MetersPerPixel(W);                // ngưỡng 12 pixel đổi ra mét
        p = Picking.SnapToGrid(p, _model.Grid, tol, out snapped);
        return true;
    }

    private void View_MouseDown(object sender, MouseButtonEventArgs e)
    {
        ViewHost.Focus(); ViewHost.CaptureMouse();
        _last = _down = e.GetPosition(ViewHost);
        if (e.ChangedButton != MouseButton.Left) return;
        if (_tool == null) { _boxSelecting = true; return; }
        if (e.ClickCount == 2) { _tool.Finish(); StatusText.Text = _tool.Hint; return; }
        if (WorkPoint(_down, out Vec3 p, out _)) { _tool.OnMouseDown(p); StatusText.Text = _tool.Hint; }
    }

    private void View_MouseMove(object sender, MouseEventArgs e)
    {
        Point m = e.GetPosition(ViewHost);
        double dx = m.X - _last.X, dy = m.Y - _last.Y; _last = m;
        if (e.MiddleButton == MouseButtonState.Pressed)
        {
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) _cam.Pan(dx, dy, W); else _cam.Orbit(dx, dy);
            UpdateCamera(); return;
        }
        if (WorkPoint(m, out Vec3 p, out bool snapped))
        {
            CoordText.Text = string.Format(CultureInfo.InvariantCulture, "x = {0,7:0.000}  y = {1,7:0.000}  z = {2,6:0.000} m{3}", p.X, p.Y, p.Z, snapped ? "  [bắt điểm]" : "");
            _tool?.OnMouseMove(p);
        }
        else CoordText.Text = "tia không cắt mặt phẳng tầng";
        if (_boxSelecting && e.LeftButton == MouseButtonState.Pressed && (Math.Abs(m.X - _down.X) > 4 || Math.Abs(m.Y - _down.Y) > 4))
        {
            bool crossing = m.X < _down.X;                       // kéo phải → trái: crossing
            SelRect.Visibility = Visibility.Visible;
            SelRect.Stroke = crossing ? Brushes.Green : Brushes.RoyalBlue;
            SelRect.StrokeDashArray = crossing ? new DoubleCollection { 4, 3 } : null;
            SelRect.Fill = new SolidColorBrush(crossing ? Color.FromArgb(40, 0, 160, 0) : Color.FromArgb(40, 30, 100, 220));
            Canvas.SetLeft(SelRect, Math.Min(m.X, _down.X)); Canvas.SetTop(SelRect, Math.Min(m.Y, _down.Y));
            SelRect.Width = Math.Abs(m.X - _down.X); SelRect.Height = Math.Abs(m.Y - _down.Y);
        }
    }

    private void View_MouseUp(object sender, MouseButtonEventArgs e)
    {
        ViewHost.ReleaseMouseCapture();
        if (e.ChangedButton != MouseButton.Left || !_boxSelecting) return;
        _boxSelecting = false;
        Point m = e.GetPosition(ViewHost);
        bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
        var result = new HashSet<StructuralElement>(ctrl ? _scene.Selected : Enumerable.Empty<StructuralElement>());
        if (SelRect.Visibility == Visibility.Visible)
        {
            SelRect.Visibility = Visibility.Collapsed;
            bool crossing = m.X < _down.X;
            foreach (var (el, mesh) in _scene.MeshOf)
                if (Picking.InSelectionBox(_cam, mesh, W, H, _down.X, _down.Y, m.X, m.Y, crossing)) result.Add(el);
        }
        else
        {
            // Hit test tự cài đặt: tia – hộp bao – tam giác, lấy cấu kiện gần nhất
            StructuralElement hit = Picking.PickElement(_cam.RayFromPixel(m.X, m.Y, W, H), _scene.MeshOf.Select(kv => (kv.Key, kv.Value)));
            if (hit != null) { if (ctrl && result.Contains(hit)) result.Remove(hit); else result.Add(hit); }
        }
        _scene.SetSelection(result); RefreshList(); ShowProperties();
    }

    // ------------------------------------------------------------------ công cụ, phím
    private void Tool_Checked(object sender, RoutedEventArgs e)
    {
        if (_ctx == null) return;
        _tool?.Cancel();
        _tool = sender == ToolColumn ? new ColumnTool(_ctx) : sender == ToolBeam ? new BeamTool(_ctx) : sender == ToolSlab ? new SlabTool(_ctx) : null;
        StatusText.Text = _tool?.Hint ?? "Chọn: click, Ctrl + click, hoặc kéo khung";
    }

    private void StoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _tool?.Cancel();

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.OriginalSource is TextBox) return;
        if (e.Key == Key.Escape) { _tool?.Cancel(); if (_tool == null) { _scene.SetSelection(Array.Empty<StructuralElement>()); RefreshList(); ShowProperties(); } }
        else if (e.Key == Key.Enter) _tool?.Finish();
        else if (e.Key == Key.Delete) Delete_Click(sender, e);
        else if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control) Undo_Click(sender, e);
        else if (e.Key == Key.Y && Keyboard.Modifiers == ModifierKeys.Control) Redo_Click(sender, e);
        if (_tool != null) StatusText.Text = _tool.Hint;
    }

    private void Undo_Click(object sender, RoutedEventArgs e) { _undo.Undo(); ShowProperties(); }
    private void Redo_Click(object sender, RoutedEventArgs e) { _undo.Redo(); ShowProperties(); }
    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        foreach (StructuralElement el in _scene.Selected.ToList()) _undo.Do(new RemoveElementCommand(_model, el));
        ShowProperties();
    }

    // ------------------------------------------------------------------ bảng thuộc tính
    private void ElementList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_syncing) return;
        _scene.SetSelection(ElementList.SelectedItems.Cast<ElementRow>().Select(r => r.Element)); ShowProperties();
    }

    private void ShowProperties()
    {
        StructuralElement e = _scene.Selected.Count == 1 ? _scene.Selected.First() : null;
        var inv = CultureInfo.InvariantCulture;
        PropName.Text = e?.Name ?? (_scene.Selected.Count > 1 ? $"({_scene.Selected.Count} cấu kiện)" : "");
        PropName.IsEnabled = PropSection.IsEnabled = e != null;
        PropType.Text = e?.TypeName ?? "";
        PropMaterial.Text = e?.Material.Name ?? "";
        PropSection.Text = e switch { Beam b => b.Section.Name, Column c => c.Section.Name, Slab s => "dày " + (s.Thickness * 1000).ToString("0", inv), _ => "" };
        PropSection.IsEnabled = e is Beam or Column;
        PropLength.Text = e switch { Beam b => b.Length.ToString("0.000 m", inv), Column c => c.Length.ToString("0.000 m", inv), Slab s => s.Area.ToString("0.00 m²", inv), _ => "" };
        double vol = _scene.Selected.Sum(x => x.Volume), wt = _scene.Selected.Sum(x => x.Weight);
        PropVolume.Text = _scene.Selected.Count > 0 ? vol.ToString("0.000 m³", inv) : "";
        PropWeight.Text = _scene.Selected.Count > 0 ? wt.ToString("0 kg", inv) : "";
    }

    private void PropName_LostFocus(object sender, RoutedEventArgs e)
    {
        if (_scene.Selected.Count != 1) return;
        StructuralElement el = _scene.Selected.First();
        if (el.Name == PropName.Text) return;
        el.Name = PropName.Text; RefreshList();
    }

    private void PropSection_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || _scene.Selected.Count != 1) return;
        StructuralElement el = _scene.Selected.First();
        try { _undo.Do(new ChangeSectionCommand(_model, el, SectionFactory.Parse(PropSection.Text))); StatusText.Text = "Đã đổi tiết diện " + el.Name; }
        catch (FormatException ex) { StatusText.Text = ex.Message; }
        e.Handled = true;
    }
}
