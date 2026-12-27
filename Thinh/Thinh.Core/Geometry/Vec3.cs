// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Geometry/Vec3.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: chỉ namespace.
namespace EtabsMini.Core;

/// <summary>Vector / điểm 3D. Hệ trục tay phải, Z hướng lên, đơn vị mét.</summary>
public readonly record struct Vec3(double X, double Y, double Z)
{
    public static readonly Vec3 Zero = new(0, 0, 0);
    public static readonly Vec3 UnitX = new(1, 0, 0);
    public static readonly Vec3 UnitY = new(0, 1, 0);
    public static readonly Vec3 UnitZ = new(0, 0, 1);

    public static Vec3 operator +(Vec3 a, Vec3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vec3 operator -(Vec3 a, Vec3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vec3 operator -(Vec3 a) => new(-a.X, -a.Y, -a.Z);
    public static Vec3 operator *(double k, Vec3 a) => new(k * a.X, k * a.Y, k * a.Z);
    public static Vec3 operator *(Vec3 a, double k) => k * a;
    public static Vec3 operator /(Vec3 a, double k) => new(a.X / k, a.Y / k, a.Z / k);

    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
    public Vec3 Normalized() { double l = Length; return l < 1e-12 ? Zero : this / l; }

    public static double Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    public static Vec3 Cross(Vec3 a, Vec3 b)
        => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

    public override string ToString() => FormattableString.Invariant($"({X:0.###}; {Y:0.###}; {Z:0.###})");
}

/// <summary>Điểm 2D: tọa độ tiết diện (y theo trục 3, z theo trục 2) hoặc mặt bằng (x, y).</summary>
public readonly record struct P2(double X, double Y)
{
    public static P2 operator -(P2 a, P2 b) => new(a.X - b.X, a.Y - b.Y);
    public static double Cross(P2 a, P2 b) => a.X * b.Y - a.Y * b.X;
}
