// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (thang màu xanh→đỏ và tham số hóa đỉnh theo trục thanh), đã kiểm chứng: Tests kiểm các nút màu, kẹp giá trị, tham số s trên đoạn I–J.
namespace EtabsMini.Core;

/// <summary>Thang màu cầu vồng t ∈ [0, 1]: xanh dương → xanh lá → vàng → đỏ (nội suy tuyến tính giữa 4 nút màu).</summary>
public static class ColorMap
{
    public static readonly (double T, byte R, byte G, byte B)[] Stops =
    {
        (0.0, 30, 60, 230), (1.0 / 3, 40, 200, 70), (2.0 / 3, 250, 220, 40), (1.0, 220, 30, 30)
    };

    public static (byte R, byte G, byte B) Rainbow(double t)
    {
        t = double.IsNaN(t) ? 0 : Math.Clamp(t, 0, 1);
        for (int k = 0; k + 1 < Stops.Length; k++)
        {
            var (t0, r0, g0, b0) = Stops[k]; var (t1, r1, g1, b1) = Stops[k + 1];
            if (t > t1 && k + 2 < Stops.Length) continue;
            double a = (t - t0) / (t1 - t0);
            byte L(byte p, byte q) => (byte)Math.Round(p + a * (q - p));
            return (L(r0, r1), L(g0, g1), L(b0, b1));
        }
        return (Stops[^1].R, Stops[^1].G, Stops[^1].B);
    }

    /// <summary>Chuẩn hóa v về [0, 1]; khi max ≈ min (mọi giá trị như nhau) trả 0.</summary>
    public static double Normalize(double v, double min, double max)
        => max - min < 1e-12 ? 0 : Math.Clamp((v - min) / (max - min), 0, 1);

    /// <summary>
    /// Tham số màu của từng đỉnh lưới của một thanh I→J: chiếu đỉnh lên trục thanh, s = (P − I)·(J − I) / |J − I|² ∈ [0, 1],
    /// t = tI + s·(tJ − tI). Hai đầu có giá trị chuẩn hóa tI, tJ nên màu biến thiên liên tục dọc thanh.
    /// </summary>
    public static double[] VertexParameter(MeshData mesh, Vec3 i, Vec3 j, double tI, double tJ)
    {
        Vec3 d = j - i; double len2 = Vec3.Dot(d, d);
        var t = new double[mesh.Positions.Count];
        for (int k = 0; k < t.Length; k++)
        {
            double s = len2 < 1e-12 ? 0 : Math.Clamp(Vec3.Dot(mesh.Positions[k] - i, d) / len2, 0, 1);
            t[k] = tI + s * (tJ - tI);
        }
        return t;
    }
}
