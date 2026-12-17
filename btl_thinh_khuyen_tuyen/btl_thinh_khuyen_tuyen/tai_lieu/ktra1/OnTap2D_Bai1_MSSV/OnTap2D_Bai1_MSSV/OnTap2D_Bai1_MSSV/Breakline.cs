// ============================================================================
//  [BÀI HỌC – LỚP TĨNH (STATIC CLASS) & TOÁN VECTOR 2D]
//  - Tại sao dùng "public static class BreakLine"?
//    Vì nét cắt lìa chỉ là một CÔNG THỨC TOÁN thuần túy (đưa vào 2 điểm A, B → trả ra 6 điểm),
//    không cần lưu trạng thái riêng nào. Dùng static class cho phép gọi trực tiếp:
//        BreakLine.Points(a, b, e, z)
//    mà KHÔNG cần tạo đối tượng bằng "new BreakLine()".
//  - Vì dùng vector chỉ phương u và pháp tuyến n, hàm này chạy đúng cho MỌI hướng đoạn thẳng
//    (đứng như đầu sàn Bài 1, ngang như cổ cột Bài 2, hay xiên bất kỳ!).
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnTap2D_Bai1_MSSV
{
    /// <summary>
    /// Nét cắt lìa (break line): đoạn thẳng A–B có một "tia chớp" ở giữa, báo rằng cấu kiện còn kéo dài
    /// nhưng bản vẽ không thể hiện tiếp (mô hình thuần, KHÔNG phụ thuộc WPF).
    ///
    /// [CÔNG THỨC VECTOR 2D]:
    ///   u = (B − A) / |B − A|          : vector đơn vị chỉ phương từ A tới B (độ dài = 1)
    ///   n = (−u_y ; u_x)               : vector pháp tuyến TRÁI (quay u góc +90° ngược chiều KĐH)
    ///   M = (A + B) / 2                : trung điểm đoạn AB (tính qua P2.Lerp(a, b, 0.5))
    ///   w = z / 2                      : nửa bề rộng tia chớp theo phương u
    ///   6 đỉnh đường gấp khúc:
    ///     (1) A − e·u                  : vươn lùi ra ngoài đầu A một đoạn e (overshoot)
    ///     (2) M − w·u                  : chân trái tia chớp
    ///     (3) M − (w/2)·u + z·n        : đỉnh nhô lên phía pháp tuyến +n (biên độ z)
    ///     (4) M + (w/2)·u − z·n        : đỉnh lõm xuống phía pháp tuyến −n (biên độ z)
    ///     (5) M + w·u                  : chân phải tia chớp
    ///     (6) B + e·u                  : vươn vượt ra ngoài đầu B một đoạn e (overshoot)
    /// </summary>
    public static class BreakLine
    {
        public static List<P2> Points(P2 a, P2 b, double overshoot, double zig)
        {
            double len = (b - a).Length;                         // Độ dài đoạn AB = sqrt(dx² + dy²)
            P2 u = len == 0 ? new P2(0, 1) : (1 / len) * (b - a); // Chuẩn hóa thành vector đơn vị
            P2 n = new(-u.Y, u.X);                               // Pháp tuyến vuông góc với u
            P2 m = P2.Lerp(a, b, 0.5);                           // Trung điểm M = 0.5*A + 0.5*B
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
