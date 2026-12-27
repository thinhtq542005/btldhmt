// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (lưu/mở mô hình dạng văn bản JSON bằng System.Text.Json có sẵn trong .NET), đã kiểm chứng: Tests lưu rồi mở lại khớp hoàn toàn, các ca tệp hỏng báo lỗi rõ ràng.
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace EtabsMini.Core.IO;

/// <summary>
/// Tệp mô hình dạng văn bản, cùng ý tưởng với .e2k của ETABS: lưới, tầng, danh sách ĐIỂM có số hiệu, rồi cấu kiện tham chiếu điểm theo số hiệu.
/// Tệp chỉ chứa THAM SỐ (tọa độ, tiết diện, chiều dày); lưới tam giác không lưu mà sinh lại khi mở.
/// </summary>
public static class ModelFile
{
    public const string Extension = ".etabsmini";
    private const string FormatId = "etabs-mini"; private const int Version = 1;

    private sealed class FileDto { public string Format { get; set; } public int Version { get; set; } public string Unit { get; set; } public double[] GridX { get; set; } public double[] GridY { get; set; } public List<StoryDto> Stories { get; set; } public List<PointDto> Points { get; set; } public List<ElementDto> Elements { get; set; } }
    private sealed class StoryDto { public string Name { get; set; } public double Elevation { get; set; } }
    private sealed class PointDto { public int Id { get; set; } public double X { get; set; } public double Y { get; set; } public double Z { get; set; } }
    private sealed class SectionDto { public string Shape { get; set; } public double[] Size { get; set; } }
    private sealed class ElementDto
    {
        public string Type { get; set; } public string Name { get; set; } public string Material { get; set; }
        public int[] Points { get; set; } public SectionDto Section { get; set; } public double? Thickness { get; set; } public double? Elevation { get; set; }
        public double[][] Boundary { get; set; } public double[][][] Openings { get; set; }
    }

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // ---------- ghi ----------
    public static string ToText(StructuralModel m)
    {
        static double[] P(P2 p) => new[] { p.X, p.Y };
        var f = new FileDto
        {
            Format = FormatId, Version = Version, Unit = "m", GridX = m.Grid.X.ToArray(), GridY = m.Grid.Y.ToArray(),
            Stories = m.Stories.Select(s => new StoryDto { Name = s.Name, Elevation = s.Elevation }).ToList(),
            Points = m.Nodes.Select(n => new PointDto { Id = n.Id, X = n.Position.X, Y = n.Position.Y, Z = n.Position.Z }).ToList(),
            Elements = m.Elements.Select(e => new ElementDto
            {
                Type = e switch { Column => "column", Beam => "beam", Wall => "wall", Slab => "slab", _ => throw new NotSupportedException(e.TypeName) },
                Name = e.Name, Material = e.Material.Name,
                Points = e.Nodes.Count > 0 ? e.Nodes.Select(n => n.Id).ToArray() : null,
                Section = ElementInfo.SectionOf(e) switch
                {
                    RectSection r => new SectionDto { Shape = "rect", Size = new[] { r.B, r.H } },
                    ISectionShape i => new SectionDto { Shape = "I", Size = new[] { i.H, i.Bf, i.Tw, i.Tf } },
                    _ => null
                },
                Thickness = e switch { Wall w => w.Thickness, Slab s => s.Thickness, _ => null },
                Elevation = (e as Slab)?.Elevation, Boundary = (e as Slab)?.Boundary.Select(P).ToArray(),
                Openings = e is Slab { Openings.Count: > 0 } t ? t.Openings.Select(o => o.Select(P).ToArray()).ToArray() : null
            }).ToList()
        };
        return JsonSerializer.Serialize(f, Options);
    }

    public static void Save(StructuralModel m, string path)
    {
        string text = ToText(m), tmp = path + ".tmp";                    // ghi ra tệp tạm rồi mới thay: đang ghi mà lỗi thì tệp cũ còn nguyên
        File.WriteAllText(tmp, text);
        File.Move(tmp, path, overwrite: true);
    }

    // ---------- đọc ----------
    public static ModelState Load(string path) => FromText(File.ReadAllText(path));

