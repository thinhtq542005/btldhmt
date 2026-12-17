// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : WpfConvert.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace Lab04_Transform2D
{
    /// <summary>Chuyển các bước biến đổi sang đối tượng Transform của WPF để đối chiếu.</summary>
    public static class WpfConvert
    {
        /// <summary>Một bước → một Transform tương ứng của WPF.</summary>
        public static Transform ToWpf(TransformStep s) => s.Kind switch
        {
            StepKind.Translate => new TranslateTransform(s.A, s.B),
            StepKind.Scale => new ScaleTransform(s.A, s.B),
            StepKind.Rotate => new RotateTransform(s.A),
            StepKind.ReflectX => new ScaleTransform(1, -1),        // đối xứng = tỷ lệ với hệ số −1
            StepKind.ReflectY => new ScaleTransform(-1, 1),
            StepKind.ReflectOrigin => new ScaleTransform(-1, -1),
            StepKind.ReflectYEqX => new MatrixTransform(0, 1, 1, 0, 0, 0),
            // SkewTransform nhận GÓC: shx = tan(AngleX), shy = tan(AngleY)
            StepKind.Shear => new SkewTransform(Math.Atan(s.A) * 180 / Math.PI, Math.Atan(s.B) * 180 / Math.PI),
            _ => Transform.Identity
        };

        /// <summary>
        /// Chuỗi bước → TransformGroup. WPF áp dụng các Children THEO THỨ TỰ KHAI BÁO
        /// (phần tử đầu làm trước), tương ứng với M = Mₙ·…·M₁ của quy ước vector cột.
        /// </summary>
        public static TransformGroup ToGroup(IEnumerable<TransformStep> steps)
        {
            var g = new TransformGroup();
            foreach (var s in steps) g.Children.Add(ToWpf(s));
            return g;
        }

        /// <summary>System.Windows.Media.Matrix → Matrix3 (chuyển vị về quy ước vector cột).</summary>
        public static Matrix3 FromWpf(Matrix m) => Matrix3.FromWpfValues(m.M11, m.M12, m.M21, m.M22, m.OffsetX, m.OffsetY);

        /// <summary>Matrix3 → System.Windows.Media.Matrix.</summary>
        public static Matrix ToWpfMatrix(Matrix3 m)
        {
            var (m11, m12, m21, m22, ox, oy) = m.ToWpfValues();
            return new Matrix(m11, m12, m21, m22, ox, oy);
        }
    }
}
