// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : Shapes/DebugGeometry.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// WPF 3D không có đối tượng "đường thẳng"; để vẽ pháp tuyến và khung dây ta dựng các lăng trụ vuông rất mảnh.
    /// Mọi đoạn gom vào MỘT mesh để WPF vẽ một lần (nhanh hơn nhiều so với hàng nghìn GeometryModel3D).
    /// </summary>
    public static class DebugGeometry
    {
        public static MeshGeometry3D Segments(IEnumerable<(Point3D a, Point3D b)> segments, double thickness)
        {
            var m = new MeshGeometry3D();
            foreach (var (a, b) in segments)
            {
                Vector3D d = b - a;
                if (d.Length < 1e-9) continue;
                d.Normalize();
                Vector3D helper = Math.Abs(d.Z) < 0.9 ? new Vector3D(0, 0, 1) : new Vector3D(1, 0, 0);
                Vector3D u = Vector3D.CrossProduct(d, helper); u.Normalize(); u *= thickness / 2;
                Vector3D v = Vector3D.CrossProduct(d, u); v.Normalize(); v *= thickness / 2;
                int i0 = m.Positions.Count;
                foreach (var p in new[] { a, b })
                {
                    m.Positions.Add(p + u + v); m.Positions.Add(p - u + v);
                    m.Positions.Add(p - u - v); m.Positions.Add(p + u - v);
                }
                for (int k = 0; k < 4; k++)
                {
                    int k1 = (k + 1) % 4;
                    // mặt bên k: đáy (k, k1) – đỉnh (k1 + 4, k + 4)
                    m.TriangleIndices.Add(i0 + k); m.TriangleIndices.Add(i0 + k1); m.TriangleIndices.Add(i0 + k1 + 4);
                    m.TriangleIndices.Add(i0 + k); m.TriangleIndices.Add(i0 + k1 + 4); m.TriangleIndices.Add(i0 + k + 4);
                }
            }
            m.Freeze();
            return m;
        }

        /// <summary>Pháp tuyến tại mỗi đỉnh: đoạn từ P[i] dài len theo N[i].</summary>
        public static MeshGeometry3D Normals(MeshGeometry3D mesh, double len, double thickness)
        {
            var list = new List<(Point3D, Point3D)>();
            for (int i = 0; i < Math.Min(mesh.Positions.Count, mesh.Normals.Count); i++)
                list.Add((mesh.Positions[i], mesh.Positions[i] + mesh.Normals[i] * len));
            return Segments(list, thickness);
        }

        /// <summary>Khung dây (wireframe). Trả về null nếu số cạnh vượt maxEdges.</summary>
        public static MeshGeometry3D? Wireframe(MeshGeometry3D mesh, double thickness, int maxEdges = 6000)
        {
            var edges = MeshBuilder.UniqueEdges(mesh);
            if (edges.Count > maxEdges) return null;
            var list = new List<(Point3D, Point3D)>(edges.Count);
            foreach (var (a, b) in edges) list.Add((mesh.Positions[a], mesh.Positions[b]));
            return Segments(list, thickness);
        }
    }
}
