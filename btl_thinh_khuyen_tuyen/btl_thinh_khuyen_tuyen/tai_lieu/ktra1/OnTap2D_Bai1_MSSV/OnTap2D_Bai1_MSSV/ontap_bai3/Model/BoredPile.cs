// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC TOÁN TỌA ĐỘ CỰC & OOP – LỚP MÔ HÌNH CỌC KHOAN NHỒI (MODEL/BOREDPILE.CS)]
//  1. THƯ VIỆN:
//     - System                    : Cung cấp Math.PI, Math.Cos, Math.Sin (lưu ý: nhận RADIAN, không nhận ĐỘ!).
//     - System.Collections.Generic: Cung cấp List<P2>, List<string>.
//     * Model thuần túy: KHÔNG using System.Windows.
//
//  2. CÁC CÔNG THỨC HÌNH HỌC & KẾT CẤU BÀI 3:
//     a) Bốn bán kính đồng tâm (đi từ ngoài vào trong, Rđ > Rt > Rg > Ro):
//        - Đai xoắn [2]      : Rđ = D/2 − c − Ø_đ / 2
//        - Thép chủ [1]      : Rt = D/2 − c − Ø_đ − Ø / 2
//        - Đai gia cường [3] : Rg = Rt − Ø / 2 − Ø_g / 2
//        - Ống siêu âm [4]   : Ro = Rt − Ø / 2 − Ø_g − D_o / 2
//     b) Tọa độ cực → Đề-các (Polar):
//        - Đổi độ sang radian: rad = angleDeg · π / 180
//        - x = r · cos(rad),  y = r · sin(rad)
//        - Chia đều n thanh (thanh 0 ở đỉnh 90°, quay theo CHIỀU KIM ĐỒNG HỒ nên trừ góc):
//            θᵢ = 90° − i · (360° / n)
//     c) Khoảng hở thông thủy giữa 2 thanh kề nhau theo DÂY CUNG:
//        - Góc ở tâm giữa 2 thanh liền kề là Δθ = 360° / n ⇒ nửa góc là 180° / n = π / n (radian).
//        - Độ dài dây cung nối 2 tâm: L_cung = 2 · Rt · sin(π / n).
//        - Trừ đi 2 nửa đường kính thép (Ø/2 + Ø/2 = Ø):
//            s₀ = 2 · Rt · sin(180° / n) − Ø    (yêu cầu cấu tạo s₀ ≥ 100 mm để bê tông chui lọt!).
//     d) Hàm lượng cốt thép chủ μ (%):
//        - μ = [ n · (πØ²/4) ] / (πD²/4) · 100% = (n · Ø² / D²) · 100%   (π/4 tự triệt tiêu!).
//     e) Khối lượng thép chủ trên 1 m dài cọc:
//        - M = n · 0.006165 · Ø² (kg/m).
// ============================================================================

using System;
using System.Collections.Generic;

namespace ontap_bai3.Model
{
    /// <summary>
    /// Mặt cắt ngang cọc khoan nhồi tiết diện tròn đường kính D (mô hình thuần, KHÔNG phụ thuộc WPF).
    /// Gốc tọa độ đặt tại tâm cọc (0, 0), đơn vị mm, trục y hướng lên.
    /// Thanh thép chủ số 0 ở đỉnh (θ₀ = 90°), đánh số theo chiều kim đồng hồ: θᵢ = 90° − i·360°/n.
    /// </summary>
    public sealed class BoredPile
    {
        // --- 1. THUỘC TÍNH ĐẦU VÀO (init-only properties kèm giá trị mẫu của đề bài) ---
        public double D { get; init; } = 1000;              // đường kính cọc
        public double Cover { get; init; } = 75;            // lớp bảo vệ (tới mép ngoài đai xoắn)
        public int MainCount { get; init; } = 16;           // số thanh thép chủ n [1]
        public double MainDia { get; init; } = 22;          // đường kính thép chủ Ø
        public double SpiralDia { get; init; } = 10;        // đường kính đai xoắn Øđ [2]
        public double SpiralPitch { get; init; } = 200;     // bước đai xoắn
        public double RingDia { get; init; } = 16;          // đường kính đai gia cường Øg [3]
        public double RingSpacing { get; init; } = 2000;    // bước đai gia cường
        public int TubeCount { get; init; } = 3;            // số ống siêu âm [4]
        public double TubeDia { get; init; } = 60;          // đường kính ngoài ống siêu âm Do
        public double TubeWall { get; init; } = 3;          // chiều dày thành ống (mặc định 3 mm)

