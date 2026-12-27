// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề F: thuật toán giao tuyến mặt phẳng ngang z = z_cut với lưới tam giác 3D), đã kiểm chứng bằng Khuyen.Tests/TopicCFTests.cs.
namespace Khuyen.Core.Section2D;

/// <summary>
/// Tính giao tuyến của mặt phẳng cắt nằm ngang z = z_cut với một lưới tam giác 3D (MeshData).
/// Mỗi tam giác cắt mặt phẳng sinh ra đúng 1 đoạn thẳng 2D (Segment2D) nối hai giao điểm trên hai cạnh bị cắt.
/// </summary>
public static class MeshPlaneSlicer
{
    private const double CoplanarEps = 1e-7;
    private const double PerturbStep = 1e-6;

    /// <summary>Cắt toàn bộ lưới tam giác bằng mặt phẳng z = zCut; trả về danh sách các đoạn giao tuyến 2D.</summary>
    public static List<Segment2D> Slice(MeshData mesh, double zCut)
    {
        var result = new List<Segment2D>();
        if (mesh == null || mesh.VertexCount == 0 || mesh.Indices.Count < 3) return result;

        var (lo, hi) = mesh.Bounds();
        if (zCut <= lo.Z + 1e-9 || zCut >= hi.Z - 1e-9) return result;

        // Xử lý suy biến khi có đỉnh nằm đúng trên mặt phẳng cắt: dịch vi phân nhất quán để mọi đỉnh nằm hẳn một phía
        double zEff = zCut;
        bool hasOnPlane = false;
        foreach (Vec3 v in mesh.Positions)
            if (Math.Abs(v.Z - zCut) < CoplanarEps) { hasOnPlane = true; break; }
        if (hasOnPlane)
            zEff = zCut + PerturbStep < hi.Z ? zCut + PerturbStep : zCut - PerturbStep;

        for (int i = 0; i < mesh.Indices.Count; i += 3)
        {
            Vec3 a = mesh.Positions[mesh.Indices[i]];
            Vec3 b = mesh.Positions[mesh.Indices[i + 1]];
            Vec3 c = mesh.Positions[mesh.Indices[i + 2]];
            if (IntersectTriangle(a, b, c, zEff, out Segment2D seg))
                result.Add(seg);
        }
        return result;
    }

    /// <summary>Giao tuyến của một tam giác (a, b, c) với mặt phẳng z = zEff.</summary>
    public static bool IntersectTriangle(Vec3 a, Vec3 b, Vec3 c, double zEff, out Segment2D seg)
    {
        seg = default;
        double da = a.Z - zEff, db = b.Z - zEff, dc = c.Z - zEff;
        if ((da > 0 && db > 0 && dc > 0) || (da < 0 && db < 0 && dc < 0))
            return false;

        P2 p0 = default, p1 = default;
        int hits = 0;

        void TestEdge(Vec3 u, double du, Vec3 v, double dv)
        {
            if ((du > 0 && dv < 0) || (du < 0 && dv > 0))
            {
                double t = -du / (dv - du);
                P2 pt = new(u.X + t * (v.X - u.X), u.Y + t * (v.Y - u.Y));
                if (hits == 0) p0 = pt;
                else if (hits == 1) p1 = pt;
                hits++;
            }
        }

        TestEdge(a, da, b, db);
        TestEdge(b, db, c, dc);
        TestEdge(c, dc, a, da);

        if (hits != 2) return false;
        seg = new Segment2D(p0, p1);
        return seg.Length > 1e-6;
    }
}
