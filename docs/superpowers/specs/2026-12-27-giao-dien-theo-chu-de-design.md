# Thiết kế: giao diện 3 solution theo chủ đề (Đề 1 – ETABS)

**Ngày:** 27/12/2026 · **Trạng thái:** đã được người dùng duyệt trong hội thoại.

## Mục đích
Mở chương trình lên là thấy ngay sinh viên làm chủ đề nào, phục vụ chụp ảnh Chương 3, quay video và vấn đáp.

| Solution | Chủ đề | Tinh thần giao diện | Màu nhấn |
|---|---|---|---|
| Khuyến | A, C, F | Bàn vẽ kỹ thuật, bản vẽ mặt cắt làm trung tâm | Xanh than |
| Thịnh | A, C, D | Bàn thao tác: chọn, bắt điểm, camera | Cam (cùng màu tô sáng khi chọn) |
| Tuyến | A, B, E | Phòng đo đồ họa, nền tối, khung 3D và số đo làm trung tâm | Xanh lơ trên nền than |

## Các hướng đã cân nhắc
1. Chỉ đổi màu và sửa lỗi che chữ: nhanh nhưng 3 bài vẫn cùng bố cục.
2. **Sắp lại bố cục theo chủ đề, giữ nguyên tính năng và phần tính toán (đã chọn).**
3. Như 2 và thêm tính năng: sinh viên phải học thêm mã, không cần thiết.

## Bố cục
Cả ba thay nhóm nút "Chế độ" bằng dải tab đầu cửa sổ, mỗi tab ghi chữ cái chủ đề. "Biến dạng" (minh họa đặc trưng, bắt buộc) luôn là một tab.

**Khuyến** – `F Mặt cắt` (mở đầu tiên) · `F Mặt đứng` · `A Mặt bằng & vẽ` · `Biến dạng`
- Trái: bản vẽ 2D, rộng nhất. Phải: 3D ở trên, bảng điều khiển ở dưới.
- Bảng dưới: tab F hiện Camera, ma trận View, Set Limits (C); tab A hiện thuộc tính và sao chép; tab Biến dạng hiện hệ số k.
- Tab Biến dạng ẩn bản vẽ 2D, khung biến dạng chiếm hết bề ngang.
- Sửa chữ đè: tên tầng trên mặt đứng, nhãn cột sát mép phải của mặt cắt.

**Thịnh** – `D Chọn & bắt điểm` (mở đầu tiên) · `A Dựng hình` · `C Camera & giới hạn` · `Biến dạng`
- Dải dưới hiện to: kiểu bắt điểm, tọa độ, kiểu khung chọn, số cấu kiện đang chọn, kèm chú giải ký hiệu.
- Cột công cụ vẽ chỉ có ở tab A. Tab C và Biến dạng ẩn mặt bằng để 3D rộng.

**Tuyến** – `B Hiển thị` (mở đầu tiên) · `E Hiệu năng` · `A Mô hình` · `Biến dạng`
- Hàng ô số đo phía trên: FPS, ms/khung, Build, Draw calls, Culled, Tam giác, RAM.
- 4 chế độ hiển thị là 4 nút dưới khung 3D. Tab B có dải 5 giai đoạn đường ống đồ họa ở đáy.
- Mặt bằng chỉ có ở tab A. Thanh trạng thái ghi đúng số cấu kiện của mô hình lớn ở tab E.

## Ràng buộc
- Không đổi thư viện Core, kết quả tính, phím tắt, thao tác chuột, màu cột/dầm/sàn.
- Không thêm gói NuGet, chạy offline.
- Mỗi solution tự chứa mã của mình, không tham chiếu chéo.
- Chọn công cụ vẽ từ menu ở bất kỳ tab nào đều đưa về tab A.
- Đổi qua lại giữa các tab mô hình giữ nguyên vùng chọn và góc nhìn.
- Dùng được từ cỡ cửa sổ 920×500.

## Lỗi hiển thị phát hiện khi khảo sát, sửa cùng đợt
Tuyến: chế độ Hidden Line ra một khối trắng không có nét, Wireframe ra nét trắng trên nền sáng. Nguyên nhân: vật liệu chỉ có phần phát sáng nên WPF cộng màu với nền phía sau. Cách sửa: lót một lớp khuếch tán màu đen dưới lớp phát sáng.

## Không làm
Không sửa báo cáo `.docx`, không thêm tính năng mới, không đổi mô hình ETABS.
