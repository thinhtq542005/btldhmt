# THỐNG KÊ VIỆC CÒN THIẾU – BTL ĐỀ 1: ETABS (LÀM & NỘP CÁ NHÂN)

**Cập nhật:** 27/12/2026  
**Căn cứ:** `BTL MiniProject - De bai_1.docx` (Mục 1, 2, 4, 6, 7) + hiện trạng thực tế của repo `btl_thinh_khuyen_tuyen`.  
**Sinh viên thực hiện:** Từ Quang Thịnh – MSSV: `0313068` – Lớp: `68TH1`  
**Hình thức thực hiện:** **Nộp bài cá nhân** (`0313068_TuQuangThinh_De1.zip`). Theo đúng đề gốc:
- **Phần chung của nhóm** *(điều kiện để bài cá nhân được chấm, không có điểm riêng)*: Mô hình thử ETABS 3 tầng 3×4 nhịp *(đã xong)*, **Chương 1 chung** (≤ 2 trang) và **Sơ đồ kiến trúc tổng thể** (`.drawio`) — hiện **chưa có**, cần tự làm hoặc phối hợp với nhóm để hoàn thiện.
- **Phần cá nhân** *(tự thực hiện 100%, không sao chép ảnh chụp, số liệu đo, báo cáo hay mã của thành viên khác)*: Khảo sát 6 chủ đề A–F, sơ đồ chi tiết A–F + Class Diagram, Chương 2–4, chương trình WPF/C#, video 3–5 phút, phụ lục Nhật ký AI và vấn đáp cá nhân 7–10 phút (không dùng AI).

---

## 1. Tổng quan trạng thái 5 sản phẩm nộp (Mục 7 Đề bài)

| # | Sản phẩm yêu cầu | Tình trạng hiện tại | Mức độ thiếu |
|:-:|---|---|:-:|
| 1 | **Báo cáo PDF** (Ch. 1 chung ≤ 2 trang + Ch. 2–4 cá nhân: 5–8 trang) | Đã dựng xong bản nháp Word chuẩn HUCE (`BaoCao_0313068_TuQuangThinh_De1_NHAP.docx`, đủ Ch. 3–4 từ code thật) | **Còn chèn ảnh tự chụp, điền số đo A5/D3/E3 & xuất PDF** |
| 2 | **Sơ đồ kiến trúc `.drawio`** (sơ đồ tổng thể chung + sơ đồ chi tiết A–F & Class Diagram cá nhân) | **Đã tạo xong 2 tệp `.drawio` chuẩn XML** (`so_do/01_KienTrucTongThe_ETABS.drawio` & `so_do/02_SoDoChiTiet_CaNhan.drawio` 7 tab) | **Còn mở kiểm tra & xuất PNG chèn báo cáo** |
| 3 | **Mã nguồn chương trình WPF/C#** (build & chạy offline) | **Đã xong code, header 51/51 file, build Release `0 Warning/0 Error`, `214/214` test đạt** | **Còn test tay 15 mục `README.md`, chụp ảnh Ch. 3 & dọn gói** |
| 4 | **Video quay màn hình 3–5 phút** (ETABS thật + app WPF) | Đã có kịch bản chi tiết từng giây trong `06_HuongDan_ChupAnh_DoE3.md`, đã cài OBS Studio | **Chưa quay video** |
| 5 | **Nhật ký AI** (phụ lục cuối báo cáo cá nhân, bảng 6 cột + prompt chính) | Đã cập nhật `AI_LOG.md` & ghép bảng Phụ lục vào `.docx` (6 dòng + 5 prompt chính) | **Còn điền các ô `[SINH VIÊN BỔ SUNG]` sau khi tự test** |
| + | **Mô hình thử ETABS** (`.EDB`, `.e2k`, `chuyenvi.csv`, 4 file 5/10/20/40 tầng) | **Đã hoàn thành đầy đủ** (5 mô hình `3/5/10/20/40` tầng `.EDB`/`.e2k` đã chạy, 5 bảng Excel `output/`, `chuyenvi.csv` tải `WX` khớp **80/80 nút**, `unmatched = 0`) | **Đã xong** |

---

## 2. Việc cần chuẩn bị ngay (Ưu tiên 0)

- [x] **Chốt thông tin cá nhân** để đặt tên file nộp `0313068_TuQuangThinh_De1.zip` và điền đồng bộ vào bìa báo cáo, video, header mã nguồn:
  - Họ và tên: **Từ Quang Thịnh** · MSSV: **0313068** · Lớp: **68TH1**
