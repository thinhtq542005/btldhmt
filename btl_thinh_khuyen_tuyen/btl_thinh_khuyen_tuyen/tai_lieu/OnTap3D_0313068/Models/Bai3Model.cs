// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Bài 3 – Nhà khung BTCT: lớp mô hình

namespace OnTap3D_0313068.Models;

public class Bai3Model
{
    // ── Tham số nhập (mm) ────────────────────────────────────────────────────
    public double[] SpansX   { get; set; } = { 6000, 6000, 6000 };   // nhịp theo X (3 nhịp)
    public double[] SpansY   { get; set; } = { 6000, 3600 };         // nhịp theo Y
    public double[] Storeys  { get; set; } = { 4200, 3600, 3600, 3600 }; // chiều cao tầng (4 tầng vì b=3 lẻ)

    // Tiết diện cột C1
    public double Bc { get; set; } = 300;
    public double Hc { get; set; } = 400;

    // Tiết diện dầm D1 (phương Y)
    public double B1 { get; set; } = 220;
    public double H1 { get; set; } = 600;

    // Tiết diện dầm D2 (phương X)
    public double B2 { get; set; } = 220;
    public double H2 { get; set; } = 400;

    // Chiều dày sàn
    public double Ts { get; set; } = 120;

    // Nâng cao: cột tròn
    public bool RoundCol { get; set; } = false;
    public double Dc     { get; set; } = 400;

    // ── Tọa độ trục lũy kế (mm) ──────────────────────────────────────────────
    public double[] XCoords()
    {
        var xs = new double[SpansX.Length + 1];
        xs[0] = 0;
        for (int i = 0; i < SpansX.Length; i++) xs[i + 1] = xs[i] + SpansX[i];
        return xs;
    }

    public double[] YCoords()
    {
        var ys = new double[SpansY.Length + 1];
        ys[0] = 0;
        for (int i = 0; i < SpansY.Length; i++) ys[i + 1] = ys[i] + SpansY[i];
        return ys;
    }

    // Cao độ sàn từng tầng (mm), tầng 0 = mặt móng (z=0)
    public double[] FloorZ()
    {
        var zs = new double[Storeys.Length + 1];
        zs[0] = 0;
        for (int i = 0; i < Storeys.Length; i++) zs[i + 1] = zs[i] + Storeys[i];
        return zs;
    }

    // ── Thống kê ─────────────────────────────────────────────────────────────
    public int ColCount  => (SpansX.Length + 1) * (SpansY.Length + 1) * Storeys.Length;
    public int BeamD1Count => (SpansX.Length + 1) * SpansY.Length * Storeys.Length;
    public int BeamD2Count => SpansX.Length * (SpansY.Length + 1) * Storeys.Length;

    public double TotalVolCol()
    {
        double[] xs = XCoords(), ys = YCoords(), zs = FloorZ();
        double vol = 0;
        for (int k = 0; k < Storeys.Length; k++)
        {
            double colH = Storeys[k] - Ts; // chiều dài cột mỗi tầng
            for (int j = 0; j < ys.Length; j++)
                for (int i = 0; i < xs.Length; i++)
                    vol += Bc * Hc * colH;
        }
        return vol * 1e-9; // m³
    }
}
