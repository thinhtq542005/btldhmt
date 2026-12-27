// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (bắt điểm trên mặt bằng: nút lưới, đầu cấu kiện, đường trục; tìm đoạn trục và ô lưới), đã kiểm chứng: Tests kiểm thứ tự ưu tiên và các ca ngoài lưới.
namespace EtabsMini.Core.Interaction;

public enum SnapKind { None, GridPoint, ElementPoint, GridLine }

/// <summary>Kết quả bắt điểm: tọa độ sau khi bắt và loại điểm bắt được.</summary>
public readonly record struct SnapResult(double X, double Y, SnapKind Kind)
{
    public string Label => Kind switch { SnapKind.GridPoint => "giao điểm lưới", SnapKind.ElementPoint => "đầu cấu kiện", SnapKind.GridLine => "đường trục", _ => "" };
}

/// <summary>Bắt điểm và tra cứu lưới trên mặt bằng.</summary>
public static class PlanSnap
{
    /// <summary>
    /// Ưu tiên: giao điểm lưới, rồi đầu cấu kiện, rồi đường trục (chiếu vuông góc lên trục, tọa độ còn lại làm tròn), cuối cùng là điểm tự do làm tròn theo bước step.
    /// tol tính bằng mét (người gọi đổi từ pixel: tol = pixel / Scale).
    /// </summary>
    public static SnapResult Find(GridSystem g, IEnumerable<P2> points, double x, double y, double tol, double step = 0.05)
    {
        double gx = Nearest(g.X, x), gy = Nearest(g.Y, y);
        if (Math.Sqrt((gx - x) * (gx - x) + (gy - y) * (gy - y)) <= tol) return new SnapResult(gx, gy, SnapKind.GridPoint);
        P2? best = null; double bd = tol;
        foreach (P2 p in points) { double d = Math.Sqrt((p.X - x) * (p.X - x) + (p.Y - y) * (p.Y - y)); if (d <= bd) { bd = d; best = p; } }
        if (best is P2 b) return new SnapResult(b.X, b.Y, SnapKind.ElementPoint);
        double rx = Round(x, step), ry = Round(y, step), ex = Math.Abs(gx - x), ey = Math.Abs(gy - y);
        if (Math.Min(ex, ey) <= tol) return ex <= ey ? new SnapResult(gx, ry, SnapKind.GridLine) : new SnapResult(rx, gy, SnapKind.GridLine);
        return new SnapResult(rx, ry, SnapKind.None);
    }

    private static double Round(double v, double step) => step <= 0 ? v : Math.Round(Math.Round(v / step) * step, 6);
    private static double Nearest(IReadOnlyList<double> l, double v) { double best = double.PositiveInfinity; foreach (double k in l) if (Math.Abs(k - v) < Math.Abs(best - v)) best = k; return best; }

    /// <summary>Chỉ số i sao cho l[i] ≤ v ≤ l[i+1]; −1 nếu nằm ngoài. l tăng dần.</summary>
    private static int Cell(IReadOnlyList<double> l, double v) { for (int i = 0; i + 1 < l.Count; i++) if (v >= l[i] && v <= l[i + 1]) return i; return -1; }

    /// <summary>Đoạn trục giữa hai trục vuông góc kề nhau, gần điểm (x, y) nhất trong phạm vi tol.</summary>
    public static bool GridSegment(GridSystem g, double x, double y, double tol, out P2 a, out P2 b)
    {
        a = b = default; double best = tol; bool ok = false;
        int j = Cell(g.Y, y), i = Cell(g.X, x);
        if (j >= 0) foreach (double gx in g.X) if (Math.Abs(gx - x) <= best) { best = Math.Abs(gx - x); a = new P2(gx, g.Y[j]); b = new P2(gx, g.Y[j + 1]); ok = true; }
        if (i >= 0) foreach (double gy in g.Y) if (Math.Abs(gy - y) < best) { best = Math.Abs(gy - y); a = new P2(g.X[i], gy); b = new P2(g.X[i + 1], gy); ok = true; }
        return ok;
    }

    /// <summary>Ô lưới chứa điểm (x, y): bốn góc theo chiều ngược kim đồng hồ.</summary>
    public static bool GridBay(GridSystem g, double x, double y, out P2[] corners)
    {
        int i = Cell(g.X, x), j = Cell(g.Y, y); corners = null;
        if (i < 0 || j < 0) return false;
        corners = new[] { new P2(g.X[i], g.Y[j]), new P2(g.X[i + 1], g.Y[j]), new P2(g.X[i + 1], g.Y[j + 1]), new P2(g.X[i], g.Y[j + 1]) };
        return true;
    }
}
