// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (truy vấn cấu kiện theo cao độ tầng và chọn điểm trên mặt bằng 2D), đã kiểm chứng: Tests kiểm AtLevel(7,2) = 63 và thứ tự ưu tiên cột > dầm > sàn. 26/12/2026: thêm tường, bỏ qua lỗ sàn.
namespace EtabsMini.Core.Interaction;

/// <summary>Mặt bằng tầng như ETABS: ở cao độ z hiện cột và tường có đỉnh tại z, dầm nằm tại z và sàn có mặt trên tại z.</summary>
public static class PlanQuery
{
    private const double Tol = 1e-3;

    public static List<StructuralElement> AtLevel(StructuralModel m, double z)
        => m.Elements.Where(e => e switch
        {
            Column c => Math.Abs(c.J.Position.Z - z) < Tol,
            Beam b => Math.Abs(b.I.Position.Z - z) < Tol && Math.Abs(b.J.Position.Z - z) < Tol,
            Slab s => Math.Abs(s.Elevation - z) < Tol,
            Wall w => Math.Abs(w.JTop.Position.Z - z) < Tol,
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
    /// Phần tử dưới điểm (x, y) trên mặt bằng. Ưu tiên: cột (nằm trong hình chữ nhật cột, nới tol) &gt; tường &gt; dầm (khoảng cách tới trục ≤ nửa bề rộng + tol, lấy gần nhất) &gt; sàn (điểm trong đa giác và ngoài lỗ).
    /// </summary>
    public static StructuralElement Pick(IEnumerable<StructuralElement> items, double x, double y, double tol)
    {
        var list = items.ToList();
        foreach (var c in list.OfType<Column>())
        {
            var (sx, sy) = ElementInfo.ColumnPlanSize(c);
            if (Math.Abs(x - c.J.Position.X) <= sx / 2 + tol && Math.Abs(y - c.J.Position.Y) <= sy / 2 + tol) return c;
        }
        Wall bestW = null; double wd = double.MaxValue;
        foreach (var w in list.OfType<Wall>())
        {
            double d = DistanceToSegment(x, y, w.I.Position.X, w.I.Position.Y, w.J.Position.X, w.J.Position.Y);
            if (d <= w.Thickness / 2 + tol && d < wd) { wd = d; bestW = w; }
        }
        if (bestW != null) return bestW;
        Beam bestB = null; double bd = double.MaxValue;
        foreach (var b in list.OfType<Beam>())
        {
            double d = DistanceToSegment(x, y, b.I.Position.X, b.I.Position.Y, b.J.Position.X, b.J.Position.Y);
            if (d <= ElementInfo.BeamPlanWidth(b) / 2 + tol && d < bd) { bd = d; bestB = b; }
        }
        if (bestB != null) return bestB;
        foreach (var s in list.OfType<Slab>())
            if (PolygonRegion.Contains(s.Boundary, x, y) && !s.Openings.Any(o => PolygonRegion.Contains(o, x, y))) return s;
        return null;
    }
}
