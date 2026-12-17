// Bài mẫu: vẽ hình lập phương 3D có màu và texture PNG – Đồ họa máy tính (HUCE)
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace BaiMau_LapPhuong3D;

public partial class MainWindow : Window
{
    private const double MM = 0.001;              // dữ liệu nhập mm → mô hình m
    private BitmapSource _texture;                // ảnh PNG đang dùng
    private Point3D _origin;                      // điểm đặt (m)
    private double _a;                            // cạnh (m)
    private bool _ready;

    // Camera quỹ đạo: mắt nằm trên mặt cầu bán kính _r quanh tâm khối
    private double _theta = -2.2, _phi = 0.5, _r = 4;
    private Point _lastMouse;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            LoadTexture(Path.Combine(AppContext.BaseDirectory, "Textures", "caro_uv.png"));
            _ready = true;
            Draw(resetCamera: true);
        };
    }

    // ================================================================ ĐỌC Ô NHẬP
    private static double Num(string s, string name)
    {
        if (!double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
            throw new ArgumentException($"{name}: không phải là số");
        return v;
    }

    private void ReadInput()
    {
        string[] p = TbOrigin.Text.Split(';');
        if (p.Length != 3) throw new ArgumentException("Điểm đặt: cần 3 số X0; Y0; Z0");
        _origin = new Point3D(Num(p[0], "X0") * MM, Num(p[1], "Y0") * MM, Num(p[2], "Z0") * MM);
        _a = Num(TbA.Text, "Cạnh a") * MM;
        if (_a <= 0) throw new ArgumentException("Cạnh a phải lớn hơn 0");
    }

    private void LoadTexture(string path)
    {
        try
        {
            _texture = MaterialFactory.LoadPng(path);
            TexText.Text = $"Ảnh: {Path.GetFileName(path)} ({_texture.PixelWidth}×{_texture.PixelHeight} px)";
        }
        catch (Exception ex)
        {
            _texture = null;
            TexText.Text = $"Không đọc được ảnh: {ex.Message}";
        }
    }

    // ================================================================ DỰNG CẢNH
    private void Draw(bool resetCamera = false)
    {
        if (!_ready) return;
        try { ReadInput(); ErrText.Text = ""; }
        catch (ArgumentException ex) { ErrText.Text = "LỖI: " + ex.Message; return; }
        if (resetCamera) _r = Math.Max(2, 3.5 * _a);   // lùi camera theo cỡ khối

        // Bước 1–5: lưới
        MeshGeometry3D mesh = CubeBuilder.Build(_origin, _a);

        // Bước 6: vật liệu
        var color = (Color)ColorConverter.ConvertFromString((string)((ComboBoxItem)CbColor.SelectedItem).Tag);
        Material mat;
        if (RbColor.IsChecked == true || _texture == null) mat = MaterialFactory.Color(color);
        else if (RbTexture.IsChecked == true) mat = MaterialFactory.Texture(_texture);
        else mat = MaterialFactory.ColorAndTexture(color, _texture, 0.5);

        var cube = new GeometryModel3D(mesh, mat)
        {
            BackMaterial = new DiffuseMaterial(Brushes.Red)    // mặt sau màu đỏ: lộ lỗi thứ tự đỉnh
        };

        var scene = new Model3DGroup();
        scene.Children.Add(SceneHelpers.Lights());
        scene.Children.Add(cube);
        if (ChkAxes.IsChecked == true) scene.Children.Add(SceneHelpers.Axes(1.0));
        if (ChkNormals.IsChecked == true) scene.Children.Add(SceneHelpers.Normals(_origin, _a, Math.Max(0.3, _a * 0.4)));
        if (ChkOrigin.IsChecked == true) scene.Children.Add(SceneHelpers.OriginMark(_origin, Math.Max(0.02, _a * 0.03)));

        View3D.Children.Clear();
        View3D.Children.Add(new ModelVisual3D { Content = scene });
        UpdateCamera();
        MeshText.Text = Describe(mesh);
    }

    /// <summary>In 4 mảng của lưới để đối chiếu với bảng trong file hướng dẫn.</summary>
    private static string Describe(MeshGeometry3D m)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine($"{m.Positions.Count} đỉnh, {m.TriangleIndices.Count / 3} tam giác");
        sb.AppendLine();
        sb.AppendLine(" i  Positions (m)            Normals       UV");
        for (int i = 0; i < m.Positions.Count; i++)
        {
            if (i % 4 == 0) sb.AppendLine($"--- mặt {CubeBuilder.FaceNames[i / 4]} ---");
            Point3D p = m.Positions[i]; Vector3D n = m.Normals[i]; Point t = m.TextureCoordinates[i];
            sb.AppendLine(string.Format(inv, "{0,2}  ({1,6:0.###};{2,6:0.###};{3,6:0.###})  ({4,2};{5,2};{6,2})  ({7};{8})",
                i, p.X, p.Y, p.Z, n.X, n.Y, n.Z, t.X, t.Y));
        }
        sb.AppendLine();
        sb.AppendLine("TriangleIndices (mỗi dòng một mặt, 2 tam giác):");
        for (int f = 0; f < 6; f++)
        {
            var t = m.TriangleIndices;
            sb.AppendLine($"  {t[6 * f]},{t[6 * f + 1]},{t[6 * f + 2]} | {t[6 * f + 3]},{t[6 * f + 4]},{t[6 * f + 5]}   {CubeBuilder.FaceNames[f]}");
        }
        return sb.ToString();
    }

    // ================================================================ SỰ KIỆN
    private void Draw_Click(object sender, RoutedEventArgs e) => Draw(resetCamera: true);
    private void Option_Changed(object sender, RoutedEventArgs e) => Draw();

    private void PickPng_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Ảnh PNG|*.png|Mọi ảnh|*.png;*.jpg;*.bmp", Title = "Chọn ảnh texture" };
        if (dlg.ShowDialog(this) == true) { LoadTexture(dlg.FileName); Draw(); }
    }

    // ================================================================ CAMERA
    private void UpdateCamera()
    {
        var target = new Point3D(_origin.X, _origin.Y, _origin.Z + _a / 2);   // nhìn vào tâm khối
        var eye = target + new Vector3D(_r * Math.Cos(_phi) * Math.Cos(_theta),
                                        _r * Math.Cos(_phi) * Math.Sin(_theta),
                                        _r * Math.Sin(_phi));
        View3D.Camera = new PerspectiveCamera(eye, target - eye, new Vector3D(0, 0, 1), 45)
        { NearPlaneDistance = 0.01, FarPlaneDistance = 1000 };
    }

    private void View_MouseDown(object sender, MouseButtonEventArgs e) => _lastMouse = e.GetPosition(this);

    private void View_MouseMove(object sender, MouseEventArgs e)
    {
        Point p = e.GetPosition(this);
        if (e.RightButton == MouseButtonState.Pressed)
        {
            _theta -= (p.X - _lastMouse.X) * 0.008;
            _phi = Math.Clamp(_phi + (p.Y - _lastMouse.Y) * 0.008, -1.4, 1.4);
            UpdateCamera();
        }
        _lastMouse = p;
    }

    private void View_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        _r = Math.Clamp(_r * (e.Delta > 0 ? 0.9 : 1 / 0.9), 0.3, 200);
        UpdateCamera();
    }
}
