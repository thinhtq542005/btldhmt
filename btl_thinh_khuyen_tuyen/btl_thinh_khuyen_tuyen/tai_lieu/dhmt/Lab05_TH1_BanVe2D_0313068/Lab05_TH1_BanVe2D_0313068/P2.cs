using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab05_TH1_BanVe2D_0313068
{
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
