# THỐNG KÊ VIỆC CÒN THIẾU – BTL ĐỀ 1: ETABS (LÀM CHUNG & NỘP CHUNG)

**Cập nhật:** 26/12/2026  
**Căn cứ:** `btl_thinh_khuyen_tuyen/tai_lieu/BÀI TẬP LỚN/BTL MiniProject - De bai_1.docx` + hiện trạng thực tế của repo `btl_thinh_khuyen_tuyen`.  
**Thay đổi mới từ giảng viên:** Nhóm 3 người (**Thịnh – Khuyến – Tuyến**) **làm chung và nộp chung 1 bộ sản phẩm**.  
*(Lưu ý: Khi vấn đáp 7–10 phút không dùng AI, mỗi thành viên vẫn phải tự giải thích được toàn bộ báo cáo và mã nguồn đã nộp.)*

---

## 1. Tổng quan trạng thái 5 sản phẩm nộp (Mục 7 Đề bài)

| # | Sản phẩm yêu cầu | Tình trạng hiện tại | Mức độ thiếu |
|:-:|---|---|:-:|
| 1 | **Báo cáo PDF** (Chương 1 ≤ 2 trang + Chương 2–4: 5–8 trang) | Chưa có file nào | **Thiếu toàn bộ** |
| 2 | **Sơ đồ kiến trúc `.drawio`** (tổng thể + chi tiết A–F) | Chưa có (3 file `.drawio` trong repo là file mẫu ở `tai_lieu/`) | **Thiếu toàn bộ** |
| 3 | **Mã nguồn chương trình WPF/C#** (build & chạy offline) | **Đã xong phần chức năng** (build `0 Warning, 0 Error`; `128 đạt, 0 lỗi`; đủ Minh họa đặc trưng B + 3 chủ đề A, C, D) | **Còn thiếu header SV, test thực tế & dọn gói** |
| 4 | **Video quay màn hình 3–5 phút** (ETABS thật + app WPF) | Chưa có file nào | **Thiếu toàn bộ** |
| 5 | **Nhật ký AI** (phụ lục báo cáo, bảng 6 cột + các prompt chính) | Chưa có file `AI_LOG.md` hay phụ lục | **Thiếu toàn bộ** |
| + | **Mô hình thử ETABS** (`.EDB`, `.e2k`, `chuyenvi.csv`, 4 file 5/10/20/40 tầng) | **Đã hoàn thành đầy đủ** (5 mô hình `3/5/10/20/40` tầng `.EDB`/`.e2k` đã chạy, 5 bảng Excel `output/`, `chuyenvi.csv` tải `WX` khớp **80/80 nút**, `unmatched = 0`) | **Đã xong** |

---

## 2. Việc cần chốt ngay trước khi làm tiếp

- [ ] **Chốt hạn nộp trên LMS** và **quy tắc đặt tên file nén nộp chung** theo thông báo mới của thầy Hải (đề gốc ghi `MSSV_HoTen_De1.zip` cho nộp riêng).
- [ ] **Chốt danh sách thông tin nhóm** để điền đồng bộ vào báo cáo, bìa, và header mã nguồn:
  - SV1 – Thịnh: Họ tên / MSSV / Lớp
  - SV2 – Khuyến: Họ tên / MSSV / Lớp
  - SV3 – Tuyến: Họ tên / MSSV / Lớp
- [ ] **Chốt phiên bản mã nguồn dùng để nộp:** Repo hiện tại đang ở bản `128` kiểm thử (commit `7f46c4e`, đã đủ yêu cầu tối thiểu của đề). Kiểm tra xem nhóm có bản mới hơn (`214` test như file `02_ChiaCongViec_...` nhắc tới) ở máy/thư mục khác không; nếu không thì chốt dùng bản hiện tại để thống nhất công thức, sơ đồ và báo cáo.

---

## 3. Danh sách chi tiết các việc còn thiếu

