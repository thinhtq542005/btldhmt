// Học phần Đồ họa máy tính (HUCE) – Lab 11: vật liệu và texture
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace Lab11_MaterialTexture;

public partial class MainWindow : Window
{
    private bool _ready;
    private double _theta = -1.15, _phi = 0.35, _r = 11;
    private Point _last;

    // Vật liệu mẫu: tên, k_d (R, G, B), k_s, n, α – giá trị gợi ý trên slide Buổi 11
    private static readonly (string Name, double R, double G, double B, double Ks, double N, double A)[] Presets =
    {
        ("Bê tông", 0.62, 0.62, 0.60, 0.05, 8, 1), ("Gạch xây", 0.62, 0.27, 0.18, 0.05, 8, 1), ("Thép hình", 0.36, 0.38, 0.42, 0.8, 96, 1),
        ("Gỗ sơn", 0.55, 0.35, 0.18, 0.3, 32, 1), ("Kính", 0.35, 0.65, 0.80, 0.9, 128, 0.3)
    };

    public MainWindow()
    {
        InitializeComponent();
        PresetBox.ItemsSource = Presets.Select(p => p.Name).ToList();
        ShapeBox.ItemsSource = new[] { "Tường (hộp)", "Trụ", "Cầu" };
        TexBox.ItemsSource = new[] { "Gạch xây", "Bê tông", "Gạch lát", "Caro UV" };
        TileBox.ItemsSource = new[] { TileMode.Tile, TileMode.FlipXY, TileMode.FlipX, TileMode.FlipY, TileMode.None };
        Loaded += (_, _) =>
        {
            _ready = true;
            ShapeBox.SelectedIndex = 0; TexBox.SelectedIndex = 0; TileBox.SelectedIndex = 0; PresetBox.SelectedIndex = 4;
            BuildMaterialScene(); BuildTextureScene();
        };
    }

    // ------------------------------------------------------------------ camera dùng chung cho tab 1, 2
    private void UpdateCamera()
    {
        var eye = new Point3D(2 + _r * Math.Cos(_phi) * Math.Cos(_theta), _r * Math.Cos(_phi) * Math.Sin(_theta), 1.5 + _r * Math.Sin(_phi));
        var cam = new PerspectiveCamera(eye, new Point3D(2, 0, 1.5) - eye, new Vector3D(0, 0, 1), 45) { NearPlaneDistance = 0.05, FarPlaneDistance = 200 };
        View1.Camera = cam; View2.Camera = cam;
    }
    private void View_MouseDown(object sender, MouseButtonEventArgs e) => _last = e.GetPosition(this);
    private void View_MouseMove(object sender, MouseEventArgs e)
    {
        Point m = e.GetPosition(this);
        if (e.RightButton == MouseButtonState.Pressed)
        {
            _theta -= (m.X - _last.X) * 0.007; _phi = Math.Clamp(_phi + (m.Y - _last.Y) * 0.007, -0.2, 1.5); UpdateCamera();
        }
        _last = m;
    }
    private void View_MouseWheel(object sender, MouseWheelEventArgs e) { _r = Math.Clamp(_r * (e.Delta > 0 ? 0.9 : 1 / 0.9), 2, 60); UpdateCamera(); }

    private static Model3DGroup Lights()
    {
        var g = new Model3DGroup();
        g.Children.Add(new AmbientLight(Color.FromRgb(80, 80, 80)));
        g.Children.Add(new DirectionalLight(Color.FromRgb(200, 200, 200), new Vector3D(-1, 2, -3)));
        g.Children.Add(new DirectionalLight(Color.FromRgb(70, 70, 70), new Vector3D(2, -1, -1)));
        return g;
    }

    private static byte B(double v) => (byte)Math.Round(255 * Math.Clamp(v, 0, 1));

    private static ImageBrush TextureBrush(string kind, TileMode mode, bool absolute)
    {
        const int size = 256;
        BitmapSource bmp = BitmapSource.Create(size, size, 96, 96, PixelFormats.Bgra32, null, TextureMath.Pixels(kind, size), size * 4);
        var brush = new ImageBrush(bmp) { TileMode = mode, Stretch = Stretch.Fill };
        if (absolute)
        {
            brush.ViewportUnits = BrushMappingMode.Absolute;        // 1 đơn vị UV = 1 ảnh → texture lặp theo giá trị UV
            brush.Viewport = new Rect(0, 0, 1, 1);
        }
        return brush;
    }

