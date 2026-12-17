// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 2: Móng đơn – mặt cắt và mặt bằng bố trí cốt thép
//  Tệp       : Footing.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;

namespace OnTap2D_Bai2_MongDon
{
    /// <summary>
    /// Móng đơn BTCT dưới cột, đáy chữ nhật A × B, mặt trên vát (mô hình thuần, KHÔNG phụ thuộc WPF).
    /// Hệ tọa độ MẶT CẮT: gốc tại giao của trục cột với đáy móng, x theo cạnh A, y hướng lên.
    /// Hệ tọa độ MẶT BẰNG: gốc tại tâm cột, x theo cạnh A, y theo cạnh B. Đơn vị mm.
    ///
    ///   Số thanh trên một cạnh dài L, lớp bảo vệ c, bước s:   n = ⌈(L − 2c)/s⌉ + 1   (làm tròn LÊN để bước thực tế ≤ s)
    ///   Bước thực tế (chia đều lại):                           s′ = (L − 2c)/(n − 1) ≤ s
    ///   Vị trí thanh thứ i:                                    −L/2 + c + i·s′,  i = 0…n−1
    /// </summary>
    public sealed class Footing
    {
        public double A { get; init; } = 2000;          // cạnh đáy theo x
        public double B { get; init; } = 1600;          // cạnh đáy theo y
        public double H { get; init; } = 500;           // chiều cao móng tại cổ cột
        public double H1 { get; init; } = 250;          // chiều cao mép móng (H1 = H: móng không vát)
        public double Bc { get; init; } = 300;          // cạnh cột theo x
        public double Hc { get; init; } = 220;          // cạnh cột theo y
        public double NeckOffset { get; init; } = 50;   // mặt phẳng đỉnh móng rộng hơn cột mỗi bên
        public double StubHeight { get; init; } = 500;  // đoạn cổ cột thể hiện trên mặt cắt (rồi cắt lìa)
        public double LeanThickness { get; init; } = 100;   // bê tông lót
        public double LeanExt { get; init; } = 100;         // bê tông lót rộng hơn đáy móng mỗi bên
        public double Cover { get; init; } = 50;        // lớp bê tông bảo vệ đáy và mép móng

        public double DiaX { get; init; } = 12;         // thép chạy theo x (lớp dưới), rải theo cạnh B
        public double SpacingX { get; init; } = 150;
        public double DiaY { get; init; } = 12;         // thép chạy theo y (lớp trên), rải theo cạnh A
        public double SpacingY { get; init; } = 200;

        public int ColBarCount { get; init; } = 4;      // thép chờ cột
        public double ColDia { get; init; } = 18;
        public double ColCover { get; init; } = 25;
        public double ColTieDia { get; init; } = 6;
        public double ColTieSpacing { get; init; } = 150;
        public double LegLength { get; init; } = 250;   // đoạn bẻ chân của thép chờ

        public bool IsSloped => H1 < H;
        public double TopFlatX => Bc + 2 * NeckOffset;  // kích thước mặt phẳng đỉnh móng
        public double TopFlatY => Hc + 2 * NeckOffset;

        // ------------------------------------------------------------------ MẶT CẮT
        /// <summary>Đường bao bê tông móng + cổ cột trên mặt cắt (10 đỉnh, ngược chiều kim đồng hồ).</summary>
        public P2[] SectionOutline()
        {
            double a = A / 2, t = TopFlatX / 2, c = Bc / 2, top = H + StubHeight;
            return new P2[]
            {
                new(-a, 0), new(a, 0), new(a, H1), new(t, H), new(c, H),
                new(c, top), new(-c, top), new(-c, H), new(-t, H), new(-a, H1)
            };
        }

        /// <summary>Cạnh thấy trên mặt cắt (nét đậm): đi từ đỉnh cổ cột bên trái vòng qua đáy sang bên phải.</summary>
        public P2[] SectionVisibleEdge()
        {
            P2[] o = SectionOutline();
            return new[] { o[6], o[7], o[8], o[9], o[0], o[1], o[2], o[3], o[4], o[5] };
        }

        /// <summary>Đoạn cắt lìa ở đỉnh cổ cột.</summary>
        public (P2 A, P2 B) StubCut() => (new P2(-Bc / 2, H + StubHeight), new P2(Bc / 2, H + StubHeight));

        /// <summary>Bê tông lót trên mặt cắt (4 đỉnh).</summary>
        public P2[] LeanSection()
        {
            double a = A / 2 + LeanExt;
            return new P2[] { new(-a, -LeanThickness), new(a, -LeanThickness), new(a, 0), new(-a, 0) };
        }

        /// <summary>Vị trí các thanh rải đều trên cạnh dài L (tính từ tâm).</summary>
        public static List<double> BarOffsets(double length, double cover, double spacing)
        {
            var list = new List<double>();
            double span = length - 2 * cover;
            if (span <= 0 || spacing <= 0) return list;
            int n = Math.Max(2, (int)Math.Ceiling(span / spacing - 1e-9) + 1);
            double pitch = span / (n - 1);
            for (int i = 0; i < n; i++) list.Add(-length / 2 + cover + i * pitch);
            return list;
        }

