// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Model/StructuralModel.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: namespace; 26/12/2026 thêm đếm nút dùng chung (nút không còn ai dùng thì bỏ), chụp/khôi phục trạng thái, tra tầng.
namespace EtabsMini.Core;

/// <summary>Gốc của mô hình: lưới trục, tầng, nút, cấu kiện. Không biết gì về giao diện – chỉ phát sự kiện.</summary>
public sealed class StructuralModel
{
    public GridSystem Grid { get; } = new();
    public List<Story> Stories { get; } = new();
    public List<Node> Nodes { get; } = new();
    public List<StructuralElement> Elements { get; } = new();
    private int _nextId = 1;
    private readonly Dictionary<Node, int> _use = new();             // nút → số cấu kiện đang dùng

    public event Action<StructuralElement> ElementAdded, ElementRemoved, ElementChanged;
    /// <summary>Lưới, tầng hoặc cả mô hình vừa thay đổi (mở tệp, sửa lưới, hoàn tác việc sửa lưới).</summary>
    public event Action StructureChanged;

    /// <summary>Tìm nút đã có (sai số 1 mm) hoặc tạo mới → các cấu kiện gặp nhau dùng chung nút.</summary>
    public Node NodeAt(double x, double y, double z)
    {
        var p = new Vec3(x, y, z);
        Node n = FindNode(p);
        if (n == null) { Nodes.Add(n = new Node(_nextId++, p)); _use[n] = 0; }
        return n;
    }
    public Node NodeAt(Vec3 p) => NodeAt(p.X, p.Y, p.Z);
    private Node FindNode(Vec3 p) { foreach (Node k in Nodes) if ((k.Position - p).Length < 1e-3) return k; return null; }

    /// <summary>Như NodeAt nhưng CHƯA ghi nút mới vào mô hình: nút chỉ được ghi khi cấu kiện dùng nó được thêm (Add).</summary>
    public Node PeekNode(Vec3 p) => FindNode(p) ?? new Node(_nextId++, p);

    /// <summary>Dùng khi mở tệp: thêm nút với id cho trước.</summary>
    public Node AddNode(int id, Vec3 p)
    {
        if (Nodes.Any(n => n.Id == id)) throw new InvalidDataException("Trùng id nút: " + id);
        var node = new Node(id, p); Nodes.Add(node); _use[node] = 0; _nextId = Math.Max(_nextId, id + 1); return node;
    }

    public void Add(StructuralElement e) { Attach(e, weld: true); Elements.Add(e); ElementAdded?.Invoke(e); }
    public void Remove(StructuralElement e) { if (!Elements.Remove(e)) return; Detach(e); ElementRemoved?.Invoke(e); }

    /// <summary>Ghi nhận các nút của cấu kiện. weld: nếu đã có nút khác ở cùng vị trí thì dùng chung nút đó.</summary>
    private void Attach(StructuralElement e, bool weld)
    {
        for (int k = 0; k < e.Nodes.Count; k++)
        {
            Node n = e.Nodes[k];
            if (!_use.ContainsKey(n))
            {
                Node same = weld ? FindNode(n.Position) : null;
                if (same != null) { e.SetNode(k, same); n = same; }
                else { Nodes.Add(n); _use[n] = 0; }
            }
            _use[n]++;
        }
    }

    /// <summary>Giảm bộ đếm; nút không còn cấu kiện nào dùng thì bỏ khỏi mô hình.</summary>
    private void Detach(StructuralElement e)
    {
        foreach (Node n in e.Nodes)
            if (_use.TryGetValue(n, out int c)) { if (c <= 1) { _use.Remove(n); Nodes.Remove(n); } else _use[n] = c - 1; }
    }

    // ---------- tầng ----------
    /// <summary>Tầng có cao độ z (sai số 1 mm), không có thì null.</summary>
    public Story StoryAt(double z) => Stories.FirstOrDefault(s => Math.Abs(s.Elevation - z) < 1e-3);
    /// <summary>Cao độ mức ngay dưới z: tầng thấp hơn gần nhất, hoặc chân công trình z = 0.</summary>
    public double ElevationBelow(double z) => Stories.Select(s => s.Elevation).Where(e => e < z - 1e-3).DefaultIfEmpty(0).Max();

    // ---------- trạng thái ----------
    public ModelState CaptureState() => new(Grid.X.ToArray(), Grid.Y.ToArray(), Stories.Select(s => new Story(s.Name, s.Elevation)).ToArray(), Elements.ToArray());

    /// <summary>Thay toàn bộ lưới, tầng, cấu kiện bằng trạng thái đã cho rồi báo StructureChanged.</summary>
    public void RestoreState(ModelState s)
    {
        Grid.X.Clear(); Grid.X.AddRange(s.X); Grid.Y.Clear(); Grid.Y.AddRange(s.Y);
        Stories.Clear(); Stories.AddRange(s.Stories.Select(k => new Story(k.Name, k.Elevation)));
        Elements.Clear(); Nodes.Clear(); _use.Clear();
        foreach (var e in s.Elements) { Attach(e, weld: false); Elements.Add(e); }
        if (Nodes.Count > 0) _nextId = Math.Max(_nextId, Nodes.Max(n => n.Id) + 1);
        StructureChanged?.Invoke();
    }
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

    /// <summary>Hộp bao của các cấu kiện (nút và đỉnh sàn). Mô hình chưa có cấu kiện: hộp của lưới trục × chiều cao nhà.</summary>
    public (Vec3 Min, Vec3 Max) Bounds()
    {
        var pts = Nodes.Select(n => n.Position)
                       .Concat(Elements.OfType<Slab>().SelectMany(s => s.Boundary.Select(p => new Vec3(p.X, p.Y, s.Elevation)))).ToList();
        if (pts.Count == 0) return GridBounds();
        return (new Vec3(pts.Min(p => p.X), pts.Min(p => p.Y), pts.Min(p => p.Z)), new Vec3(pts.Max(p => p.X), pts.Max(p => p.Y), pts.Max(p => p.Z)));
    }

    /// <summary>Hộp của lưới trục từ z = 0 đến tầng trên cùng.</summary>
    public (Vec3 Min, Vec3 Max) GridBounds()
    {
        if (Grid.X.Count == 0 || Grid.Y.Count == 0) return (Vec3.Zero, new Vec3(1, 1, 1));
        return (new Vec3(Grid.X.Min(), Grid.Y.Min(), 0), new Vec3(Grid.X.Max(), Grid.Y.Max(), Stories.Select(s => s.Elevation).DefaultIfEmpty(1).Max()));
    }

    /// <summary>Hợp của hộp cấu kiện và hộp lưới: dùng cho zoom toàn bộ khi mô hình mới vẽ được một phần.</summary>
    public (Vec3 Min, Vec3 Max) FullBounds()
    {
        var (a, b) = Bounds(); var (c, d) = GridBounds();
        return (new Vec3(Math.Min(a.X, c.X), Math.Min(a.Y, c.Y), Math.Min(a.Z, c.Z)), new Vec3(Math.Max(b.X, d.X), Math.Max(b.Y, d.Y), Math.Max(b.Z, d.Z)));
    }
}

/// <summary>Ảnh chụp mô hình: lưới, tầng, danh sách cấu kiện (nút đi theo cấu kiện).</summary>
public sealed record ModelState(double[] X, double[] Y, Story[] Stories, StructuralElement[] Elements);
