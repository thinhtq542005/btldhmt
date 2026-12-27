// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (tiện ích đọc kích thước/hình dạng cấu kiện), đã kiểm chứng: Tests kiểm kích thước cột 400x500 → (0,5; 0,4) trên mặt bằng. 26/12/2026: thêm tường, lỗ sàn, so trùng hình học.
namespace EtabsMini.Core;

/// <summary>Các truy vấn tiện ích về cấu kiện, dùng chung cho mặt bằng 2D, chọn khung và giới hạn hiển thị.</summary>
public static class ElementInfo
{
    public static ISection SectionOf(StructuralElement e) => e switch { Column c => c.Section, Beam b => b.Section, _ => null };

    /// <summary>Chuỗi kích thước để hiển thị: tiết diện (mm) hoặc chiều dày sàn.</summary>
    public static string Dims(StructuralElement e) => e switch
    {
        Slab s => FormattableString.Invariant($"dày {s.Thickness * 1000:0.#} mm"),
        Wall w => FormattableString.Invariant($"dày {w.Thickness * 1000:0.#} mm"),
        _ => SectionOf(e)?.Name ?? ""
    };

    /// <summary>Kích thước cột trên mặt bằng (theo X, theo Y). Cột có e2 = +X (chiều cao tiết diện) và e3 = +Y (bề rộng).</summary>
    public static (double Sx, double Sy) ColumnPlanSize(Column c)
    {
        var o = c.Section.Outline();
        return (o.Max(p => p.Y) - o.Min(p => p.Y), o.Max(p => p.X) - o.Min(p => p.X));
    }

    /// <summary>Bề rộng dầm trên mặt bằng = bề rộng tiết diện (theo e3).</summary>
    public static double BeamPlanWidth(Beam b)
    {
        var o = b.Section.Outline();
        return o.Max(p => p.X) - o.Min(p => p.X);
    }

    /// <summary>Đường biểu diễn cấu kiện trong không gian: cột/dầm là đoạn I–J (hở); sàn là đa giác biên (kín); tường là tứ giác 4 nút (kín).</summary>
    public static (Vec3[] Points, bool Closed) Shape(StructuralElement e) => e switch
    {
        Column c => (new[] { c.I.Position, c.J.Position }, false),
        Beam b => (new[] { b.I.Position, b.J.Position }, false),
        Slab s => (s.Boundary.Select(p => new Vec3(p.X, p.Y, s.Elevation)).ToArray(), true),
        Wall w => (w.Nodes.Select(n => n.Position).ToArray(), true),
        _ => (Array.Empty<Vec3>(), false)
    };

    /// <summary>Các nút của cột/dầm/tường (sàn: rỗng).</summary>
    public static IEnumerable<Node> NodesOf(StructuralElement e) => e.Nodes;

    /// <summary>Cao độ của mức mà cấu kiện thuộc về: đỉnh cột, đỉnh tường, trục dầm, mặt trên sàn.</summary>
    public static double TopZ(StructuralElement e) => Shape(e).Points.Select(p => p.Z).DefaultIfEmpty(0).Max();

    /// <summary>Hai cấu kiện cùng loại có cùng tập điểm (sai số 1 mm) → trùng nhau.</summary>
    public static bool SameGeometry(StructuralElement a, StructuralElement b)
    {
        if (a.GetType() != b.GetType()) return false;
        var p = Shape(a).Points; var q = Shape(b).Points;
        return p.Length == q.Length && p.All(u => q.Any(v => (u - v).Length < 1e-3)) && q.All(u => p.Any(v => (u - v).Length < 1e-3));
    }

    /// <summary>Độ hạ (m) dùng khi hiển thị để mặt trùng nhau không nhấp nháy (z-fighting).</summary>
    public const double DisplayLift = 0.015;

    /// <summary>
    /// Lưới dùng để VẼ: đỉnh cột hạ 1,5 cm và mặt trên sàn hạ 3 cm so với hình học thật, để không trùng mặt với mặt trên dầm.
    /// Lưới thật (BuildMesh) vẫn dùng để chọn bằng tia và tính thể tích.
    /// </summary>
    public static MeshData DisplayMesh(StructuralElement e)
    {
        switch (e)
        {
            case Column c:
                var o = c.Section.Outline();
                double zc = (o.Min(p => p.Y) + o.Max(p => p.Y)) / 2;
                return Extruder.Extrude(o.Select(p => new P2(p.X, p.Y - zc)).ToList(), c.I.Position, c.J.Position - new Vec3(0, 0, DisplayLift));
            case Slab s:
                return PolygonRegion.ExtrudeSlab(s.Boundary, s.Openings, s.Elevation - 2 * DisplayLift, s.Thickness);
            case Wall w:
                // Hạ đỉnh tường, bóp chiều dày 6 mm và kéo chân xuống mặt sàn đã hạ, để không trùng mặt với dầm dày bằng tường
                double z0 = w.I.Position.Z, z1 = w.JTop.Position.Z;
                return Extruder.ExtrudeSlab(w.PlanOutline(Math.Max(0.02, w.Thickness - 0.006)), z1 - 3 * DisplayLift, z1 - z0 - 3 * DisplayLift + (z0 > 1e-6 ? 2 * DisplayLift : 0));
            default:
                return e.BuildMesh();
        }
    }
}