- [ ] **Theo dõi hạn nộp LMS** (khi có thông báo chính thức thì gắn mốc hoàn thành cho các mức ưu tiên bên dưới).
- [x] **Cài đặt công cụ trên máy:**
  - `[x]` Đã có đủ: **ETABS**, **Visual Studio / .NET 8 SDK**, **AutoCAD**, **Draw.io**, **OBS Studio (60 fps)** để đo hiệu năng **E3** và quay **video demo 3–5 phút**.
- [ ] **Chốt phối hợp phần chung với nhóm** (Chương 1 ≤ 2 trang + Sơ đồ kiến trúc tổng thể `.drawio`): nếu nhóm chưa làm thì chủ động làm trước rồi gửi nhóm hoặc tự hoàn thiện đầy đủ để bài cá nhân đủ điều kiện chấm.

---

## 3. Lộ trình ưu tiên các việc còn thiếu (làm theo thứ tự Ưu tiên 1 → 6)

### ĐÃ XONG: Mô hình ETABS & dữ liệu thực nghiệm
- [x] Hoàn thiện mô hình nhà 3 tầng, lưới 3×4 nhịp (`NhaBaTang_Luoi3x4.EDB`): chân cột **ngàm** (`UX, UY, UZ, RX, RY, RZ`), bê tông **B25**, tải ngang **WX**, chạy phân tích (0 negative eigenvalues), lưu `.EDB` và xuất `.e2k`.
- [x] Xuất bảng chuyển vị nút (`btl_thinh_khuyen_tuyen/Etabs/output/batang.xlsx`, tải `WX`) → tạo **`btl_thinh_khuyen_tuyen/Etabs/chuyenvi.csv`** (`X,Y,Z,Ux (mm),Uy (mm),Uz (mm)`, 80 nút, tọa độ mét, `max|Ux| = 17.246 mm`, chân cột `Z=0` bằng `0`).
- [x] Kiểm chứng nạp `chuyenvi.csv` qua `DisplacementField.LoadCsv`: khớp **80/80 nút**, `unmatched = 0`, `IsSynthetic = false`.
- [x] Tạo đủ **4 mô hình 5, 10, 20, 40 tầng** (`Nha05/10/20/40Tang_Luoi3x4.EDB` & `.e2k`, đã Run Analysis & xuất Excel `output/`; tổng phần tử: `315 / 630 / 1.260 / 2.520`) phục vụ đo hiệu năng **E3**.

---

### ƯU TIÊN 1: Khảo sát thực nghiệm ETABS đủ 6 chủ đề A–F & câu hỏi riêng Đề 1
*(Trọng số lớn nhất: **3,0 điểm Phân tích + 1,5 điểm Liên hệ môn học**; làm đầu vào cho cả sơ đồ và báo cáo. Mọi ảnh phải do chính bạn tự chụp, ghi rõ **[Dữ kiện]** / **[Suy luận]** + căn cứ; tuyệt đối không bịa số hay trích dẫn nguồn chưa mở kiểm tra.)*

- [ ] **Chủ đề A – Kiến trúc & mô hình dữ liệu:**
  - [ ] **A1:** Chụp menu chính, menu *Tools*; tra tài liệu CSI OAPI chính thức về API/plugin.
  - [ ] **A2, A4:** Mở `.e2k`, chụp các khối `$ POINT COORDINATES`, `$ LINE CONNECTIVITIES`, `$ AREA CONNECTIVITIES`, `$ FRAME SECTIONS`, `$ LINE ASSIGNS`, `$ AREA ASSIGNS` (giải thích cách lưu phần tử thanh/vỏ và gán tiết diện).
  - [ ] **A3:** Mở song song Plan & 3D, đổi tiết diện 1 dầm, chụp trước và sau.
  - [ ] **A5:** Ghi dung lượng file trước/sau khi chạy phân tích; copy riêng `.EDB` sang thư mục khác mở kiểm tra còn kết quả không; lập bảng so sánh `.EDB` vs `.e2k`.
- [ ] **Chủ đề B – Lõi đồ họa & đường ống đồ họa:**
  - [ ] **B1:** Chụp *Options > Graphics Mode*, so sánh *Standard* và *DirectX*.
  - [ ] **B2:** Chụp các chế độ hiển thị trong ETABS; lập bảng khác nhau ở giai đoạn nào của graphics pipeline.
  - [ ] **B3:** Kiểm tra tùy chọn ánh sáng, đổ bóng, trong suốt (nếu không thấy trong phiên bản đang dùng thì ghi rõ).
  - [ ] **B4:** Chụp trước/sau khi bật **Extrude View** và giải thích cách dựng tiết diện thật từ phần tử thanh.
  - [ ] **B5:** Chụp **contour ứng suất/chuyển vị** trên sàn kèm thang màu; phóng to nhận xét chuyển màu mượt (nội suy) hay theo bậc.
