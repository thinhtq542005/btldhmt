# PHÂN CÔNG CÔNG VIỆC NHÓM 3 NGƯỜI – BTL ĐỀ 1: ETABS (NỘP CHUNG)

**Cập nhật:** 26/12/2026  
**Nguồn công việc:** Trích và phân bổ từ `04_TongHop_CongViec_BTL_De1_ETABS.md` (chỉ tập trung các việc **chưa xong** để hoàn thiện 1 bộ nộp chung).  
**Nguyên tắc:** Chia để làm nhanh, không trùng lặp; có kiểm tra chéo; **vấn đáp vẫn là cá nhân (7–10 phút, không dùng AI)** nên cuối kỳ cả 3 người phải giảng lại cho nhau để nắm toàn bộ bài.

---

## 0. Việc cả 3 người chốt ngay trong 15 phút đầu

- [ ] Chốt **hạn nộp trên LMS** và **tên file `.zip` nộp chung** theo yêu cầu của thầy Hải.
- [ ] Điền đủ thông tin để dùng thống nhất cho bìa báo cáo, video và header mã nguồn:
  - **SV1 – Thịnh:** Họ tên: …………………… · MSSV: ………… · Lớp: ………
  - **SV2 – Khuyến:** Họ tên: …………………… · MSSV: ………… · Lớp: ………
  - **SV3 – Tuyến:** Họ tên: …………………… · MSSV: ………… · Lớp: ………
- [ ] Kiểm tra công cụ trên máy từng người: **ETABS v22**, **AutoCAD** (Thịnh dùng cho F6), **Draw.io** (Tuyến), phần mềm **quay màn hình 60 fps** (Thịnh đo E3, Tuyến quay video), **Visual Studio / .NET 8 SDK**.

---

## 1. Bảng tổng quan phân công & điểm bàn giao

| Hạng mục | SV1 – Thịnh | SV2 – Khuyến | SV3 – Tuyến |
|---|---|---|---|
| **Vai trò chính** | ETABS + Code WPF + Đóng gói | Báo cáo PDF + Nhật ký AI | Sơ đồ `.drawio` + Video 3–5p |
| **Khảo sát ETABS** | **E & F** (gồm 40 lượt đo E3) | **A & B** | **C & D** |
| **Bàn giao đợt 1** | `.EDB`, `.e2k`, `chuyenvi.csv`, 4 file 5/10/20/40 tầng | Nháp Chương 1 (≤ 2 trang) + khung `AI_LOG` | Sơ đồ tổng thể ETABS + Sơ đồ lớp `EtabsMini` (`.drawio`) |
| **Bàn giao đợt 2** | Phiếu & ảnh **E–F** + bảng đo E3 | Phiếu & ảnh **A–B** | Phiếu & ảnh **C–D** |
| **Bàn giao đợt 3** | Code sạch (đủ header/test) + ảnh app WPF + nháp Chương 3–4 | **Báo cáo PDF hoàn chỉnh** (Ch. 1–4 + Phụ lục AI) | **Bộ `.drawio` đầy đủ + PNG** và **Video demo 3–5 phút** |
| **Kiểm tra chéo** | Soát báo cáo PDF của Khuyến | Soát `.drawio` & Video của Tuyến | Test ETABS + file `.zip` đóng gói của Thịnh |
| **Giảng lại khi ôn vấn đáp** | Mô hình, Hình học, Biến dạng, Lọc (`Elements`, `Extruder`, `Commands`, `DisplacementField`, `ColorMap`, `ViewLimits`) | Toàn bộ dẫn chứng báo cáo A–F, trích dẫn, Nhật ký AI, `DeformScene` | Camera, Chọn, Bắt điểm, 2D/3D (`OrbitCamera`, `CameraTools`, `Picking`, `SelectionBox`, `PlanView`, `SceneBuilder`) |

---

## 2. Lộ trình phối hợp theo 4 đợt (tránh chờ nhau)

