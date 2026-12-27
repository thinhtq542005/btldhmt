// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề B: 4 chế độ hiển thị Wireframe/HiddenLine/Shaded/Realistic, ánh sáng Phong, trạng thái 5 giai đoạn Graphics Pipeline và trích cạnh sắc cho HiddenLine), đã kiểm chứng bằng Tuyen.Tests/TopicBETests.cs.
namespace Tuyen.Core.Pipeline;

/// <summary>4 chế độ hiển thị chuẩn của đường ống đồ họa (Chủ đề B).</summary>
public enum DisplayStyle
{
    Wireframe,
    HiddenLine,
    Shaded,
    Realistic
}

/// <summary>Tùy chọn điều khiển đường ống đồ họa & chiếu sáng Phong (Chủ đề B).</summary>
public sealed class SceneRenderOptions
{
    public DisplayStyle Style { get; set; } = DisplayStyle.Shaded;
    public double SpecularPower { get; set; } = 48.0;
    public double SlabOpacity { get; set; } = 0.62;
    public double LightAzimuthDeg { get; set; } = 125.0;
    public double LightElevationDeg { get; set; } = 55.0;
    public bool ShowGrid { get; set; } = true;
}

/// <summary>Trạng thái một giai đoạn trong đường ống đồ họa (Graphics Pipeline).</summary>
public sealed record PipelineStageInfo(string Stage, bool Active, string Detail);

/// <summary>Mô tả đường ống đồ họa và hỗ trợ sinh hình học cạnh cho 4 chế độ hiển thị (Chủ đề B).</summary>
public static class DisplayPipeline
{
    /// <summary>Trả về trạng thái 5 giai đoạn chính của Graphics Pipeline ứng với từng chế độ hiển thị.</summary>
    public static IReadOnlyList<PipelineStageInfo> GetStages(DisplayStyle style) => style switch
    {
        DisplayStyle.Wireframe => new[]
        {
            new PipelineStageInfo("1. Geometry / Extrude", false, "Chỉ xuất đoạn trục 1D I–J & biên sàn (không đùn khối)"),
            new PipelineStageInfo("2. View & Projection", true, "Chiếu đỉnh qua ma trận View · Projection"),
            new PipelineStageInfo("3. Rasterization (Mặt)", false, "Bỏ qua tô kín tam giác bề mặt"),
            new PipelineStageInfo("4. Depth Test (Z-Buffer)", false, "Không che khuất nét phía sau"),
            new PipelineStageInfo("5. Phong Lighting & Alpha", false, "Tắt chiếu sáng (Emissive phẳng)")
        },
        DisplayStyle.HiddenLine => new[]
        {
            new PipelineStageInfo("1. Geometry / Extrude", true, "Đùn khối đặc + trích cạnh sắc (loại đường chéo mặt)"),
            new PipelineStageInfo("2. View & Projection", true, "Chiếu khối đặc & cạnh sắc"),
            new PipelineStageInfo("3. Rasterization (Mặt)", true, "Tô mặt màu nền trắng để ghi độ sâu"),
            new PipelineStageInfo("4. Depth Test (Z-Buffer)", true, "Dùng Z-Buffer khử toàn bộ cạnh bị che khuất"),
            new PipelineStageInfo("5. Phong Lighting & Alpha", false, "Tắt đổ bóng chiếu sáng, chỉ hiện nét biên")
        },
        DisplayStyle.Shaded => new[]
        {
            new PipelineStageInfo("1. Geometry / Extrude", true, "Đùn tiết diện thật 3D (Extrude View)"),
            new PipelineStageInfo("2. View & Projection", true, "Chiếu đỉnh & pháp tuyến sang không gian mắt"),
            new PipelineStageInfo("3. Rasterization (Mặt)", true, "Nội suy mảnh (fragment) trên từng tam giác"),
            new PipelineStageInfo("4. Depth Test (Z-Buffer)", true, "Khử mặt khuất theo bộ đệm độ sâu Z"),
            new PipelineStageInfo("5. Phong Lighting & Alpha", true, "Chiếu sáng Ambient + Lambert Diffuse (N·L)")
        },
        _ => new[]
        {
            new PipelineStageInfo("1. Geometry / Extrude", true, "Đùn tiết diện thật 3D + pháp tuyến từng mặt"),
            new PipelineStageInfo("2. View & Projection", true, "Biến đổi không gian đầy đủ + vector hướng nhìn V"),
            new PipelineStageInfo("3. Rasterization (Mặt)", true, "Tô kín mảnh cho cả vật đục & vật trong suốt"),
            new PipelineStageInfo("4. Depth Test (Z-Buffer)", true, "Vẽ vật đục trước, vật trong suốt sau (Depth + Alpha)"),
            new PipelineStageInfo("5. Phong Lighting & Alpha", true, "Phong đầy đủ: Diffuse + Specular (R·V)^n + 2 đèn + Alpha")
        }
    };