### 3.1. Mô hình ETABS & dữ liệu thực nghiệm (Làm trước tiên)
*(Khảo sát B5, E3 và nạp chuyển vị thật vào chương trình WPF đều phụ thuộc bước này.)*

- [x] Hoàn thiện mô hình nhà 3 tầng, lưới 3×4 nhịp (`NhaBaTang_Luoi3x4.EDB`):
  - [x] Chốt liên kết chân cột (**ngàm** chặn `UX, UY, UZ, RX, RY, RZ`) — cần ghi thống nhất vào báo cáo.
  - [x] Chốt mác bê tông (**B25**) — cần ghi thống nhất vào báo cáo.
  - [x] Thêm **1 tải ngang theo phương X (`WX`)** để hình biến dạng có chuyển vị ngang rõ rệt.
  - [x] Chạy phân tích (Run Analysis — 0 negative eigenvalues), lưu `.EDB` và **xuất lại `.e2k`**.
- [x] Xuất bảng chuyển vị nút từ ETABS (`Etabs/output/batang.xlsx`, tải `WX`) → tạo file **`btl_thinh_khuyen_tuyen/Etabs/chuyenvi.csv`** đúng tiêu đề:  
  `X,Y,Z,Ux (mm),Uy (mm),Uz (mm)` (80 nút, tọa độ mét, `max|Ux| = 17.246 mm`, chân cột `Z=0` bằng `0`).
- [x] Kiểm chứng nạp `chuyenvi.csv` qua `DisplacementField.LoadCsv` với mô hình 3×4×3 của app WPF: khớp **80/80 nút**, `unmatched = 0`, `IsSynthetic = false`, round-trip sai số `0` *(khi quay video / chụp Chương 3 mở app bấm **Nạp CSV…** để chụp hình giao diện)*.
- [x] Tạo thêm **4 mô hình 5, 10, 20, 40 tầng** (`Nha05/10/20/40Tang_Luoi3x4.EDB` & `.e2k`, đã Run Analysis & xuất Excel `output/`; tổng phần tử lần lượt: `315 / 630 / 1.260 / 2.520`) để đo hiệu năng ở mục **E3**.
- [x] Copy đầy đủ các file đầu ra (`.EDB`, `.e2k`, `output/*.xlsx`, `chuyenvi.csv`) vào `btl_thinh_khuyen_tuyen/Etabs/`.

### 3.2. Khảo sát thực nghiệm ETABS đủ 6 chủ đề A–F & câu hỏi riêng Đề 1
*(Vì nộp chung, 3 người có thể chia nhau khảo sát, mỗi người 2 chủ đề rồi ghép chung vào Chương 2 — không cần chụp lặp 3 bộ. Mọi mục đều phải có ảnh tự chụp, ghi rõ **[Dữ kiện]** / **[Suy luận]** + căn cứ, và liên hệ kiến thức môn học; không bịa số.)*

- [ ] **Chủ đề A – Kiến trúc & mô hình dữ liệu:**
  - [ ] **A1:** Chụp menu chính, menu *Tools*; tra tài liệu CSI OAPI (chính thức) về API/plugin.
  - [ ] **A2, A4:** Mở `.e2k`, chụp các khối `$ POINT COORDINATES`, `$ LINE CONNECTIVITIES`, `$ AREA CONNECTIVITIES`, `$ FRAME SECTIONS`, `$ LINE ASSIGNS`, `$ AREA ASSIGNS` (trả lời rõ cách lưu phần tử thanh/vỏ và gán tiết diện).
  - [ ] **A3:** Mở song song Plan & 3D, đổi tiết diện 1 dầm, chụp trước và sau.
  - [ ] **A5:** Ghi dung lượng file trước/sau khi chạy phân tích; copy riêng `.EDB` sang thư mục khác mở kiểm tra còn kết quả không; lập bảng so sánh `.EDB` vs `.e2k`.
