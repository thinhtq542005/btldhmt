// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : Shapes/SlabShape.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Windows;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Ô sàn chữ nhật Lx × Ly, mặt trên ở cao độ Z, dày T (T = 0: chỉ một mặt phẳng – bài tập về nhà 6).
    /// UV theo mét: u = x / TileSize, v = y / TileSize → vật liệu lát gạch lặp lại đúng kích thước thật.
    /// </summary>
    public sealed class SlabShape : Shape3D
    {
        public double Lx { get; set; } = 6;
        public double Ly { get; set; } = 4.5;
        public double Z { get; set; } = 0;
        public double T { get; set; } = 0.15;
        public double TileSize { get; set; } = 0.6;     // gạch 600 × 600
        public override string Name => "Ô sàn (Slab)";

        public SlabShape() => Smooth = false;

        protected override void Build(MeshBuilder b)
        {
            Point UV(double x, double y) => new(x / TileSize, y / TileSize);
            Point3D P(double x, double y, double z) => new(x, y, z);
            double z1 = Z, z0 = Z - T;

            // Mặt trên (+Z): CCW khi nhìn từ trên xuống
            b.FlatQuad(P(0, 0, z1), P(Lx, 0, z1), P(Lx, Ly, z1), P(0, Ly, z1), UV(0, 0), UV(Lx, 0), UV(Lx, Ly), UV(0, Ly));
            if (T <= 0) return;

            b.FlatQuad(P(0, Ly, z0), P(Lx, Ly, z0), P(Lx, 0, z0), P(0, 0, z0), UV(0, Ly), UV(Lx, Ly), UV(Lx, 0), UV(0, 0)); // đáy
            b.FlatQuad(P(0, 0, z0), P(Lx, 0, z0), P(Lx, 0, z1), P(0, 0, z1), UV(0, 0), UV(Lx, 0), UV(Lx, T), UV(0, T));     // −Y
            b.FlatQuad(P(Lx, Ly, z0), P(0, Ly, z0), P(0, Ly, z1), P(Lx, Ly, z1), UV(0, 0), UV(Lx, 0), UV(Lx, T), UV(0, T)); // +Y
            b.FlatQuad(P(Lx, 0, z0), P(Lx, Ly, z0), P(Lx, Ly, z1), P(Lx, 0, z1), UV(0, 0), UV(Ly, 0), UV(Ly, T), UV(0, T)); // +X
            b.FlatQuad(P(0, Ly, z0), P(0, 0, z0), P(0, 0, z1), P(0, Ly, z1), UV(0, 0), UV(Ly, 0), UV(Ly, T), UV(0, T));     // −X
        }
    }
}
