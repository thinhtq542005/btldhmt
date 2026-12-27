// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (phép biến đổi thế giới ↔ màn hình cho mặt bằng 2D), đã kiểm chứng: Tests kiểm ToWorld(ToScreen(p)) = p và zoom giữ nguyên điểm dưới con trỏ.
namespace EtabsMini.Core.Interaction;

/// <summary>Phép biến đổi afin mặt bằng: x_màn = OffsetX + Scale·x, y_màn = OffsetY − Scale·y (trục y màn hình hướng xuống nên đảo dấu).</summary>
public sealed class PlanMapper
{
    public double Scale { get; set; } = 10;            // pixel / mét
    public double OffsetX { get; set; }
    public double OffsetY { get; set; }

    public (double X, double Y) ToScreen(double x, double y) => (OffsetX + Scale * x, OffsetY - Scale * y);
    public (double X, double Y) ToWorld(double sx, double sy) => ((sx - OffsetX) / Scale, (OffsetY - sy) / Scale);

    /// <summary>Vừa khít hộp [minX, maxX] × [minY, maxY] vào khung w × h, chừa lề margin pixel.</summary>
    public void Fit(double minX, double minY, double maxX, double maxY, double w, double h, double margin = 40)
    {
        double dx = Math.Max(maxX - minX, 1e-6), dy = Math.Max(maxY - minY, 1e-6);
        Scale = Math.Max(1e-3, Math.Min((w - 2 * margin) / dx, (h - 2 * margin) / dy));
        OffsetX = w / 2 - Scale * (minX + maxX) / 2;
        OffsetY = h / 2 + Scale * (minY + maxY) / 2;
    }

    /// <summary>Zoom tại điểm màn hình (sx, sy): điểm thế giới dưới con trỏ đứng yên.</summary>
    public void ZoomAt(double sx, double sy, double factor)
    {
        var (wx, wy) = ToWorld(sx, sy);
        Scale = Math.Clamp(Scale * factor, 0.5, 5000);
        OffsetX = sx - Scale * wx;
        OffsetY = sy + Scale * wy;
    }

    public void Pan(double dxPixel, double dyPixel) { OffsetX += dxPixel; OffsetY += dyPixel; }
}
