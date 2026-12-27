// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề F: tổng hợp bản vẽ mặt cắt 2D tại cao độ bất kỳ gồm nét cắt đậm + hatch + nét thấy mảnh phía dưới + nhãn tự cập nhật), đã kiểm chứng bằng Khuyen.Tests/TopicCFTests.cs.
namespace Khuyen.Core.Section2D;

/// <summary>
/// Sinh bản vẽ mặt cắt ngang 2D tại cao độ cắt bất kỳ z = zCut từ mô hình 3D:
/// - Cấu kiện bị cắt (MinZ &lt; zCut &lt; MaxZ): cắt lưới tam giác → vòng kín nét cắt đậm + tô Hatch.
/// - Cấu kiện nằm dưới (zCut - viewDepth ≤ MaxZ ≤ zCut): chiếu song song → nét thấy mảnh (sắp xếp theo độ sâu Z).
/// - Cấu kiện nằm ngay trên mặt cắt: lưu riêng thành nét khuất/overhead (tùy chọn hiển thị nét đứt).
/// </summary>
public static class SectionPlanBuilder
{
    public static SectionDrawing2D Build(
        StructuralModel model,
        double zCut,
        double viewDepth = 3.8,
        ViewLimits limits = null,
        double hatchAngleDeg = 45.0,
        double hatchSpacing = 0.08)
    {
        var cutItems = new List<CutElement2D>();
        var belowItems = new List<ProjectedElement2D>();
        var overheadItems = new List<ProjectedElement2D>();

        foreach (StructuralElement e in model.Elements)
        {
            if (limits != null && !limits.Allows(e)) continue;
            MeshData mesh = e.BuildMesh();
            if (mesh.VertexCount == 0) continue;
            var (lo, hi) = mesh.Bounds();

            if (zCut > lo.Z + 1e-5 && zCut < hi.Z - 1e-5)
            {
                var segs = MeshPlaneSlicer.Slice(mesh, zCut);
                var loops = ContourLoopBuilder.Build(segs);
                if (loops.Count == 0) continue;

                double sp = e is Slab ? Math.Max(hatchSpacing * 3.5, 0.28) : hatchSpacing;
                bool cross = e.Material == MaterialDef.Steel;
                var hatch = HatchGenerator.Generate(loops, hatchAngleDeg, sp, cross);
                P2 center = CentroidOfLargest(loops);
                string label = string.IsNullOrWhiteSpace(e.Name) ? ElementInfo.Dims(e) : $"{e.Name} ({ElementInfo.Dims(e)})";
                cutItems.Add(new CutElement2D(e, e.TypeName, loops, hatch, center, label));
            }
            else if (hi.Z <= zCut + 1e-5 && hi.Z >= zCut - viewDepth)
            {
                var outlines = ProjectOutlines2D(e);
                if (outlines.Count == 0) continue;
                P2 center = AveragePoint(outlines[0]);
                string label = string.IsNullOrWhiteSpace(e.Name) ? ElementInfo.Dims(e) : $"{e.Name}";
                belowItems.Add(new ProjectedElement2D(e, e.TypeName, hi.Z, outlines, center, label));
            }
            else if (lo.Z >= zCut - 1e-5 && lo.Z <= zCut + viewDepth && e is Beam)
            {
                var outlines = ProjectOutlines2D(e);
                if (outlines.Count == 0) continue;
                overheadItems.Add(new ProjectedElement2D(e, e.TypeName, lo.Z, outlines, AveragePoint(outlines[0]), e.Name));
            }
        }

        // Sắp xếp nét thấy phía dưới theo thứ tự Painter's algorithm (thấp vẽ trước, cao vẽ sau)
        belowItems.Sort((a, b) => a.MaxZ.CompareTo(b.MaxZ));

        var (minB, maxB) = model.FullBounds();
        return new SectionDrawing2D(zCut, viewDepth, cutItems, belowItems, overheadItems, minB.X, maxB.X, minB.Y, maxB.Y);
    }

    private static List<P2[]> ProjectOutlines2D(StructuralElement e)
    {
        var list = new List<P2[]>();
        switch (e)
        {
            case Column c:
                var (sx, sy) = ElementInfo.ColumnPlanSize(c);
                double cx = c.J.Position.X, cy = c.J.Position.Y;
                list.Add(new[]
                {
                    new P2(cx - sx / 2, cy - sy / 2), new P2(cx + sx / 2, cy - sy / 2),
                    new P2(cx + sx / 2, cy + sy / 2), new P2(cx - sx / 2, cy + sy / 2)
                });
                break;
            case Beam b:
                double ax = b.I.Position.X, ay = b.I.Position.Y, bx = b.J.Position.X, by = b.J.Position.Y;
                double len = Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
                if (len < 1e-6) break;
                double hw = ElementInfo.BeamPlanWidth(b) / 2;
                double nx = -(by - ay) / len * hw, ny = (bx - ax) / len * hw;
                list.Add(new[]
                {
                    new P2(ax + nx, ay + ny), new P2(bx + nx, by + ny),
                    new P2(bx - nx, by - ny), new P2(ax - nx, ay - ny)
                });
                break;
            case Wall w:
                list.Add(w.PlanOutline(w.Thickness).ToArray());
                break;
            case Slab s:
                list.Add(s.Boundary.ToArray());
                foreach (var hole in s.Openings) list.Add(hole.ToArray());
                break;
        }
        return list;
    }

    private static P2 CentroidOfLargest(IReadOnlyList<PolygonLoop2D> loops)
    {
        PolygonLoop2D best = loops.OrderByDescending(l => l.Area).First();
        return AveragePoint(best.Points);
    }

    private static P2 AveragePoint(IReadOnlyList<P2> pts)
    {
        if (pts.Count == 0) return default;
        return new P2(pts.Average(p => p.X), pts.Average(p => p.Y));
    }
}
