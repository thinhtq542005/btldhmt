// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Sinh viên: [ĐIỀN HỌ TÊN – MSSV]
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (tiện ích đọc kích thước/hình dạng cấu kiện), đã kiểm chứng: Tests kiểm kích thước cột 400x500 → (0,5; 0,4) trên mặt bằng.
namespace EtabsMini.Core;

/// <summary>Các truy vấn tiện ích về cấu kiện, dùng chung cho mặt bằng 2D, chọn khung và giới hạn hiển thị.</summary>
public static class ElementInfo
{
    public static ISection SectionOf(StructuralElement e) => e switch { Column c => c.Section, Beam b => b.Section, _ => null };

    /// <summary>Chuỗi kích thước để hiển thị: tiết diện (mm) hoặc chiều dày sàn.</summary>
    public static string Dims(StructuralElement e) => e switch
    {
        Slab s => FormattableString.Invariant($"dày {s.Thickness * 1000:0} mm"),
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

    /// <summary>Đường biểu diễn cấu kiện trong không gian: cột/dầm là đoạn I–J (hở); sàn là đa giác biên (kín).</summary>
    public static (Vec3[] Points, bool Closed) Shape(StructuralElement e) => e switch
    {
        Column c => (new[] { c.I.Position, c.J.Position }, false),
        Beam b => (new[] { b.I.Position, b.J.Position }, false),
        Slab s => (s.Boundary.Select(p => new Vec3(p.X, p.Y, s.Elevation)).ToArray(), true),
        _ => (Array.Empty<Vec3>(), false)
    };

    /// <summary>Các nút đầu mút của cột/dầm (sàn: rỗng).</summary>
    public static IEnumerable<Node> NodesOf(StructuralElement e) => e switch
    {
        Column c => new[] { c.I, c.J },
        Beam b => new[] { b.I, b.J },
        _ => Array.Empty<Node>()
    };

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
                return Extruder.ExtrudeSlab(s.Boundary, s.Elevation - 2 * DisplayLift, s.Thickness);
            default:
                return e.BuildMesh();
        }
    }
}
