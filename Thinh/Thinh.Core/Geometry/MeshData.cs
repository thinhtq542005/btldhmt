// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Geometry/MeshData.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: chỉ namespace.
namespace EtabsMini.Core;

/// <summary>Lưới tam giác trung lập (chỉ có số): tầng hiển thị đổi sang MeshGeometry3D, bộ xuất đổi sang glTF.</summary>
public sealed class MeshData
{
    public List<Vec3> Positions { get; } = new();
    public List<Vec3> Normals { get; } = new();
    public List<int> Indices { get; } = new();

    public int VertexCount => Positions.Count;
    public int TriangleCount => Indices.Count / 3;

    /// <summary>Tam giác phẳng a, b, c (CCW nhìn từ ngoài): 3 đỉnh riêng, pháp tuyến mặt → cạnh cứng.</summary>
    public void AddTriangle(Vec3 a, Vec3 b, Vec3 c)
    {
        Vec3 n = Vec3.Cross(b - a, c - a).Normalized();
        int i = Positions.Count;
        Positions.Add(a); Positions.Add(b); Positions.Add(c);
        Normals.Add(n); Normals.Add(n); Normals.Add(n);
        Indices.Add(i); Indices.Add(i + 1); Indices.Add(i + 2);
    }

    /// <summary>Tứ giác phẳng a, b, c, d (CCW nhìn từ ngoài): 4 đỉnh riêng, 2 tam giác.</summary>
    public void AddFlatQuad(Vec3 a, Vec3 b, Vec3 c, Vec3 d)
    {
        Vec3 n = Vec3.Cross(b - a, d - a).Normalized();
        int i = Positions.Count;
        Positions.Add(a); Positions.Add(b); Positions.Add(c); Positions.Add(d);
        for (int k = 0; k < 4; k++) Normals.Add(n);
        Indices.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
    }

    /// <summary>Số tam giác có chiều cuốn ngược với pháp tuyến đỉnh (phải bằng 0).</summary>
    public int CountWindingMismatch()
    {
        int bad = 0;
        for (int t = 0; t < Indices.Count; t += 3)
        {
            Vec3 a = Positions[Indices[t]], b = Positions[Indices[t + 1]], c = Positions[Indices[t + 2]];
            if (Vec3.Dot(Vec3.Cross(b - a, c - a), Normals[Indices[t]]) <= 0) bad++;
        }
        return bad;
    }

    /// <summary>Thể tích có dấu của lưới kín (định lý divergence). Dương khi mọi mặt hướng ra ngoài.</summary>
    public double SignedVolume()
    {
        double v = 0;
        for (int t = 0; t < Indices.Count; t += 3)
            v += Vec3.Dot(Positions[Indices[t]], Vec3.Cross(Positions[Indices[t + 1]], Positions[Indices[t + 2]]));
        return v / 6;
    }

    public (Vec3 Min, Vec3 Max) Bounds()
    {
        double x0 = double.MaxValue, y0 = x0, z0 = x0, x1 = double.MinValue, y1 = x1, z1 = x1;
        foreach (Vec3 p in Positions)
        {
            x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); z0 = Math.Min(z0, p.Z);
            x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y); z1 = Math.Max(z1, p.Z);
        }
        return (new Vec3(x0, y0, z0), new Vec3(x1, y1, z1));
    }
}
