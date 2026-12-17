// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : MainWindow.Bezier.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Path = System.Windows.Shapes.Path;   // tránh nhầm với System.IO.Path

namespace Lab03_Vector2D
{
    /// <summary>
    /// Tab 3 – Bézier Editor: kéo điểm điều khiển, hiển thị các bước de Casteljau tại tham số t,
    /// so sánh đường tự tính (Polyline) với BezierSegment / QuadraticBezierSegment của WPF,
    /// và chia đôi đường cong tại t.
    /// Tọa độ điểm điều khiển là tọa độ màn hình của BezierCanvas (DIP, y hướng xuống).
    /// </summary>
    public partial class MainWindow
    {
        private readonly List<P2> _ctrl = new();
        private int _dragIndex = -1;
        private readonly DispatcherTimer _animTimer = new() { Interval = TimeSpan.FromMilliseconds(30) };

        private const double HandleRadius = 8;

        // Chế độ "Ví dụ trên slide": điểm (x; y) của bài tính tay được vẽ tại
        // (ExampleOriginX + ExampleUnit·x; ExampleOriginY − ExampleUnit·y) DIP – chính là một phép ánh xạ window–viewport.
        private bool _exampleMode;
        private double ExampleOriginX => 0.5 * BezierCanvas.ActualWidth - 4 * ExampleUnit;
        private double ExampleOriginY => 0.5 * BezierCanvas.ActualHeight + 2 * ExampleUnit;
        private double ExampleUnit => Math.Max(20, Math.Min(BezierCanvas.ActualWidth / 10, BezierCanvas.ActualHeight / 6));

