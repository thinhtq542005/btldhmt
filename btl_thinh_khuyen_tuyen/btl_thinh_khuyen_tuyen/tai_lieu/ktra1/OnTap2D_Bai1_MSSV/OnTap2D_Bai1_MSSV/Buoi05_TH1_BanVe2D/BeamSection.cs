// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 05 (Buổi 5) – Thực hành 1 – Vẽ chi tiết bản vẽ xây dựng 2D
//  Tệp       : BeamSection.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab05_TH1_BanVe2D
{
    /// <summary>
    /// Mặt cắt ngang dầm BTCT chữ nhật b × h đổ liền sàn dày h_f (mô hình thuần, KHÔNG phụ thuộc WPF).
    /// Gốc tọa độ tại góc dưới-trái của sườn dầm, đơn vị mm, trục y hướng lên. h tính cả chiều dày sàn.
    /// Sàn được thể hiện một đoạn dài e về mỗi phía rồi cắt lìa.
    ///
    ///   a = c + Ø_đai + Ø/2                      (khoảng cách từ mép bê tông đến TÂM thanh thép)
    ///   xᵢ = a + i·(b − 2a)/(n − 1),  i = 0…n−1    (n thanh chia đều)
    ///   s₀ = (b − 2a)/(n − 1) − Ø                  (khoảng hở thông thủy giữa hai thanh)
    /// </summary>
    public sealed class BeamSection
    {
        public double B { get; init; } = 220;            // bề rộng sườn dầm b (mm)
        public double H { get; init; } = 400;            // chiều cao dầm h (kể cả chiều dày sàn)
        public double Hf { get; init; } = 100;           // chiều dày bản sàn h_f (mm)
        public double SlabExt { get; init; } = 250;      // đoạn sàn thể hiện mỗi bên e (mm)
        public double Cover { get; init; } = 25;         // lớp bê tông bảo vệ c (tính tới mép ngoài cốt đai)
        public double StirrupDia { get; init; } = 6;     // đường kính cốt đai Ø_đ
        public double StirrupSpacing { get; init; } = 200; // bước cốt đai (mm)
        public int TopCount { get; init; } = 2;          // số thanh thép trên [1]
        public double TopDia { get; init; } = 16;        // đường kính thép trên
        public int BottomCount { get; init; } = 2;       // số thanh thép dưới chạy suốt [2]
        public int ExtraCount { get; init; } = 1;        // số thanh thép dưới gia cường [3]
        public double BottomDia { get; init; } = 18;     // đường kính thép dưới

        public int MarkTop { get; init; } = 1;
        public int MarkBottom { get; init; } = 2;
        public int MarkExtra { get; init; } = 3;
        public int MarkStirrup { get; init; } = 4;

        /// <summary>Khoảng hở tối thiểu giữa các thanh (mm) – tham khảo yêu cầu cấu tạo TCVN 5574:2018.</summary>
        public double MinClearBottom { get; init; } = 25;
        public double MinClearTop { get; init; } = 30;

        /// <summary>Đường bao bê tông chữ T gồm 8 đỉnh, ngược chiều kim đồng hồ để tô Hatch.</summary>
        public P2[] Outline()
        {
            double e = SlabExt;
            return new P2[]
            {
                new(0, 0), new(B, 0), new(B, H - Hf), new(B + e, H - Hf),
                new(B + e, H), new(-e, H), new(-e, H - Hf), new(0, H - Hf)
            };
        }

        /// <summary>Các cạnh thấy vẽ nét đậm (không vẽ 2 cạnh cắt lìa ở x = -e và x = B + e).</summary>
        public List<P2[]> VisibleEdges()
        {
            double e = SlabExt, ys = H - Hf;
            return new List<P2[]>
            {
                new P2[] { new(-e, ys), new(0, ys), new(0, 0), new(B, 0), new(B, ys), new(B + e, ys) },
                new P2[] { new(-e, H), new(B + e, H) }
            };
        }

        /// <summary>Hai đoạn cắt lìa ở đầu sàn trái (x = -e) và phải (x = B + e).</summary>
        public (P2 A, P2 B)[] CutEdges()
        {
            double e = SlabExt, ys = H - Hf;
            return new[] { (new P2(-e, ys), new P2(-e, H)), (new P2(B + e, ys), new P2(B + e, H)) };
        }

        /// <summary>Đường TÂM cốt đai: lùi vào c + Ø_đai/2 so với mép bê tông. Trả về (xMin, yMin, xMax, yMax).</summary>
        public (double X0, double Y0, double X1, double Y1) StirrupCenterline()
        {
            double o = Cover + StirrupDia / 2;
            return (o, o, B - o, H - o);
        }

        /// <summary>a = c + Ø_đai + Ø/2.</summary>
        public double EdgeToCenter(double barDia) => Cover + StirrupDia + barDia / 2;

        /// <summary>Tổng số thanh hàng dưới = chạy suốt + gia cường.</summary>
        public int BottomTotal => BottomCount + ExtraCount;

        /// <summary>Tâm các thanh thép của một hàng (top = true: hàng trên).</summary>
        public List<P2> BarCenters(bool top)
        {
            int n = top ? TopCount : BottomTotal;
            double d = top ? TopDia : BottomDia;
            double a = EdgeToCenter(d);
            double y = top ? H - a : a;
            var list = new List<P2>();
            if (n <= 0) return list;
            if (n == 1) { list.Add(new P2(B / 2, y)); return list; }
            double step = (B - 2 * a) / (n - 1);
            for (int i = 0; i < n; i++) list.Add(new P2(a + i * step, y));
            return list;
        }

        /// <summary>Chỉ số các thanh gia cường trong hàng dưới (tránh 2 thanh chạy suốt ở hai góc).</summary>
        public HashSet<int> ExtraIndices()
        {
            int n = BottomTotal;
            double mid = (n - 1) / 2.0;
            return Enumerable.Range(0, n)
                             .Where(i => i != 0 && i != n - 1)
                             .OrderBy(i => Math.Abs(i - mid)).ThenBy(i => i)
                             .Take(Math.Max(0, ExtraCount))
                             .ToHashSet();
        }

        /// <summary>Khoảng hở s₀ giữa hai thanh liền kề của một hàng (∞ nếu chỉ có 1 thanh).</summary>
        public double ClearSpacing(bool top)
        {
            int n = top ? TopCount : BottomTotal;
            double d = top ? TopDia : BottomDia;
            if (n < 2) return double.PositiveInfinity;
            return (B - 2 * EdgeToCenter(d)) / (n - 1) - d;
        }

        /// <summary>Diện tích bê tông phần thể hiện trên bản vẽ (mm²): sườn b·(h−hf) + cánh (b+2e)·hf.</summary>
        public double ConcreteArea => B * (H - Hf) + (B + 2 * SlabExt) * Hf;

        /// <summary>Kiểm tra cấu tạo; trả về danh sách thông báo (rỗng = đạt).</summary>
        public List<string> Validate()
        {
            var msg = new List<string>();
            if (B <= 0 || H <= 0) msg.Add("Kích thước b, h phải dương.");
            if (Hf <= 0 || Hf >= H) msg.Add("Chiều dày sàn phải thỏa 0 < h_f < h.");
            if (SlabExt <= 0) msg.Add("Đoạn sàn thể hiện e phải dương.");
            if (Cover < 0 || StirrupDia <= 0) msg.Add("Lớp bảo vệ và Ø đai không hợp lệ.");
            if (TopCount < 0 || BottomCount < 0 || ExtraCount < 0) msg.Add("Số thanh thép không được âm.");
            if (ExtraCount > 0 && BottomCount < 2) msg.Add("Có thép gia cường thì phải có ít nhất 2 thanh chạy suốt ở hai góc.");
            Check(top: false, MinClearBottom, "dưới");
            Check(top: true, MinClearTop, "trên");
            return msg;

            void Check(bool top, double minClear, string name)
            {
                int n = top ? TopCount : BottomTotal;
                double d = top ? TopDia : BottomDia;
                if (n < 1) return;
                if (B - 2 * EdgeToCenter(d) < 0)
                {
                    msg.Add($"Hàng {name}: thanh Ø{d:0} không đặt vừa bề rộng b = {B:0}.");
                    return;
                }
                double need = Math.Max(d, minClear);
                double s0 = ClearSpacing(top);
                if (s0 < need)
                    msg.Add($"Hàng {name}: khoảng hở s₀ = {s0:0.#} mm < {need:0} mm → giảm số thanh hoặc tăng b.");
            }
        }
    }
}
