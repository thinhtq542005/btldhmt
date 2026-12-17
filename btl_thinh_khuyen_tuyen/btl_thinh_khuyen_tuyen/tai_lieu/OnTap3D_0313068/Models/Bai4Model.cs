// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Bài 4 – Nhà khung thép tiết diện chữ I: lớp mô hình
using System.Windows;

namespace OnTap3D_0313068.Models;

public class ISection
{
    public double H  { get; set; }   // chiều cao tiết diện (mm)
    public double Bf { get; set; }   // bề rộng cánh (mm)
    public double Tw { get; set; }   // dày bụng (mm)
    public double Tf { get; set; }   // dày cánh (mm)

    // Diện tích tiết diện (mm²)
    public double Area => 2 * Bf * Tf + (H - 2 * Tf) * Tw;

    // Khối lượng tuyến tính (kg/m)
    public double KgPerM => Area * 1e-6 * 7850;  // mm² → m² × ρ

    // 12 đỉnh đa giác tiết diện I (đơn vị mm, gốc tâm bụng)
    // Thứ tự ngược chiều kim đồng hồ khi nhìn từ đầu kéo về
    public Point[] Profile()
    {
        double hw = H / 2;    // nửa chiều cao
        double bw = Bf / 2;   // nửa bề rộng cánh
        double tw2 = Tw / 2;  // nửa dày bụng
        // 12 đỉnh: đáy cánh dưới → bụng phải → cánh trên
        return new Point[]
        {
            new(-bw, -hw),          // 0: góc ngoài trái dưới cánh dưới
            new( bw, -hw),          // 1: góc ngoài phải dưới cánh dưới
            new( bw, -hw + Tf),     // 2: góc trong phải trên cánh dưới
            new( tw2, -hw + Tf),    // 3: góc bụng phải dưới
            new( tw2,  hw - Tf),    // 4: góc bụng phải trên
            new( bw,  hw - Tf),     // 5: góc trong phải dưới cánh trên
            new( bw,  hw),          // 6: góc ngoài phải trên cánh trên
            new(-bw,  hw),          // 7: góc ngoài trái trên cánh trên
            new(-bw,  hw - Tf),     // 8: góc trong trái dưới cánh trên
            new(-tw2,  hw - Tf),    // 9: góc bụng trái trên
            new(-tw2, -hw + Tf),    // 10: góc bụng trái dưới
            new(-bw, -hw + Tf),     // 11: góc trong trái trên cánh dưới
        };
    }
}

public class Bai4Model
{
    public double[] SpansX  { get; set; } = { 6000, 6000, 6000, 6000 }; // 4 nhịp x=6000
    public double[] SpansY  { get; set; } = { 7500, 7500 };              // 2 nhịp y=7500
    public double[] Storeys { get; set; } = { 4500, 4000 };

    public ISection Column { get; set; } = new() { H=300, Bf=300, Tw=10, Tf=15 };
    public ISection Main   { get; set; } = new() { H=500, Bf=200, Tw=10, Tf=16 };
    public ISection Second { get; set; } = new() { H=300, Bf=150, Tw=6.5, Tf=9 };

    // Nâng cao
    public bool HasBasePlate { get; set; } = false;
    public double PlateX { get; set; } = 500;
    public double PlateY { get; set; } = 500;
    public double PlateT { get; set; } = 25;
    public bool HasBrace  { get; set; } = false;
    public double RodD    { get; set; } = 24;

    public double[] XCoords()
    {
        var xs = new double[SpansX.Length + 1];
        xs[0] = 0; for (int i = 0; i < SpansX.Length; i++) xs[i+1] = xs[i] + SpansX[i];
        return xs;
    }
    public double[] YCoords()
    {
        var ys = new double[SpansY.Length + 1];
        ys[0] = 0; for (int i = 0; i < SpansY.Length; i++) ys[i+1] = ys[i] + SpansY[i];
        return ys;
    }
    public double[] FloorZ()
    {
        var zs = new double[Storeys.Length + 1];
        zs[0] = 0; for (int i = 0; i < Storeys.Length; i++) zs[i+1] = zs[i] + Storeys[i];
        return zs;
    }

    public int ColCount  => (SpansX.Length+1) * (SpansY.Length+1);
    public int MainCount => (SpansX.Length+1) * SpansY.Length * Storeys.Length;
    public int SecCount  => SpansX.Length * (SpansY.Length+1) * Storeys.Length;
}
