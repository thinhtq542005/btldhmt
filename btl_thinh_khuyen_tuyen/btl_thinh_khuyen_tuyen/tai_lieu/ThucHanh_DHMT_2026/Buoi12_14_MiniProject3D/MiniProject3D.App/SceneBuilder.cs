// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MiniProject3D.Core;
using MiniProject3D.Core.Interaction;

namespace MiniProject3D.App;

/// <summary>Tầng hiển thị: nơi duy nhất biết cả lớp mô hình (Core) lẫn lớp WPF.</summary>
public sealed class SceneBuilder
{
    private readonly Model3DGroup _opaque = new(), _transparent = new(), _lights = new(), _grid = new(), _preview = new();
    private readonly Dictionary<StructuralElement, GeometryModel3D> _modelOf = new();
    public Dictionary<StructuralElement, MeshData> MeshOf { get; } = new();          // dùng cho hit test tự cài đặt
    public HashSet<StructuralElement> Selected { get; } = new();

    private readonly Material _column = Solid(Color.FromRgb(120, 144, 156), 0.25, 24);
    private readonly Material _beam = Solid(Color.FromRgb(239, 138, 60), 0.25, 24);
    private readonly Material _steel = Solid(Color.FromRgb(92, 97, 107), 0.8, 96);
    private readonly Material _slab = Solid(Color.FromArgb(150, 156, 204, 101), 0.1, 8);
    private readonly Material _gridMat = Solid(Color.FromRgb(144, 164, 174), 0, 1);
    private readonly Material _previewMat = Solid(Color.FromArgb(110, 21, 101, 192), 0, 1);

    public SceneBuilder(Viewport3D viewport)
    {
        // Đèn: ambient + đèn chính + đèn phụ ngược hướng (Buổi 10)
        _lights.Children.Add(new AmbientLight(Color.FromRgb(70, 70, 70)));
        _lights.Children.Add(new DirectionalLight(Color.FromRgb(200, 200, 200), new Vector3D(-1, 2, -3)));
        _lights.Children.Add(new DirectionalLight(Color.FromRgb(80, 80, 80), new Vector3D(2, -1, -1)));
        // Thứ tự vẽ: vật đặc trước, vật trong suốt sau (Buổi 11)
        foreach (Model3DGroup g in new[] { _lights, _grid, _opaque, _transparent, _preview })
            viewport.Children.Add(new ModelVisual3D { Content = g });
    }

