using System.Windows;
using System.Windows.Media;

namespace KT1_LuoiTruc_0313068
{
    /// <summary>Bút vẽ và cỡ chữ dùng chung (đơn vị DIP màn hình).</summary>
    internal static class DraftStyle
    {
        public static readonly Pen Outline = Painter.MakePen(Colors.Black, 2.0);
        public static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.8);
        public static readonly Pen Dim = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);
        public static readonly Pen Axis = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9,
                                                            new DashStyle(new double[] { 14, 4, 2, 4 }, 0));   // chấm gạch
        public static readonly Pen AxisBubble = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 1.2);
        public static readonly Pen SelectRing = Painter.MakePen(Color.FromRgb(0xE6, 0x51, 0x00), 2.0);
        public static readonly Brush SelectFill = new SolidColorBrush(Color.FromRgb(0xFF, 0xB7, 0x4D));
        public static readonly Pen DeleteRing = Painter.MakePen(Color.FromRgb(0xD3, 0x2F, 0x2F), 2.0);
        public const double TextSize = 12, TitleSize = 15, BubbleRadius = 12;
    }

    /// <summary>
    /// Mặt bằng lưới trục: trục nét chấm gạch kéo dài, ký hiệu trục cỡ cố định 12 DIP,
    /// chuỗi kích thước + kích thước tổng hai phương, các cột đã chọn và giao điểm đang hover.
    /// </summary>
    public sealed class GridScene : IDrawingScene
    {
        private readonly GridSystem _g;
        private const double Ext = 2000;   // trục kéo dài ra ngoài lưới (mm)

        public ColumnSet Columns { get; } = new();
        public double ColumnSize { get; set; } = 400;
        public (int I, int J)? Hover { get; set; }

        public GridScene(GridSystem g, double columnSize = 400)
        {
            _g = g;
            ColumnSize = columnSize;
        }

        public Rect WorldBounds => new(-Ext - 1500, -Ext - 1400,
                                       _g.TotalX + 2 * Ext + 1700, _g.TotalY + 2 * Ext + 2900);

        public void Draw(Painter p)
        {
            double x0 = 0, x1 = _g.TotalX, y0 = 0, y1 = _g.TotalY;

            // 1. Cột tại giao điểm trục (vẽ trước, trục đè lên)
            double h = ColumnSize / 2;
            foreach (var (i, j) in Columns.Items)
            {
                double x = _g.CoordsX[i], y = _g.CoordsY[j];
                p.Polygon(new P2[] { new(x - h, y - h), new(x + h, y - h), new(x + h, y + h), new(x - h, y + h) },
                          Hatch.ConcreteColumn, DraftStyle.Outline);
            }

            // 2. Trục định vị nét chấm gạch + ký hiệu trục (vòng tròn cỡ cố định)
            for (int i = 0; i < _g.CoordsX.Count; i++)
            {
                double x = _g.CoordsX[i];
                p.Line(new P2(x, y0 - Ext), new P2(x, y1 + Ext), DraftStyle.Axis);
                Point top = p.ToScreen(new P2(x, y1 + Ext));
                p.AxisBubble(new Point(top.X, top.Y - DraftStyle.BubbleRadius), _g.NameX(i),
                             DraftStyle.BubbleRadius, DraftStyle.AxisBubble, 13);
            }
            for (int j = 0; j < _g.CoordsY.Count; j++)
            {
                double y = _g.CoordsY[j];
                p.Line(new P2(x0 - Ext, y), new P2(x1 + Ext, y), DraftStyle.Axis);
                Point left = p.ToScreen(new P2(x0 - Ext, y));
                p.AxisBubble(new Point(left.X - DraftStyle.BubbleRadius, left.Y), _g.NameY(j),
                             DraftStyle.BubbleRadius, DraftStyle.AxisBubble, 13);
            }

            // 3. Chuỗi kích thước giữa các trục và kích thước tổng (phía trên và bên trái)
            for (int i = 0; i + 1 < _g.CoordsX.Count; i++)
                p.Dimension(new DimensionSpec(new P2(_g.CoordsX[i], y1), new P2(_g.CoordsX[i + 1], y1), 0.4 * Ext),
                            DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(x0, y1), new P2(x1, y1), 0.75 * Ext), DraftStyle.Dim, DraftStyle.TextSize);
            for (int j = 0; j + 1 < _g.CoordsY.Count; j++)
                p.Dimension(new DimensionSpec(new P2(x0, _g.CoordsY[j]), new P2(x0, _g.CoordsY[j + 1]), 0.4 * Ext),
                            DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(x0, y0), new P2(x0, y1), 0.75 * Ext), DraftStyle.Dim, DraftStyle.TextSize);

            // 4. Đánh dấu giao điểm gần con trỏ nhất (vòng tròn nhỏ, bán kính cố định DIP)
            if (Hover is (int hi, int hj))
            {
                Point s = p.ToScreen(new P2(_g.CoordsX[hi], _g.CoordsY[hj]));
                bool has = Columns.Contains((hi, hj));
                p.ScreenCircle(s, 11, has ? Brushes.White : DraftStyle.SelectFill, DraftStyle.SelectRing);
                p.ScreenCircle(s, 3, has ? DraftStyle.DeleteRing.Brush : Brushes.Black, null);
            }

            // 5. Tên bản vẽ + danh sách cột
            var names = Columns.Names(_g);
            string list = names.Count == 0 ? "Chưa có cột nào – rê chuột tới giao điểm trục rồi nhấp trái để vẽ cột"
                                           : $"{names.Count} cột: " + string.Join(", ", names);
            p.Text(new P2(x1 / 2, y0 - Ext), "MẶT BẰNG LƯỚI TRỤC", DraftStyle.TitleSize, 0, -1, 0, 14, bold: true);
            p.Text(new P2(x1 / 2, y0 - Ext), list, DraftStyle.TextSize, 0, -1, 0, 34);
        }
    }
}
