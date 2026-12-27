// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (kiểm thử phần dựng hình: tường, sàn, lỗ, bắt điểm, sao chép, sửa lưới/tầng, lưu/mở), đã sửa: chạy và đạt trên .NET SDK 8.
using EtabsMini.Core;
using EtabsMini.Core.Drawing;
using EtabsMini.Core.Interaction;
using EtabsMini.Core.IO;
namespace EtabsMini.Tests;

public static partial class BtlTests
{
    private static string Counts(StructuralModel m) { var s = ModelFactory.Summarize(m); return $"{s.Columns}/{s.Beams}/{s.Walls}/{s.Slabs}/{s.Nodes}"; }
    private static StructuralModel Empty() => ModelFactory.CreateNew(4, 5, 6, 5, 3, 3.6, withFrame: false);
    private static P2 P(double x, double y) => new(x, y);
    /// <summary>Lưới đúng: thể tích có dấu bằng thể tích tính theo công thức và không tam giác nào cuốn ngược pháp tuyến.</summary>
    private static bool Solid(StructuralElement e, double tol = 1e-6) { var g = e.BuildMesh(); return Math.Abs(g.SignedVolume() - e.Volume) < tol && g.CountWindingMismatch() == 0; }

    private static void RunDrawing(CheckFn check)
    {
        Console.WriteLine("== BTL: tường ==");
        var m = Empty(); var undo = new UndoStack(); var set = new DrawSettings(); var b = new ElementBuilder(m, set); var c = new DrawController(b);
        EditOutcome Do(EditOutcome r) { if (r?.Command != null) undo.Do(r.Command); return r; }
        EditOutcome Click(double x, double y, double z = 3.6) => Do(c.Click(P(x, y), P(x, y), 0.5, z));

        check("Mô hình mới chỉ có lưới: 0 cấu kiện, hộp bao lấy theo lưới", m.Elements.Count == 0 && NearV(m.Bounds().Max, new Vec3(18, 20, 10.8)));
        c.SetTool(DrawTool.Wall);
        check("Tường: bấm điểm đầu chưa tạo gì", Click(0, 0) == null && m.Elements.Count == 0 && m.Nodes.Count == 0);
        var w = Click(6, 0).Affected[0] as Wall;
        check("Tường: bấm điểm cuối → cao đúng 1 tầng, 4 nút", w != null && Near(w.Length, 6) && Near(w.Height, 3.6) && Near(w.I.Position.Z, 0) && m.Nodes.Count == 4);
        check("Tường: V = L·H·t = 6 × 3,6 × 0,2 = 4,32 m³, lưới kín, pháp tuyến đúng", Near(w.Volume, 4.32) && Solid(w));
        var dmw = ElementInfo.DisplayMesh(w); check("Lưới hiển thị của tường: kín, thấp hơn đỉnh thật 4,5 cm", dmw.CountWindingMismatch() == 0 && Near(dmw.Bounds().Max.Z, 3.555) && Near(dmw.Bounds().Min.Z, 0));
        c.Blocked = "sai số"; check("Ô kích thước sai: lệnh vẽ bị khóa, báo lý do", c.Click(P(0, 0), P(0, 0), 0.5, 3.6).Message == "sai số" && !c.Started); c.Blocked = null;
        Click(0, 0); check("Tường trùng vị trí bị từ chối", !Click(6, 0).Ok && m.Elements.Count == 1);
        Click(6, 0); check("Vẽ ngược chiều cũng là trùng", !Click(0, 0).Ok);
        Click(3, 3); check("Hai điểm trùng nhau: báo lỗi", !Click(3, 3).Ok);
        undo.Undo(); check("Undo tường: hết cấu kiện và hết nút", m.Elements.Count == 0 && m.Nodes.Count == 0);
        undo.Redo(); check("Redo tường: đủ lại", m.Elements.Count == 1 && m.Nodes.Count == 4);
        set.AllStories = true;
        Click(0, 5); var r3 = Click(6, 10);
        check("Một lần cho mọi tầng: 3 tường xiên chồng nhau, dùng chung nút (8 nút mới)", r3.Affected.Count == 3 && m.Nodes.Count == 12 && r3.Affected.All(e => Solid(e)), Counts(m));
        undo.Undo(); check("Cả 3 tường là một bước Undo", m.Elements.Count == 1);
        c.SetTool(DrawTool.WallOnGrid);
        var rg = Do(c.Click(P(6.2, 7), P(6, 7), 0.5, 7.2));
        check("Bấm gần trục 2 giữa B–C: tường từ (6;5) đến (6;10) ở 3 tầng", rg.Affected.Count == 3 && ((Wall)rg.Affected[0]).I.Position.X == 6 && Near(((Wall)rg.Affected[0]).Length, 5));
        check("Bấm giữa ô (xa mọi trục): báo lỗi", !c.Click(P(3, 2.5), P(3, 2.5), 0.5, 3.6).Ok);
        check("Tường hiện trên mặt bằng tầng chứa đỉnh tường", PlanQuery.AtLevel(m, 7.2).OfType<Wall>().Count() == 1 && PlanQuery.AtLevel(m, 3.6).OfType<Wall>().Count() == 2);
        check("Chọn tường trên mặt bằng", PlanQuery.Pick(m.Elements, 6.05, 7, 0.01) is Wall && PlanQuery.Pick(m.Elements, 6.5, 7, 0.01) == null);
        check("Khung Window/Crossing nhận tường", SelectionBox.SelectPlan(m.Elements, 5, 4, 7, 11, false).Count == 3 && SelectionBox.SelectPlan(m.Elements, 5, 6, 7, 8, false).Count == 0 && SelectionBox.SelectPlan(m.Elements, 5, 6, 7, 8, true).Count == 3);
        var ray = new Ray(new Vec3(3, -10, 1.8), new Vec3(0, 1, 0));
        check("Tia chuột 3D trúng tường", CameraTools.PickHit(ray, m.Elements.Select(e => (e, e.BuildMesh()))).Element is Wall);

        Console.WriteLine("== BTL: cột, dầm ==");
        m = Empty(); undo.Clear(); b = new ElementBuilder(m, set); c = new DrawController(b); set.AllStories = false;
        c.SetTool(DrawTool.Column);
        var col = Click(6, 5, 7.2).Affected[0] as Column;
        check("Cột: một lần bấm, từ mức dưới (3,6) lên mức đang xem (7,2)", Near(col.I.Position.Z, 3.6) && Near(col.J.Position.Z, 7.2) && col.Name == "C1");
        set.AllStories = true;
        var cr = Click(6, 5, 7.2);
        check("Cột mọi tầng: bỏ qua tầng đã có, tạo 2 cột, tổng 4 nút", cr.Affected.Count == 2 && cr.Message.Contains("Bỏ qua 1") && m.Nodes.Count == 4, cr.Message);
        check("Tên không trùng", m.Elements.Select(e => e.Name).Distinct().Count() == 3);
        c.SetTool(DrawTool.Beam); Click(0, 5, 3.6); Click(6, 5, 3.6);
        check("Dầm mọi tầng: 3 dầm, đầu dầm dùng chung nút với cột", m.Elements.OfType<Beam>().Count() == 3 && m.Nodes.Count == 7, Counts(m));
        for (int k = 0; k < 3; k++) undo.Undo();
        check("Undo hết: mô hình trống", m.Elements.Count == 0 && m.Nodes.Count == 0);
        for (int k = 0; k < 3; k++) undo.Redo();
        check("Redo hết: nút vẫn dùng chung (7 nút)", m.Elements.Count == 6 && m.Nodes.Count == 7, Counts(m));

        Console.WriteLine("== BTL: sàn và lỗ sàn ==");
        m = Empty(); undo.Clear(); b = new ElementBuilder(m, set); c = new DrawController(b); set.AllStories = false;
        c.SetTool(DrawTool.SlabPolygon);
        foreach (var (x, y) in new[] { (0.0, 0.0), (12, 0), (12, 5), (6, 5), (6, 10), (0, 10) }) Click(x, y);
        Click(0, 10);
        check("Sàn đa giác: bấm hai lần cùng điểm không thêm đỉnh thừa", c.Points.Count == 6);
        var ls = Click(0, 0).Affected[0] as Slab;                                                   // bấm lại điểm đầu
        check("Sàn chữ L khép kín khi bấm lại điểm đầu: 90 m²", Near(ls.Area, 90) && Solid(ls), ls.Area.ToString("0.##"));
        Click(12, 10); Click(18, 10); check("Đa giác 2 điểm: báo lỗi", !c.Finish(3.6).Ok);
        foreach (var (x, y) in new[] { (12.0, 10.0), (18, 15), (18, 10), (12, 15) }) Click(x, y);
        check("Đa giác tự cắt (hình nơ): báo lỗi", !c.Finish(3.6).Ok && m.Elements.Count == 1);
        c.SetTool(DrawTool.SlabRect); Click(18, 20, 3.6); var sr = Click(12, 10).Affected[0] as Slab;
        check("Sàn chữ nhật: bấm hai góc bất kỳ, 6 × 10 = 60 m²", Near(sr.Area, 60) && Solid(sr));
        Click(9, 0); var ov = Click(18, 5);
        check("Sàn chồng lên sàn đã có: vẫn vẽ nhưng cảnh báo 15 m²", ov.Ok && ov.Message.Contains("15 m²"), ov.Message); undo.Undo();
        c.SetTool(DrawTool.SlabBay); set.AllStories = true;
        var bay = Click(3, 17, 3.6);
        check("Bấm một ô lưới: sàn 6 × 5 ở cả 3 tầng", bay.Affected.Count == 3 && bay.Affected.Cast<Slab>().All(s => Near(s.Area, 30)));
        check("Bấm lại ô đã có sàn: báo lỗi", !Click(3, 17).Ok);
        check("Ô nằm trong sàn chữ L: chỉ tạo ở 2 tầng còn trống", Click(3, 2).Affected.Count == 2);
        check("Bấm ngoài lưới: báo lỗi", !Click(-3, 2).Ok);

        c.SetTool(DrawTool.OpeningRect); set.AllStories = false;
        Click(1, 1); var op = Click(3, 4);
        check("Khoét lỗ 2 × 3 m: diện tích sàn 90 → 84, lưới vẫn kín", op.Ok && Near(ls.Area, 84) && Solid(ls), op.Message);
        check("Bấm trong lỗ không trúng sàn; ngoài lỗ thì trúng", PlanQuery.Pick(new[] { ls }, 2, 2, 0) == null && PlanQuery.Pick(new[] { ls }, 5, 2, 0) == ls);
        check("Tia thẳng đứng qua lỗ không trúng sàn", !Picking.HitMesh(new Ray(new Vec3(2, 2, 9), new Vec3(0, 0, -1)), ls.BuildMesh(), out _) && Picking.HitMesh(new Ray(new Vec3(5, 2, 9), new Vec3(0, 0, -1)), ls.BuildMesh(), out _));
        Click(2, 2); check("Lỗ chồng lên lỗ cũ: báo lỗi", !Click(5, 4.5).Ok);
        Click(5, 4); check("Lỗ vượt ra ngoài sàn chữ L: báo lỗi", !Click(8, 7).Ok);
        Click(0, 0); check("Lỗ chiếm hết tấm sàn hoặc trùm nhiều sàn: báo lỗi", !Click(18, 20).Ok);
        Click(4, 0); check("Lỗ chạm mép sàn vẫn được, lưới đúng", Click(6, 2).Ok && Near(ls.Area, 80) && Solid(ls));
        c.SetTool(DrawTool.OpeningPolygon); Click(7, 1); Click(10, 1); Click(8.5, 3.5);
        check("Lỗ tam giác: kết thúc bằng Enter", Do(c.Finish(3.6)).Ok && Near(ls.Area, 76.25) && ls.Openings.Count == 3 && Solid(ls), ls.Area.ToString("0.###"));
        undo.Undo(); undo.Undo(); undo.Undo();
        check("Undo 3 lần: hết lỗ, trở lại 90 m²", Near(ls.Area, 90) && ls.Openings.Count == 0);
        undo.Redo(); check("Redo lỗ", Near(ls.Area, 84));
        undo.Do(new ChangeThicknessCommand(m, ls, 0.2)); check("Đổi chiều dày sàn 120 → 200", Near(ls.Volume, 16.8)); undo.Undo(); check("Undo chiều dày", Near(ls.Thickness, 0.12));

        var rnd = new Random(7); int bad = 0;
        for (int t = 0; t < 300; t++)
        {
            int n = rnd.Next(3, 9); var poly = new List<P2>();
            for (int k = 0; k < n; k++) { double a = 2 * Math.PI * (k + 0.8 * rnd.NextDouble()) / n, r = 4 + 6 * rnd.NextDouble(); poly.Add(P(r * Math.Cos(a), r * Math.Sin(a))); }
            if (!PolygonRegion.IsSimple(poly)) continue;
            var s = new Slab(poly, 3.6, 0.15);
            for (int o = 0; o < 4; o++)
            {
                double x = 8 * rnd.NextDouble() - 4, y = 8 * rnd.NextDouble() - 4, q = 0.3 + rnd.NextDouble(); var hole = new List<P2> { P(x, y), P(x + q, y + 0.1), P(x + q / 2, y + q) };
                var loops = new List<IReadOnlyList<P2>> { poly, hole }; loops.AddRange(s.Openings);
                double ar = Math.Abs(EarClipper.SignedArea(hole));
                if (PolygonRegion.Area(loops, f => f[0] && f[1] && !f.Skip(2).Any(v => v)) > ar - 1e-9) s.Openings.Add(hole);
            }
            if (!Solid(s, 1e-7)) bad++;
        }
        check("300 sàn ngẫu nhiên có lỗ: thể tích lưới = diện tích × chiều dày", bad == 0, bad + " ca sai");
        check("Diện tích chung của hai hình vuông lệch nhau nửa cạnh", Near(PolygonRegion.OverlapArea(DrawController.Rect(P(0, 0), P(4, 4)), DrawController.Rect(P(2, 2), P(6, 6))), 4));

        Console.WriteLine("== BTL: bắt điểm ==");
        var g = m.Grid; var pts = new[] { P(7.5, 5.0), P(6.1, 5.1) };
        check("Gần nút lưới: ưu tiên nút lưới hơn đầu cấu kiện", PlanSnap.Find(g, pts, 6.12, 5.12, 0.3) == new SnapResult(6, 5, SnapKind.GridPoint));
        check("Gần đầu cấu kiện", PlanSnap.Find(g, pts, 7.6, 5.1, 0.3) == new SnapResult(7.5, 5, SnapKind.ElementPoint));
        check("Gần đường trục: chiếu lên trục, tọa độ kia làm tròn 5 cm", PlanSnap.Find(g, pts, 6.1, 7.52, 0.3) == new SnapResult(6, 7.5, SnapKind.GridLine));
        check("Điểm tự do: làm tròn 5 cm", PlanSnap.Find(g, pts, 2.98, 2.53, 0.3) == new SnapResult(3, 2.55, SnapKind.None));

        Console.WriteLine("== BTL: sao chép, di chuyển ==");
        m = Empty(); undo.Clear(); b = new ElementBuilder(m, set); c = new DrawController(b); set.AllStories = false;
        c.SetTool(DrawTool.Wall); Click(0, 0); Click(6, 0); c.SetTool(DrawTool.Column); Click(0, 0); c.SetTool(DrawTool.SlabBay); Click(3, 2); c.SetTool(DrawTool.OpeningRect); Click(1, 1); Click(2, 2);
        var sel = m.Elements.ToList(); double v0 = m.TotalVolume;
        check("Sao chép 2 bản theo Y 5 m: 3 → 9 cấu kiện", Do(EditTools.Copy(m, sel, 0, 5, 2)).Ok && m.Elements.Count == 9 && Near(m.TotalVolume, 3 * v0));
        check("Bản sao của sàn có cả lỗ, dời đúng chỗ", m.Elements.OfType<Slab>().Any(s => s.Openings.Count == 1 && Near(s.Openings[0].Min(p => p.Y), 6)));
        check("Sao chép lần nữa cùng khoảng dời: đã có hết, báo lỗi", !EditTools.Copy(m, sel, 0, 5, 1).Ok);
        undo.Undo(); check("Undo sao chép", m.Elements.Count == 3 && Near(m.TotalVolume, v0));
        check("Nhân lên mọi tầng: thêm 6", Do(EditTools.CopyToStories(m, sel, m.Stories)).Affected.Count == 6 && m.Elements.OfType<Wall>().Select(k => k.I.Position.Z).OrderBy(k => k).SequenceEqual(new[] { 0, 3.6, 7.2 }), Counts(m));
        undo.Undo();
        var mv = Do(EditTools.Move(m, sel, 6, 5));
        check("Di chuyển: giữ tên, số lượng, thể tích; tọa độ dời (6; 5)", m.Elements.Count == 3 && Near(m.TotalVolume, v0) && mv.Affected.Select(e => e.Name).SequenceEqual(sel.Select(e => e.Name)) && NearV(((Wall)mv.Affected[0]).I.Position, new Vec3(6, 5, 0)));
        check("Di chuyển: nút cũ được dọn", m.Nodes.Count == 4, m.Nodes.Count.ToString());
        undo.Undo(); check("Undo di chuyển", NearV(((Wall)m.Elements.First(e => e is Wall)).I.Position, Vec3.Zero) && m.Nodes.Count == 4);
        check("dx = dy = 0: báo lỗi", !EditTools.Move(m, sel, 0, 0).Ok && !EditTools.Copy(m, sel, 0, 0, 1).Ok);
        c.SetTool(DrawTool.Measure); Click(0, 0); var ve = Click(6, 5);
        check("Đo khoảng dời bằng 2 điểm", ve.Vector is Vec3 vv && NearV(vv, new Vec3(6, 5, 0)) && ve.Command == null);

        Console.WriteLine("== BTL: sửa lưới và tầng ==");
        var h = ModelFactory.CreateHouse3x4(); undo.Clear();
        List<GridLineRow> RX(params double[] v) => v.Select((k, i) => new GridLineRow(i, k)).ToList();
        List<GridLineRow> ry = RX(0, 5, 10, 15, 20); List<StoryRow> rz = h.Stories.Select((s, i) => new StoryRow(i, s.Name, 3.6)).ToList();
        void Apply(ModelState st) => undo.Do(new ReplaceStateCommand(h, st));
        int ev = 0; h.StructureChanged += () => ev++;
        Apply(StructureEditor.Apply(h, RX(0, 6, 14, 20), ry, rz, true, false));
        check("Dời trục 3 từ 12 → 14, trục 4 → 20: cấu kiện đi theo, vẫn 60/93/0/36/80", Counts(h) == "60/93/0/36/80" && Near(h.Elements.OfType<Slab>().Sum(s => s.Area), 3 * 400) && h.Nodes.All(n => h.Grid.X.Contains(n.Position.X)), Counts(h));
        undo.Undo(); check("Undo sửa lưới: thể tích về 199,53, có sự kiện báo", Near(h.TotalVolume, 199.53, 1e-6) && h.Grid.X.SequenceEqual(new double[] { 0, 6, 12, 18 }) && ev == 2);
        Apply(StructureEditor.Apply(h, RX(0, 6, 14, 20), ry, rz, false, false));
        check("Không cho đi theo: chỉ lưới đổi, cấu kiện đứng yên", Near(h.TotalVolume, 199.53, 1e-6) && h.Grid.X[2] == 14); undo.Undo();
        Apply(StructureEditor.Apply(h, RX(0, 6, 12, 18).Append(new GridLineRow(null, 9)), ry, rz, true, false));
        check("Thêm trục x = 9: cấu kiện giữ nguyên, 5 trục tăng dần", h.Grid.X.SequenceEqual(new double[] { 0, 6, 9, 12, 18 }) && Counts(h) == "60/93/0/36/80"); undo.Undo();
        rz[0] = new StoryRow(0, "T1", 4.5);
        Apply(StructureEditor.Apply(h, RX(0, 6, 12, 18), ry, rz, true, false));
        check("Tầng 1 cao 4,5 m: tầng trên bị đẩy lên 11,7; cột T1 dài 4,5, cột T2 vẫn 3,6", Near(h.Stories[2].Elevation, 11.7) && h.Elements.OfType<Column>().Count(k => Near(k.Length, 4.5)) == 20 && h.Elements.OfType<Column>().Count(k => Near(k.Length, 3.6)) == 40); undo.Undo();
        rz = h.Stories.Select((s, i) => new StoryRow(i, s.Name, 3.6)).ToList(); rz.Add(new StoryRow(null, "T4", 3.3));
        Apply(StructureEditor.Apply(h, RX(0, 6, 12, 18), ry, rz, true, true));
        check("Thêm tầng 4, sao chép cấu kiện tầng dưới: 80/124/0/48/100", Counts(h) == "80/124/0/48/100" && Near(h.Stories[3].Elevation, 14.1) && h.Elements.Select(e => e.Name).Distinct().Count() == h.Elements.Count, Counts(h)); undo.Undo();
        rz = new List<StoryRow> { new(0, "T1", 3.6), new(null, "Lửng", 2.8), new(1, "T2", 3.6), new(2, "T3", 3.6) };
        Apply(StructureEditor.Apply(h, RX(0, 6, 12, 18), ry, rz, true, false));
        check("Chèn tầng lửng giữa T1 và T2: cột T2 vẫn cao 3,6 và nằm trên tầng lửng", h.Elements.OfType<Column>().All(k => Near(k.Length, 3.6)) && h.Elements.OfType<Column>().Any(k => Near(k.I.Position.Z, 6.4)) && PlanQuery.AtLevel(h, 6.4).Count == 0); undo.Undo();
        rz = new List<StoryRow> { new(0, "T1", 3.6), new(2, "T3", 3.6) };
        Apply(StructureEditor.Apply(h, RX(0, 6, 12, 18), ry, rz, true, false));
        check("Xóa T2: còn 40/62/0/24/60, T3 hạ xuống 7,2 và liền nút với T1", Counts(h) == "40/62/0/24/60" && Near(h.Bounds().Max.Z, 7.2), Counts(h)); undo.Undo();
        check("Undo hết: trở lại đúng nhà mẫu", Counts(h) == "60/93/0/36/80" && Near(h.TotalVolume, 199.53, 1e-6) && !undo.CanUndo);
        rz = h.Stories.Select((s, i) => new StoryRow(i, s.Name, 3.6)).ToList();
        string Err(Func<ModelState> f) { try { f(); return ""; } catch (ArgumentException ex) { return ex.Message; } }
        check("Lỗi: hai trục trùng tọa độ", Err(() => StructureEditor.Apply(h, RX(0, 6, 6, 18), ry, rz, false, false)).Contains("cách nhau"));
        check("Lỗi: dời trục vượt qua trục bên cạnh", Err(() => StructureEditor.Apply(h, RX(0, 13, 12, 18), ry, rz, true, false)).Contains("vượt qua"));
        check("Lỗi: chỉ còn 1 trục", Err(() => StructureEditor.Apply(h, RX(0), ry, rz, true, false)).Contains("từ 2"));
        check("Lỗi: tầng cao 0 m, tên tầng trùng, NaN", Err(() => StructureEditor.Apply(h, RX(0, 6), ry, new List<StoryRow> { new(0, "T1", 0) }, false, false)) != "" && Err(() => StructureEditor.Apply(h, RX(0, 6), ry, new List<StoryRow> { new(0, "A", 3), new(1, "A", 3) }, false, false)).Contains("trùng") && Err(() => StructureEditor.Apply(h, RX(0, double.NaN), ry, rz, false, false)) != "");

        Console.WriteLine("== BTL: lưu và mở mô hình ==");
        b = new ElementBuilder(h, set); set.WallThickness = 0.22;
        undo.Do(b.Wall(P(0, 0), P(6, 0), 3.6).Command); undo.Do(b.Opening(DrawController.Rect(P(1, 1), P(3, 4)), 7.2).Command);
        undo.Do(new ChangeSectionCommand(h, h.Elements.OfType<Beam>().First(), new ISectionShape(0.4, 0.2, 0.008, 0.013)));
        undo.Do(new ChangeSectionCommand(h, h.Elements.OfType<Column>().First(), new RectSection(0.3005, 0.4)));
        string text = ModelFile.ToText(h); var k2 = new StructuralModel(); k2.RestoreState(ModelFile.FromText(text));
        check("Lưu rồi mở: cùng số lượng, nút, thể tích", Counts(k2) == Counts(h) && Near(k2.TotalVolume, h.TotalVolume, 1e-9), Counts(k2));
        check("Mở rồi lưu lại: văn bản y hệt", ModelFile.ToText(k2) == text);
        var beam2 = b.Beam(P(3, 0), P(3, 5), 3.6); undo.Do(beam2.Command); var bk = new ElementBuilder(k2, set).Beam(P(3, 0), P(3, 5), 3.6); bk.Command.Execute();
        check("Vẽ tiếp sau khi mở: số hiệu nút không trùng", k2.Nodes.Select(n => n.Id).Distinct().Count() == k2.Nodes.Count);
        string path = Path.Combine(Path.GetTempPath(), "etabsmini_test" + ModelFile.Extension);
        ModelFile.Save(h, path); ModelFile.Save(h, path); check("Ghi đè tệp đã có, không để lại tệp tạm", ModelFile.Load(path).Elements.Length == h.Elements.Count && !File.Exists(path + ".tmp")); File.Delete(path);
        string Bad(string s) { try { ModelFile.FromText(s); return ""; } catch (InvalidDataException ex) { return ex.Message; } }
        check("Tệp hỏng: không phải JSON, sai loại, sai phiên bản", Bad("abc").Contains("JSON") && Bad("{}") != "" && Bad("null") != "" && Bad(text.Replace("\"version\": 1", "\"version\": 9")).Contains("phiên bản"));
        check("Tệp hỏng: thiếu điểm, thiếu chiều dày, loại lạ", Bad(text.Replace("\"id\": 1,", "\"id\": 9999,")).Contains("không có điểm") && Bad(text.Replace("\"thickness\": 0.22", "\"thickness\": 0")).Contains("chiều dày") && Bad(text.Replace("\"type\": \"wall\"", "\"type\": \"cầu thang\"")).Contains("không hiểu loại"));

        Console.WriteLine("== BTL: thao tác ngẫu nhiên rồi Undo/Redo hết ==");
        m = Empty(); undo.Clear(); b = new ElementBuilder(m, set); c = new DrawController(b); var tools = Enum.GetValues<DrawTool>(); int cmds = 0; bool okAll = true; var rr = new Random(3);
        void Try(EditOutcome o) { if (o?.Command == null) return; undo.Do(o.Command); cmds++; }
        for (int t = 0; t < 1500; t++)
        {
            set.AllStories = rr.Next(3) == 0; if (t % 6 == 0) c.SetTool(tools[rr.Next(tools.Length)]);
            double z = m.Stories[rr.Next(m.Stories.Count)].Elevation; P2 raw = P(18 * rr.NextDouble(), 20 * rr.NextDouble()); var sn = PlanSnap.Find(m.Grid, Array.Empty<P2>(), raw.X, raw.Y, 1.5);
            Try(c.Click(raw, P(sn.X, sn.Y), 1.0, z));
            if (t % 11 == 0) Try(c.Finish(z));
            if (t % 40 == 0 && m.Elements.Count > 3) { var pick = m.Elements.OrderBy(_ => rr.Next()).Take(3).ToList(); Try(EditTools.Move(m, pick, rr.Next(-3, 4), rr.Next(-3, 4))); }
            if (t % 97 == 0 && m.Elements.Count > 3) Try(new EditOutcome { Command = new RemoveElementCommand(m, m.Elements[rr.Next(m.Elements.Count)]) });
            if (t % 300 == 299) Try(new EditOutcome { Command = new ReplaceStateCommand(m, StructureEditor.Apply(m, m.Grid.X.Select((v, i) => new GridLineRow(i, v * 1.1)), m.Grid.Y.Select((v, i) => new GridLineRow(i, v)), m.Stories.Select((s, i) => new StoryRow(i, s.Name, 3.6)).ToList(), true, false)) });
        }
        string Snap() => string.Join("\n", m.Elements.Select(e => e.Name + e.TypeName + string.Join(";", ElementInfo.Shape(e).Points) + e.Volume.ToString("0.######")).OrderBy(s => s));
        string end = Snap(); int cnt = m.Elements.Count;
        okAll &= m.Elements.All(e => Solid(e, 1e-6)); check($"{cmds} lệnh, {cnt} cấu kiện: mọi lưới đều kín và đúng thể tích", okAll);
        bool nodesOk = m.Nodes.ToHashSet().SetEquals(m.Elements.SelectMany(e => e.Nodes)); check("Danh sách nút = đúng các nút đang được dùng", nodesOk);
        while (undo.CanUndo) undo.Undo(); check("Undo hết → mô hình trống", m.Elements.Count == 0 && m.Nodes.Count == 0);
        while (undo.CanRedo) undo.Redo(); check("Redo hết → y như trước", Snap() == end);
    }
}
