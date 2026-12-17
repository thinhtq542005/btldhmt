// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : Views/EasingLabWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Lab06_MiniProject3D_UI.Views
{
    /// <summary>
    /// Vẽ đồ thị e(t) của các hàm easing có sẵn trong WPF và chạy thử trên một quả bóng.
    /// Mọi hàm easing của WPF định nghĩa phần "EaseIn" f(t); hai chế độ còn lại suy ra:
    ///   EaseOut  : e(t) = 1 − f(1 − t)
    ///   EaseInOut: e(t) = f(2t)/2 (t &lt; 0,5) ;  1 − f(2 − 2t)/2 (t ≥ 0,5)
    /// </summary>
    public partial class EasingLabWindow : Window
    {
        private static readonly (string Name, Func<EasingFunctionBase?> Make, string Formula)[] Items =
        {
            ("Linear (không easing)", () => null,                                "e(t) = t"),
            ("QuadraticEase",         () => new QuadraticEase(),                 "f(t) = t²"),
            ("CubicEase",             () => new CubicEase(),                     "f(t) = t³"),
            ("QuinticEase",           () => new QuinticEase(),                   "f(t) = t⁵"),
            ("SineEase",              () => new SineEase(),                      "f(t) = 1 − sin(π(1 − t)/2)"),
            ("CircleEase",            () => new CircleEase(),                    "f(t) = 1 − √(1 − t²)"),
            ("ExponentialEase k = 6", () => new ExponentialEase { Exponent = 6 }, "f(t) = (e^(k·t) − 1)/(e^k − 1)"),
            ("BackEase a = 1",        () => new BackEase { Amplitude = 1 },      "f(t) = t³ − a·t·sin(πt)\n(vượt quá rồi quay về)"),
            ("ElasticEase",           () => new ElasticEase { Oscillations = 3, Springiness = 4 }, "dao động tắt dần (lò xo)"),
            ("BounceEase",            () => new BounceEase { Bounces = 3, Bounciness = 2 },        "nảy như quả bóng rơi")
        };

        private bool _ready;

        public EasingLabWindow()
        {
            InitializeComponent();
            foreach (var it in Items) EasingList.Items.Add(it.Name);
            EasingList.SelectedIndex = 2;          // CubicEase
            _ready = true;
            Refresh();
        }

        /// <summary>Tạo hàm easing đang chọn với chế độ đang chọn (null = tuyến tính).</summary>
        private EasingFunctionBase? CurrentEasing()
        {
            int i = Math.Max(0, EasingList.SelectedIndex);
            EasingFunctionBase? f = Items[i].Make();
            if (f != null) f.EasingMode = (EasingMode)Math.Max(0, ModeBox.SelectedIndex);
            return f;
        }

        private void Settings_Changed(object sender, SelectionChangedEventArgs e) => Refresh();

        private void Duration_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (DurationText != null) DurationText.Text = e.NewValue.ToString("0");
        }

        private void Plot_SizeChanged(object sender, SizeChangedEventArgs e) => Refresh();

        private void Refresh()
        {
            if (!_ready) return;
            int i = Math.Max(0, EasingList.SelectedIndex);
            FormulaText.Text = Items[i].Formula + "\n\nEaseOut  : 1 − f(1 − t)\nEaseInOut: ghép hai nửa";
            DrawPlot(CurrentEasing());
        }

        // -----------------------------------------------------------------
        // Đồ thị: t ∈ [0; 1] trên trục ngang, e(t) ∈ [−0,3; 1,3] trên trục đứng
        // -----------------------------------------------------------------
        private void DrawPlot(IEasingFunction? f)
        {
            var c = PlotCanvas;
            c.Children.Clear();
            double w = c.ActualWidth, h = c.ActualHeight;
            if (w < 50 || h < 50) return;
            const double m = 40, yMin = -0.3, yMax = 1.3;
            Point Map(double t, double v) => new(m + t * (w - 2 * m), h - m - (v - yMin) / (yMax - yMin) * (h - 2 * m));

            var gray = new SolidColorBrush(Color.FromRgb(0xBD, 0xBD, 0xBD));
            foreach (double v in new[] { 0.0, 1.0 })
                c.Children.Add(MakeLine(Map(0, v), Map(1, v), gray, 1));
            c.Children.Add(MakeLine(Map(0, yMin), Map(0, yMax), gray, 1));
            c.Children.Add(MakeLine(Map(1, yMin), Map(1, yMax), gray, 1));
            AddLabel("0", Map(0, 0), -24, -10);
            AddLabel("1", Map(0, 1), -24, -10);
            AddLabel("t = 1", Map(1, yMin), -18, 4);

            var linear = new Polyline { Stroke = gray, StrokeThickness = 1.5, StrokeDashArray = new DoubleCollection { 4, 3 } };
            var curve = new Polyline { Stroke = (Brush)FindResource("Brush.Primary"), StrokeThickness = 3 };
            const int n = 200;
            for (int k = 0; k <= n; k++)
            {
                double t = (double)k / n;
                linear.Points.Add(Map(t, t));
                curve.Points.Add(Map(t, f?.Ease(t) ?? t));         // IEasingFunction.Ease(t) đã tính theo EasingMode
            }
            c.Children.Add(linear);
            c.Children.Add(curve);
        }

        private static Line MakeLine(Point p, Point q, Brush b, double th)
            => new() { X1 = p.X, Y1 = p.Y, X2 = q.X, Y2 = q.Y, Stroke = b, StrokeThickness = th };

        private void AddLabel(string s, Point p, double dx, double dy)
        {
            var t = new TextBlock { Text = s, Foreground = (Brush)FindResource("Brush.TextMuted") };
            Canvas.SetLeft(t, p.X + dx);
            Canvas.SetTop(t, p.Y + dy);
            PlotCanvas.Children.Add(t);
        }

        // -----------------------------------------------------------------
        // Chạy: hai quả bóng cùng thời lượng, chỉ khác hàm easing
        // -----------------------------------------------------------------
        private void Play_Click(object sender, RoutedEventArgs e)
        {
            double from = 12, to = TrackCanvas.ActualWidth - BallEased.Width - 12;
            var duration = TimeSpan.FromMilliseconds(DurationSlider.Value);

            BallLinear.BeginAnimation(Canvas.LeftProperty, new DoubleAnimation(from, to, duration));
            BallEased.BeginAnimation(Canvas.LeftProperty,
                new DoubleAnimation(from, to, duration) { EasingFunction = CurrentEasing() });
        }
    }
}
