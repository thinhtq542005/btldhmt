// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Sinh viên: [ĐIỀN HỌ TÊN – MSSV]
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (truy vấn cấu kiện theo cao độ tầng và chọn điểm trên mặt bằng 2D), đã kiểm chứng: Tests kiểm AtLevel(7,2) = 63 và thứ tự ưu tiên cột > dầm > sàn.
namespace EtabsMini.Core.Interaction;

/// <summary>Mặt bằng tầng như ETABS: ở cao độ z hiện cột kết thúc tại z, dầm nằm tại z và sàn có mặt trên tại z.</summary>
public static class PlanQuery
{
    private const double Tol = 1e-3;

    public static List<StructuralElement> AtLevel(StructuralModel m, double z)
        => m.Elements.Where(e => e switch
        {
            Column c => Math.Abs(c.J.Position.Z - z) < Tol,
            Beam b => Math.Abs(b.I.Position.Z - z) < Tol && Math.Abs(b.J.Position.Z - z) < Tol,
            Slab s => Math.Abs(s.Elevation - z) < Tol,
            _ => false
        }).ToList();

    /// <summary>Khoảng cách từ điểm (px, py) đến đoạn (ax, ay)–(bx, by): chiếu lên đoạn, kẹp tham số vào [0, 1].</summary>
    public static double DistanceToSegment(double px, double py, double ax, double ay, double bx, double by)
    {
        double dx = bx - ax, dy = by - ay, len2 = dx * dx + dy * dy;
        double s = len2 < 1e-12 ? 0 : Math.Clamp(((px - ax) * dx + (py - ay) * dy) / len2, 0, 1);
        double cx = ax + s * dx - px, cy = ay + s * dy - py;
        return Math.Sqrt(cx * cx + cy * cy);
    }

    /// <summary>
    /// Phần tử dưới điểm (x, y) trên mặt bằng. Ưu tiên: cột (nằm trong hình chữ nhật cột, nới tol) &gt; dầm (khoảng cách tới trục ≤ B/2 + tol, lấy gần nhất) &gt; sàn (điểm trong đa giác).
    /// </summary>
    public static StructuralElement Pick(IEnumerable<StructuralElement> items, double x, double y, double tol)
    {
        var list = items.ToList();
        foreach (var c in list.OfType<Column>())
        {
            var (sx, sy) = ElementInfo.ColumnPlanSize(c);
            if (Math.Abs(x - c.J.Position.X) <= sx / 2 + tol && Math.Abs(y - c.J.Position.Y) <= sy / 2 + tol) return c;
        }
        Beam bestB = null; double bd = double.MaxValue;
        foreach (var b in list.OfType<Beam>())
        {
            double d = DistanceToSegment(x, y, b.I.Position.X, b.I.Position.Y, b.J.Position.X, b.J.Position.Y);
            if (d <= ElementInfo.BeamPlanWidth(b) / 2 + tol && d < bd) { bd = d; bestB = b; }
        }
        if (bestB != null) return bestB;
        foreach (var s in list.OfType<Slab>())
            if (SelectionBox.PointInPolygon(x, y, s.Boundary.Select(p => (p.X, p.Y)).ToList())) return s;
        return null;
    }
}
