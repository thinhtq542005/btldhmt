// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (đa giác có lỗ bằng cách chia dải thẳng đứng thành hình thang), đã kiểm chứng: Tests kiểm diện tích, thể tích, lưới kín, đa giác lõm, lỗ chạm biên.
namespace EtabsMini.Core;

/// <summary>
/// Phép tính trên miền đa giác nhiều đường biên. Ý tưởng "quét dải": cắt mặt phẳng bằng các đường thẳng đứng qua mọi đỉnh và mọi giao điểm cạnh;
/// trong mỗi dải, các cạnh không cắt nhau nên miền là các hình thang xếp chồng; mỗi hình thang tách thành 2 tam giác.
/// EarClipper của bộ mẫu chỉ nhận đa giác không lỗ, nên sàn có lỗ dùng lớp này.
/// </summary>
public static class PolygonRegion
{
    private const double Eps = 1e-9;

    /// <summary>Các hình thang phủ miền thỏa điều kiện inside; flags[k] = điểm nằm trong đường biên thứ k (quy tắc chẵn–lẻ).</summary>
    public static IEnumerable<(double Xa, double Xb, double Ya0, double Yb0, double Ya1, double Yb1)> Trapezoids(IReadOnlyList<IReadOnlyList<P2>> loops, Func<bool[], bool> inside)
    {
        var edges = new List<(P2 A, P2 B, int Loop)>();
        var xs = new List<double>();
        for (int k = 0; k < loops.Count; k++)
            for (int i = 0; i < loops[k].Count; i++)
            {
                P2 a = loops[k][i], b = loops[k][(i + 1) % loops[k].Count]; xs.Add(a.X);
                if (Math.Abs(a.X - b.X) > Eps) edges.Add(a.X < b.X ? (a, b, k) : (b, a, k));       // cạnh thẳng đứng không tham gia dải nào
            }
        for (int i = 0; i < edges.Count; i++)
            for (int j = i + 1; j < edges.Count; j++)
                if (edges[i].Loop != edges[j].Loop && CrossX(edges[i].A, edges[i].B, edges[j].A, edges[j].B, out double x)) xs.Add(x);
        xs.Sort();

        double Y((P2 A, P2 B, int Loop) e, double x) => e.A.Y + (e.B.Y - e.A.Y) * (x - e.A.X) / (e.B.X - e.A.X);
        for (int s = 0; s + 1 < xs.Count; s++)
        {
            double xa = xs[s], xb = xs[s + 1], xm = (xa + xb) / 2;
            if (xb - xa < 1e-7) continue;
            var act = edges.Where(e => e.A.X < xm && e.B.X > xm).OrderBy(e => Y(e, xm)).ToList();
            var flags = new bool[loops.Count];
            for (int k = 0; k + 1 < act.Count; k++)
            {
                flags[act[k].Loop] = !flags[act[k].Loop];
                if (!inside(flags) || Y(act[k + 1], xm) - Y(act[k], xm) < 1e-9) continue;
                yield return (xa, xb, Y(act[k], xa), Y(act[k], xb), Y(act[k + 1], xa), Y(act[k + 1], xb));
            }
        }
    }

    private static bool CrossX(P2 a, P2 b, P2 c, P2 d, out double x)
    {
        x = 0; P2 r = b - a, s = d - c; double den = P2.Cross(r, s);
        if (Math.Abs(den) < 1e-14) return false;
        double t = P2.Cross(c - a, s) / den, u = P2.Cross(c - a, r) / den;
        if (t < 0 || t > 1 || u < 0 || u > 1) return false;
        x = a.X + t * r.X; return true;
    }

    /// <summary>Diện tích miền: tổng diện tích các hình thang.</summary>
    public static double Area(IReadOnlyList<IReadOnlyList<P2>> loops, Func<bool[], bool> inside)
        => Trapezoids(loops, inside).Sum(t => (t.Xb - t.Xa) * ((t.Ya1 - t.Ya0) + (t.Yb1 - t.Yb0)) / 2);

    /// <summary>Diện tích phần chung của hai đa giác.</summary>
    public static double OverlapArea(IReadOnlyList<P2> a, IReadOnlyList<P2> b) => Area(new[] { a, b }, f => f[0] && f[1]);

    /// <summary>Điểm trong đa giác (đếm số lần tia ngang cắt cạnh).</summary>
    public static bool Contains(IReadOnlyList<P2> poly, double x, double y)
    {
        bool c = false;
        for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            if ((poly[i].Y > y) != (poly[j].Y > y) && x < (poly[j].X - poly[i].X) * (y - poly[i].Y) / (poly[j].Y - poly[i].Y) + poly[i].X) c = !c;
        return c;
    }

