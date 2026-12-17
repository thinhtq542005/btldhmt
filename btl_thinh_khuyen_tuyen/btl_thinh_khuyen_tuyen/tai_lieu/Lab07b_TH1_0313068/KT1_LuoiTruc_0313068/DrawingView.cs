using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace KT1_LuoiTruc_0313068
{
    /// <summary>Một bản vẽ có thể hiển thị trên DrawingView.</summary>
    public interface IDrawingScene
    {
        /// <summary>Hộp bao theo tọa độ thực (mm, y hướng lên) – dùng cho Zoom Extents.</summary>
        Rect WorldBounds { get; }

        /// <summary>Vẽ toàn bộ bản vẽ qua Painter.</summary>
        void Draw(Painter p);
    }

    /// <summary>
    /// Vùng vẽ tự vẽ bằng OnRender (không dùng Shape).
    /// Lăn chuột: zoom tại con trỏ; giữ chuột phải hoặc chuột giữa: pan.
    /// Sự kiện ScreenMouseMove / LeftClick cho phép chọn (pick) đối tượng bằng tọa độ màn hình.
    /// </summary>
    public sealed class DrawingView : FrameworkElement
    {
        private Matrix _view = Matrix.Identity;
        private IDrawingScene? _scene;
        private Point? _panLast;
        private bool _needFit = true;

        /// <summary>Báo tọa độ thực (mm) dưới con trỏ.</summary>
        public event Action<Point>? WorldMouseMove;

        /// <summary>Báo tọa độ màn hình (DIP) dưới con trỏ – dùng để chọn theo ngưỡng DIP.</summary>
        public event Action<Point>? ScreenMouseMove;

        /// <summary>Nhấp chuột trái tại vị trí màn hình (DIP).</summary>
        public event Action<Point>? LeftClick;

        /// <summary>Báo khi ma trận nhìn thay đổi (zoom, pan, đổi kích thước).</summary>
        public event Action? ViewChanged;

        public DrawingView()
        {
            ClipToBounds = true;
            Focusable = true;
            SizeChanged += (_, _) => { if (_needFit) ZoomExtents(); else InvalidateVisual(); };
        }

        public IDrawingScene? Scene
        {
            get => _scene;
            set { _scene = value; ZoomExtents(); }
        }

        /// <summary>Hệ số tỷ lệ s (DIP/mm).</summary>
        public double Scale => Math.Sqrt(Math.Abs(_view.M11 * _view.M22 - _view.M12 * _view.M21));

        /// <summary>Tỷ lệ bản vẽ tương đương 1 : N trên màn hình 96 DPI (1 DIP = 25,4/96 mm).</summary>
        public double ScaleDenominator => Scale > 0 ? 1 / (Scale * 25.4 / 96) : 0;

        public Matrix ViewMatrix => _view;

        /// <summary>Yêu cầu vẽ lại (khi đối tượng chọn/hover thay đổi).</summary>
        public void Refresh() => InvalidateVisual();

        /// <summary>Màn hình → thế giới (mm) bằng ma trận nhìn nghịch đảo.</summary>
        public Point ToWorld(Point screen)
        {
            Matrix inv = _view;
            if (!inv.HasInverse) return screen;
            inv.Invert();
            return inv.Transform(screen);
        }

        /// <summary>Thế giới (mm) → màn hình (DIP).</summary>
        public Point ToScreen(P2 world) => _view.Transform(new Point(world.X, world.Y));

        /// <summary>Đưa toàn bộ bản vẽ vào khung nhìn, giữ tỷ lệ, lật trục y.</summary>
        public void ZoomExtents()
        {
            if (_scene is null || ActualWidth <= 0 || ActualHeight <= 0)
            {
                _needFit = true;
                InvalidateVisual();
                return;
            }
            _needFit = false;
            Rect b = _scene.WorldBounds;
            const double margin = 30;
            double s = Math.Min((ActualWidth - 2 * margin) / b.Width, (ActualHeight - 2 * margin) / b.Height);
            double cx = b.X + b.Width / 2, cy = b.Y + b.Height / 2;
            _view = new Matrix(s, 0, 0, -s, ActualWidth / 2 - s * cx, ActualHeight / 2 + s * cy);
            InvalidateVisual();
            ViewChanged?.Invoke();
        }

        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(Brushes.White, null, new Rect(RenderSize));
            if (_scene is null) return;
            var painter = new Painter(dc, _view, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            _scene.Draw(painter);
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            Point p = e.GetPosition(this);
            double k = e.Delta > 0 ? 1.2 : 1 / 1.2;
            _view.ScaleAt(k, k, p.X, p.Y);   // điểm dưới con trỏ đứng yên
            InvalidateVisual();
            ViewChanged?.Invoke();
            e.Handled = true;
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            Focus();
            Point p = e.GetPosition(this);
            if (e.ChangedButton is MouseButton.Right or MouseButton.Middle)
            {
                _panLast = p;
                CaptureMouse();
                Cursor = Cursors.SizeAll;
                e.Handled = true;
            }
            else if (e.ChangedButton == MouseButton.Left)
            {
                LeftClick?.Invoke(p);
                e.Handled = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            Point p = e.GetPosition(this);
            if (_panLast is Point last)
            {
                _view.Translate(p.X - last.X, p.Y - last.Y);
                _panLast = p;
                InvalidateVisual();
                ViewChanged?.Invoke();
            }
            ScreenMouseMove?.Invoke(p);
            WorldMouseMove?.Invoke(ToWorld(p));
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            if (_panLast is null) return;
            _panLast = null;
            ReleaseMouseCapture();
            Cursor = null;
            e.Handled = true;
        }

        /// <summary>Rời khỏi vùng vẽ: xóa đánh dấu hover.</summary>
        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            ScreenMouseMove?.Invoke(new Point(double.NaN, double.NaN));
            InvalidateVisual();
        }

        /// <summary>Chụp vùng vẽ thành ảnh (để nộp bài).</summary>
        public BitmapSource Snapshot(double dpi = 192)
        {
            int w = (int)Math.Ceiling(ActualWidth * dpi / 96), h = (int)Math.Ceiling(ActualHeight * dpi / 96);
            var bmp = new RenderTargetBitmap(Math.Max(1, w), Math.Max(1, h), dpi, dpi, PixelFormats.Pbgra32);
            var dv = new DrawingVisual();
            using (DrawingContext c = dv.RenderOpen())
                c.DrawRectangle(new VisualBrush(this), null, new Rect(0, 0, ActualWidth, ActualHeight));
            bmp.Render(dv);
            return bmp;
        }
    }
}