- [ ] **Chủ đề C – Điều hướng & camera:**
  - [ ] **C1:** Xoay (Orbit) khi không chọn và khi chọn 1 cột; lăn chuột zoom tại góc màn hình kiểm tra điểm dưới con trỏ có đứng yên không.
  - [ ] **C2:** Kiểm tra ETABS có ViewCube, navigation wheel, Walk mode hay không.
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
  - [ ] **E3:** Dùng phần mềm quay màn hình **60 fps** đo thời gian làm mới view trên 4 file **5 / 10 / 20 / 40 tầng** (giữ nguyên cửa sổ & góc nhìn, đo cả Wireframe và Extrude, mỗi mức 5 lần = 40 lượt đo; ghi rõ cấu hình CPU/GPU/RAM/độ phân giải):

  | Số tầng | Số phần tử | Wireframe TB 5 lần (ms) | Extrude TB 5 lần (ms) |
  |:-:|:-:|:-:|:-:|
  | 5 | 315 | | |
  | 10 | 630 | | |
  | 20 | 1.260 | | |
  | 40 | 2.520 | | |

- [ ] **Chủ đề F – Sinh bản vẽ 2D từ mô hình 3D:**
  - [ ] **F1:** Chụp Plan và Elevation; nhận xét nét cắt, nét thấy, nét khuất, hatch.
  - [ ] **F2:** Bật nhãn tiết diện, đổi tiết diện 1 thanh, kiểm tra nhãn có tự cập nhật không.
  - [ ] **F3:** Xuất DXF, sửa mô hình trong ETABS, mở lại DXF cũ để chứng minh bản vẽ xuất ra không tự cập nhật.
  - [ ] **F4:** Chụp Plan Story 2; tạo thêm *Reference Plane* ở giữa tầng rồi chụp Plan tại đó (trả lời hiển thị theo cao độ tầng hay mặt phẳng cắt hình học).
  - [ ] **F5:** Chụp Elevation theo 2 trục khác phương.
  - [ ] **F6:** Xuất *File > Export > .DXF/.DWG File*, mở bằng **AutoCAD** đã cài trên máy, chụp ảnh và so sánh với bản vẽ triển khai kết cấu.
- [ ] **Chụp ảnh phục vụ Chương 1 chung:** *Help > About* (phiên bản + loại giấy phép hiển thị) và 1 ảnh 3D tổng thể mô hình thử 3 tầng 3×4 nhịp.

---

### ƯU TIÊN 2: Hoàn thiện mã nguồn WPF/C# (chỉ còn header, kiểm thử tay & chụp ảnh)
*(Trọng số **2,5 điểm**; chức năng đã đủ và vượt mức tối thiểu với **214 kiểm thử**.)*

- [x] Thay placeholder **`[ĐIỀN HỌ TÊN – MSSV]`** ở **36 file `.cs`** bằng thông tin cá nhân (**Từ Quang Thịnh – 0313068 – Lớp 68TH1**) kèm dòng giảng viên (**21** file trong `Core`, **12** file trong `btl_thinh_khuyen_tuyen`, **3** file trong `Tests`).
- [x] Bổ sung header học phần, giảng viên, thông tin sinh viên và dòng `// AI-assisted:` cho `App.xaml.cs`, `AssemblyInfo.cs`, `MainWindow.xaml`, `App.xaml` và bổ sung thông tin sinh viên vào **11 file** kế thừa từ Lab 12–14.
- [x] Build bản **Release** (`0 Warning, 0 Error`) và chạy `dotnet run --project btl_thinh_khuyen_tuyen.Tests` xác nhận **`214 đạt, 0 lỗi`**.
- [ ] Chạy app bằng Visual Studio (`btl_thinh_khuyen_tuyen.sln`), test hết **15 mục tự kiểm tra** trong `README.md` (gồm cả bấm **Nạp CSV…** với `btl_thinh_khuyen_tuyen/Etabs/chuyenvi.csv`) + chụp bộ ảnh giao diện cho Chương 3.
- [ ] Sửa lại thông tin Git trên máy (các commit cũ đang ghi `Ten Cua Ban` / `bigdickboy54`):
  ```powershell
  git config --local user.name "Tu Quang Thinh"
  git config --local user.email "<Email thật nếu muốn đổi>"
  ```
