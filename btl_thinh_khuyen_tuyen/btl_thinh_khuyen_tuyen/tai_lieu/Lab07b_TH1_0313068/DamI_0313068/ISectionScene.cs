using System;
using System.Windows;
using System.Windows.Media;

namespace KT3_ThepI_0313068
{
    /// <summary>Bút vẽ và cỡ chữ dùng chung cho bản vẽ (đơn vị DIP màn hình).</summary>
    internal static class DraftStyle
    {
        public static readonly Pen Outline = Painter.MakePen(Colors.Black, 2.0);
        public static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.8);
        public static readonly Pen Dim = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);
        public static readonly Pen Axis = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9,
                                                            new DashStyle(new double[] { 14, 4, 2, 4 }, 0));   // chấm gạch
        public const double TextSize = 12, TitleSize = 15;
    }

    /// <summary>
    /// Tiết diện thép hình I: đường bao 12 đỉnh, ký hiệu vật liệu thép, hai trục đối xứng nét chấm gạch,
    /// kích thước h và bf, ghi chú tw/tf và BẢNG ĐẶC TRƯNG HÌNH HỌC (A, Ix, Wx, khối lượng).
    /// </summary>
    public sealed class ISectionScene : IDrawingScene
    {
        private readonly ISection _s;
        public ISectionScene(ISection s) => _s = s;

        public Rect WorldBounds
        {
            get
            {
                double m = 0.4 * Math.Max(_s.H, _s.Bf);
                return new Rect(-_s.Bf / 2 - m, -_s.H / 2 - 1.2 * m, _s.Bf + 2.6 * m, _s.H + 2.2 * m);
            }
        }

        public void Draw(Painter p)
        {
            var s = _s;
            double m = 0.4 * Math.Max(s.H, s.Bf);
            double x = s.Bf / 2, y = s.H / 2;

            // 1. Đường bao + ký hiệu vật liệu thép
            p.Polygon(s.Outline(), Hatch.Steel, DraftStyle.Outline);

            // 2. Hai trục đối xứng (nét chấm gạch)
            p.Line(new P2(-x - 0.15 * m, 0), new P2(x + 0.15 * m, 0), DraftStyle.Axis);
            p.Line(new P2(0, -y - 0.15 * m), new P2(0, y + 0.15 * m), DraftStyle.Axis);

            // 3. Kích thước bf (dưới) và h (trái)
            p.Dimension(new DimensionSpec(new P2(x, -y), new P2(-x, -y), 0.35 * m), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(-x, -y), new P2(-x, y), 0.35 * m), DraftStyle.Dim, DraftStyle.TextSize);

            // 4. Ghi chú tw, tf
            p.Leader(new P2(s.Tw / 2, -y / 2), 70, 30, 60, $"tw = {s.Tw:0.#}", DraftStyle.Thin, DraftStyle.TextSize + 1);
            p.Leader(new P2(x * 0.75, y - s.Tf / 2), 60, -35, 60, $"tf = {s.Tf:0.#}", DraftStyle.Thin, DraftStyle.TextSize + 1);

            // 5. Tên tiết diện
            p.Text(new P2(0, -y - 0.75 * m), $"I {s.H:0}×{s.Bf:0}×{s.Tw:0.#}×{s.Tf:0.#}",
                   DraftStyle.TitleSize, 0, -1, bold: true);

            // 6. Bảng đặc trưng hình học (tọa độ màn hình – luôn ở góc trên-trái)
            DrawPropertyTable(p, s);
        }

        private static void DrawPropertyTable(Painter p, ISection s)
        {
            var border = Painter.MakePen(Color.FromRgb(0x45, 0x5A, 0x64), 1.2);
            p.ScreenRect(new Point(12, 12), 268, 142, Brushes.White, border);
            p.TextScreen(22, 18, "ĐẶC TRƯNG HÌNH HỌC", 12.5, bold: true);
            p.TextScreen(22, 42, $"A  = 2·bf·tf + (h − 2tf)·tw = {s.Area:0} mm²", 12);
            p.TextScreen(22, 64, $"Ix = [bf·h³ − (bf − tw)(h − 2tf)³]/12", 12);
            p.TextScreen(22, 82, $"   = {s.Ix / 1e4:0.0} cm⁴", 12);
            p.TextScreen(22, 102, $"Wx = 2Ix/h = {s.Wx / 1e3:0.0} cm³", 12);
            p.TextScreen(22, 122, $"Khối lượng = A·7850 = {s.MassPerMeter:0.00} kg/m", 12);
        }
    }
}
