// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : Shapes/Shape3D.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Lớp cơ sở trừu tượng của mọi khối tham số (làm quen kế thừa, chuẩn bị cho StructuralElement ở Buổi 12).
    /// Lớp con chỉ cần cài đặt <see cref="Build"/>; phần còn lại (đóng băng mesh, thống kê) dùng chung.
    /// </summary>
    public abstract class Shape3D
    {
        /// <summary>Tên hiển thị.</summary>
        public abstract string Name { get; }

        /// <summary>true: cạnh mềm (đỉnh dùng chung, pháp tuyến trung bình); false: cạnh cứng (đỉnh tách, pháp tuyến mặt).</summary>
        public bool Smooth { get; set; } = true;

        /// <summary>Số phân đoạn theo chu vi (trụ, nón, cầu). Lớp nào không dùng thì bỏ qua.</summary>
        public int Segments { get; set; } = 24;

        /// <summary>Lớp con ghi đỉnh, tam giác vào builder.</summary>
        protected abstract void Build(MeshBuilder b);

        /// <summary>Phương thức mẫu (template method): gọi Build rồi đóng băng mesh.</summary>
        public MeshGeometry3D CreateMesh()
        {
            var b = new MeshBuilder();
            Build(b);
            b.Mesh.Freeze();
            return b.Mesh;
        }

        public virtual string Describe(MeshGeometry3D m) =>
            $"{Name}: {m.Positions.Count} đỉnh, {m.TriangleIndices.Count / 3} tam giác, " +
            (Smooth ? "cạnh mềm (smooth)" : "cạnh cứng (hard)");

        protected static double Rad(double deg) => deg * Math.PI / 180;
    }
}