| Đợt | SV1 – Thịnh | SV2 – Khuyến | SV3 – Tuyến | Điểm giao nhận |
|:-:|---|---|---|---|
| **Đợt 1** | Hoàn thiện ETABS 3 tầng, chạy phân tích, xuất `.e2k` & `chuyenvi.csv`, tạo 4 file 5/10/20/40 tầng | Viết Chương 1 (≤ 2 trang) + lập bảng Nhật ký AI 6 cột | Vẽ sơ đồ tổng thể ETABS + sơ đồ lớp `EtabsMini` trên `.drawio` | Thịnh gửi `.EDB`, `.e2k`, `chuyenvi.csv` cho cả nhóm |
| **Đợt 2** | Khảo sát **E & F** (đo 40 lượt E3, mở DXF bằng AutoCAD) | Khảo sát **A & B** (chụp `.e2k`, Graphics Mode, Extrude, Contour) | Khảo sát **C & D** (Camera, Set Limits, Window/Crossing, Snap) | Thịnh & Tuyến gửi phiếu + ảnh gốc cho Khuyến |
| **Đợt 3** | Sửa header 26+ file code, chạy test/checklist `README.md`, chụp ảnh app, viết nháp kỹ thuật Ch. 3–4 | Biên tập toàn bộ **Báo cáo PDF** (Ch. 1–4 + Phụ lục Nhật ký AI), kiểm tra 100% link | Hoàn thiện **`.drawio`** chi tiết A–F + xuất PNG; quay & dựng **Video 3–5 phút** | Tuyến gửi PNG cho Khuyến; Khuyến & Tuyến gửi PDF, `.drawio`, `.mp4` cho Thịnh |
| **Đợt 4** | Kiểm tra chéo PDF; dọn sạch & nén `.zip`, test build offline, nộp LMS & tải kiểm tra lại | Kiểm tra chéo `.drawio` & Video | Kiểm tra chéo ETABS & test chạy file `.zip` giải nén | Cả 3 họp giảng chéo & tập sửa code tắt AI |

---

## 3. Checklist chi tiết của từng thành viên

### A. SV1 – Thịnh

#### Đợt 1 – Mô hình ETABS & dữ liệu thật *(Ưu tiên số 1, phải xong trước để Khuyến & Tuyến làm Đợt 2)*
- [x] Mở mô hình `NhaBaTang_Luoi3x4.EDB`, chốt liên kết chân cột (**ngàm** `UX, UY, UZ, RX, RY, RZ`) và bê tông (**B25**), báo lại Khuyến ghi vào Chương 1.
- [x] Thêm **1 tải ngang theo phương X (`WX`)**, chạy phân tích (*Run Analysis* — 0 negative eigenvalues).
- [x] Lưu `.EDB` và **xuất lại `.e2k`**.
- [x] Xuất bảng chuyển vị nút (`Etabs/output/batang.xlsx`, tải `WX`), ghép tọa độ từ `.e2k` thành `btl_thinh_khuyen_tuyen/Etabs/chuyenvi.csv` đúng tiêu đề `X,Y,Z,Ux (mm),Uy (mm),Uz (mm)` (80 nút, đơn vị mét).
- [x] Kiểm chứng nạp `chuyenvi.csv` qua `DisplacementField.LoadCsv` của app WPF: khớp **80/80 nút**, `unmatched = 0`, `max|Ux| = 17.246 mm` *(mở giao diện WPF bấm **Nạp CSV…** khi chụp ảnh Chương 3 / quay video)*.
- [x] Nhân bản thành **4 file 5, 10, 20, 40 tầng** (`Nha05/10/20/40Tang_Luoi3x4.EDB` & `.e2k`, đã Run Analysis & xuất Excel `output/`; `315 / 630 / 1.260 / 2.520` cấu kiện).
- [ ] Gửi `.EDB`, `.e2k`, `chuyenvi.csv` cho Khuyến và Tuyến.

