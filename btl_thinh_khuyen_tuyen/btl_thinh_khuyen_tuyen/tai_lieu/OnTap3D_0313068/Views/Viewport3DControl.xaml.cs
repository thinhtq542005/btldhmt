// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace OnTap3D_0313068.Views;

public partial class Viewport3DControl : UserControl
{
    private double _theta = -2.2, _phi = 0.5, _r = 15;
    private Point _lastMouse;
    private Point3D _target = new(0, 0, 0);

    public Viewport3DControl()
    {
        InitializeComponent();
    }

    // Đặt nội dung scene (Model3DGroup) vào viewport
    public void SetScene(Model3DGroup scene)
    {
        View3D.Children.Clear();
        View3D.Children.Add(new ModelVisual3D { Content = scene });
        UpdateCamera();
    }

    // Reset camera về vị trí nhìn toàn cảnh
    public void ResetCamera(Point3D target, double distance)
    {
        _target = target;
        _r = distance;
        _theta = -2.2;
        _phi = 0.5;
        UpdateCamera();
    }

    private void UpdateCamera()
    {
        var eye = _target + new Vector3D(
            _r * Math.Cos(_phi) * Math.Cos(_theta),
            _r * Math.Cos(_phi) * Math.Sin(_theta),
            _r * Math.Sin(_phi));
        View3D.Camera = new PerspectiveCamera(eye, _target - eye, new Vector3D(0, 0, 1), 45)
        { NearPlaneDistance = 0.01, FarPlaneDistance = 2000 };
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
        _r = Math.Clamp(_r * (e.Delta > 0 ? 0.9 : 1 / 0.9), 0.3, 500);
        UpdateCamera();
    }
}
