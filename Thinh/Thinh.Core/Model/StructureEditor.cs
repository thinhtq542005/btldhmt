// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (sửa lưới trục và tầng, cấu kiện đi theo), đã kiểm chứng: Tests kiểm dời trục, thêm/xóa trục, đổi chiều cao tầng, chèn/xóa tầng, các ca nhập sai.
using EtabsMini.Core.Drawing;
namespace EtabsMini.Core;

/// <summary>Một đường trục trong bảng sửa: OldIndex = vị trí cũ (null: trục mới thêm).</summary>
public sealed record GridLineRow(int? OldIndex, double Coord);
/// <summary>Một tầng trong bảng sửa, liệt kê từ dưới lên: OldIndex = vị trí cũ (null: tầng mới thêm), Height = chiều cao tầng.</summary>
public sealed record StoryRow(int? OldIndex, string Name, double Height);

/// <summary>
/// Sửa lưới trục và tầng. Cấu kiện gắn với tầng nên khi đổi chiều cao tầng, đỉnh và chân của nó đi theo.
/// Khi dời trục có thể cho cấu kiện đi theo: điểm nằm trên trục dời đúng bằng trục, điểm nằm giữa hai trục được nội suy tuyến tính.
/// </summary>
public static class StructureEditor
{
    public const int MaxLines = 26, MaxStories = 60;            // tối đa 26 trục vì trục chữ dùng A–Z

    public static void Validate(IReadOnlyList<double> x, IReadOnlyList<double> y, IReadOnlyList<Story> stories)
    {
        foreach (var (l, name) in new[] { (x, "X"), (y, "Y") })
        {
            if (l.Count < 2 || l.Count > MaxLines) throw new ArgumentException($"Phương {name} cần từ 2 đến {MaxLines} đường trục.");
            for (int i = 0; i < l.Count; i++)
            {
                if (double.IsNaN(l[i]) || Math.Abs(l[i]) > 10000) throw new ArgumentException($"Tọa độ trục phương {name} phải là số trong khoảng ±10000 m.");
                if (i > 0 && l[i] - l[i - 1] < 0.1) throw new ArgumentException($"Hai trục phương {name} phải cách nhau ít nhất 0,1 m.");
            }
        }
        if (stories.Count < 1 || stories.Count > MaxStories) throw new ArgumentException($"Cần từ 1 đến {MaxStories} tầng.");
        double z = 0;
        foreach (Story s in stories) { if (!(s.Elevation - z >= 0.5 && s.Elevation - z <= 50)) throw new ArgumentException($"Chiều cao tầng {s.Name} phải từ 0,5 đến 50 m."); z = s.Elevation; }
        if (stories.Select(s => s.Name).Distinct().Count() != stories.Count) throw new ArgumentException("Tên tầng bị trùng.");
    }