    private static Material Solid(Color c, double ks, double shininess)
    {
        var g = new MaterialGroup();
        g.Children.Add(new DiffuseMaterial(new SolidColorBrush(c)));
        if (ks > 0)
        {
            byte s = (byte)(255 * ks);
            g.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(s, s, s)), shininess));
        }
        g.Freeze(); return g;
    }

    private Material MaterialFor(StructuralElement e) => e switch
    {
        Slab => _slab,
        _ when e.Material == MaterialDef.Steel => _steel,
        Column => _column,
        Beam => _beam,
        _ => _column
    };

    private Material Highlight(Material baseMat)
    {
        var g = new MaterialGroup();
        g.Children.Add(baseMat);
        g.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(150, 95, 0))));      // lớp phát sáng cam
        g.Freeze(); return g;
    }

    public static MeshGeometry3D ToGeometry(MeshData m)
    {
        var g = new MeshGeometry3D();
        foreach (Vec3 p in m.Positions) g.Positions.Add(new Point3D(p.X, p.Y, p.Z));
        foreach (Vec3 n in m.Normals) g.Normals.Add(new Vector3D(n.X, n.Y, n.Z));
        foreach (int i in m.Indices) g.TriangleIndices.Add(i);
        g.Freeze(); return g;
    }

    public void Rebuild(StructuralModel model)
    {
        _opaque.Children.Clear(); _transparent.Children.Clear(); _modelOf.Clear(); MeshOf.Clear(); Selected.Clear();
        foreach (StructuralElement e in model.Elements) Add(e);
        BuildGrid(model);
    }

    public void Add(StructuralElement e)
    {
        MeshData mesh = e.BuildMesh();                         // đa hình: không cần biết loại cấu kiện
        Material mat = MaterialFor(e);
        var gm = new GeometryModel3D(ToGeometry(mesh), Selected.Contains(e) ? Highlight(mat) : mat);
        if (e is Slab) gm.BackMaterial = mat;                  // vật trong suốt: thấy cả mặt trong
        (e is Slab ? _transparent : _opaque).Children.Add(gm);
        _modelOf[e] = gm; MeshOf[e] = mesh;
    }

    public void Remove(StructuralElement e)
    {
        if (!_modelOf.TryGetValue(e, out GeometryModel3D gm)) return;
        _opaque.Children.Remove(gm); _transparent.Children.Remove(gm);
        _modelOf.Remove(e); MeshOf.Remove(e); Selected.Remove(e);
    }

    /// <summary>Chỉ dựng lại mesh của cấu kiện bị đổi.</summary>
    public void Update(StructuralElement e) { bool sel = Selected.Contains(e); Remove(e); if (sel) Selected.Add(e); Add(e); }

    public void SetSelection(IEnumerable<StructuralElement> elements)
    {
        var next = new HashSet<StructuralElement>(elements);
        foreach (var e in Selected.Union(next).ToList())
            if (_modelOf.TryGetValue(e, out GeometryModel3D gm))
                gm.Material = next.Contains(e) ? Highlight(MaterialFor(e)) : MaterialFor(e);
        Selected.Clear(); foreach (var e in next) Selected.Add(e);
    }

    private void BuildGrid(StructuralModel model)
    {
        _grid.Children.Clear();
        if (model.Grid.X.Count == 0 || model.Grid.Y.Count == 0) return;
        double x0 = model.Grid.X.Min() - 1.5, x1 = model.Grid.X.Max() + 1.5, y0 = model.Grid.Y.Min() - 1.5, y1 = model.Grid.Y.Max() + 1.5, w = 0.02;
        var m = new MeshData();
        foreach (double x in model.Grid.X)
            m.AddFlatQuad(new Vec3(x - w, y0, 0), new Vec3(x + w, y0, 0), new Vec3(x + w, y1, 0), new Vec3(x - w, y1, 0));
        foreach (double y in model.Grid.Y)
            m.AddFlatQuad(new Vec3(x0, y - w, 0), new Vec3(x1, y - w, 0), new Vec3(x1, y + w, 0), new Vec3(x0, y + w, 0));
        _grid.Children.Add(new GeometryModel3D(ToGeometry(m), _gridMat) { BackMaterial = _gridMat });
    }

    /// <summary>Hình xem trước khi vẽ: bán trong suốt, không thuộc mô hình.</summary>
    public void ShowPreview(MeshData mesh)
    {
        _preview.Children.Clear();
        if (mesh != null) _preview.Children.Add(new GeometryModel3D(ToGeometry(mesh), _previewMat) { BackMaterial = _previewMat });
    }

    /// <summary>Đặt camera WPF theo trạng thái OrbitCamera của Core.</summary>
    public static void ApplyCamera(Viewport3D viewport, OrbitCamera cam)
    {
        Vec3 eye = cam.Eye, look = cam.Target - eye, up = cam.Up;
        var pos = new Point3D(eye.X, eye.Y, eye.Z); var dir = new Vector3D(look.X, look.Y, look.Z); var upv = new Vector3D(up.X, up.Y, up.Z);
        double far = Math.Max(1000, cam.R * 20);
        if (cam.Orthographic)
            viewport.Camera = new OrthographicCamera(pos, dir, upv, cam.OrthoWidth) { NearPlaneDistance = 0.05, FarPlaneDistance = far };
        else
            viewport.Camera = new PerspectiveCamera(pos, dir, upv, cam.FovH) { NearPlaneDistance = 0.05, FarPlaneDistance = far };
    }
}
