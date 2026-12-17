// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC OOP & TOÁN KẾT CẤU – LỚP MÔ HÌNH MÓNG ĐƠN (MODEL/FOOTING.CS)]
//  1. THƯ VIỆN:
//     - System                    : Cung cấp Math.Ceiling (làm tròn lên), Math.Min/Max, Math.Abs.
//     - System.Collections.Generic: Cung cấp List<double>, List<string>.
//     * KHÔNG using System.Windows → Model thuần túy, chỉ biết toán và số liệu (mm, kg, m³).
//
//  2. CÁC CÔNG THỨC QUAN TRỌNG TRONG BÀI 2:
//     a) Rải thanh cốt thép theo bước (BarOffsets):
//        - Phạm vi rải: span = L − 2c
//        - Số thanh   : n = ⌈(L − 2c) / s⌉ + 1  (làm tròn LÊN để bước thực tế s' ≤ s thiết kế!)
//        - Bước thực  : s' = (L − 2c) / (n − 1)
//        - Vị trí i   : xᵢ = −L/2 + c + i·s'    (với i = 0 … n−1, đối xứng qua tâm 0)
//     b) Khối lượng thép đáy (kg):
//        - Thép có khối lượng riêng ρ = 7850 kg/m³.
//        - Tiết diện 1 thanh đường kính Ø (mm): A = (π·Ø²/4) mm² = (π·Ø²/4)·10⁻⁶ m².
//        - Khối lượng trên 1 mét dài: m = 7850 · π/4 · 10⁻⁶ · Ø² ≈ 0.006165 · Ø² (kg/m).
//        - Tổng khối lượng 1 phương: W = n · (L_thanh / 1000) · (0.006165 · Ø²).
//     c) Thể tích bê tông móng vát (hình hộp dưới + hình chóp cụt trên):
//        - V = A·B·h1 + (H − h1)/6 · [ A·B + (A + a')(B + b') + a'·b' ]
//          trong đó a' = bc + 2·NeckOffset, b' = hc + 2·NeckOffset.
//        - Đổi từ mm³ sang m³: chia cho 10⁹ (1e9), vì 1 m = 1000 mm ⇒ 1 m³ = 1000³ = 10⁹ mm³.
//     d) Thể tích bê tông lót:
//        - V_lót = (A + 2·e_l)·(B + 2·e_l)·t / 10⁹ (m³).
// ============================================================================

using System;
using System.Collections.Generic;

namespace ontap_bai2.Model
{
    /// <summary>
    /// Móng đơn BTCT dưới cột (mô hình thuần, KHÔNG phụ thuộc WPF).
    /// Gốc tọa độ mặt cắt: giao của trục cột với đáy móng (mm, trục y hướng lên).
    /// Gốc tọa độ mặt bằng: tâm cột (0, 0) trước khi tịnh tiến xuống dưới mặt cắt.
    /// </summary>
    public sealed class Footing
    {
        // --- 1. THUỘC TÍNH THAM SỐ (Properties kiểu init-only kèm giá trị mẫu của đề bài) ---
        public double A { get; init; } = 2000;              // cạnh đáy theo x
        public double B { get; init; } = 1600;              // cạnh đáy theo y
        public double H { get; init; } = 500;               // chiều cao móng tại cổ cột
        public double H1 { get; init; } = 250;              // chiều cao mép móng (H1 = H: móng không vát)
        public double Bc { get; init; } = 300;              // tiết diện cột theo x
        public double Hc { get; init; } = 220;              // tiết diện cột theo y
        public double NeckOffset { get; init; } = 50;       // đỉnh móng rộng hơn cột mỗi bên (tạo gờ 50 mm)
        public double StubHeight { get; init; } = 500;      // đoạn cổ cột thể hiện rồi cắt lìa (hs)
        public double LeanThickness { get; init; } = 100;   // chiều dày bê tông lót (t)
        public double LeanExt { get; init; } = 100;         // bê tông lót rộng hơn đáy móng mỗi bên (e_l)
        public double Cover { get; init; } = 50;            // lớp bảo vệ đáy và mép móng (c)

