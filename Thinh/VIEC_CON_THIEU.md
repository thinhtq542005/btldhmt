# Việc còn thiếu: Từ Quang Thịnh (0313068, 68TH1)

Đề 1 ETABS, solution `Thinh` (chủ đề A, C, D). Rà theo `BTL MiniProject - De bai_1.docx`, cập nhật lần 2 ngày 28/12/2026 (sau commit `968a37a`).

File này là bản rà mới nhất. Hai file kế hoạch cũ đã bị xóa ở commit `b4036ae`, vẫn xem lại được từ git:

- Kế hoạch từng bước: `git show b4036ae~1:Thinh/03_ViecConThieu_CaNhan.md`
- Cách chụp ảnh và đo E3: `git show b4036ae~1:Thinh/06_HuongDan_ChupAnh_DoE3.md`

## Đã đạt, không cần làm thêm

- Build Release: 0 lỗi, 0 cảnh báo. Test: 214/214 đạt. App mở được.
- Có minh họa bắt buộc của Đề 1: biến dạng khung phẳng, Slider `k`, tô màu theo chuyển vị.
- Đủ 3 chủ đề tự chọn: A, C, D.
- Có 3 ảnh app cho Chương 3 và đủ 2 file `.drawio`. Mọi file mã đều có header.

## 1. Khảo sát ETABS và điền báo cáo (thiếu nhiều nhất)

### Chèn 15 ảnh

- [ ] Chương 1: `Hinh_1_1_HelpAbout`, `Hinh_1_2_MoHinh3D`
- [ ] Chủ đề A: `Hinh_2_1_Menu_Tools`, `Hinh_2_2_E2K`, `Hinh_2_3_DongBo2D3D`
- [ ] Chủ đề B: `Hinh_2_5_GraphicsMode`, `Hinh_2_6_Extrude_Contour`
- [ ] Chủ đề C: `Hinh_2_8_Camera_SetLimits`
- [ ] Chủ đề D: `Hinh_2_9_Chon_BatDiem`
- [ ] Chủ đề E: `Hinh_2_11_ImportExport`
- [ ] Chủ đề F: `Hinh_2_12_Plan_RefPlane_AutoCAD`
- [ ] Xuất PNG 4 sơ đồ: `01_KienTrucTongThe_ETABS`, `02_TabB_GraphicsPipeline`, `02_TabD_Chon_BatDiem`, `02_Tab7_ClassDiagram_EtabsMini`

### Điền số liệu tự đo

- [ ] Loại giấy phép ETABS (mục 1.2).
- [ ] A5: dung lượng `.EDB` và `.e2k` trước/sau phân tích; copy riêng `.EDB` có còn kết quả không.
- [ ] D3: số đối tượng khi quét Window và Crossing trên cùng một vùng.
- [ ] E3: thời gian làm mới ở 5, 10, 20, 40 tầng (Wireframe và Extrude, mỗi ô 5 lần), kèm CPU, GPU, RAM, độ phân giải và 2–3 dòng nhận xét.

### Viết nhận xét sau khi tự thao tác

- [ ] Các ô `[SINH VIÊN …]` ở A3, B3, B5, C1, C2, C3/C5, C7, D1, D2, F1, F2–F3, F4, F6.

### Kiểm lại câu điền sẵn trái với khảo sát của Khuyến và Tuyến

Tự thử trên ETABS rồi ghi theo điều mình thấy:

- [ ] C2: bản nháp ghi không có Walk. Hai bài kia thấy có `View > Walk`.
- [ ] A3: bản nháp ghi 2D và 3D cập nhật tức thời. Hai bài kia thấy cửa sổ 3D Extrude chỉ đổi sau `View > Refresh Window`.
- [ ] F6: bản nháp ghi DXF thiếu đường kích thước. Hai bài kia thấy có kích thước lưới.
- [ ] B1: "Standard (GDI+)" đang ghi là [Dữ kiện]. Nếu không tìm được nguồn, bỏ "GDI+" hoặc chuyển thành [Suy luận].
- [ ] B2: Bảng 2.2 có dòng Hidden Line. Hai bài kia không thấy chế độ tên này trong ETABS.

## 2. Chỉnh báo cáo

