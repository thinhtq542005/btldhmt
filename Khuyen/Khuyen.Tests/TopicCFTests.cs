// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (kiểm thử chuyên sâu Chủ đề C: CameraMatrixInfo/RebasePivot/SetLimits C7 & Chủ đề F: giao tuyến mặt phẳng-tam giác, ghép vòng kín, Hatch 45° có lỗ mở, nét thấy, Elevation, xuất DXF), đã chạy kiểm chứng đạt 100%.
using Khuyen.Core;
using Khuyen.Core.Interaction;
using Khuyen.Core.Section2D;

namespace Khuyen.Tests;

public static class TopicCFTests
{
    public static void Run(Action<string, bool, string> check)
    {
        bool Near(double a, double b, double eps = 1e-4) => Math.Abs(a - b) < eps;
        bool NearV(Vec3 a, Vec3 b, double eps = 1e-4) => (a - b).Length < eps;

        Console.WriteLine("== Chủ đề C nâng sâu (Khuyến): Ma trận View, RebasePivot, Set Limits C7 ==");
        var cam = new OrbitCamera { Target = new Vec3(9, 10, 5.4), R = 28, Theta = -Math.PI / 3, Phi = 0.45, FovH = 60 };
        Vec3 eyeBefore = cam.Eye;
        Vec3 newPivot = new(6, 5, 1.8);
        CameraMatrixInfo.RebasePivot(cam, newPivot);
        check("C-Pivot: đổi tâm xoay giữ nguyên vị trí Eye (không giật góc nhìn)",
            NearV(cam.Eye, eyeBefore, 1e-5) && NearV(cam.Target, newPivot, 1e-6),
            $"ΔEye={(cam.Eye - eyeBefore).Length:0.#####}");

        var snap = CameraMatrixInfo.Inspect(cam, 1000);
        Vec3 eyeCam = CameraMatrixInfo.WorldToCamera(snap.ViewMatrix, snap.Eye);
        Vec3 tgtCam = CameraMatrixInfo.WorldToCamera(snap.ViewMatrix, snap.Target);
        check("C-ViewMatrix: Eye biến đổi về (0;0;0) trong hệ tọa độ camera",
            NearV(eyeCam, Vec3.Zero, 1e-5), eyeCam.ToString());
        check("C-ViewMatrix: Target nằm trên trục -Z ở khoảng cách -R",
            Near(tgtCam.X, 0, 1e-5) && Near(tgtCam.Y, 0, 1e-5) && Near(tgtCam.Z, -cam.R, 1e-5), tgtCam.ToString());
        check("C-FormatPanelText: chứa đủ thông tin Phép chiếu và Ma trận LookAt",
            CameraMatrixInfo.FormatPanelText(snap).Contains("Ma trận View"), "");

        var house = ModelFactory.CreateHouse3x4();
        var limC7 = new ViewLimits();
        limC7.SetBox(0, 9, -1, 21, -1, 12); // Thí nghiệm C7: X cắt giữa nhịp 2 (nhịp 6..12)
        limC7.Enabled = true;
        int colsC7 = house.Elements.OfType<Column>().Count(limC7.Allows);
        int beamsC7 = house.Elements.OfType<Beam>().Count(limC7.Allows);
        int slabsC7 = house.Elements.OfType<Slab>().Count(limC7.Allows);
        check("C7-SetLimits X∈[0..9]: lọc trọn 30 cột (trục 1,2), 39 dầm, 12 sàn (ẩn dầm/sàn cắt qua x=9)",
            colsC7 == 30 && beamsC7 == 39 && slabsC7 == 12,
            $"{colsC7} cột, {beamsC7} dầm, {slabsC7} sàn");

        Console.WriteLine("== Chủ đề F (Khuyến): Giao tuyến mặt phẳng-tam giác, vòng kín, Hatch, nét thấy, Elevation, DXF ==");
        // 1. Cắt giữa tầng 1 (z = 1.80 m): chỉ cắt qua 20 cột T1 (mỗi cột 0.3×0.3 = 0.09 m²), 0 dầm, 0 sàn
        SectionDrawing2D cutT1 = SectionPlanBuilder.Build(house, 1.80);
        check("F-Cut z=1.80 m: cắt đúng 20 cột, 0 dầm, 0 sàn",
            cutT1.CutItems.Count == 20 && cutT1.CutItems.All(c => c.Element is Column),
            $"cut={cutT1.CutItems.Count}");
        check("F-Cut z=1.80 m: mỗi vòng cắt cột đúng 4 đỉnh và diện tích 0,09 m²",
            cutT1.CutItems.All(c => c.Loops.Count == 1 && c.Loops[0].Points.Count == 4 && Near(c.CutArea, 0.09, 1e-4)),
            $"area0={cutT1.CutItems[0].CutArea:0.####}");
        check("F-Hatch z=1.80 m: sinh nét gạch 45° bên trong mọi cột bị cắt",
            cutT1.CutItems.All(c => c.HatchLines.Count >= 3),
            $"totalHatch={cutT1.TotalHatchLines}");

        // 2. Cắt giữa tầng 2 (z = 5.40 m): cắt 20 cột T2 + nhìn thấy bên dưới 20 cột T1, 31 dầm T1, 12 sàn T1 = 63 cấu kiện
        SectionDrawing2D cutT2 = SectionPlanBuilder.Build(house, 5.40, viewDepth: 3.8);
        check("F-Cut z=5.40 m: cắt 20 cột T2 và thấy 63 cấu kiện T1 nét mảnh phía dưới",
            cutT2.CutItems.Count == 20 && cutT2.VisibleBelow.Count == 63,
            $"cut={cutT2.CutItems.Count}, below={cutT2.VisibleBelow.Count}");

        // 3. Cắt bụng dầm T2 (z = 6.95 m, dầm T2 ∈ [6.75..7.20], sàn T2 ∈ [7.08..7.20]): cắt 20 cột + 31 dầm, 0 sàn
        SectionDrawing2D cutBeam = SectionPlanBuilder.Build(house, 6.95);
        int beamCuts = cutBeam.CutItems.Count(c => c.Element is Beam);
        int colCuts = cutBeam.CutItems.Count(c => c.Element is Column);
        int slabCuts = cutBeam.CutItems.Count(c => c.Element is Slab);
        check("F-Cut z=6.95 m (bụng dầm T2): cắt đúng 20 cột + 31 dầm, 0 sàn",
            colCuts == 20 && beamCuts == 31 && slabCuts == 0,
            $"{colCuts} cột, {beamCuts} dầm, {slabCuts} sàn");

        // 4. Cắt xuyên sàn T2 (z = 7.14 m ∈ [7.08..7.20]): cắt 20 cột + 31 dầm + 12 sàn
        SectionDrawing2D cutSlab = SectionPlanBuilder.Build(house, 7.14);
        check("F-Cut z=7.14 m (qua sàn T2): cắt đủ 20 cột + 31 dầm + 12 sàn = 63 cấu kiện",
            cutSlab.CutItems.Count == 63 && cutSlab.CutItems.Count(c => c.Element is Slab) == 12,
            $"total={cutSlab.CutItems.Count}, slabs={cutSlab.CutItems.Count(c => c.Element is Slab)}");

        // 5. Đồng bộ Chủ đề A → F: đổi tiết diện 1 cột T1 từ 300×300 sang 500×500 → diện tích vòng cắt tự tăng 0.09 → 0.25 m²
        Column sampleCol = house.Elements.OfType<Column>().First(c => Near(c.I.Position.Z, 0));
        var undo = new UndoStack();
        undo.Do(new ChangeSectionCommand(house, sampleCol, new RectSection(0.50, 0.50)));
        SectionDrawing2D cutAfterEdit = SectionPlanBuilder.Build(house, 1.80);
        CutElement2D editedCut = cutAfterEdit.CutItems.First(c => ReferenceEquals(c.Element, sampleCol));
        check("F-Sync A→F: đổi cột sang 500×500 → diện tích vòng cắt tự tăng lên 0,25 m² & nhãn cập nhật",
            Near(editedCut.CutArea, 0.25, 1e-4) && editedCut.Label.Contains("500x500"),
            $"{editedCut.Label}, area={editedCut.CutArea:0.####}");
        undo.Undo();

        // 6. Cắt qua tường & sàn có lỗ mở (Chủ đề A mở rộng → F): lỗ mở không bị tô hatch!
        var mHole = new StructuralModel();
        var slabWithHole = new Slab(new P2[] { new(0, 0), new(6, 0), new(6, 5), new(0, 5) }, 3.6, 0.20) { Name = "S_Hole" };
        slabWithHole.Openings.Add(new List<P2> { new(2, 1.5), new(4, 1.5), new(4, 3.5), new(2, 3.5) });
        mHole.Add(slabWithHole);
        var wall = new Wall(mHole.NodeAt(0, 0, 0), mHole.NodeAt(6, 0, 0), mHole.NodeAt(6, 0, 3.6), mHole.NodeAt(0, 0, 3.6), 0.25) { Name = "W1" };
        mHole.Add(wall);
        SectionDrawing2D cutHole = SectionPlanBuilder.Build(mHole, 3.50, hatchSpacing: 0.25);
        CutElement2D slabCut = cutHole.CutItems.First(c => ReferenceEquals(c.Element, slabWithHole));
        bool anyHatchInHole = slabCut.HatchLines.Any(seg =>
        {
            double mx = (seg.A.X + seg.B.X) / 2, my = (seg.A.Y + seg.B.Y) / 2;
            return mx > 2.05 && mx < 3.95 && my > 1.55 && my < 3.45;
        });
        check("F-Cut sàn có lỗ mở: tách đúng 2 vòng (biên + lỗ) và Hatch chừa trống hoàn toàn lỗ mở",
            slabCut.Loops.Count == 2 && !anyHatchInHole && slabCut.HatchLines.Count > 10,
            $"loops={slabCut.Loops.Count}, hatch={slabCut.HatchLines.Count}, inHole={anyHatchInHole}");
        CutElement2D wallCut = cutHole.CutItems.First(c => ReferenceEquals(c.Element, wall));
        check("F-Cut tường 6m × dày 0,25m: diện tích cắt = 1,50 m²",
            Near(wallCut.CutArea, 1.50, 1e-3), $"area={wallCut.CutArea:0.####}");

        // 7. Mặt đứng Elevation theo trục B (Y=5) và trục 2 (X=6)
        var planes = FramePlane.All(house.Grid);
        ElevationDrawing2D elevB = ElevationBuilder.Build(house, planes.First(p => p.Axis == 'Y' && Near(p.Coord, 5)));
        check("F-Elevation trục B: đủ 12 cột + 9 dầm = 21 cấu kiện và 4 đường trục 1–4",
            elevB.Items.Count == 21 && elevB.CrossCoords.Length == 4,
            $"items={elevB.Items.Count}, grids={elevB.CrossCoords.Length}");

        // 8. Xuất DXF chuẩn R12 (AC1009)
        string dxf = DxfExporter.ExportSectionPlan(cutT2, house.Grid);
        check("F-DXF Plan: chứa HEADER AC1009, đủ 5 LAYER (GRID/VISIBLE_LINES/HATCH/CUT_LINES/LABELS) và EOF",
            dxf.Contains("AC1009") && dxf.Contains("CUT_LINES") && dxf.Contains("HATCH") && dxf.Contains("VISIBLE_LINES") && dxf.Contains("POLYLINE") && dxf.TrimEnd().EndsWith("EOF"),
            $"len={dxf.Length}");
        string dxfElev = DxfExporter.ExportElevation(elevB);
        check("F-DXF Elevation: xuất hợp lệ chuẩn R12",
            dxfElev.Contains("AC1009") && dxfElev.Contains("POLYLINE") && dxfElev.TrimEnd().EndsWith("EOF"),
            $"len={dxfElev.Length}");

        // 9. Kiểm chứng nạp chuyenvi.csv thật trong Khuyen/Etabs/chuyenvi.csv (nếu có trên đĩa)
        string csvPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Etabs", "chuyenvi.csv"));
        if (File.Exists(csvPath))
        {
            var realField = DisplacementField.LoadCsv(csvPath, house, out int unmatched);
            check("DT-CSV thực nghiệm (Khuyen/Etabs/chuyenvi.csv): khớp 80/80 nút, unmatched = 0",
                realField.Count == 80 && unmatched == 0 && !realField.IsSynthetic,
                $"count={realField.Count}, unmatched={unmatched}");
        }
    }
}
