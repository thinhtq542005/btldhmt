// Học phần Đồ họa máy tính (HUCE) – Lab 11: vật liệu và texture
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Tệp này KHÔNG phụ thuộc WPF: texture thủ tục (sinh bằng hàm, không dùng ảnh ngoài) và các phép tính UV, trộn alpha.
namespace Lab11_MaterialTexture;

public static class TextureMath
{
    private static double Frac(double v) => v - Math.Floor(v);
    private static double Hash(double a, double b) => Frac(Math.Sin(a * 127.1 + b * 311.7) * 43758.5453);

    private static double Noise(double u, double v)
    {
        double iu = Math.Floor(u), iv = Math.Floor(v), fu = u - iu, fv = v - iv;
        fu = fu * fu * (3 - 2 * fu); fv = fv * fv * (3 - 2 * fv);
        double a = Hash(iu, iv), b = Hash(iu + 1, iv), c = Hash(iu, iv + 1), d = Hash(iu + 1, iv + 1);
        return a + (b - a) * fu + (c - a) * fv + (a - b - c + d) * fu * fv;
    }

    private static double Fbm(double u, double v)
    {
        double s = 0, amp = 0.5, tot = 0;
        for (int k = 0; k < 4; k++) { s += amp * Noise(u, v); tot += amp; u *= 2.03; v *= 2.03; amp *= 0.5; }
        return s / tot;
    }

    /// <summary>Màu (r, g, b trong [0; 1]) của texture tại (u, v) ∈ [0; 1)². Một ô ảnh gạch = 2 viên × 4 hàng.</summary>
    public static (double R, double G, double B) Sample(string kind, double u, double v)
    {
        switch (kind)
        {
            case "Gạch xây":
            {
                const int rows = 4, cols = 2; const double m = 0.07;
                double r = Math.Floor(v * rows), x = u * cols + 0.5 * (r % 2), fx = Frac(x), fy = v * rows - r;
                double mx = m * cols / rows * 0.5;
                double e = Math.Min(Math.Min(fx, 1 - fx) / mx, Math.Min(fy, 1 - fy) / m);
                double k = Math.Clamp(e * 3, 0, 1), tint = 0.82 + 0.3 * Hash(Math.Floor(x) % cols, r), n = 0.06 * (Fbm(u * 40, v * 40) - 0.5);
                return (Lerp(0.78, 0.62 * tint + n, k), Lerp(0.76, 0.27 * tint + n, k), Lerp(0.72, 0.18 * tint + n, k));
            }
            case "Bê tông":
            {
                double g = 0.60 + 0.16 * (Fbm(u * 6, v * 6) - 0.5) + 0.10 * (Fbm(u * 50, v * 50) - 0.5);
                if (Hash(Math.Floor(u * 90), Math.Floor(v * 90)) > 0.985) g -= 0.18;
                return (g, g, g * 0.98);
            }
            case "Gạch lát":
            {
                double fx = Frac(u * 2), fy = Frac(v * 2);
                if (Math.Min(fx, 1 - fx) < 0.025 || Math.Min(fy, 1 - fy) < 0.025) return (0.45, 0.45, 0.47);
                double b = 0.86 + 0.06 * (Fbm(u * 8, v * 8) - 0.5);
                return (b, b * 0.97, b * 0.9);
            }
            default:        // "Caro UV": ô caro 8 × 8, tam giác cam đánh dấu góc (0; 0)
            {
                if (u < 0.25 && v < 0.25 && u + v < 0.25) return (0.88, 0.48, 0.12);
                bool odd = ((int)Math.Floor(u * 8) + (int)Math.Floor(v * 8)) % 2 == 1;
                return odd ? (0.92, 0.92, 0.92) : (0.30, 0.42, 0.62);
            }
        }
    }

    private static double Lerp(double a, double b, double t) => a + (b - a) * t;

    /// <summary>Ảnh size × size dạng BGRA 8 bit (thứ tự byte của PixelFormats.Bgra32).</summary>
    public static byte[] Pixels(string kind, int size)
    {
        var px = new byte[size * size * 4];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var (r, g, b) = Sample(kind, (x + 0.5) / size, (y + 0.5) / size);
                int i = (y * size + x) * 4;
                px[i] = (byte)(255 * Math.Clamp(b, 0, 1)); px[i + 1] = (byte)(255 * Math.Clamp(g, 0, 1));
                px[i + 2] = (byte)(255 * Math.Clamp(r, 0, 1)); px[i + 3] = 255;
            }
        return px;
    }

    /// <summary>Trộn alpha: C = α·nguồn + (1 − α)·đích.</summary>
    public static (double R, double G, double B) Blend((double R, double G, double B) src, double alpha, (double R, double G, double B) dst)
        => (alpha * src.R + (1 - alpha) * dst.R, alpha * src.G + (1 - alpha) * dst.G, alpha * src.B + (1 - alpha) * dst.B);

    /// <summary>UV theo mét của một điểm trên mặt tường: u = khoảng cách ngang / bề rộng mẫu; v tính từ đỉnh tường xuống.</summary>
    public static (double U, double V) WallUv(double along, double z, double wallHeight, double tileW, double tileH)
        => (along / tileW, (wallHeight - z) / tileH);
}
