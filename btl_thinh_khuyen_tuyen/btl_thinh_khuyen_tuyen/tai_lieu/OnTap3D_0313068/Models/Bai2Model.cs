// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Bài 2 – Cấu kiện đơn: Cột, Dầm, Sàn

namespace OnTap3D_0313068.Models;

public class ColModel
{
    public double Bc     { get; set; } = 300;   // cạnh tiết diện theo X (mm)
    public double Hc     { get; set; } = 300;   // cạnh tiết diện theo Y (mm)
    public double Height { get; set; } = 3600;  // chiều cao cột (mm)

    public string Validate()
    {
        if (Bc <= 0 || Hc <= 0 || Height <= 0) return "Kích thước cột phải > 0";
        return null;
    }
    public double Volume()  => Bc * Hc * Height * 1e-9;  // m³
    public double Mass()    => Volume() * 2500 / 1000;    // tấn
}

public class BeamModel
{
    public double Bd   { get; set; } = 220;   // bề rộng (mm)
    public double Hd   { get; set; } = 400;   // chiều cao (mm)
    public double Span { get; set; } = 5600;  // chiều dài (mm)

    public string Validate()
    {
        if (Bd <= 0 || Hd <= 0 || Span <= 0) return "Kích thước dầm phải > 0";
        return null;
    }
    public double Volume() => Bd * Hd * Span * 1e-9;
    public double Mass()   => Volume() * 2500 / 1000;
}

public class SlabModel
{
    public double Lx { get; set; } = 5000;   // kích thước theo X (mm)
    public double Ly { get; set; } = 3900;   // kích thước theo Y (mm)
    public double T  { get; set; } = 100;    // chiều dày (mm)

    // Nâng cao: lỗ mở
    public bool HasHole { get; set; } = false;
    public double Ox { get; set; } = 3600;
    public double Oy { get; set; } = 1200;
    public double Ax { get; set; } = 1200;
    public double Ay { get; set; } = 1800;

    public string Validate()
    {
        if (Lx <= 0 || Ly <= 0 || T <= 0) return "Kích thước sàn phải > 0";
        if (HasHole)
        {
            if (Ox < 0 || Oy < 0 || Ax <= 0 || Ay <= 0) return "Lỗ mở: kích thước không hợp lệ";
            if (Ox + Ax > Lx || Oy + Ay > Ly) return "Lỗ mở vượt ra ngoài sàn";
        }
        return null;
    }
    public double Volume()
    {
        double v = Lx * Ly * T * 1e-9;
        if (HasHole) v -= Ax * Ay * T * 1e-9;
        return v;
    }
    public double Mass() => Volume() * 2500 / 1000;
}