        // Màu cho các mức trung gian của de Casteljau
        private static readonly Brush[] LevelBrushes =
        {
            new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32)),   // mức 1: xanh lá
            new SolidColorBrush(Color.FromRgb(0x8E, 0x24, 0xAA)),   // mức 2: tím
            new SolidColorBrush(Color.FromRgb(0xE0, 0x7A, 0x1F)),   // mức 3: cam
        };
        private static readonly Brush CurveBrush = new SolidColorBrush(Color.FromRgb(0x15, 0x65, 0xC0));
        private static readonly Brush CurveBrush2 = new SolidColorBrush(Color.FromRgb(0xE0, 0x7A, 0x1F));

        private void InitBezier()
        {
            _animTimer.Tick += AnimTimer_Tick;
            ResetControlPoints();
        }

        /// <summary>Điểm điều khiển mặc định (bậc 2 hoặc 3) theo kích thước vùng vẽ hiện tại.</summary>
        private void ResetControlPoints()
        {
            _exampleMode = false;
            double w = BezierCanvas.ActualWidth > 0 ? BezierCanvas.ActualWidth : 860;
            double h = BezierCanvas.ActualHeight > 0 ? BezierCanvas.ActualHeight : 640;
            _ctrl.Clear();
            if (CboDegree.SelectedIndex == 0)
            {
                _ctrl.Add(new P2(0.12 * w, 0.80 * h));
                _ctrl.Add(new P2(0.50 * w, 0.15 * h));
                _ctrl.Add(new P2(0.88 * w, 0.80 * h));
            }
            else
            {
                _ctrl.Add(new P2(0.10 * w, 0.80 * h));
                _ctrl.Add(new P2(0.25 * w, 0.15 * h));
                _ctrl.Add(new P2(0.75 * w, 0.15 * h));
                _ctrl.Add(new P2(0.90 * w, 0.80 * h));
            }
            RedrawBezier();
        }

        // -----------------------------------------------------------------
        // Sự kiện điều khiển
        // -----------------------------------------------------------------

        private void CboDegree_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            ResetControlPoints();
        }

        private void BezierOption_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!IsLoaded) return;
            RedrawBezier();
        }

        private void BezierOption_Click(object sender, RoutedEventArgs e) => RedrawBezier();

        private void BtnResetBezier_Click(object sender, RoutedEventArgs e) => ResetControlPoints();

        /// <summary>Đặt 4 điểm điều khiển đúng ví dụ tính tay trên slide (bậc 3) để đối chiếu kết quả.</summary>
        private void BtnSlideExample_Click(object sender, RoutedEventArgs e)
        {
            if (CboDegree.SelectedIndex != 1) CboDegree.SelectedIndex = 1;   // gọi ResetControlPoints()
            _ctrl.Clear();
            foreach (var (x, y) in new[] { (0.0, 0.0), (2.0, 4.0), (6.0, 4.0), (8.0, 0.0) })
                _ctrl.Add(new P2(ExampleOriginX + ExampleUnit * x, ExampleOriginY - ExampleUnit * y));
            _exampleMode = true;
            RedrawBezier();
        }

        /// <summary>Đổi điểm màn hình về đơn vị của ví dụ trên slide (y hướng lên).</summary>
        private P2 ToExampleUnits(P2 q) => new((q.X - ExampleOriginX) / ExampleUnit, (ExampleOriginY - q.Y) / ExampleUnit);

        private void BtnAnimate_Click(object sender, RoutedEventArgs e)
        {
            SldT.Value = 0;
            _animTimer.Start();
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            double t = SldT.Value + 0.01;
            if (t >= 1) { t = 1; _animTimer.Stop(); }
            SldT.Value = t;          // ValueChanged → RedrawBezier()
        }

        private void BezierCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!IsLoaded) return;
            if (e.PreviousSize.Width == 0) ResetControlPoints();   // lần đầu tab được hiển thị
            else if (_exampleMode) BtnSlideExample_Click(this, new RoutedEventArgs());
            else RedrawBezier();
        }

        // -----------------------------------------------------------------
        // Kéo điểm điều khiển
        // -----------------------------------------------------------------

        private void BezierCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(BezierCanvas);
            _dragIndex = -1;
            double best = 2 * HandleRadius;              // bán kính bắt điểm
            for (int i = 0; i < _ctrl.Count; i++)
            {
                double d = (_ctrl[i] - new P2(p.X, p.Y)).Length;
                if (d <= best) { best = d; _dragIndex = i; }
            }
            if (_dragIndex >= 0) BezierCanvas.CaptureMouse();
        }

        private void BezierCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_dragIndex < 0) return;
            Point p = e.GetPosition(BezierCanvas);
            double x = Math.Clamp(p.X, 0, BezierCanvas.ActualWidth);
            double y = Math.Clamp(p.Y, 0, BezierCanvas.ActualHeight);
            _ctrl[_dragIndex] = new P2(x, y);
            _exampleMode = false;   // đã kéo điểm → không còn là ví dụ trên slide
            RedrawBezier();
        }

        private void BezierCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _dragIndex = -1;
            BezierCanvas.ReleaseMouseCapture();
        }

        // -----------------------------------------------------------------
        // Vẽ
        // -----------------------------------------------------------------

        private void RedrawBezier()
        {
            if (_ctrl.Count < 2) return;
            double t = SldT.Value;
            int segments = (int)SldSegments.Value;
            TxtT.Text = $"Tham số t = {t:0.00}";
            TxtSegments.Text = $"Số đoạn xấp xỉ: {segments}";

            BezierCanvas.Children.Clear();

            // 1. Đa giác điều khiển (control polygon): nét đứt xám
            AddPolyline(_ctrl, Brushes.Gray, 1.5, dashed: true);

            // 2. Đường cong tự tính bằng de Casteljau, xấp xỉ bằng Polyline
            if (ChkSubdivide.IsChecked == true)
            {
                var (left, right) = BezierMath.Subdivide(_ctrl, t);
                AddPolyline(BezierMath.Sample(left, segments), CurveBrush, 4);
                AddPolyline(BezierMath.Sample(right, segments), CurveBrush2, 4);
                // Đa giác điều khiển của hai nửa
                AddPolyline(left, CurveBrush, 1, dashed: true);
                AddPolyline(right, CurveBrush2, 1, dashed: true);
                foreach (var q in left) AddDot(q, 4, CurveBrush);
                foreach (var q in right) AddDot(q, 4, CurveBrush2);
            }
            else
            {
                var pts = BezierMath.Sample(_ctrl, segments);
                AddPolyline(pts, CurveBrush, 4);
                if (segments <= 16) foreach (var q in pts) AddDot(q, 3, CurveBrush);  // thấy rõ các đỉnh xấp xỉ
            }

            // 3. Đường cong do WPF vẽ (BezierSegment / QuadraticBezierSegment): nét đỏ mảnh
            if (ChkWpfBezier.IsChecked == true) AddWpfBezier();

            // 4. Các bước de Casteljau tại t
            var levels = BezierMath.DeCasteljau(_ctrl, t);
            if (ChkConstruction.IsChecked == true)
            {
                for (int r = 1; r < levels.Count - 1; r++)
                {
                    Brush b = LevelBrushes[(r - 1) % LevelBrushes.Length];
                    AddPolyline(levels[r], b, 2);
                    foreach (var q in levels[r]) AddDot(q, 5, b);
                }
            }
            P2 bt = levels[^1][0];
            AddDot(bt, 8, Brushes.Black);
            AddText(bt.X + 10, bt.Y - 26, "B(t)", Brushes.Black, true);

            // 5. Điểm điều khiển có thể kéo
            for (int i = 0; i < _ctrl.Count; i++)
            {
                var handle = new Ellipse
                {
                    Width = 2 * HandleRadius, Height = 2 * HandleRadius,
                    Fill = Brushes.White,
                    Stroke = new SolidColorBrush(Color.FromRgb(0x00, 0x33, 0x66)),
                    StrokeThickness = 2.5,
                    Cursor = Cursors.Hand
                };
                Canvas.SetLeft(handle, _ctrl[i].X - HandleRadius);
                Canvas.SetTop(handle, _ctrl[i].Y - HandleRadius);
                BezierCanvas.Children.Add(handle);
                AddText(_ctrl[i].X + 10, _ctrl[i].Y + 6, $"P{i}", Brushes.Black, true);
            }

            WriteBezierLog(levels, t);
        }

        /// <summary>Đường cong vẽ bởi WPF từ cùng các điểm điều khiển – dùng để đối chiếu.</summary>
        private void AddWpfBezier()
        {
            var figure = new PathFigure { StartPoint = new Point(_ctrl[0].X, _ctrl[0].Y) };
            if (_ctrl.Count == 3)
                figure.Segments.Add(new QuadraticBezierSegment(
                    new Point(_ctrl[1].X, _ctrl[1].Y), new Point(_ctrl[2].X, _ctrl[2].Y), true));
            else
                figure.Segments.Add(new BezierSegment(
                    new Point(_ctrl[1].X, _ctrl[1].Y), new Point(_ctrl[2].X, _ctrl[2].Y),
                    new Point(_ctrl[3].X, _ctrl[3].Y), true));

            var geometry = new PathGeometry();
            geometry.Figures.Add(figure);
            BezierCanvas.Children.Add(new Path
            {
                Data = geometry,
                Stroke = Brushes.Red,
                StrokeThickness = 1.5
            });
        }

        private void WriteBezierLog(List<P2[]> levels, double t)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"t = {t:0.000}");
            sb.AppendLine(_exampleMode ? "Đơn vị: theo ví dụ trên slide (y hướng lên)"
                                       : "Đơn vị: DIP của vùng vẽ (y hướng xuống)");
            for (int r = 0; r < levels.Count; r++)
            {
                sb.Append(r == 0 ? "Điểm ĐK : " : $"Mức {r}   : ");
                var pts = _exampleMode ? levels[r].Select(q => ToExampleUnits(q)) : levels[r];
                sb.AppendLine(string.Join(" ", pts.Select(q => q.ToString())));
            }
            P2 bern = BezierMath.EvaluateBernstein(_ctrl, t);
            double err = (bern - levels[^1][0]).Length;
            sb.AppendLine();
            sb.AppendLine($"Bernstein: {(_exampleMode ? ToExampleUnits(bern) : bern)}");
            sb.AppendLine($"Sai lệch so với de Casteljau: {err:0.0e+0}");
            TxtBezierLog.Text = sb.ToString();
        }

        // -----------------------------------------------------------------
        // Tiện ích vẽ
        // -----------------------------------------------------------------

        private void AddPolyline(IEnumerable<P2> pts, Brush stroke, double thickness, bool dashed = false)
        {
            var pl = new Polyline
            {
                Stroke = stroke,
                StrokeThickness = thickness,
                StrokeLineJoin = PenLineJoin.Round,
                IsHitTestVisible = false
            };
            foreach (var q in pts) pl.Points.Add(new Point(q.X, q.Y));
            if (dashed) pl.StrokeDashArray = new DoubleCollection { 4, 3 };
            BezierCanvas.Children.Add(pl);
        }

        private void AddDot(P2 c, double r, Brush fill)
        {
            var e = new Ellipse { Width = 2 * r, Height = 2 * r, Fill = fill, IsHitTestVisible = false };
            Canvas.SetLeft(e, c.X - r);
            Canvas.SetTop(e, c.Y - r);
            BezierCanvas.Children.Add(e);
        }

        private void AddText(double x, double y, string text, Brush brush, bool bold)
        {
            var tb = new TextBlock
            {
                Text = text,
                Foreground = brush,
                FontSize = 16,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                IsHitTestVisible = false
            };
            Canvas.SetLeft(tb, x);
            Canvas.SetTop(tb, y);
            BezierCanvas.Children.Add(tb);
        }
    }
}