- [ ] *(Lưu ý đặt tên solution)*: Giữ nguyên tên project `btl_thinh_khuyen_tuyen` để tránh rủi ro hỏng namespace/build, chỉ đảm bảo header bên trong ghi đúng thông tin cá nhân và file nén nộp đặt đúng tên `0313068_TuQuangThinh_De1.zip`.

---

### ƯU TIÊN 3: Vẽ hệ thống sơ đồ kiến trúc (`.drawio` + ảnh PNG) *(Đã tạo xong 2 file `.drawio`)*
- [x] **Sơ đồ kiến trúc tổng thể ETABS** (`so_do/01_KienTrucTongThe_ETABS.drawio` — phần chung của nhóm): đủ 5 tầng + phần cứng, phân tách viền liền `[Dữ kiện]` và viền nét đứt `[Suy luận]`.
- [x] **Các sơ đồ chi tiết cá nhân theo chủ đề A–F & Class Diagram** (`so_do/02_SoDoChiTiet_CaNhan.drawio` — 7 tab: `A_DuLieu_EDB_E2K`, `B_GraphicsPipeline`, `C_Camera_PhepChieu`, `D_Chon_BatDiem`, `E_HieuNang_TraoDoi`, `F_SinhBanVe2D`, `ClassDiagram_EtabsMini`).
- [ ] Mở lại cả 2 file trong Draw.io kiểm tra bố cục chữ/mũi tên và xuất các ảnh **PNG rõ nét** để chèn vào báo cáo Word.

---

### ƯU TIÊN 4: Viết báo cáo PDF & hoàn thiện Phụ lục Nhật ký AI
- [ ] **Chương 1 chung (≤ 2 trang)** *(phối hợp với nhóm hoặc tự hoàn thiện)*:
  - [ ] CSI và ETABS là gì, ứng dụng trong xây dựng.
  - [ ] Phiên bản đang dùng + **ảnh chụp *Help > About*** + ghi đúng loại giấy phép hiển thị.
  - [ ] Mô tả mô hình thử 3 tầng 3×4 nhịp (chân cột ngàm, bê tông B25, tải ngang `WX`), 1 ảnh 3D tổng thể, bảng thống kê phần tử (`60 cột, 93 dầm, 36 sàn = 189 cấu kiện`).
- [ ] **Chương 2 cá nhân – Phân tích 6 chủ đề A–F (khoảng 4–4,5 trang):**
  - [ ] Tổng hợp từ mục Ưu tiên 1, trả lời đủ câu hỏi chung (Mục 2 đề) và câu hỏi riêng Đề 1 (Mục 4 đề).
  - [ ] Mọi khẳng định gắn nhãn rõ `[Dữ kiện]` hoặc `[Suy luận]` + căn cứ; liên hệ kiến thức môn học.
- [ ] **Chương 3 cá nhân – Chương trình minh họa WPF/C# (khoảng 2–2,5 trang):**
  - [ ] Kiến trúc 2 project (`Core` + `WPF`), sơ đồ lớp, công thức toán đồ họa (`P = P₀ + k·u`, `t = |u|/|u|max`, đùn tiết diện, ma trận chiếu, Orbit/Zoom/Zoom Extents/đổi phép chiếu, Möller–Trumbore, Liang–Barsky, bắt điểm lưới, chia đa giác có lỗ).
  - [ ] Ảnh chụp giao diện chương trình minh họa (bao gồm ảnh nạp `chuyenvi.csv` thật).
  - [ ] Bảng **Cơ chế – File – Hàm** (dùng bảng đầy đủ bản 214 test ở Mục 4 bên dưới).
- [ ] **Chương 4 cá nhân – Đánh giá & đối chiếu (khoảng 1 trang):**
  - [ ] Đối chiếu ETABS thật vs chương trình minh họa và nêu trung thực giới hạn kỹ thuật (như mục *Giới hạn đã biết* trong `README.md`).
- [ ] **Phụ lục – Nhật ký AI (1,0 điểm cùng Trích dẫn):**
  - [ ] Hoàn thiện `AI_LOG.md` đúng bảng **6 cột** (`Ngày | Công cụ | Mục đích | Câu hỏi chính | Kết quả dùng vào đâu | Đã kiểm chứng/sửa gì`):
    - Điền đầy đủ các ô `[Sinh viên tự điền / SINH VIÊN GHI]` còn bỏ trống.
    - Bổ sung các lượt dùng AI cho phần dựng mô hình ETABS, phân tích tài liệu, lập kế hoạch/sơ đồ (nếu có).
    - Đính kèm **nguyên văn các prompt chính** đã dùng để sinh mã/nội dung.
  - [ ] Ghép toàn bộ Nhật ký AI vào cuối báo cáo.
