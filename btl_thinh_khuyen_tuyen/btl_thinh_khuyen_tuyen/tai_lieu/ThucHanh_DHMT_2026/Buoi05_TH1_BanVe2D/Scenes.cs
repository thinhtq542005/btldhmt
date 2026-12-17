// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 05 (Buổi 5) – Thực hành 1 – Vẽ chi tiết bản vẽ xây dựng 2D
//  Tệp       : Scenes.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Lab05_TH1_BanVe2D
{
    /// <summary>Bút vẽ và cỡ chữ dùng chung cho các bản vẽ (đơn vị DIP màn hình).</summary>
    internal static class DraftStyle
    {
        public static readonly Pen Outline = Painter.MakePen(Colors.Black, 2.0);
        public static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.8);
        public static readonly Pen Dim = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);
        public static readonly Pen Stirrup = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.6);
        public static readonly Pen Axis = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9,
                                                            new DashStyle(new double[] { 14, 4, 2, 4 }, 0));   // chấm gạch
        public static readonly Pen AxisBubble = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 1.2);
        public static readonly Brush Bar = Brushes.Black;
        public const double TextSize = 12, TitleSize = 15, BubbleRadius = 12;
    }

    // =========================================================================
    // 1. MẶT BẰNG LƯỚI TRỤC
    // =========================================================================
    public sealed class GridScene : IDrawingScene
    {
        private readonly GridSystem _g;
        private readonly bool _columns;
        private readonly double _colSize;
        private const double Ext = 2000;   // trục kéo dài ra ngoài lưới (mm)

        public GridScene(GridSystem g, bool showColumns, double columnSize)
        {
            _g = g; _columns = showColumns; _colSize = columnSize;
        }

        public Rect WorldBounds => new(-Ext - 1500, -Ext - 1200, _g.TotalX + 2 * Ext + 1700, _g.TotalY + 2 * Ext + 2700);

        public void Draw(Painter p)
        {
            double x0 = 0, x1 = _g.TotalX, y0 = 0, y1 = _g.TotalY;

            // 1. Cột tại giao điểm trục (vẽ trước, trục đè lên)
            if (_columns)
                foreach (double x in _g.CoordsX)
                    foreach (double y in _g.CoordsY)
                    {
                        double h = _colSize / 2;
                        p.Polygon(new P2[] { new(x - h, y - h), new(x + h, y - h), new(x + h, y + h), new(x - h, y + h) },
                                  Hatch.Concrete, DraftStyle.Outline);
                    }

            // 2. Trục định vị nét chấm gạch + ký hiệu trục (vòng tròn cỡ cố định)
            for (int i = 0; i < _g.CoordsX.Count; i++)
            {
                double x = _g.CoordsX[i];
                p.Line(new P2(x, y0 - Ext), new P2(x, y1 + Ext), DraftStyle.Axis);
                Point top = p.ToScreen(new P2(x, y1 + Ext));
                p.AxisBubble(new Point(top.X, top.Y - DraftStyle.BubbleRadius), _g.NameX(i), DraftStyle.BubbleRadius, DraftStyle.AxisBubble, 13);
            }
            for (int j = 0; j < _g.CoordsY.Count; j++)
            {
                double y = _g.CoordsY[j];
                p.Line(new P2(x0 - Ext, y), new P2(x1 + Ext, y), DraftStyle.Axis);
                Point left = p.ToScreen(new P2(x0 - Ext, y));
                p.AxisBubble(new Point(left.X - DraftStyle.BubbleRadius, left.Y), _g.NameY(j), DraftStyle.BubbleRadius, DraftStyle.AxisBubble, 13);
            }

            // 3. Chuỗi kích thước giữa các trục và kích thước tổng (phía trên và bên trái)
            for (int i = 0; i + 1 < _g.CoordsX.Count; i++)
                p.Dimension(new DimensionSpec(new P2(_g.CoordsX[i], y1), new P2(_g.CoordsX[i + 1], y1), 0.4 * Ext), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(x0, y1), new P2(x1, y1), 0.75 * Ext), DraftStyle.Dim, DraftStyle.TextSize);
            for (int j = 0; j + 1 < _g.CoordsY.Count; j++)
                p.Dimension(new DimensionSpec(new P2(x0, _g.CoordsY[j]), new P2(x0, _g.CoordsY[j + 1]), 0.4 * Ext), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(x0, y0), new P2(x0, y1), 0.75 * Ext), DraftStyle.Dim, DraftStyle.TextSize);

            // 4. Tên bản vẽ
            p.Text(new P2(x1 / 2, y0 - Ext), "MẶT BẰNG LƯỚI TRỤC", DraftStyle.TitleSize, 0, -1, 0, 14, bold: true);
        }
    }

    // =========================================================================
    // 2. MẶT CẮT DẦM BÊ TÔNG CỐT THÉP
    // =========================================================================
    public sealed class BeamScene : IDrawingScene
    {
        private readonly BeamSection _s;
        public BeamScene(BeamSection s) => _s = s;

        public Rect WorldBounds
        {
            get
            {
                double m = 0.45 * Math.Max(_s.B, _s.H);
                return new Rect(-m, -m, _s.B + 2.4 * m, _s.H + 1.6 * m);
            }
        }

        public void Draw(Painter p)
        {
            var s = _s;
            double m = 0.45 * Math.Max(s.B, s.H);

            // Thứ tự lớp vẽ: bê tông (hatch) → cốt đai → thép dọc → kích thước → ghi chú
            p.Polygon(s.Outline(), Hatch.Concrete, DraftStyle.Outline);

            var (sx0, sy0, sx1, sy1) = s.StirrupCenterline();
            p.RoundedRect(sx0, sy0, sx1, sy1, 2 * s.StirrupDia, DraftStyle.Stirrup);
            // Móc đai 135° tại góc trên-trái (hai đoạn ngắn xiên vào trong)
            double hook = 6 * s.StirrupDia, k = hook / Math.Sqrt(2);
            p.Line(new P2(sx0 + 2 * s.StirrupDia, sy1), new P2(sx0 + 2 * s.StirrupDia + k, sy1 - k), DraftStyle.Stirrup);
            p.Line(new P2(sx0, sy1 - 2 * s.StirrupDia), new P2(sx0 + k, sy1 - 2 * s.StirrupDia - k), DraftStyle.Stirrup);

            foreach (var c in s.BarCenters(top: true)) p.Circle(c, s.TopDia / 2, DraftStyle.Bar, null);
            foreach (var c in s.BarCenters(top: false)) p.Circle(c, s.BottomDia / 2, DraftStyle.Bar, null);

            // Kích thước b (dưới) và h (trái) – pháp tuyến trái của AB quyết định phía đặt
            p.Dimension(new DimensionSpec(new P2(s.B, 0), new P2(0, 0), 0.35 * m), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(0, 0), new P2(0, s.H), 0.35 * m), DraftStyle.Dim, DraftStyle.TextSize);
            // Kích thước a (mép dưới → tâm thép dưới) bên trái, nằm trong kích thước h
            double a = s.EdgeToCenter(s.BottomDia);
            p.Dimension(new DimensionSpec(new P2(0, 0), new P2(0, a), 0.15 * m), DraftStyle.Dim, DraftStyle.TextSize);

            // Ghi chú bằng đường dẫn
            var top = s.BarCenters(top: true);
            var bot = s.BarCenters(top: false);
            if (top.Count > 0)
                p.Leader(top[^1], 60, -40, 70, $"{s.TopCount}Ø{s.TopDia:0}", DraftStyle.Thin, DraftStyle.TextSize + 1);
            if (bot.Count > 0)
                p.Leader(bot[^1], 60, 40, 70, $"{s.BottomCount}Ø{s.BottomDia:0}", DraftStyle.Thin, DraftStyle.TextSize + 1);
            p.Leader(new P2(sx1, s.H / 2), 50, -10, 90, $"Ø{s.StirrupDia:0} a{s.StirrupSpacing:0}", DraftStyle.Thin, DraftStyle.TextSize + 1);

            p.Text(new P2(s.B / 2, -0.55 * m), $"MẶT CẮT DẦM {s.B:0}×{s.H:0}  (c = {s.Cover:0})", DraftStyle.TitleSize, 0, -1, bold: true);
        }
    }

    // =========================================================================
    // 3. TIẾT DIỆN THÉP HÌNH CHỮ I
    // =========================================================================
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

            p.Polygon(s.Outline(), Hatch.Steel, DraftStyle.Outline);
            // Trục đối xứng (nét chấm gạch)
            p.Line(new P2(-x - 0.15 * m, 0), new P2(x + 0.15 * m, 0), DraftStyle.Axis);
            p.Line(new P2(0, -y - 0.15 * m), new P2(0, y + 0.15 * m), DraftStyle.Axis);

            p.Dimension(new DimensionSpec(new P2(x, -y), new P2(-x, -y), 0.35 * m), DraftStyle.Dim, DraftStyle.TextSize);   // bf
            p.Dimension(new DimensionSpec(new P2(-x, -y), new P2(-x, y), 0.35 * m), DraftStyle.Dim, DraftStyle.TextSize);   // h
            p.Leader(new P2(s.Tw / 2, -y / 2), 70, 30, 60, $"tw = {s.Tw:0.#}", DraftStyle.Thin, DraftStyle.TextSize + 1);
            p.Leader(new P2(x * 0.75, y - s.Tf / 2), 60, -35, 60, $"tf = {s.Tf:0.#}", DraftStyle.Thin, DraftStyle.TextSize + 1);

            p.Text(new P2(0, -y - 0.75 * m), $"I {s.H:0}×{s.Bf:0}×{s.Tw:0.#}×{s.Tf:0.#}", DraftStyle.TitleSize, 0, -1, bold: true);
            p.Text(new P2(0, -y - 0.75 * m), $"A = {s.Area:0} mm²,  Iₓ = {s.Ix / 1e4:0} cm⁴,  {s.MassPerMeter:0.0} kg/m",
                   DraftStyle.TextSize, 0, -1, 0, 22);
        }
    }
}
