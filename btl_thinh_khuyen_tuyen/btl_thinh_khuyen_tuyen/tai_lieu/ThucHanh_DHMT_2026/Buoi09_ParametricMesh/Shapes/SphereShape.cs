// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : Shapes/SphereShape.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Cầu UV (kinh tuyến – vĩ tuyến), tâm gốc, bán kính R.
    /// Đỉnh (i, j): θ = 2π·i/Segments (kinh độ), φ = π·j/Stacks (từ cực bắc xuống cực nam).
    /// Smooth: pháp tuyến = vector từ tâm tới đỉnh / R (chính xác, không cần tính trung bình).
    /// </summary>
    public sealed class SphereShape : Shape3D
    {
        public double R { get; set; } = 1.5;
        public int Stacks { get; set; } = 12;
        public override string Name => "Cầu (UV sphere)";

        protected override void Build(MeshBuilder b)
        {
            int n = Math.Max(3, Segments), m = Math.Max(2, Stacks);
            Point3D P(int i, int j)
            {
                double t = 2 * Math.PI * i / n, f = Math.PI * j / m;
                return new Point3D(R * Math.Sin(f) * Math.Cos(t), R * Math.Sin(f) * Math.Sin(t), R * Math.Cos(f));
            }
            Point UV(int i, int j) => new((double)i / n, (double)j / m);

            if (Smooth)
            {
                for (int j = 0; j <= m; j++)
                    for (int i = 0; i <= n; i++)
                    {
                        var p = P(i, j);
                        b.Vertex(p, new Vector3D(p.X, p.Y, p.Z), UV(i, j));
                    }
                int I(int i, int j) => j * (n + 1) + i;
                for (int j = 0; j < m; j++)
                    for (int i = 0; i < n; i++)
                    {
                        // Ô (i, j): nhìn từ ngoài, đi (i,j+1) → (i+1,j+1) → (i+1,j) → (i,j) là CCW
                        // Ở hàng cực (j = 0 hoặc j + 1 = m) một trong hai tam giác suy biến (2 đỉnh trùng cực) → bỏ
                        if (j < m - 1) b.Triangle(I(i, j), I(i, j + 1), I(i + 1, j + 1));
                        if (j > 0) b.Triangle(I(i, j), I(i + 1, j + 1), I(i + 1, j));
                    }
            }
            else
            {
                for (int j = 0; j < m; j++)
                    for (int i = 0; i < n; i++)
                    {
                        if (j < m - 1) b.FlatTriangle(P(i, j), P(i, j + 1), P(i + 1, j + 1), UV(i, j), UV(i, j + 1), UV(i + 1, j + 1));
                        if (j > 0) b.FlatTriangle(P(i, j), P(i + 1, j + 1), P(i + 1, j), UV(i, j), UV(i + 1, j + 1), UV(i + 1, j));
                    }
            }
        }

        public override string Describe(MeshGeometry3D m) => base.Describe(m) + $"; {Segments} kinh tuyến × {Stacks} vĩ tuyến";
    }
}
