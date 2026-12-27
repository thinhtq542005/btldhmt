// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề E: kỹ thuật tối ưu gộp lưới Mesh Batching theo nhóm vật liệu giảm số lượng GeometryModel3D / Draw Calls), đã kiểm chứng bằng Tuyen.Tests/TopicBETests.cs.
namespace Tuyen.Core.Performance;

public enum ElementGroupKind { Column, Beam, Wall, Slab }

/// <summary>Kỹ thuật tối ưu 1 (Chủ đề E): gộp nhiều MeshData cùng loại vật liệu thành một lưới duy nhất.</summary>
public static class MeshBatcher
{
    public static ElementGroupKind KindOf(StructuralElement e) => e switch
    {
        Column => ElementGroupKind.Column,
        Beam => ElementGroupKind.Beam,
        Wall => ElementGroupKind.Wall,
        _ => ElementGroupKind.Slab
    };

    /// <summary>Gộp danh sách MeshData thành một MeshData duy nhất bằng cách cộng đỉnh/pháp tuyến và dịch chỉ số tam giác.</summary>
    public static MeshData Merge(IEnumerable<MeshData> meshes)
    {
        var list = meshes as IList<MeshData> ?? meshes.ToList();
        int totalV = 0, totalI = 0;
        foreach (MeshData m in list) { totalV += m.Positions.Count; totalI += m.Indices.Count; }

        var merged = new MeshData();
        merged.Positions.Capacity = totalV;
        merged.Normals.Capacity = totalV;
        merged.Indices.Capacity = totalI;

        foreach (MeshData m in list)
        {
            int offset = merged.Positions.Count;
            merged.Positions.AddRange(m.Positions);
            merged.Normals.AddRange(m.Normals);
            for (int k = 0; k < m.Indices.Count; k++)
                merged.Indices.Add(m.Indices[k] + offset);
        }
        return merged;
    }

    /// <summary>Gộp lưới theo nhóm vật liệu (Cột / Dầm / Tường / Sàn) để giảm hàng chục nghìn Draw Calls xuống còn tối đa 4.</summary>
    public static Dictionary<ElementGroupKind, MeshData> BatchByKind(IEnumerable<StructuralElement> elements, bool useDisplayMesh = false)
    {
        var buckets = new Dictionary<ElementGroupKind, List<MeshData>>();
        foreach (StructuralElement e in elements)
        {
            ElementGroupKind kind = KindOf(e);
            if (!buckets.TryGetValue(kind, out var list)) buckets[kind] = list = new List<MeshData>();
            list.Add(useDisplayMesh ? ElementInfo.DisplayMesh(e) : e.BuildMesh());
        }
        var result = new Dictionary<ElementGroupKind, MeshData>(buckets.Count);
        foreach (var (kind, list) in buckets)
            result[kind] = Merge(list);
        return result;
    }
}
