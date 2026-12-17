// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : TransformStep.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Lab04_Transform2D
{
    /// <summary>Các loại phép biến đổi cơ bản dùng trong Lab 04.</summary>
    public enum StepKind
    {
        Translate,      // T(a, b)
        Scale,          // S(a, b)
        Rotate,         // R(a°)
        ReflectX,       // đối xứng qua Ox
        ReflectY,       // đối xứng qua Oy
        ReflectOrigin,  // đối xứng qua O
        ReflectYEqX,    // đối xứng qua y = x
        Shear           // trượt (a = shx, b = shy)
    }

    /// <summary>
    /// Một bước biến đổi trong chuỗi. Lớp KHÔNG phụ thuộc WPF:
    /// ToMatrix() cho ma trận 3 × 3 theo quy ước vector cột của bài giảng.
    /// (Chuyển sang đối tượng Transform của WPF: xem WpfConvert.cs.)
    /// </summary>
    public sealed record TransformStep(StepKind Kind, double A = 0, double B = 0)
    {
        public Matrix3 ToMatrix() => Kind switch
        {
            StepKind.Translate => Matrix3.Translation(A, B),
            StepKind.Scale => Matrix3.Scaling(A, B),
            StepKind.Rotate => Matrix3.Rotation(A),
            StepKind.ReflectX => Matrix3.ReflectionX(),
            StepKind.ReflectY => Matrix3.ReflectionY(),
            StepKind.ReflectOrigin => Matrix3.ReflectionOrigin(),
            StepKind.ReflectYEqX => Matrix3.ReflectionYEqualsX(),
            StepKind.Shear => Matrix3.Shear(A, B),
            _ => Matrix3.Identity
        };

        /// <summary>Số tham số cần nhập cho mỗi loại (0, 1 hoặc 2).</summary>
        public static int ParameterCount(StepKind k) => k switch
        {
            StepKind.Translate or StepKind.Scale or StepKind.Shear => 2,
            StepKind.Rotate => 1,
            _ => 0
        };

        public override string ToString()
        {
            string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
            return Kind switch
            {
                StepKind.Translate => $"T({F(A)}; {F(B)})",
                StepKind.Scale => $"S({F(A)}; {F(B)})",
                StepKind.Rotate => $"R({F(A)}°)",
                StepKind.ReflectX => "Đối xứng qua Ox",
                StepKind.ReflectY => "Đối xứng qua Oy",
                StepKind.ReflectOrigin => "Đối xứng qua O",
                StepKind.ReflectYEqX => "Đối xứng qua y = x",
                StepKind.Shear => $"Trượt(shx = {F(A)}; shy = {F(B)})",
                _ => Kind.ToString()
            };
        }

        /// <summary>
        /// Ma trận biến đổi kết hợp (composite transformation matrix) của chuỗi bước thực hiện theo thứ tự steps[0], steps[1], …:
        ///   M = Mₙ · … · M₂ · M₁  (bước làm sau nhân vào BÊN TRÁI).
        /// </summary>
        public static Matrix3 Compose(IEnumerable<TransformStep> steps)
        {
            Matrix3 m = Matrix3.Identity;
            foreach (var s in steps) m = s.ToMatrix() * m;
            return m;
        }
    }
}
