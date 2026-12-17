// Bài mẫu: vẽ hình lập phương 3D có màu và texture PNG – Đồ họa máy tính (HUCE)
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
//
// Tệp này là nội dung chính của bài: dựng lưới tam giác (MeshGeometry3D) của một hình lập phương
// qua 6 bước, đúng thứ tự trong file hướng dẫn.
using System.Windows;
using System.Windows.Media.Media3D;

namespace BaiMau_LapPhuong3D;

public static class CubeBuilder
{
    // ------------------------------------------------------------------------------------------
    // BƯỚC 1 – ĐIỂM ĐẶT (origin của khối): tâm MẶT ĐÁY của hình lập phương.
    //   Mọi đỉnh được tính TƯƠNG ĐỐI so với điểm đặt, nên muốn dời khối chỉ cần đổi điểm đặt.
    //   Chọn tâm mặt đáy vì cột, móng trong kết cấu cũng đặt theo tim và cao độ đáy.
    // ------------------------------------------------------------------------------------------

    /// <summary>
    /// BƯỚC 2 – TỌA ĐỘ 8 GÓC. Cạnh a (m), điểm đặt O' = origin. Đặt h = a/2:
    ///   góc 0..3 ở mặt đáy (z = 0), góc 4..7 ở mặt trên (z = a), cùng thứ tự ngược chiều kim đồng hồ
    ///   khi nhìn từ trên xuống: 0 (−h; −h), 1 (+h; −h), 2 (+h; +h), 3 (−h; +h).
    /// </summary>
    public static Point3D[] Corners(Point3D origin, double a)
    {
        double h = a / 2;
        var local = new Point3D[]
        {
            new(-h, -h, 0), new(h, -h, 0), new(h, h, 0), new(-h, h, 0),   // 0, 1, 2, 3 – mặt đáy
            new(-h, -h, a), new(h, -h, a), new(h, h, a), new(-h, h, a)    // 4, 5, 6, 7 – mặt trên
        };
        // Tọa độ thế giới = điểm đặt + tọa độ cục bộ
        return local.Select(p => new Point3D(origin.X + p.X, origin.Y + p.Y, origin.Z + p.Z)).ToArray();
    }

    /// <summary>Tên 6 mặt, dùng khi in bảng dữ liệu.</summary>
    public static readonly string[] FaceNames = { "trước (−Y)", "phải (+X)", "sau (+Y)", "trái (−X)", "trên (+Z)", "đáy (−Z)" };

    /// <summary>
    /// Mỗi mặt gồm 4 góc theo thứ tự: dưới-trái, dưới-phải, trên-phải, trên-trái
    /// KHI NHÌN TỪ NGOÀI VÀO mặt đó → thứ tự ngược chiều kim đồng hồ.
    /// </summary>
    public static readonly int[][] FaceCorners =
    {
        new[] { 0, 1, 5, 4 },   // trước: nhìn từ phía −Y
        new[] { 1, 2, 6, 5 },   // phải:  nhìn từ phía +X
        new[] { 2, 3, 7, 6 },   // sau:   nhìn từ phía +Y
        new[] { 3, 0, 4, 7 },   // trái:  nhìn từ phía −X
        new[] { 4, 5, 6, 7 },   // trên:  nhìn từ trên xuống
        new[] { 1, 0, 3, 2 }    // đáy:   nhìn từ dưới lên
    };

    /// <summary>BƯỚC 5 – PHÁP TUYẾN của từng mặt: vector đơn vị vuông góc với mặt, hướng RA NGOÀI khối.</summary>
    public static readonly Vector3D[] FaceNormals =
    {
        new(0, -1, 0), new(1, 0, 0), new(0, 1, 0), new(-1, 0, 0), new(0, 0, 1), new(0, 0, -1)
    };

    /// <summary>
    /// BƯỚC 4 – TỌA ĐỘ TEXTURE (u; v) cho 4 góc của MỘT mặt, cùng thứ tự với FaceCorners.
    ///   u: 0 → 1 từ trái sang phải ảnh; v: 0 → 1 từ TRÊN xuống DƯỚI ảnh (gốc ảnh ở góc trên-trái).
    ///   Mỗi mặt nhận trọn một ảnh.
    /// </summary>
    public static readonly Point[] FaceUV = { new(0, 1), new(1, 1), new(1, 0), new(0, 0) };

    /// <summary>Dựng lưới hình lập phương cạnh a (m) đặt tại origin (m).</summary>
    public static MeshGeometry3D Build(Point3D origin, double a)
    {
        Point3D[] c = Corners(origin, a);
        var mesh = new MeshGeometry3D();

        for (int f = 0; f < 6; f++)
        {
            int start = mesh.Positions.Count;       // chỉ số đỉnh đầu tiên của mặt này: 0, 4, 8, …, 20

            for (int k = 0; k < 4; k++)
            {
                // BƯỚC 3a – VERTEX: mỗi mặt có 4 đỉnh RIÊNG (24 đỉnh cho 6 mặt), vì cùng một góc
                //           nhưng ở 3 mặt khác nhau thì có pháp tuyến và tọa độ texture khác nhau.
                mesh.Positions.Add(c[FaceCorners[f][k]]);
                mesh.TextureCoordinates.Add(FaceUV[k]);   // BƯỚC 4
                mesh.Normals.Add(FaceNormals[f]);         // BƯỚC 5
            }

            // BƯỚC 3b – TRIANGLE INDICES: chia tứ giác (0, 1, 2, 3) thành 2 tam giác (0, 1, 2) và (0, 2, 3),
            //           giữ nguyên chiều ngược kim đồng hồ để WPF coi là mặt trước.
            mesh.TriangleIndices.Add(start + 0); mesh.TriangleIndices.Add(start + 1); mesh.TriangleIndices.Add(start + 2);
            mesh.TriangleIndices.Add(start + 0); mesh.TriangleIndices.Add(start + 2); mesh.TriangleIndices.Add(start + 3);
        }

        mesh.Freeze();   // lưới không đổi nữa → WPF vẽ nhanh hơn
        return mesh;
    }

    // BƯỚC 6 – GÁN VẬT LIỆU: xem MaterialFactory.cs và MainWindow.Draw().
}
