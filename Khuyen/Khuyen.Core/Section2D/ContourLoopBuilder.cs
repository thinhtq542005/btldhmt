// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề F: ghép các đoạn giao tuyến rời thành đa giác khép kín và rút gọn đỉnh thẳng hàng), đã kiểm chứng bằng Khuyen.Tests/TopicCFTests.cs.
namespace Khuyen.Core.Section2D;

/// <summary>Ghép tập các đoạn giao tuyến rời rạc thành các vòng đa giác khép kín (PolygonLoop2D).</summary>
public static class ContourLoopBuilder
{
    private const double KeyStep = 1e-4; // lượng tử hóa tọa độ 0,1 mm để nhận diện đầu mút trùng nhau

    private static (long X, long Y) Key(P2 p) => ((long)Math.Round(p.X / KeyStep), (long)Math.Round(p.Y / KeyStep));

    /// <summary>Ghép các đoạn thẳng 2D thành danh sách vòng kín; mỗi vòng được đơn giản hóa đỉnh thẳng hàng và chuẩn hóa hướng CCW.</summary>
    public static List<PolygonLoop2D> Build(IReadOnlyList<Segment2D> segments)
    {
        var loops = new List<PolygonLoop2D>();
        if (segments == null || segments.Count < 3) return loops;

        int n = segments.Count;
        var used = new bool[n];
        var adj = new Dictionary<(long, long), List<int>>();

        void AddAdj((long, long) k, int idx)
        {
            if (!adj.TryGetValue(k, out var list)) adj[k] = list = new List<int>(2);
            list.Add(idx);
        }

        for (int i = 0; i < n; i++)
        {
            AddAdj(Key(segments[i].A), i);
            AddAdj(Key(segments[i].B), i);
        }

        for (int start = 0; start < n; start++)
        {
            if (used[start]) continue;
            used[start] = true;

            var chain = new List<P2> { segments[start].A, segments[start].B };
            var startKey = Key(chain[0]);
            var curKey = Key(chain[^1]);

            while (curKey != startKey)
            {
                if (!adj.TryGetValue(curKey, out var candidates)) break;
                int nextIdx = -1;
                P2 nextPt = default;
                foreach (int idx in candidates)
                {
                    if (used[idx]) continue;
                    Segment2D s = segments[idx];
                    if (Key(s.A) == curKey) { nextIdx = idx; nextPt = s.B; break; }
                    if (Key(s.B) == curKey) { nextIdx = idx; nextPt = s.A; break; }
                }
                if (nextIdx < 0) break;
                used[nextIdx] = true;
                chain.Add(nextPt);
                curKey = Key(nextPt);
            }

            if (curKey == startKey && chain.Count >= 4)
            {
                chain.RemoveAt(chain.Count - 1); // bỏ điểm cuối trùng điểm đầu
                var clean = SimplifyCollinear(chain);
                if (clean.Count >= 3)
                {
                    double area = EarClipper.SignedArea(clean);
                    if (Math.Abs(area) > 1e-6)
                    {
                        if (area < 0) { clean.Reverse(); area = -area; }
                        loops.Add(new PolygonLoop2D(clean, area));
                    }
                }
            }
        }
        return loops;
    }

    private static List<P2> SimplifyCollinear(List<P2> pts)
    {
        var cur = new List<P2>(pts);
        bool changed = true;
        while (changed && cur.Count >= 3)
        {
            changed = false;
            var next = new List<P2>(cur.Count);
            int m = cur.Count;
            for (int i = 0; i < m; i++)
            {
                P2 prev = cur[(i - 1 + m) % m];
                P2 p = cur[i];
                P2 after = cur[(i + 1) % m];
                P2 u = p - prev, v = after - p;
                double lu = Math.Sqrt(u.X * u.X + u.Y * u.Y);
                double lv = Math.Sqrt(v.X * v.X + v.Y * v.Y);
                if (lu < 1e-6 || lv < 1e-6) { changed = true; continue; }
                if (Math.Abs(P2.Cross(u, v)) < 1e-6 * lu * lv) { changed = true; continue; }
                next.Add(p);
            }
            cur = next;
        }
        return cur;
    }
}
