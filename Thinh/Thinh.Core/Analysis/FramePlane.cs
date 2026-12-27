// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (chọn khung phẳng theo trục lưới), đã kiểm chứng: Tests đếm cấu kiện khung trục B = 12 cột + 9 dầm, trục 2 = 15 cột + 12 dầm.
namespace EtabsMini.Core;

/// <summary>Khung phẳng: mặt phẳng y = hằng (trục chữ A, B, ...) hoặc x = hằng (trục số 1, 2, ...).</summary>
public sealed class FramePlane
{
    public char Axis { get; }                 // 'Y': y = const (trục chữ); 'X': x = const (trục số)
    public int Index { get; }
    public double Coord { get; }
    public FramePlane(char axis, int index, double coord) { Axis = axis; Index = index; Coord = coord; }

    public string Label => Axis == 'Y'
        ? FormattableString.Invariant($"Khung trục {GridSystem.YLabel(Index)} (y = {Coord:0.##} m)")
        : FormattableString.Invariant($"Khung trục {GridSystem.XLabel(Index)} (x = {Coord:0.##} m)");

    public Vec3 Normal => Axis == 'Y' ? Vec3.UnitY : Vec3.UnitX;

    /// <summary>Tất cả khung phẳng của lưới: các trục chữ trước, các trục số sau.</summary>
    public static List<FramePlane> All(GridSystem g)
    {
        var l = new List<FramePlane>();
        for (int j = 0; j < g.Y.Count; j++) l.Add(new FramePlane('Y', j, g.Y[j]));
        for (int i = 0; i < g.X.Count; i++) l.Add(new FramePlane('X', i, g.X[i]));
        return l;
    }

    public bool Contains(Node n) => Math.Abs((Axis == 'Y' ? n.Position.Y : n.Position.X) - Coord) < 1e-3;

    /// <summary>Cột và dầm có cả hai nút nằm trong mặt phẳng khung.</summary>
    public List<StructuralElement> Members(StructuralModel m)
        => m.Elements.Where(e => e is Column or Beam && ElementInfo.NodesOf(e).All(Contains)).ToList();

    /// <summary>Khung phẳng chỉ có chuyển vị trong mặt phẳng: bỏ thành phần theo pháp tuyến.</summary>
    public Vec3 ProjectDisplacement(Vec3 u) => u - Vec3.Dot(u, Normal) * Normal;

    public (Vec3 Min, Vec3 Max) Bounds(StructuralModel m)
    {
        var pts = Members(m).SelectMany(ElementInfo.NodesOf).Select(n => n.Position).ToList();
        if (pts.Count == 0) return (Vec3.Zero, new Vec3(1, 1, 1));
        return (new Vec3(pts.Min(p => p.X), pts.Min(p => p.Y), pts.Min(p => p.Z)),
                new Vec3(pts.Max(p => p.X), pts.Max(p => p.Y), pts.Max(p => p.Z)));
    }
}