- [ ] **Chủ đề B – Lõi đồ họa & đường ống đồ họa:**
  - [ ] **B1:** Chụp *Options > Graphics Mode*, so sánh *Standard* và *DirectX*.
  - [ ] **B2:** Chụp các chế độ hiển thị trong ETABS; lập bảng khác nhau ở giai đoạn nào của graphics pipeline.
  - [ ] **B3:** Kiểm tra tùy chọn ánh sáng, đổ bóng, trong suốt (nếu không có ghi rõ không thấy trong phiên bản đang dùng).
  - [ ] **B4:** Chụp trước/sau khi bật **Extrude View** và giải thích cách dựng tiết diện thật từ phần tử thanh.
  - [ ] **B5:** Chụp **contour ứng suất/chuyển vị** trên sàn kèm thang màu; phóng to nhận xét chuyển màu mượt (nội suy) hay theo bậc.
- [ ] **Chủ đề C – Điều hướng & camera:**
  - [ ] **C1:** Xoay (Orbit) khi không chọn và khi chọn 1 cột; lăn chuột zoom tại góc màn hình xem điểm dưới con trỏ có đứng yên không.
  - [ ] **C2:** Kiểm tra xem ETABS có ViewCube, navigation wheel, Walk mode không.
  - [ ] **C3:** Chụp cùng góc nhìn ở phối cảnh vs song song, ghi giá trị *Aperture*.
  - [ ] **C4:** Thử *Restore Full View*; trình bày công thức *Zoom Extents*.
  - [ ] **C5:** Chụp Plan, Elevation, 3D và ghi rõ phép chiếu của từng view.
  - [ ] **C6:** Mở *Set Display Options*, bật/tắt 2–3 tùy chọn và chụp minh chứng.
  - [ ] **C7:** Đặt **Set Limits** X cắt ngang **giữa một nhịp** → xác nhận ETABS lọc cả đối tượng hay cắt đôi hình học.
- [ ] **Chủ đề D – Chọn đối tượng, bắt điểm & tương tác:**
  - [ ] **D1:** `Ctrl + click` tại vị trí nhiều phần tử chồng nhau.
  - [ ] **D2:** Vẽ 1 dầm, ghi chuỗi sự kiện thao tác; kiểm tra nhập tọa độ/chiều dài.
  - [ ] **D3:** Quét cùng 1 vùng theo 2 chiều (trái→phải vs phải→trái), ghi số đối tượng chọn được.
  - [ ] **D4:** Chọn theo mặt phẳng tọa độ và chọn theo thuộc tính/tiết diện.
  - [ ] **D5:** Chụp ký hiệu bắt điểm ở nút lưới và hộp thoại *Snap Options*.
- [ ] **Chủ đề E – Hiệu năng & dữ liệu lớn:**
  - [ ] **E1:** Giải thích instancing, LOD, frustum culling, BVH, batching (nhận định về ETABS ghi rõ `[Suy luận]` + căn cứ).
  - [ ] **E2:** Chụp menu *File > Export* và *Import* (IFC, DWG/DXF, `.e2k`…).
  - [ ] **E3:** Đo thời gian làm mới view trên 4 file **5 / 10 / 20 / 40 tầng** (giữ nguyên cửa sổ & góc nhìn, đo cả Wireframe và Extrude, mỗi mức 5 lần, ghi rõ cấu hình CPU/GPU/RAM/độ phân giải):

  | Số tầng | Số phần tử | Wireframe TB 5 lần (ms) | Extrude TB 5 lần (ms) |
  |:-:|:-:|:-:|:-:|
  | 5 | 315 | | |
  | 10 | 630 | | |
  | 20 | 1.260 | | |
  | 40 | 2.520 | | |

