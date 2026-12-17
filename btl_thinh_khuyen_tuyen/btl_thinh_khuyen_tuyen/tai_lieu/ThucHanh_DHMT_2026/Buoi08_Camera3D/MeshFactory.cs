// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 08 (Buổi 8) – Toán học 3D, pipeline và camera
//  Tệp       : MeshFactory.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab08_Camera3D
{
    /// <summary>
    /// Sinh lưới tam giác (MeshGeometry3D) cho hình hộp. Buổi 9 học chi tiết Positions, TriangleIndices, Normals;
    /// ở Buổi 8 chỉ cần biết: mỗi mặt 4 đỉnh + 1 pháp tuyến, 2 tam giác, đỉnh xếp NGƯỢC chiều kim đồng hồ khi nhìn từ ngoài.
    /// </summary>
    public static class MeshFactory
    {
        /// <summary>Hộp có góc nhỏ nhất (x0, y0, z0) và kích thước (sx, sy, sz).</summary>
        public static MeshGeometry3D Box(double x0, double y0, double z0, double sx, double sy, double sz)
        {
            var m = new MeshGeometry3D();
            Point3D V(int i, int j, int k) => new(x0 + i * sx, y0 + j * sy, z0 + k * sz);
            void Face(Vector3D n, Point3D a, Point3D b, Point3D c, Point3D d)
            {
                int i0 = m.Positions.Count;
                foreach (var p in new[] { a, b, c, d }) { m.Positions.Add(p); m.Normals.Add(n); }
                foreach (int t in new[] { 0, 1, 2, 0, 2, 3 }) m.TriangleIndices.Add(i0 + t);
            }
            Face(new Vector3D(1, 0, 0), V(1, 0, 0), V(1, 1, 0), V(1, 1, 1), V(1, 0, 1));
            Face(new Vector3D(-1, 0, 0), V(0, 1, 0), V(0, 0, 0), V(0, 0, 1), V(0, 1, 1));
            Face(new Vector3D(0, 1, 0), V(1, 1, 0), V(0, 1, 0), V(0, 1, 1), V(1, 1, 1));
            Face(new Vector3D(0, -1, 0), V(0, 0, 0), V(1, 0, 0), V(1, 0, 1), V(0, 0, 1));
            Face(new Vector3D(0, 0, 1), V(0, 0, 1), V(1, 0, 1), V(1, 1, 1), V(0, 1, 1));
            Face(new Vector3D(0, 0, -1), V(0, 1, 0), V(1, 1, 0), V(1, 0, 0), V(0, 0, 0));
            m.Freeze();                                  // không đổi nữa → WPF vẽ nhanh hơn
            return m;
        }

        /// <summary>Hộp đặt theo tâm.</summary>
        public static MeshGeometry3D BoxCentered(double cx, double cy, double cz, double sx, double sy, double sz)
            => Box(cx - sx / 2, cy - sy / 2, cz - sz / 2, sx, sy, sz);

        public static GeometryModel3D Model(MeshGeometry3D mesh, Color color)
        {
            var mat = new DiffuseMaterial(new SolidColorBrush(color));
            mat.Freeze();
            return new GeometryModel3D(mesh, mat) { BackMaterial = mat };
        }

        /// <summary>Ba trục tọa độ X (đỏ), Y (lục), Z (lam) dài len, gốc tại origin.</summary>
        public static Model3DGroup Axes(Point3D o, double len, double t = 0.05)
        {
            var g = new Model3DGroup();
            g.Children.Add(Model(Box(o.X, o.Y - t / 2, o.Z - t / 2, len, t, t), Color.FromRgb(0xD3, 0x2F, 0x2F)));
            g.Children.Add(Model(Box(o.X - t / 2, o.Y, o.Z - t / 2, t, len, t), Color.FromRgb(0x38, 0x8E, 0x3C)));
            g.Children.Add(Model(Box(o.X - t / 2, o.Y - t / 2, o.Z, t, t, len), Color.FromRgb(0x19, 0x76, 0xD2)));
            return g;
        }
    }
}
