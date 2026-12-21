// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Model/StructuralModel.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: chỉ namespace.
namespace EtabsMini.Core;

/// <summary>Gốc của mô hình: lưới trục, tầng, nút, cấu kiện. Không biết gì về giao diện – chỉ phát sự kiện.</summary>
public sealed class StructuralModel
{
    public GridSystem Grid { get; } = new();
    public List<Story> Stories { get; } = new();
    public List<Node> Nodes { get; } = new();
    public List<StructuralElement> Elements { get; } = new();
    private int _nextId = 1;

    public event Action<StructuralElement> ElementAdded, ElementRemoved, ElementChanged;

    /// <summary>Tìm nút đã có (sai số 1 mm) hoặc tạo mới → các cấu kiện gặp nhau dùng chung nút.</summary>
    public Node NodeAt(double x, double y, double z)
    {
        var p = new Vec3(x, y, z);
        Node n = Nodes.FirstOrDefault(k => (k.Position - p).Length < 1e-3);
        if (n == null) Nodes.Add(n = new Node(_nextId++, p));
        return n;
    }
    public Node NodeAt(Vec3 p) => NodeAt(p.X, p.Y, p.Z);

    /// <summary>Dùng khi mở tệp: thêm nút với id cho trước.</summary>
    public Node AddNode(int id, Vec3 p)
    {
        if (Nodes.Any(n => n.Id == id)) throw new InvalidDataException("Trùng id nút: " + id);
        var node = new Node(id, p); Nodes.Add(node); _nextId = Math.Max(_nextId, id + 1); return node;
    }

    public void Add(StructuralElement e) { Elements.Add(e); ElementAdded?.Invoke(e); }
    public void Remove(StructuralElement e) { if (Elements.Remove(e)) ElementRemoved?.Invoke(e); }
    public void NotifyChanged(StructuralElement e) => ElementChanged?.Invoke(e);

    public double TotalVolume => Elements.Sum(e => e.Volume);       // đa hình: không cần biết loại

    /// <summary>Sinh khung theo lưới: cột tại mọi giao điểm trục × tầng, dầm nối các nút kề nhau.</summary>
    public void BuildFrameFromGrid(ISection column, ISection beam)
    {
        double z0 = 0; int c = 1, d = 1;
        foreach (Story st in Stories.OrderBy(s => s.Elevation))
        {
            double z1 = st.Elevation;
            foreach (double gx in Grid.X)
                foreach (double gy in Grid.Y)
                    Add(new Column(NodeAt(gx, gy, z0), NodeAt(gx, gy, z1), column) { Name = "C" + c++ });
            foreach (double gy in Grid.Y)
                for (int i = 0; i + 1 < Grid.X.Count; i++)
                    Add(new Beam(NodeAt(Grid.X[i], gy, z1), NodeAt(Grid.X[i + 1], gy, z1), beam) { Name = "D" + d++ });
            foreach (double gx in Grid.X)
                for (int j = 0; j + 1 < Grid.Y.Count; j++)
                    Add(new Beam(NodeAt(gx, Grid.Y[j], z1), NodeAt(gx, Grid.Y[j + 1], z1), beam) { Name = "D" + d++ });
            z0 = z1;
        }
    }

    /// <summary>Hộp bao của toàn mô hình (dùng cho zoom extents).</summary>
    public (Vec3 Min, Vec3 Max) Bounds()
    {
        if (Nodes.Count == 0) return (Vec3.Zero, new Vec3(1, 1, 1));
        return (new Vec3(Nodes.Min(n => n.Position.X), Nodes.Min(n => n.Position.Y), Nodes.Min(n => n.Position.Z)),
                new Vec3(Nodes.Max(n => n.Position.X), Nodes.Max(n => n.Position.Y), Nodes.Max(n => n.Position.Z)));
    }
}
