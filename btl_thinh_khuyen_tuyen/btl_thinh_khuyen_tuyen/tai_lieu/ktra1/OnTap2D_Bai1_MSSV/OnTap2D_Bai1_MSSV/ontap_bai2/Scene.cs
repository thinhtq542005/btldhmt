// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC – BÚT VẼ TÙY BIẾN & STATIC CONSTRUCTOR TRONG WPF]
//  - Quy định đề bài: không sửa 5 file khung; mọi bút/cọ mới của Bài 2 khai báo tại đây!
//  - Các kiểu nét mới thêm cho Bài 2:
//      • Dashed    : nét đứt [6, 4] cho bê tông lót trên mặt bằng (bị đất che khuất).
//      • RebarThin : nét đỏ mảnh cho các thanh lưới thép thông thường.
//      • RebarBold : nét đỏ đậm cho 2 thanh đại diện được gắn ghi chú [1], [2].
//      • LeanFill  : màu xám nhạt tô lớp bê tông lót trên mặt cắt.
//  - "static DraftStyle()": hàm khởi tạo tĩnh, chạy ĐÚNG 1 LẦN trước khi lớp được dùng lần đầu,
//    gọi Freeze() lên các SolidColorBrush để tối ưu hiệu năng vẽ của WPF.
// ============================================================================

using System.Windows.Media;

namespace ontap_bai2
{
    /// <summary>Bút vẽ và cỡ chữ dùng chung cho bản vẽ móng đơn (đơn vị DIP màn hình).</summary>
    internal static class DraftStyle
    {
        public static readonly Pen Outline = Painter.MakePen(Colors.Black, 2.0);
        public static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.8);
        public static readonly Pen Dashed = Painter.MakePen(Color.FromRgb(0x45, 0x45, 0x45), 0.9,
                                                              new DashStyle(new double[] { 6, 4 }, 0));
        public static readonly Pen Dim = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);
        public static readonly Pen Stirrup = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.3);
        public static readonly Pen Rebar = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 1.8);
        public static readonly Pen RebarThin = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9);
        public static readonly Pen RebarBold = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 2.2);
        public static readonly Brush RebarBrush = new SolidColorBrush(Color.FromRgb(0xB7, 0x1C, 0x1C));
        public static readonly Brush LeanFill = new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xDD));
        public static readonly Pen Axis = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9,
                                                            new DashStyle(new double[] { 14, 4, 2, 4 }, 0));
        public static readonly Pen AxisBubble = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 1.2);
        public const double TextSize = 12, TitleSize = 15, BubbleRadius = 12;

        static DraftStyle()
        {
            RebarBrush.Freeze(); // Đóng băng Brush → WPF không cần theo dõi thay đổi, vẽ mượt hơn nhiều
            LeanFill.Freeze();
        }
    }
}