- [ ] **Chủ đề F – Sinh bản vẽ 2D từ mô hình 3D:**
  - [ ] **F1:** Chụp Plan và Elevation; nhận xét nét cắt, nét thấy, nét khuất, hatch.
  - [ ] **F2:** Bật nhãn tiết diện, đổi tiết diện 1 thanh, kiểm tra nhãn có tự cập nhật không.
  - [ ] **F3:** Xuất DXF, sửa mô hình trong ETABS, mở lại DXF cũ để chứng minh bản vẽ xuất ra có tự cập nhật hay không.
  - [ ] **F4:** Chụp Plan Story 2; tạo thêm *Reference Plane* ở giữa tầng rồi chụp Plan tại đó (trả lời câu hỏi hiển thị theo cao độ tầng hay mặt phẳng cắt hình học).
  - [ ] **F5:** Chụp Elevation theo 2 trục khác phương.
  - [ ] **F6:** Xuất *File > Export > .DXF/.DWG File*, mở bằng AutoCAD và so sánh với bản vẽ triển khai kết cấu.

### 3.3. Hoàn thiện mã nguồn WPF/C# (Sắp xong — chỉ còn phần hoàn thiện & đóng gói)
- [ ] Thay placeholder **`[ĐIỀN HỌ TÊN – MSSV]`** ở **23 file `.cs`** bằng thông tin đầy đủ của nhóm (12 file trong `Core`, 9 file trong `btl_thinh_khuyen_tuyen`, 2 file trong `Tests`).
- [ ] Bổ sung header học phần, giảng viên, nhóm sinh viên và dòng `// AI-assisted:` cho 3 file còn thiếu:
  - `btl_thinh_khuyen_tuyen/App.xaml.cs`
  - `btl_thinh_khuyen_tuyen/AssemblyInfo.cs`
  - `btl_thinh_khuyen_tuyen/MainWindow.xaml`
  - Và bổ sung dòng thông tin sinh viên vào các file kế thừa từ Lab 12–14 (`Elements.cs`, `Sections.cs`, `StructuralModel.cs`, `Commands.cs`, `EarClipper.cs`, `Extruder.cs`, `MeshData.cs`, `Vec3.cs`, `OrbitCamera.cs`, `Picking.cs`, `Program.cs`).
- [ ] Chạy hết **9 mục tự kiểm tra** trong `README.md` trên máy thật + chụp ảnh màn hình chương trình cho Chương 3 báo cáo.
- [ ] Sửa lại thông tin Git của repo (hiện commit gần nhất đang ghi `Ten Cua Ban <email@cuaban.com>`):
  ```powershell
  git config user.name "<Tên thật>"
  git config user.email "<Email thật>"
  ```
- [ ] Kiểm tra offline & build sạch: copy solution sang thư mục khác, xóa `bin/`, `obj/`, `.vs/`, **ngắt mạng**, build bản **Release** và chạy thử cả app lẫn `dotnet run --project btl_thinh_khuyen_tuyen.Tests`.
- [ ] *(Tùy chọn mở rộng – không bắt buộc vì đã đủ 3 chủ đề A, C, D + Minh họa đặc trưng B)*: nếu còn thời gian có thể thêm mục đo FPS 5.000–20.000 cấu kiện (chủ đề E) hoặc thêm chế độ hiển thị (chủ đề B) để làm bài sâu hơn.

### 3.4. Sơ đồ kiến trúc (`.drawio` + ảnh PNG chèn báo cáo)
- [ ] **Sơ đồ kiến trúc tổng thể ETABS** (`.drawio`): gồm các khối giao diện, cơ sở dữ liệu mô hình, sinh hình học, lõi đồ họa, bộ giải, nhập/xuất, API; mũi tên ghi rõ dữ liệu đi qua; khối suy luận vẽ viền nét đứt kèm chú thích.
- [ ] **Sơ đồ chi tiết theo các chủ đề A–F** (`.drawio`):
  - [ ] Đường ống đồ họa từ phần tử thanh/vỏ đến pixel (kèm vị trí biến dạng, Extrude, tô màu).
  - [ ] Chuỗi sự kiện chọn đối tượng (ray casting / Window / Crossing) và bắt điểm 2D.
  - [ ] Sơ đồ lớp (Class Diagram) của chương trình minh họa WPF/C# khớp với code thật.
  - [ ] Sơ đồ bổ sung cho các chủ đề còn lại (camera/ma trận biến đổi, dữ liệu `.EDB`/`.e2k`, chiếu 2D).
