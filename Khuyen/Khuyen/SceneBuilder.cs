// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// Nguồn: bố cục nhóm Model3DGroup, đèn và hàm ToGeometry/Highlight tham khảo SceneBuilder của Lab 12–14 (ThS. Nguyễn Văn Hải); phần còn lại viết lại.
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (dựng cảnh: Extrude/Wireframe, Set Limits, tô sáng vùng chọn, camera), đã sửa/kiểm chứng: biên dịch thử với thư viện WPF tham chiếu; chạy thật do sinh viên kiểm trong Visual Studio. 26/12/2026: thêm vật liệu tường, khung dây của lỗ sàn.
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Controls;
using Khuyen.Core;
using Khuyen.Core.Interaction;

namespace Khuyen;

/// <summary>Tầng hiển thị 3D: nơi duy nhất biết cả lớp mô hình (Core) lẫn WPF. Mọi thay đổi đều dựng lại cảnh (189 cấu kiện, rất nhẹ).</summary>
public sealed class SceneBuilder
{
    private readonly Model3DGroup _lights = new(), _grid = new(), _opaque = new(), _transparent = new(), _overlay = new(), _cutPlane = new(), _pivotGroup = new();
    public Model3DGroup DeformGroup { get; } = new();

    /// <summary>Lưới thật của các cấu kiện đang hiện (dùng cho chọn bằng tia).</summary>
    public Dictionary<StructuralElement, MeshData> MeshOf { get; } = new();

    private static readonly Material ColumnMat = Solid(Color.FromRgb(120, 144, 156), 0.25, 24);
    private static readonly Material BeamMat = Solid(Color.FromRgb(239, 138, 60), 0.25, 24);
    private static readonly Material SteelMat = Solid(Color.FromRgb(92, 97, 107), 0.8, 96);
    private static readonly Material SlabMat = Solid(Color.FromArgb(150, 156, 204, 101), 0.1, 8);
    private static readonly Material WallMat = Solid(Color.FromRgb(188, 108, 96), 0.15, 16);
    private static readonly Material WireWall = Solid(Color.FromRgb(170, 60, 50), 0, 1);
    private static readonly Material GridMat = Solid(Color.FromRgb(144, 164, 174), 0, 1);
    private static readonly Material PreviewMat = Solid(Color.FromArgb(150, 21, 101, 192), 0, 1);
    private static readonly Material WireColumn = Solid(Color.FromRgb(70, 100, 120), 0, 1);
    private static readonly Material WireBeam = Solid(Color.FromRgb(214, 110, 30), 0, 1);
    private static readonly Material WireSlab = Solid(Color.FromRgb(90, 160, 60), 0, 1);
    private static readonly Material CutPlaneMat = Solid(Color.FromArgb(75, 0, 175, 195), 0, 1);
    private static readonly Material CutBorderMat = Solid(Color.FromRgb(0, 125, 155), 0, 1);
    private static readonly Material PivotMat = Solid(Color.FromRgb(240, 185, 0), 0.3, 32);

    public SceneBuilder(Viewport3D viewport)
    {
        _lights.Children.Add(new AmbientLight(Color.FromRgb(80, 80, 80)));
        _lights.Children.Add(new DirectionalLight(Color.FromRgb(200, 200, 200), new Vector3D(-1, 2, -3)));
        _lights.Children.Add(new DirectionalLight(Color.FromRgb(90, 90, 90), new Vector3D(2, -1, -1)));
        // Thứ tự vẽ: vật đặc, khung biến dạng, dấu Pivot (C), vật trong suốt (sàn), mặt phẳng cắt z_cut (F), lớp phủ
        foreach (Model3DGroup g in new[] { _lights, _grid, _opaque, DeformGroup, _pivotGroup, _transparent, _cutPlane, _overlay })
            viewport.Children.Add(new ModelVisual3D { Content = g });
    }

