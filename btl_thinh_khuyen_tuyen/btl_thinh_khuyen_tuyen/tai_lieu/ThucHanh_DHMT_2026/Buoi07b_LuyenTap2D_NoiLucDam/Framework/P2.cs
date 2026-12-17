// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 07b (Buổi 7) – Luyện tập 2D: biểu đồ nội lực dầm đơn giản
//  Tệp       : Framework/P2.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================
//  Chép nguyên từ Lab 05 (chỉ đổi namespace) – không cần sửa.
// ============================================================================

using System;

namespace Lab07b_NoiLucDam
{
    /// <summary>
    /// Điểm/vector 2D tối giản dùng cho các lớp thuật toán (không phụ thuộc WPF).
    /// readonly record struct: kiểu giá trị, so sánh theo giá trị, in ra dạng "P2 { X = .., Y = .. }".
    /// </summary>
    public readonly record struct P2(double X, double Y)
    {
        public static P2 operator +(P2 a, P2 b) => new(a.X + b.X, a.Y + b.Y);
        public static P2 operator -(P2 a, P2 b) => new(a.X - b.X, a.Y - b.Y);
        public static P2 operator *(double k, P2 a) => new(k * a.X, k * a.Y);

        /// <summary>Tích vô hướng a·b.</summary>
        public static double Dot(P2 a, P2 b) => a.X * b.X + a.Y * b.Y;

        /// <summary>Độ dài vector.</summary>
        public double Length => Math.Sqrt(X * X + Y * Y);

        /// <summary>Nội suy tuyến tính (lerp): (1 − t)·a + t·b.</summary>
        public static P2 Lerp(P2 a, P2 b, double t) => new((1 - t) * a.X + t * b.X, (1 - t) * a.Y + t * b.Y);

        public override string ToString() => $"({X:0.###}; {Y:0.###})";
    }
}
