// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : Matrix3.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Globalization;

namespace Lab04_Transform2D
{
    /// <summary>
    /// Ma trận biến đổi affine 2D trong tọa độ đồng nhất (3 × 3) – Buổi 4, học phần Đồ họa máy tính.
    /// Lớp KHÔNG phụ thuộc WPF.
    ///
    /// Quy ước của bài giảng: VECTOR CỘT, điểm P = [x y 1]ᵀ, P' = M·P
    ///
    ///     | A  B  C |   | x |     x' = A·x + B·y + C
    ///     | D  E  F | · | y |     y' = D·x + E·y + F
    ///     | 0  0  1 |   | 1 |
    ///
    /// Ghép biến đổi: làm M₁ trước rồi M₂  →  M = M₂·M₁ (ma trận đặt BÊN TRÁI là phép làm SAU).
    ///
    /// WPF (System.Windows.Media.Matrix) dùng quy ước VECTOR HÀNG: [x' y' 1] = [x y 1]·M_wpf,
    /// nên M_wpf là ma trận CHUYỂN VỊ:  M11 = A, M12 = D, M21 = B, M22 = E, OffsetX = C, OffsetY = F.
    ///
    /// Tài liệu: Hearn, Baker, Carithers (2014), Two-Dimensional Geometric Transformations;
    ///           Marschner &amp; Shirley (2021), Transformation Matrices; Microsoft Learn, "Transforms Overview".
    /// </summary>
    public readonly struct Matrix3
    {
        public readonly double A, B, C, D, E, F;

        public Matrix3(double a, double b, double c, double d, double e, double f)
        {
            A = a; B = b; C = c; D = d; E = e; F = f;
        }

        // -----------------------------------------------------------------
        // Các phép biến đổi cơ bản
        // -----------------------------------------------------------------

        public static Matrix3 Identity => new(1, 0, 0, 0, 1, 0);

        /// <summary>Tịnh tiến T(tx, ty).</summary>
        public static Matrix3 Translation(double tx, double ty) => new(1, 0, tx, 0, 1, ty);

        /// <summary>Tỷ lệ S(sx, sy) quanh gốc tọa độ.</summary>
        public static Matrix3 Scaling(double sx, double sy) => new(sx, 0, 0, 0, sy, 0);

        /// <summary>Quay R(θ) quanh gốc, θ tính bằng độ, dương = ngược chiều kim đồng hồ (hệ y hướng lên).</summary>
        public static Matrix3 Rotation(double degrees)
        {
            double r = degrees * Math.PI / 180.0;
            double c = Math.Cos(r), s = Math.Sin(r);
            return new Matrix3(c, -s, 0, s, c, 0);
        }

        /// <summary>Đối xứng qua trục Ox: (x, y) → (x, −y).</summary>
        public static Matrix3 ReflectionX() => new(1, 0, 0, 0, -1, 0);

        /// <summary>Đối xứng qua trục Oy: (x, y) → (−x, y).</summary>
        public static Matrix3 ReflectionY() => new(-1, 0, 0, 0, 1, 0);

        /// <summary>Đối xứng qua gốc O: (x, y) → (−x, −y).</summary>
        public static Matrix3 ReflectionOrigin() => new(-1, 0, 0, 0, -1, 0);

        /// <summary>Đối xứng qua đường y = x: (x, y) → (y, x).</summary>
        public static Matrix3 ReflectionYEqualsX() => new(0, 1, 0, 1, 0, 0);

        /// <summary>Biến dạng trượt (shear): x' = x + shx·y,  y' = shy·x + y.</summary>
        public static Matrix3 Shear(double shx, double shy) => new(1, shx, 0, shy, 1, 0);

        /// <summary>Quay θ quanh điểm (cx, cy):  T(c)·R(θ)·T(−c).</summary>
        public static Matrix3 RotationAbout(double degrees, double cx, double cy)
            => Translation(cx, cy) * Rotation(degrees) * Translation(-cx, -cy);

        /// <summary>Tỷ lệ quanh điểm (cx, cy):  T(c)·S·T(−c).</summary>
        public static Matrix3 ScalingAbout(double sx, double sy, double cx, double cy)
            => Translation(cx, cy) * Scaling(sx, sy) * Translation(-cx, -cy);

        // -----------------------------------------------------------------
        // Phép toán
        // -----------------------------------------------------------------

        /// <summary>Tích m·n (hàng 3 luôn là [0 0 1]). Áp dụng lên điểm: n trước, m sau.</summary>
        public static Matrix3 operator *(Matrix3 m, Matrix3 n) => new(
            m.A * n.A + m.B * n.D, m.A * n.B + m.B * n.E, m.A * n.C + m.B * n.F + m.C,
            m.D * n.A + m.E * n.D, m.D * n.B + m.E * n.E, m.D * n.C + m.E * n.F + m.F);

        /// <summary>Biến đổi một ĐIỂM (w = 1): chịu ảnh hưởng của tịnh tiến.</summary>
        public P2 Apply(P2 p) => new(A * p.X + B * p.Y + C, D * p.X + E * p.Y + F);

        /// <summary>Biến đổi một VECTOR (w = 0): KHÔNG chịu ảnh hưởng của tịnh tiến.</summary>
        public P2 ApplyVector(P2 v) => new(A * v.X + B * v.Y, D * v.X + E * v.Y);

        /// <summary>Định thức phần tuyến tính: |det| = hệ số thay đổi diện tích; det &lt; 0 → có phép đối xứng.</summary>
        public double Determinant => A * E - B * D;

        /// <summary>Ma trận nghịch đảo (dùng đổi tọa độ chuột về tọa độ mô hình).</summary>
        public Matrix3 Inverse()
        {
            double det = Determinant;
            if (Math.Abs(det) < 1e-12) throw new InvalidOperationException("Ma trận suy biến (det = 0), không nghịch đảo được.");
            double ia = E / det, ib = -B / det, id = -D / det, ie = A / det;
            return new Matrix3(ia, ib, -(ia * C + ib * F), id, ie, -(id * C + ie * F));
        }

        /// <summary>Sáu hệ số theo thứ tự của System.Windows.Media.Matrix (chuyển vị).</summary>
        public (double M11, double M12, double M21, double M22, double OffsetX, double OffsetY) ToWpfValues()
            => (A, D, B, E, C, F);

        /// <summary>Tạo từ sáu hệ số của System.Windows.Media.Matrix.</summary>
        public static Matrix3 FromWpfValues(double m11, double m12, double m21, double m22, double offsetX, double offsetY)
            => new(m11, m21, offsetX, m12, m22, offsetY);

        /// <summary>So sánh gần đúng hai ma trận.</summary>
        public bool ApproxEquals(Matrix3 o, double eps = 1e-9)
            => Math.Abs(A - o.A) < eps && Math.Abs(B - o.B) < eps && Math.Abs(C - o.C) < eps &&
               Math.Abs(D - o.D) < eps && Math.Abs(E - o.E) < eps && Math.Abs(F - o.F) < eps;

        /// <summary>In ma trận 3 × 3 dạng ba dòng.</summary>
        public string ToMultilineString(string fmt = "0.###")
        {
            string N(double v) => (Math.Abs(v) < 5e-13 ? 0 : v).ToString(fmt, CultureInfo.InvariantCulture).PadLeft(8);
            return $"| {N(A)} {N(B)} {N(C)} |\n| {N(D)} {N(E)} {N(F)} |\n| {N(0)} {N(0)} {N(1)} |";
        }
    }
}
