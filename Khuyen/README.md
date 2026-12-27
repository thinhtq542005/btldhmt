# BTL MiniProject – Đề 1: CSI ETABS (Lê Văn Khuyến – 0306368 – Lớp 68TH1)

Chương trình WPF/.NET 8 mô phỏng lõi đồ họa của ETABS, tập trung chuyên sâu vào **Minh họa đặc trưng Đề 1 (Biến dạng khung phẳng + bản đồ màu)** và 3 chủ đề **A, C, F**. Chạy 100% offline, không dùng gói NuGet.

## Cách chạy chương trình
1. Mở **`Khuyen.sln`** (định dạng cổ điển, mọi bản Visual Studio đều mở được) hoặc `Khuyen.slnx`.
2. Chọn **Build → Rebuild Solution**, đặt `Khuyen` làm Startup Project rồi bấm **F5**.
3. Chạy bằng terminal: `dotnet run --project Khuyen\Khuyen.csproj`.
4. Chạy bộ kiểm thử tự động: `dotnet run --project Khuyen.Tests` (kết quả mong đợi: **`KẾT QUẢ: 232 đạt, 0 lỗi`**).

## Cấu trúc Solution
| Thư mục | Nội dung |
|---|---|
| `Khuyen.Core` | Thư viện lõi không phụ thuộc WPF: Chủ đề A (đồng bộ Mức 2 với nhóm), Biến dạng (DT1–DT2), Camera & Ma trận LookAt & Set Limits (C), Cắt giao tuyến tam giác + Hatch 45° + Elevation + Xuất DXF R12 (F) |
| `Khuyen` | Giao diện WPF chia tab theo chủ đề: `F Mặt cắt` \| `F Mặt đứng` \| `A Mặt bằng & vẽ` \| `Biến dạng`. Bản vẽ 2D ở bên trái; 3D (mặt phẳng cắt bán trong suốt + tâm xoay Pivot) và bảng Camera, Set Limits (C) ở bên phải |
| `Khuyen.Tests` | Chương trình console kiểm thử tự động (`232` kiểm thử, không cần NuGet) |

## Tóm tắt chức năng nổi bật
- **Chủ đề A (Đồng bộ Mức 2):** Nhà mẫu 3×4×3 (`60` cột, `93` dầm, `36` sàn, `199,53 m³`), tường 4 nút, sàn có lỗ mở, bộ công cụ dựng hình trên mặt bằng (Một tầng / Mọi tầng), đổi tiết diện & chiều dày hàng loạt + Undo/Redo, sửa lưới/tầng (cấu kiện nội suy đi theo), lưu/mở tệp `.etabsmini`.
- **Minh họa đặc trưng Đề 1 (B):** Biến dạng khung phẳng theo trục lưới (`1–4`, `A–E`), thanh trượt `k = 0..200`, bản đồ màu theo độ lớn `|u|` (không phụ thuộc `k`), nạp/xuất CSV (khớp `80/80` nút với `Etabs/chuyenvi.csv`).
- **Chủ đề C (Nâng sâu):** Orbit quanh tâm cấu kiện chọn bằng `RebasePivot` không giật góc nhìn, đánh dấu tâm xoay Pivot bằng khối chữ thập vàng 3D, Zoom tại con trỏ chuột, Zoom Extents, chuyển Phối cảnh ↔ Trực giao, Slider **FOV (Aperture 20°–90°)**, hiển thị trực tiếp **Ma trận quan sát LookAt 4×4**, và **Set Limits** kèm nút thí nghiệm C7 (`X ∈ [0..9 m]`).
- **Chủ đề F (Trọng tâm):** Cắt giao tuyến thực `Plane–Triangle` tại cao độ `z_cut` bất kỳ (Slider dọc + 4 preset `1.80 / 5.40 / 6.95 / 7.14 m`) → ghép vòng kín (`ContourLoopBuilder`) → tô ký hiệu vật liệu **Hatch 45°** (chừa trống lỗ mở sàn) + phân biệt **nét cắt đậm / nét thấy mảnh / nét đứt dầm trên** + nhãn tiết diện tự cập nhật khi sửa ở Chủ đề A + mặt phẳng cắt bán trong suốt trên 3D + đối chiếu `Story Plan (ETABS)` & `Elevation` theo trục + **Xuất `.DXF` chuẩn AutoCAD R12** mở được trực tiếp bằng AutoCAD.
