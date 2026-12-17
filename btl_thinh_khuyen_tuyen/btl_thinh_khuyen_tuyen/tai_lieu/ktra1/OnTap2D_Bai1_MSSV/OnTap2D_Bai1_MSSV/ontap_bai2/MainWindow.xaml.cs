// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC – THƯ VIỆN, EVENT/LAMBDA, XUẤT ẢNH PNG & TRY/CATCH]
//  1. CÁC THƯ VIỆN MỚI SO VỚI BÀI 1:
//     - Microsoft.Win32             : Chứa SaveFileDialog (hộp thoại chọn chỗ lưu file của Windows).
//     - System.IO                   : Chứa File, FileStream để tạo và ghi dữ liệu ra ổ đĩa.
//     - System.Windows.Media.Imaging: Chứa PngBitmapEncoder, BitmapFrame để nén ảnh Bitmap thành file .png.
//
//  2. ĐĂNG KÝ SỰ KIỆN (EVENT) BẰNG LAMBDA EXPRESSION (=>):
//     DrawingView phát ra 2 sự kiện (Observer Pattern trong OOP):
//       • View.WorldMouseMove += p => ...  : mỗi khi chuột di trên vùng vẽ, DrawingView báo tọa độ mm p.
//       • View.ViewChanged    += () => ... : mỗi khi zoom/pan/resize, DrawingView báo để cập nhật tỷ lệ.
//     Còn sự kiện Loaded của Window chạy 1 lần ngay khi cửa sổ hiện lên → tự vẽ ngay bản vẽ mẫu!
//
//  3. QUẢN LÝ LỖI & TÀI NGUYÊN:
//     - try { ... } catch (Exception ex) { ... }: nếu người dùng gõ chữ "abc" vào ô số, app KHÔNG bị sập
//       mà hiện thông báo lỗi nhẹ nhàng vào TxtLog.
//     - "using FileStream fs = File.Create(...)": từ khóa using tự động gọi fs.Dispose()/Close()
//       khi ra khỏi hàm → tránh lỗi khóa file đang mở trên Windows.
// ============================================================================

using Microsoft.Win32;
using ontap_bai2.Model;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace ontap_bai2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Đăng ký lắng nghe (Subscribe) các sự kiện từ DrawingView bằng biểu thức Lambda (=>)
            View.WorldMouseMove += p => TxtCursor.Text = $"X = {p.X,7:0.#} mm   Y = {p.Y,7:0.#} mm";
            View.ViewChanged += () => TxtScale.Text = View.ScaleDenominator > 0 ? $"Tỷ lệ ~ 1 : {View.ScaleDenominator:0.#}" : "–";

            // Khi cửa sổ nạp xong giao diện (Loaded) thì tự động vẽ ngay theo giá trị mặc định
            Loaded += (_, _) => DrawCurrent();
        }

        private void btnDraw_Click(object sender, RoutedEventArgs e) => DrawCurrent();

        private void btnZoomExtents_Click(object sender, RoutedEventArgs e) => View.ZoomExtents();

        // Xuất vùng vẽ thành ảnh PNG độ phân giải 192 DPI (gấp đôi màn hình thường 96 DPI nên nét rất mịn)
        private void btnExportPng_Click(object sender, RoutedEventArgs e)
        {
            if (View.Scene is null) return;
            var dlg = new SaveFileDialog
            {
                Filter = "PNG Image (*.png)|*.png",
                FileName = "OnTap2D_Bai2.png"
            };
            if (dlg.ShowDialog() != true) return; // Người dùng bấm Cancel thì thoát

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(View.Snapshot(192))); // Chụp DrawingView thành BitmapSource
            using FileStream fs = File.Create(dlg.FileName);            // Tự đóng file khi hết hàm
            encoder.Save(fs);
        }

        private void DrawCurrent()
        {
            try
            {
                // Luồng OOP: BuildScene() tạo Model → tạo FootingScene → gán vào View.Scene (IDrawingScene)
                View.Scene = BuildScene();
            }
            catch (Exception ex)
            {
                TxtLog.Text = "Lỗi dữ liệu:\n" + ex.Message;
            }
        }

        private IDrawingScene BuildScene()
        {
            // Bước 1 & 2: Đọc dữ liệu từ XAML → khởi tạo đối tượng Model Footing
            var f = new Footing
            {
                A = Read(TxtA, "A"),
                B = Read(TxtB, "B"),
                H = Read(TxtH, "H"),
                H1 = Read(TxtH1, "h1"),
                Bc = Read(TxtBc, "bc"),
                Hc = Read(TxtHc, "hc"),
                NeckOffset = Read(TxtNeck, "NeckOffset"),
                StubHeight = Read(TxtStub, "hs"),
                LeanThickness = Read(TxtLeanT, "t"),
                LeanExt = Read(TxtLeanExt, "e_l"),
                Cover = Read(TxtCover, "c"),
                DiaX = Read(TxtDiaX, "ØX"),
                SpacingX = Read(TxtSpX, "bước X"),
                DiaY = Read(TxtDiaY, "ØY"),
                SpacingY = Read(TxtSpY, "bước Y"),
                ColBarCount = (int)Read(TxtColN, "số thanh chờ"),
                ColDia = Read(TxtColD, "Ø thép chờ"),
                ColTieDia = Read(TxtTieD, "Ø đai cột"),
                ColTieSpacing = Read(TxtTieS, "bước đai cột")
            };

            // Bước 3: Lấy kết quả thống kê & kiểm tra từ Model và hiển thị lên TxtLog
            var msg = f.Validate();
            var sb = new StringBuilder();
            sb.AppendLine($"Phương X [1]: n1 = {f.CountX} thanh Ø{f.DiaX:0}");
            sb.AppendLine($"  bước s1' = {f.ActualSpacingX:0.##} mm; L1 = {f.BarLengthX:0.#} mm");
            sb.AppendLine($"Phương Y [2]: n2 = {f.CountY} thanh Ø{f.DiaY:0}");
            sb.AppendLine($"  bước s2' = {f.ActualSpacingY:0.##} mm; L2 = {f.BarLengthY:0.#} mm");
            sb.AppendLine($"Khối lượng thép đáy: {f.MassXKg:0.##} + {f.MassYKg:0.##} = {f.TotalBottomSteelKg:0.##} kg");
            sb.AppendLine($"Thể tích bê tông móng = {f.FootingVolumeM3:0.####} m³");
            sb.AppendLine($"Thể tích bê tông lót  = {f.LeanVolumeM3:0.####} m³");
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "ĐẠT yêu cầu cấu tạo." : string.Join("\n", msg));
            TxtLog.Text = sb.ToString();

            if (f.A <= 0 || f.B <= 0 || f.H <= 0 || f.H1 <= 0 || f.Bc <= 0 || f.Hc <= 0 || f.StubHeight <= 0)
                throw new FormatException(string.Join("\n", msg));

            // Bước 4: Trả về Scene mới để DrawingView vẽ lên màn hình
            return new FootingScene(f, ChkSymbols.IsChecked == true);
        }

        private static double Read(TextBox box, string name)
        {
            if (double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
                return v;
            throw new FormatException($"Giá trị \"{name}\" không hợp lệ: \"{box.Text}\".");
        }
    }
}
