// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Các hàm phụ trợ: đèn, trục tọa độ, dựng hộp, hình trụ, kéo tiết diện
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace OnTap3D_0313068;

public static class SceneHelpers
{
    // ─── ĐÈN ───────────────────────────────────────────────────────────────
    public static Model3DGroup Lights()
    {
        var g = new Model3DGroup();
        g.Children.Add(new AmbientLight(Color.FromRgb(80, 80, 80)));
        g.Children.Add(new DirectionalLight(Color.FromRgb(200, 200, 200), new Vector3D(1, 2, -3)));
        g.Children.Add(new DirectionalLight(Color.FromRgb(80, 80, 80), new Vector3D(-2, -1, -1)));
        return g;
    }

    // ─── TRỤC TỌA ĐỘ ───────────────────────────────────────────────────────
    public static Model3DGroup Axes(double len = 1.0)
    {
        const double w = 0.012;
        var g = new Model3DGroup();
        g.Children.Add(MakeBox(new Point3D(0, -w, -w), new Point3D(len, w, w), Colors.Red));     // X đỏ
        g.Children.Add(MakeBox(new Point3D(-w, 0, -w), new Point3D(w, len, w), Colors.Green));   // Y xanh lá
        g.Children.Add(MakeBox(new Point3D(-w, -w, 0), new Point3D(w, w, len), Colors.Blue));    // Z xanh dương
        return g;
    }

    // ─── HỘP THẲNG TRỤC (tự phát sáng) ────────────────────────────────────
    public static GeometryModel3D MakeBox(Point3D min, Point3D max, Color color, bool emissive = true)
    {
        var mesh = BuildBox(min, max);
        Material mat = emissive
            ? (Material)new EmissiveMaterial(new SolidColorBrush(color))
            : new DiffuseMaterial(new SolidColorBrush(color));
        return new GeometryModel3D(mesh, mat) { BackMaterial = mat };
    }

    // ─── XÂY LƯỚI HỘP (6 mặt kín, cứng) ──────────────────────────────────
    public static MeshGeometry3D BuildBox(Point3D min, Point3D max)
    {
        double x0 = min.X, y0 = min.Y, z0 = min.Z;
        double x1 = max.X, y1 = max.Y, z1 = max.Z;
        // 8 góc
        var c = new Point3D[]
        {
            new(x0,y0,z0), new(x1,y0,z0), new(x1,y1,z0), new(x0,y1,z0), // đáy 0-3
            new(x0,y0,z1), new(x1,y0,z1), new(x1,y1,z1), new(x0,y1,z1)  // trên 4-7
        };
        // 6 mặt: (4 đỉnh, pháp tuyến)
        int[][] faces = {
            new[]{0,1,5,4}, new[]{1,2,6,5}, new[]{2,3,7,6},
            new[]{3,0,4,7}, new[]{4,5,6,7}, new[]{1,0,3,2}
        };
        var normals = new Vector3D[]
        {
            new(0,-1,0), new(1,0,0), new(0,1,0),
            new(-1,0,0), new(0,0,1), new(0,0,-1)
        };
        return BuildFaces(c, faces, normals);
    }

    // ─── XÂY LƯỚI HỘP TỪ GÓC DƯỚI-TRÁI-TRƯỚC VÀ KÍCH THƯỚC ──────────────
    // origin = tâm mặt đáy, sx=chiều X, sy=chiều Y, sz=chiều cao Z
    public static MeshGeometry3D BuildBoxCentered(Point3D baseCenter, double sx, double sy, double sz)
    {
        var min = new Point3D(baseCenter.X - sx / 2, baseCenter.Y - sy / 2, baseCenter.Z);
        var max = new Point3D(baseCenter.X + sx / 2, baseCenter.Y + sy / 2, baseCenter.Z + sz);
        return BuildBox(min, max);
    }

