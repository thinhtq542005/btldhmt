// Học phần Đồ họa máy tính (HUCE) – Lab 11b: sàn, tường và thư viện texture
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Windows;
using System.Windows.Media.Media3D;

namespace Lab11b_SanTuongTexture;

/// <summary>Sáu mặt của một hộp, gọi theo hệ tọa độ cục bộ (s, w, z).</summary>
public enum BoxFace { Right, Left, Top, Bottom, Start, End }

/// <summary>
/// Hệ tọa độ cục bộ của một cấu kiện:
///   s – dọc trục cấu kiện (phương D),
///   w – ngang, dương về bên TRÁI khi đi theo D (phương L = Z × D),
///   z – thẳng đứng (Z).
/// Điểm thế giới: P = O + s·D + w·L + z·Z.
/// </summary>
public readonly struct Frame
{
    public static readonly Vector3D Z = new(0, 0, 1);
    public Point3D Origin { get; }
    public Vector3D D { get; }
    public Vector3D L { get; }

    public Frame(Point3D origin, Vector3D direction)
    {
        direction.Z = 0;                 // tường, sàn nằm ngang: chỉ lấy phương trên mặt bằng
        direction.Normalize();
        Origin = origin; D = direction; L = Vector3D.CrossProduct(Z, direction);
    }

    public Point3D P(double s, double w, double z) => Origin + D * s + L * w + Z * z;
}

/// <summary>Gom các mặt tứ giác vào một MeshGeometry3D. Mỗi mặt có 4 đỉnh riêng (cạnh cứng, UV riêng).</summary>
public sealed class MeshBuilder
{
    private readonly MeshGeometry3D _m = new();
    public int QuadCount { get; private set; }

    /// <summary>a → b → c → d phải ngược chiều kim đồng hồ khi nhìn từ phía pháp tuyến n.</summary>
    public void AddQuad(Point3D a, Point3D b, Point3D c, Point3D d, Vector3D n, Point ta, Point tb, Point tc, Point td)
    {
        int i = _m.Positions.Count;
        _m.Positions.Add(a); _m.Positions.Add(b); _m.Positions.Add(c); _m.Positions.Add(d);
        for (int k = 0; k < 4; k++) _m.Normals.Add(n);
        _m.TextureCoordinates.Add(ta); _m.TextureCoordinates.Add(tb); _m.TextureCoordinates.Add(tc); _m.TextureCoordinates.Add(td);
        foreach (int t in new[] { 0, 1, 2, 0, 2, 3 }) _m.TriangleIndices.Add(i + t);
        QuadCount++;
    }

    public MeshGeometry3D ToMesh() { _m.Freeze(); return _m; }

    /// <summary>
    /// Thêm hộp [s0, s1] × [w0, w1] × [z0, z1] trong hệ cục bộ f.
    /// pick(mặt) cho biết mặt đó vào MeshBuilder nào (mỗi builder = một vật liệu); trả về null để bỏ mặt.
    /// UV đo bằng MÉT: u theo phương ngang của mặt, v = −z (ảnh có v hướng xuống, z hướng lên).
    /// Kích thước thật của một ô ảnh KHÔNG nằm ở đây mà ở cọ vẽ (xem MaterialLibrary.CreateMaterial).
    /// uOffset: cộng thêm vào u của hai mặt dọc để vân gạch chạy liên tục từ tường này sang tường kế tiếp.
    /// </summary>
    public static void AddBox(Frame f, double s0, double s1, double w0, double w1, double z0, double z1,
                              Func<BoxFace, MeshBuilder> pick, double uOffset = 0)
    {
        double a = uOffset + s0, b = uOffset + s1;

        // Mặt PHẢI (w = w0), pháp tuyến −L. Người nhìn thấy D hướng sang phải → u = s.
        pick(BoxFace.Right)?.AddQuad(f.P(s0, w0, z0), f.P(s1, w0, z0), f.P(s1, w0, z1), f.P(s0, w0, z1), -f.L,
            new(a, -z0), new(b, -z0), new(b, -z1), new(a, -z1));

        // Mặt TRÁI (w = w1), pháp tuyến +L. Người nhìn thấy D hướng sang trái → u = −s (tránh ảnh bị lật gương).
        pick(BoxFace.Left)?.AddQuad(f.P(s1, w1, z0), f.P(s0, w1, z0), f.P(s0, w1, z1), f.P(s1, w1, z1), f.L,
            new(-b, -z0), new(-a, -z0), new(-a, -z1), new(-b, -z1));

        // Mặt TRÊN (z = z1), pháp tuyến +Z: u = s, v = −w.
        pick(BoxFace.Top)?.AddQuad(f.P(s0, w0, z1), f.P(s1, w0, z1), f.P(s1, w1, z1), f.P(s0, w1, z1), Frame.Z,
            new(s0, -w0), new(s1, -w0), new(s1, -w1), new(s0, -w1));

        // Mặt DƯỚI (z = z0), pháp tuyến −Z: nhìn từ dưới lên, D hướng sang trái → u = −s.
        pick(BoxFace.Bottom)?.AddQuad(f.P(s0, w1, z0), f.P(s1, w1, z0), f.P(s1, w0, z0), f.P(s0, w0, z0), -Frame.Z,
            new(-s0, -w1), new(-s1, -w1), new(-s1, -w0), new(-s0, -w0));

        // Mặt ĐẦU (s = s0), pháp tuyến −D: người nhìn thấy L hướng sang trái → u = −w.
        pick(BoxFace.Start)?.AddQuad(f.P(s0, w1, z0), f.P(s0, w0, z0), f.P(s0, w0, z1), f.P(s0, w1, z1), -f.D,
            new(-w1, -z0), new(-w0, -z0), new(-w0, -z1), new(-w1, -z1));

        // Mặt CUỐI (s = s1), pháp tuyến +D: L hướng sang phải → u = w.
        pick(BoxFace.End)?.AddQuad(f.P(s1, w0, z0), f.P(s1, w1, z0), f.P(s1, w1, z1), f.P(s1, w0, z1), f.D,
            new(w0, -z0), new(w1, -z0), new(w1, -z1), new(w0, -z1));
    }
}
