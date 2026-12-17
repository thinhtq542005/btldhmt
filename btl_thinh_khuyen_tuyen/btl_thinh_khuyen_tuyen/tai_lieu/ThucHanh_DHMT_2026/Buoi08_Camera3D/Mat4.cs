// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 08 (Buổi 8) – Toán học 3D, pipeline và camera
//  Tệp       : Mat4.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Globalization;
using System.Text;
using System.Windows.Media.Media3D;

namespace Lab08_Camera3D
{
    /// <summary>
    /// Ma trận 4 × 4 tự cài đặt theo quy ước VECTOR CỘT (như sách giáo khoa và OpenGL): p' = M · p.
    /// Lưu theo hàng: this[r, c]. Hàm ToWpf()/FromWpf() chuyển vị sang quy ước VECTOR HÀNG của WPF (p' = p · M).
    /// Hệ trục: tay phải, Z hướng lên (như phần mềm kết cấu: X, Y mặt bằng, Z cao độ).
    /// </summary>
    public readonly struct Mat4
    {
        private readonly double[] _m;
        private Mat4(double[] m) => _m = m;

        public double this[int r, int c] => _m[r * 4 + c];

        public static Mat4 FromRows(params double[] v)
        {
            if (v.Length != 16) throw new ArgumentException("Cần 16 phần tử");
            return new Mat4((double[])v.Clone());
        }

        public static Mat4 Identity => FromRows(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1);

        public static Mat4 operator *(Mat4 a, Mat4 b)
        {
            var r = new double[16];
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                {
                    double s = 0;
                    for (int k = 0; k < 4; k++) s += a[i, k] * b[k, j];
                    r[i * 4 + j] = s;
                }
            return new Mat4(r);
        }

        /// <summary>Nhân với vector cột (x, y, z, w); trả về tọa độ đồng nhất (chưa chia w).</summary>
        public (double X, double Y, double Z, double W) Apply(double x, double y, double z, double w = 1)
            => (this[0, 0] * x + this[0, 1] * y + this[0, 2] * z + this[0, 3] * w,
                this[1, 0] * x + this[1, 1] * y + this[1, 2] * z + this[1, 3] * w,
                this[2, 0] * x + this[2, 1] * y + this[2, 2] * z + this[2, 3] * w,
                this[3, 0] * x + this[3, 1] * y + this[3, 2] * z + this[3, 3] * w);

        // ------------------------------------------------------------ Phép biến đổi mô hình (Model)
        public static Mat4 Translation(double tx, double ty, double tz)
            => FromRows(1, 0, 0, tx, 0, 1, 0, ty, 0, 0, 1, tz, 0, 0, 0, 1);

        public static Mat4 Scale(double sx, double sy, double sz)
            => FromRows(sx, 0, 0, 0, 0, sy, 0, 0, 0, 0, sz, 0, 0, 0, 0, 1);

        public static Mat4 RotationX(double deg)
        {
            double a = deg * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            return FromRows(1, 0, 0, 0, 0, c, -s, 0, 0, s, c, 0, 0, 0, 0, 1);
        }

        public static Mat4 RotationY(double deg)
        {
            double a = deg * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            return FromRows(c, 0, s, 0, 0, 1, 0, 0, -s, 0, c, 0, 0, 0, 0, 1);
        }

        public static Mat4 RotationZ(double deg)
        {
            double a = deg * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            return FromRows(c, -s, 0, 0, s, c, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1);
        }

        // ------------------------------------------------------------ Ma trận nhìn (View)
        /// <summary>
        /// LookAt: f = chuẩn hóa(target − eye) (hướng nhìn), s = chuẩn hóa(f × up) (sang phải), u = s × f (lên).
        /// Hàng của V là s, u, −f; cột cuối dời gốc về vị trí camera.
        /// </summary>
        public static Mat4 LookAt(Point3D eye, Point3D target, Vector3D up)
        {
            Vector3D f = target - eye; f.Normalize();
            Vector3D s = Vector3D.CrossProduct(f, up); s.Normalize();
            Vector3D u = Vector3D.CrossProduct(s, f);
            Vector3D e = (Vector3D)eye;
            return FromRows(
                 s.X,  s.Y,  s.Z, -Vector3D.DotProduct(s, e),
                 u.X,  u.Y,  u.Z, -Vector3D.DotProduct(u, e),
                -f.X, -f.Y, -f.Z,  Vector3D.DotProduct(f, e),
                 0, 0, 0, 1);
        }

        // ------------------------------------------------------------ Ma trận chiếu (Projection)
        /// <summary>
        /// Chiếu phối cảnh với FOV THEO PHƯƠNG NGANG (đúng như PerspectiveCamera.FieldOfView của WPF).
        /// aspect = rộng / cao của viewport. Dạng OpenGL: z_ndc ∈ [−1; 1].
        /// </summary>
        public static Mat4 PerspectiveH(double fovHDeg, double aspect, double near, double far)
        {
            double fx = 1 / Math.Tan(fovHDeg * Math.PI / 360);   // tan(FOV/2)
            double fy = fx * aspect;
            return FromRows(
                fx, 0, 0, 0,
                0, fy, 0, 0,
                0, 0, (far + near) / (near - far), 2 * far * near / (near - far),
                0, 0, -1, 0);
        }

        /// <summary>Chiếu trực giao; width = OrthographicCamera.Width (bề rộng hộp nhìn, đơn vị thế giới).</summary>
        public static Mat4 Orthographic(double width, double aspect, double near, double far)
        {
            double sx = 2 / width, sy = sx * aspect;
            return FromRows(
                sx, 0, 0, 0,
                0, sy, 0, 0,
                0, 0, -2 / (far - near), -(far + near) / (far - near),
                0, 0, 0, 1);
        }

        // ------------------------------------------------------------ Đổi quy ước với WPF
        /// <summary>Chuyển vị: WPF dùng vector hàng, phần tịnh tiến nằm ở hàng cuối (OffsetX, OffsetY, OffsetZ).</summary>
        public Matrix3D ToWpf() => new(
            this[0, 0], this[1, 0], this[2, 0], this[3, 0],
            this[0, 1], this[1, 1], this[2, 1], this[3, 1],
            this[0, 2], this[1, 2], this[2, 2], this[3, 2],
            this[0, 3], this[1, 3], this[2, 3], this[3, 3]);

        public static Mat4 FromWpf(Matrix3D w) => FromRows(
            w.M11, w.M21, w.M31, w.OffsetX,
            w.M12, w.M22, w.M32, w.OffsetY,
            w.M13, w.M23, w.M33, w.OffsetZ,
            w.M14, w.M24, w.M34, w.M44);

        public bool ApproxEquals(Mat4 o, double eps = 1e-6)
        {
            for (int i = 0; i < 16; i++)
                if (Math.Abs(_m[i] - o._m[i]) > eps) return false;
            return true;
        }

        public string ToMultiline(string indent = "  ")
        {
            var sb = new StringBuilder();
            for (int r = 0; r < 4; r++)
            {
                sb.Append(indent).Append('[');
                for (int c = 0; c < 4; c++) sb.Append(Fmt(this[r, c]).PadLeft(9));
                sb.AppendLine(" ]");
            }
            return sb.ToString();
        }

        public static string Fmt(double v)
        {
            if (Math.Abs(v) < 5e-10) v = 0;
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
