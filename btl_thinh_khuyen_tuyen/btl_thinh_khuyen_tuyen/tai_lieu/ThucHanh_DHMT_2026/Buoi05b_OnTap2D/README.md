# Buổi 5b – Bài tập ôn tập vẽ 2D (sau Lab 05)

| Tệp / thư mục | Dành cho | Nội dung |
|---|---|---|
| `DeBai_OnTap2D_3Bai.docx` | Sinh viên | Đề 3 bài, sơ đồ tham số, bảng tham số (ký hiệu ↔ tên thuộc tính), hình kết quả mẫu, thang điểm |
| `HuongDan_GV_OnTap2D_3Bai.docx` | **Chỉ giảng viên** | Lời giải từng bước, mã chính, đáp số theo số liệu cá nhân, lỗi thường gặp, biểu điểm |
| `LoiGiai_GV/OnTap2D_Bai1_DamSan` | **Chỉ giảng viên** | Dầm chữ nhật liền sàn, nét cắt lìa |
| `LoiGiai_GV/OnTap2D_Bai2_MongDon` | **Chỉ giảng viên** | Móng đơn: mặt cắt + mặt bằng bố trí cốt thép |
| `LoiGiai_GV/OnTap2D_Bai3_CocKhoanNhoi` | **Chỉ giảng viên** | Mặt cắt ngang cọc khoan nhồi tròn |
| `_NguonTaiLieu` | Giảng viên | Mã Python dựng hai tệp Word và hình |

Mỗi project lời giải mở bằng tệp `.slnx` hoặc `.csproj` (Visual Studio 2022, .NET 8). Các tệp khung (P2, DimensionSpec, Painter,
DrawingView, Hatch, Scene) lấy nguyên từ dự án mẫu trống Lab 05, chỉ đổi namespace.

Tình trạng kiểm tra: lớp mô hình và lớp bản vẽ của cả ba bài đã chạy thử (qua lớp giả lập WPF xuất SVG – hình trong đề là ảnh
sinh từ chính mã này). `MainWindow.xaml` / `MainWindow.xaml.cs` **chưa dịch trên Windows**: cần F5 một lần trước khi dùng.
