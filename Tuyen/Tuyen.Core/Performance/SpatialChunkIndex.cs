// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề E: phân vùng không gian Spatial Chunks kết hợp AABB + Mesh Batching để Frustum Culling hoạt động hiệu quả ở 60 FPS), đã kiểm chứng bằng Tuyen.Tests/TopicBETests.cs.
using Tuyen.Core.Interaction;

namespace Tuyen.Core.Performance;

/// <summary>Một cụm không gian (Spatial Chunk) chứa AABB bao ngoài và các lưới đã gộp sẵn theo vật liệu.</summary>
public sealed record SpatialChunk(
    int Id,
    Vec3 Min,
    Vec3 Max,
    int ElementCount,
    int TriangleCount,
    Dictionary<ElementGroupKind, MeshData> BatchedMeshes);

/// <summary>Cấu trúc phân vùng không gian theo lưới ô (cellsX × cellsY × nhóm tầng) cho Frustum Culling + Batching.</summary>
public sealed class SpatialChunkIndex
{
    public IReadOnlyList<SpatialChunk> Chunks { get; }
    public int TotalElements { get; }
    public int TotalTriangles { get; }

    private SpatialChunkIndex(List<SpatialChunk> chunks)
    {
        Chunks = chunks;
        TotalElements = chunks.Sum(c => c.ElementCount);
        TotalTriangles = chunks.Sum(c => c.TriangleCount);
    }

    public static SpatialChunkIndex Build(StructuralModel model, int cellsX = 3, int cellsY = 3, int storiesPerChunk = 2, bool useDisplayMesh = false)
    {
        var (lo, hi) = model.FullBounds();
        double spanX = Math.Max(hi.X - lo.X, 1e-3);
        double spanY = Math.Max(hi.Y - lo.Y, 1e-3);
        double storyH = model.Stories.Count > 0 ? model.Stories[0].Elevation : 3.6;
        double chunkZ = Math.Max(storyH * storiesPerChunk, 1.0);

        var grouped = new Dictionary<(int, int, int), List<StructuralElement>>();
        foreach (StructuralElement e in model.Elements)
        {
            var pts = ElementInfo.Shape(e).Points;
            Vec3 c = pts.Length > 0
                ? new Vec3(pts.Average(p => p.X), pts.Average(p => p.Y), pts.Average(p => p.Z))
                : Vec3.Zero;
            int ix = Math.Clamp((int)((c.X - lo.X) / spanX * cellsX), 0, cellsX - 1);
            int iy = Math.Clamp((int)((c.Y - lo.Y) / spanY * cellsY), 0, cellsY - 1);
            int iz = Math.Max(0, (int)(c.Z / chunkZ));
            var key = (ix, iy, iz);
            if (!grouped.TryGetValue(key, out var list)) grouped[key] = list = new List<StructuralElement>();
            list.Add(e);
        }

        var chunks = new List<SpatialChunk>(grouped.Count);
        int id = 0;
        foreach (var kv in grouped.Values)
        {
            var batched = MeshBatcher.BatchByKind(kv, useDisplayMesh);
            Vec3 cMin = new(double.MaxValue, double.MaxValue, double.MaxValue);
            Vec3 cMax = new(double.MinValue, double.MinValue, double.MinValue);
            int tris = 0;
            foreach (MeshData m in batched.Values)
            {
                if (m.VertexCount == 0) continue;
                var (mlo, mhi) = m.Bounds();
                cMin = new Vec3(Math.Min(cMin.X, mlo.X), Math.Min(cMin.Y, mlo.Y), Math.Min(cMin.Z, mlo.Z));
                cMax = new Vec3(Math.Max(cMax.X, mhi.X), Math.Max(cMax.Y, mhi.Y), Math.Max(cMax.Z, mhi.Z));
                tris += m.TriangleCount;
            }
            chunks.Add(new SpatialChunk(id++, cMin, cMax, kv.Count, tris, batched));
        }

        return new SpatialChunkIndex(chunks);
    }

    /// <summary>Lọc các SpatialChunk nằm trong khối nhìn camera hiện tại.</summary>
    public List<SpatialChunk> QueryVisible(OrbitCamera cam, double viewportWidth, double viewportHeight)
    {
        FrustumPlane[] planes = FrustumCuller.ExtractPlanes(cam, viewportWidth, viewportHeight);
        var visible = new List<SpatialChunk>(Chunks.Count);
        foreach (SpatialChunk ch in Chunks)
            if (FrustumCuller.IntersectsAabb(planes, ch.Min, ch.Max))
                visible.Add(ch);
        return visible;
    }
}