    /// <summary>Vector hướng chiếu của nguồn sáng định hướng (từ nguồn về mô hình) theo góc phương vị & góc cao.</summary>
    public static Vec3 LightDirection(double azimuthDeg, double elevationDeg)
    {
        double az = azimuthDeg * Math.PI / 180.0;
        double el = Math.Clamp(elevationDeg, 10, 85) * Math.PI / 180.0;
        return new Vec3(-Math.Cos(el) * Math.Cos(az), -Math.Cos(el) * Math.Sin(az), -Math.Sin(el)).Normalized();
    }

    /// <summary>
    /// Trích các cạnh sắc (feature edges) của khối lưới tam giác (bỏ đường chéo nằm trên cùng mặt phẳng)
    /// để vẽ nét biên cho chế độ HiddenLine (khử nét khuất bằng Z-Buffer).
    /// </summary>
    public static MeshData BuildFeatureEdges(MeshData solid, double halfWidth = 0.012, double normalOffset = 0.004)
    {
        var outMesh = new MeshData();
        if (solid == null || solid.Indices.Count < 3) return outMesh;

        static (long, long, long) Key(Vec3 p) => ((long)Math.Round(p.X * 10000), (long)Math.Round(p.Y * 10000), (long)Math.Round(p.Z * 10000));
        var edgeMap = new Dictionary<((long, long, long), (long, long, long)), (Vec3 A, Vec3 B, Vec3 N1, Vec3 N2, int Count)>();

        for (int t = 0; t < solid.Indices.Count; t += 3)
        {
            Vec3 p0 = solid.Positions[solid.Indices[t]];
            Vec3 p1 = solid.Positions[solid.Indices[t + 1]];
            Vec3 p2 = solid.Positions[solid.Indices[t + 2]];
            Vec3 n = Vec3.Cross(p1 - p0, p2 - p0).Normalized();
            if (n.Length < 0.5) continue;

            void AddEdge(Vec3 a, Vec3 b)
            {
                var ka = Key(a); var kb = Key(b);
                if (ka == kb) return;
                bool flip = ka.CompareTo(kb) > 0;
                var pair = flip ? (kb, ka) : (ka, kb);
                Vec3 va = flip ? b : a, vb = flip ? a : b;
                if (!edgeMap.TryGetValue(pair, out var rec))
                    edgeMap[pair] = (va, vb, n, n, 1);
                else
                    edgeMap[pair] = (rec.A, rec.B, rec.N1, n, rec.Count + 1);
            }

            AddEdge(p0, p1); AddEdge(p1, p2); AddEdge(p2, p0);
        }

        foreach (var kv in edgeMap.Values)
        {
            // Bỏ cạnh chéo giữa 2 tam giác đồng phẳng (cos góc pháp tuyến ~ 1)
            if (kv.Count >= 2 && Vec3.Dot(kv.N1, kv.N2) > 0.99) continue;
            Vec3 nAvg = (kv.N1 + kv.N2).Normalized();
            if (nAvg.Length < 0.5) nAvg = kv.N1;
            Vec3 off = normalOffset * nAvg;
            outMesh.Append(MeshExtensions.Segment(kv.A + off, kv.B + off, halfWidth));
        }
        return outMesh;
    }
}
