// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (chọn bằng khung Window/Crossing theo hình học đoạn thẳng, thuật toán Liang–Barsky), đã kiểm chứng: Tests kiểm ca Window/Crossing 2D và 3D (đếm cấu kiện).
namespace EtabsMini.Core.Interaction;

/// <summary>
/// Chọn bằng khung theo kiểu ETABS: kéo trái→phải = Window (cấu kiện phải nằm TRỌN trong khung),
/// kéo phải→trái = Crossing (chỉ cần chạm khung). Khác Picking.InSelectionBox (dùng hộp bao), lớp này dùng đúng hình học:
/// cột/dầm là đoạn thẳng, sàn là đa giác. Khung là hình chữ nhật [l, r] × [t, b] trong hệ màn hình (y hướng xuống) hoặc hệ bất kỳ.
/// </summary>
public static class SelectionBox
{
    /// <summary>Đoạn a–b có giao với hình chữ nhật [l, r] × [t, b] không (Liang–Barsky: cắt tham số u ∈ [0, 1]).</summary>
    public static bool SegmentHitsRect(double ax, double ay, double bx, double by, double l, double t, double r, double b)
    {
        double dx = bx - ax, dy = by - ay, u0 = 0, u1 = 1;
        bool Clip(double p, double q)
        {
            if (Math.Abs(p) < 1e-12) return q >= 0;                  // song song với cạnh khung: ở trong nửa mặt phẳng hay không
            double u = q / p;
            if (p < 0) { if (u > u1) return false; if (u > u0) u0 = u; }
            else { if (u < u0) return false; if (u < u1) u1 = u; }
            return true;
        }
        return Clip(-dx, ax - l) && Clip(dx, r - ax) && Clip(-dy, ay - t) && Clip(dy, b - ay) && u0 <= u1;
    }

    /// <summary>Điểm trong đa giác (bắn tia sang phải, đếm số lần cắt cạnh).</summary>
    public static bool PointInPolygon(double x, double y, IReadOnlyList<(double X, double Y)> poly)
    {
        bool inside = false;
        for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            if ((poly[i].Y > y) != (poly[j].Y > y) &&
                x < (poly[j].X - poly[i].X) * (y - poly[i].Y) / (poly[j].Y - poly[i].Y) + poly[i].X)
                inside = !inside;
        return inside;
    }

    /// <summary>
    /// Một cấu kiện (đường gấp khúc hoặc đa giác kín) so với khung. Window: mọi điểm nằm trong khung.
    /// Crossing: có điểm nằm trong khung, hoặc có cạnh cắt khung, hoặc (đa giác kín) khung nằm hẳn trong đa giác.
    /// </summary>
    public static bool Test(IReadOnlyList<(double X, double Y)> pts, bool closed, double l, double t, double r, double b, bool crossing)
    {
        if (pts.Count == 0) return false;
        if (!crossing) return pts.All(p => p.X >= l && p.X <= r && p.Y >= t && p.Y <= b);
        if (pts.Any(p => p.X >= l && p.X <= r && p.Y >= t && p.Y <= b)) return true;
        int edges = closed ? pts.Count : pts.Count - 1;
        for (int k = 0; k < edges; k++)
        {
            var a = pts[k]; var c = pts[(k + 1) % pts.Count];
            if (SegmentHitsRect(a.X, a.Y, c.X, c.Y, l, t, r, b)) return true;
        }
        return closed && pts.Count >= 3 && PointInPolygon((l + r) / 2, (t + b) / 2, pts);
    }

    /// <summary>Chọn trong mặt bằng 2D theo tọa độ thế giới (x, y): khung là hộp [x0, x1] × [y0, y1].</summary>
    public static List<StructuralElement> SelectPlan(IEnumerable<StructuralElement> elements, double x0, double y0, double x1, double y1, bool crossing)
    {
        double l = Math.Min(x0, x1), r = Math.Max(x0, x1), t = Math.Min(y0, y1), b = Math.Max(y0, y1);
        var res = new List<StructuralElement>();
        foreach (var e in elements)
        {
            var (pts, closed) = ElementInfo.Shape(e);
            var p2 = pts.Select(p => (p.X, p.Y)).ToList();
            if (Test(p2, closed, l, t, r, b, crossing)) res.Add(e);
        }
        return res;
    }

    /// <summary>Cắt đoạn a–b theo mặt phẳng gần của camera phối cảnh; false nếu cả đoạn nằm sau camera. Trực giao: giữ nguyên.</summary>
    private static bool ClipNear(OrbitCamera cam, ref Vec3 a, ref Vec3 b)
    {
        if (cam.Orthographic) return true;
        const double near = 0.05;
        var (f, _, _) = cam.Basis(); Vec3 eye = cam.Eye;
        double da = Vec3.Dot(a - eye, f), db = Vec3.Dot(b - eye, f);
        if (da < near && db < near) return false;
        if (da < near) a = a + (near - da) / (db - da) * (b - a);
        else if (db < near) b = a + (near - da) / (db - da) * (b - a);
        return true;
    }

    /// <summary>Chọn trong khung nhìn 3D: khung màn hình (pixel, y xuống) của viewport w × h.</summary>
    public static List<StructuralElement> Select3D(OrbitCamera cam, IEnumerable<StructuralElement> elements, double w, double h,
                                                   double x0, double y0, double x1, double y1, bool crossing)
    {
        double l = Math.Min(x0, x1), r = Math.Max(x0, x1), t = Math.Min(y0, y1), b = Math.Max(y0, y1);
        var res = new List<StructuralElement>();
        foreach (var e in elements)
        {
            var (pts, closed) = ElementInfo.Shape(e);
            if (pts.Length == 0) continue;
            if (!crossing)
            {
                var scr = new List<(double, double)>();
                bool ok = true;
                foreach (Vec3 p in pts)
                    if (cam.Project(p, w, h, out double sx, out double sy)) scr.Add((sx, sy)); else { ok = false; break; }
                if (ok && Test(scr, closed, l, t, r, b, false)) res.Add(e);
                continue;
            }
            bool hit = false, allVisible = true; int edges = closed ? pts.Length : pts.Length - 1;
            for (int k = 0; k < edges && !hit; k++)
            {
                Vec3 a = pts[k], c = pts[(k + 1) % pts.Length];
                if (!ClipNear(cam, ref a, ref c)) { allVisible = false; continue; }
                if (cam.Project(a, w, h, out double ax, out double ay) && cam.Project(c, w, h, out double cx, out double cy))
                    hit = SegmentHitsRect(ax, ay, cx, cy, l, t, r, b);
            }
            if (!hit && closed && allVisible)
            {
                var scr = new List<(double, double)>();
                foreach (Vec3 p in pts) if (cam.Project(p, w, h, out double sx, out double sy)) scr.Add((sx, sy));
                hit = scr.Count == pts.Length && PointInPolygon((l + r) / 2, (t + b) / 2, scr);
            }
            if (hit) res.Add(e);
        }
        return res;
    }
}
