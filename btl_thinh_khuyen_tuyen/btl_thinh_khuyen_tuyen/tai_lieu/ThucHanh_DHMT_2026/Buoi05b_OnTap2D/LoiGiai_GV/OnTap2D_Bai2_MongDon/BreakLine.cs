// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 2: Móng đơn – mặt cắt và mặt bằng bố trí cốt thép
//  Tệp       : BreakLine.cs (dùng lại nguyên từ Bài 1)
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Collections.Generic;

namespace OnTap2D_Bai2_MongDon
{
    /// <summary>
    /// Nét cắt lìa (break line) giữa hai điểm A, B – xem giải thích ở Bài 1.
    ///   Sáu điểm:  A − e·u,  M − w·u,  M − (w/2)·u + z·n,  M + (w/2)·u − z·n,  M + w·u,  B + e·u   (w = z/2)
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
