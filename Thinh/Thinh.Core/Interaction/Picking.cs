// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Interaction/Picking.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: chỉ namespace.
namespace EtabsMini.Core.Interaction;

/// <summary>Các phép giao của tia: mặt phẳng, hộp bao, tam giác; bắt điểm lưới trục; chọn bằng khung.</summary>
public static class Picking
{
    /// <summary>Giao tia với mặt phẳng nằm ngang z = z0: λ = (z0 − O_z) / D_z.</summary>
    public static bool HitHorizontalPlane(Ray r, double z0, out Vec3 p)
    {
        p = Vec3.Zero;
        if (Math.Abs(r.Direction.Z) < 1e-12) return false;        // tia song song mặt phẳng
        double t = (z0 - r.Origin.Z) / r.Direction.Z;
        if (t <= 0) return false;                                  // giao điểm ở sau camera
        p = r.At(t); return true;
    }

    /// <summary>Giao tia với mặt phẳng qua q, pháp tuyến n: λ = n·(q − O) / (n·D).</summary>
    public static bool HitPlane(Ray r, Vec3 q, Vec3 n, out Vec3 p)
    {
        p = Vec3.Zero;
        double den = Vec3.Dot(n, r.Direction);
        if (Math.Abs(den) < 1e-12) return false;
        double t = Vec3.Dot(n, q - r.Origin) / den;
        if (t <= 0) return false;
        p = r.At(t); return true;
    }

    /// <summary>Phương pháp slab: tia cắt hộp bao khi λ_vào ≤ λ_ra và λ_ra > 0.</summary>
    public static bool HitAabb(Ray r, Vec3 min, Vec3 max, out double tEnter)
    {
        double t0 = double.NegativeInfinity, t1 = double.PositiveInfinity;
        double[] o = { r.Origin.X, r.Origin.Y, r.Origin.Z }, d = { r.Direction.X, r.Direction.Y, r.Direction.Z };
        double[] lo = { min.X, min.Y, min.Z }, hi = { max.X, max.Y, max.Z };
        tEnter = 0;
        for (int k = 0; k < 3; k++)
        {
            if (Math.Abs(d[k]) < 1e-12) { if (o[k] < lo[k] || o[k] > hi[k]) return false; continue; }
            double a = (lo[k] - o[k]) / d[k], b = (hi[k] - o[k]) / d[k];
            t0 = Math.Max(t0, Math.Min(a, b)); t1 = Math.Min(t1, Math.Max(a, b));
        }
        tEnter = t0;
        return t0 <= t1 && t1 > 0;
    }

    /// <summary>Möller–Trumbore: giao tia – tam giác a, b, c.</summary>
    public static bool HitTriangle(Ray r, Vec3 a, Vec3 b, Vec3 c, out double t)
    {
        t = 0;
        Vec3 e1 = b - a, e2 = c - a;
        Vec3 p = Vec3.Cross(r.Direction, e2);
        double det = Vec3.Dot(e1, p);
        if (Math.Abs(det) < 1e-12) return false;                   // tia song song tam giác
        Vec3 s = r.Origin - a;
        double u = Vec3.Dot(s, p) / det;
        if (u < 0 || u > 1) return false;
        Vec3 q = Vec3.Cross(s, e1);
        double v = Vec3.Dot(r.Direction, q) / det;
        if (v < 0 || u + v > 1) return false;
        t = Vec3.Dot(e2, q) / det;
        return t > 1e-9;
    }

    /// <summary>Tia cắt lưới? Lọc bằng hộp bao trước, sau đó thử từng tam giác; trả về λ nhỏ nhất.</summary>
    public static bool HitMesh(Ray r, MeshData m, out double tMin)
    {
        tMin = double.MaxValue;
        var (lo, hi) = m.Bounds();
        if (!HitAabb(r, lo, hi, out _)) return false;
        for (int i = 0; i < m.Indices.Count; i += 3)
            if (HitTriangle(r, m.Positions[m.Indices[i]], m.Positions[m.Indices[i + 1]], m.Positions[m.Indices[i + 2]], out double t) && t < tMin)
                tMin = t;
        return tMin < double.MaxValue;
    }

    /// <summary>Cấu kiện gần camera nhất mà tia cắt (null nếu không có).</summary>
    public static StructuralElement PickElement(Ray r, IEnumerable<(StructuralElement Element, MeshData Mesh)> items)
    {
        StructuralElement best = null; double bestT = double.MaxValue;
        foreach (var (e, mesh) in items)
            if (HitMesh(r, mesh, out double t) && t < bestT) { bestT = t; best = e; }
        return best;
    }

    /// <summary>Bắt điểm: giao điểm trục gần p nhất nếu khoảng cách ≤ tolerance (m); ngược lại giữ p.</summary>
    public static Vec3 SnapToGrid(Vec3 p, GridSystem g, double tolerance, out bool snapped)
    {
        snapped = false;
        if (g.X.Count == 0 || g.Y.Count == 0) return p;
        double gx = g.X.OrderBy(x => Math.Abs(x - p.X)).First(), gy = g.Y.OrderBy(y => Math.Abs(y - p.Y)).First();
        double d = Math.Sqrt((gx - p.X) * (gx - p.X) + (gy - p.Y) * (gy - p.Y));
        if (d > tolerance) return p;
        snapped = true; return new Vec3(gx, gy, p.Z);
    }

    /// <summary>Chọn bằng khung: chiếu 8 góc hộp bao lên màn hình. Window: nằm trọn trong khung; Crossing: chỉ cần giao.</summary>
    public static bool InSelectionBox(OrbitCamera cam, MeshData mesh, double w, double h,
                                      double x0, double y0, double x1, double y1, bool crossing)
    {
        var (lo, hi) = mesh.Bounds();
        double minX = double.MaxValue, minY = minX, maxX = double.MinValue, maxY = maxX;
        for (int k = 0; k < 8; k++)
        {
            var c = new Vec3((k & 1) == 0 ? lo.X : hi.X, (k & 2) == 0 ? lo.Y : hi.Y, (k & 4) == 0 ? lo.Z : hi.Z);
            if (!cam.Project(c, w, h, out double sx, out double sy)) return false;       // có góc ở sau camera
            minX = Math.Min(minX, sx); maxX = Math.Max(maxX, sx); minY = Math.Min(minY, sy); maxY = Math.Max(maxY, sy);
        }
        double l = Math.Min(x0, x1), r = Math.Max(x0, x1), t = Math.Min(y0, y1), b = Math.Max(y0, y1);
        return crossing ? !(maxX < l || minX > r || maxY < t || minY > b)
                        : (minX >= l && maxX <= r && minY >= t && maxY <= b);
    }
}
