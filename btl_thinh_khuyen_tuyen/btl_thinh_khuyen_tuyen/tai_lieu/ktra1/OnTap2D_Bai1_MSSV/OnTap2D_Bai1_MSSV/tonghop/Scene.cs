using System.Windows.Media;

namespace tonghop
{
    /// <summary>Bút vẽ và cỡ chữ dùng chung cho cả 3 bản vẽ (đơn vị DIP màn hình).</summary>
    internal static class DraftStyle
    {
        public static readonly Pen Outline = Painter.MakePen(Colors.Black, 2.0);
        public static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.8);
        public static readonly Pen Dashed = Painter.MakePen(Color.FromRgb(0x45, 0x45, 0x45), 0.9,
                                                              new DashStyle(new double[] { 6, 4 }, 0));
        public static readonly Pen Dim = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);
        public static readonly Pen Stirrup = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.6);
        public static readonly Pen ColTie = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.3);
        public static readonly Pen Ring = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 1.6);
        public static readonly Pen Rebar = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 1.8);
        public static readonly Pen RebarThin = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9);
        public static readonly Pen RebarBold = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 2.2);
        public static readonly Pen Tube = Painter.MakePen(Color.FromRgb(0x15, 0x65, 0xC0), 2.0);
        public static readonly Pen TubeThin = Painter.MakePen(Color.FromRgb(0x15, 0x65, 0xC0), 1.0);
        public static readonly Pen Axis = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9,
                                                            new DashStyle(new double[] { 14, 4, 2, 4 }, 0));
        public static readonly Pen AxisBubble = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 1.2);

        public static readonly Brush Bar = Brushes.Black;
        public static readonly Brush RebarBrush = new SolidColorBrush(Color.FromRgb(0xB7, 0x1C, 0x1C));
        public static readonly Brush LeanFill = new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xDD));
        public static readonly Brush DimTextBrush = new SolidColorBrush(Color.FromRgb(0x1A, 0x3D, 0x7C));

        public const double TextSize = 12, TitleSize = 15, BubbleRadius = 12;

        static DraftStyle()
        {
            RebarBrush.Freeze();
            LeanFill.Freeze();
            DimTextBrush.Freeze();
        }
    }
}
