// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 02 (Buổi 2) – Raster hóa với WriteableBitmap
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Lab02_Raster
{
    /// <summary>
    /// Lab 02 – Cài đặt và quan sát các thuật toán raster hóa trên "màn hình" 64 × 48 điểm ảnh.
    /// Nhấp chuột lên vùng vẽ để chọn điểm; kết quả và danh sách điểm ảnh hiện ở bảng bên trái.
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int Cols = 64, Rows = 48, CellPx = 12;

        // Màu 0xAARRGGBB
        private const uint Blue = 0xFF1F5FBF;
        private const uint Red = 0xFFD62728;
        private const uint Green = 0xFF2CA02C;
        private const uint Yellow = 0xFFFFD54F;
        private const uint Concrete = 0xFFBDBDBD;
        private const uint Black = 0xFF000000;

        private readonly PixelCanvas _canvas = new(Cols, Rows, CellPx);
        private (int X, int Y)? _firstPoint;   // điểm thứ nhất (đoạn thẳng / tâm đường tròn)

        public MainWindow()
        {
            InitializeComponent();
            ImgCanvas.Source = _canvas.Bitmap;
            _canvas.Present();
            UpdateHint();
        }

        // =====================================================================
        // Tương tác chuột
        // =====================================================================

        private void ImgCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Đổi tọa độ chuột (theo kích thước hiển thị) sang tọa độ pixel của bitmap
            Point p = e.GetPosition(ImgCanvas);
            double bx = p.X * _canvas.Bitmap.PixelWidth / ImgCanvas.ActualWidth;
            double by = p.Y * _canvas.Bitmap.PixelHeight / ImgCanvas.ActualHeight;
            var (x, y) = _canvas.FromBitmapPoint(bx, by);
            if (!_canvas.Contains(x, y)) return;

            int algorithm = CboAlgorithm.SelectedIndex;

            if (algorithm == 3) // Flood fill: chỉ cần một điểm hạt giống (seed)
            {
                int n = RasterAlgorithms.FloodFill4(x, y, Cols, Rows, Yellow,
                                                    _canvas.GetPixel, _canvas.SetPixel);
                TxtLog.Text = $"Flood fill từ ({x},{y}): đã tô {n} điểm ảnh.";
                _canvas.Present();
                return;
            }

            if (_firstPoint is null)
            {
                _firstPoint = (x, y);
                _canvas.SetPixel(x, y, Black);  // đánh dấu điểm đầu
                _canvas.Present();
                TxtLog.Text = $"Điểm thứ nhất: ({x},{y}). Chọn điểm thứ hai...";
                return;
            }

            var (x0, y0) = _firstPoint.Value;
            _firstPoint = null;
            var log = new StringBuilder();
            int count = 0;

            void Plot(int px, int py, uint color)
            {
                _canvas.SetPixel(px, py, color);
                if (count < 40) log.Append($"({px},{py}) ");
                count++;
            }

            switch (algorithm)
            {
                case 0:
                    RasterAlgorithms.LineDDA(x0, y0, x, y, (px, py) => Plot(px, py, Blue));
                    log.Insert(0, $"DDA ({x0},{y0}) → ({x},{y}):\n");
                    break;
                case 1:
                    RasterAlgorithms.LineBresenham(x0, y0, x, y, (px, py) => Plot(px, py, Red));
                    log.Insert(0, $"Bresenham ({x0},{y0}) → ({x},{y}):\n");
                    break;
                case 2:
                    int r = (int)Math.Round(Math.Sqrt((x - x0) * (x - x0) + (y - y0) * (y - y0)));
                    RasterAlgorithms.CircleMidpoint(x0, y0, r, (px, py) => Plot(px, py, Green));
                    log.Insert(0, $"Midpoint circle, tâm ({x0},{y0}), r = {r}:\n");
                    break;
            }
            if (count > 40) log.Append("...");
            log.Append($"\nTổng số lần gọi plot: {count}");
            TxtLog.Text = log.ToString();
            _canvas.Present();
        }

        // =====================================================================
        // Các nút chức năng
        // =====================================================================

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _canvas.Clear(PixelCanvas.White);
            _firstPoint = null;
            _canvas.Present();
            TxtLog.Clear();
        }

        private void ChkGrid_Click(object sender, RoutedEventArgs e)
        {
            _canvas.ShowGrid = ChkGrid.IsChecked == true;
            _canvas.Present();
        }

        private void CboAlgorithm_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _firstPoint = null;
            if (TxtHint != null) UpdateHint(); // sự kiện có thể xảy ra khi giao diện chưa khởi tạo xong
        }

        /// <summary>
        /// Ví dụ ứng dụng: tiết diện cột bê tông cốt thép (BTCT)
        /// – biên bằng Bresenham, cốt thép bằng Midpoint circle, tô vật liệu bằng Flood fill.
        /// </summary>
        private void BtnColumn_Click(object sender, RoutedEventArgs e)
        {
            _canvas.Clear(PixelCanvas.White);
            const int x0 = 10, y0 = 6, x1 = 53, y1 = 41;  // biên tiết diện
            void Edge(int ax, int ay, int bx, int by) =>
                RasterAlgorithms.LineBresenham(ax, ay, bx, by, (px, py) => _canvas.SetPixel(px, py, Black));
            Edge(x0, y0, x1, y0); Edge(x1, y0, x1, y1);
            Edge(x1, y1, x0, y1); Edge(x0, y1, x0, y0);

            // 6 thanh thép dọc: tâm cách mép 6 điểm ảnh, bán kính 3 điểm ảnh
            int[] bx = { x0 + 6, (x0 + x1) / 2, x1 - 6 };
            int[] by = { y0 + 6, y1 - 6 };
            foreach (int cx in bx)
                foreach (int cy in by)
                    RasterAlgorithms.CircleMidpoint(cx, cy, 3, (px, py) => _canvas.SetPixel(px, py, Red));

            // Tô bê tông (từ một điểm bên trong biên), sau đó tô lõi thanh thép
            int nConcrete = RasterAlgorithms.FloodFill4(x0 + 2, y0 + 2, Cols, Rows, Concrete,
                                                        _canvas.GetPixel, _canvas.SetPixel);
            int nSteel = 0;
            foreach (int cx in bx)
                foreach (int cy in by)
                    nSteel += RasterAlgorithms.FloodFill4(cx, cy, Cols, Rows, Red,
                                                          _canvas.GetPixel, _canvas.SetPixel);

            _canvas.Present();
            TxtLog.Text = $"Tiết diện cột: {x1 - x0} × {y1 - y0} điểm ảnh\n" +
                          $"Điểm ảnh tô bê tông: {nConcrete}\nĐiểm ảnh lõi thép: {nSteel}";
        }

        /// <summary>Vẽ cùng một đoạn thẳng bằng hai thuật toán để so sánh từng điểm ảnh.</summary>
        private void BtnCompare_Click(object sender, RoutedEventArgs e)
        {
            _canvas.Clear(PixelCanvas.White);
            var dda = RasterAlgorithms.Collect(p => RasterAlgorithms.LineDDA(2, 5, 60, 30, p));
            var bre = RasterAlgorithms.Collect(p => RasterAlgorithms.LineBresenham(2, 15, 60, 40, p));
            foreach (var (x, y) in dda) _canvas.SetPixel(x, y, Blue);
            foreach (var (x, y) in bre) _canvas.SetPixel(x, y, Red);
            _canvas.Present();

            // Đếm số điểm khác nhau khi vẽ cùng một đoạn (2,5) → (60,30)
            var bre2 = RasterAlgorithms.Collect(p => RasterAlgorithms.LineBresenham(2, 5, 60, 30, p));
            int diff = 0;
            for (int i = 0; i < Math.Min(dda.Count, bre2.Count); i++)
                if (dda[i] != bre2[i]) diff++;
            TxtLog.Text = $"Xanh: DDA (2,5)→(60,30), {dda.Count} điểm\n" +
                          $"Đỏ: Bresenham (dịch lên 10 hàng), {bre.Count} điểm\n" +
                          $"Số điểm khác nhau khi vẽ cùng đoạn: {diff}";
        }

        /// <summary>Đo thời gian thực hiện DDA và Bresenham trên cùng tập đoạn thẳng ngẫu nhiên.</summary>
        private void BtnBenchmark_Click(object sender, RoutedEventArgs e)
        {
            const int n = 200_000;
            var rnd = new Random(2026);
            var seg = new int[n * 4];
            for (int i = 0; i < seg.Length; i++) seg[i] = rnd.Next(0, 1000);

            long sink = 0;                       // biến tích lũy để trình biên dịch không bỏ qua vòng lặp
            void Count(int x, int y) => sink += x ^ y;

            double Measure(Action<int, int, int, int, Action<int, int>> line)
            {
                var sw = Stopwatch.StartNew();
                for (int i = 0; i < n; i++)
                    line(seg[4 * i], seg[4 * i + 1], seg[4 * i + 2], seg[4 * i + 3], Count);
                return sw.Elapsed.TotalMilliseconds;
            }

            Measure(RasterAlgorithms.LineDDA);        // chạy khởi động (warm-up) cho JIT
            Measure(RasterAlgorithms.LineBresenham);
            double tDda = Measure(RasterAlgorithms.LineDDA);
            double tBre = Measure(RasterAlgorithms.LineBresenham);

            TxtLog.Text = $"{n:N0} đoạn thẳng ngẫu nhiên trong vùng 1000 × 1000\n" +
                          $"DDA:       {tDda,8:F1} ms\nBresenham: {tBre,8:F1} ms\n" +
                          $"Tỷ lệ DDA / Bresenham = {tDda / tBre:F2}\n(checksum {sink})";
        }

        private void UpdateHint()
        {
            TxtHint.Text = CboAlgorithm.SelectedIndex switch
            {
                0 or 1 => "Nhấp chuột chọn điểm đầu, sau đó nhấp chọn điểm cuối của đoạn thẳng.",
                2 => "Nhấp chọn tâm, sau đó nhấp chọn một điểm trên đường tròn (xác định bán kính).",
                3 => "Nhấp vào bên trong một vùng khép kín để tô loang màu vàng.",
                _ => ""
            };
        }
    }
}
