// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Interaction/OrbitCamera.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: chỉ namespace.
namespace EtabsMini.Core.Interaction;

/// <summary>Tia: gốc O, hướng D (không bắt buộc chuẩn hóa). P(λ) = O + λ·D.</summary>
public readonly record struct Ray(Vec3 Origin, Vec3 Direction)
{
    public Vec3 At(double t) => Origin + t * Direction;
}

/// <summary>Camera quay quanh tâm xoay: trạng thái gồm Target, R, Theta (phương vị), Phi (góc ngẩng). Z hướng lên.</summary>
public sealed class OrbitCamera
{
    public Vec3 Target = Vec3.Zero;
    public double R = 15;
    public double Theta = -Math.PI / 2;          // rad
    public double Phi = 0.6435;                  // rad (≈ 36,87°)
    public double FovH = 60;                     // FOV ngang (độ) – như PerspectiveCamera của WPF
    public bool Orthographic;                    // true: chiếu trực giao, bề rộng nhìn thấy = OrthoWidth
    public double OrthoWidth = 30;

    public Vec3 Eye => Target + R * new Vec3(Math.Cos(Phi) * Math.Cos(Theta), Math.Cos(Phi) * Math.Sin(Theta), Math.Sin(Phi));

    /// <summary>Vector lên dùng cho LookAt: +Z, trừ khi nhìn thẳng đứng (Plan) thì dùng +Y.</summary>
    public Vec3 Up => Math.Abs(Math.Cos(Phi)) < 1e-3 ? Vec3.UnitY : Vec3.UnitZ;

    /// <summary>Hệ trục camera: f hướng nhìn, s sang phải, u lên (Buổi 8).</summary>
    public (Vec3 F, Vec3 S, Vec3 U) Basis()
    {
        Vec3 f = (Target - Eye).Normalized();
        Vec3 s = Vec3.Cross(f, Up).Normalized();
        return (f, s, Vec3.Cross(s, f));
    }

    public double TanHalf => Math.Tan(FovH * Math.PI / 360);

    /// <summary>Mét trên một pixel tại khoảng cách tâm xoay.</summary>
    public double MetersPerPixel(double viewportWidth)
        => (Orthographic ? OrthoWidth : 2 * R * TanHalf) / viewportWidth;

    public void Orbit(double dxPixel, double dyPixel, double radPerPixel = 0.007)
    {
        Theta -= dxPixel * radPerPixel;
        Phi = Math.Clamp(Phi + dyPixel * radPerPixel, -1.55, 1.55);
    }

    /// <summary>Kéo chuột (dx, dy) pixel: cảnh đi theo chuột → camera dời ngược lại trong mặt phẳng màn hình.</summary>
    public void Pan(double dxPixel, double dyPixel, double viewportWidth)
    {
        var (_, s, u) = Basis();
        Target += (-dxPixel * s + dyPixel * u) * MetersPerPixel(viewportWidth);
    }

    /// <summary>Zoom về điểm p (phép vị tự tâm p, tỷ số k): p đứng yên dưới con trỏ.</summary>
    public void ZoomAt(Vec3 p, double k)
    {
        Target = p + k * (Target - p);
        R = Math.Max(0.05, R * k); OrthoWidth *= k;
    }

    /// <summary>Nhìn toàn bộ hộp bao: d = R_bao / sin(FOV_min / 2).</summary>
    public void ZoomExtents(Vec3 min, Vec3 max, double aspect)
    {
        Target = (min + max) / 2;
        double rb = Math.Max((max - min).Length / 2, 0.5);
        double halfH = Math.Atan(TanHalf), halfV = Math.Atan(TanHalf / aspect);
        R = rb / Math.Sin(Math.Min(halfH, halfV));
        OrthoWidth = 2 * rb * Math.Max(1, aspect) * 1.05;
    }

    public void SetView(string name)
    {
        switch (name)
        {
            case "Plan": Theta = -Math.PI / 2; Phi = Math.PI / 2; Orthographic = true; break;       // nhìn theo −Z, up = +Y
            case "Elevation": Theta = -Math.PI / 2; Phi = 0; Orthographic = true; break;            // nhìn theo +Y
            default: Theta = -Math.PI / 3; Phi = 0.5; Orthographic = false; break;                  // 3D
        }
        if (Orthographic) OrthoWidth = 2 * R * TanHalf;       // giữ nguyên cỡ hình khi đổi phép chiếu
    }

    /// <summary>Tia qua pixel (mx, my) của viewport W × H (gốc trên-trái, y hướng xuống).</summary>
    public Ray RayFromPixel(double mx, double my, double w, double h)
    {
        double xn = 2 * mx / w - 1, yn = 1 - 2 * my / h;
        var (f, s, u) = Basis();
        if (Orthographic)
        {
            double halfW = OrthoWidth / 2, halfH = halfW * h / w;
            return new Ray(Eye + xn * halfW * s + yn * halfH * u, f);        // hướng cố định, gốc thay đổi
        }
        return new Ray(Eye, f + xn * TanHalf * s + yn * TanHalf * (h / w) * u);
    }

    /// <summary>Chiếu điểm 3D lên màn hình (pixel). Trả về false khi điểm ở sau camera.</summary>
    public bool Project(Vec3 p, double w, double h, out double sx, out double sy)
    {
        var (f, s, u) = Basis();
        Vec3 d = p - Eye; double depth = Vec3.Dot(d, f);
        double halfW = Orthographic ? OrthoWidth / 2 : depth * TanHalf;
        sx = sy = 0;
        if (!Orthographic && depth <= 1e-6) return false;
        double xn = Vec3.Dot(d, s) / halfW, yn = Vec3.Dot(d, u) / (halfW * h / w);
        sx = (xn + 1) / 2 * w; sy = (1 - yn) / 2 * h;
        return true;
    }
}
