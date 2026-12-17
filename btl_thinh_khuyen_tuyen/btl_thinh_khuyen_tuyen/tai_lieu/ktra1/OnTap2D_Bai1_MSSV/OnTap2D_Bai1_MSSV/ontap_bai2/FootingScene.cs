// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC – PHÉP TỊNH TIẾN 2D, CHIA NHỎ HÀM & PAINTER'S ALGORITHM]
//  1. TÁCH HÀM (Modularization / Decomposition):
//     Thay vì dồn 200 dòng vẽ vào 1 hàm Draw(), ta tách thành:
//       • DrawSection(...) : chỉ lo vẽ Mặt cắt (trên)
//       • DrawPlan(...)    : chỉ lo vẽ Mặt bằng (dưới)
//     Giúp code dễ đọc, dễ sửa lỗi từng hình chiếu độc lập.
//
//  2. PHÉP TỊNH TIẾN 2D (Translation) CHO HAI HÌNH CHIẾU:
//     Mặt bằng có tâm cột ở (0, 0) trong hệ tọa độ riêng. Muốn đặt thẳng hàng xuống DƯỚI mặt cắt,
//     ta viết hàm biến đổi điểm:
//         T(x, y) = (x ; y + PlanShiftY)   với PlanShiftY < 0
//     Nhờ đó mọi tọa độ của mặt bằng viết rất tự nhiên quanh gốc (0, 0) (ví dụ ±A/2, ±B/2),
//     chỉ cần bọc trong T(...) là tự động dịch xuống đúng vị trí, không bao giờ phải cộng tay!
//
//  3. PAINTER'S ALGORITHM (THỨ TỰ LỚP VẼ):
//     Trên mặt bằng: vẽ LƯỚI THÉP trước, sau đó mới vẽ hình chữ nhật CỘT (tô Hatch.Concrete).
//     Vì Hatch.Concrete có nền đục (#F2F2F2), cột sẽ tự CHE các nét lưới thép đi ngang qua cột
//     giống đúng bản vẽ kỹ thuật mà không cần tính toán cắt đoạn thép!
// ============================================================================