- [ ] **Kiểm soát định dạng & xuất PDF:**
  - [ ] Đúng giới hạn trang: Chương 1 ≤ 2 trang; Chương 2–4 trong khoảng **5–8 trang**.
  - [ ] Mọi hình/bảng có đánh số, chú thích và được nhắc trong văn bản.
  - [ ] Mở lại kiểm tra 100% link trích dẫn (tuyệt đối không có nguồn bịa hoặc link chết).
  - [ ] Xuất **PDF**, đọc soát lỗi chính tả/tràn lề/vỡ bảng.

---

### ƯU TIÊN 5: Quay video demo 3–5 phút & Đóng gói nộp LMS
- [ ] **Quay 1 video màn hình cá nhân (3–5 phút, rõ chữ, âm thanh rõ):**
  - [ ] `0:00–0:20`: Giới thiệu bản thân (Họ tên, MSSV, Lớp) và Đề 1 – ETABS.
  - [ ] `0:20–1:40`: Thao tác trên **ETABS thật**: Extrude View, Set Limits, biến dạng/contour, khung chọn 2 chiều (Window/Crossing), bắt điểm nút lưới.
  - [ ] `1:40–2:40`: Chạy **chương trình WPF** – Minh họa đặc trưng: Biến dạng khung phẳng với Slider `k`, nạp `chuyenvi.csv` thật, bật bản đồ màu chuyển vị + thang màu.
  - [ ] `2:40–3:30`: Chạy **chương trình WPF** – Chủ đề A & dựng hình: đổi tiết diện B×H (đơn và hàng loạt), 2D & 3D cùng cập nhật, Ctrl+Z hoàn tác; vẽ nhanh dầm/tường/sàn hoặc lỗ trên mặt bằng 2D.
  - [ ] `3:30–4:30`: Chạy **chương trình WPF** – Chủ đề C & D: Orbit quanh vùng chọn, Zoom tại con trỏ, Zoom Extents, đổi Phối cảnh ↔ Trực giao, Set Limits, chọn bằng tia + Window/Crossing + bắt điểm lưới 2D.
  - [ ] Xem lại toàn bộ video sau khi xuất (không lỗi tiếng, thời lượng chuẩn **3–5 phút**).
- [ ] **Dọn sạch & nén `0313068_TuQuangThinh_De1.zip`:**
  - [ ] Xóa sạch `bin/`, `obj/`, `.vs/`.
  - [ ] **Không nén kèm** các file quản lý công việc nội bộ (`03_ViecConThieu_CaNhan.md`, `04_TongHop_CongViec_BTL_De1_ETABS.md`, `Dang ky bai tap lon MiniProject.xlsx`, `HuongDan_TaoFile_E2K_ETABS22.md`, `BTL MiniProject - De bai_1.docx`, thư mục `tai_lieu/` nếu có).
  - [ ] Gói nộp chứa đủ 5 sản phẩm + dữ liệu kiểm chứng:
    1. Báo cáo `.pdf` (đã gồm Chương 1 chung + Chương 2–4 cá nhân + Phụ lục Nhật ký AI).
    2. File `.drawio` (sơ đồ tổng thể chung + sơ đồ chi tiết cá nhân).
    3. Thư mục mã nguồn solution WPF/C# sạch.
    4. Video demo `.mp4` (3–5 phút).
    5. *(Khuyến nghị thêm)* `chuyenvi.csv` mẫu để giảng viên bấm *Nạp CSV…* test ngay.
- [ ] **Kiểm chứng offline trước và sau khi nộp:**
  - [ ] Giải nén `0313068_TuQuangThinh_De1.zip` sang một thư mục mới, mở bằng Visual Studio, **ngắt mạng**, build bản **Release**, chạy thử cả app lẫn `dotnet run --project btl_thinh_khuyen_tuyen.Tests`.
  - [ ] Nộp lên LMS, sau đó **tải lại file từ LMS** và mở kiểm tra để chắc chắn không lỗi upload.

---

### ƯU TIÊN 6: Ôn vấn đáp cá nhân (2,0 điểm – 7–10 phút, không dùng AI)

