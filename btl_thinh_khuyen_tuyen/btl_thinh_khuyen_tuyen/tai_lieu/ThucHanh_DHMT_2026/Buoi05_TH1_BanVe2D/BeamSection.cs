// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 05 (Buổi 5) – Thực hành 1 – Vẽ chi tiết bản vẽ xây dựng 2D
//  Tệp       : BeamSection.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;

namespace Lab05_TH1_BanVe2D
{
    /// <summary>
    /// Mặt cắt ngang dầm bê tông cốt thép hình chữ nhật (mô hình thuần, KHÔNG phụ thuộc WPF).
    /// Gốc tọa độ tại góc dưới-trái tiết diện, đơn vị mm, trục y hướng lên.
    ///
    ///   a = c + Ø_đai + Ø/2                      (khoảng cách từ mép bê tông đến TÂM thanh thép)
    ///   xᵢ = a + i·(b − 2a)/(n − 1),  i = 0…n−1    (n thanh chia đều)
    ///   s₀ = (b − 2a)/(n − 1) − Ø                  (khoảng hở thông thủy giữa hai thanh)
    /// </summary>
    public sealed class BeamSection
    {
        public double B { get; init; } = 300;          // bề rộng b
        public double H { get; init; } = 600;          // chiều cao h
        public double Cover { get; init; } = 25;       // lớp bê tông bảo vệ c (tính tới mép cốt đai)
        public double StirrupDia { get; init; } = 8;   // đường kính cốt đai
        public double StirrupSpacing { get; init; } = 150;
        public int TopCount { get; init; } = 2;
        public double TopDia { get; init; } = 18;
        public int BottomCount { get; init; } = 3;
        public double BottomDia { get; init; } = 22;

        /// <summary>Khoảng hở tối thiểu giữa các thanh (mm) – tham khảo yêu cầu cấu tạo TCVN 5574:2018.</summary>
        public double MinClearBottom { get; init; } = 25;
        public double MinClearTop { get; init; } = 30;

        /// <summary>Đường bao tiết diện (4 đỉnh, ngược chiều kim đồng hồ).</summary>
        public P2[] Outline() => new P2[] { new(0, 0), new(B, 0), new(B, H), new(0, H) };

        /// <summary>Đường TÂM cốt đai: lùi vào c + Ø_đai/2 so với mép bê tông. Trả về (xMin, yMin, xMax, yMax).</summary>
        public (double X0, double Y0, double X1, double Y1) StirrupCenterline()
        {
            double o = Cover + StirrupDia / 2;
            return (o, o, B - o, H - o);
        }

        /// <summary>a = c + Ø_đai + Ø/2.</summary>
        public double EdgeToCenter(double barDia) => Cover + StirrupDia + barDia / 2;

        /// <summary>Tâm các thanh thép của một hàng (top = true: hàng trên).</summary>
        public List<P2> BarCenters(bool top)
        {
            int n = top ? TopCount : BottomCount;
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

        /// <summary>Khoảng hở s₀ giữa hai thanh liền kề của một hàng (∞ nếu chỉ có 1 thanh).</summary>
        public double ClearSpacing(bool top)
        {
            int n = top ? TopCount : BottomCount;
            double d = top ? TopDia : BottomDia;
            if (n < 2) return double.PositiveInfinity;
            return (B - 2 * EdgeToCenter(d)) / (n - 1) - d;
        }

        /// <summary>Kiểm tra cấu tạo; trả về danh sách thông báo (rỗng = đạt).</summary>
        public List<string> Validate()
        {
            var msg = new List<string>();
            if (B <= 0 || H <= 0) msg.Add("Kích thước b, h phải dương.");
            if (Cover < 0 || StirrupDia <= 0) msg.Add("Lớp bảo vệ và Ø đai không hợp lệ.");
            if (TopCount < 0 || BottomCount < 0) msg.Add("Số thanh thép không được âm.");
            Check(top: false, MinClearBottom, "dưới");
            Check(top: true, MinClearTop, "trên");
            return msg;

            void Check(bool top, double minClear, string name)
            {
                int n = top ? TopCount : BottomCount;
                double d = top ? TopDia : BottomDia;
                if (n < 1) return;
                double need = Math.Max(d, minClear);
                double s0 = ClearSpacing(top);
                if (s0 < need)
                    msg.Add($"Hàng {name}: khoảng hở s₀ = {s0:0.#} mm < {need:0} mm → bố trí 2 lớp hoặc giảm số thanh.");
                if (B - 2 * EdgeToCenter(d) < 0)
                    msg.Add($"Hàng {name}: thanh Ø{d:0} không đặt vừa bề rộng b = {B:0}.");
            }
        }
    }
}