using ontap_bai2.Model;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ontap_bai2
{
    /// <summary>
    /// Bản vẽ móng đơn gồm 2 hình chiếu thẳng hàng theo phương đứng (cài đặt IDrawingScene):
    ///   • Trên: Mặt cắt dọc trục A (gốc tại giao trục cột với đáy móng).
    ///   • Dưới: Mặt bằng bố trí cốt thép móng (khai báo tại tâm cột rồi tịnh tiến qua T(x, y)).
    /// </summary>
    public sealed class FootingScene : IDrawingScene
    {
        private readonly Footing _f;      // Composition: Scene nắm giữ đối tượng Model Footing
        private readonly bool _symbols;   // Cờ chế độ hiện ký hiệu (A, B, H...) thay cho con số

        public FootingScene(Footing f, bool symbols = false)
        {
            _f = f;
            _symbols = symbols;
        }

        private string? Sym(string symbol) => _symbols ? symbol : null;

        // Mọi khoảng lề và khoảng hở giữa 2 hình chiếu đều tính tỷ lệ theo A, B (KHÔNG viết số cứng!)
        private double RefScale => Math.Max(_f.A + 2 * _f.LeanExt, _f.B + 2 * _f.LeanExt);
        private double Margin => 0.25 * RefScale;

        /// <summary>Độ dời theo phương y (âm = đi xuống dưới) để tịnh tiến mặt bằng xuống dưới mặt cắt.</summary>
        private double PlanShiftY => -(_f.LeanThickness + _f.B / 2 + _f.LeanExt + 1.9 * Margin);

        /// <summary>
        /// Phép tịnh tiến T(x, y) đưa tọa độ mặt bằng (gốc tâm cột) về hệ tọa độ chung của bản vẽ.
        /// Kỹ thuật OOP: Method Overloading (nạp chồng phương thức) — cùng tên T nhưng có 2 bản:
        /// nhận (double, double) hoặc nhận P2.
        /// </summary>
        private P2 T(double x, double y) => new(x, y + PlanShiftY);
        private P2 T(P2 p) => new(p.X, p.Y + PlanShiftY);

        /// <summary>Hộp bao tổng cộng của CẢ HAI HÌNH CHIẾU để Zoom Extents thấy trọn vẹn toàn bộ bản vẽ.</summary>
        public Rect WorldBounds
        {
            get
            {
                double m = Margin;
                double halfW = _f.A / 2 + _f.LeanExt;
                double xMin = -halfW - 1.3 * m;
                double xMax = halfW + 2.5 * m;
                double yMax = _f.H + _f.StubHeight + 0.9 * m;
                double yMin = PlanShiftY - (_f.B / 2 + _f.LeanExt) - 1.35 * m;
                return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
            }
        }

        void IDrawingScene.Draw(Painter p)
        {
            Footing f = _f;
            double m = Margin;
            double sc = p.Scale, ts = DraftStyle.TextSize;

            DrawSection(p, f, m, sc, ts);
            DrawPlan(p, f, m, sc, ts);
        }

        private void DrawSection(Painter p, Footing f, double m, double sc, double ts)
        {
            double a2 = f.A / 2, bc2 = f.Bc / 2;
            double topY = f.H + f.StubHeight;

            // 1. Bê tông lót (tô xám nhạt, viền nét mảnh)
            p.Polygon(f.LeanSection(), DraftStyle.LeanFill, DraftStyle.Thin);

            // 2. Bê tông móng + cổ cột (đa giác 10 đỉnh, tô ký hiệu bê tông, không viền)
            p.Polygon(f.SectionOutline(), Hatch.Concrete, null);

            // 3. Cạnh thấy (nét đậm, bỏ hở cạnh cắt lìa ở đỉnh cổ cột)
            p.Polyline(f.SectionVisibleEdge(), DraftStyle.Outline);

            // 4. Nét cắt lìa ở đỉnh cổ cột (tái sử dụng BreakLine của Bài 1, kích thước tỷ lệ theo Bc)
            var (cutA, cutB) = f.StubCut();
            p.Polyline(BreakLine.Points(cutA, cutB, 0.16 * f.Bc, 0.08 * f.Bc), DraftStyle.Thin);

            // 5. Thép đáy 2 lớp trên mặt cắt:
            //    - Lớp dưới [1] chạy dọc theo mặt cắt (đoạn thẳng ngang ở cao độ y = c + Ø₁/2)
            //    - Lớp trên [2] đâm vuông góc mặt cắt (các chấm tròn ở cao độ y = c + Ø₁ + Ø₂/2)
            double yBarX = f.Cover + f.DiaX / 2;
            p.Line(new P2(-a2 + f.Cover, yBarX), new P2(a2 - f.Cover, yBarX), DraftStyle.Rebar);

            double yBarY = f.Cover + f.DiaX + f.DiaY / 2;
            List<double> yBarsX = f.YBarOffsets();
            foreach (double x in yBarsX)
                p.Circle(new P2(x, yBarY), f.DiaY / 2, DraftStyle.RebarBrush, null);

            // 6. Thép chờ cột [3] (2 thanh thấy trái/phải) và đai cột [4] (các đoạn ngang)
            P2[] leftStarter = f.StarterBar(-1);
            P2[] rightStarter = f.StarterBar(1);
            p.Polyline(leftStarter, DraftStyle.Rebar);
            p.Polyline(rightStarter, DraftStyle.Rebar);

            double tieHalf = Math.Abs(rightStarter[0].X);
            foreach (double yTie in f.TieLevels())
                p.Line(new P2(-tieHalf, yTie), new P2(tieHalf, yTie), DraftStyle.Stirrup);

            // 7. Trục định vị 1 (đứng tại x = 0) + vòng tròn ký hiệu ở đỉnh trục
            //    Lưu ý: AxisBubble nhận tọa độ MÀN HÌNH (DIP, Y hướng xuống) → trừ BubbleRadius để đẩy vòng tròn lên trên!
            double axBottom = -f.LeanThickness - 0.16 * m;
            double axTop = topY + 0.25 * m;
            p.Line(new P2(0, axBottom), new P2(0, axTop), DraftStyle.Axis);
            Point b1 = p.ToScreen(new P2(0, axTop));
            p.AxisBubble(new Point(b1.X, b1.Y - DraftStyle.BubbleRadius), "1", DraftStyle.BubbleRadius, DraftStyle.AxisBubble, ts);

            // 8. Kích thước mặt cắt: A ở dưới; chuỗi t, h1, (H − h1) và tổng H bên trái
            double dimDown = f.LeanThickness + 0.24 * m;
            p.Dimension(new DimensionSpec(new P2(a2, 0), new P2(-a2, 0), dimDown, Sym("A")), DraftStyle.Dim, ts);

            double xDimLeft = -a2;
            double off1 = f.LeanExt + 0.25 * m;
            double off2 = f.LeanExt + 0.50 * m;
            p.Dimension(new DimensionSpec(new P2(xDimLeft, -f.LeanThickness), new P2(xDimLeft, 0), off1, Sym("t")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(new P2(xDimLeft, 0), new P2(xDimLeft, f.H1), off1, Sym("h1")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(new P2(xDimLeft, f.H1), new P2(xDimLeft, f.H), off1, Sym("H − h1")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(new P2(xDimLeft, 0), new P2(xDimLeft, f.H), off2, Sym("H")), DraftStyle.Dim, ts);
            if (_symbols)
                p.Dimension(new DimensionSpec(new P2(xDimLeft, f.H), new P2(xDimLeft, topY), off1, "hs"), DraftStyle.Dim, ts);

            // 9. Ghi chú mặt cắt (đẩy đầu kệ ra ngoài mép phải bằng cách đổi mm → DIP qua * sc)
            double rightEdge = a2 + f.LeanExt;
            double OutX(P2 pt) => Math.Max(24, (rightEdge - pt.X) * sc + 30);

            P2 pColBar = new(rightStarter[0].X, f.H + 0.78 * f.StubHeight);
            p.Leader(pColBar, (bc2 - pColBar.X) * sc + 45, -24, 150,
                     _symbols ? $"[{f.MarkColBar}] ColBarCount Ø ColDia" : $"[{f.MarkColBar}] {f.ColBarCount}Ø{f.ColDia:0} thép chờ cột",
                     DraftStyle.Thin, ts);

            P2 pTie = new(tieHalf, f.H + 0.42 * f.StubHeight);
            p.Leader(pTie, (bc2 - pTie.X) * sc + 45, 20, 185,
                     _symbols ? $"[{f.MarkColTie}] Ø ColTieDia a ColTieSpacing" : $"[{f.MarkColTie}] Ø{f.ColTieDia:0} a{f.ColTieSpacing:0}",
                     DraftStyle.Thin, ts);

            P2 pBarY = yBarsX.Count > 0 ? new P2(yBarsX[^1], yBarY) : new P2(a2 - f.Cover, yBarY);
            p.Leader(pBarY, OutX(pBarY), -28, 130,
                     _symbols ? $"[{f.MarkY}] Ø DiaY a SpacingY" : $"[{f.MarkY}] Ø{f.DiaY:0} a{f.SpacingY:0}",
                     DraftStyle.Thin, ts);

            P2 pBarX = new(a2 - f.Cover - 120, yBarX);
            p.Leader(pBarX, OutX(pBarX), 18, 130,
                     _symbols ? $"[{f.MarkX}] Ø DiaX a SpacingX" : $"[{f.MarkX}] Ø{f.DiaX:0} a{f.SpacingX:0}",
                     DraftStyle.Thin, ts);

            P2 pLean = new(a2 + 0.5 * f.LeanExt, -0.5 * f.LeanThickness);
            p.Leader(pLean, OutX(pLean), 34, 210,
                     _symbols ? "Bê tông lót dày t, rộng hơn móng e_l" : $"Bê tông lót dày {f.LeanThickness:0}",
                     DraftStyle.Thin, ts);

            // 10. Tên hình mặt cắt
            p.Text(new P2(0, -f.LeanThickness - 0.52 * m), "MẶT CẮT DỌC TRỤC A",
                   DraftStyle.TitleSize, 0, -1, bold: true);
        }

        private void DrawPlan(Painter p, Footing f, double m, double sc, double ts)
        {
            double a2 = f.A / 2, b2 = f.B / 2;
            double bc2 = f.Bc / 2, hc2 = f.Hc / 2;
            double nx = bc2 + f.NeckOffset, ny = hc2 + f.NeckOffset;
            double lx = a2 + f.LeanExt, ly = b2 + f.LeanExt;

            // 1. Bê tông lót trên mặt bằng (nét đứt, bao ngoài đáy móng mỗi bên e_l)
            p.Polygon(new[] { T(-lx, -ly), T(lx, -ly), T(lx, ly), T(-lx, ly) }, null, DraftStyle.Dashed);

            // 2. Đáy móng (nét đậm)
            p.Polygon(new[] { T(-a2, -b2), T(a2, -b2), T(a2, b2), T(-a2, b2) }, null, DraftStyle.Outline);

            // 3. Hình chữ nhật đỉnh móng (bc + 2·NeckOffset) × (hc + 2·NeckOffset) và 4 gờ vát nối ra 4 góc đáy
            p.Polygon(new[] { T(-nx, -ny), T(nx, -ny), T(nx, ny), T(-nx, ny) }, null, DraftStyle.Thin);
            p.Line(T(-a2, -b2), T(-nx, -ny), DraftStyle.Thin);
            p.Line(T(a2, -b2), T(nx, -ny), DraftStyle.Thin);
            p.Line(T(a2, b2), T(nx, ny), DraftStyle.Thin);
            p.Line(T(-a2, b2), T(-nx, ny), DraftStyle.Thin);

            // 4. Lưới thép đáy (vẽ TRƯỚC cột; chọn mỗi phương 1 thanh đại diện vẽ đậm để gắn ghi chú)
            List<double> xOffsets = f.XBarOffsets();   // tọa độ y của các thanh chạy ngang (phương X)
            List<double> yOffsets = f.YBarOffsets();   // tọa độ x của các thanh chạy dọc (phương Y)

            int repX = xOffsets.Count > 2 ? 2 : xOffsets.Count / 2;
            int repY = yOffsets.Count > 2 ? yOffsets.Count - 3 : yOffsets.Count / 2;

            for (int i = 0; i < xOffsets.Count; i++)
            {
                double y = xOffsets[i];
                Pen pen = i == repX ? DraftStyle.RebarBold : DraftStyle.RebarThin;
                p.Line(T(-a2 + f.Cover, y), T(a2 - f.Cover, y), pen);
            }
            for (int i = 0; i < yOffsets.Count; i++)
            {
                double x = yOffsets[i];
                Pen pen = i == repY ? DraftStyle.RebarBold : DraftStyle.RebarThin;
                p.Line(T(x, -b2 + f.Cover), T(x, b2 - f.Cover), pen);
            }

            // 5. Cột (vẽ SAU lưới thép để Hatch.Concrete che đi phần lưới thép đi qua lòng cột)
            p.Polygon(new[] { T(-bc2, -hc2), T(bc2, -hc2), T(bc2, hc2), T(-bc2, hc2) }, Hatch.Concrete, DraftStyle.Outline);

            // 6. Trục định vị: trục 1 (đứng, thẳng hàng với trục 1 mặt cắt) và trục A (ngang)
            double axYTop = ly + 0.16 * m, axYBot = -ly - 0.16 * m;
            double axXLeft = -lx - 0.16 * m, axXRight = lx + 0.16 * m;
            p.Line(T(0, axYBot), T(0, axYTop), DraftStyle.Axis);
            p.Line(T(axXLeft, 0), T(axXRight, 0), DraftStyle.Axis);

            Point s1 = p.ToScreen(T(0, axYTop));
            p.AxisBubble(new Point(s1.X, s1.Y - DraftStyle.BubbleRadius), "1", DraftStyle.BubbleRadius, DraftStyle.AxisBubble, ts);

            Point sA = p.ToScreen(T(axXRight, 0));
            p.AxisBubble(new Point(sA.X + DraftStyle.BubbleRadius, sA.Y), "A", DraftStyle.BubbleRadius, DraftStyle.AxisBubble, ts);

            // 7. Kích thước mặt bằng: chuỗi (A − bc)/2, bc, (A − bc)/2 + tổng A; tương tự theo B
            double offBot1 = f.LeanExt + 0.22 * m;
            double offBot2 = f.LeanExt + 0.48 * m;
            p.Dimension(new DimensionSpec(T(-bc2, -b2), T(-a2, -b2), offBot1, Sym("(A − bc)/2")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(bc2, -b2), T(-bc2, -b2), offBot1, Sym("bc")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(a2, -b2), T(bc2, -b2), offBot1, Sym("(A − bc)/2")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(a2, -b2), T(-a2, -b2), offBot2, Sym("A")), DraftStyle.Dim, ts);

            double offLeft1 = f.LeanExt + 0.22 * m;
            double offLeft2 = f.LeanExt + 0.48 * m;
            p.Dimension(new DimensionSpec(T(-a2, -b2), T(-a2, -hc2), offLeft1, Sym("(B − hc)/2")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(-a2, -hc2), T(-a2, hc2), offLeft1, Sym("hc")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(-a2, hc2), T(-a2, b2), offLeft1, Sym("(B − hc)/2")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(-a2, -b2), T(-a2, b2), offLeft2, Sym("B")), DraftStyle.Dim, ts);

            if (_symbols)
            {
                // Offset âm đẩy dim "c" ngược lại với pháp tuyến trái (xuống/vào góc trên-phải)
                p.Dimension(new DimensionSpec(T(a2 - f.Cover, b2), T(a2, b2), -(f.LeanExt + 0.14 * m), "c"),
                            DraftStyle.Dim, ts);
            }

            // 8. Ghi chú hai phương thép trên mặt bằng kèm số thanh n1, n2 do chương trình tự tính
            double OutPlan(double xWorld) => (lx - xWorld) * sc + 30;
            if (yOffsets.Count > 0)
            {
                double xPick = yOffsets[repY];
                double yPick = 0.48 * (b2 - f.Cover);
                p.Leader(T(xPick, yPick), OutPlan(xPick), -26, 150,
                         _symbols ? $"[{f.MarkY}] n2 Ø DiaY a SpacingY" : $"[{f.MarkY}] {f.CountY}Ø{f.DiaY:0} a{f.SpacingY:0}",
                         DraftStyle.Thin, ts);
            }
            if (xOffsets.Count > 0)
            {
                double yPick = xOffsets[repX];
                double xPick = 0.65 * (a2 - f.Cover);
                p.Leader(T(xPick, yPick), OutPlan(xPick), 22, 130,
                         _symbols ? $"[{f.MarkX}] n1 Ø DiaX a SpacingX" : $"[{f.MarkX}] {f.CountX}Ø{f.DiaX:0} a{f.SpacingX:0}",
                         DraftStyle.Thin, ts);
            }

            // 9. Tên hình mặt bằng
            p.Text(T(0, -ly - 0.68 * m), "MẶT BẰNG BỐ TRÍ CỐT THÉP MÓNG",
                   DraftStyle.TitleSize, 0, -1, bold: true);
        }
    }
}