    /// <summary>Tính trạng thái mới; không sửa mô hình m. Cấu kiện của tầng bị xóa cũng bị xóa.</summary>
    public static ModelState Apply(StructuralModel m, IEnumerable<GridLineRow> rowsX, IEnumerable<GridLineRow> rowsY, IReadOnlyList<StoryRow> rowsZ,
                                   bool moveWithGrid, bool copyToNewStories)
    {
        var rx = rowsX.OrderBy(r => r.Coord).ToList(); var ry = rowsY.OrderBy(r => r.Coord).ToList();
        var stories = new List<Story>(); double z = 0;
        foreach (var r in rowsZ)
        {
            if (string.IsNullOrWhiteSpace(r.Name)) throw new ArgumentException("Có tầng chưa đặt tên.");
            stories.Add(new Story(r.Name.Trim(), Math.Round(z += r.Height, 6)));
        }
        double[] x = rx.Select(r => r.Coord).ToArray(), y = ry.Select(r => r.Coord).ToArray();
        Validate(x, y, stories);
        Func<double, double> fx = v => v, fy = v => v;
        if (moveWithGrid) { fx = LineMap(m.Grid.X, rx, "X"); fy = LineMap(m.Grid.Y, ry, "Y"); }

        // Tầng cũ i → tầng mới; mốc cho cấu kiện không nằm gọn trong một tầng
        double[] oldZ = m.Stories.Select(s => s.Elevation).ToArray();
        var target = new Dictionary<int, int>();
        for (int k = 0; k < rowsZ.Count; k++) if (rowsZ[k].OldIndex is int o) target[o] = k;
        double Below(int k) => k == 0 ? 0 : stories[k - 1].Elevation;
        var marks = new List<(double From, double To)> { (0, 0) };
        foreach (var (o, k) in target.OrderBy(t => t.Key)) marks.Add((oldZ[o], stories[k].Elevation));

        var pool = new List<Node>();
        Node At(Vec3 p) { foreach (Node n in pool) if ((n.Position - p).Length < 1e-3) return n; var nn = new Node(pool.Count + 1, p); pool.Add(nn); return nn; }

        var result = new List<StructuralElement>();
        foreach (var e in m.Elements)
        {
            double top = ElementInfo.TopZ(e); int s = Array.FindIndex(oldZ, v => Math.Abs(v - top) < 1e-3);
            Func<Vec3, Vec3> fz;
            if (s >= 0)
            {
                if (!target.TryGetValue(s, out int k)) continue;                                    // tầng của cấu kiện đã bị xóa
                fz = EditTools.StoryMap(s == 0 ? 0 : oldZ[s - 1], top, Below(k), stories[k].Elevation);
            }
            else fz = p => new Vec3(p.X, p.Y, Interpolate(marks, p.Z));
            result.Add(ElementCloner.Clone(e, p => { Vec3 q = fz(p); return new Vec3(fx(q.X), fy(q.Y), q.Z); }, At, keep: true));
        }

        if (copyToNewStories)
            for (int k = 1; k < rowsZ.Count; k++)
            {
                if (rowsZ[k].OldIndex != null) continue;
                double a = stories[k - 1].Elevation;
                var src = result.Where(e => Math.Abs(ElementInfo.TopZ(e) - a) < 1e-3).ToList();
                var map = EditTools.StoryMap(Below(k - 1), a, a, stories[k].Elevation);
                result.AddRange(src.Select(e => ElementCloner.Clone(e, map, At, keep: false)));
            }
        var used = result.Select(e => e.Name).Where(n => n != "").ToHashSet(); var next = new Dictionary<string, int>();
        foreach (var e in result.Where(e => e.Name == ""))
        {
            string p = NameSource.Prefix(e); int k = next.GetValueOrDefault(p, 1);
            while (!used.Add(p + k)) k++;
            e.Name = p + k; next[p] = k + 1;
        }
        return new ModelState(x, y, stories.ToArray(), result.ToArray());
    }

    private static Func<double, double> LineMap(IReadOnlyList<double> old, List<GridLineRow> rows, string axis)
    {
        var marks = rows.Where(r => r.OldIndex != null).Select(r => (From: old[r.OldIndex.Value], To: r.Coord)).OrderBy(t => t.From).ToList();
        for (int i = 1; i < marks.Count; i++)
            if (marks[i].To <= marks[i - 1].To) throw new ArgumentException($"Trục phương {axis} không được dời vượt qua trục bên cạnh khi cấu kiện đi theo trục.");
        return v => Interpolate(marks, v);
    }

    /// <summary>Nội suy tuyến tính từng khoảng giữa các mốc; ngoài mốc đầu/cuối thì tịnh tiến theo mốc gần nhất.</summary>
    private static double Interpolate(List<(double From, double To)> marks, double v)
    {
        if (marks.Count == 0) return v;
        foreach (var (f, t) in marks) if (Math.Abs(v - f) < 1e-6) return t;
        if (v < marks[0].From) return v + marks[0].To - marks[0].From;
        for (int i = 1; i < marks.Count; i++)
            if (v < marks[i].From)
                return Math.Round(marks[i - 1].To + (v - marks[i - 1].From) * (marks[i].To - marks[i - 1].To) / (marks[i].From - marks[i - 1].From), 6);
        return v + marks[^1].To - marks[^1].From;
    }
}
