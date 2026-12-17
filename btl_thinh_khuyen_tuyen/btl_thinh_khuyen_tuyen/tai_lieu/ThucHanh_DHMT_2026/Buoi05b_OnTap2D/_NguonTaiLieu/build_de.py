"""Đề bài ôn tập vẽ 2D (3 bài) – phát cho sinh viên."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from docx_extra import *

header("BÀI TẬP ÔN TẬP VẼ 2D – SAU LAB 05",
       "Ba bài vẽ chi tiết kết cấu bằng WPF, dựng trên dự án mẫu Lab 05: dầm liền sàn có nét cắt lìa, móng đơn, cọc khoan nhồi")

para("h1", "0. Quy định chung")
bullets(["Mỗi bài là **một project riêng**, sao từ dự án mẫu trống của Lab 05 (`DuanMau_Trong_Lab05_TH1_BanVe2D…`), đặt tên "
         "`OnTap2D_Bai1_MSSV`, `OnTap2D_Bai2_MSSV`, `OnTap2D_Bai3_MSSV`. Không cần Internet, không dùng gói NuGet.",
         "**Không sửa** các tệp khung: `P2.cs`, `DimensionSpec.cs`, `Painter.cs`, `DrawingView.cs`, `Hatch.cs`. Bút vẽ mới (nếu cần) khai báo trong tệp của em.",
         "Mỗi bài gồm **lớp mô hình** (chỉ số liệu và công thức, không `using System.Windows`) và **lớp bản vẽ** cài `IDrawingScene` "
         "(`WorldBounds` và `Draw(Painter p)`). Cửa sổ chính: nhập dữ liệu → tạo mô hình → tạo bản vẽ → gán `View.Scene`.",
         "Tọa độ thực tính bằng **mm**, trục y hướng lên. Độ dày nét, cỡ chữ, dấu chặn kích thước **không đổi khi zoom**.",
         "**Tên thuộc tính trong lớp mô hình phải đúng như bảng tham số** của từng bài; mọi kích thước trên hình đều tính từ các tham số này, "
         "không viết số cứng trong mã vẽ. Đổi một ô nhập rồi bấm nút vẽ thì cả hình, kích thước, ghi chú phải đổi theo.",
         "Đầu mỗi tệp mã ghi họ tên, MSSV, lớp. Chương trình có nút Zoom Extents, Xuất ảnh PNG và dòng trạng thái tọa độ con trỏ như Lab 05."])
para("para", PERSONAL)
table([["Bài", "Nội dung", "Kiến thức ôn", "Thời gian gợi ý", "Điểm"],
       ["1", "Mặt cắt dầm chữ nhật liền sàn, nét cắt lìa", "đa giác, vector chỉ phương và pháp tuyến, kích thước, ghi chú", "60 phút", "3"],
       ["2", "Móng đơn: mặt cắt và mặt bằng bố trí cốt thép", "hai hình chiếu, phép tịnh tiến, rải thanh theo bước, nét đứt, trục", "120 phút", "4"],
       ["3", "Mặt cắt ngang cọc khoan nhồi tròn", "tọa độ cực, chia đều theo góc, đường tròn, cung tròn", "60 phút", "3"]],
      [600, 2800, 3300, 1400, 800])

# ============================================================================ BÀI 1
para("h1", "Bài 1. Mặt cắt dầm chữ nhật liền sàn, có nét cắt lìa (break line)")
para("para", "Vẽ mặt cắt ngang dầm bê tông cốt thép tiết diện chữ nhật b × h đổ liền với bản sàn dày hf. Sàn chỉ thể hiện một đoạn dài e về mỗi phía "
             "rồi **cắt lìa**. Gốc tọa độ đặt tại **góc dưới bên trái của sườn dầm**; h tính cả chiều dày sàn.")
figure("b1_thamso.png", 15.0, "Bài 1 – sơ đồ tham số: ký hiệu trên đường kích thước là tham số của lớp `SlabBeamSection`; ghi chú thép ghi theo tên thuộc tính.")
table([["Ký hiệu", "Thuộc tính", "Ý nghĩa", "Giá trị mẫu", "Số liệu cá nhân"],
       ["b", "B", "bề rộng sườn dầm", "220", "200 + 10·(a mod 4)"],
       ["h", "H", "chiều cao dầm, kể cả sàn", "400", "350 + 50·(b mod 3)"],
       ["hf", "Hf", "chiều dày sàn", "100", "80 + 10·(a mod 3)"],
       ["e", "SlabExt", "đoạn sàn thể hiện mỗi bên", "250", "250"],
       ["c", "Cover", "lớp bê tông bảo vệ (tới mép cốt đai)", "25", "25"],
       ["Øđ, bước", "StirrupDia, StirrupSpacing", "cốt đai [4]", "Ø6 a200", "Ø6 a200"],
       ["–", "TopCount, TopDia", "thép trên [1]", "2Ø16", "2Ø16"],
       ["–", "BottomCount, BottomDia", "thép dưới chạy suốt [2] (hai thanh góc)", "2Ø18", "2Ø18"],
       ["–", "ExtraCount", "thép dưới gia cường [3], cùng Ø với [2], đặt giữa", "1", "1"],
       ["a", "EdgeToCenter(Ø)", "mép bê tông → tâm thép: a = c + Øđ + Ø/2", "40 (Ø18)", "tính"]],
      [900, 2200, 2900, 1100, 1800])
para("h2", "Yêu cầu về hình vẽ")
numbered(["Tô ký hiệu bê tông (`Hatch.Concrete`) cho cả hình chữ T gồm **8 đỉnh**; phần tô **không có viền**.",
          "Cạnh thấy vẽ nét đậm (`DraftStyle.Outline`): đáy sàn trái – sườn dầm – đáy sàn phải (một đường gấp khúc 6 điểm) và mặt trên sàn. "
          "Hai cạnh đứng tại x = −e và x = b + e **không** vẽ nét đậm.",
          "Tại hai đầu sàn vẽ **nét cắt lìa** bằng nét mảnh: vươn ra ngoài mỗi đầu 0,4·hf, biên độ “tia chớp” 0,25·hf (xem gợi ý).",
          "Cốt đai: đường tâm bo góc, lùi vào c + Øđ/2, bao hết chiều cao h; có móc 135° ở góc trên bên trái.",
          "Thép dọc: hàng trên TopCount thanh; hàng dưới gồm (BottomCount + ExtraCount) thanh chia đều theo bề rộng sườn.",
          "Kích thước: b (phía dưới); bên trái là chuỗi (h − hf), hf và kích thước tổng h, gióng từ x = −e.",
          "Ghi chú thép bằng đường dẫn, dạng `[số hiệu] số lượng Ø đường kính`; cốt đai dạng `[4] Ø6 a200`. Chữ ghi chú nằm **ngoài** hình bê tông ở mọi mức zoom.",
          "Tên hình: “MẶT CẮT DẦM b×h LIỀN SÀN DÀY hf” (thay bằng số)."])
para("h2", "Yêu cầu về mô hình")
bullets(["Lớp `SlabBeamSection` có các thuộc tính ở bảng trên và các hàm: `Outline()` (8 đỉnh, ngược chiều kim đồng hồ), `VisibleEdges()`, `CutEdges()`, "
         "`StirrupCenterline()`, `EdgeToCenter(d)`, `BarCenters(top)`, `ClearSpacing(top)`, `Validate()`.",
         "Lớp tĩnh `BreakLine` có hàm `Points(a, b, overshoot, zig)` trả về 6 điểm của nét cắt lìa giữa hai điểm bất kỳ (không chỉ cho đoạn thẳng đứng).",
         "Khung “Kiểm tra cấu tạo” in: a của hàng dưới và hàng trên, khoảng hở s₀ = (b − 2a)/(n − 1) − Ø của hai hàng, hoành độ tâm các thanh dưới, "
         "kết luận đạt / không đạt (s₀ ≥ max(Ø; 25) hàng dưới, ≥ max(Ø; 30) hàng trên)."])
para("h2", "Gợi ý: sáu điểm của nét cắt lìa")
figure("breakline.png", 11.5, "Nét cắt lìa giữa A và B: w = z/2; trong bài lấy e = 0,4·hf, z = 0,25·hf.")
figure("b1_macdinh.png", 13.5, "Bài 1 – kết quả với số liệu mẫu (b = 220, h = 400, hf = 100).")
para("h2", "Sản phẩm và thang điểm (3 điểm)")
table([["Tiêu chí", "Điểm"],
       ["Đường bao chữ T đúng tham số; tô bê tông; cạnh thấy và cạnh cắt phân biệt đúng nét", "0,75"],
       ["Nét cắt lìa đúng 6 điểm, viết thành hàm dùng lại được cho đoạn bất kỳ", "0,75"],
       ["Cốt đai, thép dọc đúng vị trí (a, chia đều); kích thước và ghi chú đầy đủ, không chồng lên hình", "1,0"],
       ["Mô hình thuần (không using System.Windows); khung kiểm tra đúng; đổi dữ liệu hình đổi theo", "0,5"]], [7700, 1200])

# ============================================================================ BÀI 2
para("h1", "Bài 2. Móng đơn – mặt cắt và mặt bằng bố trí cốt thép")
para("para", "Vẽ móng đơn bê tông cốt thép dưới cột, đáy chữ nhật A × B, mặt trên vát từ mép (cao h1) lên cổ cột (cao H), trên lớp bê tông lót. "
             "Bản vẽ gồm **hai hình chiếu thẳng hàng theo phương đứng**: mặt cắt dọc trục A ở trên, mặt bằng bố trí cốt thép ở dưới. "
             "Gốc tọa độ mặt cắt: giao của trục cột với đáy móng. Gốc tọa độ mặt bằng: tâm cột.")
figure("b2_thamso.png", 14.0, "Bài 2 – sơ đồ tham số của lớp `Footing` (n1, n2: số thanh do chương trình tính).")
table([["Ký hiệu", "Thuộc tính", "Ý nghĩa", "Giá trị mẫu", "Số liệu cá nhân"],
       ["A", "A", "cạnh đáy theo x", "2000", "1800 + 100·a"],
       ["B", "B", "cạnh đáy theo y", "1600", "1400 + 100·(b mod 5)"],
       ["H", "H", "chiều cao móng tại cổ cột", "500", "500"],
       ["h1", "H1", "chiều cao mép móng (H1 = H: không vát)", "250", "250"],
       ["bc × hc", "Bc, Hc", "tiết diện cột (theo x, theo y)", "300 × 220", "300 × 220"],
       ["–", "NeckOffset", "đỉnh móng rộng hơn cột mỗi bên", "50", "50"],
       ["hs", "StubHeight", "đoạn cổ cột thể hiện rồi cắt lìa", "500", "500"],
       ["t, e_l", "LeanThickness, LeanExt", "bê tông lót: dày t, rộng hơn đáy móng e_l mỗi bên", "100, 100", "100, 100"],
       ["c", "Cover", "lớp bảo vệ đáy và mép móng", "50", "50"],
       ["–", "DiaX, SpacingX", "thép [1] chạy theo x (lớp dưới), rải theo cạnh B", "Ø12 a150", "Ø12 a150"],
       ["–", "DiaY, SpacingY", "thép [2] chạy theo y (lớp trên), rải theo cạnh A", "Ø12 a200", "Ø12 a200"],
       ["–", "ColBarCount, ColDia", "thép chờ cột [3]", "4Ø18", "4Ø18"],
       ["–", "ColTieDia, ColTieSpacing", "đai cột [4]", "Ø6 a150", "Ø6 a150"]],
      [900, 2300, 3000, 1100, 1600])
para("h2", "Yêu cầu về hình vẽ")
numbered(["**Mặt cắt.** Bê tông lót (tô xám, nét mảnh); bê tông móng + cổ cột là một đa giác **10 đỉnh** tô ký hiệu bê tông; cạnh thấy nét đậm; "
          "đỉnh cổ cột cắt lìa (dùng lại `BreakLine` của Bài 1).",
          "Thép đáy trên mặt cắt: thanh [1] thấy theo chiều dài (đoạn thẳng từ −A/2 + c đến A/2 − c, cao độ c + Ø₁/2); "
          "thanh [2] thấy đầu thanh (các chấm tròn tại cao độ c + Ø₁ + Ø₂/2).",
          "Thép chờ cột: hai thanh thấy, mỗi thanh gồm thân đứng và chân bẻ ngang ra ngoài 250 mm đặt trên lưới thép đáy; đai cột là các đoạn ngang cách đều.",
          "**Mặt bằng.** Bê tông lót vẽ **nét đứt**; đáy móng nét đậm; hình chữ nhật đỉnh móng (bc + 100) × (hc + 100) và bốn gờ vát nét mảnh; "
          "cột tô ký hiệu bê tông, vẽ **sau** lưới thép.",
          "Lưới thép trên mặt bằng: vẽ đủ mọi thanh của hai phương (mỗi thanh lùi vào c so với mép móng); mỗi phương có một thanh đại diện vẽ đậm "
          "kèm ghi chú `[1] n1 Ø12 a150`, `[2] n2 Ø12 a200` với n1, n2 do chương trình tính.",
          "Trục định vị nét chấm gạch có vòng tròn ký hiệu: trục 1 (đứng, ở cả hai hình), trục A (ngang, ở mặt bằng).",
          "Kích thước mặt cắt: A; chuỗi t, h1, (H − h1) và tổng H. Kích thước mặt bằng: chuỗi (A − bc)/2, bc, (A − bc)/2 và tổng A; tương tự theo phương B.",
          "Tên hai hình đặt dưới mỗi hình. `WorldBounds` phải bao cả hai hình để Zoom Extents thấy toàn bộ bản vẽ."])
para("h2", "Yêu cầu về mô hình")
bullets(["Lớp `Footing` có hàm tĩnh `BarOffsets(length, cover, spacing)` trả về vị trí các thanh tính từ tâm: "
         "n = ⌈(L − 2c)/s⌉ + 1 (làm tròn lên để bước thực tế không vượt bước thiết kế), bước thực tế s′ = (L − 2c)/(n − 1), vị trí −L/2 + c + i·s′.",
         "Các hàm `SectionOutline()`, `SectionVisibleEdge()`, `StubCut()`, `LeanSection()`, `XBarOffsets()`, `YBarOffsets()`, `StarterBar(side)`, `TieLevels()`, `Validate()`.",
         "Mặt bằng được khai báo trong hệ tọa độ riêng (gốc tại tâm cột) rồi **tịnh tiến** xuống dưới mặt cắt bằng một hàm `T(x, y)`; không cộng tay từng tọa độ.",
         "Khung “Thống kê và kiểm tra” in: số thanh, bước thực tế, chiều dài một thanh của từng phương; khối lượng thép đáy (0,006165·Ø² kg/m); "
         "thể tích bê tông móng V = A·B·h1 + (H − h1)/6·[A·B + (A + a′)(B + b′) + a′·b′] với a′ = bc + 100, b′ = hc + 100; thể tích bê tông lót."])
figure("b2_macdinh.png", 13.5, "Bài 2 – kết quả với số liệu mẫu (A × B = 2000 × 1600).")
para("h2", "Sản phẩm và thang điểm (4 điểm)")
table([["Tiêu chí", "Điểm"],
       ["Mặt cắt: đa giác 10 đỉnh, bê tông lót, cắt lìa cổ cột, thép đáy hai lớp đúng cao độ, thép chờ và đai cột", "1,25"],
       ["Mặt bằng: tịnh tiến đúng, nét đứt bê tông lót, gờ vát, lưới thép đủ số thanh, cột che lưới", "1,25"],
       ["Trục, kích thước, ghi chú, tên hình đầy đủ; hai hình thẳng hàng; Zoom Extents thấy toàn bộ", "0,75"],
       ["Hàm BarOffsets đúng; thống kê số thanh, khối lượng thép, thể tích bê tông đúng", "0,75"]], [7700, 1200])

# ============================================================================ BÀI 3
para("h1", "Bài 3. Mặt cắt ngang cọc khoan nhồi tiết diện tròn")
para("para", "Vẽ mặt cắt ngang cọc khoan nhồi đường kính D. Từ ngoài vào trong: bê tông bảo vệ c → đai xoắn → thép chủ → đai gia cường (vòng định vị lồng thép) "
             "→ ống siêu âm. Gốc tọa độ đặt tại **tâm cọc**.")
figure("b3_thamso.png", 13.5, "Bài 3 – sơ đồ tham số của lớp `BoredPile`: thanh số 0 ở đỉnh, đánh số theo chiều kim đồng hồ.")
table([["Ký hiệu", "Thuộc tính", "Ý nghĩa", "Giá trị mẫu", "Số liệu cá nhân"],
       ["D", "D", "đường kính cọc", "1000", "800 + 200·(a mod 3)"],
       ["c", "Cover", "lớp bảo vệ (tới mép ngoài đai xoắn)", "75", "75"],
       ["n, Ø", "MainCount, MainDia", "thép chủ [1]", "16Ø22", "n = 12 + 2·(b mod 4); Ø22"],
       ["Øđ", "SpiralDia, SpiralPitch", "đai xoắn [2]", "Ø10 a200", "Ø10 a200"],
       ["Øg", "RingDia, RingSpacing", "đai gia cường [3], nằm trong thép chủ", "Ø16 a2000", "Ø16 a2000"],
       ["Do", "TubeCount, TubeDia", "ống siêu âm [4] (thành ống dày 3)", "3 ống D60", "3 ống D60"],
       ["Rđ", "SpiralRadius", "bán kính đường tâm đai xoắn = D/2 − c − Øđ/2", "420", "tính"],
       ["Rt", "CageRadius", "bán kính qua tâm thép chủ = D/2 − c − Øđ − Ø/2", "404", "tính"],
       ["Rg", "RingRadius", "bán kính đường tâm đai gia cường = Rt − Ø/2 − Øg/2", "385", "tính"],
       ["Ro", "TubeRadius", "bán kính qua tâm ống = Rt − Ø/2 − Øg − Do/2", "347", "tính"]],
      [800, 2100, 3100, 1100, 1800])
para("h2", "Yêu cầu về hình vẽ")
numbered(["Đường tròn cọc tô ký hiệu bê tông, viền nét đậm; hai trục đối xứng nét chấm gạch vươn ra ngoài đường tròn.",
          "Đai xoắn: đường tròn bán kính Rđ và một **cung nối chồng** (từ 100° đến 150°) lệch vào trong 1,2·Øđ, vẽ bằng đường gấp khúc 24 đoạn.",
          "Đai gia cường: đường tròn bán kính Rg (màu khác đai xoắn).",
          "Thép chủ: n thanh chia đều theo góc, **θᵢ = 90° − i·360°/n**, tâm Pᵢ = (Rt·cos θᵢ; Rt·sin θᵢ).",
          "Ống siêu âm: chia đều, ống đầu tiên ở góc 90°; mỗi ống là hai đường tròn đồng tâm, lòng ống để trắng (che ký hiệu bê tông).",
          "Kích thước: D (phía dưới); phía trên là c và (D − 2c). Điểm gióng của hai kích thước phía trên lấy trên đường tròn cọc để đường gióng không xuyên qua bê tông.",
          "Bốn ghi chú [1] – [4] xếp thẳng hàng bên phải, cách đều theo phương đứng, nằm ngoài đường tròn ở mọi mức zoom.",
          "Tên hình “MẶT CẮT NGANG CỌC KHOAN NHỒI D…” và một dòng thông số: c, hàm lượng thép μ, khoảng hở s₀."])
para("h2", "Yêu cầu về mô hình")
bullets(["Lớp `BoredPile` có hàm tĩnh `Polar(r, angleDeg)` và `Arc(r, a0, a1, segments)`; các hàm `BarAngle(i)`, `BarCenters()`, `TubeCenters()`, `Validate()`.",
         "Khoảng hở thông thủy giữa hai thanh kề nhau tính theo dây cung: **s₀ = 2·Rt·sin(180°/n) − Ø**; yêu cầu s₀ ≥ 100 mm.",
         "Hàm lượng thép μ = n·(πØ²/4)/(πD²/4)·100 %; khối lượng thép chủ trên 1 m dài cọc.",
         "Khung “Tọa độ và kiểm tra” in Rt, Δθ, tọa độ 5 thanh đầu, s₀, μ và kết luận. **Nếu số liệu cá nhân không đạt s₀ ≥ 100**, giảm n từng 2 thanh "
         "đến khi đạt, ghi lại cả hai trường hợp trong báo cáo."])
figure("b3_macdinh.png", 12.5, "Bài 3 – kết quả với số liệu mẫu (D = 1000, 16Ø22).")
para("h2", "Sản phẩm và thang điểm (3 điểm)")
table([["Tiêu chí", "Điểm"],
       ["Bốn bán kính Rđ, Rt, Rg, Ro tính đúng từ tham số; các đường tròn đúng thứ tự lớp", "0,75"],
       ["Thép chủ và ống siêu âm chia đều đúng góc, viết bằng hàm tọa độ cực; cung nối chồng của đai", "1,0"],
       ["Kích thước, bốn ghi chú thẳng hàng, tên hình, dòng thông số", "0,75"],
       ["Khung kiểm tra đúng s₀, μ; xử lý trường hợp không đạt", "0,5"]], [7700, 1200])

para("h1", "Nộp bài")
para("para", "Nộp trên LMS (lms.huce.edu.vn) một tệp `OnTap2D_MSSV.zip` gồm: ba thư mục project đã xóa `bin/`, `obj/`, `.vs/`; ba ảnh PNG xuất bằng nút "
             "“Xuất ảnh PNG…” với **số liệu cá nhân**; một tệp PDF một trang ghi số liệu cá nhân và các giá trị tính tay: Bài 1 – a, s₀ hai hàng; "
             "Bài 2 – n1, n2, bước thực tế; Bài 3 – Rt, tọa độ P₀, P₁, P₂, s₀, μ. Giá trị tính tay phải khớp với khung kiểm tra của chương trình.")
finish("DeBai_OnTap2D_3Bai.docx")
