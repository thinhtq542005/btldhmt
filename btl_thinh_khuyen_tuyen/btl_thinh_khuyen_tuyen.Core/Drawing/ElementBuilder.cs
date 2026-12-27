// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (tạo cột, dầm, tường, sàn, lỗ sàn cho một tầng hoặc mọi tầng, có kiểm tra trùng và hợp lệ), đã kiểm chứng: Tests đếm cấu kiện tạo ra, ca trùng, ca lỗi, Undo.
namespace EtabsMini.Core.Drawing;

/// <summary>Thông số của cấu kiện sắp vẽ (như bảng Properties of Object của ETABS). Đơn vị mét.</summary>
public sealed class DrawSettings
{
    public double ColumnB { get; set; } = 0.30;
    public double ColumnH { get; set; } = 0.30;
    public double BeamB { get; set; } = 0.22;
    public double BeamH { get; set; } = 0.45;
    public double WallThickness { get; set; } = 0.20;
    public double SlabThickness { get; set; } = 0.12;
    /// <summary>Vẽ một lần cho mọi tầng (All Stories của ETABS) hay chỉ tầng đang xem (One Story).</summary>
    public bool AllStories { get; set; }
}

/// <summary>Kết quả một thao tác dựng hình: lệnh chờ thực hiện (đưa vào UndoStack) hoặc thông báo lỗi.</summary>
public sealed class EditOutcome
{
    public IUndoableCommand Command { get; init; }
    public IReadOnlyList<StructuralElement> Affected { get; init; } = Array.Empty<StructuralElement>();
    public string Message { get; init; } = "";
    public bool Ok => Command != null;
    /// <summary>Véc-tơ vừa đo bằng hai điểm (công cụ đo khoảng dời), không kèm lệnh.</summary>
    public Vec3? Vector { get; init; }
    public static EditOutcome Fail(string message) => new() { Message = message };
}

/// <summary>Đặt tên cấu kiện mới không trùng: C1, D2, W3, S4…</summary>
public sealed class NameSource
{
    private readonly HashSet<string> _used; private readonly Dictionary<string, int> _next = new();
    public NameSource(StructuralModel m) { _used = m.Elements.Select(e => e.Name).ToHashSet(); }
    public static string Prefix(StructuralElement e) => e switch { Column => "C", Beam => "D", Wall => "W", _ => "S" };
    public string Next(StructuralElement e)
    {
        string p = Prefix(e); int k = _next.GetValueOrDefault(p, 1);
        while (!_used.Add(p + k)) k++;
        _next[p] = k + 1; return p + k;
    }
}

/// <summary>Biến các điểm đã bấm trên mặt bằng thành cấu kiện. Không biết gì về giao diện.</summary>
public sealed class ElementBuilder
{
    private readonly StructuralModel _m;
    public DrawSettings Settings { get; }
    public ElementBuilder(StructuralModel m, DrawSettings settings) { _m = m; Settings = settings; }

    /// <summary>Các mức sàn sẽ vẽ: tầng đang xem hoặc mọi tầng (không gồm chân công trình z = 0).</summary>
    private List<double> Levels(double level)
        => Settings.AllStories ? _m.Stories.Select(s => s.Elevation).OrderBy(z => z).ToList() : new List<double> { level };

    /// <summary>Cột treo từ mức đang xem xuống mức ngay dưới.</summary>
    public EditOutcome Column(P2 p, double level) => Add(Levels(level).Select(z => (StructuralElement)new Column(
        Node(p, _m.ElevationBelow(z)), Node(p, z), new RectSection(Settings.ColumnB, Settings.ColumnH))), "cột");

    public EditOutcome Beam(P2 a, P2 b, double level)
    {
        if (Dist(a, b) < 0.05) return EditOutcome.Fail("Hai điểm trùng nhau: chưa tạo dầm.");
        return Add(Levels(level).Select(z => (StructuralElement)new Beam(Node(a, z), Node(b, z), new RectSection(Settings.BeamB, Settings.BeamH))), "dầm");
    }

    /// <summary>Tường cao đúng một tầng: chân ở mức ngay dưới, đỉnh ở mức đang xem.</summary>
    public EditOutcome Wall(P2 a, P2 b, double level)
    {
        if (Dist(a, b) < 0.05) return EditOutcome.Fail("Hai điểm trùng nhau: chưa tạo tường.");
        return Add(Levels(level).Select(z =>
        {
            double z0 = _m.ElevationBelow(z);
            return (StructuralElement)new Wall(Node(a, z0), Node(b, z0), Node(b, z), Node(a, z), Settings.WallThickness);
        }), "tường");
    }

    public EditOutcome Slab(IReadOnlyList<P2> boundary, double level)
    {
        string err = CheckPolygon(boundary, "sàn"); if (err != null) return EditOutcome.Fail(err);
        var levels = Levels(level);
        double over = levels.Sum(z => _m.Elements.OfType<Slab>().Where(s => Math.Abs(s.Elevation - z) < 1e-3).Sum(s => PolygonRegion.OverlapArea(s.Boundary, boundary)));
        var r = Add(levels.Select(z => (StructuralElement)new Slab(boundary, z, Settings.SlabThickness)), "sàn");
        if (!r.Ok || over < 1e-4) return r;
        return new EditOutcome { Command = r.Command, Affected = r.Affected, Message = r.Message + FormattableString.Invariant($" Lưu ý: chồng lên sàn đã có {over:0.##} m².") };
    }

