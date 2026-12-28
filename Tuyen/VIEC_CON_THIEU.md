# Việc còn thiếu: Dương Văn Tuyến (0314968, 68TH1)

Đề 1 ETABS, solution `Tuyen` (chủ đề A, B, E). Rà theo `BTL MiniProject - De bai_1.docx` ngày 28/12/2026.

## Đã đạt, không cần làm thêm

- Build Release: 0 lỗi, 0 cảnh báo. Test: 229/229 đạt. App mở được.
- Có minh họa bắt buộc của Đề 1: biến dạng khung phẳng, Slider `k`, tô màu theo chuyển vị.
- Có đủ chức năng của 3 chủ đề tự chọn A, B, E; riêng số FPS của chủ đề E cần đo lại (mục 1).
- Báo cáo đủ 6 chủ đề A–F, chỉ còn trống Bảng 3.2. Chương 1 dài 2 trang, Chương 2–4 khoảng 8 trang (đề cho 5–8).
- Có đủ 2 file `.drawio`. Mọi file mã đều có header.

## 1. Đo lại FPS (làm trước tiên)

Bộ đo FPS đã sửa ngày 28/12/2026 (`Tuyen/FpsMonitor.cs`, `MeasureFpsAsync` trong `Tuyen/MainWindow.Performance.cs`). Bản cũ chỉ kịp ghi 1–2 khung ở mô hình 20.000 cấu kiện nên báo sai, ví dụ 533 FPS.

- [ ] **Chạy lại benchmark trên máy của Tuyến**: cắm sạc, đóng app nặng, mở tab "E Hiệu năng", chọn quy mô, bấm "Nạp mô hình lớn", "Chạy Benchmark 5 cấu hình", rồi "Xuất CSV…". Không thu nhỏ cửa sổ khi đang đo.
- [ ] **Điền Bảng 3.2**: 5 dòng còn `[TỰ ĐO]`, `[10k/20k]`, `[số chunk]`. Ghi kèm CPU, GPU, RAM, độ phân giải và tần số quét màn hình.
- [ ] **Viết lại đoạn nhận xét FPS ở mục 3.2** (63, 533, 144 FPS) và **chụp lại Hình 3.4**: cả hai dùng số của bộ đo cũ. Câu "chỉ Batching nhanh hơn bật cả ba" không còn đúng trong lần chạy thử sau khi sửa.
- [ ] **Thêm dòng nhật ký "sửa bộ đo FPS"** từ `AI_LOG.md` vào Bảng PL.1 của báo cáo.
- [ ] Khi so FPS bằng mắt trên ô số đo, bật "Auto-Orbit 360°". Cảnh đứng yên không phản ánh tốc độ vẽ. FPS chạm tần số quét màn hình là đã tới trần, lúc đó so thêm thời gian dựng và số lệnh vẽ.

## 2. Phải có mới nộp được

- [ ] **Quay video 3–5 phút**: thao tác trên ETABS thật và chạy app `Tuyen`.
- [ ] **Bấm thử từng chức năng của app** trước khi quay. Lần rà này mới kiểm build, test và việc app mở được.
- [ ] **Hoàn thiện báo cáo**: xóa hộp "LƯU Ý BẢN NHÁP" ở trang bìa, rồi xuất PDF. Kiểm lại số trang trên bản PDF, vì Chương 2–4 đang sát mức 8 trang.
- [ ] **Đóng gói `0314968_DuongVanTuyen_De1.zip`** gồm PDF, 2 file `.drawio`, mã nguồn, video. Nhật ký AI nằm trong phụ lục của PDF.
  - Bỏ `bin/`, `obj/`, `.vs/`.
  - Thư mục `Etabs/` nặng khoảng 183 MB. Chỉ cần giữ `.EDB`, `.e2k`, `chuyenvi.csv`; bỏ `.Y*`, `.K_*`, `.msh`, `.OUT`.
  - Giải nén ra thư mục mới, ngắt mạng, build và chạy lại một lần.

## 3. Rủi ro mất điểm

- [ ] **Tự chụp ảnh và tự đo lại.** Ảnh ETABS/AutoCAD và số đo A5, D3, E3 do AI thực hiện trên máy của Khuyến. Đề (mục 1 và 6) yêu cầu sinh viên tự làm. Bảng 2.1 và 2.3 đang trùng hệt số với bài của Khuyến. Nếu muốn giữ, hỏi giảng viên trước.
- [ ] **Bổ sung nhật ký AI** (cả `AI_LOG.md` và Bảng PL.1). 47/62 file mã ghi dùng Claude ngày 21/12 hoặc 26/12, nhưng nhật ký chỉ bắt đầu từ 27/12. Ghi đúng việc đã diễn ra, kể cả việc phần này lấy từ bài của Thịnh, kèm prompt chính.
- [ ] **Mã giống bài thành viên khác.** Bỏ qua tên và chú thích, khoảng 72% số dòng trùng với bài Thịnh và khoảng 73% trùng với bài Khuyến. Chỉ 11 file ghi nguồn từ Lab 12–14 của giảng viên. Hỏi giảng viên phần dùng chung có được chấp nhận không, và tự viết lại phần cần thiết.
- [ ] **Nguồn [6], [7], [8] không được dẫn trong bài.** Thêm chỗ dẫn đúng nội dung hoặc bỏ khỏi danh sách. Có thể gắn [6] vào Frustum Culling và [7] vào Freeze ở mục 3.2.
- [ ] **Mở tay từng link tài liệu** và đối chiếu nội dung đã trích. [3] và [5] ghi tên bài cụ thể nhưng link trỏ về trang chủ, nên thay bằng link đúng bài viết. [6] chưa có link.

## 4. Chuẩn bị vấn đáp (2,0 điểm, không dùng AI)

- [ ] Chỉ được đoạn mã của từng cơ chế:
  - 4 chế độ hiển thị: `Tuyen.Core/Pipeline/DisplayPipeline.cs`, `Tuyen/SceneBuilder.cs`
  - Contour sàn: `Tuyen.Core/Pipeline/ShellContourBuilder.cs`
  - Gộp lưới: `Tuyen.Core/Performance/MeshBatcher.cs`
  - Loại bỏ ngoài khối nhìn: `FrustumCuller.cs`, `SpatialChunkIndex.cs` trong `Tuyen.Core/Performance/`
  - Biến dạng và tô màu: `DisplacementField.cs`, `ColorMap.cs` trong `Tuyen.Core/Analysis/`
- [ ] Giải thích được cách tính FPS (số khung / thời gian), vì sao phải làm nóng trước khi đo, và vì sao Freeze giảm thời gian dựng nhưng gần như không tăng FPS.
- [ ] Tập sửa nhỏ khi tắt AI: đổi độ bóng, đổi số bậc màu contour, đổi khoảng Slider `k`.
- [ ] Giải thích được mọi câu ghi [Dữ kiện] và [Suy luận] trong báo cáo.