- [ ] Xuất ảnh PNG rõ nét từ các sơ đồ trên để chèn vào báo cáo và kiểm tra mở lại file `.drawio` không lỗi.

### 3.5. Báo cáo PDF & Phụ lục Nhật ký AI
- [ ] **Chương 1 – Giới thiệu phần mềm (≤ 2 trang):**
  - [ ] CSI và ETABS là gì, ứng dụng trong xây dựng.
  - [ ] Phiên bản đang dùng + **ảnh chụp *Help > About*** + ghi đúng loại giấy phép hiển thị.
  - [ ] Mô tả mô hình thử 3 tầng 3×4 nhịp, 1 ảnh 3D tổng thể, bảng thống kê số phần tử (60 cột, 93 dầm, 36 sàn = 189 cấu kiện).
- [ ] **Chương 2 – Phân tích 6 chủ đề A–F (khoảng 4–4,5 trang):**
  - [ ] Tổng hợp từ mục 3.2 ở trên, trả lời đủ cả câu hỏi chung (Mục 2 đề) và câu hỏi riêng Đề 1 (Mục 4 đề).
  - [ ] Mọi khẳng định gắn nhãn rõ `[Dữ kiện]` hoặc `[Suy luận]` + căn cứ.
- [ ] **Chương 3 – Chương trình minh họa WPF/C# (khoảng 2–2,5 trang):**
  - [ ] Trình bày kiến trúc 2 project (`Core` + `WPF`), sơ đồ lớp, công thức toán đồ họa (biến dạng `P = P₀ + k·u`, thang màu `t = |u|/|u|max`, đùn tiết diện, ma trận chiếu, Orbit/Zoom/Zoom Extents/đổi phép chiếu, Möller–Trumbore, Liang–Barsky, bắt điểm lưới).
  - [ ] Ảnh chụp giao diện chương trình minh họa các chức năng đã làm.
  - [ ] Bảng **Cơ chế – File – Hàm** (dùng đúng bảng đã đối chiếu ở Mục 5 bên dưới).
- [ ] **Chương 4 – Đánh giá & đối chiếu (khoảng 1 trang):**
  - [ ] So sánh ETABS thật vs chương trình minh họa (những gì đã tái hiện được và giới hạn đã biết: chuyển vị tuyến tính giữa 2 nút, khung phẳng, số liệu mô phỏng nếu chưa nạp CSV thật, chưa tối ưu dữ liệu lớn).
- [ ] **Trích dẫn & định dạng:**
  - [ ] Tổng độ dài: Chương 1 ≤ 2 trang; Chương 2–4 trong khoảng **5–8 trang**.
  - [ ] Mọi hình có đánh số, chú thích và được nhắc trong văn bản.
  - [ ] Mở lại kiểm tra từng link trích dẫn (tuyệt đối không để nguồn bịa).
  - [ ] Xuất ra **PDF**, đọc soát lỗi chính tả/tràn lề/vỡ bảng.
- [ ] **Phụ lục – Nhật ký AI (`AI_LOG` ghép cuối báo cáo):**
  - [ ] Lập bảng đúng 6 cột theo Mục 6 đề bài: `Ngày | Công cụ | Mục đích | Câu hỏi chính (tóm tắt) | Kết quả dùng vào đâu | Đã kiểm chứng/sửa gì`.
  - [ ] Ghi đầy đủ các lượt dùng AI đã làm (tạo code WPF ngày 21/12/2026, dựng mô hình ETABS, cập nhật tài liệu, hỗ trợ viết báo cáo/sơ đồ nếu có).
  - [ ] Đính kèm **nguyên văn các prompt chính** đã dùng để sinh mã/nội dung, ghi rõ phần giữ lại và phần nhóm tự kiểm chứng/sửa.

