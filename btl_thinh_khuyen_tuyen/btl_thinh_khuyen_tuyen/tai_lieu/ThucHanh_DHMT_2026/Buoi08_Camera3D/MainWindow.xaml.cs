// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 08 (Buổi 8) – Toán học 3D, pipeline và camera
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab08_Camera3D
{
    /// <summary>
    /// Khởi tạo hai khung 3D và điều khiển camera quỹ đạo (orbit) bằng chuột.
    /// Tab 1: MainWindow.Transform.cs · Tab 2: MainWindow.Camera.cs
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly Vector3D Up = new(0, 0, 1);       // Z hướng lên (như phần mềm kết cấu)

        public MainWindow()
        {
            InitializeComponent();
            InitTransformTab();
            InitCameraTab();
        }

        /// <summary>Tọa độ cầu → vị trí camera quanh tâm (góc phương vị az trong mặt XY, góc nâng el so với mặt XY).</summary>
        private static Point3D OrbitPosition(Point3D target, double azDeg, double elDeg, double dist)
        {
            double az = azDeg * Math.PI / 180, el = elDeg * Math.PI / 180;
            return target + dist * new Vector3D(Math.Cos(el) * Math.Cos(az), Math.Cos(el) * Math.Sin(az), Math.Sin(el));
        }

        // ================================================================ ORBIT BẰNG CHUỘT (dùng chung 2 tab)
        private Point? _dragLast;

        private void Orbit_Down(object sender, MouseButtonEventArgs e)
        {
            _dragLast = e.GetPosition((IInputElement)sender);
            ((UIElement)sender).CaptureMouse();
        }

        private void Orbit_Up(object sender, MouseButtonEventArgs e)
        {
            _dragLast = null;
            ((UIElement)sender).ReleaseMouseCapture();
        }

        private void Orbit_Move(object sender, MouseEventArgs e)
        {
            if (_dragLast is not Point last) return;
            Point p = e.GetPosition((IInputElement)sender);
            double dAz = -(p.X - last.X) * 0.4, dEl = (p.Y - last.Y) * 0.3;
            _dragLast = p;
            if ((string)((FrameworkElement)sender).Tag == "1")
            {
                _az1 = (_az1 + dAz + 360) % 360;
                _el1 = Math.Clamp(_el1 + dEl, -85, 85);
                UpdateCamera1();
            }
            else
            {
                AzS.Value = (AzS.Value + dAz + 360) % 360;      // đổi slider → Camera_Changed tự chạy
                ElS.Value = Math.Clamp(ElS.Value + dEl, ElS.Minimum, ElS.Maximum);
            }
        }

        private void Orbit_Wheel(object sender, MouseWheelEventArgs e)
        {
            double k = e.Delta > 0 ? 1 / 1.15 : 1.15;
            if ((string)((FrameworkElement)sender).Tag == "1")
            {
                _dist1 = Math.Clamp(_dist1 * k, 3, 40);
                UpdateCamera1();
            }
            else if (RbOrtho.IsChecked == true)
                OrthoS.Value = Math.Clamp(OrthoS.Value * k, OrthoS.Minimum, OrthoS.Maximum);
            else
                DistS.Value = Math.Clamp(DistS.Value * k, DistS.Minimum, DistS.Maximum);
        }
    }
}
