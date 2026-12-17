using System.Windows;
using System.Windows.Media;

namespace KT2_DamBTCT_0313068
{
    /// <summary>
    /// Ký hiệu vật liệu (hatch) bằng DrawingBrush lặp ô (TileMode.Tile).
    /// ViewportUnits = Absolute: mật độ nét gạch tính bằng DIP → KHÔNG đổi khi zoom.
    /// </summary>
    public static class Hatch
    {
        /// <summary>Bê tông: nét gạch chéo 45° thưa kèm chấm (mô phỏng cốt liệu).</summary>
        public static Brush Concrete { get; } = CreateConcrete();

        /// <summary>Thép: nét gạch chéo 45° dày (kiểu ANSI31).</summary>
        public static Brush Steel { get; } = CreateSteel();

        private static Brush CreateConcrete()
        {
            const double t = 14;
            var pen = new Pen(new SolidColorBrush(Color.FromRgb(0x80, 0x80, 0x80)), 0.8);
            var dot = new SolidColorBrush(Color.FromRgb(0x90, 0x90, 0x90));
            var group = new DrawingGroup();
            using (DrawingContext dc = group.Open())
            {
                dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(0xF2, 0xF2, 0xF2)), null, new Rect(0, 0, t, t));
                dc.DrawLine(pen, new Point(0, t), new Point(t, 0));
                dc.DrawEllipse(dot, null, new Point(3.5, 3.5), 0.9, 0.9);
                dc.DrawEllipse(dot, null, new Point(10, 9.5), 0.7, 0.7);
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