### 3.6. Video demo 3–5 phút
- [ ] Quay 1 video màn hình chung (độ dài **3–5 phút**, rõ chữ, âm thanh nghe rõ):
  - [ ] `0:00–0:20`: Giới thiệu nhóm (họ tên, MSSV 3 thành viên) và Đề 1 – ETABS.
  - [ ] `0:20–1:40`: Thao tác trên **ETABS thật**: Extrude View, Set Limits, biến dạng/contour, khung chọn 2 chiều (Window/Crossing), bắt điểm nút lưới.
  - [ ] `1:40–2:40`: Chạy **chương trình WPF** – Minh họa đặc trưng: Biến dạng khung phẳng với Slider `k`, nạp CSV (nếu có), bật bản đồ màu chuyển vị + thang màu.
  - [ ] `2:40–3:30`: Chạy **chương trình WPF** – Chủ đề A: đổi tiết diện B×H (đơn và hàng loạt), thấy 2D & 3D cùng cập nhật, Ctrl+Z hoàn tác; vẽ dầm trên mặt bằng 2D.
  - [ ] `3:30–4:30`: Chạy **chương trình WPF** – Chủ đề C & D: xoay quanh vùng chọn, zoom tại con trỏ, Zoom Extents, đổi phối cảnh/trực giao, Set Limits, nhấp chọn + Window/Crossing + bắt điểm lưới 2D.
- [ ] Kiểm tra lại video sau khi xuất (không lỗi tiếng, không quá 5 phút).

### 3.7. Kiểm tra trước khi nén & nộp LMS
- [ ] Xóa sạch `bin/`, `obj/`, `.vs/` trước khi nén.
- [ ] **Không nén kèm** thư mục `btl_thinh_khuyen_tuyen/tai_lieu/` (tài liệu bài giảng rất nặng) và các file quản lý công việc nội bộ (`02_ChiaCongViec_BTL_De1_ETABS.md`, `03_ViecConThieu_NopChung.md`).
  *(Chú ý: nếu bỏ `tai_lieu/` ra khỏi gói nộp thì kiểm tra lại build vẫn 0 lỗi vì `.csproj` chỉ có lệnh Remove thư mục này.)*
- [ ] Gói nộp `.zip` chứa đủ:
  1. Báo cáo `.pdf` (đã gồm Chương 1 chung + Chương 2–4 + Phụ lục Nhật ký AI).
  2. File `.drawio` (sơ đồ tổng thể + sơ đồ chi tiết).
  3. Thư mục mã nguồn solution WPF/C# sạch.
  4. Video demo `.mp4` (3–5 phút).
  5. *(Khuyến nghị thêm)* `chuyenvi.csv` mẫu để giảng viên bấm *Nạp CSV…* test ngay nếu cần.
- [ ] Giải nén file `.zip` vừa tạo sang một thư mục mới, mở bằng Visual Studio, **tắt mạng**, build và chạy thử.
- [ ] Nộp lên LMS, sau đó **tải lại file từ LMS** và mở thử để chắc chắn không lỗi upload.

---

## 4. Gợi ý chia việc nhanh cho 3 người (khi nộp chung 1 bộ)

| Thành viên | Phần phụ trách chính | Đầu ra giao cho nhóm |
|---|---|---|
| **SV1 – Thịnh** | Hoàn thiện mô hình ETABS + xuất `.e2k`, `chuyenvi.csv`, 4 file 5/10/20/40 tầng; Khảo sát **E & F** (gồm bảng đo E3); Hoàn thiện header/build/test mã nguồn WPF + đóng gói zip | File ETABS & `chuyenvi.csv`; ảnh & mục E–F; code sạch chạy offline |
| **SV2 – Khuyến** | Viết **Chương 1** (≤ 2 trang); Khảo sát **A & B**; Biên tập tổng hợp **Chương 2–4** + xuất **PDF** + gom **Nhật ký AI** | `BaoCao_De1_ETABS.pdf` + phụ lục Nhật ký AI |
| **SV3 – Tuyến** | Vẽ toàn bộ file **`.drawio`** (tổng thể + chi tiết A–F + sơ đồ lớp) và xuất PNG; Khảo sát **C & D**; Quay & ghép **Video 3–5 phút** | File `.drawio` + PNG; ảnh & mục C–D; `Video_Demo.mp4` |