        public double DiaX { get; init; } = 12;             // thép [1] chạy theo x (lớp dưới), rải theo cạnh B
        public double SpacingX { get; init; } = 150;
        public double DiaY { get; init; } = 12;             // thép [2] chạy theo y (lớp trên), rải theo cạnh A
        public double SpacingY { get; init; } = 200;

        public int ColBarCount { get; init; } = 4;          // thép chờ cột [3]
        public double ColDia { get; init; } = 18;
        public double ColTieDia { get; init; } = 6;         // đai cột [4]
        public double ColTieSpacing { get; init; } = 150;

        /// <summary>Số hiệu thanh thép ghi trong ngoặc vuông [1]–[4].</summary>
        public int MarkX { get; init; } = 1;
        public int MarkY { get; init; } = 2;
        public int MarkColBar { get; init; } = 3;
        public int MarkColTie { get; init; } = 4;

        // --- 2. HÀM TĨNH RẢI THANH THEO BƯỚC (STATIC METHOD) ---
        // Dùng "static" vì công thức chỉ phụ thuộc 3 tham số đầu vào (length, cover, spacing),
        // không phụ thuộc trực tiếp vào một biến thành viên nào → tái sử dụng chung cho cả phương X và phương Y!
        public static List<double> BarOffsets(double length, double cover, double spacing)
        {
            double span = length - 2 * cover;
            var list = new List<double>();
            if (span < 0 || spacing <= 0) return list;
            if (span == 0) { list.Add(0); return list; }

            // [MẸO LẬP TRÌNH QUAN TRỌNG]: Trừ 1e-9 (0.000000001) trước khi Math.Ceiling!
            // Lý do: số thực nhị phân (double) đôi khi tính 1500.0 / 150.0 ra 10.000000000000002;
            // nếu không trừ 1e-9 thì Math.Ceiling sẽ nhảy sai từ 10 lên 11 (thừa mất 1 thanh thép!).
            int n = (int)Math.Ceiling(span / spacing - 1e-9) + 1;
            double step = span / (n - 1);         // bước rải thực tế s' ≤ spacing
            double start = -length / 2 + cover;   // vị trí thanh đầu tiên sát mép âm
            for (int i = 0; i < n; i++) list.Add(start + i * step);
            return list;
        }

        // --- 3. CÁC HÀM HÌNH HỌC MẶT CẮT (GỐC (0, 0) TẠI GIAO TRỤC CỘT & ĐÁY MÓNG) ---

        /// <summary>Đa giác 10 đỉnh của bê tông móng + cổ cột (liệt kê ngược chiều kim đồng hồ để tô Hatch).</summary>
        public P2[] SectionOutline()
        {
            double a2 = A / 2, bc2 = Bc / 2, nx = bc2 + NeckOffset, top = H + StubHeight;
            return new P2[]
            {
                new(-a2, 0), new(a2, 0), new(a2, H1), new(nx, H), new(bc2, H),
                new(bc2, top), new(-bc2, top), new(-bc2, H), new(-nx, H), new(-a2, H1)
            };
        }

        /// <summary>
        /// Cạnh thấy vẽ nét đậm trên mặt cắt: đi 1 vòng 10 điểm từ đỉnh-trái cổ cột xuống quanh đáy móng
        /// rồi lên đỉnh-phải cổ cột → cố tình BỎ HỞ cạnh đỉnh cổ cột để chỗ đó vẽ nét cắt lìa nét mảnh!
        /// </summary>
        public P2[] SectionVisibleEdge()
        {
            double a2 = A / 2, bc2 = Bc / 2, nx = bc2 + NeckOffset, top = H + StubHeight;
            return new P2[]
            {
                new(-bc2, top), new(-bc2, H), new(-nx, H), new(-a2, H1), new(-a2, 0),
                new(a2, 0), new(a2, H1), new(nx, H), new(bc2, H), new(bc2, top)
            };
        }

