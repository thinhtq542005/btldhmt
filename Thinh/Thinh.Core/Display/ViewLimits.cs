// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (mô phỏng Set Limits của ETABS), đã kiểm chứng: Tests kiểm Z ∈ [3,6; 7,2] cho 20 cột, 62 dầm, 24 sàn. 26/12/2026: hộp mặc định lấy cả lưới trục.
namespace EtabsMini.Core;

/// <summary>
/// Giới hạn hiển thị kiểu "Set Limits" của ETABS: một hộp [XMin, XMax] × [YMin, YMax] × [ZMin, ZMax].
/// Đây là LỌC ĐỐI TƯỢNG, không phải cắt hình: cấu kiện chỉ hiện khi MỌI nút/đỉnh của nó nằm trong hộp (kể cả biên, sai số 1 mm);
/// cấu kiện chỉ nằm một phần trong hộp bị ẩn hẳn, không bị cắt cụt. Lưới trục không bị ảnh hưởng.
/// </summary>
public sealed class ViewLimits
{
    public bool Enabled { get; set; }
    public double XMin { get; set; } = double.NegativeInfinity;
    public double XMax { get; set; } = double.PositiveInfinity;
    public double YMin { get; set; } = double.NegativeInfinity;
    public double YMax { get; set; } = double.PositiveInfinity;
    public double ZMin { get; set; } = double.NegativeInfinity;
    public double ZMax { get; set; } = double.PositiveInfinity;
    private const double Tol = 1e-3;

    public bool Inside(Vec3 p)
        => p.X >= XMin - Tol && p.X <= XMax + Tol && p.Y >= YMin - Tol && p.Y <= YMax + Tol && p.Z >= ZMin - Tol && p.Z <= ZMax + Tol;

    public bool Allows(StructuralElement e)
    {
        if (!Enabled) return true;
        return ElementInfo.Shape(e).Points.All(Inside);
    }

    public void SetBox(double x0, double x1, double y0, double y1, double z0, double z1)
    {
        XMin = Math.Min(x0, x1); XMax = Math.Max(x0, x1);
        YMin = Math.Min(y0, y1); YMax = Math.Max(y0, y1);
        ZMin = Math.Min(z0, z1); ZMax = Math.Max(z0, z1);
    }

    /// <summary>Đặt hộp bằng hộp bao của mô hình và lưới trục (hiện tất cả).</summary>
    public void ResetTo(StructuralModel m)
    {
        var (lo, hi) = m.FullBounds();
        SetBox(lo.X, hi.X, lo.Y, hi.Y, lo.Z, hi.Z);
    }
}
