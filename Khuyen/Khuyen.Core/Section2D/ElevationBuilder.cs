// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề F: sinh khung nhìn mặt đứng Elevation chiếu song song theo trục lưới X/Y), đã kiểm chứng bằng Khuyen.Tests/TopicCFTests.cs.
namespace Khuyen.Core.Section2D;

/// <summary>Sinh bản vẽ mặt đứng (Elevation View) chiếu song song dọc theo một trục lưới (1–4 hoặc A–E).</summary>
public static class ElevationBuilder
{
    public static ElevationDrawing2D Build(StructuralModel model, FramePlane plane, ViewLimits limits = null)
    {
        var items = new List<ElevationItem2D>();
        const double tol = 0.05;

        double U(Vec3 p) => plane.Axis == 'Y' ? p.X : p.Y;
        double Ortho(Vec3 p) => plane.Axis == 'Y' ? p.Y : p.X;

        foreach (StructuralElement e in model.Elements)
        {
            if (limits != null && !limits.Allows(e)) continue;
            switch (e)
            {
                case Column c when Math.Abs(Ortho(c.I.Position) - plane.Coord) <= tol && Math.Abs(Ortho(c.J.Position) - plane.Coord) <= tol:
                {
                    var (sx, sy) = ElementInfo.ColumnPlanSize(c);
                    double hw = (plane.Axis == 'Y' ? sx : sy) / 2.0;
                    double u = U(c.I.Position);
                    double z0 = Math.Min(c.I.Position.Z, c.J.Position.Z);
                    double z1 = Math.Max(c.I.Position.Z, c.J.Position.Z);
                    items.Add(new ElevationItem2D(c, c.TypeName, u - hw, z0, u + hw, z1, $"{c.Name} {ElementInfo.Dims(c)}"));
                    break;
                }
                case Beam b when Math.Abs(Ortho(b.I.Position) - plane.Coord) <= tol && Math.Abs(Ortho(b.J.Position) - plane.Coord) <= tol:
                {
                    double u0 = Math.Min(U(b.I.Position), U(b.J.Position));
                    double u1 = Math.Max(U(b.I.Position), U(b.J.Position));
                    var outline = b.Section.Outline();
                    double depth = outline.Max(p => p.Y) - outline.Min(p => p.Y);
                    double zTop = Math.Max(b.I.Position.Z, b.J.Position.Z);
                    items.Add(new ElevationItem2D(b, b.TypeName, u0, zTop - depth, u1, zTop, $"{b.Name} {ElementInfo.Dims(b)}"));
                    break;
                }
                case Wall w when Math.Abs(Ortho(w.I.Position) - plane.Coord) <= tol && Math.Abs(Ortho(w.J.Position) - plane.Coord) <= tol:
                {
                    double u0 = Math.Min(U(w.I.Position), U(w.J.Position));
                    double u1 = Math.Max(U(w.I.Position), U(w.J.Position));
                    items.Add(new ElevationItem2D(w, w.TypeName, u0, w.I.Position.Z, u1, w.JTop.Position.Z, $"{w.Name} {ElementInfo.Dims(w)}"));
                    break;
                }
            }
        }

        double[] cross = plane.Axis == 'Y' ? model.Grid.X.ToArray() : model.Grid.Y.ToArray();
        string[] labels = plane.Axis == 'Y'
            ? Enumerable.Range(0, cross.Length).Select(GridSystem.XLabel).ToArray()
            : Enumerable.Range(0, cross.Length).Select(GridSystem.YLabel).ToArray();

        return new ElevationDrawing2D(
            plane.Axis, plane.Label, plane.Coord, cross, labels,
            model.Stories.OrderBy(s => s.Elevation).ToArray(), items);
    }
}
