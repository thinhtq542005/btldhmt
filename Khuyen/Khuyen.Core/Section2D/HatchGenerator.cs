// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề F: thuật toán tô ký hiệu vật liệu Hatch 45°/135° bằng phép cắt scanline chẵn-lẻ trên đa giác kín), đã kiểm chứng bằng Khuyen.Tests/TopicCFTests.cs.
namespace Khuyen.Core.Section2D;

/// <summary>
/// Sinh các đường gạch chéo ký hiệu vật liệu (Hatch) nằm trọn trong tập vòng kín (hỗ trợ cả sàn có lỗ mở theo quy tắc chẵn-lẻ).
/// </summary>
public static class HatchGenerator
{
    /// <summary>Sinh tập đoạn gạch chéo góc angleDeg (mặc định 45° cho bê tông); crossHatch = true thêm lớp vuông góc (thép).</summary>
    public static List<Segment2D> Generate(IReadOnlyList<PolygonLoop2D> loops, double angleDeg = 45.0, double spacing = 0.08, bool crossHatch = false)
    {
        var lines = new List<Segment2D>();
        if (loops == null || loops.Count == 0 || spacing <= 1e-4) return lines;

        AddPass(lines, loops, angleDeg, spacing);
        if (crossHatch) AddPass(lines, loops, angleDeg + 90.0, spacing);
        return lines;
    }

    private static void AddPass(List<Segment2D> output, IReadOnlyList<PolygonLoop2D> loops, double angleDeg, double spacing)
    {
        double rad = angleDeg * Math.PI / 180.0;
        double cos = Math.Cos(rad), sin = Math.Sin(rad);

        // Xoay toàn bộ cạnh về hệ tọa độ (u, v) sao cho các đường hatch song song trục u (v = hằng)
        var edges = new List<(double U1, double V1, double U2, double V2)>();
        double vMin = double.MaxValue, vMax = double.MinValue;

        foreach (PolygonLoop2D loop in loops)
        {
            var pts = loop.Points;
            int m = pts.Count;
            for (int i = 0; i < m; i++)
            {
                P2 a = pts[i], b = pts[(i + 1) % m];
                double u1 = a.X * cos + a.Y * sin, v1 = -a.X * sin + a.Y * cos;
                double u2 = b.X * cos + b.Y * sin, v2 = -b.X * sin + b.Y * cos;
                vMin = Math.Min(vMin, Math.Min(v1, v2));
                vMax = Math.Max(vMax, Math.Max(v1, v2));
                edges.Add((u1, v1, u2, v2));
            }
        }

        if (vMax - vMin < 1e-6) return;

        // Quét theo lưới tọa độ toàn cục để nét hatch giữa các cấu kiện liền kề ăn khớp tự nhiên
        double startV = Math.Floor(vMin / spacing) * spacing + spacing * 0.5;
        var xs = new List<double>();

        for (double v = startV; v < vMax; v += spacing)
        {
            xs.Clear();
            foreach (var (u1, v1, u2, v2) in edges)
            {
                // Quy tắc nửa mở tránh đếm đúp tại đỉnh chung giữa 2 cạnh
                if ((v1 <= v && v2 > v) || (v2 <= v && v1 > v))
                {
                    double t = (v - v1) / (v2 - v1);
                    xs.Add(u1 + t * (u2 - u1));
                }
            }
            if (xs.Count < 2) continue;
            xs.Sort();
            for (int k = 0; k + 1 < xs.Count; k += 2)
            {
                double ua = xs[k], ub = xs[k + 1];
                if (ub - ua < 1e-5) continue;
                P2 pa = new(ua * cos - v * sin, ua * sin + v * cos);
                P2 pb = new(ub * cos - v * sin, ub * sin + v * cos);
                output.Add(new Segment2D(pa, pb));
            }
        }
    }
}
