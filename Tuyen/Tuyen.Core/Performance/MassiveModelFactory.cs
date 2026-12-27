// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề E: bộ sinh nhanh O(N) mô hình 5.000 / 10.000 / 15.000 / 20.000 cấu kiện phục vụ benchmark FPS), đã kiểm chứng bằng Tuyen.Tests/TopicBETests.cs.
namespace Tuyen.Core.Performance;

/// <summary>
/// Sinh nhanh mô hình nhà nhiều tầng quy mô lớn (5.000–20.000 cấu kiện) trong độ phức tạp O(N)
/// thay vì O(N²) tìm nút tuyến tính. Lưới chuẩn 12×12 nhịp có đúng 625 cấu kiện/tầng (169 cột + 312 dầm + 144 sàn).
/// </summary>
public static class MassiveModelFactory
{
    public static StructuralModel CreatePreset5k() => CreateMassiveGrid(12, 12, 8);    // 5.000 cấu kiện (60.000 tam giác)
    public static StructuralModel CreatePreset10k() => CreateMassiveGrid(12, 12, 16);  // 10.000 cấu kiện (120.000 tam giác)
    public static StructuralModel CreatePreset15k() => CreateMassiveGrid(12, 12, 24);  // 15.000 cấu kiện (180.000 tam giác)
    public static StructuralModel CreatePreset20k() => CreateMassiveGrid(12, 12, 32);  // 20.000 cấu kiện (240.000 tam giác)

    public static StructuralModel CreateMassiveGrid(int baysX, int baysY, int stories, double dx = 6.0, double dy = 5.0, double storyHeight = 3.6)
    {
        if (baysX < 1 || baysY < 1 || stories < 1) throw new ArgumentException("Số nhịp và số tầng phải dương.");
        int nx = baysX + 1, ny = baysY + 1;
        double[] gx = Enumerable.Range(0, nx).Select(i => Math.Round(i * dx, 4)).ToArray();
        double[] gy = Enumerable.Range(0, ny).Select(j => Math.Round(j * dy, 4)).ToArray();
        Story[] stList = Enumerable.Range(1, stories).Select(k => new Story("T" + k, Math.Round(k * storyHeight, 4))).ToArray();

        // Cấp phát nút trực tiếp bằng mảng 3 chiều O(N)
        var gridNodes = new Node[nx, ny, stories + 1];
        int nid = 1;
        for (int k = 0; k <= stories; k++)
        {
            double z = k == 0 ? 0.0 : stList[k - 1].Elevation;
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                    gridNodes[i, j, k] = new Node(nid++, new Vec3(gx[i], gy[j], z));
        }

        ISection colSec = new RectSection(0.40, 0.40);
        ISection beamSec = new RectSection(0.25, 0.50);
        int perStory = nx * ny + baysX * ny + baysY * nx + baysX * baysY;
        var elems = new List<StructuralElement>(perStory * stories);

        int cId = 1, bId = 1, sId = 1;
        for (int k = 1; k <= stories; k++)
        {
            double zTop = stList[k - 1].Elevation;
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                    elems.Add(new Column(gridNodes[i, j, k - 1], gridNodes[i, j, k], colSec) { Name = "C" + cId++ });

            for (int j = 0; j < ny; j++)
                for (int i = 0; i < baysX; i++)
                    elems.Add(new Beam(gridNodes[i, j, k], gridNodes[i + 1, j, k], beamSec) { Name = "D" + bId++ });

            for (int i = 0; i < nx; i++)
                for (int j = 0; j < baysY; j++)
                    elems.Add(new Beam(gridNodes[i, j, k], gridNodes[i, j + 1, k], beamSec) { Name = "D" + bId++ });

            for (int j = 0; j < baysY; j++)
                for (int i = 0; i < baysX; i++)
                {
                    var poly = new[] { new P2(gx[i], gy[j]), new P2(gx[i + 1], gy[j]), new P2(gx[i + 1], gy[j + 1]), new P2(gx[i], gy[j + 1]) };
                    elems.Add(new Slab(poly, zTop, 0.14) { Name = "S" + sId++ });
                }
        }

        var model = new StructuralModel();
        model.RestoreState(new ModelState(gx, gy, stList, elems.ToArray()));
        return model;
    }
}
