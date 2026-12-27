// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Model/Elements.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: namespace; 26/12/2026 thêm Nodes/SetNode cho cấu kiện và lỗ mở (Openings) cho sàn.
namespace EtabsMini.Core;

/// <summary>Nút: điểm trong không gian mà cấu kiện tham chiếu tới. Hai cấu kiện gặp nhau dùng chung một nút.</summary>
public sealed class Node
{
    public int Id { get; }
    public Vec3 Position { get; set; }
    public Node(int id, Vec3 position) { Id = id; Position = position; }
}

/// <summary>Tầng: tên và cao độ mặt sàn (m). Ví dụ về đóng gói: cao độ chỉ đổi qua MoveTo.</summary>
public sealed class Story
{
    public string Name { get; }
    public double Elevation { get; private set; }
    public Story(string name, double elevation)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Thiếu tên tầng");
        Name = name; Elevation = elevation;
    }
    public void MoveTo(double z) => Elevation = z;
}

/// <summary>Lưới trục vuông góc: tọa độ các trục theo X (trục số) và theo Y (trục chữ).</summary>
public sealed class GridSystem
{
    public List<double> X { get; } = new();
    public List<double> Y { get; } = new();
    public static string XLabel(int i) => (i + 1).ToString();
    public static string YLabel(int j) => ((char)('A' + j)).ToString();
}

/// <summary>Lớp cơ sở trừu tượng của mọi cấu kiện.</summary>
public abstract class StructuralElement
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public MaterialDef Material { get; set; } = MaterialDef.Concrete;

    public abstract string TypeName { get; }
    public abstract double Volume { get; }            // m³
    public abstract MeshData BuildMesh();             // sinh hình

    /// <summary>Các nút mà cấu kiện tham chiếu (sàn không dùng nút nên rỗng). Mô hình dựa vào đây để đếm nút dùng chung.</summary>
    public virtual IReadOnlyList<Node> Nodes => Array.Empty<Node>();
    /// <summary>Thay nút thứ k (dùng khi hai nút trùng vị trí được nhập làm một).</summary>
    public virtual void SetNode(int k, Node n) { }

    public double Weight => Volume * Material.Density;   // kg – viết một lần, đúng cho mọi lớp con
}

/// <summary>Cột: nút dưới I, nút trên J.</summary>
public sealed class Column : StructuralElement
{
    public Node I { get; set; }
    public Node J { get; set; }
    public ISection Section { get; set; }
    public Column(Node i, Node j, ISection section) { I = i; J = j; Section = section; }

    public override string TypeName => "Cột";
    public override IReadOnlyList<Node> Nodes => new[] { I, J };
    public override void SetNode(int k, Node n) { if (k == 0) I = n; else J = n; }
    public double Length => (J.Position - I.Position).Length;
    public override double Volume => Section.Area * Length;
    public override MeshData BuildMesh()
    {
        // Tiết diện cột đặt đối xứng quanh trục: dời gốc từ "giữa mặt trên" về tâm
        var o = Section.Outline();
        double zc = (o.Min(p => p.Y) + o.Max(p => p.Y)) / 2;
        return Extruder.Extrude(o.Select(p => new P2(p.X, p.Y - zc)).ToList(), I.Position, J.Position);
    }
}

/// <summary>Dầm: nút đầu I, nút cuối J; mặt trên tiết diện trùng trục I – J.</summary>
public sealed class Beam : StructuralElement
{
    public Node I { get; set; }
    public Node J { get; set; }
    public ISection Section { get; set; }
    public Beam(Node i, Node j, ISection section) { I = i; J = j; Section = section; }

    public override string TypeName => "Dầm";
    public override IReadOnlyList<Node> Nodes => new[] { I, J };
    public override void SetNode(int k, Node n) { if (k == 0) I = n; else J = n; }
    public double Length => (J.Position - I.Position).Length;
    public override double Volume => Section.Area * Length;
    public override MeshData BuildMesh() => Extruder.Extrude(Section.Outline(), I.Position, J.Position);
}

/// <summary>Sàn: đường biên đa giác trên mặt bằng, cao độ mặt trên, chiều dày và các lỗ mở (thang, giếng trời).</summary>
public sealed class Slab : StructuralElement
{
    public List<P2> Boundary { get; }
    /// <summary>Các lỗ mở: mỗi lỗ là một đa giác đơn nằm trong đường biên, không chồng lên nhau.</summary>
    public List<List<P2>> Openings { get; } = new();
    public double Elevation { get; set; }
    public double Thickness { get; set; }
    public Slab(IEnumerable<P2> boundary, double elevation, double thickness)
    {
        Boundary = boundary.ToList();
        if (Boundary.Count < 3) throw new ArgumentException("Sàn cần ít nhất 3 đỉnh");
        if (thickness <= 0) throw new ArgumentException("Chiều dày sàn phải dương");
        Elevation = elevation; Thickness = thickness;
    }

    public override string TypeName => "Sàn";
    /// <summary>Diện tích đã trừ lỗ.</summary>
    public double Area => Math.Abs(EarClipper.SignedArea(Boundary)) - Openings.Sum(o => Math.Abs(EarClipper.SignedArea(o)));
    public override double Volume => Area * Thickness;
    public override MeshData BuildMesh() => PolygonRegion.ExtrudeSlab(Boundary, Openings, Elevation, Thickness);
}