        /// <summary>Tung độ (mặt bằng) của các thanh chạy theo x.</summary>
        public List<double> XBarOffsets() => BarOffsets(B, Cover, SpacingX);

        /// <summary>Hoành độ (mặt bằng và mặt cắt) của các thanh chạy theo y.</summary>
        public List<double> YBarOffsets() => BarOffsets(A, Cover, SpacingY);

        /// <summary>Cao độ tâm thanh phương x trên mặt cắt (lớp dưới).</summary>
        public double LayerX => Cover + DiaX / 2;

        /// <summary>Cao độ tâm thanh phương y trên mặt cắt (lớp trên, đặt trực tiếp lên lớp dưới).</summary>
        public double LayerY => Cover + DiaX + DiaY / 2;

        public double BarLengthX => A - 2 * Cover;
        public double BarLengthY => B - 2 * Cover;

        /// <summary>Hoành độ tâm thép chờ cột (thanh bên phải) và cao độ chân thép chờ.</summary>
        public double StarterX => Bc / 2 - ColCover - ColTieDia - ColDia / 2;
        public double StarterFootY => LayerY + DiaY / 2 + ColDia / 2;

        /// <summary>Đường tâm thép chờ cột trên mặt cắt (side = −1: thanh trái, +1: thanh phải): thân đứng + chân bẻ ra ngoài.</summary>
        public P2[] StarterBar(int side)
        {
            double x = side * StarterX, y = StarterFootY;
            return new P2[] { new(x, H + StubHeight), new(x, y), new(x + side * LegLength, y) };
        }

        /// <summary>Cao độ các đai cột (từ chân thép chờ lên tới gần chỗ cắt lìa).</summary>
        public List<double> TieLevels()
        {
            var list = new List<double>();
            if (ColTieSpacing <= 0) return list;
            for (double y = StarterFootY + 100; y < H + StubHeight - 40; y += ColTieSpacing) list.Add(y);
            return list;
        }

        // ------------------------------------------------------------------ THỐNG KÊ
        /// <summary>Thể tích bê tông móng (m³): khối hộp A·B·h₁ + khối chóp cụt cao (H − h₁).</summary>
        public double ConcreteVolume
        {
            get
            {
                double a = TopFlatX, b = TopFlatY, hs = H - H1;
                double v = A * B * H1 + hs / 6 * (A * B + (A + a) * (B + b) + a * b);
                return v / 1e9;
            }
        }

        public double LeanVolume => (A + 2 * LeanExt) * (B + 2 * LeanExt) * LeanThickness / 1e9;

        /// <summary>Khối lượng 1 m thép tròn (kg/m): 7850·π·d²/4 ≈ 0,006165·d² (d: mm).</summary>
        public static double MassPerMeter(double dia) => 7850 * Math.PI * dia * dia / 4 / 1e6;

        /// <summary>Khối lượng thép đáy móng (kg), thanh thẳng.</summary>
        public double MeshMass =>
            XBarOffsets().Count * BarLengthX / 1000 * MassPerMeter(DiaX) +
            YBarOffsets().Count * BarLengthY / 1000 * MassPerMeter(DiaY);

        /// <summary>Góc vát mặt trên móng so với phương ngang (độ), theo phương x.</summary>
        public double SlopeAngleX => Math.Atan2(H - H1, (A - TopFlatX) / 2) * 180 / Math.PI;

        public List<string> Validate()
        {
            var msg = new List<string>();
            if (A <= 0 || B <= 0 || H <= 0) msg.Add("A, B, H phải dương.");
            if (H1 <= 0 || H1 > H) msg.Add("Chiều cao mép móng phải thỏa 0 < h₁ ≤ H.");
            if (Bc <= 0 || Hc <= 0) msg.Add("Kích thước cột phải dương.");
            if (TopFlatX > A || TopFlatY > B) msg.Add("Cột (cộng 50 mm mỗi bên) phải nằm trong đáy móng.");
            if (Cover <= 0 || 2 * Cover >= Math.Min(A, B)) msg.Add("Lớp bảo vệ không hợp lệ.");
            if (DiaX <= 0 || DiaY <= 0 || SpacingX <= 0 || SpacingY <= 0) msg.Add("Đường kính và bước thép phải dương.");
            if (msg.Count > 0) return msg;
            if (H1 < 150) msg.Add($"Lưu ý: mép móng h₁ = {H1:0} mm nhỏ (thường lấy ≥ 150 – 200 mm).");
            if (Cover + DiaX + DiaY + 30 > H1) msg.Add("Hai lớp thép không nằm gọn trong chiều cao mép móng h₁.");
            if (StarterX <= 0) msg.Add("Cột quá nhỏ so với thép chờ và lớp bảo vệ cột.");
            return msg;
        }
    }
}
