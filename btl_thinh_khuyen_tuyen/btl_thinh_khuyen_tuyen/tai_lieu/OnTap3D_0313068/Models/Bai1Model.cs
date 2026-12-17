// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Bài 1 – Đài 3 cọc: lớp mô hình (chỉ số liệu và công thức, không chứa UI)
using System.Windows;
using System.Windows.Media.Media3D;

namespace OnTap3D_0313068.Models;

public class Bai1Model
{
    // ── Tham số (đơn vị mm) ──────────────────────────────────────────────────
    public double D   { get; set; } = 300;    // đường kính cọc
    public double S   { get; set; } = 900;    // khoảng cách tâm hai cọc
    public double C   { get; set; } = 300;    // khoảng cách tâm cọc → mép đài
    public double Hd  { get; set; } = 1000;   // chiều cao đài
    public double Lp  { get; set; } = 3000;   // chiều dài đoạn cọc thể hiện

    // Nâng cao
    public double Bc  { get; set; } = 400;    // cổ cột cạnh X (mm)
    public double Hc  { get; set; } = 400;    // cổ cột cạnh Y (mm)
    public double Hcc { get; set; } = 600;    // chiều cao cổ cột (mm)
    public double LeanT   { get; set; } = 100; // dày bê tông lót
    public double LeanExt { get; set; } = 100; // nhô ra mỗi phía

    // ── Tọa độ tâm cọc (mm, gốc G) ──────────────────────────────────────────
    public Point PileA => new(-S / 2,  -S * Math.Sqrt(3) / 6);
    public Point PileB => new( S / 2,  -S * Math.Sqrt(3) / 6);
    public Point PileC => new( 0,       S * Math.Sqrt(3) / 3);

    // ── 6 đỉnh mặt bằng lục giác (mm, gốc G, ngược chiều kim đồng hồ) ──────
    // P1(-), P2(+), P3(+), P4(+), P5(-), P6(-)
    public static Point[] HexVertices(double s, double c)
    {
        double h = s / 2;
        double yAB   = -s * Math.Sqrt(3) / 6;        // y của cọc A, B
        double yC    =  s * Math.Sqrt(3) / 3;         // y của cọc C
        double sqrt3 = Math.Sqrt(3);

        // P3, P6: đầu trên cạnh đứng (giao cạnh đứng x=±(h+c) và đường song song BC cách BC một khoảng c)
        // Đường BC: phương trình y = -s*sqrt(3)/6  (nằm ngang), nhưng thực ra BC nghiêng
        // BC đi qua B(s/2, yAB) và C(0, yC), vector BC = (-s/2, yC-yAB)
        // Đường song song cách BC một khoảng c về phía ngoài (phía A, tức phía -y)
        // Đường thẳng qua P3 cũng song song với cạnh B-C của tam giác đều
        // Hướng BC chuẩn hóa: dx=-1/2 * (nhân 2/s), dy=(yC-yAB)*2/s
        // Pháp tuyến BC (hướng ra ngoài phía dưới) = (-(yC-yAB), -s/2) chuẩn hóa
        double bcDx = -h, bcDy = yC - yAB; // vector BC
        double bcLen = Math.Sqrt(bcDx * bcDx + bcDy * bcDy);
        // Pháp tuyến hướng ra ngoài (về phía dưới/phải)
        double nxBC = bcDy / bcLen, nyBC = -bcDx / bcLen; // rotate CW

        // P3 là giao của: (1) cạnh đứng x = h+c  (2) đường song song BC ra ngoài c
        // Đường song song BC qua điểm B + c*n: B=(h, yAB), dịch ra ngoài c
        double p3x = h + c;
        // Đường song song BC: y = yAB + nyBC*c + (nyBC/nxBC)*(x - (h + nxBC*c))
        // Nhưng đơn giản hơn: đường BC có phương trình: 
        // Tam giác đều với B(h, yAB), C(0, yC):
        // Cạnh BC: đường thẳng qua B, C → (y-yAB)/(yC-yAB) = (x-h)/(0-h)
        // → y = yAB + (yC-yAB)*(h-x)/h
        // Đường song song BC cách BC một khoảng c (ra ngoài về phía A/phía dưới):
        // Dịch theo pháp tuyến n: điểm trên đường = (x, y) + c*(nxBC, nyBC)
        // Nhưng ta cần đường có cùng hướng BC, dịch ra ngoài:
        // y_new = y_BC(x) + c * (1/sin(60)) - không, dùng cách khác
        // Pháp tuyến của BC: BC=(−h, yC−yAB), pháp tuyến (ra ngoài phía B-A):
        // n = normalize(yC−yAB, h) vì xoay vector BC 90° CW
        // = (yC-yAB, h)/|BC|
        double p3y = yAB + (yC - yAB) * (h - p3x) / (-h) + c * bcLen / h;
        // Thực ra công thức đúng là (xem tài liệu đề bài):
        // P3: x=s/2+c, y = -s√3/6 + (2−√3)·c
        p3y = yAB + (2 - sqrt3) * c;

        // P4: giao cạnh trên (song song AB) cách C một khoảng c và cạnh vát
        // P4: x = c/√3, y = yC + c
        double p4x = c / sqrt3;
        double p4y = yC + c;

        return new Point[]
        {
            new(-(h + c),  yAB - c),   // P1
            new( (h + c),  yAB - c),   // P2
            new( (h + c),  p3y),        // P3
            new( p4x,      p4y),        // P4
            new(-p4x,      p4y),        // P5
            new(-(h + c),  p3y),        // P6
        };
    }

    public Point[] GetHexVertices() => HexVertices(S, C);

    // ── Kiểm tra dữ liệu ─────────────────────────────────────────────────────
    public string Validate()
    {
        if (D <= 0 || S <= 0 || C <= 0 || Hd <= 0 || Lp <= 0)
            return "Tất cả kích thước phải > 0";
        if (S < 2 * D)
            return $"s={S} < 2D={2*D}: hai cọc chạm nhau";
        if (C < D / 2)
            return $"c={C} < D/2={D/2}: cọc nằm ngoài đài";
        return null;
    }

    // ── Thống kê ────────────────────────────────────────────────────────────
    // Diện tích lục giác (mm²) → tính bằng shoelace
    public double HexArea()
    {
        var pts = GetHexVertices();
        double area = 0;
        int n = pts.Length;
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            area += pts[i].X * pts[j].Y - pts[j].X * pts[i].Y;
        }
        return Math.Abs(area) / 2;
    }

    public double VolDai()   => HexArea() * Hd * 1e-9;             // m³
    public double VolPile()  => Math.PI * (D / 2) * (D / 2) * Lp * 1e-9; // m³ (một cọc)
    public double MassDai()  => VolDai() * 2500 / 1000;             // tấn
    public double MassPiles()=> 3 * VolPile() * 2500 / 1000;        // tấn
}
