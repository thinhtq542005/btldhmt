// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : Shapes/BoxShape.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Windows;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Hộp tâm tại gốc, kích thước (Sx, Sy, Sz).
    /// Smooth = false (đúng): 6 mặt × 4 đỉnh = 24 đỉnh, mỗi mặt một pháp tuyến → góc cạnh sắc.
    /// Smooth = true (để so sánh): 8 đỉnh dùng chung, pháp tuyến trung bình → hộp trông "phồng", sai về hình ảnh.
    /// </summary>
    public sealed class BoxShape : Shape3D
    {
        public double Sx { get; set; } = 2;
        public double Sy { get; set; } = 2;
        public double Sz { get; set; } = 2;
        public override string Name => "Hộp (Box)";

        public BoxShape() => Smooth = false;

        protected override void Build(MeshBuilder b)
        {
            double x = Sx / 2, y = Sy / 2, z = Sz / 2;
            Point3D P(int i, int j, int k) => new(i == 0 ? -x : x, j == 0 ? -y : y, k == 0 ? -z : z);
            Point uv0 = new(0, 1), uv1 = new(1, 1), uv2 = new(1, 0), uv3 = new(0, 0);   // v hướng xuống trong ảnh

            if (!Smooth)
            {
                // Mỗi mặt liệt kê CCW khi nhìn từ NGOÀI hộp
                b.FlatQuad(P(1, 0, 0), P(1, 1, 0), P(1, 1, 1), P(1, 0, 1), uv0, uv1, uv2, uv3); // +X
                b.FlatQuad(P(0, 1, 0), P(0, 0, 0), P(0, 0, 1), P(0, 1, 1), uv0, uv1, uv2, uv3); // −X
                b.FlatQuad(P(1, 1, 0), P(0, 1, 0), P(0, 1, 1), P(1, 1, 1), uv0, uv1, uv2, uv3); // +Y
                b.FlatQuad(P(0, 0, 0), P(1, 0, 0), P(1, 0, 1), P(0, 0, 1), uv0, uv1, uv2, uv3); // −Y
                b.FlatQuad(P(0, 0, 1), P(1, 0, 1), P(1, 1, 1), P(0, 1, 1), uv0, uv1, uv2, uv3); // +Z (nắp)
                b.FlatQuad(P(0, 1, 0), P(1, 1, 0), P(1, 0, 0), P(0, 0, 0), uv0, uv1, uv2, uv3); // −Z (đáy)
                return;
            }

            // 8 đỉnh dùng chung: chỉ số i + 2j + 4k
            for (int k = 0; k < 2; k++)
                for (int j = 0; j < 2; j++)
                    for (int i = 0; i < 2; i++)
                    {
                        var p = P(i, j, k);
                        b.Vertex(p, new Vector3D(p.X, p.Y, p.Z), new Point(i, 1 - k));   // pháp tuyến = hướng từ tâm
                    }
            int I(int i, int j, int k) => i + 2 * j + 4 * k;
            b.Quad(I(1, 0, 0), I(1, 1, 0), I(1, 1, 1), I(1, 0, 1));
            b.Quad(I(0, 1, 0), I(0, 0, 0), I(0, 0, 1), I(0, 1, 1));
            b.Quad(I(1, 1, 0), I(0, 1, 0), I(0, 1, 1), I(1, 1, 1));
            b.Quad(I(0, 0, 0), I(1, 0, 0), I(1, 0, 1), I(0, 0, 1));
            b.Quad(I(0, 0, 1), I(1, 0, 1), I(1, 1, 1), I(0, 1, 1));
            b.Quad(I(0, 1, 0), I(1, 1, 0), I(1, 0, 0), I(0, 0, 0));
        }
    }
}
