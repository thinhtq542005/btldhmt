// Học phần Đồ họa máy tính (HUCE) – Lab 11: sinh lưới có tọa độ UV
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Windows;
using System.Windows.Media.Media3D;

namespace Lab11_MaterialTexture;

public static class MeshFactory
{
    private static void Quad(MeshGeometry3D m, Point3D a, Point3D b, Point3D c, Point3D d, Vector3D n, Point ua, Point ub, Point uc, Point ud)
    {
        int i = m.Positions.Count;
        m.Positions.Add(a); m.Positions.Add(b); m.Positions.Add(c); m.Positions.Add(d);
        for (int k = 0; k < 4; k++) m.Normals.Add(n);
        m.TextureCoordinates.Add(ua); m.TextureCoordinates.Add(ub); m.TextureCoordinates.Add(uc); m.TextureCoordinates.Add(ud);
        foreach (int t in new[] { 0, 1, 2, 0, 2, 3 }) m.TriangleIndices.Add(i + t);
    }

    /// <summary>Hộp 24 đỉnh. UV theo mét: u = khoảng cách ngang trên mặt / tileW; v = khoảng cách từ mép trên / tileH (v hướng xuống như WPF).</summary>
    public static MeshGeometry3D Box(double x0, double y0, double z0, double x1, double y1, double z1, double tileW, double tileH)
    {
        var m = new MeshGeometry3D();
        double w = x1 - x0, d = y1 - y0, h = z1 - z0;
        // Mặt trước (−Y): nhìn từ −Y, u tăng theo +X
        Quad(m, new(x0, y0, z0), new(x1, y0, z0), new(x1, y0, z1), new(x0, y0, z1), new(0, -1, 0), new(0, h / tileH), new(w / tileW, h / tileH), new(w / tileW, 0), new(0, 0));
        // Mặt sau (+Y): nhìn từ +Y, u tăng theo −X
        Quad(m, new(x1, y1, z0), new(x0, y1, z0), new(x0, y1, z1), new(x1, y1, z1), new(0, 1, 0), new(0, h / tileH), new(w / tileW, h / tileH), new(w / tileW, 0), new(0, 0));
        // Mặt phải (+X): u tăng theo +Y
        Quad(m, new(x1, y0, z0), new(x1, y1, z0), new(x1, y1, z1), new(x1, y0, z1), new(1, 0, 0), new(0, h / tileH), new(d / tileW, h / tileH), new(d / tileW, 0), new(0, 0));
        // Mặt trái (−X): u tăng theo −Y
        Quad(m, new(x0, y1, z0), new(x0, y0, z0), new(x0, y0, z1), new(x0, y1, z1), new(-1, 0, 0), new(0, h / tileH), new(d / tileW, h / tileH), new(d / tileW, 0), new(0, 0));
        // Mặt trên (+Z): u = x, v = (y1 − y)
        Quad(m, new(x0, y0, z1), new(x1, y0, z1), new(x1, y1, z1), new(x0, y1, z1), new(0, 0, 1), new(0, d / tileH), new(w / tileW, d / tileH), new(w / tileW, 0), new(0, 0));
        // Mặt dưới (−Z)
        Quad(m, new(x0, y1, z0), new(x1, y1, z0), new(x1, y0, z0), new(x0, y0, z0), new(0, 0, -1), new(0, d / tileH), new(w / tileW, d / tileH), new(w / tileW, 0), new(0, 0));
        m.Freeze(); return m;
    }

    /// <summary>Thân trụ cạnh mềm, seg + 1 cột đỉnh (seam tại θ = 0). uRepeat, vRepeat: số lần lặp quanh trụ và theo chiều cao.</summary>
    public static MeshGeometry3D Cylinder(Point3D c, double r, double h, int seg, double uRepeat, double vRepeat)
    {
        var m = new MeshGeometry3D();
        for (int i = 0; i <= seg; i++)
        {
            double th = 2 * Math.PI * i / seg, cx = Math.Cos(th), sy = Math.Sin(th);
            m.Positions.Add(new Point3D(c.X + r * cx, c.Y + r * sy, c.Z)); m.Positions.Add(new Point3D(c.X + r * cx, c.Y + r * sy, c.Z + h));
            m.Normals.Add(new Vector3D(cx, sy, 0)); m.Normals.Add(new Vector3D(cx, sy, 0));
            m.TextureCoordinates.Add(new Point(uRepeat * i / seg, vRepeat)); m.TextureCoordinates.Add(new Point(uRepeat * i / seg, 0));
        }
        for (int i = 0; i < seg; i++)
        {
            int a = 2 * i, b = a + 1, c2 = a + 2, d = a + 3;                 // a: dưới, b: trên, c2: dưới kế, d: trên kế
            foreach (int t in new[] { a, c2, d, a, d, b }) m.TriangleIndices.Add(t);
        }
        m.Freeze(); return m;
    }

    /// <summary>Cầu kinh – vĩ độ: u = θ/2π · uRepeat, v = φ/π · vRepeat.</summary>
    public static MeshGeometry3D Sphere(Point3D c, double r, int seg, double uRepeat = 1, double vRepeat = 1)
    {
        var m = new MeshGeometry3D(); int rings = seg / 2;
        for (int j = 0; j <= rings; j++)
        {
            double phi = Math.PI * j / rings;
            for (int i = 0; i <= seg; i++)
            {
                double th = 2 * Math.PI * i / seg;
                var n = new Vector3D(Math.Sin(phi) * Math.Cos(th), Math.Sin(phi) * Math.Sin(th), Math.Cos(phi));
                m.Positions.Add(new Point3D(c.X + r * n.X, c.Y + r * n.Y, c.Z + r * n.Z)); m.Normals.Add(n);
                m.TextureCoordinates.Add(new Point(uRepeat * i / seg, vRepeat * j / rings));
            }
        }
        for (int j = 0; j < rings; j++)
            for (int i = 0; i < seg; i++)
            {
                int a = j * (seg + 1) + i, b = a + 1, d = a + seg + 1, e = d + 1;
                foreach (int t in new[] { a, d, e, a, e, b }) m.TriangleIndices.Add(t);
            }
        m.Freeze(); return m;
    }
}
