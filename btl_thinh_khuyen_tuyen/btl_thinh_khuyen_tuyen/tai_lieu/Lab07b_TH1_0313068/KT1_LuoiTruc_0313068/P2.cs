using System;

namespace KT1_LuoiTruc_0313068
{
    /// <summary>Điểm/vector 2D tối giản dùng cho các lớp thuật toán (không phụ thuộc WPF).</summary>
    public readonly record struct P2(double X, double Y)
    {
        public static P2 operator +(P2 a, P2 b) => new(a.X + b.X, a.Y + b.Y);
        public static P2 operator -(P2 a, P2 b) => new(a.X - b.X, a.Y - b.Y);
        public static P2 operator *(double k, P2 a) => new(k * a.X, k * a.Y);

        public static double Dot(P2 a, P2 b) => a.X * b.X + a.Y * b.Y;

        public double Length => Math.Sqrt(X * X + Y * Y);

        public static P2 Lerp(P2 a, P2 b, double t) => new((1 - t) * a.X + t * b.X, (1 - t) * a.Y + t * b.Y);

        public override string ToString() => $"({X:0.###}; {Y:0.###})";
    }
}
