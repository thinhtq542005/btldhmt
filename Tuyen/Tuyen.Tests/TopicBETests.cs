// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (kiểm thử chuyên sâu Chủ đề B: 4 chế độ hiển thị, 5 giai đoạn Pipeline, trích cạnh HiddenLine, contour vỏ sàn song tuyến tính & Chủ đề E: sinh nhanh 5k–20k cấu kiện, MeshBatcher, FrustumCuller 6 mặt phẳng, SpatialChunkIndex, xuất CSV Benchmark), đã chạy kiểm chứng đạt 100%.
using System.Diagnostics;
using Tuyen.Core;
using Tuyen.Core.Interaction;
using Tuyen.Core.Performance;
using Tuyen.Core.Pipeline;

namespace Tuyen.Tests;

public static class TopicBETests
{
    public static void Run(Action<string, bool, string> check)
    {
        bool Near(double a, double b, double eps = 1e-4) => Math.Abs(a - b) < eps;

        Console.WriteLine("== Chủ đề B (Tuyến): 4 chế độ hiển thị, 5 giai đoạn Pipeline, HiddenLine, Contour vỏ sàn (B5) ==");
        var stWire = DisplayPipeline.GetStages(DisplayStyle.Wireframe);
        var stHid = DisplayPipeline.GetStages(DisplayStyle.HiddenLine);
        var stShd = DisplayPipeline.GetStages(DisplayStyle.Shaded);
        var stReal = DisplayPipeline.GetStages(DisplayStyle.Realistic);
        check("B-Pipeline: đủ 5 giai đoạn cho cả 4 chế độ; Wireframe tắt Z-Buffer, HiddenLine bật Z-Buffer & tắt Shading, Realistic bật cả 5",
            stWire.Count == 5 && !stWire[3].Active && stHid[3].Active && !stHid[4].Active && stShd[4].Active && stReal.All(s => s.Active),
            "4/4 styles");

        Vec3 ldir = DisplayPipeline.LightDirection(120, 55);
        check("B-LightDirection: vector nguồn sáng chuẩn hóa (|L|=1) hướng xuống (Lz < 0)",
            Near(ldir.Length, 1.0, 1e-6) && ldir.Z < -0.5, ldir.ToString());

        // Cột hộp 12 tam giác có 12 cạnh sắc (bỏ 6 đường chéo mặt phẳng)
        var boxModel = new StructuralModel();
        var col = new Column(boxModel.NodeAt(0, 0, 0), boxModel.NodeAt(0, 0, 3.6), new RectSection(0.3, 0.3));
        MeshData edges = DisplayPipeline.BuildFeatureEdges(col.BuildMesh());
        // Mỗi cạnh là 1 hộp Segment gồm 12 tam giác → 12 cạnh sắc × 12 = 144 tam giác
        check("B-HiddenLine FeatureEdges: cột hộp lọc đúng 12 cạnh sắc (bỏ 6 đường chéo đồng phẳng → 144 tam giác)",
            edges.TriangleCount == 12 * 12, $"tris={edges.TriangleCount}");

        // Contour vỏ sàn (B5): nội suy song tuyến tính 4×4 = 16 ô con / sàn × 36 sàn = 576 ô con
        var house = ModelFactory.CreateHouse3x4();
        var field = DisplacementField.Synthetic(house);
        ShellContourResult smooth = ShellContourBuilder.Build(house, field, scaleK: 50, subdivisions: 4, steppedBands: false);
        ShellContourResult stepped = ShellContourBuilder.Build(house, field, scaleK: 50, subdivisions: 4, steppedBands: true, bandCount: 8);
        check("B5-ShellContour: 36 sàn × (4×4) = 576 ô con = 1.152 tam giác, mọi tham số màu ∈ [0..1]",
            smooth.SubQuads == 36 * 16 && smooth.Mesh.TriangleCount == 36 * 16 * 2 && smooth.VertexT.All(t => t >= 0 && t <= 1),
            $"quads={smooth.SubQuads}, tris={smooth.Mesh.TriangleCount}");
        check("B5-ShellContour Stepped: chế độ phân bậc 8 mức lượng tử hóa giá trị t hợp lệ",
            stepped.SubQuads == smooth.SubQuads && stepped.VertexT.Distinct().Count() <= 9,
            $"distinct={stepped.VertexT.Distinct().Count()}");
        Vec3 mid = ShellContourBuilder.Bilinear(Vec3.Zero, new Vec3(2, 0, 0), new Vec3(2, 4, 0), new Vec3(0, 4, 0), 0.5, 0.5);
        check("B5-Bilinear: tâm ô chữ nhật (0.5, 0.5) khớp chính xác trung bình 4 góc",
            Near(mid.X, 1) && Near(mid.Y, 2), mid.ToString());

        Console.WriteLine("== Chủ đề E (Tuyến): Sinh nhanh 5k–20k cấu kiện, MeshBatcher, FrustumCuller, SpatialChunks, CSV ==");
        var sw = Stopwatch.StartNew();
        StructuralModel m5k = MassiveModelFactory.CreatePreset5k();
        StructuralModel m10k = MassiveModelFactory.CreatePreset10k();
        StructuralModel m20k = MassiveModelFactory.CreatePreset20k();
        sw.Stop();
        check("E-MassiveModel: sinh chính xác 5.000 / 10.000 / 20.000 cấu kiện trong thời gian nhanh (< 2000 ms)",
            m5k.Elements.Count == 5000 && m10k.Elements.Count == 10000 && m20k.Elements.Count == 20000 && sw.ElapsedMilliseconds < 2000,
            $"5k={m5k.Elements.Count}, 10k={m10k.Elements.Count}, 20k={m20k.Elements.Count}, time={sw.ElapsedMilliseconds} ms");

        // MeshBatcher: gộp 189 cấu kiện nhà mẫu → giảm 189 mesh xuống 3 mesh (Cột/Dầm/Sàn), bảo toàn thể tích & 0 lỗi chiều cuốn
        var batched = MeshBatcher.BatchByKind(house.Elements);
        double volBatched = batched.Values.Sum(m => m.SignedVolume());
        int trisBatched = batched.Values.Sum(m => m.TriangleCount);
        int badWinding = batched.Values.Sum(m => m.CountWindingMismatch());
        check("E-MeshBatcher: gom 189 cấu kiện → 3 lưới vật liệu, bảo toàn tổng thể tích 199,53 m³, 2.268 tam giác, 0 lỗi chiều cuốn",
            batched.Count == 3 && Near(volBatched, 199.53, 1e-2) && trisBatched == 189 * 12 && badWinding == 0,
            $"groups={batched.Count}, V={volBatched:0.##}, tris={trisBatched}");

        // FrustumCuller: kiểm tra 6 mặt phẳng với các hộp bao trước mặt, sau lưng, lệch trái/phải và cắt biên
        var cam = new OrbitCamera { Target = Vec3.Zero, R = 20, Theta = -Math.PI / 2, Phi = 0, FovH = 60 }; // Eye=(0,-20,0), nhìn +Y
        FrustumPlane[] planes = FrustumCuller.ExtractPlanes(cam, 800, 600);
        check("E-FrustumCuller: hộp tại tâm nhìn (0,0,0) được GIỮ LẠI",
            FrustumCuller.IntersectsAabb(planes, new Vec3(-1, -1, -1), new Vec3(1, 1, 1)), "");
        check("E-FrustumCuller: hộp sau lưng camera (y = -30..-25) bị LOẠI BỎ",
            !FrustumCuller.IntersectsAabb(planes, new Vec3(-1, -30, -1), new Vec3(1, -25, 1)), "");
        check("E-FrustumCuller: hộp lệch xa bên phải (x = 40..45, y = 0..2) bị LOẠI BỎ",
            !FrustumCuller.IntersectsAabb(planes, new Vec3(40, 0, -1), new Vec3(45, 2, 1)), "");
        check("E-FrustumCuller: hộp cắt ngang biên khối nhìn vẫn được GIỮ LẠI",
            FrustumCuller.IntersectsAabb(planes, new Vec3(10, 0, -1), new Vec3(15, 2, 1)), "");

        // SpatialChunkIndex trên 5.000 cấu kiện: zoom cận cảnh nhìn ra góc (0,0,4) phải loại bỏ > 50% cấu kiện
        var index5k = SpatialChunkIndex.Build(m5k, cellsX: 3, cellsY: 3, storiesPerChunk: 2);
        var closeCam = new OrbitCamera { Target = new Vec3(6, 5, 4), R = 14, Theta = Math.PI / 4, Phi = 0.2, FovH = 60 };
        var visChunks = index5k.QueryVisible(closeCam, 800, 600);
        int visElems = visChunks.Sum(c => c.ElementCount);
        double culledPct = 100.0 * (index5k.TotalElements - visElems) / index5k.TotalElements;
        check("E-SpatialChunks + FrustumCulling (5.000 cấu kiện zoom cận góc): loại bỏ > 50% cấu kiện ngoài khối nhìn",
            index5k.TotalElements == 5000 && culledPct > 50.0,
            $"chunks={visChunks.Count}/{index5k.Chunks.Count}, vis={visElems}/5000, culled={culledPct:0.0}%");

        // Xuất CSV Benchmark
        string csv = BenchmarkModels.ToCsv(new[]
        {
            new BenchmarkRow("Baseline", 10000, 10000, 0, 10000, 120000, 850.5, 14.2, 70.4, 180.0),
            new BenchmarkRow("Batching + Freeze + FrustumCulling", 10000, 4200, 58.0, 18, 50400, 120.1, 60.0, 16.6, 62.5)
        });
        check("E-BenchmarkCSV: xuất đủ tiêu đề và các dòng cấu hình",
            csv.StartsWith("CauHinh,TongCauKien") && csv.Contains("FrustumCulling"), $"len={csv.Length}");

        // Kiểm chứng nạp chuyenvi.csv thật trong Tuyen/Etabs/chuyenvi.csv
        string csvPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Etabs", "chuyenvi.csv"));
        if (File.Exists(csvPath))
        {
            var realField = DisplacementField.LoadCsv(csvPath, house, out int unmatched);
            check("DT-CSV thực nghiệm (Tuyen/Etabs/chuyenvi.csv): khớp 80/80 nút, unmatched = 0",
                realField.Count == 80 && unmatched == 0 && !realField.IsSynthetic,
                $"count={realField.Count}, unmatched={unmatched}");
        }
    }
}