- [ ] **Rút gọn Chương 2–4.** Đếm bằng Word đang là 10 trang (trang 4–13), đề cho 5–8, mà chưa chèn 15 ảnh. Nên gộp ảnh và bỏ các khung hướng dẫn chụp.
- [ ] **Dùng chung một sơ đồ kiến trúc với nhóm.** `01_KienTrucTongThe_ETABS.drawio` của Thịnh khác bản của Khuyến và Tuyến, trong khi đề yêu cầu một sơ đồ chung.
- [ ] **Xác nhận nhật ký AI.** Nhóm cho biết (28/12) `AI_LOG.md` hiện tại là bản đúng, các phần không ghi trong đó do chủ solution tự làm. Bản này bỏ hai dòng 27/12 (Antigravity và Claude) so với trước commit `b4036ae`, trong khi Bảng PL.1 của báo cáo vẫn ghi việc của Antigravity ngày 27/12. Thịnh tự đối chiếu: việc nào có dùng AI thì phải ghi vào cả hai nơi; việc nào đã tự làm lại thì thay bằng ảnh, số đo của mình rồi mới sửa Bảng PL.1.
- [ ] **Bổ sung Bảng PL.1**: thiếu dòng Claude (Opus 5.6) ngày 27/12 về việc sắp lại giao diện. Điền các ô `[SINH VIÊN BỔ SUNG]` và ô công cụ còn trống ngày 26/12.
- [ ] **Nguồn [8], [9] không được dẫn trong bài.** Thêm chỗ dẫn đúng nội dung hoặc bỏ khỏi danh sách.
- [ ] **Mở tay từng link tài liệu** và đối chiếu nội dung đã trích. [3] trỏ về trang chủ, nên thay bằng link đúng bài viết.

## 3. Phải có mới nộp được

- [ ] **Bấm thử app** theo danh sách tự kiểm tra trong `README.md`. Lần rà này mới kiểm build, test và việc app mở được.
- [ ] **Quay video 3–5 phút**: thao tác trên ETABS thật và chạy app `Thinh`.
- [ ] **Xóa dòng "LƯU Ý BẢN NHÁP"**, dòng "Kiểm tra trước khi nộp" cuối danh sách tài liệu và mọi khung hướng dẫn màu vàng. Sau đó xuất PDF và bỏ chữ `NHAP` trong tên file.
- [ ] **Đóng gói `0313068_TuQuangThinh_De1.zip`** gồm PDF, 2 file `.drawio`, mã nguồn, video. Nhật ký AI nằm trong phụ lục của PDF.
  - Bỏ `bin/`, `obj/`, `.vs/` và các file kế hoạch nội bộ.
  - Đề không yêu cầu nộp hay xóa thư mục `Etabs/` (183 MB). Để zip nhẹ, chỉ đưa vào `.EDB`, `.e2k`, `chuyenvi.csv` (khoảng 2 MB), bỏ `.Y*`, `.K_*`, `.msh`, `.OUT`.
  - Copy bài ra thư mục mới rồi mới lọc. Không xóa trong repo, vì file kết quả còn cần khi đo A5 và quay video biến dạng.
  - `Thinh/Etabs` và `Thinh/Thinh/Etabs` giống hệt nhau, zip chỉ cần một bản.
  - Giải nén ra thư mục mới, ngắt mạng, build và chạy lại một lần.

## 4. Rủi ro mất điểm

- [ ] **Mã giống bài thành viên khác.** Bỏ qua tên và chú thích, 92–93% số dòng của Thịnh có trong bài Khuyến và Tuyến. Chỉ 11 file ghi nguồn từ Lab 12–14 của giảng viên. Hỏi giảng viên phần dùng chung có được chấp nhận không, và thống nhất với nhóm cách ghi nguồn.
- [ ] **Không chép ảnh và số đo** từ bài Khuyến hoặc Tuyến. Đề yêu cầu mỗi người tự chụp, tự đo.

## 5. Chuẩn bị vấn đáp (2,0 điểm, không dùng AI)

- [ ] Thuộc bảng "Cơ chế – File – Hàm" trong file kế hoạch cũ (lệnh xem ở đầu file này).
- [ ] Tập sửa nhỏ khi tắt AI: bán kính bắt điểm `SnapPixels` trong `Thinh/PlanView.cs`, khoảng Slider `k` trong `Thinh/MainWindow.Panels.cs`, thang màu trong `Thinh.Core/Analysis/ColorMap.cs`.
- [ ] Giải thích được mọi câu ghi [Dữ kiện] và [Suy luận] trong báo cáo.
