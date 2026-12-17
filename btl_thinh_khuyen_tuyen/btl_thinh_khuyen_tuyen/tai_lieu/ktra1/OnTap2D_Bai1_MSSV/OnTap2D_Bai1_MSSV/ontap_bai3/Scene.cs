// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC – BẢNG MÀU & BÚT VẼ RIÊNG CHO BÀI 3]
//  Mỗi đối tượng kết cấu trên mặt cắt cọc được phân biệt rõ bằng màu sắc/độ dày:
//    • Outline  (đen, 2.0 DIP)      : đường tròn mép cọc bê tông
//    • Stirrup  (đen, 1.6 DIP)      : đai xoắn Rđ và cung nối chồng
//    • Ring     (đỏ sẫm, 1.6 DIP)   : đai gia cường Rg (khác màu đai xoắn theo yêu cầu đề)
//    • Tube     (xanh dương, 2.0)   : mép ngoài ống siêu âm; TubeThin (1.0): mép trong ống
//    • Axis     (đỏ chấm gạch)      : 2 trục đối xứng
// ============================================================================

using System.Windows.Media;

namespace ontap_bai3
{
    /// <summary>Bút vẽ và cỡ chữ dùng chung cho bản vẽ cọc khoan nhồi (đơn vị DIP màn hình).</summary>
    internal static class DraftStyle
    {
        public static readonly Pen Outline = Painter.MakePen(Colors.Black, 2.0);
        public static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.8);
        public static readonly Pen Dim = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);
        public static readonly Pen Stirrup = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.6);
        public static readonly Pen Ring = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 1.6);
        public static readonly Pen Tube = Painter.MakePen(Color.FromRgb(0x15, 0x65, 0xC0), 2.0);
        public static readonly Pen TubeThin = Painter.MakePen(Color.FromRgb(0x15, 0x65, 0xC0), 1.0);
        public static readonly Pen Axis = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9,
                                                            new DashStyle(new double[] { 14, 4, 2, 4 }, 0));
        public static readonly Brush Bar = Brushes.Black;
        public static readonly Brush DimTextBrush = new SolidColorBrush(Color.FromRgb(0x1A, 0x3D, 0x7C));
        public const double TextSize = 12, TitleSize = 15;

        static DraftStyle()
        {
            DimTextBrush.Freeze(); // Đóng băng cọ màu để WPF render nhanh
        }
    }
}
