"""Hướng dẫn giải và chấm – ôn tập vẽ 2D (3 bài) – CHỈ DÀNH CHO GIẢNG VIÊN."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from docx_extra import *

header("HƯỚNG DẪN GIẢI VÀ CHẤM – BÀI TẬP ÔN TẬP VẼ 2D",
       "TÀI LIỆU CHỈ DÀNH CHO GIẢNG VIÊN – không phát cho sinh viên. Kèm ba project lời giải: dầm liền sàn, móng đơn, cọc khoan nhồi")

para("h1", "0. Cách dùng bộ tài liệu")
table([["Thành phần", "Đối tượng", "Nội dung"],
       ["DeBai_OnTap2D_3Bai.docx", "Sinh viên", "Đề bài, sơ đồ tham số, bảng tham số, hình kết quả mẫu, thang điểm"],
       ["HuongDan_GV_OnTap2D_3Bai.docx (tệp này)", "Giảng viên", "Lời giải từng bước, mã chính, đáp số theo số liệu cá nhân, lỗi thường gặp, biểu điểm"],
       ["LoiGiai_GV/OnTap2D_Bai1_DamSan", "Giảng viên", "Project lời giải Bài 1"],
       ["LoiGiai_GV/OnTap2D_Bai2_MongDon", "Giảng viên", "Project lời giải Bài 2"],
       ["LoiGiai_GV/OnTap2D_Bai3_CocKhoanNhoi", "Giảng viên", "Project lời giải Bài 3"]], [3700, 1300, 3900])
para("para", "Sinh viên bắt đầu từ **dự án mẫu trống của Lab 05** đã có trên máy (`DuanMau_Trong_Lab05_TH1_BanVe2D…`). Ba project lời giải dùng đúng "
             "các tệp khung của dự án mẫu đó (`P2.cs`, `DimensionSpec.cs`, `Painter.cs`, `DrawingView.cs`, `Hatch.cs`, `Scene.cs` chứa `DraftStyle`) – "
             "**không sửa một dòng nào**, chỉ đổi namespace – nên mọi đoạn mã trong tài liệu này chép được thẳng vào project của sinh viên.")
table([["Tệp trong mỗi project lời giải", "Nguồn", "Vai trò"],
       ["P2, DimensionSpec, Painter, DrawingView, Hatch, Scene (DraftStyle)", "dự án mẫu Lab 05", "khung vẽ, giữ nguyên"],
       ["Bài 1: BreakLine.cs, SlabBeamSection.cs", "viết mới", "mô hình thuần (không WPF)"],
       ["Bài 1: SlabBeamScene.cs", "viết mới", "bản vẽ (IDrawingScene)"],
       ["Bài 2: BreakLine.cs, Footing.cs / FootingScene.cs", "viết mới", "mô hình / bản vẽ hai hình chiếu"],
       ["Bài 3: BoredPile.cs / BoredPileScene.cs", "viết mới", "mô hình / bản vẽ"],
       ["MainWindow.xaml(.cs)", "viết lại từ khung mẫu", "ô nhập theo bảng tham số, nút vẽ, khung kiểm tra"]], [4300, 2000, 2600])
para("h2", "0.1. Tình trạng kiểm tra của lời giải")
bullets(["**Đã chạy thử**: toàn bộ lớp mô hình và lớp bản vẽ của ba bài (kể cả `Painter.cs`, `Hatch.cs` của khung) được dịch và chạy với một lớp "
         "giả lập WPF xuất ra SVG. Các hình “kết quả mẫu” và “sơ đồ tham số” trong đề bài là ảnh sinh ra từ chính mã lời giải. "
         "Mọi đáp số trong tài liệu này lấy từ kết quả chạy đó và đã đối chiếu với phép tính độc lập.",
         "**Chưa dịch trên Windows**: `MainWindow.xaml` và `MainWindow.xaml.cs` (phần giao diện) mới được kiểm tra cú pháp và đối chiếu tên ô nhập, "
         "vì môi trường soạn bài không có WPF. Cần mở từng project bằng Visual Studio 2022 và bấm F5 một lần trước khi dùng trên lớp.",
         "Mỗi project có ô chọn **“Hiện ký hiệu tham số thay cho con số”**: bật lên sẽ được đúng hình sơ đồ tham số của đề, tiện chiếu khi giảng."])
para("h2", "0.2. Ý đồ sư phạm của ba bài")
table([["Bài", "Điểm mới so với Lab 05", "Kiến thức đồ họa được ôn"],
       ["1", "Đường bao không lồi 8 đỉnh; cạnh thấy khác cạnh cắt; nét cắt lìa tổng quát", "vector chỉ phương u, pháp tuyến n, nội suy điểm; tách “tô” và “viền”"],
       ["2", "Hai hình chiếu trong một bản vẽ; rải đối tượng theo bước; nét đứt; trục định vị", "phép tịnh tiến hệ tọa độ; thứ tự lớp vẽ (cột che lưới thép); đổi DIP ↔ mm"],
       ["3", "Hình học tròn", "tọa độ cực → Đề-các; chia đều theo góc; xấp xỉ cung tròn bằng đường gấp khúc; dây cung"]],
      [600, 4200, 4100])
para("para", "Cả ba bài dùng chung một nguyên tắc đã học ở Lab 05: **hình học tính bằng mm** (đỉnh, tâm, bán kính, khoảng đặt kích thước) nên co giãn theo zoom; "
             "**nét, chữ, dấu chặn, độ dịch đường dẫn tính bằng DIP** nên giữ nguyên. Chỗ sinh viên hay vướng nhất là đường dẫn ghi chú (`Leader`) nhận "
             "độ dịch theo DIP: muốn chữ luôn nằm ngoài hình thì phải đổi khoảng cách mm sang DIP bằng `p.Scale` (DIP/mm).")

# ============================================================================ BÀI 1
para("h1", "1. Bài 1 – Dầm chữ nhật liền sàn, nét cắt lìa")
figure("b1_thamso.png", 14.5, "Sơ đồ tham số Bài 1 (bật ô “Hiện ký hiệu tham số” trong project lời giải).")
para("h2", "1.1. Trình tự giảng (khoảng 15 phút trước khi sinh viên làm)")
numbered(["Hỏi lớp: mặt cắt dầm ở Lab 05 có 4 đỉnh; thêm sàn thì đường bao có mấy đỉnh? Cho sinh viên tự đánh số 8 đỉnh ngược chiều kim đồng hồ từ gốc (0; 0).",
          "Chỉ ra vấn đề: nếu gọi `Polygon(outline, Hatch.Concrete, DraftStyle.Outline)` như Lab 05 thì hai cạnh đứng ở đầu sàn cũng bị vẽ nét đậm – "
          "sai, vì sàn còn kéo dài. Cách xử lý: **tô không viền**, rồi vẽ riêng cạnh thấy bằng `Polyline`.",
          "Dựng nét cắt lìa trên bảng bằng u, n, M (hình 2). Nhấn mạnh hàm nhận hai điểm bất kỳ nên dùng lại được cho cổ cột ở Bài 2 (đoạn nằm ngang).",
          "Thép dọc, cốt đai, kích thước: giống Lab 05, chỉ thêm thép gia cường và chuỗi kích thước bên trái."])
para("h2", "1.2. Tọa độ và đáp số với số liệu mẫu (b = 220, h = 400, hf = 100, e = 250)")
table([["Đại lượng", "Công thức", "Kết quả"],
       ["Cao độ đáy sàn", "y_s = h − hf", "300"],
       ["8 đỉnh đường bao", "(0; 0), (b; 0), (b; y_s), (b + e; y_s), (b + e; h), (−e; h), (−e; y_s), (0; y_s)",
        "(0; 0) (220; 0) (220; 300) (470; 300) (470; 400) (−250; 400) (−250; 300) (0; 300)"],
       ["Đường tâm cốt đai", "lùi c + Øđ/2 = 28", "x: 28 … 192; y: 28 … 372"],
       ["a hàng dưới (Ø18)", "c + Øđ + Ø/2 = 25 + 6 + 9", "40"],
       ["a hàng trên (Ø16)", "25 + 6 + 8", "39"],
       ["Tâm thép dưới (3 thanh)", "xᵢ = a + i·(b − 2a)/(n − 1); y = a", "(40; 40) (110; 40) (180; 40) – thanh giữa là thép gia cường [3]"],
       ["Tâm thép trên (2 thanh)", "y = h − a", "(39; 361) (181; 361)"],
       ["s₀ hàng dưới", "(b − 2a)/(n − 1) − Ø = 140/2 − 18", "52 mm ≥ 25 → đạt"],
       ["s₀ hàng trên", "(220 − 78)/1 − 16", "126 mm ≥ 30 → đạt"],
       ["Diện tích bê tông phần vẽ", "b·(h − hf) + (b + 2e)·hf", "1380 cm²"]], [2300, 3500, 3100])
para("para", "Nét cắt lìa bên trái, từ A (−250; 300) đến B (−250; 400), e = 0,4·hf = 40, z = 0,25·hf = 25, w = 12,5: u = (0; 1), n = (−1; 0), M (−250; 350).")
table([["Điểm", "Công thức", "Bên trái", "Bên phải (A (470; 300), B (470; 400))"],
       ["Q₀", "A − e·u", "(−250; 260)", "(470; 260)"],
       ["Q₁", "M − w·u", "(−250; 337,5)", "(470; 337,5)"],
       ["Q₂", "M − (w/2)·u + z·n", "(−275; 343,75)", "(445; 343,75)"],
       ["Q₃", "M + (w/2)·u − z·n", "(−225; 356,25)", "(495; 356,25)"],
       ["Q₄", "M + w·u", "(−250; 362,5)", "(470; 362,5)"],
       ["Q₅", "B + e·u", "(−250; 440)", "(470; 440)"]], [900, 2600, 2400, 3000])
figure("breakline.png", 11.0, "Sáu điểm của nét cắt lìa.")
para("h2", "1.3. Mã chính")
para("para", "**Nét cắt lìa** (`BreakLine.cs`) – toàn bộ chỉ là cộng vector:")
code("""
public static List<P2> Points(P2 a, P2 b, double overshoot, double zig)
{
    double len = (b - a).Length;
    P2 u = len == 0 ? new P2(0, 1) : (1 / len) * (b - a);   // chỉ phương
    P2 n = new(-u.Y, u.X);                                  // pháp tuyến trái
    P2 m = P2.Lerp(a, b, 0.5);                              // trung điểm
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
""")
para("para", "**Mô hình** (`SlabBeamSection.cs`): đường bao để tô, cạnh thấy để viền, cạnh cắt để vẽ nét cắt lìa – ba hàm riêng.")
code("""
public P2[] Outline()
{
    double e = SlabExt, ys = H - Hf;
    return new P2[]
    {
        new(0, 0), new(B, 0), new(B, ys), new(B + e, ys),
        new(B + e, H), new(-e, H), new(-e, ys), new(0, ys)
    };
}

public List<P2[]> VisibleEdges()
{
    double e = SlabExt, ys = H - Hf;
    return new List<P2[]>
    {
        new P2[] { new(-e, ys), new(0, ys), new(0, 0),
                   // đáy sàn – sườn – đáy sàn
                   new(B, 0), new(B, ys), new(B + e, ys) },
        new P2[] { new(-e, H), new(B + e, H) }                // mặt trên sàn
    };
}

public (P2 A, P2 B)[] CutEdges()
{
    double e = SlabExt, ys = H - Hf;
    return new[] { (new P2(-e, ys), new P2(-e, H)),
                   (new P2(B + e, ys), new P2(B + e, H)) };
}
""")
para("para", "**Bản vẽ** (`SlabBeamScene.Draw`), ba bước đầu là phần mới so với Lab 05:")
code("""
p.Polygon(s.Outline(), Hatch.Concrete, null);  // 1. tô, KHÔNG viền
foreach (P2[] edge in s.VisibleEdges())                       // 2. cạnh thấy
    p.Polyline(edge, DraftStyle.Outline);
foreach (var (a, b) in s.CutEdges())                          // 3. nét cắt lìa
    p.Polyline(BreakLine.Points(a, b, 0.4 * s.Hf, 0.25 * s.Hf),
               DraftStyle.Thin);
""")
para("para", "Kích thước: pháp tuyến trái của AB quyết định phía đặt. Chuỗi bên trái gióng từ x = −e, đi từ dưới lên (u = (0; 1) → n = (−1; 0), đặt về bên trái):")
code("""
double m = 0.5 * Math.Max(s.B + 2 * e, s.H);   // lề bố cục (mm)
// b
p.Dimension(new DimensionSpec(new P2(s.B, 0), new P2(0, 0), 0.22 * m), ...);
// h − hf
p.Dimension(new DimensionSpec(new P2(-e, 0), new P2(-e, ys), 0.22 * m), ...);
// hf
p.Dimension(new DimensionSpec(new P2(-e, ys), new P2(-e, s.H), 0.22 * m), ...);
// h
p.Dimension(new DimensionSpec(new P2(-e, 0), new P2(-e, s.H), 0.5 * m), ...);
""")
para("para", "Ghi chú thép phải nằm ngoài phần sàn bên phải ở mọi mức zoom. `Leader` nhận độ dịch theo DIP, nên đổi khoảng cách mm → DIP:")
code("""
double sc = p.Scale;                                  // DIP trên 1 mm
double Out(P2 from) => (s.B + e - from.X) * sc + 26;  // tới ngoài mép sàn phải
p.Leader(bot[^1], Out(bot[^1]), 26, 100,
         $"[{s.MarkBottom}] {s.BottomCount}Ø{s.BottomDia:0}",
         DraftStyle.Thin, DraftStyle.TextSize + 1);
""")
para("h2", "1.4. Đáp số theo số liệu cá nhân")
para("para", "b = 200 + 10·(a mod 4); h = 350 + 50·(b mod 3); hf = 80 + 10·(a mod 3). Thép giữ nguyên: trên 2Ø16, dưới 2Ø18 + 1Ø18, đai Ø6, c = 25 "
             "→ a dưới = 40, a trên = 39 với mọi sinh viên. h và hf chỉ làm đổi tung độ (y_s = h − hf; thép trên tại y = h − 39).")
table([["a mod 4", "b", "Tâm thép dưới x (mm)", "s₀ dưới", "Tâm thép trên x", "s₀ trên", "Kết luận"],
       ["0", "200", "40; 100; 160", "42", "39; 161", "106", "đạt"],
       ["1", "210", "40; 105; 170", "47", "39; 171", "116", "đạt"],
       ["2", "220", "40; 110; 180", "52", "39; 181", "126", "đạt"],
       ["3", "230", "40; 115; 190", "57", "39; 191", "136", "đạt"]], [1000, 800, 2300, 1100, 1700, 1000, 1000])
para("para", "Kiểm tra nhanh bài nộp: mở project lời giải, nhập b, h, hf của sinh viên, so ảnh và khung kiểm tra. Di chuột lên góc dưới phải của sườn dầm "
             "phải đọc được x = b, y = 0; lên mép trên bên trái của sàn phải đọc x = −250, y = h.")
para("h2", "1.5. Lỗi thường gặp")
table([["Hiện tượng", "Nguyên nhân", "Cách sửa"],
       ["Hai đầu sàn có nét đậm thẳng đứng", "vẫn gọi Polygon có bút viền cho cả đường bao", "tô với pen = null, viền bằng Polyline theo VisibleEdges"],
       ["Tia chớp của hai bên quay cùng một phía", "đúng theo công thức (cùng u, n); không phải lỗi", "chấp nhận; muốn đối xứng thì đổi thứ tự A, B của một bên"],
       ["Nét cắt lìa bị méo khi đoạn AB nằm ngang", "viết cứng tọa độ theo trường hợp thẳng đứng", "dùng u, n như công thức – thử lại bằng cổ cột Bài 2"],
       ["Hatch tràn ra ngoài hoặc thiếu một góc", "thứ tự đỉnh sai (đường bao tự cắt)", "đánh số lại 8 đỉnh theo một chiều"],
       ["Thép trên nằm dưới đáy sàn", "lấy y = (h − hf) − a", "thép trên nằm trong sàn: y = h − a"],
       ["Chữ ghi chú đè lên sàn khi phóng to", "độ dịch đường dẫn là hằng số DIP", "tính độ dịch bằng (khoảng cách mm)·p.Scale"],
       ["Kích thước h nằm bên phải", "A, B của DimensionSpec đi từ trên xuống", "đổi thứ tự A, B (pháp tuyến trái đổi chiều)"]],
      [2700, 3000, 3200])
para("h2", "1.6. Biểu điểm chi tiết (3 điểm)")
table([["Nội dung", "Điểm", "Trừ điểm"],
       ["Outline 8 đỉnh đúng tham số; tô bê tông không viền", "0,5", "−0,25 nếu viết số cứng"],
       ["Cạnh thấy nét đậm; cạnh cắt không có nét đậm", "0,25", ""],
       ["BreakLine đúng 6 điểm, là hàm nhận A, B bất kỳ", "0,75", "−0,5 nếu chỉ đúng cho đoạn thẳng đứng"],
       ["Cốt đai (đường tâm, bo góc, móc), thép dọc đúng a và chia đều", "0,5", "−0,25 nếu thiếu thép gia cường"],
       ["Kích thước b, (h − hf), hf, h; ghi chú [1] – [4]; tên hình", "0,5", "−0,25 nếu chữ đè lên hình"],
       ["Mô hình không using System.Windows; khung kiểm tra đúng a, s₀", "0,5", ""]], [5400, 800, 2700])
para("h2", "1.7. Câu hỏi vấn đáp")
bullets(["Vì sao phải tách “tô” và “viền”? Nếu dùng một `Polygon` có bút thì sai ở đâu?",
         "Đổi e từ 250 thành 400: những gì trên hình thay đổi, những gì giữ nguyên? Sửa mấy dòng mã? (Đáp: không sửa dòng nào.)",
         "Viết lại 6 điểm nét cắt lìa cho đoạn nằm ngang A (−150; 1000), B (150; 1000), e = 90, z = 60. "
         "(Đáp: u = (1; 0), n = (0; 1), M (0; 1000): (−240; 1000) (−30; 1000) (−15; 1060) (15; 940) (30; 1000) (240; 1000).)",
         "Zoom gấp đôi thì biên độ tia chớp trên màn hình thay đổi thế nào? Muốn nó cố định theo DIP thì làm sao? (Đáp: chia cho `p.Scale`.)"])

# ============================================================================ BÀI 2
para("h1", "2. Bài 2 – Móng đơn: mặt cắt và mặt bằng bố trí cốt thép")
figure("b2_thamso.png", 13.5, "Sơ đồ tham số Bài 2.")
para("h2", "2.1. Trình tự giảng (khoảng 20 phút)")
numbered(["Hai hệ tọa độ: mặt cắt (gốc tại giao trục cột – đáy móng) và mặt bằng (gốc tại tâm cột). Cả hai đều đối xứng qua trục nên tọa độ gọn: ±A/2, ±B/2.",
          "Một bản vẽ – hai hình: vẽ mặt bằng trong hệ riêng rồi tịnh tiến xuống bằng vector (0; y_c). Liên hệ Buổi 4: ma trận tịnh tiến; ở đây chỉ cần cộng y_c.",
          "Rải thép: n = ⌈(L − 2c)/s⌉ + 1. Vì sao làm tròn **lên**? Vì bước thực tế không được vượt bước thiết kế.",
          "Thứ tự lớp vẽ trên mặt bằng: nét đứt bê tông lót → đáy móng → gờ vát → lưới thép → **cột** (che lưới) → trục → kích thước → ghi chú.",
          "Mô đun bố cục g = 0,12·max(A; B): mọi khoảng đặt kích thước, tên hình là bội số của g nên hình to hay nhỏ đều cân đối."])
para("h2", "2.2. Đáp số với số liệu mẫu (A = 2000, B = 1600, H = 500, h1 = 250, cột 300 × 220, c = 50)")
table([["Đại lượng", "Công thức", "Kết quả"],
       ["10 đỉnh mặt cắt", "(−A/2; 0), (A/2; 0), (A/2; h1), (t; H), (bc/2; H), (bc/2; H + hs), (−bc/2; H + hs), (−bc/2; H), (−t; H), (−A/2; h1); t = bc/2 + 50",
        "(−1000; 0) (1000; 0) (1000; 250) (200; 500) (150; 500) (150; 1000) (−150; 1000) (−150; 500) (−200; 500) (−1000; 250)"],
       ["Thép [1] phương x, rải theo B", "n1 = ⌈(1600 − 100)/150⌉ + 1; s′ = 1500/10", "11 thanh; bước 150; y từ −750 đến 750; dài 1900"],
       ["Thép [2] phương y, rải theo A", "n2 = ⌈(2000 − 100)/200⌉ + 1 = ⌈9,5⌉ + 1; s′ = 1900/10", "11 thanh; bước 190; x từ −950 đến 950; dài 1500"],
       ["Cao độ tâm thép [1]", "c + Ø₁/2", "56"],
       ["Cao độ tâm thép [2]", "c + Ø₁ + Ø₂/2", "68"],
       ["Thép chờ cột", "x = ±(bc/2 − 25 − 6 − 9); chân tại y = 68 + 6 + 9", "x = ±110; y = 83; chân bẻ ra tới x = ±360"],
       ["Cao độ đai cột", "từ y = 83 + 100, bước 150, dừng trước H + hs − 40", "183; 333; 483; 633; 783; 933"],
       ["Khối lượng thép đáy", "(11·1,9 + 11·1,5)·0,888 kg/m", "33,2 kg"],
       ["Thể tích bê tông móng", "A·B·h1 + (H − h1)/6·[A·B + (A + a′)(B + b′) + a′·b′]; a′ = 400, b′ = 320", "1,131 m³"],
       ["Thể tích bê tông lót", "(A + 200)(B + 200)·0,1", "0,396 m³"],
       ["Góc vát theo x", "arctan[(H − h1)/((A − a′)/2)] = arctan(250/800)", "17,4°"],
       ["Tâm mặt bằng", "y_c = −t − 3,6·g − B/2 − e_l; g = 0,12·2000 = 240", "−100 − 864 − 800 − 100 = −1864"]], [2400, 3700, 2800])
para("h2", "2.3. Mã chính")
para("para", "**Rải thanh theo bước** (`Footing.BarOffsets`) – hàm quan trọng nhất của bài, dùng cho cả hai phương và cả hai hình chiếu:")
code("""
public static List<double> BarOffsets(double length, double cover,
                                       double spacing)
{
    var list = new List<double>();
    double span = length - 2 * cover;
    if (span <= 0 || spacing <= 0) return list;
    int n = Math.Max(2, (int)Math.Ceiling(span / spacing - 1e-9) + 1);
    double pitch = span / (n - 1);  // bước thực tế ≤ spacing
    for (int i = 0; i < n; i++) list.Add(-length / 2 + cover + i * pitch);
    return list;
}
// tung độ thép [1]
public List<double> XBarOffsets() => BarOffsets(B, Cover, SpacingX);
// hoành độ thép [2]
public List<double> YBarOffsets() => BarOffsets(A, Cover, SpacingY);
""")
para("para", "Số trừ 1e-9 để phép chia ra đúng số nguyên (ví dụ 1500/150 = 10) không bị làm tròn lên thành 11 do sai số dấu phẩy động.")
para("para", "**Đường bao mặt cắt** và cạnh thấy (bỏ cạnh đỉnh cổ cột vì đó là chỗ cắt lìa):")
code("""
public P2[] SectionOutline()
{
    double a = A / 2, t = TopFlatX / 2, c = Bc / 2, top = H + StubHeight;
    return new P2[]
    {
        new(-a, 0), new(a, 0), new(a, H1), new(t, H), new(c, H),
        new(c, top), new(-c, top), new(-c, H), new(-t, H), new(-a, H1)
    };
}
public P2[] SectionVisibleEdge()
{
    // đi từ đỉnh cổ cột trái, vòng qua đáy, lên đỉnh phải
    P2[] o = SectionOutline();
    return new[] { o[6], o[7], o[8], o[9], o[0], o[1], o[2], o[3], o[4], o[5] };
}
""")
para("para", "**Mặt cắt** (`FootingScene.DrawSection`): thép [1] là một đoạn thẳng, thép [2] là các chấm. Chấm Ø12 ở tỷ lệ nhìn toàn móng chỉ còn khoảng 1 DIP "
             "nên đặt bán kính vẽ tối thiểu 2,5 DIP – đổi DIP sang mm bằng cách **chia** cho `p.Scale`:")
code("""
p.Polygon(f.LeanSection(), FootingStyle.Lean, DraftStyle.Thin);
p.Polygon(f.SectionOutline(), Hatch.Concrete, null);
p.Polyline(f.SectionVisibleEdge(), DraftStyle.Outline);
var (ca, cb) = f.StubCut();
p.Polyline(BreakLine.Points(ca, cb, 0.3 * f.Bc, 0.2 * f.Bc), DraftStyle.Thin);

p.Line(new P2(-a + f.Cover, f.LayerX), new P2(a - f.Cover, f.LayerX),
       FootingStyle.Rebar);                                   // thép [1]
double rDot = Math.Max(f.DiaY / 2, 2.5 / sc);                 // sc = p.Scale
foreach (double x in f.YBarOffsets())                         // thép [2]
    p.Circle(new P2(x, f.LayerY), rDot, FootingStyle.RebarFill, null);
""")
para("para", "**Mặt bằng** (`FootingScene.DrawPlan`): hàm `T` tịnh tiến, hàm `Box` tạo hình chữ nhật tâm tại gốc – nhờ đó bốn hình chữ nhật (bê tông lót, "
             "đáy móng, đỉnh móng, cột) chỉ khác nhau hai con số:")
code("""
double yc = PlanCenterY;
P2 T(double x, double y) => new(x, y + yc);  // hệ mặt bằng → bản vẽ
P2[] Box(double hx, double hy) =>
    new[] { T(-hx, -hy), T(hx, -hy), T(hx, hy), T(-hx, hy) };

// bê tông lót: nét đứt
p.Polygon(Box(a + ext, b + ext), null, FootingStyle.Hidden);
p.Polygon(Box(a, b), FootingStyle.PlanFill, DraftStyle.Outline);
if (f.IsSloped)
{
    p.Polygon(Box(tx, ty), null, DraftStyle.Thin);  // mặt phẳng đỉnh móng
    p.Line(T(-a, -b), T(-tx, -ty), DraftStyle.Thin);          // bốn gờ vát
    p.Line(T(a, -b), T(tx, -ty), DraftStyle.Thin);
    p.Line(T(a, b), T(tx, ty), DraftStyle.Thin);
    p.Line(T(-a, b), T(-tx, ty), DraftStyle.Thin);
}
foreach (double y in f.XBarOffsets())                         // thép [1]
    p.Line(T(-a + f.Cover, y), T(a - f.Cover, y), FootingStyle.Mesh);
foreach (double x in f.YBarOffsets())                         // thép [2]
    p.Line(T(x, -b + f.Cover), T(x, b - f.Cover), FootingStyle.Mesh);
// cột vẽ SAU
p.Polygon(Box(f.Bc / 2, f.Hc / 2), Hatch.Concrete, DraftStyle.Outline);
""")
para("para", "Nét đứt khai báo bằng `DashStyle` (đơn vị là bội số của độ dày nét): "
             "`Painter.MakePen(màu, 0.8, new DashStyle(new double[] { 6, 4 }, 0))`. Trục định vị dùng lại `DraftStyle.Axis` và `p.AxisBubble` của Lab 05; "
             "tâm vòng tròn tính trên màn hình: lấy `p.ToScreen(đầu trục)` rồi lùi ra một bán kính.")
para("h2", "2.4. Đáp số theo số liệu cá nhân")
para("para", "A = 1800 + 100·a; B = 1400 + 100·(b mod 5). Thép [2] (Ø12 a200) rải theo A nên **n2 phụ thuộc a**; thép [1] (Ø12 a150) rải theo B nên **n1 phụ thuộc b mod 5**.")
table([["a", "A", "n2 (thép [2])", "Bước thực tế", "Dài thanh [1] = A − 100"],
       ["0", "1800", "10", "188,9", "1700"], ["1", "1900", "10", "200,0", "1800"], ["2", "2000", "11", "190,0", "1900"],
       ["3", "2100", "11", "200,0", "2000"], ["4", "2200", "12", "190,9", "2100"], ["5", "2300", "12", "200,0", "2200"],
       ["6", "2400", "13", "191,7", "2300"], ["7", "2500", "13", "200,0", "2400"], ["8", "2600", "14", "192,3", "2500"],
       ["9", "2700", "14", "200,0", "2600"]], [900, 1500, 2100, 2100, 2300])
table([["b mod 5", "B", "n1 (thép [1])", "Bước thực tế", "Dài thanh [2] = B − 100"],
       ["0", "1400", "10", "144,4", "1300"], ["1", "1500", "11", "140,0", "1400"], ["2", "1600", "11", "150,0", "1500"],
       ["3", "1700", "12", "145,5", "1600"], ["4", "1800", "13", "141,7", "1700"]], [900, 1500, 2100, 2100, 2300])
para("para", "Khối lượng thép đáy = (n1·(A − 100) + n2·(B − 100))/1000 · 0,888 kg. Thể tích bê tông móng tính theo công thức ở mục 2.2 với a′ = 400, b′ = 320. "
             "Sinh viên nào làm tròn xuống (⌊…⌋ + 1) sẽ ra ít hơn một thanh ở các dòng có bước thực tế khác bước thiết kế – trừ điểm mục BarOffsets.")
para("h2", "2.5. Lỗi thường gặp")
table([["Hiện tượng", "Nguyên nhân", "Cách sửa"],
       ["Mặt bằng đè lên mặt cắt", "quên tịnh tiến hoặc y_c không tính theo kích thước móng", "y_c = −t − 3,6g − B/2 − e_l; mọi điểm mặt bằng qua hàm T"],
       ["Zoom Extents chỉ thấy mặt cắt", "WorldBounds chỉ tính cho một hình", "hộp bao từ đáy tên hình mặt bằng đến đỉnh trục 1 của mặt cắt"],
       ["Lưới thép chạm mép móng", "quên lớp bảo vệ ở đầu thanh", "thanh chạy từ −A/2 + c đến A/2 − c"],
       ["Lưới thép vẽ đè lên cột", "vẽ cột trước lưới", "vẽ cột sau cùng trong nhóm hình học"],
       ["Thiếu một thanh ở mép", "vòng lặp i < n − 1 hoặc làm tròn xuống", "n = ⌈span/s⌉ + 1; i = 0 … n − 1"],
       ["Chấm thép [2] không thấy", "bán kính thật quá nhỏ ở tỷ lệ này", "bán kính vẽ = max(Ø/2; 2,5/p.Scale)"],
       ["Thép [2] nằm thấp hơn thép [1]", "nhầm cao độ hai lớp", "lớp dưới c + Ø₁/2; lớp trên c + Ø₁ + Ø₂/2"],
       ["Nét đứt thành nét liền khi zoom xa", "dùng hình học mm để tạo nét đứt", "dùng DashStyle của Pen (tính theo DIP)"]], [2700, 3000, 3200])
para("h2", "2.6. Biểu điểm chi tiết (4 điểm)")
table([["Nội dung", "Điểm", "Trừ điểm"],
       ["Mặt cắt: đa giác 10 đỉnh, bê tông lót, cạnh thấy, cắt lìa cổ cột", "0,5", "−0,25 nếu cổ cột có nét đậm ở đỉnh"],
       ["Mặt cắt: thép [1], [2] đúng cao độ và số chấm; thép chờ có chân bẻ; đai cột", "0,75", ""],
       ["Mặt bằng: tịnh tiến bằng hàm; nét đứt; gờ vát; cột che lưới", "0,5", "−0,25 nếu cộng tay y_c từng điểm"],
       ["Mặt bằng: lưới thép đủ n1, n2 thanh, lùi c; thanh đại diện và ghi chú có số thanh", "0,75", ""],
       ["Trục 1, A; chuỗi kích thước và tổng; tên hai hình; WorldBounds bao hết", "0,75", "−0,25 nếu Zoom Extents thiếu hình"],
       ["BarOffsets đúng (làm tròn lên); thống kê số thanh, khối lượng, thể tích", "0,75", "−0,25 nếu làm tròn xuống"]], [5400, 800, 2700])
para("h2", "2.7. Câu hỏi vấn đáp")
bullets(["Đổi B từ 1600 thành 1700: số thanh [1] và bước thực tế là bao nhiêu? (Đáp: ⌈1600/150⌉ + 1 = 12 thanh, bước 145,5.)",
         "Vì sao cột phải vẽ sau lưới thép? Nếu muốn thấy thép chạy dưới cột thì làm thế nào? (Đáp: không tô cột, hoặc tô màu bán trong suốt.)",
         "Muốn đặt mặt bằng sang **bên phải** mặt cắt thay vì bên dưới thì sửa gì? (Đáp: hàm T cộng thêm x_c, sửa WorldBounds; mã vẽ mặt bằng giữ nguyên.)",
         "Móng không vát (h1 = H): hình thay đổi thế nào, mã có phải rẽ nhánh không? (Đáp: `IsSloped` = false → bỏ gờ vát, bỏ kích thước (H − h1) và tổng H.)"])

# ============================================================================ BÀI 3
para("h1", "3. Bài 3 – Mặt cắt ngang cọc khoan nhồi tròn")
figure("b3_thamso.png", 13.0, "Sơ đồ tham số Bài 3.")
para("h2", "3.1. Trình tự giảng (khoảng 15 phút)")
numbered(["Bóc lớp từ ngoài vào: D/2 → trừ c → trừ Øđ → trừ Ø/2 … để ra bốn bán kính. Cho sinh viên tự viết bốn công thức trước khi xem bảng.",
          "Tọa độ cực: P = (R·cos θ; R·sin θ), θ tính bằng độ trong tham số, đổi sang radian trong hàm. Thanh số 0 ở đỉnh (90°), đi theo chiều kim đồng hồ nên θ giảm dần.",
          "Khoảng hở giữa hai thanh kề nhau đo theo **dây cung** 2·R·sin(π/n), không phải cung R·2π/n.",
          "`Painter` không có hàm vẽ cung tròn → xấp xỉ bằng đường gấp khúc 24 đoạn (liên hệ Buổi 2: raster hóa đường cong)."])
para("h2", "3.2. Đáp số với số liệu mẫu (D = 1000, c = 75, 16Ø22, đai xoắn Ø10, đai gia cường Ø16, ống D60)")
table([["Đại lượng", "Công thức", "Kết quả"],
       ["Rđ – đường tâm đai xoắn", "D/2 − c − Øđ/2 = 500 − 75 − 5", "420"],
       ["Rt – qua tâm thép chủ", "D/2 − c − Øđ − Ø/2 = 500 − 75 − 10 − 11", "404"],
       ["Rg – đường tâm đai gia cường", "Rt − Ø/2 − Øg/2 = 404 − 11 − 8", "385"],
       ["Ro – qua tâm ống siêu âm", "Rt − Ø/2 − Øg − Do/2 = 404 − 11 − 16 − 30", "347"],
       ["Bước góc", "Δθ = 360°/16", "22,5°"],
       ["P₀ … P₄", "θ = 90°; 67,5°; 45°; 22,5°; 0°", "(0; 404) (154,60; 373,25) (285,67; 285,67) (373,25; 154,60) (404; 0)"],
       ["Tâm ba ống (90°; −30°; −150°)", "(Ro·cos θ; Ro·sin θ)", "(0; 347) (300,5; −173,5) (−300,5; −173,5)"],
       ["Khoảng hở s₀", "2·404·sin(11,25°) − 22 = 157,63 − 22", "135,6 mm ≥ 100 → đạt"],
       ["Diện tích thép", "16·π·22²/4", "6082 mm² = 60,8 cm²"],
       ["Hàm lượng μ", "6082/785 398·100", "0,77 %"],
       ["Khối lượng thép chủ", "6082·7850·10⁻⁶", "47,7 kg/m"],
       ["Điểm gióng kích thước trên", "y_q = √(R² − (R − c)²) = √(500² − 425²)", "263,4"]], [2700, 3600, 2600])
para("h2", "3.3. Mã chính")
code("""
public double SpiralRadius => R - Cover - SpiralDia / 2;
public double CageRadius   => R - Cover - SpiralDia - MainDia / 2;
public double RingRadius   => CageRadius - MainDia / 2 - RingDia / 2;
public double TubeRadius   => CageRadius - MainDia / 2 - RingDia - TubeDia / 2;

public static P2 Polar(double r, double angleDeg)
{
    double t = angleDeg * Math.PI / 180;
    return new P2(r * Math.Cos(t), r * Math.Sin(t));
}

public double BarAngle(int i) => 90 - i * 360.0 / MainCount;

public List<P2> BarCenters()
{
    var list = new List<P2>();
    for (int i = 0; i < MainCount; i++)
        list.Add(Polar(CageRadius, BarAngle(i)));
    return list;
}

public static List<P2> Arc(double r, double a0, double a1, int segments = 24)
{
    var list = new List<P2>();
    for (int i = 0; i <= segments; i++)
        list.Add(Polar(r, a0 + (a1 - a0) * i / segments));
    return list;
}

public double ClearSpacing =>
    2 * CageRadius * Math.Sin(Math.PI / MainCount) - MainDia;
""")
para("para", "Lưu ý `360.0 / MainCount`: viết `360 / MainCount` là phép chia nguyên, với n = 16 ra 22 thay vì 22,5 – các thanh sẽ lệch dần và hở một khe ở cuối vòng.")
para("para", "**Bản vẽ** (`BoredPileScene.Draw`) – thứ tự lớp: bê tông → trục → đai xoắn → đai gia cường → thép chủ → ống:")
code("""
P2 o = new(0, 0);
p.Circle(o, r, Hatch.Concrete, DraftStyle.Outline);
p.Line(new P2(-r - 0.35 * m, 0), new P2(r + 0.35 * m, 0), DraftStyle.Axis);
p.Line(new P2(0, -r - 0.35 * m), new P2(0, r + 0.35 * m), DraftStyle.Axis);

p.Circle(o, s.SpiralRadius, null, PileStyle.Spiral);
p.Polyline(BoredPile.Arc(s.SpiralRadius - 1.2 * s.SpiralDia, 100, 150),
           PileStyle.Spiral);                        // đoạn nối chồng của đai
p.Circle(o, s.RingRadius, null, PileStyle.Ring);

foreach (P2 c in s.BarCenters())
    p.Circle(c, s.MainDia / 2, DraftStyle.Bar, null);
foreach (P2 c in s.TubeCenters())
{
    // lòng ống trắng
    p.Circle(c, s.TubeDia / 2, Brushes.White, PileStyle.Tube);
    p.Circle(c, s.TubeDia / 2 - s.TubeThickness, null, PileStyle.Tube);
}
""")
para("para", "Kích thước phía trên: nếu gióng từ trục ngang (y = 0) thì hai đường gióng tại x = ±(R − c) chạy xuyên qua bê tông. "
             "Lời giải lấy điểm gióng ngay trên đường tròn cọc, y_q = √(R² − (R − c)²), và bù khoảng đặt:")
code("""
double rc = r - s.Cover, yq = Math.Sqrt(r * r - rc * rc);
double off = r - yq + 0.55 * m;
// D − 2c
p.Dimension(new DimensionSpec(new P2(-rc, yq), new P2(rc, yq), off), ...);
p.Dimension(new DimensionSpec(new P2(-r, yq), new P2(-rc, yq), off), ...);  // c
// D
p.Dimension(new DimensionSpec(new P2(r, 0), new P2(-r, 0), r + 0.9 * m), ...);
""")
para("para", "Bốn ghi chú xếp thẳng hàng: mỗi dòng chữ có tung độ màn hình định trước (theo bán kính), độ dịch dy của đường dẫn là hiệu hai tung độ màn hình:")
code("""
double yCenter = p.ToScreen(o).Y;
void Note(P2 from, double row, double shelf, string text)
{
    double dx = (r - from.X) * sc + 30;  // ra ngoài đường tròn
    double dy = yCenter + row * r * sc - p.ToScreen(from).Y;   // tới dòng chữ
    p.Leader(from, dx, dy, shelf, text, DraftStyle.Thin, ts);
}
Note(bars[IndexNear(s, 15)], -0.66, 120, $"[1] {s.MainCount}Ø{s.MainDia:0}");
Note(BoredPile.Polar(s.SpiralRadius, 3), -0.24, 150, "[2] ...");
Note(BoredPile.Polar(s.RingRadius, -14), 0.24, 170, "[3] ...");
Note(ống bên phải, 0.66, 170, "[4] ...");
""")
para("h2", "3.4. Đáp số theo số liệu cá nhân")
para("para", "D = 800 + 200·(a mod 3); n = 12 + 2·(b mod 4); Ø22; c = 75; đai xoắn Ø10 → Rt = D/2 − 96.")
table([["a mod 3", "D", "Rt", "b mod 4", "n", "s₀ (mm)", "μ (%)", "Kết luận"],
       ["0", "800", "304", "0", "12", "135,4", "0,91", "đạt"],
       ["0", "800", "304", "1", "14", "113,3", "1,06", "đạt"],
       ["0", "800", "304", "2", "16", "96,6", "1,21", "KHÔNG đạt → giảm còn 14"],
       ["0", "800", "304", "3", "18", "83,6", "1,36", "KHÔNG đạt → giảm còn 14"],
       ["1", "1000", "404", "0", "12", "187,1", "0,58", "đạt"],
       ["1", "1000", "404", "1", "14", "157,8", "0,68", "đạt"],
       ["1", "1000", "404", "2", "16", "135,6", "0,77", "đạt"],
       ["1", "1000", "404", "3", "18", "118,3", "0,87", "đạt"],
       ["2", "1200", "504", "0", "12", "238,9", "0,40", "đạt"],
       ["2", "1200", "504", "1", "14", "202,3", "0,47", "đạt"],
       ["2", "1200", "504", "2", "16", "174,7", "0,54", "đạt"],
       ["2", "1200", "504", "3", "18", "153,0", "0,60", "đạt"]], [900, 800, 800, 900, 700, 1100, 900, 2800])
para("para", "Số thanh tối đa còn đạt s₀ ≥ 100 mm: D800 → 15 thanh; D1000 → 20 thanh; D1200 → 25 thanh. Hai trường hợp D800 với n = 16, 18 là có chủ ý: "
             "sinh viên phải thấy chương trình báo không đạt, giảm n từng 2 thanh (18 → 16 → 14) và nộp cả hai ảnh.")
para("para", "Ngưỡng 100 mm và giá trị hàm lượng thép là **số liệu của bài tập** để sinh viên luyện phần kiểm tra; khi dùng cho đồ án cần đối chiếu tiêu chuẩn "
             "thiết kế và thi công cọc khoan nhồi hiện hành.")
para("h2", "3.5. Lỗi thường gặp")
table([["Hiện tượng", "Nguyên nhân", "Cách sửa"],
       ["Thép chủ dồn về một phía, hở một khe", "chia nguyên 360 / n", "viết 360.0 / n"],
       ["Thanh số 0 nằm bên phải thay vì ở đỉnh", "quên cộng 90°", "θᵢ = 90° − i·Δθ"],
       ["Các thanh xếp lung tung", "truyền độ vào Math.Cos", "đổi sang radian: θ·π/180"],
       ["Thép chủ đè lên đai xoắn", "Rt thiếu số hạng Øđ hoặc Ø/2", "Rt = D/2 − c − Øđ − Ø/2"],
       ["Trong lòng ống vẫn thấy hatch", "vẽ ống với fill = null", "tô trắng vòng ngoài của ống"],
       ["s₀ lớn bất thường", "dùng độ dài cung thay cho dây cung, hoặc quên trừ Ø", "s₀ = 2·Rt·sin(π/n) − Ø"],
       ["Cung nối chồng thành đoạn thẳng", "chỉ lấy hai điểm đầu cuối", "chia 24 đoạn, i = 0 … 24"],
       ["Đường gióng xuyên qua bê tông", "điểm gióng đặt trên trục ngang", "đặt tại y_q = √(R² − (R − c)²)"]], [2900, 3000, 3000])
para("h2", "3.6. Biểu điểm chi tiết (3 điểm)")
table([["Nội dung", "Điểm", "Trừ điểm"],
       ["Bốn bán kính là thuộc tính tính từ tham số; đường tròn cọc, đai xoắn, đai gia cường đúng", "0,75", "−0,25 mỗi bán kính sai"],
       ["Hàm Polar; thép chủ chia đều, thanh 0 ở đỉnh; ống siêu âm lòng trắng", "0,75", "−0,25 nếu chia nguyên"],
       ["Cung nối chồng bằng hàm Arc", "0,25", ""],
       ["Trục; kích thước D, c, (D − 2c); bốn ghi chú thẳng hàng; tên hình và dòng thông số", "0,75", "−0,25 nếu chữ đè lên hình"],
       ["Khung kiểm tra: Rt, Δθ, tọa độ, s₀, μ; xử lý trường hợp không đạt", "0,5", ""]], [5400, 800, 2700])
para("h2", "3.7. Câu hỏi vấn đáp")
bullets(["Tọa độ thanh số 6 của lồng 16 thanh? (Đáp: θ = 90 − 6·22,5 = −45° → (285,67; −285,67).)",
         "Muốn đánh số ngược chiều kim đồng hồ thì đổi gì? (Đáp: θᵢ = 90° + i·Δθ.)",
         "Tăng `segments` của `Arc` từ 24 lên 240 có thấy khác không? Vì sao? (Liên hệ sai số xấp xỉ cung bằng dây cung.)",
         "Vì sao lòng ống siêu âm phải tô trắng, và phải vẽ sau bê tông?"])

para("h1", "4. Gợi ý tổ chức")
bullets(["**Trên lớp (một buổi 3 tiết)**: Bài 1 làm tại lớp (60 phút), Bài 3 làm tại lớp (60 phút), Bài 2 giao về nhà hoặc làm ở buổi ôn tập thứ hai.",
         "**Phát cho sinh viên**: chỉ tệp đề bài. Không phát tệp này và thư mục `LoiGiai_GV`. Sau hạn nộp có thể phát các lớp mô hình (`SlabBeamSection`, "
         "`Footing`, `BoredPile`) làm đáp án, giữ lại các lớp bản vẽ nếu còn dùng làm đề kiểm tra.",
         "**Chấm nhanh**: mở project lời giải cạnh bài của sinh viên, nhập cùng số liệu cá nhân, so ảnh và khung kiểm tra; hỏi một câu vấn đáp của mỗi bài.",
         "**Dùng làm đề kiểm tra thực hành**: đổi công thức số liệu cá nhân (ví dụ thép dưới 3 thanh chạy suốt + 2 gia cường; móng không vát; cọc 4 ống siêu âm) – "
         "lời giải chạy được với các biến thể này mà không sửa mã."])

para("h1", "5. Tài liệu tham khảo")
para("ref", "[1] Bài giảng Buổi 3 (vector 2D), Buổi 4 (biến đổi 2D), Buổi 5 (bản vẽ 2D) – học phần Đồ họa máy tính, NCM Tin học Xây dựng, HUCE, 2026.")
para("ref", "[2] Phiếu hướng dẫn chi tiết Lab 05 (PhieuHuongDan_Lab05_ChiTiet.docx) và dự án mẫu trống Lab 05.")
para("ref", "[3] TCVN 5574:2018 – Kết cấu bê tông và bê tông cốt thép – Tiêu chuẩn thiết kế (lớp bảo vệ, khoảng hở cốt thép).")
para("ref", "[4] Microsoft Learn – DrawingContext, Geometry.Transform, DashStyle, FormattedText (WPF), https://learn.microsoft.com/dotnet/desktop/wpf/graphics-multimedia/")
finish("HuongDan_GV_OnTap2D_3Bai.docx")
