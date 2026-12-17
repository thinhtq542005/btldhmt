// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 1: Mặt cắt dầm chữ nhật liền sàn, có nét cắt lìa (break line)
//  Tệp       : BreakLine.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Collections.Generic;

namespace OnTap2D_Bai1_DamSan
{
    /// <summary>
    /// Nét cắt lìa (break line): đoạn thẳng A–B có một "tia chớp" ở giữa, báo rằng cấu kiện còn kéo dài
    /// nhưng bản vẽ không thể hiện tiếp (mô hình thuần, KHÔNG phụ thuộc WPF).
    ///
    ///   u = (B − A)/|B − A|            vector chỉ phương
    ///   n = (−u_y; u_x)                pháp tuyến trái của u
    ///   M = (A + B)/2                  trung điểm
    ///   Sáu điểm:  A − e·u,  M − w·u,  M − (w/2)·u + z·n,  M + (w/2)·u − z·n,  M + w·u,  B + e·u
    ///   với e: đoạn vươn ra ngoài hai đầu; z: biên độ tia chớp; w = z/2: nửa bề rộng tia chớp.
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
