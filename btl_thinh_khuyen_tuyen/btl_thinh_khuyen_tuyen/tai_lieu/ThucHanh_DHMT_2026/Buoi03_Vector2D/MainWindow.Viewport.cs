// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : MainWindow.Viewport.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab03_Vector2D
{
    /// <summary>
    /// Tab 1 – Window–Viewport: vẽ mặt bằng lưới trục theo tọa độ thực (mm).
    /// Mỗi lần zoom/pan, toàn bộ hình được TÍNH LẠI tọa độ màn hình bằng ViewportMapper,
    /// nhờ đó độ dày nét (px) và cỡ chữ không đổi – đúng yêu cầu của bản vẽ kỹ thuật.
    /// </summary>
    public partial class MainWindow
    {
        // Lưới trục: trục 1–4 theo phương X, trục A–C theo phương Y (mm)
        private static readonly double[] GridX = { 0, 6000, 12000, 18000 };
        private static readonly string[] GridXNames = { "1", "2", "3", "4" };
        private static readonly double[] GridY = { 0, 4500, 9000 };
        private static readonly string[] GridYNames = { "A", "B", "C" };

        private const double ColumnSize = 400;     // cột 400 × 400 mm
        private const double BeamWidth = 220;      // dầm rộng 220 mm
        private const double AxisExtension = 1500; // trục kéo dài ra ngoài lưới (mm)
        private const double BubbleRadius = 14;    // bán kính ký hiệu trục (DIP, không đổi khi zoom)

        private readonly ViewportMapper _map = new();
        private bool _mapInitialized;
        private Point? _panLast;                   // vị trí chuột trước đó khi đang pan

        private static readonly Brush AxisBrush = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28));
        private static readonly Brush ConcreteBrush = new SolidColorBrush(Color.FromRgb(0xBD, 0xBD, 0xBD));
        private static readonly Brush BeamBrush = new SolidColorBrush(Color.FromRgb(0xE8, 0xEE, 0xF6));
        private static readonly Brush NavyBrush = new SolidColorBrush(Color.FromRgb(0x00, 0x33, 0x66));

        // -----------------------------------------------------------------
        // Sự kiện
        // -----------------------------------------------------------------

        private void PlanCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!_mapInitialized) { ZoomExtents(); _mapInitialized = true; }
            else RedrawPlan();
        }

        private void BtnZoomExtents_Click(object sender, RoutedEventArgs e) => ZoomExtents();

        private void PlanCanvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            Point p = e.GetPosition(PlanCanvas);
            double k = e.Delta > 0 ? 1.2 : 1 / 1.2;    // mỗi nấc lăn phóng to / thu nhỏ 20 %
            _map.ZoomAt(p.X, p.Y, k);
            RedrawPlan();
        }

        private void PlanCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton is MouseButton.Right or MouseButton.Middle)
            {
                _panLast = e.GetPosition(PlanCanvas);
                PlanCanvas.CaptureMouse();
                Mouse.OverrideCursor = Cursors.SizeAll;
            }
        }

        private void PlanCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            Point p = e.GetPosition(PlanCanvas);
            var (xw, yw) = _map.ScreenToWorld(p.X, p.Y);
            TxtCursor.Text = $"Màn hình : ({p.X,7:0.0}; {p.Y,7:0.0}) DIP\nThế giới : ({xw,7:0}; {yw,7:0}) mm";

            if (_panLast is Point last)
            {
                _map.Pan(p.X - last.X, p.Y - last.Y);
                _panLast = p;
                RedrawPlan();
            }
        }

        private void PlanCanvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (_panLast is null) return;
            _panLast = null;
            PlanCanvas.ReleaseMouseCapture();
            Mouse.OverrideCursor = null;
        }

        // -----------------------------------------------------------------
        // Vẽ
        // -----------------------------------------------------------------

        /// <summary>Đưa toàn bộ lưới trục (kể cả ký hiệu trục) vào khung nhìn.</summary>
        private void ZoomExtents()
        {
            double m = AxisExtension + 1500;   // chừa chỗ cho ký hiệu trục
            _map.FitWindow(GridX[0] - m, GridY[0] - m, GridX[^1] + m, GridY[^1] + m,
                           PlanCanvas.ActualWidth, PlanCanvas.ActualHeight, margin: 10);
            RedrawPlan();
        }

        private void RedrawPlan()
        {
            PlanCanvas.Children.Clear();
            if (PlanCanvas.ActualWidth <= 0 || PlanCanvas.ActualHeight <= 0) return;

            double x0 = GridX[0], x1 = GridX[^1], y0 = GridY[0], y1 = GridY[^1];

            // 1. Dầm (vẽ trước để cột che lên)
            foreach (double y in GridY)
                AddRectWorld(x0, y - BeamWidth / 2, x1, y + BeamWidth / 2, BeamBrush, NavyBrush, 1);
            foreach (double x in GridX)
                AddRectWorld(x - BeamWidth / 2, y0, x + BeamWidth / 2, y1, BeamBrush, NavyBrush, 1);

            // 2. Trục định vị: nét chấm gạch, kéo dài ra ngoài lưới
            for (int i = 0; i < GridX.Length; i++)
            {
                AddLineWorld(GridX[i], y0 - AxisExtension, GridX[i], y1 + AxisExtension, AxisBrush, 1, dashDot: true);
                var (xs, ys) = _map.WorldToScreen(GridX[i], y1 + AxisExtension);
                AddBubble(xs, ys - BubbleRadius, GridXNames[i]);
            }
            for (int j = 0; j < GridY.Length; j++)
            {
                AddLineWorld(x0 - AxisExtension, GridY[j], x1 + AxisExtension, GridY[j], AxisBrush, 1, dashDot: true);
                var (xs, ys) = _map.WorldToScreen(x0 - AxisExtension, GridY[j]);
                AddBubble(xs - BubbleRadius, ys, GridYNames[j]);
            }

            // 3. Kích thước giữa các trục (chữ cỡ cố định 12 DIP)
            for (int i = 0; i + 1 < GridX.Length; i++)
            {
                var (xs, ys) = _map.WorldToScreen((GridX[i] + GridX[i + 1]) / 2, y1 + AxisExtension / 2);
                AddLabel(xs, ys, (GridX[i + 1] - GridX[i]).ToString("0"), 12, Brushes.Black);
            }
            for (int j = 0; j + 1 < GridY.Length; j++)
            {
                var (xs, ys) = _map.WorldToScreen(x0 - AxisExtension / 2, (GridY[j] + GridY[j + 1]) / 2);
                AddLabel(xs, ys, (GridY[j + 1] - GridY[j]).ToString("0"), 12, Brushes.Black);
            }

            // 4. Cột tại giao điểm trục
            foreach (double x in GridX)
                foreach (double y in GridY)
                    AddRectWorld(x - ColumnSize / 2, y - ColumnSize / 2, x + ColumnSize / 2, y + ColumnSize / 2,
                                 ConcreteBrush, Brushes.Black, 1.5);

            UpdateViewportInfo();
        }

        /// <summary>Hình chữ nhật cho bằng tọa độ thế giới (xmin, ymin) – (xmax, ymax).</summary>
        private void AddRectWorld(double xMin, double yMin, double xMax, double yMax,
                                  Brush fill, Brush stroke, double thickness)
        {
            var (xs0, ys0) = _map.WorldToScreen(xMin, yMax);   // góc trên-trái trên màn hình
            var (xs1, ys1) = _map.WorldToScreen(xMax, yMin);   // góc dưới-phải trên màn hình
            var r = new Rectangle
            {
                Width = Math.Max(0, xs1 - xs0),
                Height = Math.Max(0, ys1 - ys0),
                Fill = fill,
                Stroke = stroke,
                StrokeThickness = thickness
            };
            Canvas.SetLeft(r, xs0);
            Canvas.SetTop(r, ys0);
            PlanCanvas.Children.Add(r);
        }

        private void AddLineWorld(double xw0, double yw0, double xw1, double yw1,
                                  Brush stroke, double thickness, bool dashDot = false)
        {
            var (xs0, ys0) = _map.WorldToScreen(xw0, yw0);
            var (xs1, ys1) = _map.WorldToScreen(xw1, yw1);
            var line = new Line
            {
                X1 = xs0, Y1 = ys0, X2 = xs1, Y2 = ys1,
                Stroke = stroke,
                StrokeThickness = thickness
            };
            if (dashDot) line.StrokeDashArray = new DoubleCollection { 12, 4, 2, 4 };  // chấm gạch
            PlanCanvas.Children.Add(line);
        }

        /// <summary>Ký hiệu trục: vòng tròn bán kính cố định (DIP) và tên trục ở tâm (xs, ys).</summary>
        private void AddBubble(double xs, double ys, string name)
        {
            var c = new Ellipse
            {
                Width = 2 * BubbleRadius,
                Height = 2 * BubbleRadius,
                Fill = Brushes.White,
                Stroke = AxisBrush,
                StrokeThickness = 1.5
            };
            Canvas.SetLeft(c, xs - BubbleRadius);
            Canvas.SetTop(c, ys - BubbleRadius);
            PlanCanvas.Children.Add(c);
            AddLabel(xs, ys, name, 14, AxisBrush, bold: true);
        }

        /// <summary>Chữ căn giữa tại (xs, ys).</summary>
        private void AddLabel(double xs, double ys, string text, double size, Brush brush, bool bold = false)
        {
            var tb = new TextBlock
            {
                Text = text,
                FontSize = size,
                Foreground = brush,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                IsHitTestVisible = false
            };
            tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(tb, xs - tb.DesiredSize.Width / 2);
            Canvas.SetTop(tb, ys - tb.DesiredSize.Height / 2);
            PlanCanvas.Children.Add(tb);
        }

        private void UpdateViewportInfo()
        {
            double vw = PlanCanvas.ActualWidth, vh = PlanCanvas.ActualHeight;
            var (wx0, wy0, wx1, wy1) = _map.VisibleWindow(vw, vh);
            var sb = new StringBuilder();
            sb.AppendLine($"Viewport : {vw:0} × {vh:0} DIP");
            sb.AppendLine($"Scale s  : {_map.Scale:0.00000} DIP/mm");
            sb.AppendLine($"OffsetX  : {_map.OffsetX:0.0} DIP");
            sb.AppendLine($"OffsetY  : {_map.OffsetY:0.0} DIP");
            sb.AppendLine("Window (mm):");
            sb.AppendLine($"  x: {wx0:0} … {wx1:0}");
            sb.AppendLine($"  y: {wy0:0} … {wy1:0}");
            sb.AppendLine($"Tỷ lệ ≈ 1 : {_map.DrawingScaleDenominator:0}");
            sb.AppendLine("  (màn hình 96 DPI, 100 %)");
            sb.AppendLine();
            sb.AppendLine("xs = OffsetX + s·xw");
            sb.AppendLine("ys = OffsetY − s·yw");
            TxtViewportInfo.Text = sb.ToString();
        }
    }
}