#### Đợt 2 – Khảo sát ETABS (Chủ đề E & F)
- [ ] **E1:** Viết giải thích instancing, LOD, frustum culling, BVH, batching (suy luận về ETABS ghi rõ `[Suy luận]` + căn cứ).
- [ ] **E2:** Chụp menu *File > Export* và *Import*.
- [ ] **E3:** Quay màn hình **60 fps** đo thời gian làm mới view trên 4 file **5 / 10 / 20 / 40 tầng** (Wireframe & Extrude, mỗi mức 5 lần = 40 lượt đo), ghi rõ cấu hình CPU/GPU/RAM/độ phân giải và điền bảng trung bình (ms).
- [ ] **F1:** Chụp Plan và Elevation, nhận xét nét cắt, nét thấy, nét khuất, ký hiệu vật liệu.
- [ ] **F2:** Bật nhãn tiết diện, đổi tiết diện 1 thanh, chụp trước/sau kiểm tra nhãn tự cập nhật.
- [ ] **F3:** Xuất DXF, sửa mô hình trong ETABS, mở lại DXF cũ chứng minh không tự cập nhật.
- [ ] **F4:** Chụp Plan Story 2; tạo *Reference Plane* giữa tầng rồi chụp Plan tại đó.
- [ ] **F5:** Chụp Elevation theo 2 trục vuông góc.
- [ ] **F6:** Xuất `.DXF/.DWG`, mở bằng AutoCAD, chụp ảnh và so sánh với bản vẽ triển khai kết cấu.
- [ ] Gửi toàn bộ phiếu + ảnh E–F (kèm nguồn tham khảo mở được) cho Khuyến.

#### Đợt 3 – Hoàn thiện mã nguồn WPF/C# & phần kỹ thuật Chương 3–4
- [ ] Thay `[ĐIỀN HỌ TÊN – MSSV]` bằng thông tin nhóm ở **23 file `.cs`** (12 file `Core`, 9 file WPF, 2 file `Tests`).
- [ ] Bổ sung header (học phần, GV, nhóm SV, `// AI-assisted:`) cho `App.xaml.cs`, `AssemblyInfo.cs`, `MainWindow.xaml` và bổ sung thông tin nhóm SV vào các file kế thừa Lab 12–14.
- [ ] Đặt lại `git config user.name` và `user.email` thật (thay cho `Ten Cua Ban`).
- [ ] Chạy hết **9 mục tự kiểm tra** trong `README.md` + `dotnet run --project btl_thinh_khuyen_tuyen.Tests` (đảm bảo `128 đạt, 0 lỗi`).
- [ ] Chụp bộ ảnh giao diện app WPF rõ nét (mô hình 3D+2D, đổi tiết diện, biến dạng Slider `k` + thang màu, Set Limits, chọn Window/Crossing, bắt điểm 2D) gửi Khuyến.
- [ ] Viết phần nháp kỹ thuật **Chương 3** (kiến trúc `Core`/`WPF`, công thức toán đồ họa, bảng *Cơ chế – File – Hàm*) và **Chương 4** (đối chiếu ETABS vs app, giới hạn kỹ thuật) gửi Khuyến.

#### Đợt 4 – Kiểm tra chéo & Đóng gói nộp LMS
- [ ] Đọc soát báo cáo PDF của Khuyến (kiểm tra đúng số liệu E3, công thức, tên file/hàm, giới hạn trang).
- [ ] Gom đủ 5 sản phẩm nộp + `chuyenvi.csv` mẫu vào thư mục đóng gói:
  - Xóa sạch `bin/`, `obj/`, `.vs/`.
  - **Không đưa vào zip:** thư mục `tai_lieu/` và các file quản lý công việc (`02_...`, `03_...`, `04_...`, `05_...`).