    public static Material Solid(Color c, double ks, double shininess)
    {
        var g = new MaterialGroup();
        g.Children.Add(new DiffuseMaterial(new SolidColorBrush(c)));
        if (ks > 0)
        {
            byte s = (byte)(255 * ks);
            g.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(s, s, s)), shininess));
        }
        g.Freeze();
        return g;
    }

    private static Material Highlight(Material baseMat)
    {
        var g = new MaterialGroup();
        g.Children.Add(baseMat);
        g.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(150, 95, 0))));
        g.Freeze();
        return g;
    }

    public static MeshGeometry3D ToGeometry(MeshData m)
    {
        var g = new MeshGeometry3D();
        foreach (Vec3 p in m.Positions) g.Positions.Add(new Point3D(p.X, p.Y, p.Z));
        foreach (Vec3 n in m.Normals) g.Normals.Add(new Vector3D(n.X, n.Y, n.Z));
        foreach (int i in m.Indices) g.TriangleIndices.Add(i);
        g.Freeze();
        return g;
    }

    private static Material SolidMaterialFor(StructuralElement e) => e switch
    {
        Slab => SlabMat,
        Wall => WallMat,
        _ when e.Material == MaterialDef.Steel => SteelMat,
        Column => ColumnMat,
        _ => BeamMat
    };

    private static Material WireMaterialFor(StructuralElement e) => e switch { Slab => WireSlab, Wall => WireWall, Column => WireColumn, _ => WireBeam };

    /// <summary>Khung dây: mỗi cạnh/trục thành một hộp mảnh (cột, dầm: trục I–J; sàn và tường: các cạnh biên, kể cả biên lỗ).</summary>
    private static MeshData WireMesh(StructuralElement e)
    {
        var m = new MeshData();
        var (pts, closed) = ElementInfo.Shape(e);
        int edges = closed ? pts.Length : pts.Length - 1;
        double hw = e is Slab or Wall ? 0.025 : 0.045;
        for (int k = 0; k < edges; k++) m.Append(MeshExtensions.Segment(pts[k], pts[(k + 1) % pts.Length], hw));
        if (e is Slab s)
            foreach (var o in s.Openings)
                for (int k = 0; k < o.Count; k++) { P2 a = o[k], b = o[(k + 1) % o.Count]; m.Append(MeshExtensions.Segment(new Vec3(a.X, a.Y, s.Elevation), new Vec3(b.X, b.Y, s.Elevation), hw)); }
        return m;
    }

    /// <summary>Dựng lại cảnh mô hình: chỉ các cấu kiện được ViewLimits cho phép; tô sáng cấu kiện đang chọn.</summary>
    public void Rebuild(StructuralModel model, ViewLimits limits, ISet<StructuralElement> selected, bool wireframe, bool showModel, bool showGrid)
    {
        _opaque.Children.Clear(); _transparent.Children.Clear(); MeshOf.Clear();
        BuildGrid(model, showGrid);
        if (!showModel) return;
        foreach (StructuralElement e in model.Elements)
        {
            if (!limits.Allows(e)) continue;
            MeshOf[e] = e.BuildMesh();
            MeshData drawn = wireframe ? WireMesh(e) : ElementInfo.DisplayMesh(e);
            Material mat = wireframe ? WireMaterialFor(e) : SolidMaterialFor(e);
            if (selected.Contains(e)) mat = Highlight(mat);
            var gm = new GeometryModel3D(ToGeometry(drawn), mat);
            bool transparent = e is Slab && !wireframe;
            if (transparent) gm.BackMaterial = mat;
            (transparent ? _transparent : _opaque).Children.Add(gm);
        }
    }

    private void BuildGrid(StructuralModel model, bool show)
    {
        _grid.Children.Clear();
        if (!show || model.Grid.X.Count == 0 || model.Grid.Y.Count == 0) return;
        double x0 = model.Grid.X.Min() - 1.5, x1 = model.Grid.X.Max() + 1.5, y0 = model.Grid.Y.Min() - 1.5, y1 = model.Grid.Y.Max() + 1.5, w = 0.02;
        var m = new MeshData();
        foreach (double x in model.Grid.X)
            m.AddFlatQuad(new Vec3(x - w, y0, 0), new Vec3(x + w, y0, 0), new Vec3(x + w, y1, 0), new Vec3(x - w, y1, 0));
        foreach (double y in model.Grid.Y)
            m.AddFlatQuad(new Vec3(x0, y - w, 0), new Vec3(x1, y - w, 0), new Vec3(x1, y + w, 0), new Vec3(x0, y + w, 0));
        _grid.Children.Add(new GeometryModel3D(ToGeometry(m), GridMat) { BackMaterial = GridMat });
    }

    /// <summary>Hình xem trước (dầm đang vẽ, dấu bắt điểm): bán trong suốt, không thuộc mô hình.</summary>
    public void ShowPreview(MeshData mesh)
    {
        _overlay.Children.Clear();
        if (mesh != null && mesh.VertexCount > 0)
            _overlay.Children.Add(new GeometryModel3D(ToGeometry(mesh), PreviewMat) { BackMaterial = PreviewMat });
    }

    /// <summary>Hiển thị mặt phẳng cắt bán trong suốt tại z = zCut trong khung nhìn 3D (Chủ đề F).</summary>
    public void ShowCutPlane(StructuralModel model, double zCut, bool show)
    {
        _cutPlane.Children.Clear();
        if (!show || model == null) return;
        var (lo, hi) = model.FullBounds();
        double x0 = lo.X - 1.2, x1 = hi.X + 1.2, y0 = lo.Y - 1.2, y1 = hi.Y + 1.2;
        var m = new MeshData();
        m.AddFlatQuad(new Vec3(x0, y0, zCut), new Vec3(x1, y0, zCut), new Vec3(x1, y1, zCut), new Vec3(x0, y1, zCut));
        _cutPlane.Children.Add(new GeometryModel3D(ToGeometry(m), CutPlaneMat) { BackMaterial = CutPlaneMat });

        var rim = new MeshData();
        double hw = 0.04;
        rim.Append(MeshExtensions.Segment(new Vec3(x0, y0, zCut), new Vec3(x1, y0, zCut), hw));
        rim.Append(MeshExtensions.Segment(new Vec3(x1, y0, zCut), new Vec3(x1, y1, zCut), hw));
        rim.Append(MeshExtensions.Segment(new Vec3(x1, y1, zCut), new Vec3(x0, y1, zCut), hw));
        rim.Append(MeshExtensions.Segment(new Vec3(x0, y1, zCut), new Vec3(x0, y0, zCut), hw));
        _cutPlane.Children.Add(new GeometryModel3D(ToGeometry(rim), CutBorderMat) { BackMaterial = CutBorderMat });
    }

    /// <summary>Hiển thị khối chữ thập vàng tại tâm xoay Pivot của Camera (Chủ đề C).</summary>
    public void ShowPivotMarker(Vec3 pivot, bool show)
    {
        _pivotGroup.Children.Clear();
        if (!show) return;
        var m = new MeshData();
        double arm = 0.35, hw = 0.045;
        m.Append(MeshExtensions.Segment(pivot - new Vec3(arm, 0, 0), pivot + new Vec3(arm, 0, 0), hw));
        m.Append(MeshExtensions.Segment(pivot - new Vec3(0, arm, 0), pivot + new Vec3(0, arm, 0), hw));
        m.Append(MeshExtensions.Segment(pivot - new Vec3(0, 0, arm), pivot + new Vec3(0, 0, arm), hw));
        _pivotGroup.Children.Add(new GeometryModel3D(ToGeometry(m), PivotMat) { BackMaterial = PivotMat });
    }

    /// <summary>Đặt camera WPF theo OrbitCamera của Core. Trực giao: lùi mắt ra xa để mặt phẳng gần không cắt vật khi quay/zoom.</summary>
    public static void ApplyCamera(Viewport3D viewport, OrbitCamera cam)
    {
        Vec3 dir = (cam.Target - cam.Eye).Normalized(), up = cam.Up;
        var upv = new Vector3D(up.X, up.Y, up.Z);
        var look = new Vector3D(dir.X, dir.Y, dir.Z);
        if (cam.Orthographic)
        {
            double dist = Math.Max(cam.R, 120);
            Vec3 eye = cam.Target - dist * dir;
            viewport.Camera = new OrthographicCamera(new Point3D(eye.X, eye.Y, eye.Z), look, upv, cam.OrthoWidth)
            { NearPlaneDistance = 0.1, FarPlaneDistance = dist + 600 };
        }
        else
        {
            Vec3 eye = cam.Eye;
            viewport.Camera = new PerspectiveCamera(new Point3D(eye.X, eye.Y, eye.Z), look, upv, cam.FovH)
            { NearPlaneDistance = Math.Max(0.05, cam.R * 0.02), FarPlaneDistance = Math.Max(300, cam.R * 25) };
        }
    }
}
