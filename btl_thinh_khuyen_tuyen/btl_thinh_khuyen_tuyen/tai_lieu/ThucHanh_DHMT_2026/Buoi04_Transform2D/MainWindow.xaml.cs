// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab04_Transform2D
{
    /// <summary>
    /// Lab 04 – Phép biến đổi 2D (Buổi 4, học phần Đồ họa máy tính).
    /// Cửa sổ gồm 4 tab, mã xử lý của mỗi tab nằm trong một tệp partial riêng:
    ///   MainWindow.Matrix.cs  – Tab 1: chuỗi biến đổi, ma trận biến đổi kết hợp, đối chiếu TransformGroup
    ///   MainWindow.Pivot.cs   – Tab 2: quay / tỷ lệ quanh điểm bất kỳ T(C)·R·T(−C)
    ///   MainWindow.Layout.cs  – Tab 3: RenderTransform và LayoutTransform
    ///   MainWindow.Zoom.cs    – Tab 4: zoom/pan bằng MatrixTransform (ScaleAt, Translate)
    /// Toán học thuần (không phụ thuộc WPF): Matrix3.cs, TransformStep.cs, P2.cs.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
           
        }

        /// <summary>
        /// Khởi tạo sau khi mọi điều khiển đã được tạo. Các hàm xử lý ValueChanged / SelectionChanged
        /// có thể bị gọi ngay trong InitializeComponent nên đều kiểm tra IsLoaded trước.
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            InitMatrixTab();
            InitPivotTab();
            InitLayoutTab();
        }

        /// <summary>Đọc số thực từ TextBox, chấp nhận cả dấu phẩy và dấu chấm thập phân.</summary>
        private static bool TryRead(TextBox box, out double value)
            => double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float,
                               CultureInfo.InvariantCulture, out value);

        /// <summary>Định dạng số gọn: bỏ số 0 thừa, làm tròn 3 chữ số.</summary>
        private static string Fmt(double v)
            => (Math.Abs(v) < 5e-13 ? 0 : v).ToString("0.###", CultureInfo.InvariantCulture);
    }
}
