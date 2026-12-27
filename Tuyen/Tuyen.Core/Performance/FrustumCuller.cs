// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề E: trích xuất 6 mặt phẳng khối nhìn View Frustum từ OrbitCamera và kiểm giao AABB bằng phép thử p-vertex), đã kiểm chứng bằng Tuyen.Tests/TopicBETests.cs.
using Tuyen.Core.Interaction;

namespace Tuyen.Core.Performance;

/// <summary>Một mặt phẳng biên của khối nhìn: n·p + D ≥ 0 là nửa không gian nằm BÊN TRONG khối nhìn.</summary>
public readonly record struct FrustumPlane(Vec3 Normal, double D)
{
    public double SignedDistance(Vec3 p) => Vec3.Dot(Normal, p) + D;

    public static FrustumPlane FromPointNormal(Vec3 point, Vec3 normal)
    {
        Vec3 n = normal.Normalized();
        return new FrustumPlane(n, -Vec3.Dot(n, point));
    }
}

/// <summary>Kỹ thuật tối ưu 3 (Chủ đề E): loại bỏ đối tượng/cụm nằm ngoài khối nhìn camera (Frustum Culling).</summary>
public static class FrustumCuller
{
    /// <summary>Trích xuất 6 mặt phẳng (Near, Far, Left, Right, Top, Bottom) hướng pháp tuyến VÀO TRONG khối nhìn.</summary>
    public static FrustumPlane[] ExtractPlanes(OrbitCamera cam, double viewportWidth, double viewportHeight, double nearDist = 0.05, double farDist = 2000.0)
    {
        double w = Math.Max(viewportWidth, 1.0);
        double h = Math.Max(viewportHeight, 1.0);
        double aspect = w / h;
        var (f, s, u) = cam.Basis();

        if (cam.Orthographic)
        {
            double dist = Math.Max(cam.R, 120.0);
            Vec3 eye = cam.Target - dist * f;
            double halfW = cam.OrthoWidth / 2.0;
            double halfH = halfW / aspect;
            return new[]
            {
                FrustumPlane.FromPointNormal(eye + nearDist * f, f),               // Near
                FrustumPlane.FromPointNormal(eye + (dist + 600) * f, -f),          // Far
                FrustumPlane.FromPointNormal(eye - halfW * s, s),                  // Left
                FrustumPlane.FromPointNormal(eye + halfW * s, -s),                 // Right
                FrustumPlane.FromPointNormal(eye + halfH * u, -u),                 // Top
                FrustumPlane.FromPointNormal(eye - halfH * u, u)                   // Bottom
            };
        }
        else
        {
            Vec3 eye = cam.Eye;
            double tanX = cam.TanHalf;
            double tanY = tanX / aspect;
            // Pháp tuyến hướng vào trong của 4 mặt bên chóp nhìn phối cảnh
            Vec3 nLeft = (s + tanX * f).Normalized();
            Vec3 nRight = (-s + tanX * f).Normalized();
            Vec3 nBottom = (u + tanY * f).Normalized();
            Vec3 nTop = (-u + tanY * f).Normalized();
            return new[]
            {
                FrustumPlane.FromPointNormal(eye + nearDist * f, f),               // Near
                FrustumPlane.FromPointNormal(eye + farDist * f, -f),               // Far
                FrustumPlane.FromPointNormal(eye, nLeft),                          // Left
                FrustumPlane.FromPointNormal(eye, nRight),                         // Right
                FrustumPlane.FromPointNormal(eye, nTop),                           // Top
                FrustumPlane.FromPointNormal(eye, nBottom)                         // Bottom
            };
        }
    }

    /// <summary>
    /// Kiểm tra hộp bao AABB (min, max) có giao với khối nhìn hay không bằng phép thử đỉnh cực dương (p-vertex test).
    /// Nếu đỉnh xa nhất theo hướng pháp tuyến trong vẫn có n·p + D &lt; 0 thì toàn bộ AABB nằm ngoài → loại bỏ.
    /// </summary>
    public static bool IntersectsAabb(IReadOnlyList<FrustumPlane> planes, Vec3 min, Vec3 max)
    {
        for (int i = 0; i < planes.Count; i++)
        {
            Vec3 n = planes[i].Normal;
            Vec3 pVertex = new(
                n.X >= 0 ? max.X : min.X,
                n.Y >= 0 ? max.Y : min.Y,
                n.Z >= 0 ? max.Z : min.Z);
            if (planes[i].SignedDistance(pVertex) < 0)
                return false;
        }
        return true;
    }
}