        /// <summary>Hai đầu nét cắt lìa tại đỉnh cổ cột (đoạn nằm ngang → BreakLine tự xoay tia chớp thẳng đứng).</summary>
        public (P2 A, P2 B) StubCut() => (new P2(-Bc / 2, H + StubHeight), new P2(Bc / 2, H + StubHeight));

        /// <summary>Đa giác 4 đỉnh bê tông lót nằm ngay dưới đáy móng (từ y = -t lên y = 0, mở rộng mỗi bên e_l).</summary>
        public P2[] LeanSection()
        {
            double x = A / 2 + LeanExt;
            return new P2[] { new(-x, -LeanThickness), new(x, -LeanThickness), new(x, 0), new(-x, 0) };
        }

        // [CHÚ Ý TRÁNH NHẦM PHƯƠNG X / Y]:
        // - Thép [1] CHẠY SONG SONG TRỤC X (dài A - 2c) nhưng được RẢI DỌC THEO CẠNH B → truyền B vào BarOffsets!
        // - Thép [2] CHẠY SONG SONG TRỤC Y (dài B - 2c) nhưng được RẢI DỌC THEO CẠNH A → truyền A vào BarOffsets!
        public List<double> XBarOffsets() => BarOffsets(B, Cover, SpacingX);
        public List<double> YBarOffsets() => BarOffsets(A, Cover, SpacingY);

        /// <summary>Khoảng lùi từ mép cột tới tâm thanh thép chờ cột (bảo vệ cột 25 + Ø đai + Ø chờ/2).</summary>
        public double ColEdgeToCenter => Math.Min(Bc / 2 - 5, 25 + ColTieDia + ColDia / 2);

        /// <summary>
        /// Cao độ tim chân thép chờ cột: đặt CHỒNG LÊN TRÊN 2 lớp thép đáy:
        ///   y_base = c (bảo vệ đáy) + Ø₁ (lớp thép X) + Ø₂ (lớp thép Y) + Ø_chờ / 2.
        /// </summary>
        public double StarterBaseY => Cover + DiaX + DiaY + ColDia / 2;

        /// <summary>
        /// Đường gấp khúc 3 điểm của 1 thanh thép chờ cột (side = -1: bên trái; +1: bên phải):
        /// đỉnh cổ cột → chân đứng trên lưới thép đáy → bẻ ngang ra ngoài 250 mm (có chặn không vượt quá mép bảo vệ).
        /// </summary>
        public P2[] StarterBar(int side)
        {
            int s = side < 0 ? -1 : 1;
            double xCol = s * Math.Max(0, Bc / 2 - ColEdgeToCenter);
            double yBase = StarterBaseY;
            double xOut = s * Math.Min(A / 2 - Cover, Math.Abs(xCol) + 250);
            return new P2[]
            {
                new(xCol, H + StubHeight),
                new(xCol, yBase),
                new(xOut, yBase)
            };
        }

        /// <summary>Danh sách cao độ Y của các đai cột nằm ngang, rải đều theo bước ColTieSpacing.</summary>
        public List<double> TieLevels()
        {
            var list = new List<double>();
            if (ColTieSpacing <= 0) return list;
            double yMin = Cover + DiaX + DiaY + ColDia + 0.55 * ColTieSpacing;
            double yMax = H + StubHeight - 0.25 * ColTieSpacing;
            for (double y = yMin; y <= yMax + 1e-6; y += ColTieSpacing)
                list.Add(y);
            return list;
        }

        // --- 4. CÁC THUỘC TÍNH TÍNH TOÁN THỐNG KÊ (COMPUTED PROPERTIES) ---
        public int CountX => XBarOffsets().Count;
        public int CountY => YBarOffsets().Count;

