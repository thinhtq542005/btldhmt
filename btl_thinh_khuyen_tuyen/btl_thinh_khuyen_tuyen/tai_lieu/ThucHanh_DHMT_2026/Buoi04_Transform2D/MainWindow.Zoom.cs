// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : MainWindow.Zoom.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;   // tránh nhầm với System.IO.Path

namespace Lab04_Transform2D
{
    /// <summary>
    /// Tab 4 – Zoom/pan bằng MatrixTransform (dạng "Interactive2DChart").
    /// Biểu đồ mômen dầm đơn giản L = 10 m, q = 8 kN/m: M(x) = q·x·(L − x)/2, Mmax = qL²/8 = 100 kNm.
    /// Hình học khai báo theo đơn vị thực: x (m), y = −k·M (vẽ về phía thớ căng, k = 0,05 m/kNm).
    ///
    /// Hai cách gắn ma trận nhìn _view:
    ///   • Path.RenderTransform   – biến đổi CẢ nét vẽ → zoom vào nét dày lên.
    ///   • Geometry.Transform     – chỉ biến đổi hình học, nét vẽ sau đó → độ dày nét không đổi.
    /// </summary>
    public partial class MainWindow
    {
        private const double BeamL = 10, LoadQ = 8, DiagramK = 0.05;
        private Matrix _view = Matrix.Identity;   // thế giới (m) → màn hình (DIP), quy ước vector hàng của WPF
        private double _baseScale = 1;
        private bool _zoomInitialized;
        private Point? _zoomPanLast;

        private static double MomentAt(double x) => LoadQ * x * (BeamL - x) / 2;

