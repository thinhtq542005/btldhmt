// ============================================================================
//  [BÀI HỌC – QUẢN LÝ TÀI NGUYÊN ĐỒ HỌA TẬP TRUNG (DRAFTSTYLE)]
//  1. THƯ VIỆN:
//     - System.Windows.Media : Chứa Pen (bút vẽ nét), Brush (cọ tô màu), Colors, Color, DashStyle (kiểu nét đứt).
//  2. TƯ DUY THIẾT KẾ:
//     - "internal static class DraftStyle": internal = chỉ dùng trong project này; static = dùng chung toàn cục.
//     - "static readonly Pen": tạo bút ĐÚNG 1 LẦN duy nhất lúc chạy chương trình (và Painter.MakePen đã
//       gọi pen.Freeze() để "đóng băng" giúp WPF vẽ cực nhanh, không tốn RAM tạo Pen mới mỗi lần zoom/pan!).
//     - Độ dày nét ở đây tính bằng DIP (Device Independent Pixel – 1/96 inch) trên màn hình nên KHÔNG bị
//       phóng to/thu nhỏ khi người dùng lăn chuột zoom.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace OnTap2D_Bai1_MSSV
{
    /// <summary>Bút vẽ và cỡ chữ dùng chung cho các bản vẽ (đơn vị DIP màn hình).</summary>
    internal static class DraftStyle
    {
        public static readonly Pen Outline = Painter.MakePen(Colors.Black, 2.0);                       // Nét thấy đậm (2.0 DIP)
        public static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.8);       // Nét mảnh (cắt lìa, leader)
        public static readonly Pen Dim = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);        // Nét kích thước (xanh đậm)
        public static readonly Pen Stirrup = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.6);    // Nét cốt đai
        // DashStyle([14, 4, 2, 4]): nét dài 14 → hở 4 → chấm 2 → hở 4 (tạo nét chấm gạch tiêu chuẩn trục định vị)
        public static readonly Pen Axis = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 0.9,
                                                            new DashStyle(new double[] { 14, 4, 2, 4 }, 0));
        public static readonly Pen AxisBubble = Painter.MakePen(Color.FromRgb(0xC6, 0x28, 0x28), 1.2); // Vòng tròn ký hiệu trục
        public static readonly Brush Bar = Brushes.Black;                                              // Màu tô tiết diện thanh thép dọc
        public const double TextSize = 12, TitleSize = 15, BubbleRadius = 12;                          // Cỡ chữ & bán kính vòng trục (DIP)
    }
}
