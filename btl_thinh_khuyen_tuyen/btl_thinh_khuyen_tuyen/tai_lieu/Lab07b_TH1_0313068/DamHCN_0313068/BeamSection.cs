using System;
using System.Collections.Generic;

namespace KT2_DamBTCT_0313068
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
        public double B { get; init; } = 250;
        public double H { get; init; } = 650;
        public double Cover { get; init; } = 25;
        public double StirrupDia { get; init; } = 8;
        public double StirrupSpacing { get; init; } = 150;
        public int TopCount { get; init; } = 2;
        public double TopDia { get; init; } = 16;
        public int BottomCount { get; init; } = 2;
        public double BottomDia { get; init; } = 22;

        /// <summary>Khoảng hở tối thiểu (mm) – TCVN 5574:2018.</summary>
        public double MinClearBottom { get; init; } = 25;
        public double MinClearTop { get; init; } = 30;

        /// <summary>Đường bao tiết diện (4 đỉnh, ngược chiều kim đồng hồ).</summary>
        public P2[] Outline() => new P2[] { new(0, 0), new(B, 0), new(B, H), new(0, H) };

        /// <summary>Đường TÂM cốt đai: lùi vào c + Ø_đai/2 so với mép bê tông.</summary>
        public (double X0, double Y0, double X1, double Y1) StirrupCenterline()
        {
            double o = Cover + StirrupDia / 2;
            return (o, o, B - o, H - o);
        }

        /// <summary>a = c + Ø_đai + Ø/2.</summary>
        public double EdgeToCenter(double barDia) => Cover + StirrupDia + barDia / 2;

        public double BarDia(bool top) => top ? TopDia : BottomDia;
        public int BarCount(bool top) => top ? TopCount : BottomCount;

        /// <summary>Tâm các thanh thép của một hàng (top = true: hàng trên).</summary>
        public List<P2> BarCenters(bool top)
        {
            int n = BarCount(top);
            double d = BarDia(top);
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
            int n = BarCount(top);
            double d = BarDia(top);
            if (n < 2) return double.PositiveInfinity;
            return (B - 2 * EdgeToCenter(d)) / (n - 1) - d;
        }

        /// <summary>Khoảng hở tối thiểu yêu cầu: max(Ø; 25) cho lớp dưới, max(Ø; 30) cho lớp trên.</summary>
        public double MinClear(bool top)
        {
            int n = BarCount(top);
            double d = BarDia(top);
            if (n < 2) return 0;
            return Math.Max(d, top ? MinClearTop : MinClearBottom);
        }

        public bool ClearSpacingOk(bool top) => BarCount(top) < 2 || ClearSpacing(top) >= MinClear(top);

        /// <summary>Kiểm tra cấu tạo; trả về danh sách thông báo (rỗng = đạt).</summary>
        public List<string> Validate()
        {
            var msg = new List<string>();
            if (B <= 0 || H <= 0) msg.Add("Kích thước b, h phải dương.");
            if (Cover < 0 || StirrupDia <= 0) msg.Add("Lớp bảo vệ và Ø đai không hợp lệ.");
            if (TopCount < 2 || TopCount > 8) msg.Add("Số thanh lớp trên phải từ 2 đến 8.");
            if (BottomCount < 2 || BottomCount > 8) msg.Add("Số thanh lớp dưới phải từ 2 đến 8.");
            Check(top: false, "dưới");
            Check(top: true, "trên");
            if (B - 2 * EdgeToCenter(BottomDia) < 0) msg.Add($"Thanh Ø{BottomDia:0} lớp dưới không đặt vừa bề rộng b = {B:0} mm.");
            if (B - 2 * EdgeToCenter(TopDia) < 0) msg.Add($"Thanh Ø{TopDia:0} lớp trên không đặt vừa bề rộng b = {B:0} mm.");
            return msg;

            void Check(bool top, string name)
            {
                int n = BarCount(top);
                if (n < 2) return;
                double need = MinClear(top);
                double s0 = ClearSpacing(top);
                if (s0 < need)
                    msg.Add($"Hàng {name}: s₀ = {s0:0.#} mm < {need:0} mm → KHÔNG ĐẠT (bố trí 2 lớp hoặc giảm số thanh).");
            }
        }
    }
}
