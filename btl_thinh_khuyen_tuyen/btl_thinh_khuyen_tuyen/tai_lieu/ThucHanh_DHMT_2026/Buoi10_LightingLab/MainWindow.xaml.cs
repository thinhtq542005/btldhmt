// Học phần Đồ họa máy tính (HUCE) – Lab 10: LightingLab
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace Lab10_LightingLab;

public partial class MainWindow : Window
{
    private bool _ready;
    private double _theta = -Math.PI / 2, _phi = Math.PI / 2, _r = 5;      // camera: mặc định nhìn từ trên, E = (0; 0; 5)
    private Point _last;
    private V3 _p = new(0, 0, 0), _n = new(0, 0, 1);                       // điểm đang tính
    private Point? _pickPixel;                                             // pixel đã click (để đo màu WPF)
    private readonly System.Windows.Threading.DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(33) };
    private double _orbitAngle;                                            // góc hiện tại của đèn trên quỹ đạo (radian)
    private DateTime _lastTick;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => { _ready = true; Rebuild(); };
        _timer.Tick += Orbit_Tick;
    }

    // ------------------------------------------------------------------ đèn chạy quanh vật
    private bool Orbiting => ChkOrbit.IsChecked == true;

    /// <summary>Vị trí đèn: lấy từ thanh trượt, hoặc trên đường tròn bán kính R quanh trục Z khi bật quỹ đạo.</summary>
    private V3 LightPosition => Orbiting
        ? new V3(OrbitR.Value * Math.Cos(_orbitAngle), OrbitR.Value * Math.Sin(_orbitAngle), Lz.Value)
        : new V3(Lx.Value, Ly.Value, Lz.Value);

    private void Orbit_Click(object sender, RoutedEventArgs e)
    {
        if (Orbiting)
        {
            _orbitAngle = Math.Atan2(Ly.Value, Lx.Value);                  // bắt đầu từ hướng hiện tại của đèn
            _lastTick = DateTime.Now; _timer.Start();
        }
        else _timer.Stop();
        Rebuild();
    }

    private void Orbit_Tick(object sender, EventArgs e)
    {
        DateTime now = DateTime.Now;
        double dt = Math.Min(0.1, (now - _lastTick).TotalSeconds); _lastTick = now;
        _orbitAngle += OrbitSpeed.Value * Math.PI / 180 * dt;              // θ += ω·Δt (hoạt ảnh theo thời gian thật – Buổi 6)
        Rebuild();
    }

    /// <summary>Các cảnh dựng sẵn ứng với hình minh họa trong slide Buổi 10.</summary>
    private void Preset_Click(object sender, RoutedEventArgs e)
    {
        string tag = (string)((FrameworkElement)sender).Tag;
        _ready = false;                                                    // tránh dựng lại cảnh nhiều lần khi đặt giá trị
        ChkAmbient.IsChecked = ChkDiffuse.IsChecked = ChkSpecular.IsChecked = true;
        RbPoint.IsChecked = true; ChkSphere.IsChecked = true; ChkSolids.IsChecked = tag != "2";
        Seg.Value = 32; Lz.Value = 4; Ks.Value = 0.5; Shin.Value = 16;
        switch (tag)
        {
            case "1": ChkOrbit.IsChecked = true; break;                    // bật / tắt từng thành phần khi đèn đang chạy
            case "2": ChkOrbit.IsChecked = true; Ks.Value = 0.9; Shin.Value = 64; ChkDiffuse.IsChecked = true; break;
            case "3": RbSpot.IsChecked = true; ChkOrbit.IsChecked = true; Lz.Value = 5; SpotIn.Value = 15; SpotOut.Value = 25; break;
            case "4": ChkOrbit.IsChecked = true; Seg.Value = 2; ChkSolids.IsChecked = false; break;   // ít ô: thấy rõ nội suy theo đỉnh
        }
        _theta = -1.1; _phi = 0.6; _r = 11; _pickPixel = null;
        _ready = true;
        Orbit_Click(sender, e);
    }

    // ------------------------------------------------------------------ camera
    private V3 Eye => new(_r * Math.Cos(_phi) * Math.Cos(_theta), _r * Math.Cos(_phi) * Math.Sin(_theta), _r * Math.Sin(_phi));

    private void UpdateCamera()
    {
        V3 e = Eye;
        bool top = Math.Abs(Math.Cos(_phi)) < 1e-3;                         // nhìn thẳng đứng: up = +Y
        Viewport.Camera = new PerspectiveCamera(new Point3D(e.X, e.Y, e.Z), new Vector3D(-e.X, -e.Y, -e.Z),
            top ? new Vector3D(0, 1, 0) : new Vector3D(0, 0, 1), 60) { NearPlaneDistance = 0.05, FarPlaneDistance = 200 };
    }

    private void CameraTop_Click(object sender, RoutedEventArgs e) { _theta = -Math.PI / 2; _phi = Math.PI / 2; _r = 5; Rebuild(); }
    private void CameraIso_Click(object sender, RoutedEventArgs e) { _theta = -1.1; _phi = 0.6; _r = 11; Rebuild(); }

    // ------------------------------------------------------------------ dựng cảnh
    private LightingInput ReadInput() => new()
    {
        P = _p, N = _n, Eye = Eye,
        LightPos = LightPosition,
        Kind = RbDir.IsChecked == true ? LightKind.Directional : RbSpot.IsChecked == true ? LightKind.Spot : LightKind.Point,
        InnerDeg = Math.Min(SpotIn.Value, SpotOut.Value), OuterDeg = Math.Max(SpotIn.Value, SpotOut.Value),
        Kd = new V3(KdR.Value, KdG.Value, KdB.Value), Ks = Ks.Value, Shininess = Shin.Value,
        Ia = Ia.Value, Il = 1, Kc = Kc.Value, Kl = Kl.Value, Kq = Kq.Value,
        UsePhong = RbPhong.IsChecked == true,
        Ambient = ChkAmbient.IsChecked == true, Diffuse = ChkDiffuse.IsChecked == true, Specular = ChkSpecular.IsChecked == true
    };

    private static Color ToColor(double r, double g, double b)
        => Color.FromRgb((byte)Math.Round(255 * Math.Clamp(r, 0, 1)), (byte)Math.Round(255 * Math.Clamp(g, 0, 1)), (byte)Math.Round(255 * Math.Clamp(b, 0, 1)));

    private void Rebuild()
    {
        if (!_ready) return;
        LightingInput q = ReadInput();
        var group = new Model3DGroup();

        // Đèn: Color vừa là màu vừa là cường độ
        group.Children.Add(new AmbientLight(ToColor(q.Ia, q.Ia, q.Ia)));
        var lp = new Point3D(q.LightPos.X, q.LightPos.Y, q.LightPos.Z);
        V3 axis = (q.Target - q.LightPos).Normalized();                    // hướng tia đi: từ đèn về điểm Target
        var dir = new Vector3D(axis.X, axis.Y, axis.Z);
        switch (q.Kind)
        {
            case LightKind.Directional:                                    // Direction là hướng TIA ĐI, tức −l
                group.Children.Add(new DirectionalLight(Colors.White, dir)); break;
            case LightKind.Spot:                                           // WPF dùng góc TOÀN nón = 2 × nửa góc
                group.Children.Add(new SpotLight(Colors.White, lp, dir, 2 * q.OuterDeg, 2 * q.InnerDeg)
                { ConstantAttenuation = q.Kc, LinearAttenuation = q.Kl, QuadraticAttenuation = q.Kq, Range = 100 }); break;
            default:
                group.Children.Add(new PointLight(Colors.White, lp)
                { ConstantAttenuation = q.Kc, LinearAttenuation = q.Kl, QuadraticAttenuation = q.Kq, Range = 100 }); break;
        }

        // Vật liệu: DiffuseMaterial lo cả môi trường (AmbientColor) và khuếch tán (Color); SpecularMaterial cộng thêm
        var mat = new MaterialGroup();
        mat.Children.Add(new DiffuseMaterial(new SolidColorBrush(ToColor(q.Kd.X, q.Kd.Y, q.Kd.Z)))
        {
            Color = q.Diffuse ? Colors.White : Colors.Black,
            AmbientColor = q.Ambient ? Colors.White : Colors.Black
        });
        if (q.Specular) mat.Children.Add(new SpecularMaterial(new SolidColorBrush(ToColor(q.Ks, q.Ks, q.Ks)), q.Shininess));

        group.Children.Add(new GeometryModel3D(Floor((int)Seg.Value, 4), mat));
        if (ChkSphere.IsChecked == true) group.Children.Add(new GeometryModel3D(Sphere(new V3(2, 2, 1), 1, 16 + 2 * (int)Seg.Value), mat));

        if (ChkSolids.IsChecked == true)
        {
            group.Children.Add(new GeometryModel3D(Box(new V3(-2.6, 1.4, 0), new V3(-1.2, 2.8, 1.6)), mat));       // cạnh cứng
            group.Children.Add(new GeometryModel3D(Cylinder(new V3(-2, -2, 0), 0.7, 2.2, 12 + 2 * (int)Seg.Value), mat)); // cạnh mềm
        }

        // Dấu vị trí đèn: quả cầu nhỏ phát sáng; quỹ đạo; trục đèn (đèn định hướng, đèn chiếu)
        group.Children.Add(new GeometryModel3D(Sphere(q.LightPos, 0.12, 12), new EmissiveMaterial(Brushes.Gold)));
        if (Orbiting)
            for (int k = 0; k < 48; k++)
            {
                double a = 2 * Math.PI * k / 48;
                group.Children.Add(new GeometryModel3D(Sphere(new V3(OrbitR.Value * Math.Cos(a), OrbitR.Value * Math.Sin(a), Lz.Value), 0.025, 6),
                                                       new EmissiveMaterial(Brushes.DimGray)));
            }
        if (q.Kind != LightKind.Point) group.Children.Add(Stick(q.LightPos, q.Target, 0.012, Colors.Gold));

        // Các vector của mô hình tại điểm P đang chọn (cùng màu với hình "Các vector tại điểm P" trong slide)
        if (ChkVectors.IsChecked == true)
        {
            LightingResult r = LightingMath.Compute(q);
            V3 p = q.P + 0.01 * q.N.Normalized();
            if (q.Kind != LightKind.Directional) group.Children.Add(Stick(q.LightPos, p, 0.01, Colors.Gold));       // tia sáng tới
            group.Children.Add(Stick(p, p + 1.3 * q.N.Normalized(), 0.03, Color.FromRgb(0x00, 0x33, 0x66)));        // n
            group.Children.Add(Stick(p, p + 1.3 * r.L, 0.03, Color.FromRgb(0xE0, 0x7B, 0x1A)));                     // l
            group.Children.Add(Stick(p, p + 1.3 * r.V, 0.03, Color.FromRgb(0x2E, 0x7D, 0x32)));                     // v
            group.Children.Add(Stick(p, p + 1.3 * r.R, 0.018, Colors.Gray));                                        // r
            group.Children.Add(Stick(p, p + 1.3 * r.H, 0.03, Color.FromRgb(0xC6, 0x28, 0x28)));                     // h
        }

        Viewport.Children.Clear();
        Viewport.Children.Add(new ModelVisual3D { Content = group });
        UpdateCamera();
        ShowCalc(q);
    }

    /// <summary>Sàn vuông cạnh 2·half tại z = 0, chia seg × seg ô; pháp tuyến (0; 0; 1).</summary>
    private static MeshGeometry3D Floor(int seg, double half)
    {
        var m = new MeshGeometry3D();
        for (int j = 0; j <= seg; j++)
            for (int i = 0; i <= seg; i++)
            {
                m.Positions.Add(new Point3D(-half + 2 * half * i / seg, -half + 2 * half * j / seg, 0));
                m.Normals.Add(new Vector3D(0, 0, 1));
            }
        for (int j = 0; j < seg; j++)
            for (int i = 0; i < seg; i++)
            {
                int a = j * (seg + 1) + i, b = a + 1, c = a + seg + 1, d = c + 1;
                m.TriangleIndices.Add(a); m.TriangleIndices.Add(b); m.TriangleIndices.Add(d);      // CCW nhìn từ +Z
                m.TriangleIndices.Add(a); m.TriangleIndices.Add(d); m.TriangleIndices.Add(c);
            }
        m.Freeze(); return m;
    }

    /// <summary>Thanh mảnh tiết diện vuông nối a → b, tự phát sáng (không chịu ảnh hưởng của đèn) – dùng vẽ vector.</summary>
    private static GeometryModel3D Stick(V3 a, V3 b, double half, Color color)
    {
        V3 d = (b - a).Normalized();
        V3 up = Math.Abs(d.Z) > 0.9 ? new V3(1, 0, 0) : new V3(0, 0, 1);
        V3 e1 = Cross(d, up).Normalized(), e2 = Cross(d, e1);
        var m = new MeshGeometry3D();
        foreach (V3 c0 in new[] { a, b })
            foreach ((int s1, int s2) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) })
            {
                V3 q = c0 + half * s1 * e1 + half * s2 * e2;
                m.Positions.Add(new Point3D(q.X, q.Y, q.Z));
            }
        for (int k = 0; k < 4; k++)
        {
            int i0 = k, i1 = (k + 1) % 4, j0 = i0 + 4, j1 = i1 + 4;
            foreach (int idx in new[] { i0, i1, j1, i0, j1, j0 }) m.TriangleIndices.Add(idx);
        }
        m.Freeze();
        var mat = new MaterialGroup();
        mat.Children.Add(new DiffuseMaterial(Brushes.Black));
        mat.Children.Add(new EmissiveMaterial(new SolidColorBrush(color)));
        return new GeometryModel3D(m, mat) { BackMaterial = mat };
    }

    private static V3 Cross(V3 a, V3 b) => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

    /// <summary>Hộp cạnh cứng: 6 mặt × 4 đỉnh riêng (Buổi 9).</summary>
    private static MeshGeometry3D Box(V3 lo, V3 hi)
    {
        var m = new MeshGeometry3D();
        void Face(V3 a, V3 b, V3 c, V3 d, V3 n)
        {
            int i = m.Positions.Count;
            foreach (V3 p in new[] { a, b, c, d }) { m.Positions.Add(new Point3D(p.X, p.Y, p.Z)); m.Normals.Add(new Vector3D(n.X, n.Y, n.Z)); }
            foreach (int k in new[] { 0, 1, 2, 0, 2, 3 }) m.TriangleIndices.Add(i + k);
        }
        V3 P(int i, int j, int k) => new(i == 0 ? lo.X : hi.X, j == 0 ? lo.Y : hi.Y, k == 0 ? lo.Z : hi.Z);
        Face(P(1, 0, 0), P(1, 1, 0), P(1, 1, 1), P(1, 0, 1), new V3(1, 0, 0));
        Face(P(0, 1, 0), P(0, 0, 0), P(0, 0, 1), P(0, 1, 1), new V3(-1, 0, 0));
        Face(P(1, 1, 0), P(0, 1, 0), P(0, 1, 1), P(1, 1, 1), new V3(0, 1, 0));
        Face(P(0, 0, 0), P(1, 0, 0), P(1, 0, 1), P(0, 0, 1), new V3(0, -1, 0));
        Face(P(0, 0, 1), P(1, 0, 1), P(1, 1, 1), P(0, 1, 1), new V3(0, 0, 1));
        m.Freeze(); return m;
    }

    /// <summary>Trụ đứng cạnh mềm, có nắp trên (Buổi 9): pháp tuyến thân (cos θ; sin θ; 0).</summary>
    private static MeshGeometry3D Cylinder(V3 c, double radius, double height, int seg)
    {
        var m = new MeshGeometry3D();
        for (int i = 0; i <= seg; i++)
        {
            double t = 2 * Math.PI * i / seg; var n = new Vector3D(Math.Cos(t), Math.Sin(t), 0);
            m.Positions.Add(new Point3D(c.X + radius * n.X, c.Y + radius * n.Y, c.Z)); m.Normals.Add(n);
            m.Positions.Add(new Point3D(c.X + radius * n.X, c.Y + radius * n.Y, c.Z + height)); m.Normals.Add(n);
        }
        for (int i = 0; i < seg; i++)
        {
            int a = 2 * i, b = a + 2;
            foreach (int k in new[] { a, b, b + 1, a, b + 1, a + 1 }) m.TriangleIndices.Add(k);
        }
        int center = m.Positions.Count;
        m.Positions.Add(new Point3D(c.X, c.Y, c.Z + height)); m.Normals.Add(new Vector3D(0, 0, 1));
        for (int i = 0; i <= seg; i++)
        {
            double t = 2 * Math.PI * i / seg;
            m.Positions.Add(new Point3D(c.X + radius * Math.Cos(t), c.Y + radius * Math.Sin(t), c.Z + height)); m.Normals.Add(new Vector3D(0, 0, 1));
        }
        for (int i = 0; i < seg; i++) { m.TriangleIndices.Add(center); m.TriangleIndices.Add(center + 1 + i); m.TriangleIndices.Add(center + 2 + i); }
        m.Freeze(); return m;
    }

    /// <summary>Cầu kinh – vĩ độ, pháp tuyến mềm (Buổi 9).</summary>
    private static MeshGeometry3D Sphere(V3 c, double radius, int seg)
    {
        var m = new MeshGeometry3D(); int rings = Math.Max(4, seg / 2);
        for (int j = 0; j <= rings; j++)
        {
            double phi = Math.PI * j / rings;
            for (int i = 0; i <= seg; i++)
            {
                double th = 2 * Math.PI * i / seg;
                var n = new Vector3D(Math.Sin(phi) * Math.Cos(th), Math.Sin(phi) * Math.Sin(th), Math.Cos(phi));
                m.Positions.Add(new Point3D(c.X + radius * n.X, c.Y + radius * n.Y, c.Z + radius * n.Z)); m.Normals.Add(n);
            }
        }
        for (int j = 0; j < rings; j++)
            for (int i = 0; i < seg; i++)
            {
                int a = j * (seg + 1) + i, b = a + 1, d = a + seg + 1, e = d + 1;
                m.TriangleIndices.Add(a); m.TriangleIndices.Add(d); m.TriangleIndices.Add(e);
                m.TriangleIndices.Add(a); m.TriangleIndices.Add(e); m.TriangleIndices.Add(b);
            }
        m.Freeze(); return m;
    }

    // ------------------------------------------------------------------ tính tay và đối chiếu
    private void ShowCalc(LightingInput q)
    {
        LightingResult r = LightingMath.Compute(q);
        StepsBox.Text = LightingMath.Explain(q, r);
        SwatchCalc.Background = new SolidColorBrush(Color.FromRgb((byte)r.Rgb255.R, (byte)r.Rgb255.G, (byte)r.Rgb255.B));
        CalcText.Text = $"Tính tay: RGB ({r.Rgb255.R}; {r.Rgb255.G}; {r.Rgb255.B})";
        // Đo màu pixel sau khi WPF vẽ xong khung hình
        Dispatcher.BeginInvoke(new Action(MeasurePixel), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
    }

    private void MeasurePixel()
    {
        if (Orbiting) { WpfText.Text = "Pixel của WPF: tắt \"Đèn chạy quanh vật\" để đo"; return; }
        if (_pickPixel == null) { WpfText.Text = "Pixel của WPF: click một điểm để đo"; return; }
        int w = (int)ViewHost.ActualWidth, h = (int)ViewHost.ActualHeight, x = (int)_pickPixel.Value.X, y = (int)_pickPixel.Value.Y;
        if (w < 1 || h < 1 || x < 0 || y < 0 || x >= w || y >= h) return;
        var rtb = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(Viewport);
        var px = new byte[4];
        rtb.CopyPixels(new Int32Rect(x, y, 1, 1), px, 4, 0);                 // thứ tự B, G, R, A
        SwatchWpf.Background = new SolidColorBrush(Color.FromRgb(px[2], px[1], px[0]));
        WpfText.Text = $"Pixel của WPF: RGB ({px[2]}; {px[1]}; {px[0]})";
    }

    private void View_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _last = e.GetPosition(ViewHost);
        if (e.ChangedButton != MouseButton.Left) return;
        // Hit test có sẵn của WPF: trả về điểm trúng và ba đỉnh của tam giác bị trúng
        if (VisualTreeHelper.HitTest(Viewport, e.GetPosition(Viewport)) is RayMeshGeometry3DHitTestResult hit)
        {
            Point3D p = hit.PointHit; MeshGeometry3D mesh = hit.MeshHit;
            if (mesh.Normals.Count == 0) return;                           // trúng thanh vector: bỏ qua
            Vector3D n = mesh.Normals[hit.VertexIndex1] * hit.VertexWeight1 + mesh.Normals[hit.VertexIndex2] * hit.VertexWeight2
                       + mesh.Normals[hit.VertexIndex3] * hit.VertexWeight3;      // nội suy pháp tuyến bằng tọa độ trọng tâm
            n.Normalize();
            _p = new V3(p.X, p.Y, p.Z); _n = new V3(n.X, n.Y, n.Z); _pickPixel = _last;
            ShowCalc(ReadInput());
        }
    }

    private void View_MouseMove(object sender, MouseEventArgs e)
    {
        Point m = e.GetPosition(ViewHost);
        if (e.RightButton == MouseButtonState.Pressed)
        {
            _theta -= (m.X - _last.X) * 0.007;
            _phi = Math.Clamp(_phi + (m.Y - _last.Y) * 0.007, 0.05, Math.PI / 2);
            _pickPixel = null; UpdateCamera(); ShowCalc(ReadInput());
        }
        _last = m;
    }

    private void View_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        _r = Math.Clamp(_r * (e.Delta > 0 ? 0.9 : 1 / 0.9), 1.5, 60);
        _pickPixel = null; UpdateCamera(); ShowCalc(ReadInput());
    }

    private void Param_Changed(object sender, RoutedPropertyChangedEventArgs<double> e) => Rebuild();
    private void Param_Click(object sender, RoutedEventArgs e) => Rebuild();
}
