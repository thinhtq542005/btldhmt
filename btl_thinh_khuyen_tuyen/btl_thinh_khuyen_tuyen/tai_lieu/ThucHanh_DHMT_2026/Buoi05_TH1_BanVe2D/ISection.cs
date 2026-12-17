// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 05 (Buổi 5) – Thực hành 1 – Vẽ chi tiết bản vẽ xây dựng 2D
//  Tệp       : ISection.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;

namespace Lab05_TH1_BanVe2D
{
    /// <summary>
    /// Tiết diện thép hình chữ I/H tổ hợp từ h, bf, tw, tf (bỏ qua bán kính lượn chân cánh).
    /// Mô hình thuần, KHÔNG phụ thuộc WPF. Gốc tọa độ tại TÂM tiết diện, đơn vị mm.
    /// Hàm Outline() sẽ được dùng lại ở MiniProject3D để đùn tiết diện thành dầm/cột 3D (Buổi 12).
    /// </summary>
    public sealed class ISection
    {
        public double H { get; init; } = 400;   // chiều cao tiết diện
        public double Bf { get; init; } = 200;  // bề rộng cánh
        public double Tw { get; init; } = 8;    // chiều dày bụng
        public double Tf { get; init; } = 13;   // chiều dày cánh

        /// <summary>12 đỉnh của đường bao, bắt đầu từ góc dưới-trái, ngược chiều kim đồng hồ.</summary>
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
            if (H <= 0 || Bf <= 0 || Tw <= 0 || Tf <= 0) return "Các kích thước phải dương.";
            if (2 * Tf >= H) return "Phải có 2·tf < h.";
            if (Tw >= Bf) return "Phải có tw < bf.";
            return "";
        }
    }
}
