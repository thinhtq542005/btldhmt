// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề F: kiểu dữ liệu bản vẽ mặt cắt 2D, vòng kín, nét hatch, nét thấy và mặt đứng Elevation), đã kiểm chứng bằng Khuyen.Tests/TopicCFTests.cs.
namespace Khuyen.Core.Section2D;

/// <summary>Đoạn thẳng 2D trên mặt phẳng bản vẽ (đơn vị mét).</summary>
public readonly record struct Segment2D(P2 A, P2 B)
{
    public double Length => Math.Sqrt((B.X - A.X) * (B.X - A.X) + (B.Y - A.Y) * (B.Y - A.Y));
}

/// <summary>Một vòng đa giác kín sinh từ giao tuyến mặt phẳng cắt với lưới tam giác của cấu kiện.</summary>
public sealed record PolygonLoop2D(IReadOnlyList<P2> Points, double SignedArea)
{
    public double Area => Math.Abs(SignedArea);
}

/// <summary>Một cấu kiện bị mặt phẳng z = z_cut cắt qua: chứa các vòng nét cắt đậm, nét gạch hatch và vị trí ghi nhãn.</summary>
public sealed record CutElement2D(
    StructuralElement Element,
    string Category,
    IReadOnlyList<PolygonLoop2D> Loops,
    IReadOnlyList<Segment2D> HatchLines,
    P2 LabelPos,
    string Label)
{
    public double CutArea => Loops.Sum(l => l.Area);
}

/// <summary>Một cấu kiện nằm dưới (nét thấy mảnh) hoặc ngay trên (nét đứt overhead) mặt phẳng cắt.</summary>
public sealed record ProjectedElement2D(
    StructuralElement Element,
    string Category,
    double MaxZ,
    IReadOnlyList<P2[]> Outlines,
    P2 LabelPos,
    string Label);

/// <summary>Kết quả đầy đủ của một bản vẽ mặt cắt ngang 2D sinh tại cao độ bất kỳ z = CutZ.</summary>
public sealed record SectionDrawing2D(
    double CutZ,
    double ViewDepth,
    IReadOnlyList<CutElement2D> CutItems,
    IReadOnlyList<ProjectedElement2D> VisibleBelow,
    IReadOnlyList<ProjectedElement2D> OverheadItems,
    double MinX, double MaxX, double MinY, double MaxY)
{
    public int TotalCutLoops => CutItems.Sum(c => c.Loops.Count);
    public int TotalHatchLines => CutItems.Sum(c => c.HatchLines.Count);
}

/// <summary>Một hình chiếu chữ nhật trên mặt đứng theo trục lưới (tọa độ ngang U, cao độ Z).</summary>
public sealed record ElevationItem2D(
    StructuralElement Element,
    string Category,
    double U0, double Z0, double U1, double Z1,
    string Label);

/// <summary>Bản vẽ mặt đứng (Elevation) chiếu song song theo một trục lưới X hoặc Y.</summary>
public sealed record ElevationDrawing2D(
    char Axis,
    string AxisLabel,
    double Coord,
    double[] CrossCoords,
    string[] CrossLabels,
    Story[] Stories,
    IReadOnlyList<ElevationItem2D> Items);
