// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, nâng cấp SceneBuilder cho Chủ đề B (4 chế độ hiển thị Wireframe/HiddenLine/Shaded/Realistic, Phong Specular, 2 đèn xoay góc, độ trong suốt sàn) và Chủ đề E (tối ưu Mesh Batching, Freeze(), Frustum Culling theo Spatial Chunks), đã biên dịch & kiểm chứng. Claude, 27/12/2026: sửa vật liệu phát sáng để Hidden Line và Wireframe hiện đúng màu.
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Tuyen.Core;
using Tuyen.Core.Interaction;
using Tuyen.Core.Performance;
using Tuyen.Core.Pipeline;

namespace Tuyen;

/// <summary>Số liệu đo dựng hình mỗi lần cập nhật cảnh (Chủ đề E).</summary>
public sealed record SceneRenderMetrics(
    int TotalElements,
    int VisibleElements,
    double CulledPercent,
    int DrawCalls,
    int TrianglesDrawn,
    double BuildMs);

/// <summary>Tầng hiển thị 3D hỗ trợ đủ 4 chế độ đồ họa (Chủ đề B) và 3 kỹ thuật tối ưu dữ liệu lớn (Chủ đề E).</summary>
public sealed class SceneBuilder
{
    private readonly Model3DGroup _lights = new(), _grid = new(), _opaque = new(), _transparent = new(), _overlay = new();
    public Model3DGroup DeformGroup { get; } = new();

    /// <summary>Lưới thật của các cấu kiện đang hiện (dùng cho chọn bằng tia trong chế độ chỉnh sửa bình thường).</summary>
    public Dictionary<StructuralElement, MeshData> MeshOf { get; } = new();

    public SceneRenderMetrics LastMetrics { get; private set; } = new(0, 0, 0, 0, 0, 0);

    // Bộ đệm Spatial Chunks cho chế độ hiệu năng lớn (Batching + Frustum Culling)
    private SpatialChunkIndex _chunkIndex;
    private Dictionary<int, List<(GeometryModel3D Model, bool Transparent, int Tris)>> _chunkVisuals;
    private List<(Vec3 Min, Vec3 Max, GeometryModel3D Model, bool Transparent, int Tris)> _individualCache;
    private StructuralModel _cachedModel;
    private DisplayStyle _cachedStyle;
    private OptimizationFlags _cachedFlags;

    private static readonly Material GridMat = Solid(Color.FromRgb(144, 164, 174), 0, 1);
    private static readonly Material PreviewMat = Solid(Color.FromArgb(150, 21, 101, 192), 0, 1);
    private static readonly Material HiddenFillMat = Emissive(Color.FromRgb(245, 247, 251));
    private static readonly Material HiddenPickMat = Emissive(Color.FromRgb(255, 190, 90));     // mặt trắng cộng thêm màu vẫn là trắng, nên cấu kiện đang chọn cần màu riêng
    private static readonly Material HiddenEdgeMat = Emissive(Color.FromRgb(30, 42, 58));

    public SceneBuilder(Viewport3D viewport)
    {
        UpdateLights(new SceneRenderOptions());
        foreach (Model3DGroup g in new[] { _lights, _grid, _opaque, DeformGroup, _transparent, _overlay })
            viewport.Children.Add(new ModelVisual3D { Content = g });
    }

    public void UpdateLights(SceneRenderOptions opts)
    {
        _lights.Children.Clear();
        Vec3 dir = DisplayPipeline.LightDirection(opts.LightAzimuthDeg, opts.LightElevationDeg);
        if (opts.Style == DisplayStyle.Realistic)
        {
            _lights.Children.Add(new AmbientLight(Color.FromRgb(65, 68, 75)));
            _lights.Children.Add(new DirectionalLight(Color.FromRgb(220, 220, 215), new Vector3D(dir.X, dir.Y, dir.Z)));
            _lights.Children.Add(new DirectionalLight(Color.FromRgb(105, 115, 130), new Vector3D(-dir.X * 0.8, -dir.Y * 0.5, -0.5)));
        }
        else
        {
            _lights.Children.Add(new AmbientLight(Color.FromRgb(85, 85, 85)));
            _lights.Children.Add(new DirectionalLight(Color.FromRgb(195, 195, 195), new Vector3D(dir.X, dir.Y, dir.Z)));
        }
    }

