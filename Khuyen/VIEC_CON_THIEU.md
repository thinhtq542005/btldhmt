# Việc còn thiếu: Lê Văn Khuyến (0306368, 68TH1)

Đề 1 ETABS, solution `Khuyen` (chủ đề A, C, F). Rà theo `BTL MiniProject - De bai_1.docx` ngày 28/12/2026.

## Đã đạt, không cần làm thêm

- Build Release: 0 lỗi, 0 cảnh báo. Test: 232/232 đạt. App mở được.
- Có minh họa bắt buộc của Đề 1: biến dạng khung phẳng, Slider `k`, tô màu theo chuyển vị.
- Đủ 3 chủ đề tự chọn: A, C, F.
- Báo cáo đủ 6 chủ đề A–F, không còn ô trống. Chương 1 dài 2 trang, Chương 2–4 khoảng 8 trang (đề cho 5–8).
- Có đủ 2 file `.drawio`. Mọi file mã đều có header.

## 1. Phải có mới nộp được

- [ ] **Quay video 3–5 phút**: thao tác trên ETABS thật và chạy app `Khuyen`.
- [ ] **Bấm thử từng chức năng của app** trước khi quay. Lần rà này mới kiểm build, test và việc app mở được.
- [ ] **Xuất báo cáo ra PDF**, bỏ chữ `NHAP` trong tên file (hộp lưu ý bản nháp ở trang bìa đã xóa). Kiểm lại số trang trên bản PDF, vì Chương 2–4 đang sát mức 8 trang.
- [ ] **Đóng gói `0306368_LeVanKhuyen_De1.zip`** gồm PDF, 2 file `.drawio`, mã nguồn, video. Nhật ký AI nằm trong phụ lục của PDF.
  - Bỏ `bin/`, `obj/`, `.vs/`.
  - Thư mục `Etabs/` nặng khoảng 183 MB. Chỉ cần giữ `.EDB`, `.e2k`, `chuyenvi.csv`; bỏ `.Y*`, `.K_*`, `.msh`, `.OUT`.
  - Giải nén ra thư mục mới, ngắt mạng, build và chạy lại một lần.

## 2. Rủi ro mất điểm

- [ ] **Tự chụp ảnh và tự đo lại.** Ảnh ETABS/AutoCAD và số đo A5, D3, E3 do AI thực hiện. Đề (mục 1 và 6) yêu cầu sinh viên tự làm. Bảng 2.1 và 2.3 đang trùng hệt số với bài của Tuyến. Nếu muốn giữ, hỏi giảng viên trước.
- [ ] **Bổ sung nhật ký AI** (cả `AI_LOG.md` và Bảng PL.1). 49/63 file mã ghi dùng Claude ngày 21/12 hoặc 26/12, nhưng nhật ký chỉ bắt đầu từ 27/12. Ghi đúng việc đã diễn ra, kể cả việc phần này lấy từ bài của Thịnh, kèm prompt chính.
- [ ] **Mã giống bài thành viên khác.** Bỏ qua tên và chú thích, khoảng 74% số dòng trùng với bài Thịnh và khoảng 74% trùng với bài Tuyến. Chỉ 11 file ghi nguồn từ Lab 12–14 của giảng viên. Hỏi giảng viên phần dùng chung có được chấp nhận không, và tự viết lại phần cần thiết.
- [ ] **Nguồn [6], [7], [8] không được dẫn trong bài.** Thêm chỗ dẫn đúng nội dung hoặc bỏ khỏi danh sách. Có thể gắn [7] (DXF) vào phần xuất DXF ở mục 3.2.
- [ ] **Mở tay từng link tài liệu** và đối chiếu nội dung đã trích. [3] và [7] đang trỏ về trang chủ, nên thay bằng link đúng bài viết.

## 3. Chuẩn bị vấn đáp (2,0 điểm, không dùng AI)

- [ ] Chỉ được đoạn mã của từng cơ chế:
  - Cắt mặt phẳng với tam giác: `Khuyen.Core/Section2D/MeshPlaneSlicer.cs`
  - Ghép vòng kín: `Khuyen.Core/Section2D/ContourLoopBuilder.cs`
  - Tô hatch 45°: `Khuyen.Core/Section2D/HatchGenerator.cs`
  - Dời tâm xoay và ma trận LookAt: `CameraTools.cs`, `CameraMatrixInfo.cs` trong `Khuyen.Core/Interaction/`
  - Biến dạng và tô màu: `DisplacementField.cs`, `ColorMap.cs` trong `Khuyen.Core/Analysis/`
- [ ] Tập sửa nhỏ khi tắt AI: đổi góc hoặc khoảng cách hatch, đổi khoảng Slider `k`, đổi thang màu.
- [ ] Giải thích được mọi câu ghi [Dữ kiện] và [Suy luận] trong báo cáo.
