using System.Windows;
using System.Windows.Media;

namespace KT1_LuoiTruc_0313068
{
    /// <summary>
    /// Ký hiệu vật liệu (hatch) bằng DrawingBrush lặp ô (TileMode.Tile).
    /// ViewportUnits = Absolute: mật độ nét gạch tính bằng DIP → KHÔNG đổi khi zoom.
    /// </summary>
    public static class Hatch
    {
        /// <summary>Bê tông: nét gạch chéo 45° thưa kèm chấm (mô phỏng cốt liệu).</summary>
        public static Brush Concrete { get; } = CreateConcrete(14, 0xF2);

        /// <summary>Bê tông cho cột trên mặt bằng: ô mẫu nhỏ hơn, nền xám đậm hơn để dễ nhìn khi zoom xa.</summary>
        public static Brush ConcreteColumn { get; } = CreateConcrete(7, 0xC8);

        /// <summary>Thép: nét gạch chéo 45° dày (kiểu ANSI31).</summary>
        public static Brush Steel { get; } = CreateSteel();

        private static Brush CreateConcrete(double t, byte bg)
        {
            var pen = new Pen(new SolidColorBrush(Color.FromRgb(0x70, 0x70, 0x70)), 0.8);
            var dot = new SolidColorBrush(Color.FromRgb(0x80, 0x80, 0x80));
            var group = new DrawingGroup();
            using (DrawingContext dc = group.Open())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(bg, bg, bg)), null, new Rect(0, 0, t, t));
                dc.DrawLine(pen, new Point(0, t), new Point(t, 0));
                dc.DrawEllipse(dot, null, new Point(t * 0.25, t * 0.25), 0.8, 0.8);
                dc.DrawEllipse(dot, null, new Point(t * 0.7, t * 0.68), 0.6, 0.6);
            }
            return Freeze(new DrawingBrush(group)
            {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, t, t),
                ViewportUnits = BrushMappingMode.Absolute,
                Viewbox = new Rect(0, 0, t, t),
                ViewboxUnits = BrushMappingMode.Absolute
            });
        }

        private static Brush CreateSteel()
        {
            const double t = 6;
            var pen = new Pen(new SolidColorBrush(Color.FromRgb(0x45, 0x5A, 0x64)), 0.9);
            var group = new DrawingGroup();
            using (DrawingContext dc = group.Open())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xE3, 0xE8, 0xEC)), null, new Rect(0, 0, t, t));
                dc.DrawLine(pen, new Point(0, t), new Point(t, 0));
            }
            return Freeze(new DrawingBrush(group)
            {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, t, t),
                ViewportUnits = BrushMappingMode.Absolute,
                Viewbox = new Rect(0, 0, t, t),
                ViewboxUnits = BrushMappingMode.Absolute
            });
        }

        private static Brush Freeze(Brush b)
        {
            b.Freeze();
            return b;
        }
    }
}
