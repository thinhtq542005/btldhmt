// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Geometry/Extruder.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: chỉ namespace.
namespace EtabsMini.Core;

/// <summary>Sinh hình bằng phép đùn (extrusion) tiết diện dọc trục cấu kiện.</summary>
public static class Extruder
{
    /// <summary>Hệ trục cục bộ: e1 = I → J; dầm/thanh xiên: e3 = e1 × Z, e2 = e3 × e1; cột thẳng đứng: e2 = +X, e3 = e1 × e2.</summary>
    public static (Vec3 E1, Vec3 E2, Vec3 E3) LocalAxes(Vec3 i, Vec3 j)
    {
        Vec3 e1 = (j - i).Normalized();
        if (e1.Length < 0.5) throw new ArgumentException("Hai nút trùng nhau");
        if (Math.Abs(e1.Z) > 0.999)                                // e1 song song Z: tích có hướng suy biến
            return (e1, Vec3.UnitX, Vec3.Cross(e1, Vec3.UnitX));
        Vec3 e3 = Vec3.Cross(e1, Vec3.UnitZ).Normalized();
        Vec3 e2 = Vec3.Cross(e3, e1);
        return (e1, e2, e3);
    }

    /// <summary>Điểm (y, z) của tiết diện tại gốc o: o + y·e3 + z·e2.</summary>
    public static Vec3 ToWorld(P2 s, Vec3 o, Vec3 e2, Vec3 e3) => o + s.X * e3 + s.Y * e2;

    /// <summary>Đùn đường biên tiết diện từ nút I đến nút J. Đường biên CCW khi nhìn ngược trục 1 (từ J về I).</summary>
    public static MeshData Extrude(IReadOnlyList<P2> outline, Vec3 i, Vec3 j)
    {
        var (e1, e2, e3) = LocalAxes(i, j);
        return Sweep(outline, i, j, e2, e3);
    }

    /// <summary>Sàn: đùn đường biên mặt bằng (x, y) từ cao độ mặt trên xuống dưới một đoạn bằng chiều dày.</summary>
    public static MeshData ExtrudeSlab(IReadOnlyList<P2> boundary, double topZ, double thickness)
    {
        var pts = boundary.ToList();
        if (EarClipper.SignedArea(pts) < 0) pts.Reverse();
        // Trục đùn +Z từ mặt dưới lên mặt trên; (x, y) của mặt bằng ứng với e3 = +X, e2 = +Y (e3 × e2 = +Z = e1)
        return Sweep(pts, new Vec3(0, 0, topZ - thickness), new Vec3(0, 0, topZ), Vec3.UnitY, Vec3.UnitX);
    }

    private static MeshData Sweep(IReadOnlyList<P2> outline, Vec3 i, Vec3 j, Vec3 e2, Vec3 e3)
    {
        var mesh = new MeshData();
        int n = outline.Count;
        var a = outline.Select(s => ToWorld(s, i, e2, e3)).ToArray();     // vòng đỉnh tại I
        var b = outline.Select(s => ToWorld(s, j, e2, e3)).ToArray();     // vòng đỉnh tại J
        // Chiều của đường biên trong mặt phẳng (e3, e2) nhìn từ đầu J: nếu e3 × e2 cùng chiều I → J thì CCW nhìn từ J
        bool ccwFromJ = Vec3.Dot(Vec3.Cross(e3, e2), j - i) * EarClipper.SignedArea(outline) > 0;
        for (int k = 0; k < n; k++)                                       // mặt bên: mỗi cạnh một FlatQuad
        {
            int m = (k + 1) % n;
            if (ccwFromJ) mesh.AddFlatQuad(a[k], a[m], b[m], b[k]);
            else mesh.AddFlatQuad(a[m], a[k], b[k], b[m]);
        }
        // Hai đầu: mỗi đầu n đỉnh dùng chung một pháp tuyến (mặt phẳng), tam giác hóa bằng ear clipping
        bool capUp = Vec3.Dot(Vec3.Cross(e3, e2), j - i) > 0;            // tam giác 2D-CCW có pháp tuyến e3 × e2
        Vec3 axis = (j - i).Normalized();
        var tris = EarClipper.Triangulate(outline);
        int baseJ = mesh.Positions.Count;
        foreach (Vec3 p in b) { mesh.Positions.Add(p); mesh.Normals.Add(axis); }
        int baseI = mesh.Positions.Count;
        foreach (Vec3 p in a) { mesh.Positions.Add(p); mesh.Normals.Add(-axis); }
        foreach (var (t0, t1, t2) in tris)
        {
            if (capUp) { mesh.Indices.AddRange(new[] { baseJ + t0, baseJ + t1, baseJ + t2, baseI + t0, baseI + t2, baseI + t1 }); }
            else { mesh.Indices.AddRange(new[] { baseJ + t0, baseJ + t2, baseJ + t1, baseI + t0, baseI + t1, baseI + t2 }); }
        }
        return mesh;
    }
}