    // ------------------------------------------------------------------ TAB 1
    private void Preset_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready || PresetBox.SelectedIndex < 0) return;
        var p = Presets[PresetBox.SelectedIndex];
        _ready = false; SKs.Value = p.Ks; SShin.Value = p.N; SAlpha.Value = p.A; SEmis.Value = 0; _ready = true;
        BuildMaterialScene();
    }
    private void Mat_Changed(object sender, RoutedPropertyChangedEventArgs<double> e) => BuildMaterialScene();
    private void Mat_Click(object sender, RoutedEventArgs e) => BuildMaterialScene();

    private void BuildMaterialScene()
    {
        if (!_ready || PresetBox.SelectedIndex < 0) return;
        var p = Presets[PresetBox.SelectedIndex];
        double alpha = SAlpha.Value;

        // MaterialGroup: Diffuse trước, Specular / Emissive cộng thêm sau
        var mat = new MaterialGroup();
        mat.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromArgb(B(alpha), B(p.R), B(p.G), B(p.B)))));
        if (SKs.Value > 0) mat.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(B(SKs.Value), B(SKs.Value), B(SKs.Value))), SShin.Value));
        if (SEmis.Value > 0) mat.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(B(SEmis.Value * p.R), B(SEmis.Value * p.G), B(SEmis.Value * p.B)))));

        var floor = new GeometryModel3D(MeshFactory.Box(-2, -3, -0.05, 6, 4, 0, 2, 2), new DiffuseMaterial(TextureBrush("Gạch lát", TileMode.Tile, true)));
        var column = new GeometryModel3D(MeshFactory.Box(1.7, 1.2, 0, 2.3, 1.8, 3, 1, 1), new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(141, 110, 99))));
        var sphere = new GeometryModel3D(MeshFactory.Sphere(new Point3D(4.4, 0.2, 0.9), 0.9, 48), mat);
        var pane = new GeometryModel3D(MeshFactory.Box(0.2, -0.05, 0, 3.4, 0.05, 2.6, 1, 1), mat);
        if (ChkBack.IsChecked == true) pane.BackMaterial = mat;

        var scene = new Model3DGroup();
        scene.Children.Add(floor);
        // WPF vẽ theo thứ tự trong Children và KHÔNG tự sắp xếp vật trong suốt
        if (ChkWrongOrder.IsChecked == true) 
        { 
            scene.Children.Add(pane); 
            scene.Children.Add(column); 
        }
        else 
        { 
            scene.Children.Add(column); 
            scene.Children.Add(pane); 
        }
        scene.Children.Add(sphere);

        View1.Children.Clear();
        View1.Children.Add(new ModelVisual3D { Content = Lights() });
        View1.Children.Add(new ModelVisual3D { Content = scene });
        UpdateCamera();

        var blend = TextureMath.Blend((p.R, p.G, p.B), alpha, (141 / 255.0, 110 / 255.0, 99 / 255.0));
        MatInfo.Text = string.Format(CultureInfo.InvariantCulture,
            "k_d = ({0:0.00}; {1:0.00}; {2:0.00})\nk_s = {3:0.00}   n = {4:0}   α = {5:0.00}\nTrộn với cột (0,55; 0,43; 0,39):\nC = α·k_d + (1 − α)·cột\n  = ({6:0.00}; {7:0.00}; {8:0.00})\nThứ tự vẽ: {9}",
            p.R, p.G, p.B, SKs.Value, SShin.Value, alpha, blend.R, blend.G, blend.B,
            ChkWrongOrder.IsChecked == true ? "tấm → cột (SAI)" : "cột → tấm (đúng)");
    }

    // ------------------------------------------------------------------ TAB 2
    private void Tex_Selection(object sender, SelectionChangedEventArgs e) => BuildTextureScene();
    private void Tex_Changed(object sender, RoutedPropertyChangedEventArgs<double> e) => BuildTextureScene();
    private void Tex_Click(object sender, RoutedEventArgs e) => BuildTextureScene();

    private void BuildTextureScene()
    {
        if (!_ready || TexBox.SelectedIndex < 0 || ShapeBox.SelectedIndex < 0 || TileBox.SelectedIndex < 0) return;
        string kind = (string)TexBox.SelectedItem;
        double w = WallW.Value, h = WallH.Value, t = WallT.Value, tw = TileW.Value, th = TileH.Value;
        ImageBrush brush = TextureBrush(kind, (TileMode)TileBox.SelectedItem, ChkAbsolute.IsChecked == true);
        TexPreview.Source = brush.ImageSource;

        MeshGeometry3D mesh = ShapeBox.SelectedIndex switch
        {
            1 => MeshFactory.Cylinder(new Point3D(2, 0, 0), 1.0, h, 48, 2 * Math.PI * 1.0 / tw, h / th),
            2 => MeshFactory.Sphere(new Point3D(2, 0, 1.5), 1.5, 48, 4, 2),
            _ => MeshFactory.Box(0, -t / 2, 0, w, t / 2, h, tw, th)
        };
        var mat = new DiffuseMaterial(brush);
        var scene = new Model3DGroup();
        scene.Children.Add(new GeometryModel3D(MeshFactory.Box(-2, -3, -0.05, 12, 4, 0, 1, 1), new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(225, 228, 232)))));
        scene.Children.Add(new GeometryModel3D(mesh, mat) { BackMaterial = mat });
        View2.Children.Clear();
        View2.Children.Add(new ModelVisual3D { Content = Lights() });
        View2.Children.Add(new ModelVisual3D { Content = scene });
        UpdateCamera();

        var inv = CultureInfo.InvariantCulture;
        UvInfo.Text = ShapeBox.SelectedIndex == 0
            ? string.Format(inv, "u = x / {0:0.##};  v = ({1:0.##} − z) / {2:0.##}\nu_max = {3:0.###}   v_max = {4:0.###}\nUV 4 góc mặt trước:\n (0; {4:0.###}) ({3:0.###}; {4:0.###})\n ({3:0.###}; 0) (0; 0)\nSố lần lặp: {3:0.##} × {4:0.##}", tw, h, th, w / tw, h / th)
            : ShapeBox.SelectedIndex == 1
                ? string.Format(inv, "Trụ r = 1, cao {0:0.##} m\nu = θ·r / {1:0.##}  (chu vi {2:0.##} m → lặp {3:0.##} lần)\nv = ({0:0.##} − z) / {4:0.##}\nSeam tại θ = 0: 49 cột đỉnh cho 48 mặt", h, tw, 2 * Math.PI, 2 * Math.PI / tw, th)
                : "Cầu: u = θ/2π · 4;  v = φ/π · 2\nÔ caro co lại ở hai cực (biến dạng không tránh được)";
    }

    // ------------------------------------------------------------------ TAB 3
    private int _clicks;
    private void Info_Click(object sender, RoutedEventArgs e)
        => ClickInfo.Text = $"Đã bấm nút trên mặt 3D {++_clicks} lần: WPF đổi vị trí chuột → UV → tọa độ 2D của nút.";
}