    /// <summary>Đọc và kiểm tra toàn bộ trước khi trả về: tệp hỏng thì ném InvalidDataException, mô hình đang mở không bị ảnh hưởng.</summary>
    public static ModelState FromText(string text)
    {
        FileDto f;
        try { f = JsonSerializer.Deserialize<FileDto>(text, Options); }
        catch (JsonException ex) { throw new InvalidDataException($"Tệp không phải JSON hợp lệ (dòng {(ex.LineNumber ?? 0) + 1})."); }
        if (f == null || f.Format != FormatId) throw new InvalidDataException("Đây không phải tệp mô hình của ETABS Mini.");
        if (f.Version != Version) throw new InvalidDataException($"Tệp thuộc phiên bản {f.Version}, chương trình chỉ đọc được phiên bản {Version}.");
        try
        {
            var stories = (f.Stories ?? new()).Select(s => new Story(s.Name, s.Elevation)).ToArray();
            StructureEditor.Validate(f.GridX ?? Array.Empty<double>(), f.GridY ?? Array.Empty<double>(), stories);
            var nodes = new Dictionary<int, Node>();
            foreach (var p in f.Points ?? new()) if (!nodes.TryAdd(p.Id, new Node(p.Id, new Vec3(p.X, p.Y, p.Z)))) throw new InvalidDataException("Trùng số hiệu điểm " + p.Id + ".");
            var list = new List<StructuralElement>();
            foreach (var d in f.Elements ?? new()) list.Add(Build(d, nodes));
            return new ModelState(f.GridX, f.GridY, stories, list.ToArray());
        }
        catch (ArgumentException ex) { throw new InvalidDataException(ex.Message); }
    }

    private static StructuralElement Build(ElementDto d, Dictionary<int, Node> nodes)
    {
        string who = $"Cấu kiện \"{d.Name}\": ";
        Node[] N(int count)
        {
            if (d.Points == null || d.Points.Length != count) throw new InvalidDataException(who + $"cần {count} điểm.");
            return d.Points.Select(i => nodes.TryGetValue(i, out Node n) ? n : throw new InvalidDataException(who + $"không có điểm số {i}.")).ToArray();
        }
        ISection Sec()
        {
            double[] v = d.Section?.Size;
            if (v == null || v.Any(k => !(k > 0))) throw new InvalidDataException(who + "tiết diện không hợp lệ.");
            return d.Section.Shape == "rect" && v.Length == 2 ? new RectSection(v[0], v[1])
                 : d.Section.Shape == "I" && v.Length == 4 ? new ISectionShape(v[0], v[1], v[2], v[3]) : throw new InvalidDataException(who + "không hiểu loại tiết diện.");
        }
        List<P2> Loop(double[][] a)
        {
            if (a == null || a.Any(p => p == null || p.Length != 2)) throw new InvalidDataException(who + "đường biên không hợp lệ.");
            var l = a.Select(p => new P2(p[0], p[1])).ToList();
            return PolygonRegion.IsSimple(l) ? l : throw new InvalidDataException(who + "đường biên tự cắt.");
        }
        double T() => d.Thickness is double t && t > 0 ? t : throw new InvalidDataException(who + "thiếu chiều dày.");
        var mat = MaterialDef.ByName(d.Material ?? MaterialDef.Concrete.Name); string name = d.Name ?? "";
        switch (d.Type)
        {
            case "column": case "beam":
                var n = N(2);
                if ((n[1].Position - n[0].Position).Length < 1e-3) throw new InvalidDataException(who + "hai đầu trùng nhau.");
                return d.Type == "column" ? new Column(n[0], n[1], Sec()) { Name = name, Material = mat } : new Beam(n[0], n[1], Sec()) { Name = name, Material = mat };
            case "wall": { var q = N(4); return new Wall(q[0], q[1], q[2], q[3], T()) { Name = name, Material = mat }; }
            case "slab":
                var s = new Slab(Loop(d.Boundary), d.Elevation ?? throw new InvalidDataException(who + "thiếu cao độ."), T()) { Name = name, Material = mat };
                foreach (var o in d.Openings ?? Array.Empty<double[][]>()) s.Openings.Add(Loop(o));
                return s;
            default: throw new InvalidDataException(who + $"không hiểu loại \"{d.Type}\".");
        }
    }
}
