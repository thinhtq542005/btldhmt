// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC ĐỒ HỌA 2D – ĐƯỜNG TRÒN, ĐIỂM GIÓNG KHÔNG XUYÊN BÊ TÔNG & CĂN HÀNG LEADER]
//  1. PHƯƠNG TRÌNH ĐƯỜNG TRÒN ĐỂ ĐẶT ĐƯỜNG GIÓNG KÍCH THƯỚC PHÍA TRÊN (c và D − 2c):
//     Đường tròn tâm (0, 0) bán kính R có phương trình x² + y² = R².
//     Tại hoành độ mép trong lớp bảo vệ x = ±(R − c), điểm nằm TRÊN đường tròn có tung độ:
//         y_circle = √(R² − (R − c)²)
//     Đặt 3 chân đường gióng tại cùng cao độ y_circle: (−R, y_circle), (−R + c, y_circle), (R − c, y_circle).
//     → Đường kích thước vẫn nằm NGANG chuẩn xác, còn 3 đường gióng đi thẳng lên từ biên đường tròn,
//       hoàn toàn KHÔNG xuyên cắt vào vùng bê tông bên trong!
//
//  2. CĂN THẲNG HÀNG 4 GHI CHÚ [1]–[4] Ở MỌI MỨC ZOOM:
//     Đổi tâm cọc sang màn hình: centerScreen = p.ToScreen((0, 0)).
//     Hoành độ đầu kệ (nằm ngoài mép phải đường tròn 38 DIP): shelfX = centerScreen.X + R · p.Scale + 38.
//     Tung độ 4 dòng kệ cách đều 70 DIP quanh tâm: centerScreen.Y + { -105, -35, +35, +105 }.
//     Với mỗi điểm neo pt, đổi sang màn hình s = p.ToScreen(pt), rồi truyền (dx = shelfX − s.X, dy = shelfY − s.Y).
//     → Bất kể bạn zoom to hay nhỏ, 4 dòng ghi chú luôn thẳng hàng tăm tắp, cách đều nhau, ngoài vòng tròn!
//
//  3. PAINTER'S ALGORITHM CHO ỐNG SIÊU ÂM:
//     Vẽ đường tròn bê tông (Hatch.Concrete) trước → cuối cùng vẽ ống siêu âm với fill = Brushes.White
//     → nền trắng của ống tự đè che nét hatch bên trong lòng ống!
// ============================================================================

