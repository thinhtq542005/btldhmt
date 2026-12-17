// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : MainWindow.Colors.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Lab03_Vector2D
{
    /// <summary>
    /// Tab 4 – Màu sắc và Brush.
    ///   • Thanh trượt RGB + A và HSV đồng bộ hai chiều qua ColorMath.RgbToHsv / HsvToRgb.
    ///   • So sánh màu WPF tự trộn (Fill có alpha) với màu tính bằng công thức "over".
    ///   • Các loại Brush: SolidColor, LinearGradient, RadialGradient, Image (tự sinh texture gạch), Visual.
    /// </summary>
    public partial class MainWindow
    {
        private bool _syncingColor;   // chặn vòng lặp sự kiện khi đồng bộ RGB ↔ HSV

        private static readonly (byte R, byte G, byte B)[] Backgrounds =
        {
            (255, 255, 255),   // trắng
            (189, 189, 189),   // xám bê tông
            (0, 0, 0)          // đen
        };

        private void InitColors()
        {
            RectImage.Fill = CreateBrickBrush();
            UpdateColorPreview();
        }

        private void Rgb_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!IsLoaded || _syncingColor) return;
            var (h, s, v) = ColorMath.RgbToHsv((byte)SldR.Value, (byte)SldG.Value, (byte)SldB.Value);
            _syncingColor = true;
            SldH.Value = Math.Round(h);
            SldS.Value = Math.Round(s * 100);
            SldV.Value = Math.Round(v * 100);
            _syncingColor = false;
            UpdateColorPreview();
        }

        private void Hsv_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!IsLoaded || _syncingColor) return;
            var (r, g, b) = ColorMath.HsvToRgb(SldH.Value, SldS.Value / 100, SldV.Value / 100);
            _syncingColor = true;
            SldR.Value = r;
            SldG.Value = g;
            SldB.Value = b;
            _syncingColor = false;
            UpdateColorPreview();
        }

        private void CboBackground_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            UpdateColorPreview();
        }

        private void UpdateColorPreview()
        {
            byte r = (byte)SldR.Value, g = (byte)SldG.Value, b = (byte)SldB.Value, a = (byte)SldA.Value;
            double alpha = a / 255.0;
            var bg = Backgrounds[Math.Max(0, CboBackground.SelectedIndex)];

            Color opaque = Color.FromRgb(r, g, b);
            Color withAlpha = Color.FromArgb(a, r, g, b);
            Color bgColor = Color.FromRgb(bg.R, bg.G, bg.B);

            // (a) Để WPF trộn: vẽ hình có alpha lên nền
            BlendBackground.Fill = new SolidColorBrush(bgColor);
            BlendOverlay.Fill = new SolidColorBrush(withAlpha);

            // (b) Tự tính theo công thức over rồi vẽ màu đục
            var (rr, gg, bb) = ColorMath.BlendOver(r, g, b, alpha, bg.R, bg.G, bg.B);
            BlendBackground2.Fill = new SolidColorBrush(bgColor);
            BlendComputed.Fill = new SolidColorBrush(Color.FromRgb(rr, gg, bb));

            // Các Brush dùng màu hiện tại
            RectSolid.Fill = new SolidColorBrush(withAlpha);
            LinearStop0.Color = opaque;
            RadialStop1.Color = opaque;
            VisualSourceText.Foreground = new SolidColorBrush(opaque);

            var (h, s, v) = ColorMath.RgbToHsv(r, g, b);
            var sb = new StringBuilder();
            sb.AppendLine($"Hex WPF  : #{a:X2}{r:X2}{g:X2}{b:X2}  (#AARRGGBB)");
            sb.AppendLine($"RGB      : ({r}, {g}, {b})");
            sb.AppendLine($"HSV      : ({h:0.0}°, {s * 100:0.0} %, {v * 100:0.0} %)");
            sb.AppendLine($"Alpha α  : {a}/255 = {alpha:0.000}");
            sb.AppendLine($"Nền Cb   : ({bg.R}, {bg.G}, {bg.B})");
            sb.AppendLine("C = α·Cf + (1 − α)·Cb:");
            sb.AppendLine($"  R = {alpha:0.000}·{r} + {1 - alpha:0.000}·{bg.R} = {rr}");
            sb.AppendLine($"  G = {alpha:0.000}·{g} + {1 - alpha:0.000}·{bg.G} = {gg}");
            sb.AppendLine($"  B = {alpha:0.000}·{b} + {1 - alpha:0.000}·{bg.B} = {bb}");
            TxtColorLog.Text = sb.ToString();
        }

        /// <summary>
        /// Sinh texture gạch xây 60 × 30 DIP bằng DrawingVisual → RenderTargetBitmap,
        /// rồi dùng làm ImageBrush lặp (TileMode.Tile). Không cần tệp ảnh ngoài.
        /// </summary>
        private static ImageBrush CreateBrickBrush()
        {
            const int w = 60, h = 30;               // một ô lặp: 2 hàng gạch
            var mortar = new SolidColorBrush(Color.FromRgb(0xE0, 0xD6, 0xC8));
            var brick = new SolidColorBrush(Color.FromRgb(0xB5, 0x4A, 0x2C));
            var dv = new DrawingVisual();
            using (DrawingContext dc = dv.RenderOpen())
            {
                dc.DrawRectangle(mortar, null, new Rect(0, 0, w, h));
                // Hàng trên: một viên đầy đủ; hàng dưới: so le nửa viên
                dc.DrawRectangle(brick, null, new Rect(1, 1, w - 2, h / 2 - 2));
                dc.DrawRectangle(brick, null, new Rect(0, h / 2 + 1, w / 2 - 1, h / 2 - 2));
                dc.DrawRectangle(brick, null, new Rect(w / 2 + 1, h / 2 + 1, w / 2 - 1, h / 2 - 2));
            }
            var bmp = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(dv);

            return new ImageBrush(bmp)
            {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, w, h),
                ViewportUnits = BrushMappingMode.Absolute,   // kích thước ô lặp tính bằng DIP
                Stretch = Stretch.None
            };
        }
    }
}
