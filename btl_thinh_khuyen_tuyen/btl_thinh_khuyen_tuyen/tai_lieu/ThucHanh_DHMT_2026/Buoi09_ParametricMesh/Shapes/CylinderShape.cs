// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : Shapes/CylinderShape.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Trụ tròn trục Z, đáy tại z = 0, bán kính R, cao H (ví dụ: cột tròn).
    /// Thân: Smooth → đỉnh dùng chung theo cột, pháp tuyến hướng kính (cos θ, sin θ, 0);
    ///        không Smooth → mỗi mặt bên 4 đỉnh riêng (hình lăng trụ đa giác).
    /// Nắp, đáy: luôn tách đỉnh (cạnh cứng giữa thân và nắp) – cùng một vị trí nhưng hai pháp tuyến.
    /// Đường nối (seam): cột đỉnh i = Segments trùng vị trí cột 0 nhưng u = 1 thay vì 0.
    /// </summary>
    public class CylinderShape : Shape3D
    {
        public double R { get; set; } = 1;
        public double H { get; set; } = 3;
        public bool Caps { get; set; } = true;
        public override string Name => "Trụ (Cylinder)";

        /// <summary>Bán kính đỉnh trên; trụ = R, nón = 0 (lớp ConeShape ghi đè).</summary>
        protected virtual double TopRadius => R;

        protected override void Build(MeshBuilder b)
        {
            int n = Math.Max(3, Segments);
            double r0 = R, r1 = TopRadius;
            // Pháp tuyến mặt bên của khối tròn xoay có đường sinh nghiêng: (H·cos θ, H·sin θ, r0 − r1)
            Vector3D SideNormal(double t) => new(H * Math.Cos(t), H * Math.Sin(t), r0 - r1);
            Point3D Bottom(double t) => new(r0 * Math.Cos(t), r0 * Math.Sin(t), 0);
            Point3D Top(double t) => new(r1 * Math.Cos(t), r1 * Math.Sin(t), H);

            if (Smooth)
            {
                // n + 1 cột đỉnh (cột cuối lặp cột đầu để u chạy 0 → 1)
                int first = b.VertexCount;
                for (int i = 0; i <= n; i++)
                {
                    double t = 2 * Math.PI * i / n, u = (double)i / n;
                    // Đỉnh nón (r1 = 0): mỗi cột một đỉnh riêng, pháp tuyến lấy giữa ô để tránh pháp tuyến suy biến
                    double tTop = r1 == 0 ? 2 * Math.PI * (i + 0.5) / n : t;
                    b.Vertex(Bottom(t), SideNormal(t), new Point(u, 1));
                    b.Vertex(Top(t), SideNormal(tTop), new Point(u, 0));
                }
                for (int i = 0; i < n; i++)
                {
                    int a = first + 2 * i, c = a + 2;           // a: đáy cột i, a+1: đỉnh cột i
                    if (r1 == 0) b.Triangle(a, c, a + 1);       // nón: tam giác
                    else b.Quad(a, c, c + 1, a + 1);
                }
            }
            else
            {
                for (int i = 0; i < n; i++)
                {
                    double t0 = 2 * Math.PI * i / n, t1 = 2 * Math.PI * (i + 1) / n;
                    double u0 = (double)i / n, u1 = (double)(i + 1) / n;
                    if (r1 == 0)
                        b.FlatTriangle(Bottom(t0), Bottom(t1), Top(t0), new Point(u0, 1), new Point(u1, 1), new Point((u0 + u1) / 2, 0));
                    else
                        b.FlatQuad(Bottom(t0), Bottom(t1), Top(t1), Top(t0), new Point(u0, 1), new Point(u1, 1), new Point(u1, 0), new Point(u0, 0));
                }
            }

            if (!Caps) return;
            Disc(b, 0, r0, new Vector3D(0, 0, -1), n);
            if (r1 > 0) Disc(b, H, r1, new Vector3D(0, 0, 1), n);
        }

        /// <summary>Đĩa tròn tại cao độ z: 1 đỉnh tâm + n + 1 đỉnh biên, tam giác quạt (triangle fan).</summary>
        private static void Disc(MeshBuilder b, double z, double r, Vector3D normal, int n)
        {
            int c = b.Vertex(new Point3D(0, 0, z), normal, new Point(0.5, 0.5));
            int first = b.VertexCount;
            for (int i = 0; i <= n; i++)
            {
                double t = 2 * Math.PI * i / n;
                b.Vertex(new Point3D(r * Math.Cos(t), r * Math.Sin(t), z), normal, new Point(0.5 + 0.5 * Math.Cos(t), 0.5 - 0.5 * Math.Sin(t)));
            }
            for (int i = 0; i < n; i++)
            {
                // Nhìn từ phía pháp tuyến phải là CCW: nắp trên (n = +Z) đi theo chiều tăng θ, đáy (n = −Z) đi ngược lại
                if (normal.Z > 0) b.Triangle(c, first + i, first + i + 1);
                else b.Triangle(c, first + i + 1, first + i);
            }
        }
    }

    /// <summary>Nón: trụ có bán kính đỉnh bằng 0 – ví dụ kế thừa và ghi đè (override).</summary>
    public sealed class ConeShape : CylinderShape
    {
        public override string Name => "Nón (Cone)";
        protected override double TopRadius => 0;
    }
}