- [ ] Nén `.zip` đúng tên quy định; giải nén sang thư mục mới, **tắt Internet**, build bản **Release** và chạy thử cả app lẫn test.
- [ ] Nộp lên LMS, sau đó **tải lại file từ LMS** mở kiểm tra không lỗi.

---

### B. SV2 – Khuyến

#### Đợt 1 – Chương 1 chung & Khung Nhật ký AI
- [ ] Viết **Chương 1 (≤ 2 trang)**:
  - CSI và ETABS là gì, ứng dụng thực tế.
  - Phiên bản đang dùng (**ETABS Ultimate 22.0.0** — đối chiếu đúng trên máy) + chụp ảnh *Help > About* ghi đúng loại giấy phép.
  - Mô tả mô hình thử 3 tầng 3×4 nhịp (khớp chân cột & mác bê tông theo chốt của Thịnh), chèn 1 ảnh 3D và bảng số phần tử (`60 cột, 93 dầm, 36 sàn = 189`).
  - Mọi khẳng định có nguồn chính thức truy cập được.
- [ ] Lập file **Phụ lục Nhật ký AI** đúng **6 cột** theo đề (`Ngày | Công cụ | Mục đích | Câu hỏi chính | Kết quả dùng vào đâu | Đã kiểm chứng/sửa gì`) và thu thập nguyên văn các prompt chính của cả 3 thành viên.

#### Đợt 2 – Khảo sát ETABS (Chủ đề A & B, dùng `.EDB`/`.e2k` từ Thịnh)
- [ ] **A1:** Chụp menu chính, menu *Tools*; tra tài liệu CSI OAPI về API/plugin.
- [ ] **A2, A4:** Mở `.e2k`, chụp và giải thích 6 bảng (`$ POINT COORDINATES`, `$ LINE CONNECTIVITIES`, `$ AREA CONNECTIVITIES`, `$ FRAME SECTIONS`, `$ LINE ASSIGNS`, `$ AREA ASSIGNS`).
- [ ] **A3:** Mở song song Plan & 3D, đổi tiết diện 1 dầm, chụp trước/sau.
- [ ] **A5:** Ghi dung lượng file trước/sau phân tích; copy riêng `.EDB` sang thư mục khác mở kiểm tra còn kết quả không; lập bảng so sánh `.EDB` vs `.e2k`.
- [ ] **B1:** Chụp *Options > Graphics Mode*, so sánh *Standard* và *DirectX*.
- [ ] **B2:** Chụp các chế độ hiển thị có trong ETABS; lập bảng khác nhau ở giai đoạn nào của graphics pipeline.
- [ ] **B3:** Tìm tùy chọn ánh sáng, đổ bóng, trong suốt (không thấy thì ghi rõ không tìm thấy trong v22).
- [ ] **B4:** Chụp trước/sau khi bật **Extrude View**, giải thích cách dựng khối tiết diện từ phần tử thanh.
- [ ] **B5:** Chụp **contour** ứng suất/chuyển vị trên sàn kèm thang màu, phóng to nhận xét chuyển màu mượt hay theo bậc.

#### Đợt 3 – Tổng hợp & Biên tập Báo cáo PDF hoàn chỉnh
- [ ] Ghép toàn bộ Chương 1 + Chương 2 (A–B của mình, C–D của Tuyến, E–F của Thịnh) + Chương 3–4 (nháp kỹ thuật & ảnh app của Thịnh, ảnh sơ đồ PNG của Tuyến) + Phụ lục Nhật ký AI.
- [ ] Kiểm tra 100% tiêu chuẩn chấm điểm của đề:
  - Độ dài: Chương 1 ≤ 2 trang; Chương 2–4 trong khoảng **5–8 trang** (không tính bìa, mục lục, phụ lục).
  - Mọi khẳng định ghi rõ `[Dữ kiện]` hoặc `[Suy luận]` kèm căn cứ.
  - Mọi hình/bảng có đánh số, chú thích và được nhắc trong nội dung.
  - **Mở thử lại từng đường link trích dẫn** để bảo đảm không có nguồn bịa.
