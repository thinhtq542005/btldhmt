# Đồ họa máy tính – Mã nguồn thực hành Buổi 1–5

Giảng viên: **ThS. Nguyễn Văn Hải** – hainv1@huce.edu.vn  
NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)

## Yêu cầu
- Windows 10/11, Visual Studio 2022 (workload **.NET desktop development**)
- .NET 8 SDK

## Cấu trúc
| Thư mục | Nội dung |
|---|---|
| `Buoi01_WpfShapes_LuoiTruc/` | Lab 01: WPF Shapes (XAML) và lưới trục công trình (C#) + `PhieuThucHanh_Lab01.docx` |
| `Buoi02_Raster/` | Lab 02: DDA, Bresenham, Midpoint Circle, Flood Fill trên `WriteableBitmap` + `PhieuThucHanh_Lab02.docx` |
| `Buoi03_Vector2D/` | Lab 03: Window–Viewport (zoom/pan), Shape/Geometry/FillRule, hit testing, Bézier – de Casteljau, RGB/HSV, trộn alpha, các loại Brush + `PhieuThucHanh_Lab03.docx` |
| `Buoi04_Transform2D/` | Lab 04: ma trận đồng nhất 3 × 3, kết hợp các phép biến đổi (composition), quay/tỷ lệ quanh điểm, RenderTransform/LayoutTransform, zoom/pan bằng MatrixTransform + `PhieuThucHanh_Lab04.docx` |
| `Buoi05_TH1_BanVe2D/` | Thực hành 1 (bài mẫu): lưới trục, mặt cắt dầm BTCT, tiết diện thép I; OnRender, Geometry.Transform, FormattedText, DrawingBrush (hatch), đường kích thước + `PhieuThucHanh_TH1.docx` |
| `DoHoaMayTinh_ThucHanh.sln` | Solution chứa cả năm dự án |

## Cách chạy
1. Mở `DoHoaMayTinh_ThucHanh.sln` bằng Visual Studio 2022.
2. Chuột phải dự án cần chạy → **Set as Startup Project**.
3. Nhấn **F5**.

Hoặc dùng dòng lệnh: `dotnet run --project Buoi05_TH1_BanVe2D/Lab05_TH1_BanVe2D.csproj`

## Ghi chú
- `Buoi02_Raster/RasterAlgorithms.cs` không phụ thuộc WPF; các thuật toán đã được kiểm thử tự động
  (20 000 đoạn thẳng ngẫu nhiên: đúng điểm đầu – cuối, liên thông 8, sai số ≤ 0,5 điểm ảnh;
  đường tròn r = 0…60: sai số bán kính ≤ 0,5 và biên khép kín với tô loang 4 liên thông).
- Hệ tọa độ `PixelCanvas`: gốc dưới-trái, y hướng lên (trùng với lý thuyết).
- `Buoi03_Vector2D/`: các lớp `ViewportMapper`, `Geometry2D`, `BezierMath`, `ColorMath` không phụ thuộc WPF; giao diện chia 4 tab,
  mỗi tab một tệp partial `MainWindow.*.cs`. Nút "Ví dụ trên slide" (tab 3) đặt đúng 4 điểm điều khiển của bài tính tay.
- `Buoi04_Transform2D/`: `Matrix3` dùng quy ước vector cột của bài giảng (P′ = M·P); `Matrix` của WPF là chuyển vị.
  Tab 1 tự kiểm tra ma trận tự tính với `TransformGroup.Value` và in "KHỚP" khi trùng nhau.
- `Buoi05_TH1_BanVe2D/`: tầng mô hình (`GridSystem`, `BeamSection`, `ISection`, `DimensionSpec`) không phụ thuộc WPF,
  dùng lại trong MiniProject3D; `DrawingView` tự vẽ bằng `OnRender`, zoom/pan giữ nguyên nét và cỡ chữ.
