using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace TuQuangThinh_0313068_BaiLapPhuong3D;

public static class SceneHelpers
{
    public static Model3DGroup Lights()
    {
        var g = new Model3DGroup();
        g.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(90, 90, 90)));
        g.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(200, 200, 200), new Vector3D(1, 2, -3)));
        g.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(80, 80, 80), new Vector3D(-2, -1, -1)));
        return g;
    }



}