- [ ] Xuất file **PDF**, kiểm tra không vỡ trang/tràn bảng, gửi Thịnh để kiểm tra chéo & đóng gói.

#### Đợt 4 – Kiểm tra chéo
- [ ] Kiểm tra chéo bộ sơ đồ `.drawio` (đủ khối, đúng thuật ngữ, có chú thích nét đứt) và Video demo 3–5 phút (đúng thời lượng, rõ tiếng/hình, đủ kịch bản) của Tuyến.

---

### C. SV3 – Tuyến

#### Đợt 1 – Sơ đồ kiến trúc tổng thể & Sơ đồ lớp (`.drawio`)
- [ ] Vẽ **Sơ đồ kiến trúc tổng thể ETABS** (`.drawio`): gồm giao diện, CSDL mô hình, sinh hình học, lõi đồ họa, bộ giải, nhập/xuất, OAPI; mũi tên ghi rõ dữ liệu truyền qua; khối suy luận vẽ nét đứt có chú thích.
- [ ] Vẽ **Sơ đồ lớp (Class Diagram)** của chương trình `EtabsMini` khớp đúng các lớp thật trong `btl_thinh_khuyen_tuyen.Core` và `btl_thinh_khuyen_tuyen` (`Node`, `Story`, `GridSystem`, `StructuralElement`, `Column`, `Beam`, `Slab`, `StructuralModel`, `DisplacementField`, `ColorMap`, `OrbitCamera`, `SelectionBox`, `ViewLimits`, `MainWindow`, `PlanView`, `SceneBuilder`, `DeformScene`).

#### Đợt 2 – Khảo sát ETABS (Chủ đề C & D, dùng `.EDB` từ Thịnh)
- [ ] **C1:** Thử Orbit khi không chọn vs khi chọn 1 cột; lăn chuột Zoom ở góc màn hình xem điểm dưới con trỏ có đứng yên không.
- [ ] **C2:** Kiểm tra ETABS có ViewCube, navigation wheel, Walk mode không.
- [ ] **C3:** Chụp cùng góc nhìn ở 2 phép chiếu (phối cảnh vs song song), ghi giá trị *Aperture*.
- [ ] **C4:** Thử *Restore Full View*; viết công thức tính *Zoom Extents*.
- [ ] **C5:** Chụp Plan, Elevation, 3D và ghi rõ phép chiếu từng khung nhìn.
- [ ] **C6:** Mở *Set Display Options*, bật/tắt 2–3 tùy chọn, chụp ảnh minh chứng.
- [ ] **C7:** Đặt **Set Limits** X **ở giữa một nhịp** → chụp và kết luận ETABS lọc cả thanh hay cắt đôi hình học.
- [ ] **D1:** `Ctrl + click` tại vị trí nhiều phần tử chồng nhau.
- [ ] **D2:** Vẽ 1 dầm, ghi chuỗi sự kiện thao tác; thử nhập tọa độ/chiều dài.
- [ ] **D3:** Quét cùng 1 vùng theo 2 chiều (trái→phải vs phải→trái), ghi số phần tử chọn được.
- [ ] **D4:** Chọn theo mặt phẳng tọa độ và theo tiết diện/thuộc tính.
- [ ] **D5:** Chụp ký hiệu bắt điểm nút lưới và hộp thoại *Snap Options*.
- [ ] Gửi toàn bộ phiếu + ảnh C–D cho Khuyến.

#### Đợt 3 – Sơ đồ chi tiết `.drawio` & Video demo 3–5 phút
- [ ] Bổ sung vào file `.drawio` các **sơ đồ chi tiết A–F**:
  - Đường ống đồ họa từ phần tử thanh/vỏ → Extrude / biến dạng → raster hóa & tô màu pixel.
  - Chuỗi sự kiện chọn đối tượng (ray casting / Window / Crossing) và bắt điểm 2D.
  - Sơ đồ bổ sung cho cấu trúc dữ liệu `.EDB`/`.e2k`, hệ trục/ma trận camera và chiếu bản vẽ 2D.
