// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, nâng cấp DeformScene bổ sung tô Contour chuyển vị trên phần tử vỏ sàn (mượt Gouraud / phân bậc 8 mức — câu hỏi B5 Đề 1), đã biên dịch & kiểm chứng.
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Tuyen.Core;
using Tuyen.Core.Pipeline;

namespace Tuyen;

/// <summary>Kết quả dựng khung biến dạng & contour vỏ sàn.</summary>
public sealed record DeformStats(double MaxMm, Vec3 MaxAt, int Members, Vec3 Min, Vec3 Max, int ShellQuads = 0);

public static class DeformScene
{
    private static readonly Material Ghost = SceneBuilder.Solid(Color.FromRgb(165, 170, 178), 0, 1);
    private static readonly Material Red = SceneBuilder.Solid(Color.FromRgb(215, 40, 40), 0.2, 24);

    public static LinearGradientBrush GradientBrush(bool vertical = false)
    {
        var b = new LinearGradientBrush
        {
            StartPoint = vertical ? new System.Windows.Point(0, 1) : new System.Windows.Point(0, 0.5),
            EndPoint = vertical ? new System.Windows.Point(0, 0) : new System.Windows.Point(1, 0.5),
            // Dải màu gắn lên lưới 3D phải theo toạ độ tuyệt đối [0..1]; mặc định WPF co giãn theo khoảng t của từng lưới nên sàn bị sai màu so với chú giải.
            MappingMode = vertical ? BrushMappingMode.RelativeToBoundingBox : BrushMappingMode.Absolute
        };
        foreach (var (t, r, g, bl) in ColorMap.Stops) b.GradientStops.Add(new GradientStop(Color.FromRgb(r, g, bl), t));
        b.Freeze();
        return b;
    }

    private static Material ColorMaterial()
    {
        var g = new MaterialGroup();
        g.Children.Add(new DiffuseMaterial(GradientBrush()));
        var emissive = GradientBrush().Clone(); emissive.Opacity = 0.55;
        emissive.Freeze();
        g.Children.Add(new EmissiveMaterial(emissive));
        g.Freeze();
        return g;
    }

    public static DeformStats Build(Model3DGroup target, StructuralModel model, DisplacementField field, FramePlane plane,
                                    double k, bool showGhost, bool colorMap, bool showShellContour = false, bool steppedShell = false)
    {
        target.Children.Clear();
        var members = plane.Members(model);
        Vec3 Disp(Node n) => plane.ProjectDisplacement(field.Get(n));
        double maxU = 0; Vec3 maxAt = Vec3.Zero;
        foreach (Node n in members.SelectMany(ElementInfo.NodesOf).Distinct())
        {
            double u = Disp(n).Length;
            if (u > maxU) { maxU = u; maxAt = n.Position; }
        }

        Vec3 lo = new(double.MaxValue, double.MaxValue, double.MaxValue), hi = new(double.MinValue, double.MinValue, double.MinValue);
        void Grow(Vec3 p) { lo = new Vec3(Math.Min(lo.X, p.X), Math.Min(lo.Y, p.Y), Math.Min(lo.Z, p.Z)); hi = new Vec3(Math.Max(hi.X, p.X), Math.Max(hi.Y, p.Y), Math.Max(hi.Z, p.Z)); }

        if (showGhost)
        {
            var ghost = new MeshData();
            foreach (var e in members)
            {
                var (pts, _) = ElementInfo.Shape(e);
                ghost.Append(MeshExtensions.Segment(pts[0], pts[1], 0.035));
                Grow(pts[0]); Grow(pts[1]);
            }
            target.Children.Add(new GeometryModel3D(SceneBuilder.ToGeometry(ghost), Ghost) { BackMaterial = Ghost });
        }

        var mesh = new MeshData(); var tex = new List<double>();
        foreach (var e in members)
        {
            var nodes = ElementInfo.NodesOf(e).ToArray();
            Vec3 a = nodes[0].Position + k * Disp(nodes[0]), b = nodes[1].Position + k * Disp(nodes[1]);
            Grow(a); Grow(b);
            MeshData seg = MeshExtensions.Segment(a, b, colorMap ? 0.13 : 0.06);
            if (colorMap)
            {
                double tA = ColorMap.Normalize(Disp(nodes[0]).Length, 0, maxU), tB = ColorMap.Normalize(Disp(nodes[1]).Length, 0, maxU);
                tex.AddRange(ColorMap.VertexParameter(seg, a, b, tA, tB));
            }
            mesh.Append(seg);
        }

        Material cm = ColorMaterial();
        MeshGeometry3D geo = SceneBuilder.ToGeometry(mesh, freeze: false);
        if (colorMap)
        {
            foreach (double t in tex) geo.TextureCoordinates.Add(new System.Windows.Point(t, 0.5));
            geo.Freeze();
            target.Children.Add(new GeometryModel3D(geo, cm) { BackMaterial = cm });
        }
        else
        {
            geo.Freeze();
            target.Children.Add(new GeometryModel3D(geo, Red) { BackMaterial = Red });
        }

        int shellQuads = 0;
        if (showShellContour)
        {
            ShellContourResult shell = ShellContourBuilder.Build(model, field, k, subdivisions: 4, steppedBands: steppedShell, bandCount: 8);
            if (shell.Mesh.VertexCount > 0)
            {
                MeshGeometry3D sg = SceneBuilder.ToGeometry(shell.Mesh, freeze: false);
                foreach (double t in shell.VertexT) sg.TextureCoordinates.Add(new System.Windows.Point(t, 0.5));
                sg.Freeze();
                target.Children.Add(new GeometryModel3D(sg, cm) { BackMaterial = cm });
                var (slo, shi) = shell.Mesh.Bounds();
                Grow(slo); Grow(shi);
                shellQuads = shell.SubQuads;
                maxU = Math.Max(maxU, shell.MaxMm / 1000.0);
            }
        }

        if (members.Count == 0 && shellQuads == 0) { lo = Vec3.Zero; hi = new Vec3(1, 1, 1); }
        return new DeformStats(maxU * 1000, maxAt, members.Count, lo, hi, shellQuads);
    }
}
