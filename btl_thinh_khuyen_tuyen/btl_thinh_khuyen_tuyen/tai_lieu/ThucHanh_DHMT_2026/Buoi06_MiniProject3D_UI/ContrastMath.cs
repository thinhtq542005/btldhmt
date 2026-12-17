// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : ContrastMath.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows.Media;

namespace Lab06_MiniProject3D_UI
{
    /// <summary>
    /// Tỷ lệ tương phản màu theo WCAG 2.2 (mục 1.4.3, 1.4.6, 1.4.11).
    ///   1. Tuyến tính hóa từng kênh sRGB (bỏ gamma – xem Buổi 3):
    ///        c ≤ 0,04045 → c/12,92 ; ngược lại ((c + 0,055)/1,055)^2,4
    ///   2. Độ chói tương đối  L = 0,2126·R + 0,7152·G + 0,0722·B
    ///   3. Tỷ lệ tương phản   CR = (L_sáng + 0,05) / (L_tối + 0,05)   ∈ [1; 21]
    /// </summary>
    public static class ContrastMath
    {
        public static double Linearize(byte channel)
        {
            double c = channel / 255.0;
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        public static double RelativeLuminance(Color c)
            => 0.2126 * Linearize(c.R) + 0.7152 * Linearize(c.G) + 0.0722 * Linearize(c.B);

        public static double Ratio(Color a, Color b)
        {
            double la = RelativeLuminance(a), lb = RelativeLuminance(b);
            double hi = Math.Max(la, lb), lo = Math.Min(la, lb);
            return (hi + 0.05) / (lo + 0.05);
        }

        /// <summary>Ngưỡng WCAG: AA chữ thường 4,5; AA chữ lớn và thành phần giao diện 3; AAA chữ thường 7.</summary>
        public static (bool AaText, bool AaLarge, bool AaaText, bool NonText) Check(double ratio)
            => (ratio >= 4.5, ratio >= 3.0, ratio >= 7.0, ratio >= 3.0);
    }
}