    public static Material Solid(Color c, double ks, double shininess, bool freeze = true)
    {
        var g = new MaterialGroup();
        g.Children.Add(new DiffuseMaterial(new SolidColorBrush(c)));
        if (ks > 0)
        {
            byte s = (byte)(255 * ks);
            g.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(s, s, s)), shininess));
        }
        if (freeze) g.Freeze();
        return g;
    }

    private static Material Emissive(Color c, bool freeze = true)
    {
        // WPF cộng màu phát sáng vào màu đã có phía sau. Lót lớp khuếch tán đen để mặt che được nền và hiện đúng màu c.
        var m = new MaterialGroup();
        m.Children.Add(new DiffuseMaterial(Brushes.Black));
        m.Children.Add(new EmissiveMaterial(new SolidColorBrush(c)));
        if (freeze) m.Freeze();
        return m;
    }

    private static Material Highlight(Material baseMat)
    {
        var g = new MaterialGroup();
        g.Children.Add(baseMat);
        g.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(150, 95, 0))));
        g.Freeze();
        return g;
    }

    public static MeshGeometry3D ToGeometry(MeshData m, bool freeze = true)
    {
        var g = new MeshGeometry3D();
        var pos = new Point3DCollection(m.Positions.Count);
        foreach (Vec3 p in m.Positions) pos.Add(new Point3D(p.X, p.Y, p.Z));
        var nrm = new Vector3DCollection(m.Normals.Count);
        foreach (Vec3 n in m.Normals) nrm.Add(new Vector3D(n.X, n.Y, n.Z));
        var idx = new Int32Collection(m.Indices.Count);
        foreach (int i in m.Indices) idx.Add(i);
        g.Positions = pos; g.Normals = nrm; g.TriangleIndices = idx;
        if (freeze) g.Freeze();
        return g;
    }

    private Material MaterialFor(ElementGroupKind kind, SceneRenderOptions opts, bool isSteel, bool freeze)
    {
        byte slabAlpha = (byte)Math.Clamp((int)Math.Round(opts.SlabOpacity * 255), 30, 255);
        if (opts.Style == DisplayStyle.Wireframe)
        {
            return kind switch
            {
                ElementGroupKind.Column => Emissive(Color.FromRgb(55, 95, 130), freeze),
                ElementGroupKind.Beam => Emissive(Color.FromRgb(210, 105, 25), freeze),
                ElementGroupKind.Wall => Emissive(Color.FromRgb(175, 58, 48), freeze),
                _ => Emissive(Color.FromRgb(85, 155, 55), freeze)
            };
        }
        if (opts.Style == DisplayStyle.Shaded)
        {
            Color col = kind switch
            {
                ElementGroupKind.Slab => Color.FromArgb(slabAlpha, 156, 204, 101),
                ElementGroupKind.Wall => Color.FromRgb(188, 108, 96),
                _ when isSteel => Color.FromRgb(92, 97, 107),
                ElementGroupKind.Column => Color.FromRgb(120, 144, 156),
                _ => Color.FromRgb(239, 138, 60)
            };
            return Solid(col, 0, 1, freeze); // Chỉ DiffuseMaterial (Lambert)
        }
        // Realistic: Phong đầy đủ (Diffuse + Specular) + độ trong suốt sàn
        double ks = isSteel ? 0.85 : (kind == ElementGroupKind.Slab ? 0.20 : 0.45);
        double shin = Math.Clamp(opts.SpecularPower, 8, 128);
        Color rc = kind switch
        {
            ElementGroupKind.Slab => Color.FromArgb(slabAlpha, 142, 198, 98),
            ElementGroupKind.Wall => Color.FromRgb(192, 104, 92),
            _ when isSteel => Color.FromRgb(88, 96, 110),
            ElementGroupKind.Column => Color.FromRgb(112, 140, 160),
            _ => Color.FromRgb(235, 132, 48)
        };
        return Solid(rc, ks, shin, freeze);
    }

    private static MeshData WireMesh(StructuralElement e)
    {
        var m = new MeshData();
        var (pts, closed) = ElementInfo.Shape(e);
        int edges = closed ? pts.Length : pts.Length - 1;
        double hw = e is Slab or Wall ? 0.025 : 0.045;
        for (int k = 0; k < edges; k++) m.Append(MeshExtensions.Segment(pts[k], pts[(k + 1) % pts.Length], hw));
        if (e is Slab s)
            foreach (var o in s.Openings)
                for (int k = 0; k < o.Count; k++)
                {
                    P2 a = o[k], b = o[(k + 1) % o.Count];
                    m.Append(MeshExtensions.Segment(new Vec3(a.X, a.Y, s.Elevation), new Vec3(b.X, b.Y, s.Elevation), hw));
                }
        return m;
    }

    public void InvalidateCache() { _chunkIndex = null; _chunkVisuals = null; _individualCache = null; }

    /// <summary>Dựng cảnh tương tác bình thường (Chủ đề A + Chủ đề B với 4 chế độ hiển thị, có chọn bằng tia).</summary>
    public void RebuildInteractive(StructuralModel model, ViewLimits limits, ISet<StructuralElement> selected, SceneRenderOptions opts, bool showModel)
    {
        var sw = Stopwatch.StartNew();
        InvalidateCache();
        UpdateLights(opts);
        _opaque.Children.Clear(); _transparent.Children.Clear(); MeshOf.Clear();
        BuildGrid(model, opts.ShowGrid);
        if (!showModel)
        {
            sw.Stop();
            LastMetrics = new(model.Elements.Count, 0, 100, 0, 0, sw.Elapsed.TotalMilliseconds);
            return;
        }

        int visible = 0, tris = 0, drawCalls = 0;
        var hiddenEdgesAll = opts.Style == DisplayStyle.HiddenLine ? new MeshData() : null;

        foreach (StructuralElement e in model.Elements)
        {
            if (!limits.Allows(e)) continue;
            visible++;
            MeshData realMesh = e.BuildMesh();
            MeshOf[e] = realMesh;

            if (opts.Style == DisplayStyle.HiddenLine)
            {
                MeshData disp = ElementInfo.DisplayMesh(e);
                Material fillMat = selected.Contains(e) ? HiddenPickMat : HiddenFillMat;
                var gmFill = new GeometryModel3D(ToGeometry(disp), fillMat) { BackMaterial = fillMat };
                _opaque.Children.Add(gmFill);
                tris += disp.TriangleCount; drawCalls++;
                hiddenEdgesAll.Append(DisplayPipeline.BuildFeatureEdges(disp, halfWidth: 0.03));
                continue;
            }

            MeshData drawn = opts.Style == DisplayStyle.Wireframe ? WireMesh(e) : ElementInfo.DisplayMesh(e);
            Material mat = MaterialFor(MeshBatcher.KindOf(e), opts, e.Material == MaterialDef.Steel, freeze: true);
            if (selected.Contains(e)) mat = Highlight(mat);
            var gm = new GeometryModel3D(ToGeometry(drawn), mat);
            bool transparent = e is Slab && opts.Style != DisplayStyle.Wireframe && opts.SlabOpacity < 0.99;
            if (transparent) gm.BackMaterial = mat;
            (transparent ? _transparent : _opaque).Children.Add(gm);
            tris += drawn.TriangleCount; drawCalls++;
        }

        if (hiddenEdgesAll != null && hiddenEdgesAll.VertexCount > 0)
        {
            var gmEdges = new GeometryModel3D(ToGeometry(hiddenEdgesAll), HiddenEdgeMat) { BackMaterial = HiddenEdgeMat };
            _opaque.Children.Add(gmEdges);
            tris += hiddenEdgesAll.TriangleCount; drawCalls++;
        }

        sw.Stop();
        LastMetrics = new(model.Elements.Count, visible, 0, drawCalls, tris, sw.Elapsed.TotalMilliseconds);
    }

    /// <summary>
    /// Dựng cảnh tối ưu cho mô hình dữ liệu lớn 5.000–20.000 cấu kiện (Chủ đề E).
    /// Cho phép bật/tắt độc lập Mesh Batching, Freeze(), và Frustum Culling.
    /// </summary>
    public SceneRenderMetrics RebuildPerformance(
        StructuralModel model, OptimizationFlags flags, SceneRenderOptions opts, OrbitCamera cam, double vpW, double vpH)
    {
        var sw = Stopwatch.StartNew();
        UpdateLights(opts);
        _opaque.Children.Clear(); _transparent.Children.Clear(); MeshOf.Clear();
        BuildGrid(model, opts.ShowGrid);

        _cachedModel = model; _cachedStyle = opts.Style; _cachedFlags = flags;
        _chunkIndex = null; _chunkVisuals = null; _individualCache = null;

        bool freeze = flags.UseFreeze;
        int total = model.Elements.Count;
        var mats = new Dictionary<ElementGroupKind, Material>
        {
            [ElementGroupKind.Column] = MaterialFor(ElementGroupKind.Column, opts, false, freeze),
            [ElementGroupKind.Beam] = MaterialFor(ElementGroupKind.Beam, opts, false, freeze),
            [ElementGroupKind.Wall] = MaterialFor(ElementGroupKind.Wall, opts, false, freeze),
            [ElementGroupKind.Slab] = MaterialFor(ElementGroupKind.Slab, opts, false, freeze),
        };

        if (flags.UseBatching && !flags.UseFrustumCulling)
        {
            // Gộp toàn bộ mô hình thành 3–4 GeometryModel3D theo vật liệu
            var batched = MeshBatcher.BatchByKind(model.Elements, useDisplayMesh: false);
            int tris = 0, calls = 0;
            foreach (var (kind, mesh) in batched)
            {
                if (mesh.VertexCount == 0) continue;
                var gm = new GeometryModel3D(ToGeometry(mesh, freeze), mats[kind]);
                bool tr = kind == ElementGroupKind.Slab && opts.Style != DisplayStyle.Wireframe && opts.SlabOpacity < 0.99;
                if (tr) gm.BackMaterial = mats[kind];
                if (freeze) gm.Freeze();
                (tr ? _transparent : _opaque).Children.Add(gm);
                tris += mesh.TriangleCount; calls++;
            }
            sw.Stop();
            return LastMetrics = new(total, total, 0, calls, tris, sw.Elapsed.TotalMilliseconds);
        }

        if (flags.UseBatching && flags.UseFrustumCulling)
        {
            // Kết hợp Batching + Freeze + Frustum Culling theo Spatial Chunks
            _chunkIndex = SpatialChunkIndex.Build(model, cellsX: 3, cellsY: 3, storiesPerChunk: 2, useDisplayMesh: false);
            _chunkVisuals = new Dictionary<int, List<(GeometryModel3D, bool, int)>>(_chunkIndex.Chunks.Count);
            foreach (SpatialChunk ch in _chunkIndex.Chunks)
            {
                var list = new List<(GeometryModel3D, bool, int)>(4);
                foreach (var (kind, mesh) in ch.BatchedMeshes)
                {
                    if (mesh.VertexCount == 0) continue;
                    var gm = new GeometryModel3D(ToGeometry(mesh, freeze), mats[kind]);
                    bool tr = kind == ElementGroupKind.Slab && opts.Style != DisplayStyle.Wireframe && opts.SlabOpacity < 0.99;
                    if (tr) gm.BackMaterial = mats[kind];
                    if (freeze) gm.Freeze();
                    list.Add((gm, tr, mesh.TriangleCount));
                }
                _chunkVisuals[ch.Id] = list;
            }
            double buildMs = sw.Elapsed.TotalMilliseconds;
            return ApplyFrustumCulling(cam, vpW, vpH, buildMs);
        }

        // Không Batching (Baseline hoặc +Freeze hoặc +FrustumCulling từng cấu kiện)
        _individualCache = new List<(Vec3, Vec3, GeometryModel3D, bool, int)>(total);
        int drawCalls = 0, totalTris = 0;
        foreach (StructuralElement e in model.Elements)
        {
            ElementGroupKind kind = MeshBatcher.KindOf(e);
            MeshData mesh = opts.Style == DisplayStyle.Wireframe ? WireMesh(e) : e.BuildMesh();
            var (lo, hi) = mesh.Bounds();
            var gm = new GeometryModel3D(ToGeometry(mesh, freeze), mats[kind]);
            bool tr = kind == ElementGroupKind.Slab && opts.Style != DisplayStyle.Wireframe && opts.SlabOpacity < 0.99;
            if (tr) gm.BackMaterial = mats[kind];
            if (freeze) gm.Freeze();
            _individualCache.Add((lo, hi, gm, tr, mesh.TriangleCount));
            if (!flags.UseFrustumCulling)
            {
                (tr ? _transparent : _opaque).Children.Add(gm);
                drawCalls++; totalTris += mesh.TriangleCount;
            }
        }
        double bMs = sw.Elapsed.TotalMilliseconds;
        if (flags.UseFrustumCulling)
            return ApplyFrustumCulling(cam, vpW, vpH, bMs);
        return LastMetrics = new(total, total, 0, drawCalls, totalTris, bMs);
    }

    /// <summary>Cập nhật nhanh danh sách cụm/cấu kiện trong khối nhìn khi xoay hoặc zoom camera (KHÔNG dựng lại Mesh).</summary>
    public SceneRenderMetrics ApplyFrustumCulling(OrbitCamera cam, double vpW, double vpH, double? overrideBuildMs = null)
    {
        if (_cachedFlags == null || !_cachedFlags.UseFrustumCulling) return LastMetrics;
        double buildMs = overrideBuildMs ?? LastMetrics.BuildMs;

        if (_chunkIndex != null && _chunkVisuals != null)
        {
            _opaque.Children.Clear(); _transparent.Children.Clear();
            var visChunks = _chunkIndex.QueryVisible(cam, vpW, vpH);
            int visElems = 0, calls = 0, tris = 0;
            foreach (SpatialChunk ch in visChunks)
            {
                visElems += ch.ElementCount;
                foreach (var (gm, tr, t) in _chunkVisuals[ch.Id])
                {
                    (tr ? _transparent : _opaque).Children.Add(gm);
                    calls++; tris += t;
                }
            }
            double pct = _chunkIndex.TotalElements > 0 ? 100.0 * (_chunkIndex.TotalElements - visElems) / _chunkIndex.TotalElements : 0;
            return LastMetrics = new(_chunkIndex.TotalElements, visElems, pct, calls, tris, buildMs);
        }

        if (_individualCache != null)
        {
            _opaque.Children.Clear(); _transparent.Children.Clear();
            FrustumPlane[] planes = FrustumCuller.ExtractPlanes(cam, vpW, vpH);
            int visElems = 0, tris = 0;
            foreach (var (lo, hi, gm, tr, t) in _individualCache)
            {
                if (!FrustumCuller.IntersectsAabb(planes, lo, hi)) continue;
                (tr ? _transparent : _opaque).Children.Add(gm);
                visElems++; tris += t;
            }
            int tot = _individualCache.Count;
            double pct = tot > 0 ? 100.0 * (tot - visElems) / tot : 0;
            return LastMetrics = new(tot, visElems, pct, visElems, tris, buildMs);
        }

        return LastMetrics;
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

    public void ShowPreview(MeshData mesh)
    {
        _overlay.Children.Clear();
        if (mesh != null && mesh.VertexCount > 0)
            _overlay.Children.Add(new GeometryModel3D(ToGeometry(mesh), PreviewMat) { BackMaterial = PreviewMat });
    }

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
            { NearPlaneDistance = 0.1, FarPlaneDistance = dist + 1500 };
        }
        else
        {
            Vec3 eye = cam.Eye;
            viewport.Camera = new PerspectiveCamera(new Point3D(eye.X, eye.Y, eye.Z), look, upv, cam.FovH)
            { NearPlaneDistance = Math.Max(0.05, cam.R * 0.01), FarPlaneDistance = Math.Max(800, cam.R * 25) };
        }
    }
}