using ontap_bai3.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace ontap_bai3
{
    /// <summary>
    /// Bản vẽ mặt cắt ngang cọc khoan nhồi tiết diện tròn (cài đặt IDrawingScene, gốc tại tâm cọc).
    /// Thứ tự lớp vẽ: bê tông → trục đối xứng → đai xoắn & cung nối chồng → đai gia cường
    /// → thép chủ → ống siêu âm (che hatch) → kích thước → ghi chú → tên hình & thông số.
    /// </summary>
    public sealed class BoredPileScene : IDrawingScene
    {
        private readonly BoredPile _pile; // Composition: Scene nắm giữ đối tượng Model BoredPile
        private readonly bool _symbols;

        public BoredPileScene(BoredPile pile, bool symbols = false)
        {
            _pile = pile;
            _symbols = symbols;
        }

        private string? Sym(string symbol) => _symbols ? symbol : null;

        private double Margin => 0.36 * _pile.D;

        /// <summary>Hộp bao (mm) đủ rộng chứa đường tròn cọc, dim trên/dưới, 4 leader bên phải và 2 dòng tiêu đề.</summary>
        public Rect WorldBounds
        {
            get
            {
                double r = _pile.D / 2, m = Margin;
                return new Rect(-r - 0.55 * m, -r - 1.35 * m, _pile.D + 2.65 * m, _pile.D + 2.25 * m);
            }
        }

        void IDrawingScene.Draw(Painter p)
        {
            BoredPile pile = _pile;
            double r = pile.D / 2;
            double ts = DraftStyle.TextSize;

            // 1. Đường tròn cọc: tô ký hiệu bê tông, viền nét đậm
            p.Circle(new P2(0, 0), r, Hatch.Concrete, DraftStyle.Outline);

            // 2. Hai trục đối xứng nét chấm gạch vươn ra ngoài đường tròn mỗi phía 0.14·D
            double axExt = r + 0.14 * pile.D;
            p.Line(new P2(-axExt, 0), new P2(axExt, 0), DraftStyle.Axis);
            p.Line(new P2(0, -axExt), new P2(0, axExt), DraftStyle.Axis);

            // 3. Đai xoắn (bán kính Rđ) và cung nối chồng từ 100° đến 150° lệch vào trong 1,2·Øđ (gấp khúc 24 đoạn)
            if (pile.SpiralRadius > 0)
            {
                p.Circle(new P2(0, 0), pile.SpiralRadius, null, DraftStyle.Stirrup);
                double lapR = pile.SpiralRadius - 1.2 * pile.SpiralDia;
                if (lapR > 0)
                    p.Polyline(BoredPile.Arc(lapR, 100, 150, 24), DraftStyle.Stirrup);
            }

            // 4. Đai gia cường (bán kính Rg, màu đỏ khác màu đai xoắn)
            if (pile.RingRadius > 0)
                p.Circle(new P2(0, 0), pile.RingRadius, null, DraftStyle.Ring);

            // 5. Thép chủ (n thanh chia đều theo góc cực θᵢ)
            List<P2> bars = pile.BarCenters();
            foreach (P2 c in bars)
                p.Circle(c, pile.MainDia / 2, DraftStyle.Bar, null);

            // 6. Ống siêu âm: 2 đường tròn đồng tâm; đường tròn ngoài tô Brushes.White để che hatch bê tông
            List<P2> tubes = pile.TubeCenters();
            foreach (P2 c in tubes)
            {
                p.Circle(c, pile.TubeDia / 2, Brushes.White, DraftStyle.Tube);
                double rIn = pile.TubeDia / 2 - pile.TubeWall;
                if (rIn > 0)
                    p.Circle(c, rIn, null, DraftStyle.TubeThin);
            }

            // 7. Minh họa ký hiệu P₀, P₁, P₂(θ₂) và bán kính Rt khi bật chế độ sơ đồ tham số
            if (_symbols && bars.Count >= 3)
            {
                p.Line(new P2(0, 0), bars[2], DraftStyle.Dim);
                p.Text(P2.Lerp(new P2(0, 0), bars[2], 0.55), "Rt", ts, 1, 0, -4, -4,
                       brush: DraftStyle.DimTextBrush, bold: true);
                p.Text(bars[0], "P₀", ts, -1, 1, 5, -6, brush: DraftStyle.DimTextBrush);
                p.Text(bars[1], "P₁", ts, -1, 1, 6, -4, brush: DraftStyle.DimTextBrush);
                p.Text(bars[2], "P₂ (θ₂)", ts, -1, 1, 8, -2, brush: DraftStyle.DimTextBrush);
            }

            // 8. Kích thước: D (phía dưới); c và (D − 2c) (phía trên, chân gióng đặt tại yCircle trên đường tròn)
            double dimBotOff = r + 0.24 * pile.D;
            p.Dimension(new DimensionSpec(new P2(r, 0), new P2(-r, 0), dimBotOff, Sym("D")), DraftStyle.Dim, ts);

            double xInner = r - pile.Cover;
            double yCircle = (pile.Cover > 0 && pile.Cover < r) ? Math.Sqrt(Math.Max(0, r * r - xInner * xInner)) : 0;
            double offTop = (r + 0.16 * pile.D) - yCircle;
            p.Dimension(new DimensionSpec(new P2(-r, yCircle), new P2(-xInner, yCircle), offTop, Sym("c")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(new P2(-xInner, yCircle), new P2(xInner, yCircle), offTop, Sym("D − 2c")), DraftStyle.Dim, ts);

            // 9. Bốn ghi chú [1]–[4] xếp thẳng hàng bên phải, cách đều 70 DIP, luôn nằm ngoài đường tròn
            double sc = p.Scale;
            Point centerScreen = p.ToScreen(new P2(0, 0));
            double shelfX = centerScreen.X + r * sc + 38;
            double[] shelfOffsetsY = { -105, -35, 35, 105 };

            // Local Function: gom logic tính tọa độ màn hình chung cho cả 4 đường dẫn
            void DrawAlignedLeader(P2 pt, int slot, string label)
            {
                Point s = p.ToScreen(pt);
                double dx = shelfX - s.X;
                double dy = (centerScreen.Y + shelfOffsetsY[slot]) - s.Y;
                p.Leader(pt, dx, dy, 195, label, DraftStyle.Thin, ts);
            }

            // Chọn 1 thanh thép chủ góc khoảng 30° ở phần tư trên-phải để đường dẫn [1] đẹp, không cắt chữ
            P2 pBar = bars.Count > 0 ? bars[Math.Clamp((int)Math.Round(pile.MainCount / 6.0), 0, bars.Count - 1)]
                                     : BoredPile.Polar(pile.CageRadius, 30);
            DrawAlignedLeader(pBar, 0, _symbols ? "[1] MainCount Ø MainDia" : $"[1] {pile.MainCount}Ø{pile.MainDia:0}");

            P2 pSpiral = BoredPile.Polar(pile.SpiralRadius, 8);
            DrawAlignedLeader(pSpiral, 1, _symbols ? "[2] Ø SpiralDia a SpiralPitch" : $"[2] Ø{pile.SpiralDia:0} a{pile.SpiralPitch:0} (đai xoắn)");

            P2 pRing = BoredPile.Polar(pile.RingRadius, -12);
            DrawAlignedLeader(pRing, 2, _symbols ? "[3] Ø RingDia a RingSpacing" : $"[3] Ø{pile.RingDia:0} a{pile.RingSpacing:0} (đai gia cường)");

            // LINQ OrderByDescending(t => t.X).First(): tự tìm ống siêu âm nằm xa nhất về bên phải
            P2 pTube = tubes.Count > 0 ? tubes.OrderByDescending(t => t.X).First() : BoredPile.Polar(pile.TubeRadius, -30);
            DrawAlignedLeader(pTube, 3, _symbols ? "[4] TubeCount ống, đường kính TubeDia" : $"[4] {pile.TubeCount} ống siêu âm D{pile.TubeDia:0}");

            // 10. Tên hình và dòng thông số (c, μ, s₀) đặt chính giữa dưới dim D (dòng 2 dịch xuống dy = 22 DIP)
            double titleY = -r - 0.35 * pile.D;
            p.Text(new P2(0, titleY),
                   _symbols ? "SƠ ĐỒ THAM SỐ – MẶT CẮT CỌC KHOAN NHỒI" : $"MẶT CẮT NGANG CỌC KHOAN NHỒI D{pile.D:0}",
                   DraftStyle.TitleSize, 0, -1, bold: true);

            string subtitle = _symbols
                ? "Rt = D/2 − c − Øđai − Ø/2; θᵢ = 90° − i·360°/n; Pᵢ = (Rt·cos θᵢ ; Rt·sin θᵢ)"
                : $"Lớp bảo vệ c = {pile.Cover:0}; μ = {pile.SteelRatioPercent:0.00} %; s₀ = {pile.ClearSpacing:0} mm";
            p.Text(new P2(0, titleY), subtitle, ts, 0, -1, dy: 22);
        }
    }
}
