// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Sinh viên: [ĐIỀN HỌ TÊN – MSSV]
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp theo thiết kế do sinh viên yêu cầu (nhà mẫu 3 nhịp × 4 nhịp × 3 tầng), đã kiểm chứng: số lượng và thể tích được kiểm bằng Tests (60 cột, 93 dầm, 36 sàn).
namespace EtabsMini.Core;

/// <summary>Tóm tắt số lượng và thể tích của mô hình (dùng cho bảng thông tin và kiểm thử).</summary>
public sealed record ModelSummary(int Columns, int Beams, int Slabs, int Nodes,
                                  double VolumeColumns, double VolumeBeams, double VolumeSlabs)
{
    public double VolumeTotal => VolumeColumns + VolumeBeams + VolumeSlabs;
}

/// <summary>Tạo mô hình mẫu: nhà khung bê tông 3 nhịp (X) × 4 nhịp (Y) × 3 tầng, có sàn.</summary>
public static class ModelFactory
{
    public const double StoryHeight = 3.6;

    /// <summary>Lưới X = 0, 6, 12, 18; Y = 0, 5, 10, 15, 20; tầng T1..T3 cao độ 3,6 / 7,2 / 10,8 m.</summary>
    public static StructuralModel CreateHouse3x4(double slabThickness = 0.12)
    {
        var m = new StructuralModel();
        m.Grid.X.AddRange(new[] { 0.0, 6, 12, 18 });
        m.Grid.Y.AddRange(new[] { 0.0, 5, 10, 15, 20 });
        for (int k = 1; k <= 3; k++) m.Stories.Add(new Story("T" + k, k * StoryHeight));
        m.BuildFrameFromGrid(new RectSection(0.30, 0.30), new RectSection(0.22, 0.45));
        AddSlabs(m, slabThickness);
        return m;
    }

    /// <summary>Mỗi ô lưới của mỗi tầng một tấm sàn; mặt trên sàn trùng cao độ tầng (trùng mặt trên dầm).</summary>
    public static void AddSlabs(StructuralModel m, double thickness)
    {
        int k = 0;
        foreach (Story st in m.Stories.OrderBy(s => s.Elevation))
        {
            k++;
            for (int j = 0; j + 1 < m.Grid.Y.Count; j++)
                for (int i = 0; i + 1 < m.Grid.X.Count; i++)
                {
                    double x0 = m.Grid.X[i], x1 = m.Grid.X[i + 1], y0 = m.Grid.Y[j], y1 = m.Grid.Y[j + 1];
                    var boundary = new[] { new P2(x0, y0), new P2(x1, y0), new P2(x1, y1), new P2(x0, y1) };
                    m.Add(new Slab(boundary, st.Elevation, thickness)
                    { Name = $"S{k}-{GridSystem.YLabel(j)}{GridSystem.XLabel(i)}" });
                }
        }
    }

    public static ModelSummary Summarize(StructuralModel m)
    {
        double V<T>() where T : StructuralElement => m.Elements.OfType<T>().Sum(e => e.Volume);
        return new ModelSummary(m.Elements.OfType<Column>().Count(), m.Elements.OfType<Beam>().Count(),
                                m.Elements.OfType<Slab>().Count(), m.Nodes.Count, V<Column>(), V<Beam>(), V<Slab>());
    }
}
