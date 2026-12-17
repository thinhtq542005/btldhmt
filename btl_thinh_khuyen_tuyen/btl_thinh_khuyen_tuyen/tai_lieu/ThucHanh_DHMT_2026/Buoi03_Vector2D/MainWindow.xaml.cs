// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Windows;

namespace Lab03_Vector2D
{
    /// <summary>
    /// Lab 03 – Đồ họa vector 2D, màu sắc và Brush (Buổi 3, học phần Đồ họa máy tính).
    /// Cửa sổ gồm 4 tab, mã xử lý của mỗi tab nằm trong một tệp partial riêng:
    ///   MainWindow.Viewport.cs – Tab 1: hệ tọa độ, ánh xạ window–viewport, zoom/pan
    ///   MainWindow.Shapes.cs   – Tab 2: Shape, Geometry, FillRule, hit testing
    ///   MainWindow.Bezier.cs   – Tab 3: đường cong Bézier, thuật toán de Casteljau
    ///   MainWindow.Colors.cs   – Tab 4: RGB/HSV, trộn màu alpha, các loại Brush
    /// Các thuật toán thuần (không phụ thuộc WPF) nằm trong ViewportMapper, Geometry2D, BezierMath, ColorMath.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Khởi tạo sau khi toàn bộ điều khiển đã được tạo. Các hàm xử lý sự kiện ValueChanged /
        /// SelectionChanged có thể bị gọi ngay trong InitializeComponent (khi XAML gán giá trị ban đầu),
        /// vì vậy mỗi hàm đều kiểm tra IsLoaded trước khi truy cập điều khiển khác.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            InitBezier();
            InitColors();
            TxtHitLog.Text = "Nhấp chuột lên một hình để bắt đầu.";
        }
    }
}
