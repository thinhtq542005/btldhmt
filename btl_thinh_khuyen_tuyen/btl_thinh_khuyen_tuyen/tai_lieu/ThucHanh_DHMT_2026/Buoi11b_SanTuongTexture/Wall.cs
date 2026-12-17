// Học phần Đồ họa máy tính (HUCE) – Lab 11b: sàn, tường và thư viện texture
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Windows.Media.Media3D;

namespace Lab11b_SanTuongTexture;

/// <summary>Lỗ cửa trên tường. Offset đo dọc tường từ điểm Start (m).</summary>
public sealed class Opening
{
    public string Name { get; set; } = "Cửa";
    public double Offset { get; set; }
    public double Width { get; set; } = 0.9;
    public double Bottom { get; set; }            // 0 = cửa đi; > 0 = cửa sổ (cao độ bậu)
    public double Top { get; set; } = 2.2;        // cao độ đỉnh lỗ (đáy lanh tô)
}

/// <summary>
/// Tường thẳng theo đường trục Start → End, dày Thickness, cao Height, đặt trên cao độ BaseZ.
/// Mặt bên PHẢI (đi từ Start về End) là mặt NGOÀI, mặt bên TRÁI là mặt TRONG –
/// vì vậy các tường của một phòng phải khai báo theo chiều NGƯỢC kim đồng hồ.
/// </summary>
public sealed class Wall
{
    public string Name { get; set; } = "Tường";
    public Point3D Start { get; set; }
    public Point3D End { get; set; }
    public double Thickness { get; set; } = 0.22;
    public double Height { get; set; } = 3.3;
    public double BaseZ { get; set; }

    /// <summary>Kéo dài (+) hoặc rút ngắn (−) ở hai đầu so với đường trục, để hai tường gặp nhau ở góc không hở, không chồng.</summary>
    public double ExtendStart { get; set; }
    public double ExtendEnd { get; set; }

    /// <summary>Độ lệch u của mặt ngoài: bằng tổng chiều dài các tường đứng trước → vân gạch chạy liên tục quanh nhà.</summary>
    public double UOffset { get; set; }

    public List<Opening> Openings { get; } = new();

    public double Length => (End - Start).Length;

    /// <summary>
    /// Chia tường thành các khối hộp: đoạn đặc giữa các lỗ, khối dưới bậu cửa sổ, khối lanh tô trên lỗ.
    /// Mỗi khối là một hộp 6 mặt; mặt ngoài → outside, mặt trong → inside, còn lại (đỉnh, đầu, má cửa) → edge.
    /// </summary>
    public void Build(MeshBuilder outside, MeshBuilder inside, MeshBuilder edge)
    {
        var f = new Frame(new Point3D(Start.X, Start.Y, BaseZ), End - Start);
        double t2 = Thickness / 2, h = Height;
        double s0 = -ExtendStart, s1 = Length + ExtendEnd;

        MeshBuilder Pick(BoxFace face) => face switch
        {
            BoxFace.Right => outside,
            BoxFace.Left => inside,
            _ => edge
        };
        void Piece(double a, double b, double z0, double z1)
        {
            if (b - a > 1e-6 && z1 - z0 > 1e-6)
                MeshBuilder.AddBox(f, a, b, -t2, t2, z0, z1, Pick, UOffset);
        }

        double s = s0;
        foreach (Opening o in Openings.OrderBy(o => o.Offset))
        {
            double a = Math.Clamp(o.Offset, s, s1);
            double b = Math.Clamp(o.Offset + o.Width, a, s1);
            Piece(s, a, 0, h);                               // đoạn tường đặc trước lỗ
            Piece(a, b, 0, Math.Min(o.Bottom, h));           // phần tường dưới bậu (cửa đi: Bottom = 0 → bỏ qua)
            Piece(a, b, Math.Max(o.Top, 0), h);              // lanh tô phía trên lỗ
            s = b;
        }
        Piece(s, s1, 0, h);                                  // đoạn cuối
    }
}
