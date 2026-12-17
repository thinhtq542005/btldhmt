// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 3: Mặt cắt ngang cọc khoan nhồi tiết diện tròn
//  Tệp       : BoredPile.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;

namespace OnTap2D_Bai3_CocKhoanNhoi
{
    /// <summary>
    /// Mặt cắt ngang cọc khoan nhồi tiết diện tròn (mô hình thuần, KHÔNG phụ thuộc WPF).
    /// Gốc tọa độ tại tâm cọc, đơn vị mm, trục y hướng lên. Từ ngoài vào trong:
    /// bê tông bảo vệ c → đai xoắn → thép chủ → đai gia cường (vòng định vị) → ống siêu âm.
    ///
    ///   R_đ = D/2 − c − Ø_đ/2                    bán kính đường TÂM đai xoắn
    ///   R_t = D/2 − c − Ø_đ − Ø/2                 bán kính vòng tròn qua TÂM các thanh thép chủ
    ///   R_g = R_t − Ø/2 − Ø_g/2                   bán kính đường tâm đai gia cường
    ///   R_o = R_t − Ø/2 − Ø_g − D_o/2             bán kính vòng tròn qua tâm các ống siêu âm
    ///   θᵢ = 90° − i·360°/n                       góc của thanh thứ i (thanh 0 ở đỉnh, đánh số theo chiều kim đồng hồ)
    ///   Pᵢ = (R_t·cos θᵢ ; R_t·sin θᵢ)
    ///   s₀ = 2·R_t·sin(180°/n) − Ø                khoảng hở thông thủy giữa hai thanh kề nhau (theo dây cung)
    /// </summary>
    public sealed class BoredPile
    {
        public double D { get; init; } = 1000;            // đường kính cọc
        public double Cover { get; init; } = 75;          // lớp bê tông bảo vệ (tới mép ngoài đai xoắn)
        public int MainCount { get; init; } = 16;         // số thanh thép chủ
        public double MainDia { get; init; } = 22;
        public double SpiralDia { get; init; } = 10;      // đai xoắn
        public double SpiralPitch { get; init; } = 200;
        public double RingDia { get; init; } = 16;        // đai gia cường (vòng định vị lồng thép)
        public double RingSpacing { get; init; } = 2000;
        public int TubeCount { get; init; } = 3;          // ống siêu âm
        public double TubeDia { get; init; } = 60;        // đường kính ngoài ống
        public double TubeThickness { get; init; } = 3;

        /// <summary>Khoảng hở tối thiểu giữa các thanh thép chủ (mm) để bê tông đổ qua ống tremie lọt qua lồng thép.</summary>
        public double MinClear { get; init; } = 100;

        public double R => D / 2;
        public double SpiralRadius => R - Cover - SpiralDia / 2;
        public double CageRadius => R - Cover - SpiralDia - MainDia / 2;
        public double RingRadius => CageRadius - MainDia / 2 - RingDia / 2;
        public double TubeRadius => CageRadius - MainDia / 2 - RingDia - TubeDia / 2;

        /// <summary>Điểm trên đường tròn bán kính r tại góc θ (độ, đo từ trục x, ngược chiều kim đồng hồ).</summary>
        public static P2 Polar(double r, double angleDeg)
        {
            double t = angleDeg * Math.PI / 180;
            return new P2(r * Math.Cos(t), r * Math.Sin(t));
        }

        /// <summary>Góc (độ) của thanh thép chủ thứ i.</summary>
        public double BarAngle(int i) => 90 - i * 360.0 / MainCount;

        /// <summary>Tâm các thanh thép chủ.</summary>
        public List<P2> BarCenters()
        {
            var list = new List<P2>();
            for (int i = 0; i < MainCount; i++) list.Add(Polar(CageRadius, BarAngle(i)));
            return list;
        }

        /// <summary>Tâm các ống siêu âm: chia đều, ống đầu tiên ở đỉnh (90°).</summary>
        public List<P2> TubeCenters()
        {
            var list = new List<P2>();
            for (int k = 0; k < TubeCount; k++) list.Add(Polar(TubeRadius, 90 - k * 360.0 / TubeCount));
            return list;
        }

        /// <summary>Cung tròn bán kính r từ góc a0 đến a1 (độ) xấp xỉ bằng đường gấp khúc – dùng cho đoạn nối chồng của đai.</summary>
        public static List<P2> Arc(double r, double a0, double a1, int segments = 24)
        {
            var list = new List<P2>();
            for (int i = 0; i <= segments; i++) list.Add(Polar(r, a0 + (a1 - a0) * i / segments));
            return list;
        }

        /// <summary>Khoảng hở thông thủy giữa hai thanh thép chủ kề nhau.</summary>
        public double ClearSpacing => MainCount < 2 ? double.PositiveInfinity
                                                    : 2 * CageRadius * Math.Sin(Math.PI / MainCount) - MainDia;

        public double SteelArea => MainCount * Math.PI * MainDia * MainDia / 4;       // mm²
        public double ConcreteArea => Math.PI * D * D / 4;                            // mm²

        /// <summary>Hàm lượng cốt thép dọc μ (%).</summary>
        public double ReinforcementRatio => 100 * SteelArea / ConcreteArea;

        /// <summary>Khối lượng thép chủ trên 1 m dài cọc (kg/m).</summary>
        public double MainSteelMassPerMeter => SteelArea * 7850 / 1e6;

        public List<string> Validate()
        {
            var msg = new List<string>();
            if (D <= 0) msg.Add("Đường kính cọc phải dương.");
            if (Cover <= 0 || MainDia <= 0 || SpiralDia <= 0 || RingDia <= 0) msg.Add("Lớp bảo vệ và các đường kính thép phải dương.");
            if (MainCount < 3) msg.Add("Lồng thép cần ít nhất 3 thanh thép chủ (thực tế ≥ 6).");
            if (TubeCount < 0 || TubeDia < 0) msg.Add("Số ống và đường kính ống siêu âm không được âm.");
            if (msg.Count > 0) return msg;
            if (CageRadius <= 0) { msg.Add("Lớp bảo vệ quá lớn so với đường kính cọc."); return msg; }
            if (ClearSpacing < MinClear)
                msg.Add($"Khoảng hở thép chủ s₀ = {ClearSpacing:0.#} mm < {MinClear:0} mm → giảm số thanh hoặc tăng Ø.");
            if (ReinforcementRatio < 0.4)
                msg.Add($"Lưu ý: hàm lượng thép μ = {ReinforcementRatio:0.00} % thấp (thường 0,4 – 1 % hoặc lớn hơn).");
            if (TubeCount > 0 && TubeRadius - TubeDia / 2 <= 0) msg.Add("Ống siêu âm không đặt vừa trong lồng thép.");
            if (TubeCount > 1 && TubeRadius > 0 && 2 * TubeRadius * Math.Sin(Math.PI / TubeCount) < TubeDia)
                msg.Add("Các ống siêu âm chồng lên nhau → giảm số ống.");
            return msg;
        }
    }
}
