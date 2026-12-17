// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : SceneKit.cs – vật liệu, đèn, trục tọa độ, camera quỹ đạo dùng chung cho 3 tab
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    public static class SceneKit
    {
        public static readonly Color Body = Color.FromRgb(0x90, 0xA4, 0xAE);
        public static readonly Color Back = Color.FromRgb(0xE5, 0x39, 0x35);

        public static Material Solid(Color c)
        {
            var m = new DiffuseMaterial(new SolidColorBrush(c));
            m.Freeze();
            return m;
        }

        /// <summary>
        /// Ô caro 2 × 2 trong mỗi ô đơn vị của không gian UV, góc (0, 0) đánh dấu cam để thấy hướng u, v.
        /// ViewportUnits = Absolute, Viewport = (0, 0, 1, 1), TileMode = Tile: 1 đơn vị UV = 1 ô mẫu,
        /// nhờ đó tọa độ UV > 1 (ví dụ UV theo mét của ô sàn) sẽ lặp lại mẫu.
        /// </summary>
        public static Material Checker()
        {
            var light = new SolidColorBrush(Color.FromRgb(0xEC, 0xEF, 0xF1));
            var dark = new SolidColorBrush(Color.FromRgb(0x54, 0x6E, 0x7A));
            var group = new DrawingGroup();
            group.Children.Add(new GeometryDrawing(light, null, new RectangleGeometry(new Rect(0, 0, 1, 1))));
            group.Children.Add(new GeometryDrawing(dark, null, new RectangleGeometry(new Rect(0.5, 0, 0.5, 0.5))));
            group.Children.Add(new GeometryDrawing(dark, null, new RectangleGeometry(new Rect(0, 0.5, 0.5, 0.5))));
            // tam giác cam ở góc u = 0, v = 0 (góc trên-trái của ảnh)
            var corner = Geometry.Parse("M0,0 L0.22,0 L0,0.22 Z");
            group.Children.Add(new GeometryDrawing(new SolidColorBrush(Color.FromRgb(0xE0, 0x7A, 0x1F)), null, corner));
            var brush = new DrawingBrush(group)
            {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, 1, 1),
                ViewportUnits = BrushMappingMode.Absolute,
                Stretch = Stretch.Fill
            };
            var m = new DiffuseMaterial(brush);
            m.Freeze();
            return m;
        }

        /// <summary>Bản đồ màu dải ngang (u = 0 → xanh lam, u = 1 → đỏ) cho mặt z = f(x, y).</summary>
        public static LinearGradientBrush ColorMapBrush()
        {
            var b = new LinearGradientBrush { StartPoint = new Point(0, 0.5), EndPoint = new Point(1, 0.5) };
            b.GradientStops.Add(new GradientStop(Color.FromRgb(0x1E, 0x3A, 0x8A), 0.00));
            b.GradientStops.Add(new GradientStop(Color.FromRgb(0x0E, 0xA5, 0xE9), 0.25));
            b.GradientStops.Add(new GradientStop(Color.FromRgb(0x22, 0xC5, 0x5E), 0.50));
            b.GradientStops.Add(new GradientStop(Color.FromRgb(0xFA, 0xCC, 0x15), 0.75));
            b.GradientStops.Add(new GradientStop(Color.FromRgb(0xDC, 0x26, 0x26), 1.00));
            b.Freeze();
            return b;
        }

        public static Model3DGroup Lights()
        {
            var g = new Model3DGroup();
            g.Children.Add(new AmbientLight(Color.FromRgb(0x50, 0x50, 0x50)));
            g.Children.Add(new DirectionalLight(Color.FromRgb(0xD0, 0xD0, 0xD0), new Vector3D(-1, -1.6, -2.2)));
            g.Children.Add(new DirectionalLight(Color.FromRgb(0x40, 0x40, 0x48), new Vector3D(1.2, 1, 0.6)));
            return g;
        }

        /// <summary>Trục X đỏ, Y lục, Z lam (lăng trụ mảnh).</summary>
        public static Model3DGroup Axes(double len, double t)
        {
            var g = new Model3DGroup();
            var o = new Point3D(0, 0, 0);
            (Vector3D d, Color c)[] axes =
            {
                (new Vector3D(len, 0, 0), Color.FromRgb(0xD3, 0x2F, 0x2F)),
                (new Vector3D(0, len, 0), Color.FromRgb(0x38, 0x8E, 0x3C)),
                (new Vector3D(0, 0, len), Color.FromRgb(0x19, 0x76, 0xD2))
            };
            foreach (var (d, c) in axes)
                g.Children.Add(new GeometryModel3D(DebugGeometry.Segments(new[] { (o, o + d) }, t), Solid(c)));
            return g;
        }

        public static GeometryModel3D Lines(MeshGeometry3D mesh, Color c)
        {
            var m = Solid(c);
            return new GeometryModel3D(mesh, m) { BackMaterial = m };
        }
    }

    /// <summary>
    /// Camera quỹ đạo: kéo chuột trái để xoay quanh Target, con lăn để đổi khoảng cách.
    /// Z hướng lên. Gắn vào một phần tử trong suốt phủ lên Viewport3D.
    /// </summary>
    public sealed class OrbitController
    {
        private readonly PerspectiveCamera _cam = new() { FieldOfView = 45, UpDirection = new Vector3D(0, 0, 1), NearPlaneDistance = 0.05, FarPlaneDistance = 500 };
        private Point? _last;
        public Point3D Target { get; set; }
        public double Az { get; set; } = 235;
        public double El { get; set; } = 28;
        public double Dist { get; set; } = 10;

        public OrbitController(Viewport3D view, UIElement overlay, Point3D target, double dist)
        {
            Target = target;
            Dist = dist;
            view.Camera = _cam;
            overlay.MouseLeftButtonDown += (s, e) => { _last = e.GetPosition(overlay); overlay.CaptureMouse(); };
            overlay.MouseLeftButtonUp += (s, e) => { _last = null; overlay.ReleaseMouseCapture(); };
            overlay.MouseMove += (s, e) =>
            {
                if (_last is not Point l) return;
                Point p = e.GetPosition(overlay);
                Az = (Az - (p.X - l.X) * 0.4 + 360) % 360;
                El = Math.Clamp(El + (p.Y - l.Y) * 0.3, -85, 85);
                _last = p;
                Update();
            };
            overlay.MouseWheel += (s, e) =>
            {
                Dist = Math.Clamp(Dist * (e.Delta > 0 ? 1 / 1.15 : 1.15), 0.5, 200);
                Update();
            };
            Update();
        }

        public void Update()
        {
            double az = Az * Math.PI / 180, el = El * Math.PI / 180;
            var pos = Target + Dist * new Vector3D(Math.Cos(el) * Math.Cos(az), Math.Cos(el) * Math.Sin(az), Math.Sin(el));
            _cam.Position = pos;
            _cam.LookDirection = Target - pos;
        }
    }
}
