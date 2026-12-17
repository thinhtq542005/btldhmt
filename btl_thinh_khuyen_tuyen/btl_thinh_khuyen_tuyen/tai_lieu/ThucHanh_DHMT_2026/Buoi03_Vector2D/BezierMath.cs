// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : BezierMath.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;

namespace Lab03_Vector2D
{
    /// <summary>
    /// Đường cong Bézier bậc n và thuật toán de Casteljau – Buổi 3, học phần Đồ họa máy tính.
    /// Lớp KHÔNG phụ thuộc WPF.
    ///
    /// Định nghĩa (dạng Bernstein):   B(t) = Σ C(n, i)·(1 − t)^(n − i)·t^i·Pᵢ,   t ∈ [0, 1]
    /// de Casteljau (nội suy tuyến tính lặp):
    ///   Pᵢ⁽⁰⁾ = Pᵢ;   Pᵢ⁽ʳ⁾ = (1 − t)·Pᵢ⁽ʳ⁻¹⁾ + t·Pᵢ₊₁⁽ʳ⁻¹⁾;   B(t) = P₀⁽ⁿ⁾
    ///
    /// Tài liệu: G. Farin, Curves and Surfaces for CAGD, 5th ed., 2002;
    ///           Marschner &amp; Shirley, Fundamentals of Computer Graphics, 5th ed., 2021.
    /// </summary>
    public static class BezierMath
    {
        /// <summary>
        /// Chạy de Casteljau tại tham số t và trả về TẤT CẢ các mức trung gian:
        /// levels[0] = các điểm điều khiển, levels[r] có n + 1 − r điểm, levels[n] = { B(t) }.
        /// Dùng để vẽ các bước dựng hình trên màn hình.
        /// </summary>
        public static List<P2[]> DeCasteljau(IReadOnlyList<P2> ctrl, double t)
        {
            if (ctrl.Count == 0) throw new ArgumentException("Cần ít nhất một điểm điều khiển.");

            var levels = new List<P2[]>();
            var current = new P2[ctrl.Count];
            for (int i = 0; i < ctrl.Count; i++) current[i] = ctrl[i];
            levels.Add(current);

            while (current.Length > 1)
            {
                var next = new P2[current.Length - 1];
                for (int i = 0; i < next.Length; i++)
                    next[i] = P2.Lerp(current[i], current[i + 1], t);   // (1 − t)·Pᵢ + t·Pᵢ₊₁
                levels.Add(next);
                current = next;
            }
            return levels;
        }

        /// <summary>Điểm B(t) theo de Casteljau.</summary>
        public static P2 Evaluate(IReadOnlyList<P2> ctrl, double t)
        {
            var levels = DeCasteljau(ctrl, t);
            return levels[^1][0];
        }

        /// <summary>Điểm B(t) theo công thức Bernstein – dùng để kiểm chứng de Casteljau.</summary>
        public static P2 EvaluateBernstein(IReadOnlyList<P2> ctrl, double t)
        {
            int n = ctrl.Count - 1;
            double x = 0, y = 0;
            for (int i = 0; i <= n; i++)
            {
                double b = Binomial(n, i) * Math.Pow(1 - t, n - i) * Math.Pow(t, i);
                x += b * ctrl[i].X;
                y += b * ctrl[i].Y;
            }
            return new P2(x, y);
        }

        /// <summary>
        /// Chia đường cong tại t thành hai đường cong Bézier cùng bậc.
        /// Left  = { P₀⁽⁰⁾, P₀⁽¹⁾, …, P₀⁽ⁿ⁾ }  (phần tử ĐẦU của mỗi mức)
        /// Right = { P₀⁽ⁿ⁾, P₁⁽ⁿ⁻¹⁾, …, Pₙ⁽⁰⁾ } (phần tử CUỐI của mỗi mức, đi ngược)
        /// </summary>
        public static (P2[] Left, P2[] Right) Subdivide(IReadOnlyList<P2> ctrl, double t)
        {
            var levels = DeCasteljau(ctrl, t);
            int n = ctrl.Count - 1;
            var left = new P2[n + 1];
            var right = new P2[n + 1];
            for (int i = 0; i <= n; i++)
            {
                left[i] = levels[i][0];
                right[i] = levels[n - i][i];   // levels[n − i] có i + 1 điểm, lấy điểm cuối
            }
            return (left, right);
        }

        /// <summary>Lấy mẫu đều tham số t thành segments đoạn thẳng (segments + 1 điểm) để vẽ bằng Polyline.</summary>
        public static List<P2> Sample(IReadOnlyList<P2> ctrl, int segments)
        {
            segments = Math.Max(1, segments);
            var pts = new List<P2>(segments + 1);
            for (int k = 0; k <= segments; k++)
                pts.Add(Evaluate(ctrl, k / (double)segments));
            return pts;
        }

        /// <summary>Tổ hợp chập: C(n, k).</summary>
        public static double Binomial(int n, int k)
        {
            if (k < 0 || k > n) return 0;
            double c = 1;
            for (int i = 1; i <= k; i++) c = c * (n - k + i) / i;
            return c;
        }
    }
}