        private void Canvas4_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!_zoomInitialized) { ResetZoom(); _zoomInitialized = true; }
            else RedrawZoom();
        }

        private void BtnZoomReset_Click(object sender, RoutedEventArgs e) => ResetZoom();

        private void ZoomMode_Click(object sender, RoutedEventArgs e) => RedrawZoom();

        /// <summary>Đặt _view sao cho vùng x ∈ [−1; 11], y ∈ [−6; 1,5] vừa khung nhìn, lật trục y.</summary>
        private void ResetZoom()
        {
            double w = Canvas4.ActualWidth, h = Canvas4.ActualHeight;
            if (w <= 0 || h <= 0) return;
            double xMin = -1, xMax = 11, yMin = -6, yMax = 1.5;
            double s = Math.Min(w / (xMax - xMin), h / (yMax - yMin));
            _baseScale = s;
            // xs = s·x + ox ;  ys = −s·y + oy   →  Matrix(M11 = s, M12 = 0, M21 = 0, M22 = −s, OffsetX = ox, OffsetY = oy)
            _view = new Matrix(s, 0, 0, -s, w / 2 - s * (xMin + xMax) / 2, h / 2 + s * (yMin + yMax) / 2);
            RedrawZoom();
        }

        private void Canvas4_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            Point p = e.GetPosition(Canvas4);
            double k = e.Delta > 0 ? 1.2 : 1 / 1.2;
            _view.ScaleAt(k, k, p.X, p.Y);     // tỷ lệ k quanh điểm màn hình p: T(p)·S(k)·T(−p)
            RedrawZoom();
        }

        private void Canvas4_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton is MouseButton.Right or MouseButton.Middle)
            {
                _zoomPanLast = e.GetPosition(Canvas4);
                Canvas4.CaptureMouse();
            }
        }

        private void Canvas4_MouseMove(object sender, MouseEventArgs e)
        {
            Point p = e.GetPosition(Canvas4);
            if (_zoomPanLast is Point last)
            {
                _view.Translate(p.X - last.X, p.Y - last.Y);   // kết hợp thêm phép tịnh tiến (làm sau)
                _zoomPanLast = p;
                RedrawZoom();
            }

            // Đổi tọa độ chuột về tọa độ thực bằng ma trận NGHỊCH ĐẢO
            Matrix inv = _view;
            if (!inv.HasInverse) return;
            inv.Invert();
            Point w = inv.Transform(p);
            string m = w.X >= 0 && w.X <= BeamL ? $"M(x) = {MomentAt(w.X):0.0} kNm" : "ngoài dầm";
            TxtZoomCursor.Text = $"x = {w.X:0.00} m\n{m}";
        }

        private void Canvas4_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (_zoomPanLast is null) return;
            _zoomPanLast = null;
            Canvas4.ReleaseMouseCapture();
        }

        private void RedrawZoom()
        {
            Canvas4.Children.Clear();
            if (Canvas4.ActualWidth <= 0) return;

            // --- Hình học theo đơn vị thực ---
            var diagram = new StreamGeometry();
            using (var ctx = diagram.Open())
            {
                ctx.BeginFigure(new Point(0, 0), true, true);
                for (int i = 0; i <= 50; i++)
                {
                    double x = BeamL * i / 50;
                    ctx.LineTo(new Point(x, -DiagramK * MomentAt(x)), true, false);
                }
                ctx.LineTo(new Point(BeamL, 0), true, false);
            }
            var beam = new LineGeometry(new Point(0, 0), new Point(BeamL, 0));
            var supports = Geometry.Parse("M 0,0 L -0.3,-0.45 L 0.3,-0.45 Z M 10,0 L 9.7,-0.45 L 10.3,-0.45 Z");
            var group = new GeometryGroup();
            group.Children.Add(diagram);
            group.Children.Add(beam);
            group.Children.Add(supports);

            bool renderMode = RdoRenderZoom.IsChecked == true;
            var path = new Path
            {
                Data = group,
                Fill = new SolidColorBrush(Color.FromArgb(0x60, 0x90, 0xCA, 0xF9)),
                Stroke = new SolidColorBrush(Color.FromRgb(0x00, 0x33, 0x66)),
                StrokeLineJoin = PenLineJoin.Round
            };
            if (renderMode)
            {
                path.RenderTransform = new MatrixTransform(_view);   // biến đổi cả nét
                path.StrokeThickness = 2 / _baseScale;               // ban đầu ≈ 2 DIP, zoom vào sẽ dày lên
            }
            else
            {
                group.Transform = new MatrixTransform(_view);        // chỉ biến đổi hình học
                path.StrokeThickness = 2;                            // luôn 2 DIP
            }
            Canvas4.Children.Add(path);

            // --- Nhãn: tính vị trí màn hình bằng _view.Transform, chữ không bị phóng ---
            AddZoomLabel(new Point(BeamL / 2, -DiagramK * MomentAt(BeamL / 2)), $"Mmax = {MomentAt(BeamL / 2):0} kNm", 0, 6);
            AddZoomLabel(new Point(0, 0), "A", -18, -26);
            AddZoomLabel(new Point(BeamL, 0), "B", 6, -26);
            AddZoomLabel(new Point(BeamL / 2, 0), $"q = {LoadQ:0} kN/m, L = {BeamL:0} m", -70, -28);

            double zoom = Math.Sqrt(Math.Abs(_view.M11 * _view.M22 - _view.M12 * _view.M21)) / _baseScale;
            var sb = new StringBuilder();
            sb.AppendLine($"M11 = {_view.M11,10:0.###}");
            sb.AppendLine($"M12 = {_view.M12,10:0.###}");
            sb.AppendLine($"M21 = {_view.M21,10:0.###}");
            sb.AppendLine($"M22 = {_view.M22,10:0.###}");
            sb.AppendLine($"OffsetX = {_view.OffsetX,8:0.#}");
            sb.AppendLine($"OffsetY = {_view.OffsetY,8:0.#}");
            sb.AppendLine();
            sb.AppendLine($"Mức zoom    : {zoom:0.00} ×");
            sb.AppendLine($"Nét trên màn: {(renderMode ? 2 * zoom : 2):0.0} DIP");
            sb.AppendLine();
            sb.AppendLine("xs = M11·x + M21·y + OffsetX");
            sb.AppendLine("ys = M12·x + M22·y + OffsetY");
            TxtZoomLog.Text = sb.ToString();
        }

        private void AddZoomLabel(Point world, string text, double dx, double dy)
        {
            Point s = _view.Transform(world);
            var tb = new TextBlock { Text = text, FontSize = 14, Foreground = Brushes.Black, IsHitTestVisible = false };
            Canvas.SetLeft(tb, s.X + dx);
            Canvas.SetTop(tb, s.Y + dy);
            Canvas4.Children.Add(tb);
        }
    }
}
