// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 08 (Buổi 8) – Toán học 3D, pipeline và camera
//  Tệp       : MainWindow.Camera.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab08_Camera3D
{
    /// <summary>
    /// Tab 2 – CameraLab.
    ///   • PerspectiveCamera / OrthographicCamera; FOV, near, far; camera quỹ đạo quanh tâm mô hình.
    ///   • Thí nghiệm z-fighting: lớp hoàn thiện cách mặt sàn mái vài mm.
    ///   • Theo dõi một điểm qua pipeline: thế giới → camera (V) → clip (P) → NDC → màn hình,
    ///     so với tọa độ màn hình do WPF tính (Visual3D.TransformToAncestor).
    /// </summary>
    public partial class MainWindow
    {
        private readonly PerspectiveCamera _persp = new();
        private readonly OrthographicCamera _ortho = new();
        private readonly ModelVisual3D _scene2 = new();
        private readonly ModelVisual3D _finish2 = new();
        private bool _camReady;

        private static readonly Point3D[] ProbePoints = { new(12, 9, 7.2), new(0, 0, 0), new(6, 4.5, 7.2) };

        private void InitCameraTab()
        {
            var g = new Model3DGroup();
            g.Children.Add(SceneBuilder.Lights());
            g.Children.Add(SceneBuilder.BuildFrame());
            _scene2.Content = g;
            View2.Children.Add(_scene2);
            View2.Children.Add(_finish2);
            _camReady = true;
            Camera_Changed(this, new RoutedEventArgs());
        }

        private void View2Host_SizeChanged(object sender, SizeChangedEventArgs e) => Camera_Changed(sender, e);

        private void Camera_Changed(object sender, RoutedEventArgs e)
        {
            if (!_camReady) return;                       // sự kiện trong InitializeComponent

            double near = Math.Pow(10, NearS.Value), far = Math.Pow(10, FarS.Value);
            TxtNear.Text = $"NearPlaneDistance = {Mat4.Fmt(near)} m";
            TxtFar.Text = $"FarPlaneDistance = {Mat4.Fmt(far)} m";

            // 1. Camera quỹ đạo: vị trí theo tọa độ cầu, luôn nhìn về tâm mô hình, Z hướng lên
            Point3D target = SceneBuilder.Center;
            Point3D pos = OrbitPosition(target, AzS.Value, ElS.Value, DistS.Value);
            Vector3D look = target - pos;
            foreach (ProjectionCamera c in new ProjectionCamera[] { _persp, _ortho })
            {
                c.Position = pos;
                c.LookDirection = look;
                c.UpDirection = Up;
                c.NearPlaneDistance = near;
                c.FarPlaneDistance = far;
            }
            _persp.FieldOfView = FovS.Value;          // WPF: góc nhìn THEO PHƯƠNG NGANG
            _ortho.Width = OrthoS.Value;              // bề rộng hộp nhìn (m)
            bool persp = RbPersp?.IsChecked == true;
            View2.Camera = persp ? _persp : _ortho;

            // 2. Lớp hoàn thiện (z-fighting)
            _finish2.Content = ChkFinish.IsChecked == true ? SceneBuilder.BuildFinishLayer(OffsetS.Value / 1000) : null;

            UpdateProbe(pos, target, near, far, persp);
        }

        // ================================================================ PIPELINE MVP TÍNH TAY
        private void UpdateProbe(Point3D eye, Point3D target, double near, double far, bool persp)
        {
            double W = View2.ActualWidth, H = View2.ActualHeight;
            if (W < 10 || H < 10) return;
            double aspect = W / H;
            Point3D p = ProbePoints[Math.Max(0, ProbeBox.SelectedIndex)];

            Mat4 view = Mat4.LookAt(eye, target, Up);
            Mat4 proj = persp ? Mat4.PerspectiveH(FovS.Value, aspect, near, far)
                              : Mat4.Orthographic(OrthoS.Value, aspect, near, far);
            var pc = view.Apply(p.X, p.Y, p.Z);                    // tọa độ camera (eye space)
            var clip = proj.Apply(pc.X, pc.Y, pc.Z, pc.W);         // tọa độ clip
            double nx = clip.X / clip.W, ny = clip.Y / clip.W, nz = clip.Z / clip.W;   // chia phối cảnh → NDC
            double sx = (nx + 1) / 2 * W, sy = (1 - ny) / 2 * H;                     // viewport transform

            var sb = new StringBuilder();
            sb.AppendLine($"Camera: Position = ({F(eye.X)}; {F(eye.Y)}; {F(eye.Z)})");
            sb.AppendLine($"        Target   = ({F(target.X)}; {F(target.Y)}; {F(target.Z)}),  Up = (0; 0; 1)");
            sb.AppendLine($"Điểm P (thế giới) = ({F(p.X)}; {F(p.Y)}; {F(p.Z)})");
            sb.AppendLine();
            sb.AppendLine("1) View: V = LookAt(eye, target, up)");
            sb.Append(view.ToMultiline());
            sb.AppendLine($"   P_cam = V·P = ({F(pc.X)}; {F(pc.Y)}; {F(pc.Z)})");
            sb.AppendLine($"   → nằm trước camera {F(-pc.Z)} m (camera nhìn theo −Z)");
            sb.AppendLine();
            sb.AppendLine(persp
                ? $"2) Projection phối cảnh: FOV ngang {F(FovS.Value)}°, aspect = {F(W)}/{F(H)} = {F(aspect)}"
                : $"2) Projection trực giao: Width = {F(OrthoS.Value)} m, aspect = {F(aspect)}");
            sb.Append(proj.ToMultiline());
            sb.AppendLine($"   clip = P·P_cam = ({F(clip.X)}; {F(clip.Y)}; {F(clip.Z)}; w = {F(clip.W)})");
            sb.AppendLine();
            sb.AppendLine("3) NDC = clip / w:");
            sb.AppendLine($"   ({F(nx)}; {F(ny)}; {F(nz)})");
            bool inside = Math.Abs(nx) <= 1 && Math.Abs(ny) <= 1 && Math.Abs(nz) <= 1 && clip.W > 0;
            sb.AppendLine(inside ? "   → trong khối nhìn [−1; 1]³: điểm được vẽ"
                                 : "   → NGOÀI khối nhìn: bị cắt (ngoài khung hoặc trước near / sau far)");
            sb.AppendLine();
            sb.AppendLine("4) Màn hình (px, gốc trên-trái):");
            sb.AppendLine($"   sx = (x+1)/2·W = {F(sx)},  sy = (1−y)/2·H = {F(sy)}");

            // So với WPF: biến đổi điểm 3D của Visual3D sang tọa độ 2D của Viewport3DVisual
            Point? wpf = null;
            if (VisualTreeHelper.GetParent(_scene2) is Viewport3DVisual vpv)
            {
                var t = _scene2.TransformToAncestor(vpv);
                if (t != null && t.TryTransform(p, out Point sp)) wpf = sp;
            }
            if (wpf is Point wp)
            {
                double err = Math.Sqrt((wp.X - sx) * (wp.X - sx) + (wp.Y - sy) * (wp.Y - sy));
                sb.AppendLine($"   WPF: ({F(wp.X)}; {F(wp.Y)})  → lệch {F(err)} px");
                Place(MarkWpf, wp.X, wp.Y, 0, 0, true);
            }
            else
            {
                sb.AppendLine("   WPF: không chiếu được (điểm sau camera)");
                MarkWpf.Visibility = Visibility.Hidden;
            }
            Place(MarkHand, sx, sy, MarkHand.Width / 2, MarkHand.Height / 2, inside);

            // 5. Độ phân giải độ sâu với depth buffer 24 bit
            double d = -pc.Z;
            sb.AppendLine();
            sb.AppendLine("5) Độ phân giải độ sâu (depth buffer 24 bit):");
            if (persp)
            {
                double dz = d * d / (near * Math.Pow(2, 24));
                sb.AppendLine($"   Δz ≈ d²/(n·2²⁴) = {F(d)}²/({F(near)}·16 777 216) = {F(dz * 1000)} mm");
                sb.AppendLine("   Δz lớn hơn khoảng cách hai mặt → z-fighting. Tăng near hiệu quả hơn giảm far.");
            }
            else
            {
                double dz = (far - near) / Math.Pow(2, 24);
                sb.AppendLine($"   Δz ≈ (f − n)/2²⁴ = {F(dz * 1000)} mm, không phụ thuộc khoảng cách");
            }
            TxtCameraLog.Text = sb.ToString();
            Hud2.Text = persp ? $"PerspectiveCamera · FOV {FovS.Value:0}° · near {near:0.###} m · far {far:0.#} m"
                              : $"OrthographicCamera · Width {OrthoS.Value:0.0} m · near {near:0.###} m · far {far:0.#} m";
        }

        private static void Place(FrameworkElement el, double x, double y, double ox, double oy, bool visible)
        {
            Canvas.SetLeft(el, x - ox);
            Canvas.SetTop(el, y - oy);
            el.Visibility = visible ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