        public double MinClearSpacing { get; init; } = 100; // khoảng hở thông thủy tối thiểu (100 mm)

        // --- 2. BỐN BÁN KÍNH ĐỒNG TÂM (Computed Properties – tự cập nhật khi bất kỳ tham số nào đổi) ---

        /// <summary>Rđ: bán kính đường tâm đai xoắn = D/2 − c − Øđ/2.</summary>
        public double SpiralRadius => D / 2 - Cover - SpiralDia / 2;

        /// <summary>Rt: bán kính qua tâm thép chủ = D/2 − c − Øđ − Ø/2.</summary>
        public double CageRadius => D / 2 - Cover - SpiralDia - MainDia / 2;

        /// <summary>Rg: bán kính đường tâm đai gia cường = Rt − Ø/2 − Øg/2.</summary>
        public double RingRadius => CageRadius - MainDia / 2 - RingDia / 2;

        /// <summary>Ro: bán kính qua tâm ống siêu âm = Rt − Ø/2 − Øg − Do/2.</summary>
        public double TubeRadius => CageRadius - MainDia / 2 - RingDia - TubeDia / 2;

        // --- 3. CÁC HÀM TĨNH TỌA ĐỘ CỰC & XẤP XỈ CUNG TRÒN (STATIC METHODS) ---

        /// <summary>Chuyển từ tọa độ cực (bán kính r, góc theo ĐỘ) sang tọa độ Đề-các P2(x, y).</summary>
        public static P2 Polar(double r, double angleDeg)
        {
            double rad = angleDeg * Math.PI / 180.0; // Đổi độ → radian trước khi gọi Math.Cos/Sin
            return new P2(r * Math.Cos(rad), r * Math.Sin(rad));
        }

        /// <summary>
        /// Xấp xỉ cung tròn bán kính r từ góc a0 đến a1 (độ) bằng đường gấp khúc gồm "segments" đoạn thẳng.
        /// Kỹ thuật đồ họa máy tính: chia đều góc bằng nội suy tuyến tính ang = a0 + (a1 − a0)·i/segments
        /// rồi gọi Polar(r, ang) sinh ra (segments + 1) đỉnh nối tiếp nhau → dùng vẽ cung nối chồng đai xoắn!
        /// </summary>
        public static List<P2> Arc(double r, double a0, double a1, int segments = 24)
        {
            var pts = new List<P2>(segments + 1);
            if (segments < 1) segments = 1;
            for (int i = 0; i <= segments; i++)
            {
                double ang = a0 + (a1 - a0) * i / segments;
                pts.Add(Polar(r, ang));
            }
            return pts;
        }

        // --- 4. VỊ TRÍ THÉP CHỦ & ỐNG SIÊU ÂM ---

        /// <summary>Góc (độ) của thanh thép chủ thứ i (i = 0 ở đỉnh 90°, quay theo chiều kim đồng hồ).</summary>
        public double BarAngle(int i) => MainCount > 0 ? 90.0 - i * 360.0 / MainCount : 90.0;

        /// <summary>Danh sách tọa độ tâm n thanh thép chủ nằm trên đường tròn bán kính Rt (CageRadius).</summary>
        public List<P2> BarCenters()
        {
            var list = new List<P2>();
            for (int i = 0; i < MainCount; i++)
                list.Add(Polar(CageRadius, BarAngle(i)));
            return list;
        }