    // Xây lưới từ danh sách mặt tứ giác
    static MeshGeometry3D BuildFaces(Point3D[] corners, int[][] faces, Vector3D[] normals)
    {
        var mesh = new MeshGeometry3D();
        for (int f = 0; f < faces.Length; f++)
        {
            int start = mesh.Positions.Count;
            for (int k = 0; k < 4; k++)
            {
                mesh.Positions.Add(corners[faces[f][k]]);
                mesh.Normals.Add(normals[f]);
            }
            mesh.TriangleIndices.Add(start); mesh.TriangleIndices.Add(start + 1); mesh.TriangleIndices.Add(start + 2);
            mesh.TriangleIndices.Add(start); mesh.TriangleIndices.Add(start + 2); mesh.TriangleIndices.Add(start + 3);
        }
        return mesh;
    }

    // ─── HÌNH TRỤ (đa giác n cạnh, pháp tuyến mềm) ─────────────────────────
    // cx,cy = tâm, r = bán kính, z0 = đáy, z1 = đỉnh, n = số cạnh
    public static MeshGeometry3D BuildCylinder(double cx, double cy, double r, double z0, double z1, int n = 32)
    {
        var mesh = new MeshGeometry3D();
        double dAng = 2 * Math.PI / n;

        // Mặt bên - pháp tuyến mềm (smooth)
        for (int i = 0; i < n; i++)
        {
            double a0 = i * dAng, a1 = (i + 1) * dAng;
            double cos0 = Math.Cos(a0), sin0 = Math.Sin(a0);
            double cos1 = Math.Cos(a1), sin1 = Math.Sin(a1);

            // 4 đỉnh của mảnh tứ giác
            var p00 = new Point3D(cx + r * cos0, cy + r * sin0, z0);
            var p10 = new Point3D(cx + r * cos1, cy + r * sin1, z0);
            var p11 = new Point3D(cx + r * cos1, cy + r * sin1, z1);
            var p01 = new Point3D(cx + r * cos0, cy + r * sin0, z1);

            // pháp tuyến theo hướng bán kính
            var n0 = new Vector3D(cos0, sin0, 0);
            var n1 = new Vector3D(cos1, sin1, 0);

            int s = mesh.Positions.Count;
            mesh.Positions.Add(p00); mesh.Normals.Add(n0);
            mesh.Positions.Add(p10); mesh.Normals.Add(n1);
            mesh.Positions.Add(p11); mesh.Normals.Add(n1);
            mesh.Positions.Add(p01); mesh.Normals.Add(n0);
            mesh.TriangleIndices.Add(s); mesh.TriangleIndices.Add(s + 1); mesh.TriangleIndices.Add(s + 2);
            mesh.TriangleIndices.Add(s); mesh.TriangleIndices.Add(s + 2); mesh.TriangleIndices.Add(s + 3);
        }

        // Mặt đáy (z0) và mặt trên (z1)
        AddCircleCap(mesh, cx, cy, r, z0, n, false);
        AddCircleCap(mesh, cx, cy, r, z1, n, true);

        return mesh;
    }

    static void AddCircleCap(MeshGeometry3D mesh, double cx, double cy, double r, double z, int n, bool up)
    {
        var nv = new Vector3D(0, 0, up ? 1 : -1);
        int start = mesh.Positions.Count;
        // tâm
        mesh.Positions.Add(new Point3D(cx, cy, z)); mesh.Normals.Add(nv);
        for (int i = 0; i < n; i++)
        {
            double a = i * 2 * Math.PI / n;
            mesh.Positions.Add(new Point3D(cx + r * Math.Cos(a), cy + r * Math.Sin(a), z));
            mesh.Normals.Add(nv);
        }
        for (int i = 0; i < n; i++)
        {
            int a = start + 1 + i, b = start + 1 + (i + 1) % n;
            if (up) { mesh.TriangleIndices.Add(start); mesh.TriangleIndices.Add(a); mesh.TriangleIndices.Add(b); }
            else    { mesh.TriangleIndices.Add(start); mesh.TriangleIndices.Add(b); mesh.TriangleIndices.Add(a); }
        }
    }