    /// <summary>Sàn phủ kín một ô lưới; ô đã có sàn thì không tạo thêm.</summary>
    public EditOutcome SlabInBay(double x, double y, double level)
    {
        if (!Interaction.PlanSnap.GridBay(_m.Grid, x, y, out P2[] bay)) return EditOutcome.Fail("Hãy bấm vào bên trong một ô lưới.");
        var free = Levels(level).Where(z => !_m.Elements.OfType<Slab>().Any(s => Math.Abs(s.Elevation - z) < 1e-3 && PolygonRegion.OverlapArea(s.Boundary, bay) > 1e-4)).ToList();
        if (free.Count == 0) return EditOutcome.Fail("Ô lưới này đã có sàn.");
        return Add(free.Select(z => (StructuralElement)new Slab(bay, z, Settings.SlabThickness)), "sàn");
    }

    /// <summary>Tường trên một đoạn trục giữa hai trục kề nhau.</summary>
    public EditOutcome WallOnGrid(double x, double y, double tol, double level)
        => Interaction.PlanSnap.GridSegment(_m.Grid, x, y, tol, out P2 a, out P2 b) ? Wall(a, b, level) : EditOutcome.Fail("Hãy bấm gần một đoạn trục lưới (giữa hai nút lưới).");

    /// <summary>Khoét lỗ: lỗ phải nằm trọn trong phần còn đặc của một tấm sàn ở mỗi mức được chọn.</summary>
    public EditOutcome Opening(IReadOnlyList<P2> hole, double level)
    {
        string err = CheckPolygon(hole, "lỗ"); if (err != null) return EditOutcome.Fail(err);
        double area = Math.Abs(EarClipper.SignedArea(hole));
        var hit = new List<Slab>();
        foreach (double z in Levels(level))
        {
            Slab s = _m.Elements.OfType<Slab>().FirstOrDefault(k => Math.Abs(k.Elevation - z) < 1e-3 && SolidOverlap(k, hole) > area - 1e-6 * Math.Max(1, area));
            if (s != null) hit.Add(s);
        }
        if (hit.Count == 0) return EditOutcome.Fail("Lỗ phải nằm trọn trong một tấm sàn và không chồng lên lỗ đã có.");
        if (hit.Any(s => s.Area - area < 0.01)) return EditOutcome.Fail("Lỗ chiếm hết tấm sàn: hãy xóa sàn thay vì khoét lỗ.");
        return new EditOutcome
        {
            Command = new BatchCommand(hit.Select(s => (IUndoableCommand)new ChangeOpeningsCommand(_m, s, s.Openings.Append(hole.ToList())))),
            Affected = hit,
            Message = FormattableString.Invariant($"Đã khoét lỗ {area:0.##} m² trên {hit.Count} tấm sàn ({string.Join(", ", hit.Select(s => s.Name))}).")
        };
    }

    private static double SolidOverlap(Slab s, IReadOnlyList<P2> poly)
    {
        var loops = new List<IReadOnlyList<P2>> { s.Boundary, poly }; loops.AddRange(s.Openings);
        return PolygonRegion.Area(loops, f => f[0] && f[1] && !f.Skip(2).Any(h => h));
    }

    // ---------- dùng chung ----------
    private Node Node(P2 p, double z) => _m.PeekNode(new Vec3(p.X, p.Y, z));
    private static double Dist(P2 a, P2 b) { P2 d = b - a; return Math.Sqrt(d.X * d.X + d.Y * d.Y); }

    private static string CheckPolygon(IReadOnlyList<P2> p, string what)
    {
        if (p.Count < 3) return $"Đường biên {what} cần ít nhất 3 điểm.";
        if (Math.Abs(EarClipper.SignedArea(p)) < 0.01) return $"Diện tích {what} quá nhỏ (dưới 0,01 m²).";
        return PolygonRegion.IsSimple(p) ? null : $"Đường biên {what} tự cắt hoặc có điểm trùng nhau: hãy vẽ lại.";
    }

    private EditOutcome Add(IEnumerable<StructuralElement> items, string what)
    {
        var fresh = new List<StructuralElement>(); int dup = 0;
        foreach (var e in items) if (_m.Elements.Any(k => ElementInfo.SameGeometry(k, e))) dup++; else fresh.Add(e);
        if (fresh.Count == 0) return EditOutcome.Fail($"Vị trí này đã có {what}.");
        return AddAll(_m, fresh, $"Đã vẽ {fresh.Count} {what}: ", dup);
    }

    /// <summary>Gộp việc thêm nhiều cấu kiện thành một bước Undo và đặt tên cho chúng.</summary>
    internal static EditOutcome AddAll(StructuralModel m, List<StructuralElement> fresh, string lead, int skipped)
    {
        var names = new NameSource(m);
        foreach (var e in fresh) e.Name = names.Next(e);
        string list = string.Join(", ", fresh.Take(4).Select(e => e.Name)) + (fresh.Count > 4 ? "…" : "");
        return new EditOutcome
        {
            Command = new BatchCommand(fresh.Select(e => (IUndoableCommand)new AddElementCommand(m, e))),
            Affected = fresh,
            Message = lead + list + "." + (skipped > 0 ? $" Bỏ qua {skipped} vị trí đã có." : "")
        };
    }
}
