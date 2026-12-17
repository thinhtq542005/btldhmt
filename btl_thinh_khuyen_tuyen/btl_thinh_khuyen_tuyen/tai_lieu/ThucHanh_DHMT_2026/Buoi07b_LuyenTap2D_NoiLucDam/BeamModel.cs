// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 07b (Buổi 7) – Luyện tập 2D: biểu đồ nội lực dầm đơn giản
//  Tệp       : BeamModel.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================
//  BƯỚC 1 – Mô hình tính toán (không phụ thuộc WPF).
// ============================================================================

using System;
using System.Collections.Generic;

namespace Lab07b_NoiLucDam
{
    /// <summary>
    /// Dầm đơn giản nhịp L (m), gối cố định A tại x = 0, gối di động B tại x = L.
    /// Tải: phân bố đều q (kN/m) trên toàn nhịp và lực tập trung P (kN) tại x = a (m), chiều hướng xuống.
    ///
    ///   Phản lực:  R_A = qL/2 + P(L − a)/L ;   R_B = qL/2 + P·a/L
    ///   Lực cắt :  V(x) = R_A − q·x − P·[x > a]
    ///   Mômen   :  M(x) = R_A·x − q·x²/2 − P·(x − a)·[x > a]
    /// Quy ước dấu: V dương khi phần trái có xu hướng đi lên; M dương làm căng thớ dưới.
    /// </summary>
    public sealed class BeamModel
    {
        public double L { get; init; } = 6;     // m
        public double Q { get; init; } = 20;    // kN/m
        public double P { get; init; } = 50;    // kN
        public double A { get; init; } = 2;     // m

        // ---- Phản lực (Hình 1a của phiếu): tải q trên nhịp L ≡ lực qL đặt tại giữa nhịp
        //   ΣM_B = 0:  R_A·L − qL·(L/2) − P·(L − a) = 0   ⇒  R_A = qL/2 + P(L − a)/L
        //   ΣM_A = 0:  R_B·L − qL·(L/2) − P·a       = 0   ⇒  R_B = qL/2 + P·a/L
        //   Kiểm tra ΣY = 0:  R_A + R_B = qL + P
        public double RA => Q * L / 2 + P * (L - A) / L;
        public double RB => Q * L / 2 + P * A / L;

        // ---- Nội lực tại mặt cắt x (Hình 1b): giữ phần TRÁI gồm R_A, tải q trên đoạn dài x
        //      (hợp lực q·x đặt tại x/2) và lực P nếu mặt cắt đã vượt qua điểm đặt lực (x > a).
        //   ΣY = 0               ⇒  V(x) = R_A − q·x − P·[x > a]
        //   ΣM tại mặt cắt = 0   ⇒  M(x) = R_A·x − q·x·(x/2) − P·(x − a)·[x > a]
        //   [x > a] = 1 khi x > a, = 0 khi x ≤ a  → trong C#: (x > A ? P : 0)

        /// <summary>Lực cắt tại x. Tại đúng x = a lấy giá trị bên trái (V⁻); dùng VRight để lấy V⁺.</summary>
        public double V(double x) => RA - Q * x - (x > A ? P : 0);
        public double VRight(double x) => RA - Q * x - (x >= A ? P : 0);

        public double M(double x) => RA * x - Q * x * x / 2 - (x > A ? P * (x - A) : 0);

        /// <summary>
        /// Mômen lớn nhất: vì dM/dx = V nên M cực trị tại điểm V đổi dấu – xét điểm V = 0 trong từng đoạn
        /// và cả điểm đặt lực x = a (V có thể đổi dấu ngay tại bước nhảy khi P lớn).
        /// </summary>
        public (double X, double M) MaxMoment()
        {
            var candidates = new List<double> { 0, A, L };
            if (Q > 1e-12)
            {
                double x1 = RA / Q;            // đoạn 1: R_A − q·x = 0
                double x2 = (RA - P) / Q;      // đoạn 2: R_A − q·x − P = 0
                if (x1 > 0 && x1 < A) candidates.Add(x1);
                if (x2 > A && x2 < L) candidates.Add(x2);
            }
            double bestX = 0, best = 0;
            foreach (double x in candidates)
                if (Math.Abs(M(x)) > Math.Abs(best)) { best = M(x); bestX = x; }
            return (bestX, best);
        }

        /// <summary>Lực cắt lớn nhất theo trị tuyệt đối (tại gối hoặc tại hai bên điểm đặt lực).</summary>
        public double MaxAbsShear()
        {
            double m = 0;
            foreach (double v in new[] { V(0), V(A), VRight(A), V(L) }) m = Math.Max(m, Math.Abs(v));
            return m;
        }

        /// <summary>Trả về chuỗi rỗng nếu dữ liệu hợp lệ.</summary>
        public string Validate()
        {
            if (L <= 0) return "Nhịp L phải > 0.";
            if (Q < 0 || P < 0) return "Tải q, P không âm (chiều hướng xuống).";
            if (A <= 0 || A >= L) return "Vị trí lực a phải nằm trong khoảng (0; L) – lực đặt tại gối truyền thẳng vào gối.";
            if (Q == 0 && P == 0) return "Chưa có tải trọng.";
            return "";
        }
    }
}
