# Việc còn thiếu: Dương Văn Tuyến (0314968, 68TH1)

Đề 1 ETABS, solution `Tuyen` (chủ đề A, B, E). Rà theo `BTL MiniProject - De bai_1.docx`, cập nhật lần 2 ngày 28/12/2026 (sau commit `968a37a`).

## Đã đạt, không cần làm thêm

- Build Release: 0 lỗi, 0 cảnh báo. Test: 229/229 đạt. App mở được.
- Có minh họa bắt buộc của Đề 1: biến dạng khung phẳng, Slider `k`, tô màu theo chuyển vị.
- Có đủ chức năng của 3 chủ đề tự chọn A, B, E. Bảng 3.2 đã có số FPS đo lại.
- Báo cáo đủ 6 chủ đề A–F, không còn ô trống. Đếm bằng Word: Chương 1 dài 2 trang, Chương 2–4 dài 8 trang (trang 4–11; đề cho 5–8).
- Có đủ 2 file `.drawio`. Mọi file mã đều có header.

## 1. Hoàn tất phần FPS (chủ đề E)

Đã xong: sửa bộ đo FPS, điền Bảng 3.2 bằng số đo mới (5.000, 10.000 và hai lượt 20.000 cấu kiện), viết lại đoạn nhận xét ở mục 3.2.

- [ ] **Chụp lại Hình 3.4** bằng app đã sửa bộ đo, rồi bỏ phần ghi chú trong ngoặc ở tên hình. Ảnh hiện tại chụp trên máy của Khuyến và còn số FPS cũ.
- [ ] **Ghi thêm độ phân giải màn hình** vào tên Bảng 3.2 (đã có CPU, GPU, RAM và 144 Hz).
- [ ] **Lưu file CSV benchmark** làm minh chứng cho Bảng 3.2. Trong repo chưa có file này.
- [ ] **Thêm dòng nhật ký riêng cho việc sửa bộ đo FPS ngày 28/12**, kèm prompt, vào Bảng PL.1 và `AI_LOG.md`. Hiện PL.1 chỉ nhắc việc này trong ô kiểm chứng của một dòng 27/12.

## 2. Phải có mới nộp được

- [ ] **Quay video 3–5 phút**: thao tác trên ETABS thật và chạy app `Tuyen`.
- [ ] **Bấm thử từng chức năng của app** trước khi quay. Lần rà này mới kiểm build, test và việc app mở được.
- [ ] **Hoàn thiện báo cáo**: xóa hộp "LƯU Ý BẢN NHÁP" ở trang bìa, rồi xuất PDF và bỏ chữ `NHAP` trong tên file. Kiểm lại số trang trên bản PDF, vì Chương 2–4 đang đúng mức tối đa 8 trang.
- [ ] **Đóng gói `0314968_DuongVanTuyen_De1.zip`** gồm PDF, 2 file `.drawio`, mã nguồn, video. Nhật ký AI nằm trong phụ lục của PDF.
  - Bỏ `bin/`, `obj/`, `.vs/`.
  - Đề không yêu cầu nộp hay xóa thư mục `Etabs/` (183 MB). Để zip nhẹ, chỉ đưa vào `.EDB`, `.e2k`, `chuyenvi.csv` (khoảng 2 MB), bỏ `.Y*`, `.K_*`, `.msh`, `.OUT`.
  - Copy bài ra thư mục mới rồi mới lọc. Không xóa trong repo, vì file kết quả còn cần khi quay video biến dạng.
  - Giữ đúng đường dẫn `Etabs/chuyenvi.csv`, vì test đọc file này.
  - Giải nén ra thư mục mới, ngắt mạng, build và chạy lại một lần.

## 3. Rủi ro mất điểm

- [ ] **Ảnh và số đo ETABS phải do Tuyến tự làm.** Bảng PL.1 đang ghi ảnh ETABS/AutoCAD và số đo A5, D3, E3 do AI thực hiện trên máy của Khuyến; Bảng 2.1 và 2.3 trùng hệt số với bài của Khuyến. Nếu đã tự làm, thay ảnh và số đo của mình vào báo cáo và giữ file gốc làm minh chứng. Nếu chưa, làm lại hoặc hỏi giảng viên (đề mục 1 và 6).
- [ ] **Xác nhận nhật ký AI.** Nhóm cho biết (28/12) bản `AI_LOG.md` mới nhất là bản đúng, các phần còn lại do chủ solution tự làm. Riêng bài Tuyến hiện không có file này (xóa cả file ở commit `b4036ae`), nên cần tạo lại hoặc chỉ dùng Bảng PL.1. Ngoài ra, Bảng PL.1 của báo cáo vẫn ghi Claude khảo sát ETABS, chụp ảnh, đo A5/D3/E3 và "Sinh viên chưa tự lặp lại các phép đo". Tuyến tự đối chiếu: việc nào có dùng AI thì phải ghi vào cả hai nơi; việc nào đã tự làm lại thì thay bằng ảnh, số đo của mình rồi mới sửa Bảng PL.1.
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
