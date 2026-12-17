// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : ColorMath.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;

namespace Lab03_Vector2D
{
    /// <summary>
    /// Mô hình màu và trộn màu – Buổi 3. Lớp KHÔNG phụ thuộc WPF.
    ///   • RGB ↔ HSV (A. R. Smith, "Color gamut transform pairs", SIGGRAPH 1978).
    ///   • Trộn màu alpha, toán tử "over" (T. Porter, T. Duff, "Compositing digital images", SIGGRAPH 1984):
    ///       C = α·C_f + (1 − α)·C_b      (áp dụng cho từng kênh R, G, B; nền C_b đục)
    /// </summary>
    public static class ColorMath
    {
        /// <summary>RGB (0–255) → HSV: H ∈ [0, 360), S ∈ [0, 1], V ∈ [0, 1].</summary>
        public static (double H, double S, double V) RgbToHsv(byte r8, byte g8, byte b8)
        {
            double r = r8 / 255.0, g = g8 / 255.0, b = b8 / 255.0;
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            double h;
            if (delta == 0) h = 0;                                  // màu xám: H không xác định, quy ước 0
            else if (max == r) h = 60 * (((g - b) / delta) % 6);
            else if (max == g) h = 60 * ((b - r) / delta + 2);
            else h = 60 * ((r - g) / delta + 4);
            if (h < 0) h += 360;

            double s = max == 0 ? 0 : delta / max;
            return (h, s, max);
        }

        /// <summary>HSV → RGB (0–255).</summary>
        public static (byte R, byte G, byte B) HsvToRgb(double h, double s, double v)
        {
            h = ((h % 360) + 360) % 360;
            double c = v * s;                                       // độ đậm màu (chroma)
            double hp = h / 60.0;
            double x = c * (1 - Math.Abs(hp % 2 - 1));
            double r1, g1, b1;
            if (hp < 1) (r1, g1, b1) = (c, x, 0.0);
            else if (hp < 2) (r1, g1, b1) = (x, c, 0.0);
            else if (hp < 3) (r1, g1, b1) = (0.0, c, x);
            else if (hp < 4) (r1, g1, b1) = (0.0, x, c);
            else if (hp < 5) (r1, g1, b1) = (x, 0.0, c);
            else (r1, g1, b1) = (c, 0.0, x);
            double m = v - c;
            return (ToByte((r1 + m) * 255), ToByte((g1 + m) * 255), ToByte((b1 + m) * 255));
        }

        /// <summary>Trộn màu "over": màu trước (r, g, b, alpha 0–1) đè lên nền đục (rb, gb, bb).</summary>
        public static (byte R, byte G, byte B) BlendOver(byte r, byte g, byte b, double alpha,
                                                       byte rb, byte gb, byte bb)
        {
            alpha = Math.Clamp(alpha, 0, 1);
            return (ToByte(alpha * r + (1 - alpha) * rb),
                    ToByte(alpha * g + (1 - alpha) * gb),
                    ToByte(alpha * b + (1 - alpha) * bb));
        }

        /// <summary>Nội suy màu tuyến tính giữa hai màu (dùng cho thang màu / gradient).</summary>
        public static (byte R, byte G, byte B) Lerp((byte R, byte G, byte B) c0, (byte R, byte G, byte B) c1, double t)
        {
            t = Math.Clamp(t, 0, 1);
            return (ToByte((1 - t) * c0.R + t * c1.R),
                    ToByte((1 - t) * c0.G + t * c1.G),
                    ToByte((1 - t) * c0.B + t * c1.B));
        }

        /// <summary>Làm tròn nửa lên rồi kẹp vào [0, 255] (tránh làm tròn kiểu ngân hàng của Math.Round).</summary>
        public static byte ToByte(double x) => (byte)Math.Clamp(Math.Floor(x + 0.5), 0, 255);
    }
}