    /// <summary>Đa giác đơn: các đỉnh liên tiếp khác nhau, không có hai cạnh nào cắt hoặc chạm nhau ngoài đỉnh chung.</summary>
    public static bool IsSimple(IReadOnlyList<P2> p)
    {
        int n = p.Count; if (n < 3) return false;
        double Len(P2 v) => Math.Sqrt(v.X * v.X + v.Y * v.Y);
        for (int i = 0; i < n; i++)
        {
            P2 u = p[(i + 1) % n] - p[i], v = p[(i + 2) % n] - p[(i + 1) % n];
            if (Len(u) < 1e-3) return false;
            if (Math.Abs(P2.Cross(u, v)) < 1e-9 && u.X * v.X + u.Y * v.Y < 0) return false;          // quay ngược lại đúng cạnh vừa vẽ
        }
        for (int i = 0; i < n; i++)
            for (int j = i + 2; j < n; j++)
                if (!(i == 0 && j == n - 1) && Touch(p[i], p[(i + 1) % n], p[j], p[(j + 1) % n])) return false;
        return true;
    }

    private static bool Touch(P2 a, P2 b, P2 c, P2 d)
    {
        double d1 = P2.Cross(b - a, c - a), d2 = P2.Cross(b - a, d - a), d3 = P2.Cross(d - c, a - c), d4 = P2.Cross(d - c, b - c);
        const double e = 1e-9;
        if (((d1 > e && d2 < -e) || (d1 < -e && d2 > e)) && ((d3 > e && d4 < -e) || (d3 < -e && d4 > e))) return true;
        bool On(P2 p, P2 q, P2 r, double cr) => Math.Abs(cr) <= e && r.X >= Math.Min(p.X, q.X) - e && r.X <= Math.Max(p.X, q.X) + e && r.Y >= Math.Min(p.Y, q.Y) - e && r.Y <= Math.Max(p.Y, q.Y) + e;
        return On(a, b, c, d1) || On(a, b, d, d2) || On(c, d, a, d3) || On(c, d, b, d4);
    }

    /// <summary>Sàn có lỗ: mặt trên và mặt dưới tam giác hóa bằng hình thang; mặt bên của biên ngoài hướng ra, của lỗ hướng vào trong lỗ. Không có lỗ: dùng Extruder của bộ mẫu.</summary>
    public static MeshData ExtrudeSlab(IReadOnlyList<P2> boundary, IReadOnlyList<List<P2>> openings, double topZ, double thickness)
    {
        if (openings.Count == 0) return Extruder.ExtrudeSlab(boundary, topZ, thickness);
        var m = new MeshData(); double zb = topZ - thickness;
        var loops = new List<IReadOnlyList<P2>> { boundary }; loops.AddRange(openings);
        void Tri(double x0, double y0, double x1, double y1, double x2, double y2)
        {
            if (Math.Abs((x1 - x0) * (y2 - y0) - (x2 - x0) * (y1 - y0)) < 1e-12) return;
            m.AddTriangle(new Vec3(x0, y0, topZ), new Vec3(x1, y1, topZ), new Vec3(x2, y2, topZ));       // CCW nhìn từ trên
            m.AddTriangle(new Vec3(x0, y0, zb), new Vec3(x2, y2, zb), new Vec3(x1, y1, zb));             // mặt dưới: đảo chiều
        }
        foreach (var t in Trapezoids(loops, f => f[0] && !f.Skip(1).Any(h => h)))
        {
            Tri(t.Xa, t.Ya0, t.Xb, t.Yb0, t.Xb, t.Yb1);
            Tri(t.Xa, t.Ya0, t.Xb, t.Yb1, t.Xa, t.Ya1);
        }
        for (int k = 0; k < loops.Count; k++)
        {
            var p = loops[k].ToList();
            if ((EarClipper.SignedArea(p) > 0) != (k == 0)) p.Reverse();                                  // biên ngoài CCW, lỗ CW
            for (int i = 0; i < p.Count; i++)
            {
                P2 a = p[i], b = p[(i + 1) % p.Count];
                m.AddFlatQuad(new Vec3(a.X, a.Y, zb), new Vec3(b.X, b.Y, zb), new Vec3(b.X, b.Y, topZ), new Vec3(a.X, a.Y, topZ));
            }
        }
        return m;
    }
}
