using System;

namespace KT3_ThepI_0313068
{
    /// <summary>
    /// Tiết diện thép hình chữ I/H tổ hợp từ h, bf, tw, tf (bỏ qua bán kính lượn chân cánh).
    /// Mô hình thuần, KHÔNG phụ thuộc WPF. Gốc tọa độ tại TÂM tiết diện, đơn vị mm.
    /// </summary>
    public sealed class ISection
    {
        public double H { get; init; } = 300;    // chiều cao tiết diện
        public double Bf { get; init; } = 150;   // bề rộng cánh
        public double Tw { get; init; } = 6.5;   // chiều dày bụng
        public double Tf { get; init; } = 9;     // chiều dày cánh

        /// <summary>12 đỉnh của đường bao, bắt đầu từ góc dưới-trái, NGƯỢC chiều kim đồng hồ.</summary>
        public P2[] Outline()
        {
            double x = Bf / 2, y = H / 2, w = Tw / 2, yi = H / 2 - Tf;
            return new P2[]
            {
                new(-x, -y), new(x, -y), new(x, -yi), new(w, -yi),     // cánh dưới → bụng phải
                new(w, yi), new(x, yi), new(x, y), new(-x, y),          // cánh trên
                new(-x, yi), new(-w, yi), new(-w, -yi), new(-x, -yi)    // bụng trái → cánh dưới
            };
        }

        /// <summary>Diện tích A = 2·bf·tf + (h − 2tf)·tw (mm²).</summary>
        public double Area => 2 * Bf * Tf + (H - 2 * Tf) * Tw;

        /// <summary>Mô men quán tính trục mạnh Iₓ = [bf·h³ − (bf − tw)(h − 2tf)³] / 12 (mm⁴).</summary>
        public double Ix => (Bf * Math.Pow(H, 3) - (Bf - Tw) * Math.Pow(H - 2 * Tf, 3)) / 12;

        /// <summary>Mô men quán tính trục yếu I_y = [2·tf·bf³ + (h − 2tf)·tw³] / 12 (mm⁴).</summary>
        public double Iy => (2 * Tf * Math.Pow(Bf, 3) + (H - 2 * Tf) * Math.Pow(Tw, 3)) / 12;

        /// <summary>Mô men kháng uốn Wₓ = 2Iₓ / h (mm³).</summary>
        public double Wx => 2 * Ix / H;

        /// <summary>Khối lượng trên 1 m dài (kg/m), thép ρ = 7850 kg/m³.</summary>
        public double MassPerMeter => Area * 1e-6 * 7850;

        public string Validate()
        {
            if (H <= 0 || Bf <= 0 || Tw <= 0 || Tf <= 0) return "Các kích thước h, bf, tw, tf phải dương.";
            if (2 * Tf >= H) return "Dữ liệu sai: phải có 2·tf < h.";
            if (Tw >= Bf) return "Dữ liệu sai: phải có tw < bf.";
            return string.Empty;
        }
    }
}
