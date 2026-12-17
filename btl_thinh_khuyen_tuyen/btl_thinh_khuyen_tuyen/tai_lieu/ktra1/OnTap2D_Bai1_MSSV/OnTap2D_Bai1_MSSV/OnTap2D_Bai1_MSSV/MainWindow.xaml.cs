// ============================================================================
//  [BÀI HỌC – CODE-BEHIND & LUỒNG DỮ LIỆU TRONG ỨNG DỤNG WPF]
//  1. THƯ VIỆN SỬ DỤNG:
//     - OnTap2D_Bai1_MSSV.Model : Import lớp mô hình SlabBeamSection ở thư mục Model/.
//     - System.Globalization    : Dùng CultureInfo.InvariantCulture để parse số thập phân dấu chấm "."
//                                 ổn định trên mọi máy Windows (tránh lỗi máy cài vùng Việt Nam dùng dấu phẩy).
//     - System.Text             : Dùng StringBuilder để ghép nhiều dòng chữ log nhanh & tiết kiệm bộ nhớ.
//     - System.Windows / Controls: Chứa lớp Window, TextBox, RoutedEventArgs của WPF.
//
//  2. LUỒNG XỬ LÝ CHUẨN 4 BƯỚC (UI → Model → Scene → View):
//     Người dùng bấm nút "Vẽ" (Click="btnDraw_Click")
//       → Bước 1: Đọc chuỗi từ các TextBox (Read) → ép sang số thực double / int.
//       → Bước 2: Khởi tạo đối tượng mô hình "new SlabBeamSection { ... }" (Object Initializer).
//       → Bước 3: Hỏi Model tính toán (EdgeToCenter, ClearSpacing, Validate...) và in kết quả vào TxtLog.
//       → Bước 4: Tạo bản vẽ "new SlabBeamScene(s, ...)" rồi gán vào "View.Scene".
//                 Bên trong DrawingView, setter của Scene sẽ tự gọi ZoomExtents() → InvalidateVisual() → OnRender()!
// ============================================================================

using OnTap2D_Bai1_MSSV.Model;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OnTap2D_Bai1_MSSV
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// "partial class": 1 nửa lớp do WPF tự sinh từ MainWindow.xaml (tạo các biến TxtB, View...),
    /// nửa còn lại là file .cs này viết logic xử lý sự kiện.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent(); // BẮT BUỘC gọi đầu tiên để nạp giao diện XAML và khởi tạo các control x:Name
        }

        // Event Handler: khớp với thuộc tính Click="btnDraw_Click" trong MainWindow.xaml
        private void btnDraw_Click(object sender, RoutedEventArgs e)
        {
            // Gán Scene mới cho DrawingView (kiểu IDrawingScene – tính đa hình OOP)
            View.Scene = BuildScene();
        }

        private IDrawingScene BuildScene()
        {
            // Bước 1 & 2: Lấy dữ liệu từ các ô TextBox trên XAML để tạo đối tượng Model
            // Cú pháp "new SlabBeamSection { B = ..., H = ... }" gọi là Object Initializer,
            // dùng được với các thuộc tính khai báo { get; init; }.
            var s = new SlabBeamSection
            {
                B = Read(TxtB, "b"),
                H = Read(TxtH, "h"),
                Hf = Read(TxtHf, "h_f"),
                SlabExt = Read(TxtExt, "e"),
                Cover = Read(TxtCover, "c"),
                StirrupDia = Read(TxtStirrup, "Ø đai"),
                StirrupSpacing = Read(TxtStirrupS, "bước đai"),
                TopCount = (int)Read(TxtTopN, "số thanh trên"),
                TopDia = Read(TxtTopD, "Ø trên"),
                BottomCount = (int)Read(TxtBotN, "số thanh dưới chạy suốt"),
                ExtraCount = (int)Read(TxtExtraN, "số thanh dưới gia cường"),
                BottomDia = Read(TxtBotD, "Ø dưới")
            };
            if (s.Hf <= 0 || s.Hf >= s.H || s.B <= 0 || s.SlabExt <= 0 || s.StirrupDia <= 0)
                throw new FormatException(string.Join("\n", s.Validate()));

            // Bước 3: Hỏi Model tính các chỉ số kiểm tra cấu tạo và xuất ra ô TxtLog
            var sb = new StringBuilder();
            sb.AppendLine($"a dưới = c + Øđ + Ø/2 = {s.EdgeToCenter(s.BottomDia):0.#} mm");
            sb.AppendLine($"a trên = {s.EdgeToCenter(s.TopDia):0.#} mm");
            sb.AppendLine($"s₀ dưới = {Fmt(s.ClearSpacing(false))} mm");
            sb.AppendLine($"s₀ trên = {Fmt(s.ClearSpacing(true))} mm");
            sb.AppendLine("Tâm thép dưới (x, mm):");
            // LINQ Select: chuyển từng điểm P2 thành chuỗi hoành độ X, rồi nối bằng "; "
            sb.AppendLine("  " + string.Join("; ", s.BarCenters(false).Select(c => c.X.ToString("0.#", CultureInfo.InvariantCulture))));
            sb.AppendLine($"Diện tích bê tông phần vẽ = {s.ConcreteArea / 100:0.#} cm²"); // 1 cm² = 100 mm²
            var msg = s.Validate();
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "ĐẠT yêu cầu cấu tạo." : string.Join("\n", msg));
            TxtLog.Text = sb.ToString();

            // Bước 4: Đóng gói Model vào Scene để DrawingView vẽ lên màn hình
            return new SlabBeamScene(s, ChkSymbols.IsChecked == true);
        }

        // Định dạng khoảng hở: nếu chỉ có 1 thanh (PositiveInfinity) thì in "– (1 thanh)" thay vì "∞"
        private static string Fmt(double v) => double.IsInfinity(v) ? "– (1 thanh)" : v.ToString("0.#", CultureInfo.InvariantCulture);

        // Hàm tiện ích đọc số không âm từ TextBox, tự đổi dấu phẩy ',' thành '.' để người dùng gõ kiểu nào cũng nhận
        private static double Read(TextBox box, string name)
        {
            if (double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
                return v;
            throw new FormatException($"Giá trị \"{name}\" không hợp lệ: \"{box.Text}\".");
        }
    }
}
