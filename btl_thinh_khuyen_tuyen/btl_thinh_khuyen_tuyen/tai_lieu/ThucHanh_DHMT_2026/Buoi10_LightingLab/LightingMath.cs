// Học phần Đồ họa máy tính (HUCE) – Lab 10: LightingLab
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Tệp này KHÔNG phụ thuộc WPF: cài đặt đúng công thức Blinn-Phong / Phong của bài giảng Buổi 10.
using System.Globalization;
using System.Text;

namespace Lab10_LightingLab;

public readonly record struct V3(double X, double Y, double Z)
{
    public static V3 operator +(V3 a, V3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static V3 operator -(V3 a, V3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static V3 operator *(double k, V3 a) => new(k * a.X, k * a.Y, k * a.Z);
    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
    public V3 Normalized() { double l = Length; return l < 1e-12 ? this : new V3(X / l, Y / l, Z / l); }
    public static double Dot(V3 a, V3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    public string Text(string f = "0.###") => string.Format(CultureInfo.InvariantCulture, "({0}; {1}; {2})", X.ToString(f, CultureInfo.InvariantCulture), Y.ToString(f, CultureInfo.InvariantCulture), Z.ToString(f, CultureInfo.InvariantCulture));
}

/// <summary>Số liệu của bài toán: hình học, đèn điểm, vật liệu.</summary>
public sealed class LightingInput
{
    public V3 P, N = new(0, 0, 1), LightPos = new(0, -3, 4), Eye = new(0, 0, 5);
    public V3 Kd = new(0.8, 0.6, 0.4);            // k_a = k_d
    public double Ks = 0.5, Shininess = 16;
    public double Ia = 0.2, Il = 1.0;             // cường độ ánh sáng môi trường, đèn điểm (trắng)
    public double Kc = 1, Kl = 0.1, Kq = 0.02;    // hệ số suy giảm
    public bool UsePhong;                         // false: Blinn-Phong (n·h); true: Phong (r·v)
    public bool Ambient = true, Diffuse = true, Specular = true;
    public LightKind Kind = LightKind.Point;      // loại nguồn sáng (slide "Ba loại nguồn sáng")
    public V3 Target = new(0, 0, 0);              // đèn định hướng / đèn chiếu luôn hướng về điểm này
    public double InnerDeg = 15, OuterDeg = 25;   // NỬA góc nón trong / ngoài của đèn chiếu (độ)
}

public enum LightKind { Point, Directional, Spot }

/// <summary>Kết quả kèm mọi giá trị trung gian để in bảng tính từng bước.</summary>
public sealed class LightingResult
{
    public V3 L, V, H, R, AmbientPart, DiffusePart, Color;
    public double D, NdotL, SpecBase, SpecFactor, Att, SpecularPart, Spot = 1, CosGamma = 1;
    public (int R, int G, int B) Rgb255;
}

public static class LightingMath
{
    public static LightingResult Compute(LightingInput q)
    {
        var r = new LightingResult();
        V3 n = q.N.Normalized();
        V3 toL = q.LightPos - q.P;
        r.D = toL.Length;                                        // bước 1: l, d
        r.L = toL.Normalized();
        r.V = (q.Eye - q.P).Normalized();                        // bước 2: v
        r.NdotL = Math.Max(0, V3.Dot(n, r.L));                   // bước 3: n·l
        r.H = (r.L + r.V).Normalized();                          // bước 4: h (Blinn-Phong)
        r.R = 2 * V3.Dot(n, r.L) * n - r.L;                      //         r (Phong)
        r.SpecBase = Math.Max(0, q.UsePhong ? V3.Dot(r.R, r.V) : V3.Dot(n, r.H));
        r.SpecFactor = r.NdotL > 0 ? Math.Pow(r.SpecBase, q.Shininess) : 0;       // bước 5: (n·h)^n
        r.Att = 1 / (q.Kc + q.Kl * r.D + q.Kq * r.D * r.D);                        // bước 6: f_att
        if (q.Kind == LightKind.Directional)
        {
            // Đèn định hướng: mọi điểm cùng một l (từ Target về phía đèn), không suy giảm
            r.L = (q.LightPos - q.Target).Normalized(); r.D = 0; r.Att = 1;
            r.NdotL = Math.Max(0, V3.Dot(n, r.L));
            r.H = (r.L + r.V).Normalized(); r.R = 2 * V3.Dot(n, r.L) * n - r.L;
            r.SpecBase = Math.Max(0, q.UsePhong ? V3.Dot(r.R, r.V) : V3.Dot(n, r.H));
            r.SpecFactor = r.NdotL > 0 ? Math.Pow(r.SpecBase, q.Shininess) : 0;
        }
        else if (q.Kind == LightKind.Spot)
        {
            // Đèn chiếu: f_spot = clamp((cos γ − cos φ_o)/(cos φ_i − cos φ_o), 0, 1); γ: góc giữa trục đèn và hướng đèn → P
            V3 axis = (q.Target - q.LightPos).Normalized();
            r.CosGamma = V3.Dot(-1 * r.L, axis);
            double ci = Math.Cos(q.InnerDeg * Math.PI / 180), co = Math.Cos(q.OuterDeg * Math.PI / 180);
            r.Spot = ci - co < 1e-9 ? (r.CosGamma >= co ? 1 : 0) : Math.Clamp((r.CosGamma - co) / (ci - co), 0, 1);
            r.Att *= r.Spot;
        }
        r.AmbientPart = q.Ambient ? q.Ia * q.Kd : new V3(0, 0, 0);
        r.DiffusePart = q.Diffuse ? r.Att * q.Il * r.NdotL * q.Kd : new V3(0, 0, 0);
        r.SpecularPart = q.Specular ? r.Att * q.Il * q.Ks * r.SpecFactor : 0;
        V3 c = r.AmbientPart + r.DiffusePart + new V3(r.SpecularPart, r.SpecularPart, r.SpecularPart);
        r.Color = new V3(Math.Min(1, c.X), Math.Min(1, c.Y), Math.Min(1, c.Z));    // cắt về [0; 1]
        r.Rgb255 = ((int)Math.Round(r.Color.X * 255), (int)Math.Round(r.Color.Y * 255), (int)Math.Round(r.Color.Z * 255));
        return r;
    }

    /// <summary>Bảng tính từng bước, cùng thứ tự với slide "Ví dụ tính tay: lời giải".</summary>
    public static string Explain(LightingInput q, LightingResult r)
    {
        var inv = CultureInfo.InvariantCulture; var sb = new StringBuilder();
        string F(double v) => v.ToString("0.####", inv);
        sb.AppendLine($"P = {q.P.Text()}   n = {q.N.Normalized().Text()}");
        sb.AppendLine($"L = {q.LightPos.Text()}   E = {q.Eye.Text()}");
        sb.AppendLine($"1. l = (L − P)/|L − P| = {r.L.Text()};  d = {F(r.D)}");
        sb.AppendLine($"2. v = (E − P)/|E − P| = {r.V.Text()}");
        sb.AppendLine($"3. n·l = {F(r.NdotL)}");
        if (q.UsePhong)
        {
            sb.AppendLine($"4. r = 2(n·l)n − l = {r.R.Text()}");
            sb.AppendLine($"5. (r·v)^n = {F(r.SpecBase)}^{F(q.Shininess)} = {F(r.SpecFactor)}");
        }
        else
        {
            sb.AppendLine($"4. h = (l + v)/|l + v| = {r.H.Text()}");
            sb.AppendLine($"5. (n·h)^n = {F(r.SpecBase)}^{F(q.Shininess)} = {F(r.SpecFactor)}");
        }
        if (q.Kind == LightKind.Directional) sb.AppendLine("6. đèn định hướng: l chung cho mọi điểm, f_att = 1");
        else if (q.Kind == LightKind.Spot)
            sb.AppendLine($"6. cos γ = {F(r.CosGamma)}; f_spot = {F(r.Spot)}; f_att·f_spot = {F(r.Att)}");
        else sb.AppendLine($"6. f_att = 1/({F(q.Kc)} + {F(q.Kl)}·d + {F(q.Kq)}·d²) = {F(r.Att)}");
        sb.AppendLine($"   môi trường  = I_A·k_d            = {r.AmbientPart.Text()}");
        sb.AppendLine($"   khuếch tán  = f_att·I_L·(n·l)·k_d = {r.DiffusePart.Text()}");
        sb.AppendLine($"   gương       = f_att·I_L·k_s·(…)^n = {F(r.SpecularPart)}");
        sb.AppendLine($"I = {r.Color.Text()}  →  RGB ({r.Rgb255.R}; {r.Rgb255.G}; {r.Rgb255.B})");
        return sb.ToString();
    }
}
