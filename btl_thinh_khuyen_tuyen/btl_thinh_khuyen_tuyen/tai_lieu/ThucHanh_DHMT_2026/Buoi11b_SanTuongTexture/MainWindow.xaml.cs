// Học phần Đồ họa máy tính (HUCE) – Lab 11b: sàn, tường và thư viện texture
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab11b_SanTuongTexture;

public partial class MainWindow : Window
{
    private readonly RoomModel _room = new();
    private List<TextureMaterial> _library = new();
    private readonly Dictionary<Part, TextureMaterial> _assign = new();     // phần → vật liệu đang gán
    private readonly Dictionary<GeometryModel3D, Part> _partOf = new();     // để biết bấm chuột trúng phần nào
    private string _folder;
    private bool _ready;

    // Camera quỹ đạo quanh tâm phòng
    private double _theta = -1.2, _phi = 0.55, _r = 14;
    private Point _last;

    // Vật liệu mặc định cho từng phần: tìm theo tên tệp (không phân biệt hoa thường)
    private static readonly Dictionary<Part, string> DefaultFile = new()
    {
        [Part.FloorTop] = "gach_lat", [Part.SlabEdge] = "be_tong", [Part.WallOutside] = "gach_xay",
        [Part.WallInside] = "son_tuong", [Part.WallEdge] = "be_tong"
    };

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            LoadLibrary(MaterialLibrary.FindDefaultFolder(), keepAssignment: false);
            _ready = true;
            BuildScene();
        };
    }

    private IEnumerable<ComboBox> SlotBoxes => new[] { CbFloorTop, CbSlabEdge, CbWallOutside, CbWallInside, CbWallEdge };
    private static Part PartOf(ComboBox cb) => Enum.Parse<Part>((string)cb.Tag);

    // ================================================================ 1. THƯ VIỆN
    private void LoadLibrary(string folder, bool keepAssignment)
    {
        _folder = folder;
        var log = new List<string>();
        var old = _assign.ToDictionary(kv => kv.Key, kv => kv.Value?.File);
        _library = MaterialLibrary.Load(folder, log);

        FolderText.Text = "Thư mục: " + folder;
        LogText.Text = string.Join("\n", log);
        LibList.ItemsSource = _library;

        bool was = _ready; _ready = false;          // tránh dựng lại cảnh 5 lần khi đổ dữ liệu vào 5 ComboBox
        foreach (ComboBox cb in SlotBoxes)
        {
            Part p = PartOf(cb);
            cb.ItemsSource = _library;
            string want = keepAssignment && old.TryGetValue(p, out var f) ? f : null;
            TextureMaterial m = _library.FirstOrDefault(x => want != null && x.File.Equals(want, StringComparison.OrdinalIgnoreCase))
                ?? _library.FirstOrDefault(x => Path.GetFileNameWithoutExtension(x.File).Equals(DefaultFile[p], StringComparison.OrdinalIgnoreCase))
                ?? _library.FirstOrDefault();
            cb.SelectedItem = m;
            _assign[p] = m;
        }
        if (_library.Count > 0) LibList.SelectedIndex = 0;
        _ready = was;
    }

    private void Folder_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new Microsoft.Win32.OpenFolderDialog { Title = "Chọn thư mục chứa ảnh texture", InitialDirectory = _folder };
        if (dlg.ShowDialog(this) != true) return;
        LoadLibrary(dlg.FolderName, keepAssignment: true);
        BuildScene();
    }

    private void Reload_Click(object sender, RoutedEventArgs e)
    {
        LoadLibrary(_folder, keepAssignment: true);
        BuildScene();
    }

    private void Explorer_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(_folder)) Process.Start(new ProcessStartInfo("explorer.exe", $"\"{_folder}\"") { UseShellExecute = true });
    }

    private void Lib_Selection(object sender, SelectionChangedEventArgs e) => ShowInfo();

    // ================================================================ 2. GÁN VẬT LIỆU
    private void Assign_Changed(object sender, SelectionChangedEventArgs e)
    {
        var cb = (ComboBox)sender;
        _assign[PartOf(cb)] = cb.SelectedItem as TextureMaterial;
        if (_ready) ApplyMaterials();
    }

    private void Option_Click(object sender, RoutedEventArgs e) => BuildScene();
    private void Size_Changed(object sender, RoutedPropertyChangedEventArgs<double> e) => BuildScene();

    // ================================================================ DỰNG CẢNH
    private void BuildScene()
    {
        if (!_ready) return;
        _room.Length = SLength.Value; _room.Width = SWidth.Value; _room.Height = SHeight.Value;
        _room.WallThickness = SThick.Value; _room.WithOpenings = ChkOpenings.IsChecked == true;

        // Bước 1: hình học. Mỗi phần một lưới (UV tính bằng mét)
        Dictionary<Part, MeshGeometry3D> meshes = _room.BuildMeshes();

        // Bước 2: mỗi lưới một GeometryModel3D; vật liệu gán ở ApplyMaterials()
        _partOf.Clear();
        var group = new Model3DGroup();
        foreach (var (part, mesh) in meshes)
        {
            var gm = new GeometryModel3D { Geometry = mesh };
            _partOf[gm] = part;
            group.Children.Add(gm);
        }

        View3D.Children.Clear();
        View3D.Children.Add(new ModelVisual3D { Content = Lights() });
        View3D.Children.Add(new ModelVisual3D { Content = group });
        ApplyMaterials();
        UpdateCamera();
    }

    /// <summary>Đổi vật liệu không cần dựng lại lưới: chỉ thay thuộc tính Material của từng GeometryModel3D.</summary>
    private void ApplyMaterials()
    {
        bool byMetre = ChkMetre.IsChecked == true;
        var cache = new Dictionary<TextureMaterial, Material>();     // nhiều phần cùng vật liệu → dùng chung một đối tượng
        foreach (var (gm, part) in _partOf)
        {
            Material mat;
            if (_assign.TryGetValue(part, out var tm) && tm?.Image != null)
            {
                if (!cache.TryGetValue(tm, out mat)) cache[tm] = mat = MaterialLibrary.CreateMaterial(tm, byMetre);
            }
            else mat = new DiffuseMaterial(Brushes.LightGray);       // thư viện trống: vẫn thấy hình
            gm.Material = mat;
        }
        ShowInfo();
    }

    private static Model3DGroup Lights()
    {
        var g = new Model3DGroup();
        g.Children.Add(new AmbientLight(Color.FromRgb(90, 90, 90)));
        g.Children.Add(new DirectionalLight(Color.FromRgb(205, 200, 190), new Vector3D(-1, 2, -3)));
        g.Children.Add(new DirectionalLight(Color.FromRgb(70, 75, 85), new Vector3D(2, -1, -1)));
        return g;
    }

    // ================================================================ CAMERA, CHUỘT
    private void UpdateCamera()
    {
        var target = new Point3D(_room.Length / 2, _room.Width / 2, _room.Height / 3);
        var eye = target + new Vector3D(_r * Math.Cos(_phi) * Math.Cos(_theta), _r * Math.Cos(_phi) * Math.Sin(_theta), _r * Math.Sin(_phi));
        View3D.Camera = new PerspectiveCamera(eye, target - eye, new Vector3D(0, 0, 1), 45)
        { NearPlaneDistance = 0.05, FarPlaneDistance = 300 };
    }

    private void View_MouseDown(object sender, MouseButtonEventArgs e) => _last = e.GetPosition(this);

    private void View_MouseMove(object sender, MouseEventArgs e)
    {
        Point m = e.GetPosition(this);
        if (e.RightButton == MouseButtonState.Pressed)
        {
            _theta -= (m.X - _last.X) * 0.007;
            _phi = Math.Clamp(_phi + (m.Y - _last.Y) * 0.007, -0.3, 1.5);
            UpdateCamera();
        }
        _last = m;
    }

    private void View_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        _r = Math.Clamp(_r * (e.Delta > 0 ? 0.9 : 1 / 0.9), 2, 80);
        UpdateCamera();
    }

    /// <summary>Bấm chuột trái vào một mặt → tìm GeometryModel3D trúng tia chuột → gán vật liệu đang chọn trong thư viện.</summary>
    private void View_LeftUp(object sender, MouseButtonEventArgs e)
    {
        if (LibList.SelectedItem is not TextureMaterial chosen) return;
        Part? hit = null;
        VisualTreeHelper.HitTest(View3D, null, r =>
        {
            if (r is RayMeshGeometry3DHitTestResult h && h.ModelHit is GeometryModel3D gm && _partOf.TryGetValue(gm, out Part p))
            {
                hit = p;
                return HitTestResultBehavior.Stop;            // kết quả đầu tiên là mặt gần camera nhất
            }
            return HitTestResultBehavior.Continue;
        }, new PointHitTestParameters(e.GetPosition(View3D)));

        if (hit is Part part)
        {
            SlotBoxes.First(cb => PartOf(cb) == part).SelectedItem = chosen;   // kích hoạt Assign_Changed
            LogText.Text = $"Đã gán \"{chosen.Name}\" cho: {RoomModel.PartName(part)}";
        }
    }

    // ================================================================ THÔNG TIN
    private void ShowInfo()
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new System.Text.StringBuilder();
        if (LibList.SelectedItem is TextureMaterial m && m.Image != null)
        {
            Wall front = _room.Walls.FirstOrDefault();
            double len = front == null ? 0 : front.Length + front.ExtendStart + front.ExtendEnd;
            sb.AppendLine($"Đang chọn: {m.Name}");
            sb.AppendLine($"Tệp: {m.File}  ({m.Image.PixelWidth}×{m.Image.PixelHeight} px)");
            sb.AppendLine(string.Format(inv, "Một ảnh phủ: {0:0.##} × {1:0.##} m", m.TileWidth, m.TileHeight));
            sb.AppendLine(string.Format(inv, "Mật độ: {0:0} px/m theo u", m.Image.PixelWidth / m.TileWidth));
            if (front != null)
                sb.AppendLine(string.Format(inv, "Nếu gán cho tường trục A ({0:0.##} × {1:0.##} m):\n  lặp {2:0.##} × {3:0.##} lần", len, front.Height, len / m.TileWidth, front.Height / m.TileHeight));
            sb.AppendLine();
        }
        sb.AppendLine("Đang gán:");
        foreach (Part p in Enum.GetValues<Part>())
            sb.AppendLine($"  {RoomModel.PartName(p)}: {(_assign.TryGetValue(p, out var a) && a != null ? a.Name : "—")}");
        InfoText.Text = sb.ToString();
    }
}
