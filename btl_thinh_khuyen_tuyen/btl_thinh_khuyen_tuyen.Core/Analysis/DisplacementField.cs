// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (trường chuyển vị nút: số liệu mô phỏng + nạp/xuất CSV), đã kiểm chứng: Tests kiểm chân cột u = 0, vòng CSV khép kín, các ca lỗi CSV có số dòng.
using System.Globalization;
namespace EtabsMini.Core;

/// <summary>
/// Chuyển vị nút u = (Ux, Uy, Uz) theo mét. Hình biến dạng: P' = P0 + k·u, k là hệ số phóng đại (thanh trượt).
/// Hai nguồn: (1) số liệu MÔ PHỎNG do chương trình tự sinh – chỉ để trình diễn đồ họa, KHÔNG phải kết quả tính kết cấu;
/// (2) tệp CSV (X, Y, Z, Ux, Uy, Uz) xuất từ ETABS hoặc do người dùng soạn.
/// </summary>
public sealed class DisplacementField
{
    private readonly Dictionary<int, Vec3> _u = new();
    public bool IsSynthetic { get; private set; }
    public string Source { get; private set; } = "";
    public int Count => _u.Count;

    public bool Has(Node n) => _u.ContainsKey(n.Id);
    public Vec3 Get(Node n) => _u.TryGetValue(n.Id, out var u) ? u : Vec3.Zero;
    public double Magnitude(Node n) => Get(n).Length;
    public Vec3 Deformed(Node n, double k) => n.Position + k * Get(n);
    public double MaxMagnitude => _u.Count == 0 ? 0 : _u.Values.Max(v => v.Length);
    public void Set(Node n, Vec3 u) => _u[n.Id] = u;

    /// <summary>|u| lớn nhất của cấu kiện: cột/dầm theo hai nút; sàn theo các nút cùng cao độ nằm trong hộp bao mặt bằng.</summary>
    public double MaxMagnitudeOf(StructuralElement e, StructuralModel m)
    {
        if (e is Slab s)
        {
            double x0 = s.Boundary.Min(p => p.X), x1 = s.Boundary.Max(p => p.X), y0 = s.Boundary.Min(p => p.Y), y1 = s.Boundary.Max(p => p.Y);
            return m.Nodes.Where(n => Math.Abs(n.Position.Z - s.Elevation) < 1e-3 && n.Position.X >= x0 - 1e-3 && n.Position.X <= x1 + 1e-3
                                      && n.Position.Y >= y0 - 1e-3 && n.Position.Y <= y1 + 1e-3)
                          .Select(Magnitude).DefaultIfEmpty(0).Max();
        }
        return ElementInfo.NodesOf(e).Select(Magnitude).DefaultIfEmpty(0).Max();
    }

    /// <summary>Số liệu mô phỏng: nhà chịu tải ngang theo X (độ lệch tầng tăng theo chiều cao), có xoắn nhẹ quanh trục đứng và võng nhẹ theo Z.</summary>
    public static DisplacementField Synthetic(StructuralModel m)
    {
        var f = new DisplacementField { IsSynthetic = true, Source = "Số liệu mô phỏng (không phải kết quả tính)" };
        if (m.Nodes.Count == 0) return f;
        var (lo, hi) = m.Bounds();
        double hTot = Math.Max(hi.Z - lo.Z, 1e-6), xc = (lo.X + hi.X) / 2, yc = (lo.Y + hi.Y) / 2, lx = Math.Max(hi.X - lo.X, 1e-6);
        foreach (Node n in m.Nodes)
        {
            Vec3 p = n.Position;
            if (p.Z - lo.Z < 1e-6) { f._u[n.Id] = Vec3.Zero; continue; }          // chân cột ngàm: u = 0
            double h = (p.Z - lo.Z) / hTot, theta = 0.0006 * h * h, r = (p.X - xc) / (lx / 2);
            double ux = 0.030 * Math.Pow(h, 1.6) - theta * (p.Y - yc);
            double uy = theta * (p.X - xc);
            double uz = -0.0004 * p.Z - 0.0012 * h * (1 - r * r);
            f._u[n.Id] = new Vec3(ux, uy, uz);
        }
        return f;
    }

    // ---------- CSV ----------
    private static string[] Split(string line, char sep) => line.Split(sep).Select(t => t.Trim()).ToArray();

