// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 01 (Buổi 1) – Làm quen WPF 2D (Shapes, Canvas)
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab01_WpfShapes
{
    /// <summary>
    /// Lab 01 – Vẽ lưới trục công trình (structural grid) trên Canvas của WPF.
    /// Kiến thức sử dụng: Shape (Line, Ellipse, Rectangle), Canvas.Left/Top,
    /// chuyển đổi tọa độ thế giới (m, trục y hướng lên) sang tọa độ màn hình
    /// (pixel, gốc ở góc trên-trái, trục y hướng xuống).
    /// </summary>
    public partial class MainWindow : Window
    {
        // ---- Tham số chuyển đổi tọa độ thế giới (m) -> màn hình (px) ----
        private double _scale = 40;     // số pixel ứng với 1 m
        private double _originX = 80;   // tọa độ pixel của gốc thế giới (0,0) theo phương ngang
        private double _originY = 600;  // tọa độ pixel của gốc thế giới (0,0) theo phương đứng

        // ---- Hằng số trình bày ----
        private const double PaddingPx = 70;      // lề an toàn quanh hình vẽ (px)
        private const double AxisExtension = 1.2; // trục kéo dài ra ngoài lưới (m)
        private const double BubbleRadius = 14;   // bán kính vòng tròn ghi tên trục (px)
        private const double ColumnSize = 0.4;    // kích thước tiết diện cột (m)
        private const double DimOffset = 0.6;     // khoảng cách đường kích thước tới lưới (m)

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e) => Redraw();

        private void GridCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => Redraw();

        /// <summary>Đọc dữ liệu, tính tỷ lệ và vẽ lại toàn bộ lưới trục.</summary>
        private void Redraw()
        {
            if (GridCanvas.ActualWidth < 2 * PaddingPx + 50 || GridCanvas.ActualHeight < 2 * PaddingPx + 50)
                return; // Canvas chưa hiển thị (tab chưa được chọn)

            if (!TryParseSpans(TxtSpanX.Text, out double[] spanX) ||
                !TryParseSpans(TxtSpanY.Text, out double[] spanY))
            {
                TxtStatus.Text = "Dữ liệu nhịp không hợp lệ. Ví dụ: 6 6 7.2";
                return;
            }

            double[] xs = Accumulate(spanX); // tọa độ các trục 1, 2, 3, ...
            double[] ys = Accumulate(spanY); // tọa độ các trục A, B, C, ...

            FitToCanvas(xs[^1], ys[^1]);

            GridCanvas.Children.Clear();
            DrawAxes(xs, ys);
            DrawColumns(xs, ys);
            DrawDimensions(xs, ys);

            TxtStatus.Text = $"Tỷ lệ: 1 m = {_scale:F1} px   |   Số cột: {xs.Length * ys.Length}";
        }

        // =====================================================================
        // 1. CHUYỂN ĐỔI TỌA ĐỘ
        // =====================================================================

        /// <summary>
        /// Chuyển điểm (x, y) theo mét trong hệ thế giới sang điểm pixel trên Canvas.
        /// Trục y màn hình hướng xuống nên phải đổi dấu: ys = originY - y * scale.
        /// </summary>
        private Point ToScreen(double x, double y)
            => new Point(_originX + x * _scale, _originY - y * _scale);

        /// <summary>Tính tỷ lệ sao cho toàn bộ lưới nằm gọn và cân giữa Canvas.</summary>
        private void FitToCanvas(double totalX, double totalY)
        {
            double w = GridCanvas.ActualWidth;
            double h = GridCanvas.ActualHeight;
            double worldW = totalX + 2 * AxisExtension;
            double worldH = totalY + 2 * AxisExtension;

            _scale = Math.Min((w - 2 * PaddingPx) / worldW, (h - 2 * PaddingPx) / worldH);
            _originX = (w - totalX * _scale) / 2;
            _originY = (h + totalY * _scale) / 2;
        }

        // =====================================================================
        // 2. VẼ CÁC THÀNH PHẦN
        // =====================================================================

        private void DrawAxes(double[] xs, double[] ys)
        {
            double totalX = xs[^1], totalY = ys[^1];
            var axisBrush = Brushes.Red;
            var dash = new DoubleCollection { 12, 4, 2, 4 }; // nét chấm gạch (center line)

            // Trục đứng: đánh số 1, 2, 3, ...
            for (int i = 0; i < xs.Length; i++)
            {
                Point bottom = ToScreen(xs[i], -AxisExtension);
                Point top = ToScreen(xs[i], totalY + AxisExtension);
                AddLine(bottom, top, axisBrush, 1.2, dash);
                var c = new Point(top.X, top.Y - BubbleRadius); // tâm vòng tròn tên trục
                AddBubble(c, (i + 1).ToString());
            }

            // Trục ngang: đánh chữ A, B, C, ...
            for (int j = 0; j < ys.Length; j++)
            {
                Point left = ToScreen(-AxisExtension, ys[j]);
                Point right = ToScreen(totalX + AxisExtension, ys[j]);
                AddLine(left, right, axisBrush, 1.2, dash);
                AddBubble(new Point(left.X - BubbleRadius, left.Y), ((char)('A' + j)).ToString());
            }
        }

        private void DrawColumns(double[] xs, double[] ys)
        {
            double sizePx = ColumnSize * _scale;
            foreach (double x in xs)
            {
                foreach (double y in ys)
                {
                    Point c = ToScreen(x, y);
                    var col = new Rectangle
                    {
                        Width = sizePx,
                        Height = sizePx,
                        Fill = Brushes.DimGray,
                        Stroke = Brushes.Black,
                        StrokeThickness = 1
                    };
                    Canvas.SetLeft(col, c.X - sizePx / 2);
                    Canvas.SetTop(col, c.Y - sizePx / 2);
                    GridCanvas.Children.Add(col);
                }
            }
        }

        private void DrawDimensions(double[] xs, double[] ys)
        {
            double totalX = xs[^1];

            // Kích thước theo phương X (đặt phía dưới lưới)
            for (int i = 0; i < xs.Length - 1; i++)
            {
                Point a = ToScreen(xs[i], -DimOffset);
                Point b = ToScreen(xs[i + 1], -DimOffset);
                AddLine(a, b, Brushes.Blue, 1, null);
                AddTick(a); AddTick(b);
                AddLabel(new Point((a.X + b.X) / 2, a.Y - 10), ToMillimetre(xs[i + 1] - xs[i]), 0);
            }

            // Kích thước theo phương Y (đặt phía phải lưới, chữ xoay -90°)
            for (int j = 0; j < ys.Length - 1; j++)
            {
                Point a = ToScreen(totalX + DimOffset, ys[j]);
                Point b = ToScreen(totalX + DimOffset, ys[j + 1]);
                AddLine(a, b, Brushes.Blue, 1, null);
                AddTick(a); AddTick(b);
                AddLabel(new Point(a.X - 10, (a.Y + b.Y) / 2), ToMillimetre(ys[j + 1] - ys[j]), -90);
            }
        }

        // =====================================================================
        // 3. HÀM TIỆN ÍCH TẠO SHAPE
        // =====================================================================

        private void AddLine(Point a, Point b, Brush brush, double thickness, DoubleCollection? dash)
        {
            var line = new Line
            {
                X1 = a.X, Y1 = a.Y,
                X2 = b.X, Y2 = b.Y,
                Stroke = brush,
                StrokeThickness = thickness
            };
            if (dash != null) line.StrokeDashArray = dash;
            GridCanvas.Children.Add(line);
        }

        /// <summary>Vòng tròn ghi tên trục: Grid chứa Ellipse và TextBlock căn giữa.</summary>
        private void AddBubble(Point center, string text)
        {
            var bubble = new Grid { Width = 2 * BubbleRadius, Height = 2 * BubbleRadius };
            bubble.Children.Add(new Ellipse { Stroke = Brushes.Black, StrokeThickness = 1.5, Fill = Brushes.White });
            bubble.Children.Add(new TextBlock
            {
                Text = text,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            });
            Canvas.SetLeft(bubble, center.X - BubbleRadius);
            Canvas.SetTop(bubble, center.Y - BubbleRadius);
            GridCanvas.Children.Add(bubble);
        }

        /// <summary>Vạch đánh dấu đầu đường kích thước (nghiêng 45°).</summary>
        private void AddTick(Point p)
        {
            const double t = 5;
            AddLine(new Point(p.X - t, p.Y + t), new Point(p.X + t, p.Y - t), Brushes.Blue, 1.5, null);
        }

        /// <summary>Chữ đặt tâm tại điểm p, có thể xoay một góc (độ).</summary>
        private void AddLabel(Point p, string text, double angleDeg)
        {
            var tb = new TextBlock { Text = text, Foreground = Brushes.Blue, FontSize = 13 };
            tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Size s = tb.DesiredSize;
            tb.RenderTransformOrigin = new Point(0.5, 0.5);
            tb.RenderTransform = new RotateTransform(angleDeg);
            Canvas.SetLeft(tb, p.X - s.Width / 2);
            Canvas.SetTop(tb, p.Y - s.Height / 2);
            GridCanvas.Children.Add(tb);
        }

        // =====================================================================
        // 4. XỬ LÝ DỮ LIỆU
        // =====================================================================

        /// <summary>"6 6 7,2" -> [6, 6, 7.2]. Chấp nhận dấu phẩy hoặc dấu chấm thập phân.</summary>
        private static bool TryParseSpans(string text, out double[] spans)
        {
            spans = Array.Empty<double>();
            string[] parts = text.Split(new[] { ' ', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return false;

            var values = new double[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                string s = parts[i].Replace(',', '.');
                if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]) || values[i] <= 0)
                    return false;
            }
            spans = values;
            return true;
        }

        /// <summary>Cộng dồn nhịp để có tọa độ trục: [6, 6, 7.2] -> [0, 6, 12, 19.2].</summary>
        private static double[] Accumulate(double[] spans)
        {
            var coords = new double[spans.Length + 1];
            for (int i = 0; i < spans.Length; i++)
                coords[i + 1] = coords[i] + spans[i];
            return coords;
        }

        private static string ToMillimetre(double metres)
            => Math.Round(metres * 1000).ToString(CultureInfo.InvariantCulture);
    }
}