        /// <summary>Danh sách tọa độ tâm các ống siêu âm nằm trên đường tròn bán kính Ro (ống đầu ở 90°).</summary>
        public List<P2> TubeCenters()
        {
            var list = new List<P2>();
            for (int i = 0; i < TubeCount; i++)
                list.Add(Polar(TubeRadius, 90.0 - i * 360.0 / TubeCount));
            return list;
        }

        // --- 5. KIỂM TRA KHOẢNG HỞ, HÀM LƯỢNG & KHỐI LƯỢNG THÉP ---

        /// <summary>Khoảng hở thông thủy giữa 2 thanh liền kề: s₀ = 2·Rt·sin(180°/n) − Ø.</summary>
        public double ClearSpacing => ClearSpacingFor(MainCount);

        // Tách thành hàm nhận tham số n để dùng lại khi thử giảm n trong SuggestMainCount()
        public double ClearSpacingFor(int n) =>
            n < 2 ? double.PositiveInfinity : 2 * CageRadius * Math.Sin(Math.PI / n) - MainDia;

        /// <summary>Hàm lượng thép chủ μ = (n·Ø² / D²) · 100 (%).</summary>
        public double SteelRatioPercent => D > 0 ? MainCount * (MainDia * MainDia) / (D * D) * 100.0 : 0;

        /// <summary>Khối lượng thép chủ trên 1 m dài cọc = n · 0.006165 · Ø² (kg/m).</summary>
        public double MainSteelMassPerMeter => MainCount * 0.006165 * MainDia * MainDia;

        /// <summary>
        /// Kiểu trả về "int?" (Nullable int): có thể chứa 1 số nguyên hoặc "null" (không tìm thấy).
        /// Nếu s₀ chưa đạt ≥ 100 mm, giảm n từng 2 thanh (giữ tính chẵn đối xứng) đến khi đạt.
        /// </summary>
        public int? SuggestMainCount()
        {
            for (int n = MainCount - 2; n >= 4; n -= 2)
            {
                if (ClearSpacingFor(n) >= MinClearSpacing)
                    return n;
            }
            return null;
        }

        /// <summary>Kiểm tra hình học và yêu cầu cấu tạo s₀ ≥ 100 mm; trả về danh sách cảnh báo (rỗng = đạt).</summary>
        public List<string> Validate()
        {
            var msg = new List<string>();
            if (D <= 0) msg.Add("Đường kính cọc D phải dương.");
            if (Cover < 0) msg.Add("Lớp bảo vệ c không được âm.");
            if (MainCount < 2 || MainDia <= 0) msg.Add("Số thanh và đường kính thép chủ không hợp lệ.");
            if (SpiralDia <= 0 || SpiralPitch <= 0) msg.Add("Đai xoắn không hợp lệ.");
            if (RingDia <= 0 || RingSpacing <= 0) msg.Add("Đai gia cường không hợp lệ.");
            if (TubeCount < 0 || TubeDia <= 2 * TubeWall) msg.Add("Thông số ống siêu âm không hợp lệ.");
            if (CageRadius <= 0 || RingRadius <= 0 || TubeRadius <= TubeDia / 2)
                msg.Add("Lồng thép và ống siêu âm không đặt vừa trong tiết diện cọc.");

            if (MainCount >= 2 && ClearSpacing < MinClearSpacing)
            {
                int? suggested = SuggestMainCount();
                string hint = suggested.HasValue
                    ? $" → giảm n từng 2 thanh xuống {suggested.Value} (s₀ = {ClearSpacingFor(suggested.Value):0.#} mm)."
                    : " → cần giảm số thanh hoặc tăng D.";
                msg.Add($"KHÔNG ĐẠT: s₀ = {ClearSpacing:0.#} mm < {MinClearSpacing:0} mm{hint}");
            }
            return msg;
        }
    }
}
