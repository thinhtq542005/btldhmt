// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace MiniProject3D.Core.IO;

// ---- DTO: các record phẳng chỉ dùng để lưu; cấu kiện tham chiếu nút bằng id
public sealed record GridDto(double[] X, double[] Y);
public sealed record StoryDto(string Name, double Elevation);
public sealed record NodeDto(int Id, double X, double Y, double Z);

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ColumnDto), "column")]
[JsonDerivedType(typeof(BeamDto), "beam")]
[JsonDerivedType(typeof(SlabDto), "slab")]
public abstract record ElementDto(string Name, string Material);
public sealed record ColumnDto(string Name, string Material, int I, int J, string Section) : ElementDto(Name, Material);
public sealed record BeamDto(string Name, string Material, int I, int J, string Section) : ElementDto(Name, Material);
public sealed record SlabDto(string Name, string Material, double[][] Boundary, double Elevation, double Thickness) : ElementDto(Name, Material);

public sealed record ModelDto(int Version, GridDto Grid, StoryDto[] Stories, NodeDto[] Nodes, ElementDto[] Elements);

/// <summary>Lưu / mở mô hình dạng JSON. Chỉ lưu dữ liệu, không lưu lưới tam giác.
/// Lưu ý (.NET 8): trường "type" phải đứng ĐẦU mỗi cấu kiện trong tệp JSON.</summary>
public static class ModelSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping     // giữ nguyên chữ tiếng Việt
    };

    public static ModelDto ToDto(StructuralModel m) => new(1,
        new GridDto(m.Grid.X.ToArray(), m.Grid.Y.ToArray()),
        m.Stories.Select(s => new StoryDto(s.Name, s.Elevation)).ToArray(),
        m.Nodes.Select(n => new NodeDto(n.Id, n.Position.X, n.Position.Y, n.Position.Z)).ToArray(),
        m.Elements.Select<StructuralElement, ElementDto>(e => e switch
        {
            Column c => new ColumnDto(c.Name, c.Material.Name, c.I.Id, c.J.Id, c.Section.Name),
            Beam b => new BeamDto(b.Name, b.Material.Name, b.I.Id, b.J.Id, b.Section.Name),
            Slab s => new SlabDto(s.Name, s.Material.Name, s.Boundary.Select(p => new[] { p.X, p.Y }).ToArray(), s.Elevation, s.Thickness),
            _ => throw new NotSupportedException(e.TypeName)
        }).ToArray());

    public static StructuralModel FromDto(ModelDto d)
    {
        if (d == null || d.Grid == null || d.Nodes == null || d.Elements == null) throw new InvalidDataException("Tệp mô hình thiếu trường bắt buộc");
        var m = new StructuralModel();
        m.Grid.X.AddRange(d.Grid.X ?? Array.Empty<double>()); m.Grid.Y.AddRange(d.Grid.Y ?? Array.Empty<double>());
        foreach (var s in d.Stories ?? Array.Empty<StoryDto>()) m.Stories.Add(new Story(s.Name, s.Elevation));
        var byId = new Dictionary<int, Node>();
        foreach (var n in d.Nodes) byId[n.Id] = m.AddNode(n.Id, new Vec3(n.X, n.Y, n.Z));      // nút trước
        Node Find(int id, string owner) => byId.TryGetValue(id, out var n) ? n
            : throw new InvalidDataException($"Cấu kiện {owner} tham chiếu nút id = {id} không tồn tại");
        foreach (var e in d.Elements)                                                           // cấu kiện sau
        {
            StructuralElement el = e switch
            {
                ColumnDto c => new Column(Find(c.I, c.Name), Find(c.J, c.Name), SectionFactory.Parse(c.Section)),
                BeamDto b => new Beam(Find(b.I, b.Name), Find(b.J, b.Name), SectionFactory.Parse(b.Section)),
                SlabDto s => new Slab(s.Boundary.Select(p => new P2(p[0], p[1])), s.Elevation, s.Thickness),
                _ => throw new InvalidDataException("Loại cấu kiện không hỗ trợ")
            };
            el.Name = e.Name; el.Material = MaterialDef.ByName(e.Material ?? MaterialDef.Concrete.Name);
            m.Add(el);
        }
        return m;
    }

    public static string ToJson(StructuralModel m) => JsonSerializer.Serialize(ToDto(m), Options);
    public static StructuralModel FromJson(string json)
    {
        try { return FromDto(JsonSerializer.Deserialize<ModelDto>(json, Options)); }
        catch (JsonException ex) { throw new InvalidDataException("JSON sai cú pháp hoặc sai cấu trúc: " + ex.Message, ex); }
        catch (FormatException ex) { throw new InvalidDataException(ex.Message, ex); }
    }
    public static void Save(StructuralModel m, string path) => File.WriteAllText(path, ToJson(m));
    public static StructuralModel Load(string path) => FromJson(File.ReadAllText(path));
}
