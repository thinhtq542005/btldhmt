// Học phần Đồ họa máy tính (HUCE) – Lab 11b: sàn, tường và thư viện texture
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Windows.Media.Media3D;

namespace Lab11b_SanTuongTexture;

/// <summary>Các phần của mô hình được gán vật liệu riêng.</summary>
public enum Part { FloorTop, SlabEdge, WallOutside, WallInside, WallEdge }

/// <summary>Một phòng chữ nhật: sàn + 4 tường + cửa đi, cửa sổ. Kích thước tính theo trục tường (m).</summary>
public sealed class RoomModel
{
    public double Length { get; set; } = 6.0;          // theo X (trục 1 → 2)
    public double Width { get; set; } = 4.5;           // theo Y (trục A → B)
    public double Height { get; set; } = 3.3;          // chiều cao tường tính từ mặt sàn
    public double WallThickness { get; set; } = 0.22;
    public double SlabThickness { get; set; } = 0.15;
    public double SlabMargin { get; set; } = 0.6;      // sàn nhô ra ngoài mép tường (hiên)
    public bool WithOpenings { get; set; } = true;

    public FloorSlab Slab { get; private set; }
    public List<Wall> Walls { get; } = new();

    public static string PartName(Part p) => p switch
    {
        Part.FloorTop => "Mặt sàn (lớp lát)",
        Part.SlabEdge => "Cạnh và đáy sàn",
        Part.WallOutside => "Tường – mặt ngoài",
        Part.WallInside => "Tường – mặt trong",
        _ => "Đỉnh tường, má cửa"
    };

    /// <summary>Tạo lại sàn và tường từ các tham số hiện tại.</summary>
    public void CreateElements()
    {
        double L = Length, W = Width, t = WallThickness, e = t / 2 + SlabMargin;
        Slab = new FloorSlab { X0 = -e, Y0 = -e, X1 = L + e, Y1 = W + e, TopZ = 0, Thickness = SlabThickness };

        // Bốn tường theo chiều NGƯỢC kim đồng hồ (nhìn từ trên xuống) → bên trái luôn là phía trong phòng.
        // Nối góc: tường trước/sau kéo dài t/2 ở hai đầu; tường phải/trái rút ngắn t/2 → khít, không chồng.
        Walls.Clear();
        Walls.Add(MakeWall("Tường trục A", new(0, 0, 0), new(L, 0, 0), +t / 2, 0));
        Walls.Add(MakeWall("Tường trục 2", new(L, 0, 0), new(L, W, 0), -t / 2, L));
        Walls.Add(MakeWall("Tường trục B", new(L, W, 0), new(0, W, 0), +t / 2, L + W));
        Walls.Add(MakeWall("Tường trục 1", new(0, W, 0), new(0, 0, 0), -t / 2, 2 * L + W));

        if (!WithOpenings) return;
        // Cửa đi D1 0,9 × 2,2 m và cửa sổ S1 1,4 × 1,3 m trên tường trục A; cửa sổ S2 1,2 m trên tường trục 2.
        AddIfFits(Walls[0], new Opening { Name = "D1", Offset = 0.8, Width = 0.9, Bottom = 0, Top = 2.2 });
        AddIfFits(Walls[0], new Opening { Name = "S1", Offset = L - 2.2, Width = 1.4, Bottom = 0.9, Top = 2.2 });
        AddIfFits(Walls[1], new Opening { Name = "S2", Offset = (W - 1.2) / 2, Width = 1.2, Bottom = 0.9, Top = 2.2 });
    }

    private Wall MakeWall(string name, Point3D a, Point3D b, double extend, double uOffset) => new()
    {
        Name = name, Start = a, End = b, Thickness = WallThickness, Height = Height,
        ExtendStart = extend, ExtendEnd = extend, UOffset = uOffset
    };

    /// <summary>Chỉ thêm lỗ khi nó nằm gọn trong tường và không chạm lỗ khác (cách tối thiểu 0,3 m).</summary>
    private void AddIfFits(Wall w, Opening o)
    {
        double gap = 0.3 + WallThickness / 2;
        if (o.Offset < gap || o.Offset + o.Width > w.Length - gap || o.Top > w.Height - 0.1) return;
        if (w.Openings.Any(x => o.Offset < x.Offset + x.Width + 0.3 && x.Offset < o.Offset + o.Width + 0.3)) return;
        w.Openings.Add(o);
    }

    /// <summary>Dựng lưới: mỗi phần (Part) một MeshGeometry3D để gán một vật liệu.</summary>
    public Dictionary<Part, MeshGeometry3D> BuildMeshes()
    {
        CreateElements();
        var b = Enum.GetValues<Part>().ToDictionary(p => p, _ => new MeshBuilder());
        Slab.Build(b[Part.FloorTop], b[Part.SlabEdge]);
        foreach (Wall w in Walls) w.Build(b[Part.WallOutside], b[Part.WallInside], b[Part.WallEdge]);
        return b.ToDictionary(kv => kv.Key, kv => kv.Value.ToMesh());
    }
}