        public double ActualSpacingX => CountX > 1 ? (B - 2 * Cover) / (CountX - 1) : 0;
        public double ActualSpacingY => CountY > 1 ? (A - 2 * Cover) / (CountY - 1) : 0;

        public double BarLengthX => A - 2 * Cover;
        public double BarLengthY => B - 2 * Cover;

        /// <summary>Khối lượng thép đáy phương X (kg) = n1 · (L1 / 1000 m) · (0.006165 · Ø1² kg/m).</summary>
        public double MassXKg => CountX * (BarLengthX / 1000.0) * (0.006165 * DiaX * DiaX);

        /// <summary>Khối lượng thép đáy phương Y (kg) = n2 · (L2 / 1000 m) · (0.006165 · Ø2² kg/m).</summary>
        public double MassYKg => CountY * (BarLengthY / 1000.0) * (0.006165 * DiaY * DiaY);

        public double TotalBottomSteelKg => MassXKg + MassYKg;

        /// <summary>Thể tích bê tông móng (m³): V = A·B·h1 + (H − h1)/6 · [A·B + (A + a')(B + b') + a'·b'].</summary>
        public double FootingVolumeM3
        {
            get
            {
                double aPrime = Bc + 2 * NeckOffset;
                double bPrime = Hc + 2 * NeckOffset;
                double vMm3 = A * B * H1 + (H - H1) / 6.0 * (A * B + (A + aPrime) * (B + bPrime) + aPrime * bPrime);
                return vMm3 / 1e9; // Đổi mm³ → m³
            }
        }

        /// <summary>Thể tích bê tông lót (m³) = (A + 2·e_l)·(B + 2·e_l)·t / 10⁹.</summary>
        public double LeanVolumeM3 => (A + 2 * LeanExt) * (B + 2 * LeanExt) * LeanThickness / 1e9;

        /// <summary>Kiểm tra hợp lệ các kích thước và cấu tạo; trả về danh sách cảnh báo (rỗng = đạt).</summary>
        public List<string> Validate()
        {
            var msg = new List<string>();
            if (A <= 0 || B <= 0) msg.Add("Kích thước đáy móng A, B phải dương.");
            if (H <= 0 || H1 <= 0 || H1 > H) msg.Add("Chiều cao móng phải thỏa 0 < h1 ≤ H.");
            if (Bc <= 0 || Hc <= 0) msg.Add("Kích thước cột bc, hc phải dương.");
            if (NeckOffset < 0) msg.Add("Phần mở rộng đỉnh móng không được âm.");
            if (Bc + 2 * NeckOffset > A || Hc + 2 * NeckOffset > B)
                msg.Add("Đỉnh móng (bc + 2·NeckOffset) × (hc + 2·NeckOffset) vượt quá đáy móng A × B.");
            if (StubHeight <= 0) msg.Add("Chiều cao cổ cột hs phải dương.");
            if (LeanThickness <= 0 || LeanExt < 0) msg.Add("Kích thước bê tông lót không hợp lệ.");
            if (Cover < 0) msg.Add("Lớp bảo vệ c không được âm.");
            if (A - 2 * Cover <= 0 || B - 2 * Cover <= 0) msg.Add("Lớp bảo vệ quá lớn so với đáy móng.");
            if (DiaX <= 0 || SpacingX <= 0 || DiaY <= 0 || SpacingY <= 0)
                msg.Add("Đường kính và bước cốt thép đáy phải dương.");
            if (StarterBaseY >= H1)
                msg.Add("Chiều cao mép móng h1 quá nhỏ so với lưới thép đáy và chân thép chờ.");
            if (ColBarCount < 4 || ColDia <= 0 || ColTieDia <= 0 || ColTieSpacing <= 0)
                msg.Add("Thông số thép chờ và đai cột không hợp lệ.");
            return msg;
        }
    }
}
