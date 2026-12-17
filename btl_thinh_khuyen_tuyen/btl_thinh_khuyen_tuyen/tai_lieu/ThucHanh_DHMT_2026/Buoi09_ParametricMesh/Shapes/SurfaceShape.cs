// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : Shapes/SurfaceShape.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Mặt z = f(x, y) trên miền [X0; X1] × [Y0; Y1], lưới Nx × Ny ô.
    /// Pháp tuyến giải tích: n = (−∂f/∂x, −∂f/∂y, 1), đạo hàm tính bằng sai phân trung tâm.
    /// Tọa độ u = (z − zmin)/(zmax − zmin) dùng để tra bản đồ màu (color map) dải ngang.
    /// </summary>
    public sealed class SurfaceShape : Shape3D
    {
        public Func<double, double, double> F { get; set; } = (x, y) => 0;
        public string Formula { get; set; } = "z = 0";
        public double X0 { get; set; } = -3;
        public double X1 { get; set; } = 3;
        public double Y0 { get; set; } = -3;
        public double Y1 { get; set; } = 3;
        public int Nx { get; set; } = 40;
        public int Ny { get; set; } = 40;
        public double ZMin { get; private set; }
        public double ZMax { get; private set; }
        public override string Name => "Mặt z = f(x, y)";

        protected override void Build(MeshBuilder b)
        {
            double hx = (X1 - X0) / Nx, hy = (Y1 - Y0) / Ny, e = 1e-4 * Math.Max(X1 - X0, Y1 - Y0);
            var z = new double[Nx + 1, Ny + 1];
            ZMin = double.MaxValue; ZMax = double.MinValue;
            for (int i = 0; i <= Nx; i++)
                for (int j = 0; j <= Ny; j++)
                {
                    z[i, j] = F(X0 + i * hx, Y0 + j * hy);
                    ZMin = Math.Min(ZMin, z[i, j]); ZMax = Math.Max(ZMax, z[i, j]);
                }
            double range = ZMax - ZMin < 1e-12 ? 1 : ZMax - ZMin;

            for (int j = 0; j <= Ny; j++)
                for (int i = 0; i <= Nx; i++)
                {
                    double x = X0 + i * hx, y = Y0 + j * hy;
                    double fx = (F(x + e, y) - F(x - e, y)) / (2 * e);
                    double fy = (F(x, y + e) - F(x, y - e)) / (2 * e);
                    // v chạy 0 → 1 theo y để hộp bao của UV là [0; 1]² (WPF ánh xạ brush theo hộp bao này)
                    b.Vertex(new Point3D(x, y, z[i, j]), new Vector3D(-fx, -fy, 1), new Point((z[i, j] - ZMin) / range, (double)j / Ny));
                }
            int I(int i, int j) => j * (Nx + 1) + i;
            for (int j = 0; j < Ny; j++)
                for (int i = 0; i < Nx; i++)
                    b.Quad(I(i, j), I(i + 1, j), I(i + 1, j + 1), I(i, j + 1));   // CCW nhìn từ trên (+Z)

            if (!Smooth) MeshBuilder.ComputeSmoothNormals(b.Mesh);   // so sánh: pháp tuyến trung bình mặt thay cho giải tích
        }

        public override string Describe(MeshGeometry3D m) =>
            $"{Formula}: {Nx} × {Ny} ô, {m.Positions.Count} đỉnh, {m.TriangleIndices.Count / 3} tam giác; z ∈ [{ZMin:0.###}; {ZMax:0.###}]; " +
            (Smooth ? "pháp tuyến giải tích" : "pháp tuyến trung bình các mặt kề");
    }
}
