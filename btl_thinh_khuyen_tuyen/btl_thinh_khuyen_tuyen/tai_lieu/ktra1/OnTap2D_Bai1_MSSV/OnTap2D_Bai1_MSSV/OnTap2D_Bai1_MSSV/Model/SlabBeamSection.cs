// ============================================================================
//  [BÀI HỌC TỔNG QUAN – LỚP MÔ HÌNH (MODEL) TRONG KIẾN TRÚC OOP]
//  1. THƯ VIỆN SỬ DỤNG (using):
//     - System                    : Chứa kiểu dữ liệu cơ bản, Math (tính toán), double.PositiveInfinity...
//     - System.Collections.Generic: Chứa List<T>, HashSet<T> (danh sách động, tập hợp không trùng lặp).
//     - System.Linq               : Chứa Enumerable.Range, Where, OrderBy, Take, ToHashSet (xử lý danh sách ngắn gọn).
//     * QUAN TRỌNG: Lớp Model KHÔNG được "using System.Windows;" (không dính tới WPF/giao diện).
//       Lý do OOP (Tách biệt trách nhiệm - Separation of Concerns):
//       Model chỉ chứa SỐ LIỆU + CÔNG THỨC TOÁN/KẾT CẤU. Nhờ vậy, sau này muốn chuyển sang Web,
//       WinForms hay AutoCAD/Revit API thì bê nguyên file Model sang dùng lại mà không phải viết lại toán!
//
//  2. CÁC KHÁI NIỆM OOP TRONG FILE NÀY:
//     - namespace OnTap2D_Bai1_MSSV.Model : "Ngăn tủ" gom các lớp mô hình vào chung một chỗ.
//     - public sealed class               : public = nơi khác gọi được; sealed = khóa không cho lớp khác kế thừa.
//     - { get; init; } = 200;             : Property kiểu "chỉ gán lúc khởi tạo" (init-only) kèm giá trị mặc định.
//                                           Giúp đối tượng bất biến (immutable) sau khi tạo → tránh bị sửa nhầm lúc vẽ.
//     - Expression-bodied (=>)            : Cách viết gọn cho hàm/thuộc tính chỉ có 1 biểu thức tính toán.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;   // [GHI CHÚ] Dòng này dư (không dùng trong file này), có thể bỏ cho sạch.
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnTap2D_Bai1_MSSV.Model
{
    /// <summary>
    /// Mặt cắt ngang dầm BTCT chữ nhật b × h đổ liền sàn dày h_f (mô hình thuần, KHÔNG phụ thuộc WPF).
    /// Gốc tọa độ tại góc dưới-trái của sườn dầm, đơn vị mm, trục y hướng lên. h tính cả chiều dày sàn.
    /// Sàn được thể hiện một đoạn dài e về mỗi phía rồi cắt lìa.
    ///
    /// [BẢNG CÔNG THỨC CỐT LÕI BÀI 1]:
    ///   a  = c + Ø_đai + Ø/2                       (khoảng cách từ mép bê tông → TÂM thanh thép dọc)
    ///   xᵢ = a + i·(b − 2a)/(n − 1), i = 0…n−1     (n thanh chia đều trong lòng dầm rộng b − 2a)
    ///   s₀ = (b − 2a)/(n − 1) − Ø                  (khoảng hở thông thủy giữa 2 mép thanh kề nhau)
    ///   A_bt = b·(h − h_f) + (b + 2e)·h_f          (diện tích phần sườn + phần cánh sàn thể hiện)
    /// </summary>
    public sealed class SlabBeamSection
    {
        // --- 1. THUỘC TÍNH ĐẦU VÀO (DATA / PROPERTIES) ---
        // Đóng gói (Encapsulation): gom mọi thông số hình học & cốt thép của dầm vào 1 đối tượng duy nhất.
        public double B { get; init; } = 200;            // bề rộng sườn dầm b (mm)
        public double H { get; init; } = 400;            // chiều cao dầm h (kể cả chiều dày sàn)
        public double Hf { get; init; } = 100;           // chiều dày bản sàn h_f
        public double SlabExt { get; init; } = 250;      // đoạn sàn thể hiện mỗi bên e
        public double Cover { get; init; } = 25;         // lớp bê tông bảo vệ c (tính tới mép ngoài cốt đai)
        public double StirrupDia { get; init; } = 6;     // đường kính cốt đai Ø_đ
        public double StirrupSpacing { get; init; } = 200; // bước cốt đai (mm)
        public int TopCount { get; init; } = 2;          // số thanh thép trên [1]
        public double TopDia { get; init; } = 16;        // đường kính thép trên
        public int BottomCount { get; init; } = 2;       // số thanh thép dưới chạy suốt [2] (luôn đặt ở 2 góc)
        public double BottomDia { get; init; } = 18;     // đường kính thép dưới
        public int ExtraCount { get; init; } = 1;        // số thanh thép dưới gia cường [3] (đặt ở giữa)

        /// <summary>Số hiệu thanh thép ghi trong ngoặc vuông [1], [2], [3], [4] trên bản vẽ.</summary>
        public int MarkTop { get; init; } = 1;
        public int MarkBottom { get; init; } = 2;
        public int MarkExtra { get; init; } = 3;
        public int MarkStirrup { get; init; } = 4;

        // Yêu cầu khoảng hở thông thủy tối thiểu tham khảo TCVN 5574:2018 (mm)
        public double MinClearBottom { get; init; } = 25;
        public double MinClearTop { get; init; } = 30;

        // --- 2. CÁC PHƯƠNG THỨC HÌNH HỌC (TRẢ VỀ TỌA ĐỘ THỰC BẰNG mm) ---

        /// <summary>
        /// Đường bao bê tông chữ T gồm 8 đỉnh, liệt kê NGƯỢC CHIỀU KIM ĐỒNG HỒ (CCW) để tô Hatch.
        /// Gốc (0, 0) là góc dưới-trái sườn dầm; cao độ đáy sàn là y = H - Hf.
        /// </summary>
        public P2[] Outline()
        {
            double e = SlabExt;
            return new P2[]
            {
                new(0, 0), new P2(B, 0), new P2(B, H - Hf), new P2(B + e, H - Hf),
                new P2(B + e, H), new P2(-e, H), new P2(-e, H - Hf), new P2(0, H - Hf)
            };
        }

        /// <summary>
        /// Các cạnh THẤY (vẽ nét đậm): gồm 2 đường gấp khúc rời nhau:
        ///   - Đường 1 (6 điểm): đáy sàn trái → sườn trái → đáy dầm → sườn phải → đáy sàn phải.
        ///   - Đường 2 (2 điểm): mặt trên sàn từ -e đến B + e.
        /// Lý do tách riêng Outline() và VisibleEdges(): 2 cạnh đứng tại x = -e và x = B + e là chỗ
        /// CẮT LÌA (không phải mép thật của sàn) nên chỉ tô hatch ở Outline, không vẽ nét đậm!
        /// </summary>
        public List<P2[]> VisibleEdges()
        {
            double e = SlabExt, ys = H - Hf;
            return new List<P2[]>
            {
                // Nét thấy 1: chữ U ngược + 2 đáy cánh sàn
                new P2[] { new(-e, ys), new(0, ys), new(0, 0), new(B, 0), new(B, ys), new(B + e, ys) },
                // Nét thấy 2: mặt trên sàn
                new P2[] { new(-e, H), new(B + e, H) }
            };
        }

        /// <summary>
        /// Hai đoạn bị cắt lìa ở đầu sàn trái (x = -e) và phải (x = B + e), đi từ đáy sàn (ys) lên mặt sàn (H).
        /// Kiểu trả về (P2 A, P2 B)[] là mảng Tuple — cách nhóm nhanh cặp điểm đầu/cuối mà không cần tạo class mới.
        /// </summary>
        public (P2 A, P2 B)[] CutEdges()
        {
            double e = SlabExt, ys = H - Hf;
            return new[] { (new P2(-e, ys), new P2(-e, H)), (new P2(B + e, ys), new P2(B + e, H)) };
        }

        /// <summary>
        /// Đường TÂM cốt đai: lùi vào so với mép bê tông một khoảng o = c + Ø_đ/2 theo cả 4 phía.
        /// </summary>
        public (double X0, double Y0, double X1, double Y1) StirrupCenterline()
        {
            double o = Cover + StirrupDia / 2;
            return (o, o, B - o, H - o);
        }

        /// <summary>Công thức khoảng cách từ mép bê tông tới TÂM thanh thép dọc: a = c + Ø_đai + Ø/2.</summary>
        public double EdgeToCenter(double barDia) => Cover + StirrupDia + barDia / 2;

        /// <summary>Thuộc tính tính toán (Computed Property): tổng số thanh hàng dưới = chạy suốt + gia cường.</summary>
        public int BottomTotal => BottomCount + ExtraCount;

        /// <summary>
        /// Tính danh sách tọa độ TÂM các thanh thép dọc của 1 hàng (top = true: hàng trên; false: hàng dưới).
        /// Công thức chia đều n thanh trên đoạn [a ; B - a]:
        ///   - Khoảng cách tim-tim (step) = (B - 2a) / (n - 1)
        ///   - Hoành độ thanh thứ i: x_i = a + i * step
        ///   - Tung độ y: hàng trên là H - a, hàng dưới là a.
        /// </summary>
        public List<P2> BarCenters(bool top)
        {
            // Toán tử 3 ngôi (condition ? A : B): gọn hơn viết if/else nhiều dòng
            int n = top ? TopCount : BottomTotal;
            double d = top ? TopDia : BottomDia;
            double a = EdgeToCenter(d);
            double y = top ? H - a : a;
            var list = new List<P2>();
            if (n <= 0) return list;
            if (n == 1) { list.Add(new P2(B / 2, y)); return list; } // Nếu chỉ có 1 thanh → đặt chính giữa dầm
            double step = (B - 2 * a) / (n - 1);
            for (int i = 0; i < n; i++) list.Add(new P2(a + i * step, y));
            return list;
        }

        /// <summary>
        /// Dùng LINQ xác định chỉ số (index) các thanh GIA CƯỜNG trong hàng dưới:
        /// - Enumerable.Range(0, n) : tạo dãy chỉ số 0, 1, ..., n-1.
        /// - Where(i => i != 0 && i != n - 1): loại 2 thanh ngoài cùng (vì 2 thanh góc luôn là thanh chạy suốt).
        /// - OrderBy(i => Math.Abs(i - mid)) : ưu tiên lấy các thanh gần trục giữa dầm nhất.
        /// - Take(ExtraCount)                : lấy đúng số lượng thanh gia cường.
        /// - ToHashSet()                     : đổi sang tập hợp để kiểm tra tồn tại rất nhanh.
        /// </summary>
        public HashSet<int> ExtraIndices()
        {
            int n = BottomTotal;
            double mid = (n - 1) / 2.0;
            return Enumerable.Range(0, n)
                             .Where(i => i != 0 && i != n - 1)
                             .OrderBy(i => Math.Abs(i - mid)).ThenBy(i => i)
                             .Take(Math.Max(0, ExtraCount))
                             .ToHashSet();
        }

        /// <summary>
        /// Khoảng hở thông thủy s₀ giữa 2 mép thanh liền kề = (khoảng cách tim-tim) − (đường kính Ø).
        /// Nếu hàng có ít hơn 2 thanh thì không có khoảng hở giữa 2 thanh → trả về +∞ (PositiveInfinity).
        /// </summary>
        public double ClearSpacing(bool top)
        {
            int n = top ? TopCount : BottomTotal;
            double d = top ? TopDia : BottomDia;
            if (n < 2) return double.PositiveInfinity;
            return (B - 2 * EdgeToCenter(d)) / (n - 1) - d;
        }

        /// <summary>Diện tích bê tông phần thể hiện trên bản vẽ (mm²): sườn b·(h−hf) + cánh (b+2e)·hf.</summary>
        public double ConcreteArea => B * (H - Hf) + (B + 2 * SlabExt) * Hf;

        /// <summary>
        /// Kiểm tra điều kiện hình học và cấu tạo cốt thép.
        /// Trả về List&lt;string&gt; chứa các câu cảnh báo; nếu danh sách rỗng (Count == 0) nghĩa là ĐẠT.
        /// </summary>
        public List<string> Validate()
        {
            var msg = new List<string>();
            if (B <= 0 || H <= 0) msg.Add("Kích thước b, h phải dương.");
            if (Hf <= 0 || Hf >= H) msg.Add("Chiều dày sàn phải thỏa 0 < h_f < h.");
            if (SlabExt <= 0) msg.Add("Đoạn sàn thể hiện e phải dương.");
            if (Cover < 0 || StirrupDia <= 0) msg.Add("Lớp bảo vệ và Ø đai không hợp lệ.");
            if (TopCount < 0 || BottomCount < 0 || ExtraCount < 0) msg.Add("Số thanh thép không được âm.");
            if (ExtraCount > 0 && BottomCount < 2) msg.Add("Có thép gia cường thì phải có ít nhất 2 thanh chạy suốt ở hai góc.");

            // Gọi hàm cục bộ (Local Function) Check(...) bên dưới cho 2 hàng thép để tránh lặp code
            Check(top: false, MinClearBottom, "dưới");
            Check(top: true, MinClearTop, "trên");
            return msg;

            // Local Function: hàm con nằm gọn bên trong Validate(), dùng chung biến msg của hàm cha
            void Check(bool top, double minClear, string name)
            {
                int n = top ? TopCount : BottomTotal;
                double d = top ? TopDia : BottomDia;
                if (n < 1) return;
                if (B - 2 * EdgeToCenter(d) < 0)
                {
                    msg.Add($"Hàng {name}: thanh Ø{d:0} không đặt vừa bề rộng b = {B:0}.");
                    return;
                }
                // Yêu cầu cấu tạo: s₀ ≥ max(Ø; 25 mm) với hàng dưới và ≥ max(Ø; 30 mm) với hàng trên
                double need = Math.Max(d, minClear);
                double s0 = ClearSpacing(top);
                if (s0 < need)
                    msg.Add($"Hàng {name}: khoảng hở s₀ = {s0:0.#} mm < {need:0} mm → giảm số thanh hoặc tăng b.");
            }
        }
    }
}
