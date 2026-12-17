// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : Geometry2D.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;

namespace Lab03_Vector2D
{
    /// <summary>
    /// Các phép toán hình học 2D phục vụ hit testing – Buổi 3. Lớp KHÔNG phụ thuộc WPF.
    ///   • Khoảng cách từ điểm tới đoạn thẳng (chọn đường mảnh có dung sai).
    ///   • Đếm số lần cắt của tia (ray casting) → quy tắc chẵn – lẻ (EvenOdd).
    ///   • Chỉ số cuốn (winding number) → quy tắc khác không (Nonzero).
    /// Tài liệu: D. Sunday, "Inclusion of a point in a polygon", geomalgorithms.com;
    ///           Microsoft Learn, "Geometry Overview" (FillRule).
    /// </summary>
    public static class Geometry2D
    {
        /// <summary>
        /// Khoảng cách từ P tới đoạn AB:
        ///   t = ((P − A)·(B − A)) / |B − A|²,  kẹp t vào [0, 1];   d = |P − (A + t·(B − A))|
        /// </summary>
        public static double DistancePointSegment(P2 p, P2 a, P2 b, out double t)
        {
            P2 ab = b - a;
            double len2 = P2.Dot(ab, ab);
            t = len2 == 0 ? 0 : P2.Dot(p - a, ab) / len2;
            t = Math.Clamp(t, 0, 1);
            P2 q = a + t * ab;          // điểm gần nhất trên đoạn
            return (p - q).Length;
        }

        /// <summary>
        /// Số lần tia nằm ngang từ P hướng sang phải (+x) cắt các cạnh của đa giác.
        /// Lẻ → P ở trong theo quy tắc EvenOdd.
        /// Quy ước nửa mở (y1 ≤ py &lt; y2) để đỉnh nằm đúng trên tia không bị đếm hai lần.
        /// </summary>
        public static int CrossingCount(IReadOnlyList<P2> poly, P2 p)
        {
            int count = 0, n = poly.Count;
            for (int i = 0; i < n; i++)
            {
                P2 a = poly[i], b = poly[(i + 1) % n];
                bool crossesRow = (a.Y <= p.Y && b.Y > p.Y) || (b.Y <= p.Y && a.Y > p.Y);
                if (!crossesRow) continue;
                double xCross = a.X + (p.Y - a.Y) * (b.X - a.X) / (b.Y - a.Y);
                if (xCross > p.X) count++;
            }
            return count;
        }

        /// <summary>
        /// Chỉ số cuốn (winding number): cạnh đi LÊN cắt tia bên phải P cộng +1, đi XUỐNG cộng −1.
        /// Khác 0 → P ở trong theo quy tắc Nonzero.
        /// (Trong hệ màn hình y hướng xuống, dấu tổng có thể đảo nhưng giá trị tuyệt đối không đổi.)
        /// </summary>
        public static int WindingNumber(IReadOnlyList<P2> poly, P2 p)
        {
            int wn = 0, n = poly.Count;
            for (int i = 0; i < n; i++)
            {
                P2 a = poly[i], b = poly[(i + 1) % n];
                if (a.Y <= p.Y)
                {
                    if (b.Y > p.Y && IsLeft(a, b, p) > 0) wn++;    // cạnh đi lên, P bên trái
                }
                else
                {
                    if (b.Y <= p.Y && IsLeft(a, b, p) < 0) wn--;   // cạnh đi xuống, P bên phải
                }
            }
            return wn;
        }

        /// <summary>&gt; 0: P bên trái đường AB; &lt; 0: bên phải; = 0: thẳng hàng (tích có hướng 2D).</summary>
        public static double IsLeft(P2 a, P2 b, P2 p)
            => (b.X - a.X) * (p.Y - a.Y) - (p.X - a.X) * (b.Y - a.Y);
    }
}