    // ─── KÉO TIẾT DIỆN DỌC ĐOẠN THẲNG (cho dầm/cột tiết diện I) ───────────
    // profile: danh sách đỉnh tiết diện (đa giác) trong mặt phẳng cục bộ (u,v)
    // p0, p1: hai đầu thanh trong không gian 3D
    // up: hướng "lên" của tiết diện (gần trục Z)
    public static MeshGeometry3D ExtrudeProfile(System.Windows.Point[] profile, Point3D p0, Point3D p1, Vector3D up)
    {
        var mesh = new MeshGeometry3D();
        int n = profile.Length;

        // Hệ trục cục bộ
        Vector3D axisZ = p1 - p0; axisZ.Normalize();         // dọc thanh
        Vector3D axisU = Vector3D.CrossProduct(up, axisZ); axisU.Normalize(); // ngang
        Vector3D axisV = Vector3D.CrossProduct(axisZ, axisU); axisV.Normalize(); // lên

        // Hàm chuyển tọa độ 2D profile → 3D tại đầu thanh
        Point3D ToWorld(Point3D origin, System.Windows.Point pt) =>
            origin + axisU * pt.X + axisV * pt.Y;

        // Mặt bên: n tứ giác
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            var a0 = ToWorld(p0, profile[i]);
            var a1 = ToWorld(p0, profile[j]);
            var b0 = ToWorld(p1, profile[i]);
            var b1 = ToWorld(p1, profile[j]);

            // pháp tuyến mặt bên (hướng ra ngoài)
            var edge = a1 - a0; edge.Normalize();
            var nv = Vector3D.CrossProduct(edge, axisZ); nv.Normalize();

            int s = mesh.Positions.Count;
            mesh.Positions.Add(a0); mesh.Normals.Add(nv);
            mesh.Positions.Add(a1); mesh.Normals.Add(nv);
            mesh.Positions.Add(b1); mesh.Normals.Add(nv);
            mesh.Positions.Add(b0); mesh.Normals.Add(nv);
            mesh.TriangleIndices.Add(s); mesh.TriangleIndices.Add(s+1); mesh.TriangleIndices.Add(s+2);
            mesh.TriangleIndices.Add(s); mesh.TriangleIndices.Add(s+2); mesh.TriangleIndices.Add(s+3);
        }

        // Nắp hai đầu (chia fan từ đỉnh 0)
        AddProfileCap(mesh, profile, p0, axisU, axisV, false);
        AddProfileCap(mesh, profile, p1, axisU, axisV, true);

        return mesh;
    }

    static void AddProfileCap(MeshGeometry3D mesh, System.Windows.Point[] profile, Point3D origin,
                               Vector3D axisU, Vector3D axisV, bool flip)
    {
        int n = profile.Length;
        int start = mesh.Positions.Count;
        var nv = flip ? Vector3D.CrossProduct(axisU, axisV) : Vector3D.CrossProduct(axisV, axisU);
        nv.Normalize();
        foreach (var pt in profile)
        {
            mesh.Positions.Add(origin + axisU * pt.X + axisV * pt.Y);
            mesh.Normals.Add(nv);
        }
        for (int i = 1; i < n - 1; i++)
        {
            if (flip)
            {
                mesh.TriangleIndices.Add(start); mesh.TriangleIndices.Add(start + i); mesh.TriangleIndices.Add(start + i + 1);
            }
            else
            {
                mesh.TriangleIndices.Add(start); mesh.TriangleIndices.Add(start + i + 1); mesh.TriangleIndices.Add(start + i);
            }
        }
    }

    // ─── VẬT LIỆU ───────────────────────────────────────────────────────────
    public static Material Mat(Color c) => new DiffuseMaterial(new SolidColorBrush(c));
    public static Material MatBack() => new DiffuseMaterial(Brushes.Red);

    public static GeometryModel3D Geo(MeshGeometry3D mesh, Color color)
        => new GeometryModel3D(mesh, Mat(color)) { BackMaterial = MatBack() };
}
