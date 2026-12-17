// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : ColorMath.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows.Media;

namespace Lab06_MiniProject3D_UI
{
    /// <summary>
    /// Chuyển đổi RGB ↔ HSL (Hue – Saturation – Lightness) để dựng bảng màu.
    /// H ∈ [0; 360) là góc trên bánh xe màu; S, L ∈ [0; 1].
    /// Color harmony = giữ S, L, xoay H: analogous ±30°, complementary 180°, split-complementary 180° ± 30°, triadic ±120°.
    /// Lưu ý: L của HSL KHÔNG phải độ sáng mắt cảm nhận – luôn kiểm tra lại bằng tỷ lệ tương phản (ContrastMath).
    /// </summary>
    public static class ColorMath
    {
        public static (double H, double S, double L) ToHsl(Color c)
        {
            double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
            double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
            double l = (max + min) / 2, d = max - min;
            if (d < 1e-9) return (0, 0, l);                       // xám: không có hue
            double s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
            double h = max == r ? (g - b) / d + (g < b ? 6 : 0)
                     : max == g ? (b - r) / d + 2
                     : (r - g) / d + 4;
            return (h * 60, s, l);
        }

        public static Color FromHsl(double h, double s, double l)
        {
            h = ((h % 360) + 360) % 360 / 360.0;
            s = Math.Clamp(s, 0, 1);
            l = Math.Clamp(l, 0, 1);
            if (s < 1e-9) { byte v = ToByte(l); return Color.FromRgb(v, v, v); }
            double q = l < 0.5 ? l * (1 + s) : l + s - l * s, p = 2 * l - q;
            return Color.FromRgb(ToByte(HueToRgb(p, q, h + 1.0 / 3)), ToByte(HueToRgb(p, q, h)), ToByte(HueToRgb(p, q, h - 1.0 / 3)));
        }

        private static double HueToRgb(double p, double q, double t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1.0 / 6) return p + (q - p) * 6 * t;
            if (t < 1.0 / 2) return q;
            if (t < 2.0 / 3) return p + (q - p) * (2.0 / 3 - t) * 6;
            return p;
        }

        private static byte ToByte(double v) => (byte)Math.Round(Math.Clamp(v, 0, 1) * 255);

        public static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
    }
}
