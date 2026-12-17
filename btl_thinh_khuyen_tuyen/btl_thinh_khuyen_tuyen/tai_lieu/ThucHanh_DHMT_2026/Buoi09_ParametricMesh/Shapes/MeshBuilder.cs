// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : Shapes/MeshBuilder.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Công cụ ghi dần một MeshGeometry3D. Mỗi đỉnh gồm 3 thuộc tính đi cùng chỉ số:
    /// Positions[i] (vị trí), Normals[i] (pháp tuyến), TextureCoordinates[i] (tọa độ UV).
    /// TriangleIndices: cứ 3 số là một tam giác; thứ tự đỉnh NGƯỢC chiều kim đồng hồ khi nhìn từ phía mặt trước (CCW).
    /// </summary>
    public sealed class MeshBuilder
    {
        public MeshGeometry3D Mesh { get; } = new();

        public int VertexCount => Mesh.Positions.Count;
        public int TriangleCount => Mesh.TriangleIndices.Count / 3;

        /// <summary>Thêm một đỉnh, trả về chỉ số của nó.</summary>
        public int Vertex(Point3D p, Vector3D n, Point uv)
        {
            Mesh.Positions.Add(p);
            if (n.Length > 1e-12) n.Normalize();
            Mesh.Normals.Add(n);
            Mesh.TextureCoordinates.Add(uv);
            return Mesh.Positions.Count - 1;
        }

        public void Triangle(int a, int b, int c)
        {
            Mesh.TriangleIndices.Add(a);
            Mesh.TriangleIndices.Add(b);
            Mesh.TriangleIndices.Add(c);
        }

        /// <summary>Tứ giác a-b-c-d (CCW) = 2 tam giác (a, b, c) và (a, c, d).</summary>
        public void Quad(int a, int b, int c, int d)
        {
            Triangle(a, b, c);
            Triangle(a, c, d);
        }

        /// <summary>
        /// Tứ giác phẳng có 4 đỉnh RIÊNG, cùng pháp tuyến của mặt (cạnh cứng – hard edge).
        /// Pháp tuyến tính bằng tích có hướng (b − a) × (d − a).
        /// </summary>
        public void FlatQuad(Point3D a, Point3D b, Point3D c, Point3D d,
                             Point uva, Point uvb, Point uvc, Point uvd)
        {
            Vector3D n = Vector3D.CrossProduct(b - a, d - a);
            int ia = Vertex(a, n, uva), ib = Vertex(b, n, uvb), ic = Vertex(c, n, uvc), id = Vertex(d, n, uvd);
            Quad(ia, ib, ic, id);
        }

        /// <summary>Tam giác phẳng có 3 đỉnh riêng và pháp tuyến mặt.</summary>
        public void FlatTriangle(Point3D a, Point3D b, Point3D c, Point uva, Point uvb, Point uvc)
        {
            Vector3D n = Vector3D.CrossProduct(b - a, c - a);
            Triangle(Vertex(a, n, uva), Vertex(b, n, uvb), Vertex(c, n, uvc));
        }

        /// <summary>Pháp tuyến mặt của tam giác thứ t: (B − A) × (C − A), chưa chuẩn hóa (độ dài = 2 × diện tích).</summary>
        public static Vector3D FaceNormal(MeshGeometry3D m, int t)
        {
            Point3D a = m.Positions[m.TriangleIndices[3 * t]];
            Point3D b = m.Positions[m.TriangleIndices[3 * t + 1]];
            Point3D c = m.Positions[m.TriangleIndices[3 * t + 2]];
            return Vector3D.CrossProduct(b - a, c - a);
        }

        /// <summary>
        /// Kiểm tra chiều cuốn: so pháp tuyến mặt (từ thứ tự đỉnh) với pháp tuyến lưu ở 3 đỉnh.
        /// Trả về số tam giác "ngược" (tích vô hướng âm) – thường là lỗi winding.
        /// </summary>
        public static int CountWindingMismatch(MeshGeometry3D m)
        {
            if (m.Normals.Count != m.Positions.Count) return -1;
            int bad = 0;
            for (int t = 0; t < m.TriangleIndices.Count / 3; t++)
            {
                Vector3D fn = FaceNormal(m, t);
                Vector3D vn = m.Normals[m.TriangleIndices[3 * t]] + m.Normals[m.TriangleIndices[3 * t + 1]]
                            + m.Normals[m.TriangleIndices[3 * t + 2]];
                if (Vector3D.DotProduct(fn, vn) < 0) bad++;
            }
            return bad;
        }

        /// <summary>
        /// Pháp tuyến đỉnh = trung bình pháp tuyến các mặt kề (có trọng số diện tích vì không chuẩn hóa fn).
        /// Dùng cho lưới có đỉnh dùng chung (cạnh mềm – smooth).
        /// </summary>
        public static void ComputeSmoothNormals(MeshGeometry3D m)
        {
            var acc = new Vector3D[m.Positions.Count];
            for (int t = 0; t < m.TriangleIndices.Count / 3; t++)
            {
                Vector3D fn = FaceNormal(m, t);
                for (int k = 0; k < 3; k++) acc[m.TriangleIndices[3 * t + k]] += fn;
            }
            m.Normals.Clear();
            foreach (var v in acc)
            {
                var n = v;
                if (n.Length > 1e-12) n.Normalize();
                m.Normals.Add(n);
            }
        }

        /// <summary>Danh sách cạnh không lặp (mỗi cạnh dùng chung bởi 2 tam giác chỉ lấy 1 lần) – để vẽ khung dây.</summary>
        public static List<(int, int)> UniqueEdges(MeshGeometry3D m)
        {
            var set = new HashSet<(int, int)>();
            var list = new List<(int, int)>();
            for (int t = 0; t < m.TriangleIndices.Count / 3; t++)
                for (int k = 0; k < 3; k++)
                {
                    int a = m.TriangleIndices[3 * t + k], b = m.TriangleIndices[3 * t + (k + 1) % 3];
                    var e = a < b ? (a, b) : (b, a);
                    if (set.Add(e)) list.Add(e);
                }
            return list;
        }
    }
}
