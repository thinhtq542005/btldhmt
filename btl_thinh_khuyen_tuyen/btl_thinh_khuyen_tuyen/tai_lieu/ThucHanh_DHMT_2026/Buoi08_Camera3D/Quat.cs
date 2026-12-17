// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 08 (Buổi 8) – Toán học 3D, pipeline và camera
//  Tệp       : Quat.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows.Media.Media3D;

namespace Lab08_Camera3D
{
    /// <summary>
    /// Quaternion đơn vị q = (w; x, y, z) = (cos θ/2; sin θ/2 · trục) biểu diễn phép quay góc θ quanh trục.
    /// Tự cài phép nhân Hamilton để thấy rõ thứ tự: q = q2 · q1 nghĩa là quay q1 TRƯỚC, q2 SAU (giống ma trận vector cột).
    /// </summary>
    public readonly record struct Quat(double W, double X, double Y, double Z)
    {
        public static Quat FromAxisAngle(Vector3D axis, double deg)
        {
            axis.Normalize();
            double h = deg * Math.PI / 360, s = Math.Sin(h);
            return new Quat(Math.Cos(h), axis.X * s, axis.Y * s, axis.Z * s);
        }

        public static Quat operator *(Quat a, Quat b) => new(
            a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z,
            a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y,
            a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X,
            a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W);

        /// <summary>Góc Euler theo thứ tự Z-Y-X (yaw quanh Z, pitch quanh Y, roll quanh X): q = qZ · qY · qX.</summary>
        public static Quat FromEulerZYX(double yaw, double pitch, double roll)
            => FromAxisAngle(new Vector3D(0, 0, 1), yaw)
             * FromAxisAngle(new Vector3D(0, 1, 0), pitch)
             * FromAxisAngle(new Vector3D(1, 0, 0), roll);

        /// <summary>Quaternion của WPF nhận tham số theo thứ tự (x, y, z, w).</summary>
        public Quaternion ToWpf() => new(X, Y, Z, W);

        public double AngleDeg => 2 * Math.Acos(Math.Clamp(W, -1, 1)) * 180 / Math.PI;
    }
}
