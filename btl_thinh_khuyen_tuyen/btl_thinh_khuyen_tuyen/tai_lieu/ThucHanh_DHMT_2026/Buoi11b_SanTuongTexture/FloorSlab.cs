// Học phần Đồ họa máy tính (HUCE) – Lab 11b: sàn, tường và thư viện texture
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Windows.Media.Media3D;

namespace Lab11b_SanTuongTexture;

/// <summary>Sàn bê tông hình chữ nhật. Mặt trên (lớp lát) và các mặt còn lại (bê tông) dùng hai vật liệu khác nhau.</summary>
public sealed class FloorSlab
{
    public double X0 { get; set; }
    public double Y0 { get; set; }
    public double X1 { get; set; } = 6;
    public double Y1 { get; set; } = 4.5;
    public double TopZ { get; set; }               // cao độ mặt sàn hoàn thiện
    public double Thickness { get; set; } = 0.15;  // chiều dày sàn

    /// <param name="top">nhận mặt trên (gạch lát, sàn gỗ…)</param>
    /// <param name="sides">nhận 4 mặt bên + mặt đáy (bê tông)</param>
    public void Build(MeshBuilder top, MeshBuilder sides)
    {
        // Hệ cục bộ trùng hệ thế giới (gốc O, D = +X) → u = x, v = −y:
        // các viên gạch lát thẳng hàng với trục lưới công trình, không phụ thuộc kích thước sàn.
        var f = new Frame(new Point3D(0, 0, 0), new Vector3D(1, 0, 0));
        MeshBuilder.AddBox(f, X0, X1, Y0, Y1, TopZ - Thickness, TopZ,
            face => face == BoxFace.Top ? top : sides);
    }
}