#### Bảng "Cơ chế – File – Hàm" (khớp đúng mã nguồn bản 214 test hiện có trong repo)

| Mã | Cơ chế | File trong repo | Hàm / Thành phần chính |
|:-:|---|---|---|
| **DT1** | Biến dạng khung phẳng `P = P₀ + k·u` | `Core/Analysis/DisplacementField.cs`, `Core/Analysis/FramePlane.cs`, `DeformScene.cs` | `Deformed`, `FromCsv`, `DeformScene.Build` |
| **DT2** | Tô màu theo độ lớn chuyển vị `\|u\|` | `Core/Analysis/ColorMap.cs`, `DeformScene.cs` | `Normalize`, `VertexParameter`, `Rainbow` |
| **A-1** | Lớp cấu kiện & đùn tiết diện (cột/dầm/sàn/tường) | `Core/Model/Elements.cs`, `Core/Model/Wall.cs`, `Core/Geometry/Extruder.cs` | `BuildMesh`, `LocalAxes`, `Extrude`, `ExtrudeSlab` |
| **A-2** | Đổi tiết diện (đơn/hàng loạt), đồng bộ 2D & 3D + Undo | `Core/Commands/Commands.cs`, `Core/Commands/BatchCommand.cs`, `MainWindow.xaml.cs` | `ChangeSectionCommand`, `BatchCommand`, `RefreshAll` |
| **A-3** | Dựng hình & sửa lưới/tầng, lưu/mở `.etabsmini` | `Core/Drawing/DrawController.cs`, `ElementBuilder.cs`, `EditTools.cs`, `Core/Model/StructureEditor.cs`, `Core/IO/ModelFile.cs`, `Core/Geometry/PolygonRegion.cs` | Máy trạng thái vẽ, chia đa giác sàn có lỗ, nội suy sửa lưới/tầng |
| **C-1** | Xoay quanh tâm vùng chọn (Orbit) | `Core/Interaction/CameraTools.cs` | `OrbitAbout` |
| **C-2** | Zoom tại con trỏ chuột | `Core/Interaction/CameraTools.cs`, `Core/Interaction/OrbitCamera.cs` | `ZoomAtCursor`, `ZoomAt` |
| **C-3** | Zoom toàn bộ (Zoom Extents) | `Core/Interaction/OrbitCamera.cs` | `ZoomExtents` |
| **C-4** | Đổi phép chiếu phối cảnh ↔ trực giao | `Core/Interaction/CameraTools.cs` | `SetProjection` |
| **D-1** | Nhấp chọn bằng tia (Ray–Triangle) | `Core/Interaction/Picking.cs`, `Core/Interaction/CameraTools.cs` | `HitAabb`, `HitTriangle`, `PickHit` |
| **D-2** | Bảng thuộc tính & tô sáng | `MainWindow.Actions.cs`, `SceneBuilder.cs` | `UpdateProperties`, tô sáng cam |
| **D-3** | Khung chọn Window / Crossing | `Core/Interaction/SelectionBox.cs` | `SelectPlan`, `Select3D`, `SegmentHitsRect` |
| **D-4** | Bắt điểm nút lưới, đầu cấu kiện & trục 2D | `Core/Interaction/Picking.cs`, `Core/Interaction/PlanSnap.cs`, `PlanView.cs` | `SnapToGrid`, `PlanSnap`, `SnapPixels` |
| **Limits** | Lọc hiển thị Set Limits (không cắt hình) | `Core/Display/ViewLimits.cs` | `ViewLimits.Allows` |

#### Tập sửa nhỏ trực tiếp trên máy khi tắt AI
- [ ] Đổi bán kính bắt điểm `15 → 30 px`: `btl_thinh_khuyen_tuyen/PlanView.cs` (`SnapPixels`).
- [ ] Đổi khoảng giá trị thanh trượt `k` (`0..200 → 0..500`): `btl_thinh_khuyen_tuyen/MainWindow.Panels.cs` (`_slK`).
- [ ] Đổi thang màu chuyển vị: `btl_thinh_khuyen_tuyen.Core/Analysis/ColorMap.cs`.
- [ ] Đổi kích thước nhà mẫu `3×4 → 4×4` nhịp: `btl_thinh_khuyen_tuyen.Core/Model/ModelFactory.cs` (`CreateHouse3x4`).
- [ ] Đọc lại toàn bộ các khẳng định `[Dữ kiện]` / `[Suy luận]` trong báo cáo để giải thích mạch lạc khi giảng viên hỏi ngẫu nhiên.
