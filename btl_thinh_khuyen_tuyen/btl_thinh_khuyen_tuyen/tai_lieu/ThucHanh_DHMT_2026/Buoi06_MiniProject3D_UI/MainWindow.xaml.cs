// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Lab06_MiniProject3D_UI.Models;
using Lab06_MiniProject3D_UI.ViewModels;
using Lab06_MiniProject3D_UI.Views;

namespace Lab06_MiniProject3D_UI
{
    /// <summary>
    /// Code-behind chỉ làm việc thuần "hiển thị": vẽ viewport tạm thời, chạy hoạt ảnh, mở cửa sổ phụ.
    /// Dữ liệu và lệnh nằm trong MainViewModel (DataContext).
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm = new();

        // Lưới trục mẫu (mm) – cùng dữ liệu với Buổi 5; MiniProject3D sẽ đọc từ mô hình
        private static readonly double[] SpansX = { 6000, 6000, 6000 };
        private static readonly double[] SpansY = { 6000, 6000 };
        private double _scale = 1, _ox, _oy;          // ma trận nhìn: x_s = ox + s·x ; y_s = oy − s·y

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _vm;
            _vm.ToastRequested += ShowToast;
            _vm.PropertyChanged += ViewModel_PropertyChanged;
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.IsPropertyPanelOpen))
                AnimatePropertyPanel(_vm.IsPropertyPanelOpen);
        }

        // =================================================================
        // HOẠT ẢNH 1 – Ẩn/hiện bảng thuộc tính: DoubleAnimation + easing
        // =================================================================
        private void AnimatePropertyPanel(bool open)
        {
            var anim = new DoubleAnimation
            {
                To = open ? 296 : 0,                                   // From bỏ trống = đi từ giá trị hiện tại
                Duration = TimeSpan.FromMilliseconds(250),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            RightPanel.BeginAnimation(WidthProperty, anim);
        }

        // =================================================================
        // HOẠT ẢNH 2 – Thông báo nổi (toast): keyframe
        //   Opacity : 0 → 1 (0,2 s) → giữ 1 (1,8 s) → 0 (2,2 s)
        //   Y       : 20 → 0 trong 0,2 s, ease-out (trượt lên)
        // =================================================================
        private void ShowToast(string message)
        {
            ToastText.Text = message;

            var fade = new DoubleAnimationUsingKeyFrames();
            var k = fade.KeyFrames;
            k.Add(new LinearDoubleKeyFrame(0, At(0)));
            k.Add(new LinearDoubleKeyFrame(1, At(0.2)));
            k.Add(new LinearDoubleKeyFrame(1, At(1.8)));
            k.Add(new LinearDoubleKeyFrame(0, At(2.2)));

            var slide = new DoubleAnimationUsingKeyFrames();
            slide.KeyFrames.Add(new DiscreteDoubleKeyFrame(20, At(0)));
            slide.KeyFrames.Add(new EasingDoubleKeyFrame(0, At(0.2), new CubicEase { EasingMode = EasingMode.EaseOut }));

            // Gọi lại khi toast cũ chưa tắt: BeginAnimation thay thế hoạt ảnh cũ (HandoffBehavior.SnapshotAndReplace)
            Toast.BeginAnimation(OpacityProperty, fade);
            ToastShift.BeginAnimation(TranslateTransform.YProperty, slide);
        }

        /// <summary>Thời điểm của khóa tính bằng giây.</summary>
        private static KeyTime At(double seconds) => KeyTime.FromTimeSpan(TimeSpan.FromSeconds(seconds));

        // =================================================================
        // Cây mô hình → ViewModel (TreeView.SelectedItem chỉ đọc nên không bind hai chiều được)
        // =================================================================
        private void ModelTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
            => _vm.SelectedElement = e.NewValue as StructuralItem;

        // =================================================================
        // Viewport tạm thời: lưới trục 2D (ôn Buổi 3 – 5)
        // =================================================================
        private void Viewport_SizeChanged(object sender, SizeChangedEventArgs e) => DrawPlan();

        private void DrawPlan()
        {
            var c = ViewportCanvas;
            c.Children.Clear();
            double w = c.ActualWidth, h = c.ActualHeight;
            if (w < 100 || h < 100) return;

            double[] xs = Cumulative(SpansX), ys = Cumulative(SpansY);
            double tx = xs[^1], ty = ys[^1];
            const double margin = 72;                                  // chừa chỗ cho ký hiệu trục
            _scale = Math.Min((w - 2 * margin) / tx, (h - 2 * margin) / ty);
            _ox = (w - tx * _scale) / 2;
            _oy = (h + ty * _scale) / 2;

            var axisPen = (Brush)FindResource("Brush.Axis");
            const double ext = 1200;                                   // trục kéo dài ra ngoài lưới (mm)
            for (int i = 0; i < xs.Length; i++)
            {
                AddLine(ToScreen(xs[i], -ext), ToScreen(xs[i], ty + ext), axisPen, dashed: true);
                AddBubble(ToScreen(xs[i], ty + ext), 0, -14, (i + 1).ToString(), axisPen);
            }
            for (int j = 0; j < ys.Length; j++)
            {
                AddLine(ToScreen(-ext, ys[j]), ToScreen(tx + ext, ys[j]), axisPen, dashed: true);
                AddBubble(ToScreen(-ext, ys[j]), -14, 0, ((char)('A' + j)).ToString(), axisPen);
            }

            // Cột 400 × 400 tại mọi giao điểm
            double a = 400 * _scale;
            foreach (double x in xs)
                foreach (double y in ys)
                {
                    Point p = ToScreen(x, y);
                    var r = new Rectangle { Width = a, Height = a, Fill = Brushes.DimGray };
                    Canvas.SetLeft(r, p.X - a / 2);
                    Canvas.SetTop(r, p.Y - a / 2);
                    c.Children.Add(r);
                }
        }

        private static double[] Cumulative(double[] spans)
        {
            var r = new double[spans.Length + 1];
            for (int i = 0; i < spans.Length; i++) r[i + 1] = r[i] + spans[i];
            return r;
        }

        private Point ToScreen(double x, double y) => new(_ox + x * _scale, _oy - y * _scale);

        private void AddLine(Point p, Point q, Brush brush, bool dashed)
        {
            var line = new Line { X1 = p.X, Y1 = p.Y, X2 = q.X, Y2 = q.Y, Stroke = brush, StrokeThickness = 1 };
            if (dashed) line.StrokeDashArray = new DoubleCollection { 12, 3, 2, 3 };
            ViewportCanvas.Children.Add(line);
        }

        private void AddBubble(Point end, double dx, double dy, string name, Brush brush)
        {
            const double d = 24;
            var cx = end.X + dx; var cy = end.Y + dy;
            var e = new Ellipse { Width = d, Height = d, Stroke = brush, StrokeThickness = 1.2, Fill = Brushes.White };
            Canvas.SetLeft(e, cx - d / 2); Canvas.SetTop(e, cy - d / 2);
            var t = new TextBlock { Text = name, Width = d, TextAlignment = TextAlignment.Center, Foreground = brush };
            Canvas.SetLeft(t, cx - d / 2); Canvas.SetTop(t, cy - 9);
            ViewportCanvas.Children.Add(e);
            ViewportCanvas.Children.Add(t);
        }

        // Tọa độ con trỏ → thanh trạng thái (ma trận nhìn nghịch đảo)
        private void Viewport_MouseMove(object sender, MouseEventArgs e)
        {
            Point p = e.GetPosition(ViewportCanvas);
            double x = (p.X - _ox) / _scale, y = (_oy - p.Y) / _scale;
            if (_vm.SnapEnabled)
            {
                x = Math.Round(x / 100) * 100;
                y = Math.Round(y / 100) * 100;
            }
            _vm.CursorText = $"x = {x,7:0} mm   y = {y,7:0} mm";
        }

        private void Viewport_MouseLeave(object sender, MouseEventArgs e) => _vm.CursorText = "x = –    y = –";

        // =================================================================
        // Menu
        // =================================================================
        private void OpenLayoutLab_Click(object sender, RoutedEventArgs e)
            => new LayoutLabWindow { Owner = this }.Show();

        private void OpenPalette_Click(object sender, RoutedEventArgs e)
            => new PaletteWindow { Owner = this }.Show();

        private void OpenEasingLab_Click(object sender, RoutedEventArgs e)
            => new EasingLabWindow { Owner = this }.Show();

        private void OpenContrast_Click(object sender, RoutedEventArgs e)
            => new ContrastWindow { Owner = this }.Show();

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
    }
}
