// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (sao chép, di chuyển, nhân cấu kiện lên tầng khác bằng phép biến đổi tọa độ), đã kiểm chứng: Tests kiểm số lượng, tọa độ, bỏ qua bản trùng, Undo.
namespace EtabsMini.Core.Drawing;

/// <summary>Tạo bản sao cấu kiện qua một ánh xạ tọa độ. Tịnh tiến: P' = P + d.</summary>
public static class ElementCloner
{
    /// <summary>map: ánh xạ điểm; node: cách lấy nút tại vị trí mới; keep: giữ nguyên tên và Id (di chuyển) hay để đặt tên mới (sao chép).</summary>
    public static StructuralElement Clone(StructuralElement e, Func<Vec3, Vec3> map, Func<Vec3, Node> node, bool keep)
    {
        Guid id = keep ? e.Id : Guid.NewGuid(); string name = keep ? e.Name : "";
        Node N(Node n) => node(map(n.Position));
        switch (e)
        {
            case Column c: return new Column(N(c.I), N(c.J), c.Section) { Id = id, Name = name, Material = c.Material };
            case Beam b: return new Beam(N(b.I), N(b.J), b.Section) { Id = id, Name = name, Material = b.Material };
            case Wall w: return new Wall(N(w.I), N(w.J), N(w.JTop), N(w.ITop), w.Thickness) { Id = id, Name = name, Material = w.Material };
            case Slab s:
                P2 M(P2 p) { Vec3 q = map(new Vec3(p.X, p.Y, s.Elevation)); return new P2(q.X, q.Y); }
                var r = new Slab(s.Boundary.Select(M), map(new Vec3(s.Boundary[0].X, s.Boundary[0].Y, s.Elevation)).Z, s.Thickness) { Id = id, Name = name, Material = s.Material };
                r.Openings.AddRange(s.Openings.Select(o => o.Select(M).ToList()));
                return r;
            default: throw new NotSupportedException("Chưa hỗ trợ sao chép " + e.TypeName);
        }
    }
}

/// <summary>Các thao tác lên vùng chọn (Move, Replicate – Linear, Replicate – Story của ETABS).</summary>
public static class EditTools
{
    public static EditOutcome Move(StructuralModel m, IReadOnlyCollection<StructuralElement> sel, double dx, double dy)
    {
        if (sel.Count == 0) return EditOutcome.Fail("Chưa chọn cấu kiện để di chuyển.");
        if (Math.Abs(dx) < 1e-4 && Math.Abs(dy) < 1e-4) return EditOutcome.Fail("Khoảng dời dx, dy đang bằng 0.");
        var d = new Vec3(dx, dy, 0); var set = sel.ToHashSet();
        var moved = sel.Select(e => ElementCloner.Clone(e, p => p + d, m.PeekNode, keep: true)).ToList();
        var others = m.Elements.Where(e => !set.Contains(e)).ToList();
        if (moved.FirstOrDefault(e => others.Any(o => ElementInfo.SameGeometry(o, e))) is { } hit)
            return EditOutcome.Fail($"Không di chuyển: vị trí mới của {hit.Name} trùng với cấu kiện đã có.");
        return new EditOutcome
        {
            Command = new BatchCommand(sel.Select(e => (IUndoableCommand)new RemoveElementCommand(m, e)).Concat(moved.Select(e => new AddElementCommand(m, e)))),
            Affected = moved,
            Message = FormattableString.Invariant($"Đã di chuyển {moved.Count} cấu kiện: dx = {dx:0.###} m, dy = {dy:0.###} m.")
        };
    }

    /// <summary>Sao chép count lần, bản thứ k dời k·(dx, dy).</summary>
    public static EditOutcome Copy(StructuralModel m, IReadOnlyCollection<StructuralElement> sel, double dx, double dy, int count)
    {
        if (sel.Count == 0) return EditOutcome.Fail("Chưa chọn cấu kiện để sao chép.");
        if (Math.Abs(dx) < 1e-4 && Math.Abs(dy) < 1e-4) return EditOutcome.Fail("Khoảng dời dx, dy đang bằng 0.");
        if (count < 1 || count > 50) return EditOutcome.Fail("Số bản sao phải từ 1 đến 50.");
        var items = new List<StructuralElement>();
        for (int k = 1; k <= count; k++) { var d = new Vec3(k * dx, k * dy, 0); items.AddRange(sel.Select(e => ElementCloner.Clone(e, p => p + d, m.PeekNode, keep: false))); }
        return Unique(m, items, "sao chép");
    }

    /// <summary>Nhân vùng chọn sang các tầng khác: đỉnh cấu kiện về cao độ tầng đích, chân về mức ngay dưới tầng đích.</summary>
    public static EditOutcome CopyToStories(StructuralModel m, IReadOnlyCollection<StructuralElement> sel, IEnumerable<Story> targets)
    {
        if (sel.Count == 0) return EditOutcome.Fail("Chưa chọn cấu kiện để sao chép.");
        var items = new List<StructuralElement>(); int odd = 0;
        foreach (Story t in targets.OrderBy(s => s.Elevation))
            foreach (var e in sel)
            {
                double top = ElementInfo.TopZ(e);
                if (m.StoryAt(top) == null) { odd++; continue; }
                if (Math.Abs(top - t.Elevation) < 1e-3) continue;                                  // chính tầng của nó
                items.Add(ElementCloner.Clone(e, StoryMap(m.ElevationBelow(top), top, m.ElevationBelow(t.Elevation), t.Elevation), m.PeekNode, keep: false));
            }
        if (items.Count == 0) return EditOutcome.Fail(odd > 0 ? "Cấu kiện đang chọn không nằm ở cao độ tầng nào." : "Không có tầng đích nào khác tầng của cấu kiện đang chọn.");
        return Unique(m, items, "nhân tầng");
    }

    /// <summary>Ánh xạ tuyến tính theo z: [a0, a1] → [b0, b1]; x, y giữ nguyên.</summary>
    public static Func<Vec3, Vec3> StoryMap(double a0, double a1, double b0, double b1)
        => p => new Vec3(p.X, p.Y, Math.Abs(p.Z - a1) < 1e-3 ? b1 : Math.Abs(p.Z - a0) < 1e-3 ? b0 : b0 + (p.Z - a0) * (b1 - b0) / (a1 - a0));

    private static EditOutcome Unique(StructuralModel m, List<StructuralElement> items, string what)
    {
        var fresh = new List<StructuralElement>(); int dup = 0;
        foreach (var e in items)
            if (m.Elements.Any(k => ElementInfo.SameGeometry(k, e)) || fresh.Any(k => ElementInfo.SameGeometry(k, e))) dup++; else fresh.Add(e);
        return fresh.Count == 0 ? EditOutcome.Fail("Mọi vị trí đích đều đã có cấu kiện giống hệt.") : ElementBuilder.AddAll(m, fresh, $"Đã {what} {fresh.Count} cấu kiện: ", dup);
    }
}
