// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 2: Móng đơn – mặt cắt và mặt bằng bố trí cốt thép
//  Tệp       : FootingScene.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace OnTap2D_Bai2_MongDon
{
    /// <summary>Bút vẽ bổ sung cho bài móng (ngoài DraftStyle của dự án mẫu).</summary>
    internal static class FootingStyle
    {
        public static readonly Pen Hidden = Painter.MakePen(Color.FromRgb(0x50, 0x50, 0x50), 0.8,
                                                              new DashStyle(new double[] { 6, 4 }, 0));       // nét đứt
        public static readonly Pen Mesh = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 0.9);              // lưới thép trên mặt bằng
        public static readonly Pen MeshBold = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 2.0);          // thanh đại diện
        public static readonly Pen Rebar = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 1.8);             // thép trên mặt cắt
        public static readonly Brush RebarFill = Freeze(new SolidColorBrush(Color.FromRgb(0xB7, 0x1C, 0x1C)));
        public static readonly Brush Lean = Freeze(new SolidColorBrush(Color.FromRgb(0xE0, 0xE0, 0xE0)));
        public static readonly Brush PlanFill = Freeze(new SolidColorBrush(Color.FromRgb(0xFA, 0xFA, 0xF5)));

        private static Brush Freeze(Brush b) { b.Freeze(); return b; }
    }

    /// <summary>
    /// Một bản vẽ gồm HAI hình chiếu thẳng hàng theo phương đứng: mặt cắt (trên) và mặt bằng (dưới).
    /// Mặt bằng được vẽ trong hệ tọa độ riêng rồi TỊNH TIẾN xuống dưới bằng vector (0; y_c).
    /// </summary>
    public sealed class FootingScene : IDrawingScene
    {
        private readonly Footing _f;
        private readonly bool _symbols;

        /// <param name="symbols">true: ghi KÝ HIỆU tham số (A, B, H, h1…) thay cho con số – dùng làm sơ đồ tham số của đề bài.</param>
        public FootingScene(Footing f, bool symbols = false) { _f = f; _symbols = symbols; }

        /// <summary>Chữ ghi trên đường kích thước: ký hiệu (chế độ sơ đồ tham số) hoặc null = tự ghi chiều dài.</summary>
        private string? Sym(string symbol) => _symbols ? symbol : null;

        /// <summary>Mô đun bố cục (mm): mọi khoảng cách đặt kích thước, tên hình đều là bội số của g.</summary>
        private double G => 0.12 * Math.Max(_f.A, _f.B);

        /// <summary>Tung độ tâm mặt bằng trong hệ tọa độ bản vẽ.</summary>
        private double PlanCenterY => -_f.LeanThickness - 3.6 * G - _f.B / 2 - _f.LeanExt;

        public Rect WorldBounds
        {
            get
            {
                double g = G, half = _f.A / 2 + _f.LeanExt;
                double top = _f.H + _f.StubHeight + 1.3 * g;
                double bottom = PlanCenterY - _f.B / 2 - _f.LeanExt - 3.2 * g;
                return new Rect(-half - 2.9 * g, bottom, 2 * half + 2.9 * g + 5.2 * g, top - bottom);
            }
        }

        public void Draw(Painter p)
        {
            DrawSection(p);
            DrawPlan(p);
        }

        // =====================================================================
        // MẶT CẮT
        // =====================================================================
        private void DrawSection(Painter p)
        {
            var f = _f;
            double g = G, a = f.A / 2, ext = f.LeanExt, t = f.LeanThickness, top = f.H + f.StubHeight;
            double sc = p.Scale, ts = DraftStyle.TextSize;

            // 1. Bê tông lót, bê tông móng (tô), cạnh thấy, nét cắt lìa cổ cột
            p.Polygon(f.LeanSection(), FootingStyle.Lean, DraftStyle.Thin);
            p.Polygon(f.SectionOutline(), Hatch.Concrete, null);
            p.Polyline(f.SectionVisibleEdge(), DraftStyle.Outline);
            var (ca, cb) = f.StubCut();
            p.Polyline(BreakLine.Points(ca, cb, 0.3 * f.Bc, 0.2 * f.Bc), DraftStyle.Thin);

            // 2. Thép đáy: thanh phương x thấy theo chiều dài (đoạn thẳng), thanh phương y thấy đầu thanh (chấm tròn)
            p.Line(new P2(-a + f.Cover, f.LayerX), new P2(a - f.Cover, f.LayerX), FootingStyle.Rebar);
            List<double> xs = f.YBarOffsets();
            // Chấm thép rất nhỏ khi nhìn toàn móng → bán kính vẽ tối thiểu 2,5 DIP (đổi DIP → mm: chia cho p.Scale)
            double rDot = Math.Max(f.DiaY / 2, 2.5 / sc);
            foreach (double x in xs) p.Circle(new P2(x, f.LayerY), rDot, FootingStyle.RebarFill, null);

            // 3. Thép chờ cột (2 thanh thấy) và đai cột
            p.Polyline(f.StarterBar(-1), FootingStyle.Rebar);
            p.Polyline(f.StarterBar(+1), FootingStyle.Rebar);
            foreach (double y in f.TieLevels())
                p.Line(new P2(-f.StarterX, y), new P2(f.StarterX, y), DraftStyle.Stirrup);

            // 4. Trục cột
            P2 axTop = new(0, top + 0.5 * g);
            p.Line(new P2(0, -t - 0.3 * g), axTop, DraftStyle.Axis);
            Point sTop = p.ToScreen(axTop);
            p.AxisBubble(new Point(sTop.X, sTop.Y - DraftStyle.BubbleRadius), "1", DraftStyle.BubbleRadius, DraftStyle.AxisBubble, 13);

            // 5. Kích thước: A (dưới); bên trái là chuỗi bê tông lót – h₁ – (H − h₁) và tổng H
            p.Dimension(new DimensionSpec(new P2(a, -t), new P2(-a, -t), 0.9 * g, Sym("A")), DraftStyle.Dim, ts);
            double xl = -a - ext;
            p.Dimension(new DimensionSpec(new P2(xl, -t), new P2(xl, 0), 0.8 * g, Sym("t")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(new P2(xl, 0), new P2(xl, f.H1), 0.8 * g, Sym("h1")), DraftStyle.Dim, ts);
            if (_symbols)   // sơ đồ tham số: thêm chiều cao đoạn cổ cột hs
                p.Dimension(new DimensionSpec(new P2(xl, f.H), new P2(xl, top), 0.8 * g, "hs"), DraftStyle.Dim, ts);
            if (f.IsSloped)   // móng không vát: h₁ = H, không cần ghi thêm
            {
                p.Dimension(new DimensionSpec(new P2(xl, f.H1), new P2(xl, f.H), 0.8 * g, Sym("H − h1")), DraftStyle.Dim, ts);
                p.Dimension(new DimensionSpec(new P2(xl, 0), new P2(xl, f.H), 1.8 * g, Sym("H")), DraftStyle.Dim, ts);
            }

            // 6. Ghi chú (đặt hết về bên phải; đổi mm → DIP bằng p.Scale để chữ nằm ngoài hình)
            double Out(double x) => (a + ext - x) * sc + 24;
            double xr = a - f.Cover - 0.06 * f.A;
            p.Leader(new P2(xr, f.LayerX), Out(xr), 24, 120, _symbols ? "[1] Ø DiaX a SpacingX" : $"[1] Ø{f.DiaX:0} a{f.SpacingX:0}",
                     DraftStyle.Thin, ts + 1);
            if (xs.Count > 0)
                p.Leader(new P2(xs[^1], f.LayerY), Out(xs[^1]), -16, 120, _symbols ? "[2] Ø DiaY a SpacingY" : $"[2] Ø{f.DiaY:0} a{f.SpacingY:0}",
                         DraftStyle.Thin, ts + 1);
            p.Leader(new P2(f.StarterX, f.H + 0.62 * f.StubHeight), 46, -18, 130,
                     _symbols ? "[3] ColBarCount Ø ColDia" : $"[3] {f.ColBarCount}Ø{f.ColDia:0} thép chờ cột", DraftStyle.Thin, ts + 1);
            p.Leader(new P2(f.StarterX, f.H + 0.2 * f.StubHeight), 46, 14, 130,
                     _symbols ? "[4] Ø ColTieDia a ColTieSpacing" : $"[4] Ø{f.ColTieDia:0} a{f.ColTieSpacing:0}", DraftStyle.Thin, ts + 1);
            p.Leader(new P2(a + 0.6 * ext, -t / 2), Out(a + 0.6 * ext) + 6, 34, 150,
                     _symbols ? "Bê tông lót dày t, rộng hơn móng e_l" : $"Bê tông lót dày {t:0}", DraftStyle.Thin, ts);

            // 7. Tên hình
            p.Text(new P2(0, -t - 1.75 * g), "MẶT CẮT DỌC TRỤC A", DraftStyle.TitleSize, 0, -1, bold: true);
        }

        // =====================================================================
        // MẶT BẰNG
        // =====================================================================
        private void DrawPlan(Painter p)
        {
            var f = _f;
            double g = G, a = f.A / 2, b = f.B / 2, ext = f.LeanExt, yc = PlanCenterY;
            double sc = p.Scale, ts = DraftStyle.TextSize;
            P2 T(double x, double y) => new(x, y + yc);                    // tịnh tiến hệ mặt bằng → hệ bản vẽ
            P2[] Box(double hx, double hy) => new[] { T(-hx, -hy), T(hx, -hy), T(hx, hy), T(-hx, hy) };

            // 1. Bê tông lót (nét đứt), đáy móng, mặt phẳng đỉnh móng và bốn gờ vát
            p.Polygon(Box(a + ext, b + ext), null, FootingStyle.Hidden);
            p.Polygon(Box(a, b), FootingStyle.PlanFill, DraftStyle.Outline);
            double tx = f.TopFlatX / 2, ty = f.TopFlatY / 2;
            if (f.IsSloped)
            {
                p.Polygon(Box(tx, ty), null, DraftStyle.Thin);
                p.Line(T(-a, -b), T(-tx, -ty), DraftStyle.Thin);
                p.Line(T(a, -b), T(tx, -ty), DraftStyle.Thin);
                p.Line(T(a, b), T(tx, ty), DraftStyle.Thin);
                p.Line(T(-a, b), T(-tx, ty), DraftStyle.Thin);
            }

            // 2. Lưới thép đáy: mỗi thanh là một đoạn thẳng lùi vào c so với mép móng
            List<double> ys = f.XBarOffsets(), xs = f.YBarOffsets();
            foreach (double y in ys) p.Line(T(-a + f.Cover, y), T(a - f.Cover, y), FootingStyle.Mesh);
            foreach (double x in xs) p.Line(T(x, -b + f.Cover), T(x, b - f.Cover), FootingStyle.Mesh);

            // 3. Cột (tô bê tông, vẽ sau để che lưới thép chạy dưới cột)
            p.Polygon(Box(f.Bc / 2, f.Hc / 2), Hatch.Concrete, DraftStyle.Outline);

            // 4. Trục định vị 1 (đứng) và A (ngang)
            P2 v0 = T(0, -b - ext - 0.35 * g), v1 = T(0, b + ext + 0.55 * g);
            p.Line(v0, v1, DraftStyle.Axis);
            Point sv = p.ToScreen(v1);
            p.AxisBubble(new Point(sv.X, sv.Y - DraftStyle.BubbleRadius), "1", DraftStyle.BubbleRadius, DraftStyle.AxisBubble, 13);
            P2 h0 = T(-a - ext - 0.35 * g, 0), h1 = T(a + ext + 0.55 * g, 0);
            p.Line(h0, h1, DraftStyle.Axis);
            Point sh = p.ToScreen(h1);
            p.AxisBubble(new Point(sh.X + DraftStyle.BubbleRadius, sh.Y), "A", DraftStyle.BubbleRadius, DraftStyle.AxisBubble, 13);

            // 5. Kích thước: chuỗi (mép – cột – mép) và tổng, phía dưới và bên trái
            double yb = -b - ext, xl = -a - ext, cx = f.Bc / 2, cy = f.Hc / 2;
            p.Dimension(new DimensionSpec(T(-cx, yb), T(-a, yb), 0.8 * g, Sym("(A − bc)/2")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(cx, yb), T(-cx, yb), 0.8 * g, Sym("bc")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(a, yb), T(cx, yb), 0.8 * g, Sym("(A − bc)/2")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(a, yb), T(-a, yb), 1.6 * g, Sym("A")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(xl, -b), T(xl, -cy), 0.8 * g, Sym("(B − hc)/2")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(xl, -cy), T(xl, cy), 0.8 * g, Sym("hc")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(xl, cy), T(xl, b), 0.8 * g, Sym("(B − hc)/2")), DraftStyle.Dim, ts);
            p.Dimension(new DimensionSpec(T(xl, -b), T(xl, b), 1.6 * g, Sym("B")), DraftStyle.Dim, ts);
            if (_symbols)   // sơ đồ tham số: lớp bảo vệ c (mép móng → đầu thanh thép) ở góc trên-phải
                p.Dimension(new DimensionSpec(T(a - f.Cover, b + ext), T(a, b + ext), 0.45 * g, "c"), DraftStyle.Dim, ts);

            // 6. Thanh đại diện (nét đậm) và ghi chú thống kê: [số hiệu] số thanh Ø – bước
            if (ys.Count > 0)
            {
                double y = ys[ys.Count / 4];                                // một thanh phương x ở khoảng 1/4 dưới
                p.Line(T(-a + f.Cover, y), T(a - f.Cover, y), FootingStyle.MeshBold);
                double x = a - f.Cover - 0.12 * f.A;
                p.Leader(T(x, y), (a + ext - x) * sc + 24, 22, 130,
                         _symbols ? "[1] n1 Ø DiaX a SpacingX" : $"[1] {ys.Count}Ø{f.DiaX:0} a{f.SpacingX:0}", DraftStyle.Thin, ts + 1);
            }
            if (xs.Count > 0)
            {
                double x = xs[3 * xs.Count / 4];                            // một thanh phương y ở khoảng 3/4 phải
                p.Line(T(x, -b + f.Cover), T(x, b - f.Cover), FootingStyle.MeshBold);
                double y = b - f.Cover - 0.1 * f.B;
                p.Leader(T(x, y), (a + ext - x) * sc + 24, -26, 130,
                         _symbols ? "[2] n2 Ø DiaY a SpacingY" : $"[2] {xs.Count}Ø{f.DiaY:0} a{f.SpacingY:0}", DraftStyle.Thin, ts + 1);
            }

            // 7. Tên hình
            p.Text(T(0, -b - ext - 2.45 * g), "MẶT BẰNG BỐ TRÍ CỐT THÉP MÓNG", DraftStyle.TitleSize, 0, -1, bold: true);
        }
    }
}