    /// <summary>Đọc CSV: tiêu đề X,Y,Z,Ux,Uy,Uz (hậu tố đơn vị tùy chọn như "Ux (mm)"), phân cách , ; hoặc Tab; dấu ; kéo theo số thập phân dùng dấu phẩy.</summary>
    public static DisplacementField FromCsv(string text, StructuralModel m, out int unmatched)
    {
        unmatched = 0;
        var lines = text.TrimStart('\uFEFF').Split('\n').Select(l => l.TrimEnd('\r')).ToList();
        int head = lines.FindIndex(l => l.Trim().Length > 0 && !l.TrimStart().StartsWith("#"));
        if (head < 0) throw new InvalidDataException("Tệp rỗng");
        char sep = lines[head].Contains(';') ? ';' : lines[head].Contains('\t') ? '\t' : ',';

        var col = new Dictionary<string, (int Index, double Factor)>();
        string[] names = Split(lines[head], sep);
        for (int c = 0; c < names.Length; c++)
        {
            string tok = names[c]; int p = tok.IndexOf('(');
            string name = (p < 0 ? tok : tok[..p]).Trim().ToLowerInvariant();
            string unit = p < 0 ? "" : tok[(p + 1)..].TrimEnd(')', ' ').ToLowerInvariant();
            double factor = unit == "mm" ? 0.001 : unit == "cm" ? 0.01 : 1.0;
            if (!col.ContainsKey(name)) col[name] = (c, factor);
        }
        foreach (string need in new[] { "x", "y", "z", "ux", "uy", "uz" })
            if (!col.ContainsKey(need)) throw new InvalidDataException($"Dòng {head + 1}: thiếu cột \"{need.ToUpperInvariant()}\" (cần X,Y,Z,Ux,Uy,Uz)");

        var f = new DisplacementField { IsSynthetic = false, Source = "Tệp CSV" };
        for (int ln = head + 1; ln < lines.Count; ln++)
        {
            string line = lines[ln];
            if (line.Trim().Length == 0 || line.TrimStart().StartsWith("#")) continue;
            string[] t = Split(line, sep);
            double Val(string key)
            {
                var (idx, fac) = col[key];
                if (idx >= t.Length) throw new InvalidDataException($"Dòng {ln + 1}: thiếu giá trị cột {key.ToUpperInvariant()}");
                string s = sep == ',' ? t[idx] : t[idx].Replace(',', '.');
                if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                    throw new InvalidDataException($"Dòng {ln + 1}: \"{t[idx]}\" không phải số (cột {key.ToUpperInvariant()})");
                return v * fac;
            }
            var pos = new Vec3(Val("x"), Val("y"), Val("z"));
            Vec3 u = new(Val("ux"), Val("uy"), Val("uz"));
            Node best = null; double bd = 2e-3;                                  // khớp nút trong 2 mm
            foreach (Node n in m.Nodes) { double d = (n.Position - pos).Length; if (d < bd) { bd = d; best = n; } }
            if (best == null) { unmatched++; continue; }
            f._u[best.Id] = u;
        }
        if (f._u.Count == 0) throw new InvalidDataException("Không có dòng nào khớp với nút của mô hình (kiểm tra tọa độ X, Y, Z theo mét)");
        return f;
    }

    public static DisplacementField LoadCsv(string path, StructuralModel m, out int unmatched)
        => FromCsv(File.ReadAllText(path), m, out unmatched);

    /// <summary>Xuất CSV: tọa độ theo m, chuyển vị theo mm; đọc lại bằng FromCsv cho kết quả như cũ.</summary>
    public string ToCsv(StructuralModel m)
    {
        var sb = new System.Text.StringBuilder("X (m),Y (m),Z (m),Ux (mm),Uy (mm),Uz (mm)\r\n");
        string F(double v) => (v).ToString("0.####", CultureInfo.InvariantCulture);
        foreach (Node n in m.Nodes)
        {
            Vec3 u = Get(n);
            sb.Append(F(n.Position.X)).Append(',').Append(F(n.Position.Y)).Append(',').Append(F(n.Position.Z)).Append(',')
              .Append(F(u.X * 1000)).Append(',').Append(F(u.Y * 1000)).Append(',').Append(F(u.Z * 1000)).Append("\r\n");
        }
        return sb.ToString();
    }
}
