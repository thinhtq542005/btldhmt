// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 08 (Buổi 8) – Toán học 3D, pipeline và camera
//  Tệp       : MainWindow.Transform.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace Lab08_Camera3D
{
    /// <summary>
    /// Tab 1 – Transform3D.
    ///   • Một dầm 2 × 0,4 × 0,6 m (kèm trục cục bộ) biến đổi bằng Transform3DGroup: S → Rx(φ) → Ry(θ) → Rz(ψ) → T.
    ///   • So sánh ma trận WPF (vector hàng) với ma trận tự tính M = T·Rz·Ry·Rx·S (vector cột).
    ///   • Gimbal lock khi θ = ±90°; nội suy Euler so với Slerp quaternion.
    /// </summary>
    public partial class MainWindow
    {
        private readonly PerspectiveCamera _cam1 = new() { FieldOfView = 45, NearPlaneDistance = 0.1, FarPlaneDistance = 200 };
        private double _az1 = 225, _el1 = 25, _dist1 = 9;
        private readonly ModelVisual3D _objVisual = new();
        private readonly ModelVisual3D _demoVisual = new();
        private readonly Model3DGroup _demoEuler = BuildBeamObject(Color.FromRgb(0x90, 0xA4, 0xAE));
        private readonly Model3DGroup _demoSlerp = BuildBeamObject(Color.FromRgb(0xE0, 0x7A, 0x1F));
        private DispatcherTimer? _timer;
        private DateTime _t0;

        // Hướng đầu và cuối của thí nghiệm nội suy (độ): (yaw, pitch, roll)
        private static readonly (double Y, double P, double R) EulerA = (0, 0, 0);
        private static readonly (double Y, double P, double R) EulerB = (150, 70, -120);

        private void InitTransformTab()
        {
            View1.Camera = _cam1;
            var world = new Model3DGroup();
            world.Children.Add(SceneBuilder.Lights());
            world.Children.Add(MeshFactory.Axes(new Point3D(0, 0, 0), 3, 0.03));
            // Lưới nền 1 m để cảm nhận khoảng cách
            for (int i = -4; i <= 4; i++)
            {
                var c = Color.FromRgb(0xD0, 0xD5, 0xDD);
                world.Children.Add(MeshFactory.Model(MeshFactory.Box(i - 0.005, -4, -0.002, 0.01, 8, 0.002), c));
                world.Children.Add(MeshFactory.Model(MeshFactory.Box(-4, i - 0.005, -0.002, 8, 0.01, 0.002), c));
            }
            View1.Children.Add(new ModelVisual3D { Content = world });

            _objVisual.Content = BuildBeamObject(Color.FromRgb(0x78, 0x90, 0x9C));
            View1.Children.Add(_objVisual);

            var demo = new Model3DGroup();
            demo.Children.Add(_demoEuler);
            demo.Children.Add(_demoSlerp);
            _demoVisual.Content = demo;

            UpdateCamera1();
            Transform_Changed(this, new RoutedPropertyChangedEventArgs<double>(0, 0));
        }

        /// <summary>Dầm 2 × 0,4 × 0,6 m tâm tại gốc + trục cục bộ 1,2 m: nhìn rõ hướng sau khi quay.</summary>
        private static Model3DGroup BuildBeamObject(Color color)
        {
            var g = new Model3DGroup();
            g.Children.Add(MeshFactory.Model(MeshFactory.BoxCentered(0, 0, 0, 2.0, 0.4, 0.6), color));
            g.Children.Add(MeshFactory.Axes(new Point3D(0, 0, 0), 1.4, 0.06));
            return g;
        }

        private void UpdateCamera1()
        {
            var target = new Point3D(0, 0, 0.5);
            _cam1.Position = OrbitPosition(target, _az1, _el1, _dist1);
            _cam1.LookDirection = target - _cam1.Position;
            _cam1.UpDirection = Up;
        }

        // ================================================================ BIẾN ĐỔI
        private void Transform_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // ValueChanged chạy cả trong InitializeComponent, khi View1 / ô log chưa được tạo
            if (View1 is null || TxtTransformLog is null) return;
            if (_timer is null && !View1.Children.Contains(_objVisual)) return;   // chưa gọi InitTransformTab
            StopDemo();
            double tx = TxS.Value, ty = TyS.Value, tz = TzS.Value, s = SS.Value;
            double yaw = YawS.Value, pitch = PitchS.Value, roll = RollS.Value;

            // 1. WPF: Transform3DGroup – phần tử đầu tiên được áp dụng TRƯỚC
            var group = new Transform3DGroup();
            group.Children.Add(new ScaleTransform3D(s, s, s));
            group.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), roll)));
            group.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), pitch)));
            group.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), yaw)));
            group.Children.Add(new TranslateTransform3D(tx, ty, tz));
            _objVisual.Transform = group;

            // 2. Tự tính theo vector cột: M = T · Rz · Ry · Rx · S (phép làm trước đứng bên phải)
            Mat4 m = Mat4.Translation(tx, ty, tz) * Mat4.RotationZ(yaw) * Mat4.RotationY(pitch)
                   * Mat4.RotationX(roll) * Mat4.Scale(s, s, s);
            Quat q = Quat.FromEulerZYX(yaw, pitch, roll);

            var sb = new StringBuilder();
            sb.AppendLine("M = T · Rz(ψ) · Ry(θ) · Rx(φ) · S  (vector cột)");
            sb.Append(m.ToMultiline());
            Matrix3D w = group.Value;
            sb.AppendLine();
            sb.AppendLine("WPF Transform3DGroup.Value (vector hàng = chuyển vị):");
            sb.AppendLine($"  [{F(w.M11),8}{F(w.M12),8}{F(w.M13),8}{F(w.M14),8} ]");
            sb.AppendLine($"  [{F(w.M21),8}{F(w.M22),8}{F(w.M23),8}{F(w.M24),8} ]");
            sb.AppendLine($"  [{F(w.M31),8}{F(w.M32),8}{F(w.M33),8}{F(w.M34),8} ]");
            sb.AppendLine($"  [{F(w.OffsetX),8}{F(w.OffsetY),8}{F(w.OffsetZ),8}{F(w.M44),8} ]");
            sb.AppendLine(Mat4.FromWpf(w).ApproxEquals(m) ? "→ KHỚP với M tự tính" : "→ KHÁC M tự tính!");

            sb.AppendLine();
            sb.AppendLine("Quaternion q = qZ(ψ) · qY(θ) · qX(φ):");
            sb.AppendLine($"  w = {F(q.W)}   x = {F(q.X)}   y = {F(q.Y)}   z = {F(q.Z)}");
            sb.AppendLine($"  |q| = {F(Math.Sqrt(q.W * q.W + q.X * q.X + q.Y * q.Y + q.Z * q.Z))}   góc quay tương đương = {F(q.AngleDeg)}°");

            // 3. Gimbal lock: Ry(±90°) đưa trục X về trùng trục Z → yaw và roll cùng quay quanh Z
            if (Math.Abs(Math.Abs(pitch) - 90) < 1e-9)
            {
                double eff = pitch > 0 ? yaw - roll : yaw + roll;
                sb.AppendLine();
                sb.AppendLine("⚠ GIMBAL LOCK (θ = ±90°):");
                sb.AppendLine(pitch > 0
                    ? $"  Rz(ψ)·Ry(90°)·Rx(φ) = Rz(ψ − φ)·Ry(90°); ψ − φ = {F(eff)}°"
                    : $"  Rz(ψ)·Ry(−90°)·Rx(φ) = Rz(ψ + φ)·Ry(−90°); ψ + φ = {F(eff)}°");
                sb.AppendLine("  Kéo yaw hay roll đều quay quanh cùng một trục → mất 1 bậc tự do.");
            }

            sb.AppendLine();
            sb.AppendLine("Đỉnh đầu dầm P = (1; 0; 0) → P' = M·P:");
            var p = m.Apply(1, 0, 0);
            sb.AppendLine($"  ({F(p.X)}; {F(p.Y)}; {F(p.Z)})");
            TxtTransformLog.Text = sb.ToString();
            Hud1.Text = "Dầm xám: Transform3DGroup  ·  trục đỏ X, lục Y, lam Z";
        }

        private static string F(double v) => Mat4.Fmt(v);

        private void ResetTransform_Click(object sender, RoutedEventArgs e)
        {
            TxS.Value = TyS.Value = TzS.Value = 0;
            SS.Value = 1;
            YawS.Value = PitchS.Value = RollS.Value = 0;
        }

        private void Gimbal_Click(object sender, RoutedEventArgs e)
        {
            YawS.Value = 30; PitchS.Value = 90; RollS.Value = 0;
        }

        // ================================================================ EULER ↔ SLERP
        private void Slerp_Click(object sender, RoutedEventArgs e)
        {
            StopDemo();
            if (View1.Children.Contains(_objVisual)) View1.Children.Remove(_objVisual);
            View1.Children.Add(_demoVisual);
            _t0 = DateTime.Now;
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _timer.Tick += (_, _) => DemoTick();
            _timer.Start();
        }

        private void DemoTick()
        {
            double t = Math.Min((DateTime.Now - _t0).TotalSeconds / 3.0, 1.0);

            // Dầm xám (bên trái): nội suy TUYẾN TÍNH từng góc Euler
            double yaw = EulerA.Y + (EulerB.Y - EulerA.Y) * t;
            double pitch = EulerA.P + (EulerB.P - EulerA.P) * t;
            double roll = EulerA.R + (EulerB.R - EulerA.R) * t;
            var ge = new Transform3DGroup();
            ge.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0), roll)));
            ge.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 1, 0), pitch)));
            ge.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0, 0, 1), yaw)));
            ge.Children.Add(new TranslateTransform3D(-1.8, 0, 0.8));
            _demoEuler.Transform = ge;

            // Dầm cam (bên phải): Slerp – quay quanh MỘT trục cố định với vận tốc góc đều
            Quaternion qa = Quat.FromEulerZYX(EulerA.Y, EulerA.P, EulerA.R).ToWpf();
            Quaternion qb = Quat.FromEulerZYX(EulerB.Y, EulerB.P, EulerB.R).ToWpf();
            var gs = new Transform3DGroup();
            gs.Children.Add(new RotateTransform3D(new QuaternionRotation3D(Quaternion.Slerp(qa, qb, t))));
            gs.Children.Add(new TranslateTransform3D(1.8, 0, 0.8));
            _demoSlerp.Transform = gs;

            Hud1.Text = $"t = {t:0.00}   ·   xám (trái): nội suy Euler   ·   cam (phải): Slerp quaternion   ·   cùng hướng đầu và cuối";
            if (t >= 1) _timer?.Stop();
        }

        private void StopDemo()
        {
            if (_timer is null) return;
            _timer.Stop();
            _timer = null;
            View1.Children.Remove(_demoVisual);
            if (!View1.Children.Contains(_objVisual)) View1.Children.Add(_objVisual);
        }
    }
}
