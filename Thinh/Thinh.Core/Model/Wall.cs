// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (tường = phần tử vỏ thẳng đứng 4 nút, chiều dày), đã kiểm chứng: Tests kiểm thể tích, lưới kín, chiều pháp tuyến.
namespace EtabsMini.Core;

/// <summary>
/// Tường: phần tử vỏ (shell) thẳng đứng xác định bởi 4 nút I, J (chân) và JTop, ITop (đỉnh) cùng chiều dày.
/// Mặt trung bình của tường đi qua 4 nút; khối thật có được bằng cách mở rộng ra mỗi bên nửa chiều dày.
/// </summary>
public sealed class Wall : StructuralElement
{
    public Node I { get; private set; }
    public Node J { get; private set; }
    public Node JTop { get; private set; }
    public Node ITop { get; private set; }
    public double Thickness { get; set; }

    public Wall(Node i, Node j, Node jTop, Node iTop, double thickness)
    {
        if (thickness <= 0) throw new ArgumentException("Chiều dày tường phải dương");
        I = i; J = j; JTop = jTop; ITop = iTop; Thickness = thickness;
        if (Length < 1e-3) throw new ArgumentException("Hai đầu tường trùng nhau");
        if (Height < 1e-3) throw new ArgumentException("Chiều cao tường phải dương");
    }

    public override string TypeName => "Tường";
    public override IReadOnlyList<Node> Nodes => new[] { I, J, JTop, ITop };
    public override void SetNode(int k, Node n) { switch (k) { case 0: I = n; break; case 1: J = n; break; case 2: JTop = n; break; default: ITop = n; break; } }

    public double Length { get { double dx = J.Position.X - I.Position.X, dy = J.Position.Y - I.Position.Y; return Math.Sqrt(dx * dx + dy * dy); } }
    public double Height => JTop.Position.Z - I.Position.Z;
    public double Area => Length * Height;
    public override double Volume => Area * Thickness;

    /// <summary>Hình chữ nhật dài Length, rộng t trên mặt bằng: dời hai đầu theo pháp tuyến n = (−dy, dx)/L một đoạn ±t/2.</summary>
    public List<P2> PlanOutline(double t)
    {
        Vec3 a = I.Position, b = J.Position; double l = Length;
        double nx = -(b.Y - a.Y) / l * t / 2, ny = (b.X - a.X) / l * t / 2;
        return new List<P2> { new(a.X - nx, a.Y - ny), new(b.X - nx, b.Y - ny), new(b.X + nx, b.Y + ny), new(a.X + nx, a.Y + ny) };
    }

    /// <summary>Đùn hình chữ nhật mặt bằng từ chân lên đỉnh tường.</summary>
    public override MeshData BuildMesh() => Extruder.ExtrudeSlab(PlanOutline(Thickness), JTop.Position.Z, Height);
}
