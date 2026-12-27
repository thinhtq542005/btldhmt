// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: kiểm thử phần bổ sung của BTL (nhà mẫu, chuyển vị, màu, giới hạn hiển thị)
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp; các giá trị kỳ vọng (60 cột, 93 dầm, 36 sàn, thể tích 199,53 m³...) tính tay trước từ lưới và tiết diện.
using EtabsMini.Core;
using EtabsMini.Core.Interaction;

namespace EtabsMini.Tests;

public delegate void CheckFn(string name, bool ok, string detail = "");

public static partial class BtlTests
{
    private static bool Near(double a, double b, double eps = 1e-6) => Math.Abs(a - b) < eps;
    private static bool NearV(Vec3 a, Vec3 b, double eps = 1e-6) => (a - b).Length < eps;

    public static void Run(CheckFn check)
    {
        RunModel(check);
        RunInteraction(check);
        RunDrawing(check);
    }

    private static void RunModel(CheckFn check)
    {
        Console.WriteLine("== BTL: nhà mẫu 3 nhịp × 4 nhịp × 3 tầng ==");
        var house = ModelFactory.CreateHouse3x4();
        var sm = ModelFactory.Summarize(house);
        check("Nhà mẫu: 60 cột, 93 dầm, 36 sàn, 80 nút", sm.Columns == 60 && sm.Beams == 93 && sm.Slabs == 36 && sm.Nodes == 80,
              $"{sm.Columns}/{sm.Beams}/{sm.Slabs}/{sm.Nodes}");
        check("Thể tích: cột 19,44; dầm 50,49; sàn 129,6; tổng 199,53",
              Near(sm.VolumeColumns, 19.44) && Near(sm.VolumeBeams, 50.49) && Near(sm.VolumeSlabs, 129.6) && Near(sm.VolumeTotal, 199.53),
              sm.VolumeTotal.ToString("0.####"));
        check("Tên sàn không trùng", house.Elements.OfType<Slab>().Select(s => s.Name).Distinct().Count() == 36);
        bool allClosed = house.Elements.All(e => { var m = e.BuildMesh(); return m.CountWindingMismatch() == 0 && Near(m.SignedVolume(), e.Volume, 1e-6); });
        check("Mọi lưới của nhà mẫu kín, chiều cuốn đúng, thể tích lưới = thể tích công thức", allClosed);
        var (lo, hi) = house.Bounds();
        check("Hộp bao (0,0,0)–(18,20,10,8)", NearV(lo, Vec3.Zero) && NearV(hi, new Vec3(18, 20, 10.8)), $"{lo} {hi}");

        Console.WriteLine("== BTL: kích thước trên mặt bằng, hình dạng cấu kiện ==");
        var n0 = house.NodeAt(0, 0, 0); var n1 = house.NodeAt(0, 0, 3.6);
        var col = new Column(n0, n1, new RectSection(0.40, 0.50));
        var (sx, sy) = ElementInfo.ColumnPlanSize(col);
        check("Cột 400×500: kích thước mặt bằng (0,5; 0,4)", Near(sx, 0.5) && Near(sy, 0.4), $"({sx}; {sy})");
        var slab = house.Elements.OfType<Slab>().First();
        var (sp, closed) = ElementInfo.Shape(slab);
        check("Sàn: đa giác kín 4 điểm tại cao độ mặt trên", closed && sp.Length == 4 && sp.All(p => Near(p.Z, slab.Elevation)));
        var beam = house.Elements.OfType<Beam>().First();
        check("Dầm 220×450: bề rộng mặt bằng 0,22; Shape hở 2 điểm", Near(ElementInfo.BeamPlanWidth(beam), 0.22) && !ElementInfo.Shape(beam).Closed && ElementInfo.Shape(beam).Points.Length == 2);

        var dc = house.Elements.OfType<Column>().First(); var dm = ElementInfo.DisplayMesh(dc);
        check("DisplayMesh cột: ngắn hơn 1,5 cm, kín", Near(dm.SignedVolume(), dc.Section.Area * (dc.Length - ElementInfo.DisplayLift), 1e-9) && dm.CountWindingMismatch() == 0);
        var ds = house.Elements.OfType<Slab>().First(); var dsm = ElementInfo.DisplayMesh(ds);
        check("DisplayMesh sàn: mặt trên hạ 3 cm, dày không đổi", Near(dsm.Bounds().Max.Z, ds.Elevation - 0.03, 1e-9) && Near(dsm.SignedVolume(), ds.Volume, 1e-9));
        check("DisplayMesh dầm = lưới thật", ElementInfo.DisplayMesh(beam).Positions.SequenceEqual(beam.BuildMesh().Positions));

        Console.WriteLine("== BTL: hộp mảnh và gộp lưới ==");
        foreach (var (a, b) in new[] { (new Vec3(0, 0, 0), new Vec3(0, 0, 4)), (new Vec3(0, 0, 3), new Vec3(5, 0, 3)), (new Vec3(1, 1, 0), new Vec3(4, 5, 2)) })
        {
            var seg = MeshExtensions.Segment(a, b, 0.05);
            check($"Hộp mảnh {a}→{b}: kín, thể tích = 0,01·L", seg.CountWindingMismatch() == 0 && Near(seg.SignedVolume(), 0.01 * (b - a).Length, 1e-9), seg.SignedVolume().ToString("0.#####"));
        }
        var m1 = MeshExtensions.Segment(Vec3.Zero, new Vec3(0, 0, 1), 0.1); var m2 = MeshExtensions.Segment(new Vec3(2, 0, 0), new Vec3(2, 0, 1), 0.1);
        int v1 = m1.VertexCount, t1 = m1.Indices.Count;
        m1.Append(m2);
        check("Append: số đỉnh/chỉ số cộng dồn và chỉ số được dời", m1.VertexCount == 2 * v1 && m1.Indices.Count == 2 * t1 && m1.Indices.Skip(t1).Min() == v1);

        Console.WriteLine("== BTL: chuyển vị nút (số liệu mô phỏng, CSV) ==");
        var syn = DisplacementField.Synthetic(house);
        check("Mô phỏng: có đủ 80 nút, IsSynthetic", syn.Count == 80 && syn.IsSynthetic);
        check("Chân cột (z = 0): u = 0", house.Nodes.Where(n => n.Position.Z < 1e-6).All(n => syn.Magnitude(n) < 1e-12));
        double topUx = house.Nodes.Where(n => Near(n.Position.Z, 10.8)).Max(n => syn.Get(n).X);
        check("Mô phỏng: chuyển vị ngang đỉnh ≈ 30–40 mm", topUx > 0.028 && topUx < 0.045, (topUx * 1000).ToString("0.##") + " mm");
        var some = house.Nodes.First(n => n.Position.Z > 10);
        check("Hình biến dạng: k = 0 trùng hình gốc; k = 100 dời 100·u", NearV(syn.Deformed(some, 0), some.Position) && NearV(syn.Deformed(some, 100), some.Position + 100 * syn.Get(some)));
        check("MaxMagnitudeOf(sàn T3) = max |u| các nút tầng 3", Near(syn.MaxMagnitudeOf(house.Elements.OfType<Slab>().Last(), house),
              house.Nodes.Where(n => Near(n.Position.Z, 10.8) && n.Position.X >= 12 && n.Position.Y >= 15).Max(syn.Magnitude)));

        string csv = syn.ToCsv(house);
        var back = DisplacementField.FromCsv(csv, house, out int um);
        bool same = house.Nodes.All(n => NearV(back.Get(n), syn.Get(n), 1e-6));
        check("CSV: xuất rồi đọc lại khớp (sai số < 1e-6 m), không dòng lạc, IsSynthetic = false", same && um == 0 && !back.IsSynthetic, $"unmatched {um}");

        var semi = DisplacementField.FromCsv("X (m);Y (m);Z (m);Ux (mm);Uy (mm);Uz (mm)\r\n0;0;3,6;12,5;0;-1,5\r\n99;99;99;1;1;1\r\n", house, out int um2);
        var nA = house.NodeAt(0, 0, 3.6);
        check("CSV dấu ; và số thập phân dấu phẩy, đơn vị mm → m; dòng lạ đếm là unmatched", NearV(semi.Get(nA), new Vec3(0.0125, 0, -0.0015), 1e-9) && um2 == 1 && semi.Count == 1);
        var plain = DisplacementField.FromCsv("# ghi chú\nx,y,z,ux,uy,uz\n18,20,10.8,0.01,0.02,-0.03\n", house, out _);
        check("CSV đơn giản: bỏ dòng chú thích #, không cần hậu tố đơn vị", NearV(plain.Get(house.NodeAt(18, 20, 10.8)), new Vec3(0.01, 0.02, -0.03)));

        string Msg(string text) { try { DisplacementField.FromCsv(text, house, out _); return ""; } catch (InvalidDataException ex) { return ex.Message; } }
        check("CSV lỗi: thiếu cột Uz → báo thiếu cột", Msg("x,y,z,ux,uy\n0,0,0,0,0\n").Contains("thiếu cột"));
        check("CSV lỗi: không phải số → báo đúng dòng 3", Msg("x,y,z,ux,uy,uz\n0,0,0,0,0,0\n0,0,abc,0,0,0\n").Contains("Dòng 3"));
        check("CSV lỗi: không dòng nào khớp nút → báo lỗi", Msg("x,y,z,ux,uy,uz\n50,50,50,0,0,0\n").Contains("khớp"));
        check("CSV lỗi: tệp rỗng", Msg("   \n\n").Length > 0);

        Console.WriteLine("== BTL: khung phẳng ==");
        var planes = FramePlane.All(house.Grid);
        check("9 khung phẳng (5 trục chữ + 4 trục số)", planes.Count == 9 && planes.Count(p => p.Axis == 'Y') == 5);
        var fB = planes.First(p => p.Axis == 'Y' && p.Index == 1); var f2 = planes.First(p => p.Axis == 'X' && p.Index == 1);
        var mB = fB.Members(house); var m2m = f2.Members(house);
        check("Khung trục B: 12 cột + 9 dầm", mB.OfType<Column>().Count() == 12 && mB.OfType<Beam>().Count() == 9, $"{mB.OfType<Column>().Count()}+{mB.OfType<Beam>().Count()}");
        check("Khung trục 2: 15 cột + 12 dầm", m2m.OfType<Column>().Count() == 15 && m2m.OfType<Beam>().Count() == 12, $"{m2m.OfType<Column>().Count()}+{m2m.OfType<Beam>().Count()}");
        check("Khung phẳng bỏ chuyển vị ngoài mặt phẳng", NearV(fB.ProjectDisplacement(new Vec3(1, 2, 3)), new Vec3(1, 0, 3)) && NearV(f2.ProjectDisplacement(new Vec3(1, 2, 3)), new Vec3(0, 2, 3)));
        check("Nhãn khung", fB.Label.Contains("B") && f2.Label.Contains("2"), fB.Label);

        Console.WriteLine("== BTL: thang màu ==");
        check("Rainbow(0) xanh dương, Rainbow(1) đỏ", ColorMap.Rainbow(0) == ((byte)30, (byte)60, (byte)230) && ColorMap.Rainbow(1) == ((byte)220, (byte)30, (byte)30));
        check("Rainbow(1/3) xanh lá; (2/3) vàng", ColorMap.Rainbow(1.0 / 3) == ((byte)40, (byte)200, (byte)70) && ColorMap.Rainbow(2.0 / 3) == ((byte)250, (byte)220, (byte)40));
        check("Rainbow kẹp ngoài [0,1] và NaN", ColorMap.Rainbow(-5) == ColorMap.Rainbow(0) && ColorMap.Rainbow(7) == ColorMap.Rainbow(1) && ColorMap.Rainbow(double.NaN) == ColorMap.Rainbow(0));
        var mid = ColorMap.Rainbow(1.0 / 6);
        check("Rainbow(1/6) nằm giữa xanh dương và xanh lá", mid == ((byte)35, (byte)130, (byte)150), $"{mid}");
        check("Normalize: 5 trong [0,10] = 0,5; max = min → 0; kẹp", Near(ColorMap.Normalize(5, 0, 10), 0.5) && ColorMap.Normalize(3, 2, 2) == 0 && ColorMap.Normalize(20, 0, 10) == 1 && ColorMap.Normalize(-1, 0, 10) == 0);
        var rod = MeshExtensions.Segment(Vec3.Zero, new Vec3(0, 0, 4), 0.1);
        var tpar = ColorMap.VertexParameter(rod, Vec3.Zero, new Vec3(0, 0, 4), 0.2, 0.8);
        bool endsOk = true, inRange = tpar.All(t => t >= 0.2 - 1e-12 && t <= 0.8 + 1e-12);
        for (int k = 0; k < tpar.Length; k++) endsOk &= Near(tpar[k], 0.2 + 0.6 * (rod.Positions[k].Z / 4));
        check("VertexParameter: nội suy tuyến tính dọc thanh theo z, trong [tI, tJ]", endsOk && inRange);
        var tz = ColorMap.VertexParameter(rod, Vec3.Zero, Vec3.Zero, 0.3, 0.9);
        check("VertexParameter: thanh suy biến (I = J) không chia cho 0", tz.All(t => Near(t, 0.3)));

        Console.WriteLine("== BTL: giới hạn hiển thị (Set Limits) ==");
        var vl = new ViewLimits();
        check("Tắt giới hạn: hiện tất cả", house.Elements.All(vl.Allows));
        vl.Enabled = true; vl.SetBox(-1, 19, -1, 21, 3.6, 7.2);
        var shown = house.Elements.Where(vl.Allows).ToList();
        check("Z ∈ [3,6; 7,2]: 20 cột, 62 dầm, 24 sàn (lọc đối tượng, không cắt hình)",
              shown.OfType<Column>().Count() == 20 && shown.OfType<Beam>().Count() == 62 && shown.OfType<Slab>().Count() == 24,
              $"{shown.OfType<Column>().Count()}/{shown.OfType<Beam>().Count()}/{shown.OfType<Slab>().Count()}");
        vl.SetBox(0, 6, 0, 5, 0, 10.8);
        shown = house.Elements.Where(vl.Allows).ToList();
        check("Hộp x ∈ [0,6], y ∈ [0,5]: 12 cột, 12 dầm, 3 sàn", shown.OfType<Column>().Count() == 12 && shown.OfType<Beam>().Count() == 12 && shown.OfType<Slab>().Count() == 3,
              $"{shown.OfType<Column>().Count()}/{shown.OfType<Beam>().Count()}/{shown.OfType<Slab>().Count()}");
        vl.SetBox(2, 9, 0, 5, 0, 10.8);
        check("Cấu kiện chỉ nằm một phần trong hộp bị ẩn hẳn (không cắt cụt)", house.Elements.Where(vl.Allows).All(e => ElementInfo.Shape(e).Points.All(p => p.X >= 2 - 1e-3 && p.X <= 9 + 1e-3)));
        vl.SetBox(9, 1, 8, 2, 7, 3);
        check("SetBox tự sắp xếp min/max", vl.XMin == 1 && vl.XMax == 9 && vl.YMin == 2 && vl.YMax == 8 && vl.ZMin == 3 && vl.ZMax == 7);
        vl.ResetTo(house);
        check("ResetTo: hiện lại mọi cấu kiện", house.Elements.All(vl.Allows));

        Console.WriteLine("== BTL: lệnh gộp (Batch) ==");
        var undo = new UndoStack();
        var cols = house.Elements.OfType<Column>().ToList();
        var batch = new BatchCommand(cols.Select(c => (IUndoableCommand)new ChangeSectionCommand(house, c, new RectSection(0.40, 0.50))));
        int changed = 0; house.ElementChanged += _ => changed++;
        undo.Do(batch);
        check("Batch: đổi 60 cột sang 400×500 → tổng thể tích 223,29", Near(house.TotalVolume, 223.29, 1e-6) && changed == 60, $"{house.TotalVolume:0.####}, sự kiện {changed}");
        undo.Undo();
        check("Undo một lần trả cả 60 cột về 300×300 → 199,53", Near(house.TotalVolume, 199.53, 1e-6));
        undo.Redo();
        check("Redo áp lại → 223,29", Near(house.TotalVolume, 223.29, 1e-6));
        undo.Undo();
    }
}
