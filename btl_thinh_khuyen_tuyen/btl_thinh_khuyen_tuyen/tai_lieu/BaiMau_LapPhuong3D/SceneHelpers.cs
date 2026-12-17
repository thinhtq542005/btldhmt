// Bài mẫu: vẽ hình lập phương 3D có màu và texture PNG – Đồ họa máy tính (HUCE)
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
//
// Các hình phụ để quan sát: đèn, trục tọa độ, pháp tuyến, dấu điểm đặt. Không phải nội dung chính của bài.
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace BaiMau_LapPhuong3D;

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

    /// <summary>Hộp thẳng trục từ min đến max, vật liệu tự phát sáng (không phụ thuộc đèn).</summary>
    public static GeometryModel3D AxisBox(Point3D min, Point3D max, Color color)
    {
        double a = max.X - min.X, b = max.Y - min.Y, c = max.Z - min.Z;
        // Dùng lại chính CubeBuilder: dựng khối đơn vị rồi co giãn + tịnh tiến bằng Transform3D
        var mesh = CubeBuilder.Build(new Point3D(0, 0, 0), 1);
        var tg = new Transform3DGroup();
        tg.Children.Add(new TranslateTransform3D(0.5, 0.5, 0));              // khối [0;1]³
        tg.Children.Add(new ScaleTransform3D(a, b, c));
        tg.Children.Add(new TranslateTransform3D(min.X, min.Y, min.Z));
        return new GeometryModel3D(mesh, new EmissiveMaterial(new SolidColorBrush(color))) { Transform = tg };
    }

    /// <summary>Trục X đỏ, Y xanh lá, Z xanh dương tại gốc tọa độ O (0; 0; 0), dài len (m).</summary>
    public static Model3DGroup Axes(double len)
    {
        const double w = 0.01;
        var g = new Model3DGroup();
        g.Children.Add(AxisBox(new Point3D(0, -w, -w), new Point3D(len, w, w), Colors.Red));
        g.Children.Add(AxisBox(new Point3D(-w, 0, -w), new Point3D(w, len, w), Colors.Green));
        g.Children.Add(AxisBox(new Point3D(-w, -w, 0), new Point3D(w, w, len), Colors.Blue));
        return g;
    }

    /// <summary>Que màu xanh từ tâm mỗi mặt theo hướng pháp tuyến, dài len (m).</summary>
    public static Model3DGroup Normals(Point3D origin, double a, double len)
    {
        var g = new Model3DGroup();
        Point3D[] c = CubeBuilder.Corners(origin, a);
        const double w = 0.008;
        for (int f = 0; f < 6; f++)
        {
            int[] k = CubeBuilder.FaceCorners[f];
            // tâm mặt = trung bình 4 góc
            var center = new Point3D((c[k[0]].X + c[k[1]].X + c[k[2]].X + c[k[3]].X) / 4,
                                     (c[k[0]].Y + c[k[1]].Y + c[k[2]].Y + c[k[3]].Y) / 4,
                                     (c[k[0]].Z + c[k[1]].Z + c[k[2]].Z + c[k[3]].Z) / 4);
            Point3D tip = center + CubeBuilder.FaceNormals[f] * len;
            var min = new Point3D(Math.Min(center.X, tip.X) - w, Math.Min(center.Y, tip.Y) - w, Math.Min(center.Z, tip.Z) - w);
            var max = new Point3D(Math.Max(center.X, tip.X) + w, Math.Max(center.Y, tip.Y) + w, Math.Max(center.Z, tip.Z) + w);
            g.Children.Add(AxisBox(min, max, Colors.DodgerBlue));
        }
        return g;
    }

    /// <summary>Dấu điểm đặt: khối nhỏ màu cam tại origin.</summary>
    public static GeometryModel3D OriginMark(Point3D p, double size) =>
        AxisBox(new Point3D(p.X - size, p.Y - size, p.Z - size), new Point3D(p.X + size, p.Y + size, p.Z + size), Colors.DarkOrange);
}