- [ ] Xuất toàn bộ sơ đồ sang **PNG** rõ nét gửi Khuyến chèn vào báo cáo; kiểm tra mở lại `.drawio` không lỗi và gửi file `.drawio` cho Thịnh đóng gói.
- [ ] Quay và dựng **Video demo 3–5 phút** theo kịch bản:
  - `0:00–0:20`: Giới thiệu 3 thành viên (Họ tên, MSSV) và Đề 1 – ETABS.
  - `0:20–1:40`: Thao tác trên **ETABS thật** (Extrude View, Set Limits, biến dạng/contour, khung chọn 2 chiều, bắt điểm nút lưới).
  - `1:40–2:40`: Chạy **app WPF** – Biến dạng khung phẳng với Slider `k`, nạp `chuyenvi.csv`, bật bản đồ màu + thang chú giải.
  - `2:40–3:30`: Chạy **app WPF** – Đổi tiết diện B×H (đơn & hàng loạt) cập nhật đồng bộ 2D/3D + `Ctrl+Z`, vẽ dầm trên mặt bằng 2D.
  - `3:30–4:30`: Chạy **app WPF** – Xoay quanh vùng chọn, Zoom tại con trỏ, Zoom Extents, đổi Phối cảnh ↔ Trực giao, Set Limits, chọn Window/Crossing + bắt điểm lưới 2D.
- [ ] Kiểm tra âm thanh, chữ rõ, tổng thời lượng nằm gọn trong **3–5 phút**, gửi Khuyến soát và Thịnh đóng gói.

#### Đợt 4 – Kiểm tra chéo
- [ ] Kiểm tra mô hình ETABS & `chuyenvi.csv` của Thịnh; tải file `.zip` đóng gói cuối cùng của Thịnh về máy mình, giải nén, tắt mạng, build và chạy thử độc lập.

---

## 4. Việc bắt buộc CẢ 3 NGƯỜI cùng làm trước buổi vấn đáp

- [ ] **Họp giảng chéo 1 buổi (60–90 phút):**
  - Thịnh giảng mảng Mô hình, Hình học, Biến dạng, Lọc (`Elements.cs`, `Extruder.cs`, `Commands.cs`, `BatchCommand.cs`, `DisplacementField.cs`, `ColorMap.cs`, `ViewLimits.cs`).
  - Tuyến giảng mảng Camera, Chọn, Bắt điểm, Mặt bằng 2D (`OrbitCamera.cs`, `CameraTools.cs`, `Picking.cs`, `SelectionBox.cs`, `PlanMapper.cs`, `PlanQuery.cs`, `PlanView.cs`, `SceneBuilder.cs`).
  - Khuyến giảng toàn bộ căn cứ/dẫn chứng của Chương 1–2, luồng `DeformScene.cs` và Nhật ký AI.
- [ ] **Mỗi người tự thực hành sửa 4 chỗ nhỏ khi tắt AI:**
  1. Đổi phạm vi bắt điểm `15 → 30 px`: `btl_thinh_khuyen_tuyen/PlanView.cs` (`SnapPixels`).
  2. Đổi giới hạn thanh trượt `k`: `btl_thinh_khuyen_tuyen/MainWindow.Panels.cs` (`_slK`).
  3. Đổi bảng màu chuyển vị: `btl_thinh_khuyen_tuyen.Core/Analysis/ColorMap.cs`.
  4. Đổi nhà mẫu `3×4 → 4×4` nhịp: `btl_thinh_khuyen_tuyen.Core/Model/ModelFactory.cs` (`CreateHouse3x4`).

*(Ghi nhớ: không nén file này vào gói `.zip` nộp trên LMS.)*
