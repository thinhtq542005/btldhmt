// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC – TÁI SỬ DỤNG CODE (CODE REUSE)]
//  Lớp tĩnh BreakLine giống hệt Bài 1!
//  Vì thuật toán dùng vector chỉ phương u và pháp tuyến n, ở Bài 1 nó vẽ nét cắt lìa
//  THẲNG ĐỨNG cho hai đầu sàn, còn sang Bài 2 nó tự động vẽ nét cắt lìa NẰM NGANG cho đỉnh cổ cột
//  mà KHÔNG cần sửa một dòng code nào!
// ============================================================================

using System.Collections.Generic;

namespace ontap_bai2
{
    /// <summary>
    /// Nét cắt lìa (break line): sinh 6 đỉnh tạo nét thẳng có "tia chớp" ở giữa đoạn AB bất kỳ.
    ///   u = (B − A) / |B − A|,  n = (−u_y ; u_x),  M = (A + B)/2,  w = zig / 2.
    /// </summary>
    public static class BreakLine
    {
        public static List<P2> Points(P2 a, P2 b, double overshoot, double zig)
        {
            double len = (b - a).Length;
            P2 u = len == 0 ? new P2(0, 1) : (1 / len) * (b - a);
            P2 n = new(-u.Y, u.X);
            P2 m = P2.Lerp(a, b, 0.5);
            double w = zig / 2;
            return new List<P2>
            {
                a - overshoot * u,
                m - w * u,
                m - (w / 2) * u + zig * n,
                m + (w / 2) * u - zig * n,
                m + w * u,
                b + overshoot * u
            };
        }
    }
}
