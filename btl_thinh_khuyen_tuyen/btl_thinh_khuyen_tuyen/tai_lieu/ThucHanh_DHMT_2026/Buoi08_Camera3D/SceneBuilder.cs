// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 08 (Buổi 8) – Toán học 3D, pipeline và camera
//  Tệp       : SceneBuilder.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab08_Camera3D
{
    /// <summary>
    /// Khung BTCT mẫu (đơn vị m, Z hướng lên): lưới 2 × 2 nhịp (6 m theo X, 4,5 m theo Y), 2 tầng cao 3,6 m.
    /// Cột 0,4 × 0,4; dầm 0,3 × 0,5; sàn dày 0,15 (mặt trên sàn tại cao độ tầng).
    /// </summary>
    public static class SceneBuilder
    {
        public static readonly double[] Xs = { 0, 6, 12 };
        public static readonly double[] Ys = { 0, 4.5, 9 };
        public static readonly double[] Levels = { 0, 3.6, 7.2 };
        public static Point3D Center => new(6, 4.5, 3.6);

        public static readonly Color Concrete = Color.FromRgb(0xB0, 0xB6, 0xBE);
        public static readonly Color ColumnColor = Color.FromRgb(0x78, 0x90, 0x9C);
        public static readonly Color BeamColor = Color.FromRgb(0x90, 0xA4, 0xAE);
        public static readonly Color FinishColor = Color.FromRgb(0xE0, 0x7A, 0x1F);

        public static Model3DGroup BuildFrame()
        {
            var g = new Model3DGroup();
            const double col = 0.4, bw = 0.3, bh = 0.5, slab = 0.15;
            double zTop = Levels[^1];

            foreach (double x in Xs)
                foreach (double y in Ys)
                    g.Children.Add(MeshFactory.Model(MeshFactory.Box(x - col / 2, y - col / 2, 0, col, col, zTop), ColumnColor));

            for (int k = 1; k < Levels.Length; k++)
            {
                double z = Levels[k];
                foreach (double y in Ys)          // dầm theo phương X
                    g.Children.Add(MeshFactory.Model(MeshFactory.Box(Xs[0], y - bw / 2, z - bh, Xs[^1] - Xs[0], bw, bh), BeamColor));
                foreach (double x in Xs)          // dầm theo phương Y
                    g.Children.Add(MeshFactory.Model(MeshFactory.Box(x - bw / 2, Ys[0], z - bh, bw, Ys[^1] - Ys[0], bh), BeamColor));
                g.Children.Add(MeshFactory.Model(MeshFactory.Box(Xs[0] - 0.2, Ys[0] - 0.2, z - slab, Xs[^1] + 0.4, Ys[^1] + 0.4, slab), Concrete));
            }

            // Lưới trục trên mặt đất: thanh mảnh màu đỏ
            var axisColor = Color.FromRgb(0xC6, 0x28, 0x28);
            foreach (double x in Xs)
                g.Children.Add(MeshFactory.Model(MeshFactory.Box(x - 0.02, -2, -0.01, 0.04, Ys[^1] + 4, 0.02), axisColor));
            foreach (double y in Ys)
                g.Children.Add(MeshFactory.Model(MeshFactory.Box(-2, y - 0.02, -0.01, Xs[^1] + 4, 0.04, 0.02), axisColor));

            g.Children.Add(MeshFactory.Axes(new Point3D(-1.5, -1.5, 0), 2));
            return g;
        }

        /// <summary>Lớp hoàn thiện mỏng trên mặt sàn mái, đặt cao hơn mặt sàn một đoạn offset (m) → thí nghiệm z-fighting.</summary>
        public static GeometryModel3D BuildFinishLayer(double offset)
        {
            double z = Levels[^1] + offset;
            var mesh = MeshFactory.Box(Xs[0] + 1, Ys[0] + 1, z - 0.001, Xs[^1] - 2, Ys[^1] - 2, 0.001);
            return MeshFactory.Model(mesh, FinishColor);
        }

        public static Model3DGroup Lights()
        {
            var g = new Model3DGroup();
            g.Children.Add(new AmbientLight(Color.FromRgb(0x60, 0x60, 0x60)));
            g.Children.Add(new DirectionalLight(Colors.White, new Vector3D(-1, -2, -3)));
            g.Children.Add(new DirectionalLight(Color.FromRgb(0x50, 0x50, 0x50), new Vector3D(2, 1, -1)));
            return g;
        }
    }
}
