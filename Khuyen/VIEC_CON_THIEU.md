# Việc còn thiếu: Lê Văn Khuyến (0306368, 68TH1)

Đề 1 ETABS, solution `Khuyen` (chủ đề A, C, F). Rà theo `BTL MiniProject - De bai_1.docx`, cập nhật lần 2 ngày 28/12/2026 (sau commit `968a37a`).

## Đã đạt, không cần làm thêm

- Build Release: 0 lỗi, 0 cảnh báo. Test: 232/232 đạt. App mở được.
- Có minh họa bắt buộc của Đề 1: biến dạng khung phẳng, Slider `k`, tô màu theo chuyển vị.
- Đủ 3 chủ đề tự chọn: A, C, F.
- Báo cáo đủ 6 chủ đề A–F, không còn ô trống. Đếm bằng Word: Chương 1 dài 2 trang, Chương 2–4 dài 8 trang (trang 4–11; đề cho 5–8).
- Có đủ 2 file `.drawio`. Mọi file mã đều có header.

## 1. Phải có mới nộp được

- [ ] **Quay video 3–5 phút**: thao tác trên ETABS thật và chạy app `Khuyen`.
- [ ] **Bấm thử từng chức năng của app** trước khi quay. Lần rà này mới kiểm build, test và việc app mở được.
- [ ] **Xuất báo cáo ra PDF**, bỏ chữ `NHAP` trong tên file (hộp lưu ý bản nháp ở trang bìa đã xóa). Kiểm lại số trang trên bản PDF, vì Chương 2–4 đang đúng mức tối đa 8 trang.
- [ ] **Đóng gói `0306368_LeVanKhuyen_De1.zip`** gồm PDF, 2 file `.drawio`, mã nguồn, video. Nhật ký AI nằm trong phụ lục của PDF.
  - Bỏ `bin/`, `obj/`, `.vs/`.
  - Đề không yêu cầu nộp hay xóa thư mục `Etabs/` (183 MB). Để zip nhẹ, chỉ đưa vào `.EDB`, `.e2k`, `chuyenvi.csv` (khoảng 2 MB), bỏ `.Y*`, `.K_*`, `.msh`, `.OUT`.
  - Copy bài ra thư mục mới rồi mới lọc. Không xóa trong repo, vì file kết quả còn cần khi quay video biến dạng.
  - Giữ đúng đường dẫn `Etabs/chuyenvi.csv`, vì test đọc file này.
  - Giải nén ra thư mục mới, ngắt mạng, build và chạy lại một lần.

## 2. Rủi ro mất điểm

- [ ] **Ảnh và số đo ETABS phải do Khuyến tự làm.** Bảng PL.1 đang ghi ảnh ETABS/AutoCAD và số đo A5, D3, E3 do AI thực hiện; Bảng 2.1 và 2.3 trùng hệt số với bài của Tuyến. Nếu đã tự làm, thay ảnh và số đo của mình vào báo cáo và giữ file gốc làm minh chứng. Nếu chưa, làm lại hoặc hỏi giảng viên (đề mục 1 và 6).
- [ ] **Xác nhận nhật ký AI.** Nhóm cho biết (28/12) `AI_LOG.md` hiện tại là bản đúng, các phần không ghi trong đó do chủ solution tự làm. Bản này bỏ dòng 28/12 so với trước commit `b4036ae`, trong khi Bảng PL.1 của báo cáo vẫn ghi Claude khảo sát ETABS, chụp ảnh, đo A5/D3/E3 và "Sinh viên chưa tự lặp lại các phép đo". Khuyến tự đối chiếu: việc nào có dùng AI thì phải ghi vào cả hai nơi; việc nào đã tự làm lại thì thay bằng ảnh, số đo của mình rồi mới sửa Bảng PL.1.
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
