using System;
using System.Windows;
using System.Windows.Media;

namespace KT2_DamBTCT_0313068
{
    /// <summary>Bút vẽ và cỡ chữ dùng chung cho bản vẽ (đơn vị DIP màn hình).</summary>
    internal static class DraftStyle
    {
        public static readonly Pen Outline = Painter.MakePen(Colors.Black, 2.0);
        public static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.8);
        public static readonly Pen Dim = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);
        public static readonly Pen Stirrup = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.6);
        public static readonly Pen BarPen = Painter.MakePen(Color.FromRgb(0x11, 0x11, 0x11), 1.0);
        public static readonly Pen SelectedPen = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 2.2);
        public static readonly Brush SelectedFill = new SolidColorBrush(Color.FromRgb(0xFF, 0x70, 0x43));
        public static readonly Brush WarnBrush = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28));
        public const double TextSize = 12, TitleSize = 15;
    }

    /// <summary>
    /// Mặt cắt dầm BTCT đúng tỷ lệ, thứ tự vẽ:
    /// bê tông (hatch) → cốt đai → thép dọc (đúng Ø) → kích thước → ghi chú.
    /// Thanh đang chọn được tô sáng; thông tin thanh hiện trong hộp ở góc trên-trái.
    /// </summary>
    public sealed class BeamScene : IDrawingScene
    {
        public BeamSection S { get; set; }
        public (bool Top, int Index)? Selected { get; set; }

        public BeamScene(BeamSection s) => S = s;

        public Rect WorldBounds
        {
            get
            {
                double m = 0.45 * Math.Max(S.B, S.H);
                return new Rect(-m, -m, S.B + 2.4 * m, S.H + 1.6 * m);
            }
        }

        public void Draw(Painter p)
        {
            var s = S;
            double m = 0.45 * Math.Max(s.B, s.H);

            // 1. Bê tông (ký hiệu vật liệu)
            p.Polygon(s.Outline(), Hatch.Concrete, DraftStyle.Outline);

            // 2. Cốt đai (đường tâm bo góc) + móc đai 135°
            var (sx0, sy0, sx1, sy1) = s.StirrupCenterline();
            p.RoundedRect(sx0, sy0, sx1, sy1, 2 * s.StirrupDia, DraftStyle.Stirrup);
            double hook = 6 * s.StirrupDia, k = hook / Math.Sqrt(2);
            p.Line(new P2(sx0 + 2 * s.StirrupDia, sy1), new P2(sx0 + 2 * s.StirrupDia + k, sy1 - k), DraftStyle.Stirrup);
            p.Line(new P2(sx0, sy1 - 2 * s.StirrupDia), new P2(sx0 + k, sy1 - 2 * s.StirrupDia - k), DraftStyle.Stirrup);

            // 3. Thép dọc – đường tròn đúng đường kính; thanh đang chọn tô sáng
            var top = s.BarCenters(top: true);
            var bot = s.BarCenters(top: false);
            for (int i = 0; i < bot.Count; i++) DrawBar(p, bot[i], s.BottomDia, Selected is (false, int bi) && bi == i);
            for (int i = 0; i < top.Count; i++) DrawBar(p, top[i], s.TopDia, Selected is (true, int ti) && ti == i);

            // 4. Kích thước b (dưới), h (trái), a (trái)
            p.Dimension(new DimensionSpec(new P2(s.B, 0), new P2(0, 0), 0.35 * m), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(0, 0), new P2(0, s.H), 0.35 * m), DraftStyle.Dim, DraftStyle.TextSize);
            double a = s.EdgeToCenter(s.BottomDia);
            p.Dimension(new DimensionSpec(new P2(0, 0), new P2(0, a), 0.15 * m), DraftStyle.Dim, DraftStyle.TextSize);

            // 5. Ghi chú thép
            if (top.Count > 0)
                p.Leader(top[^1], 60, -40, 70, $"{s.TopCount}Ø{s.TopDia:0}", DraftStyle.Thin, DraftStyle.TextSize + 1);
            if (bot.Count > 0)
                p.Leader(bot[^1], 60, 40, 70, $"{s.BottomCount}Ø{s.BottomDia:0}", DraftStyle.Thin, DraftStyle.TextSize + 1);
            p.Leader(new P2(sx1, s.H / 2), 50, -10, 90, $"Ø{s.StirrupDia:0} a{s.StirrupSpacing:0}", DraftStyle.Thin, DraftStyle.TextSize + 1);

            // 6. Cảnh báo cấu tạo (nếu có) + tên bản vẽ
            double yTitle = -0.55 * m;
            string warn = WarnText(s);
            p.Text(new P2(s.B / 2, yTitle), $"MẶT CẮT DẦM {s.B:0}×{s.H:0}  (c = {s.Cover:0})",
                   DraftStyle.TitleSize, 0, -1, bold: true);
            if (warn.Length > 0)
                p.Text(new P2(s.B / 2, yTitle), warn, DraftStyle.TextSize, 0, -1, 0, 22, 0, DraftStyle.WarnBrush, bold: true);

            // 7. Hộp thông tin thanh đang chọn (tọa độ MÀN HÌNH – luôn ở góc trên-trái)
            DrawSelectionBox(p);
        }

        private static void DrawBar(Painter p, P2 c, double dia, bool selected)
        {
            if (selected)
                p.Circle(c, dia / 2, DraftStyle.SelectedFill, DraftStyle.SelectedPen);
            else
                p.Circle(c, dia / 2, DraftStyle.BarPen.Brush, DraftStyle.BarPen);
        }

        private static string WarnText(BeamSection s)
        {
            var parts = new System.Collections.Generic.List<string>();
            if (!s.ClearSpacingOk(false))
                parts.Add($"s₀ dưới = {s.ClearSpacing(false):0.#} < {s.MinClear(false):0} mm");
            if (!s.ClearSpacingOk(true))
                parts.Add($"s₀ trên = {s.ClearSpacing(true):0.#} < {s.MinClear(true):0} mm");
            return parts.Count == 0 ? string.Empty : "⚠ KHÔNG ĐẠT: " + string.Join("; ", parts);
        }

        private void DrawSelectionBox(Painter p)
        {
            if (Selected is not (bool isTop, int idx)) return;
            var centers = S.BarCenters(isTop);
            if (idx < 0 || idx >= centers.Count) return;
            P2 c = centers[idx];
            double dia = S.BarDia(isTop);
            string layer = isTop ? "Lớp TRÊN" : "Lớp DƯỚI";
            int count = S.BarCount(isTop);

            var white = new SolidColorBrush(Color.FromArgb(0xF2, 0xFF, 0xFF, 0xFF));
            var border = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 1.2);
            p.ScreenRect(new Point(12, 12), 286, 116, white, border);
            p.TextScreen(22, 18, "THANH THÉP ĐANG CHỌN", 12.5, bold: true);
            p.TextScreen(22, 40, $"{layer} – thanh {idx + 1}/{count}", 12);
            p.TextScreen(22, 60, $"Đường kính Ø = {dia:0.#} mm", 12);
            p.TextScreen(22, 80, $"Tâm: x = {c.X:0.#} mm;  y = {c.Y:0.#} mm", 12);
            p.TextScreen(22, 100, $"s₀ hàng {(isTop ? "trên" : "dưới")} = {S.ClearSpacing(isTop):0.#} mm", 12);
        }
    }
}