*(Cả 3 người cùng đọc chéo lại báo cáo, kiểm tra link trích dẫn và luyện vấn đáp chung trước ngày nộp.)*

---

## 5. Chuẩn bị vấn đáp (2,0 điểm cá nhân – 7–10 phút, không dùng AI)

### Bảng "Cơ chế – File – Hàm" (khớp đúng code thực tế hiện có trong repo)

| Mã | Cơ chế | File trong repo | Hàm / Thành phần chính |
|:-:|---|---|---|
| **DT1** | Biến dạng khung phẳng `P = P₀ + k·u` | `Core/Analysis/DisplacementField.cs`, `Core/Analysis/FramePlane.cs`, `DeformScene.cs` | `Deformed`, `DeformScene.Build` |
| **DT2** | Tô màu theo độ lớn chuyển vị `\|u\|` | `Core/Analysis/ColorMap.cs`, `DeformScene.cs` | `Normalize`, `VertexParameter`, `Rainbow` |
| **A-1** | Lớp cấu kiện & đùn tiết diện | `Core/Model/Elements.cs`, `Core/Geometry/Extruder.cs` | `BuildMesh`, `LocalAxes`, `Extrude` |
| **A-2** | Đổi tiết diện (đơn/hàng loạt), đồng bộ 2D & 3D + Undo | `Core/Commands/Commands.cs`, `Core/Commands/BatchCommand.cs`, `MainWindow.xaml.cs` | `ChangeSectionCommand`, `RefreshAll` |
| **C-1** | Xoay quanh tâm vùng chọn (Orbit) | `Core/Interaction/CameraTools.cs` | `OrbitAbout` |
| **C-2** | Zoom tại con trỏ chuột | `Core/Interaction/CameraTools.cs`, `Core/Interaction/OrbitCamera.cs` | `ZoomAtCursor`, `ZoomAt` |
| **C-3** | Zoom toàn bộ (Zoom Extents) | `Core/Interaction/OrbitCamera.cs` | `ZoomExtents` |
| **C-4** | Đổi phép chiếu phối cảnh ↔ trực giao | `Core/Interaction/CameraTools.cs` | `SetProjection` |
| **D-1** | Nhấp chọn bằng tia (Ray–Triangle) | `Core/Interaction/Picking.cs`, `Core/Interaction/CameraTools.cs` | `HitTriangle`, `PickHit` |
| **D-2** | Bảng thuộc tính & tô sáng | `MainWindow.Actions.cs`, `SceneBuilder.cs` | `UpdateProperties` |
| **D-3** | Khung chọn Window / Crossing | `Core/Interaction/SelectionBox.cs` | `Test`, `SegmentHitsRect` |
| **D-4** | Bắt điểm nút lưới trên mặt bằng 2D | `Core/Interaction/Picking.cs`, `PlanView.cs` | `SnapToGrid`, `SnapPixels` |
| **Limits** | Lọc hiển thị Set Limits (không cắt hình) | `Core/Display/ViewLimits.cs` | `ViewLimits` |

### Tập sửa nhỏ nhanh trên máy khi tắt AI (cả 3 người đều nên thử)
- [ ] Đổi bán kính bắt điểm 15 → 30 px: `btl_thinh_khuyen_tuyen/PlanView.cs` (`SnapPixels`).
- [ ] Đổi khoảng giá trị thanh trượt `k` (0..200 → 0..500): `btl_thinh_khuyen_tuyen/MainWindow.Panels.cs` (`_slK`).
- [ ] Đổi thang màu chuyển vị: `btl_thinh_khuyen_tuyen.Core/Analysis/ColorMap.cs`.
- [ ] Đổi kích thước nhà mẫu 3×4 → 4×4 nhịp: `btl_thinh_khuyen_tuyen.Core/Model/ModelFactory.cs` (`CreateHouse3x4`).
