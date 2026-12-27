# BTL MiniProject – Đề 1: CSI ETABS (Dương Văn Tuyến – 0314968 – Lớp 68TH1)

Chương trình WPF/.NET 8 mô phỏng lõi đồ họa của ETABS, tập trung chuyên sâu vào **Minh họa đặc trưng Đề 1 (Biến dạng khung phẳng + bản đồ màu)** và 3 chủ đề **A, B, E**. Chạy 100% offline, không dùng gói NuGet.

## Cách chạy chương trình
1. Mở **`Tuyen.sln`** (định dạng cổ điển, mọi bản Visual Studio đều mở được) hoặc `Tuyen.slnx`.
2. Chọn **Build → Rebuild Solution**, đặt `Tuyen` làm Startup Project rồi bấm **F5**.
3. Chạy bằng terminal: `dotnet run --project Tuyen\Tuyen.csproj`.
4. Chạy bộ kiểm thử tự động: `dotnet run --project Tuyen.Tests` (kết quả mong đợi: **`KẾT QUẢ: 229 đạt, 0 lỗi`**).

## Cấu trúc Solution
| Thư mục | Nội dung |
|---|---|
| `Tuyen.Core` | Thư viện lõi không phụ thuộc WPF: Chủ đề A (đồng bộ Mức 2 với nhóm), Biến dạng (DT1–DT2), 4 chế độ đồ họa + 5 giai đoạn Pipeline + Contour vỏ sàn (B), Bộ sinh 5k–20k + MeshBatcher + SpatialChunkIndex + FrustumCuller + Benchmark CSV (E) |
| `Tuyen` | Giao diện WPF nền tối chia tab theo chủ đề: `B Hiển thị` (4 nút chế độ, dải 5 giai đoạn Pipeline) \| `E Hiệu năng` (5k–20k) \| `A Mô hình` (mặt bằng & dựng hình) \| `Biến dạng` (kèm Contour sàn). Tab B và E có hàng ô số đo FPS/DrawCalls/Culled%/RAM ở trên |
| `Tuyen.Tests` | Chương trình console kiểm thử tự động (`229` kiểm thử, không cần NuGet) |

## Tóm tắt chức năng nổi bật
- **Chủ đề A (Đồng bộ Mức 2):** Nhà mẫu 3×4×3 (`60` cột, `93` dầm, `36` sàn, `199,53 m³`), tường 4 nút, sàn có lỗ mở, bộ công cụ dựng hình trên mặt bằng (Một tầng / Mọi tầng), đổi tiết diện & chiều dày hàng loạt + Undo/Redo, sửa lưới/tầng, lưu/mở `.etabsmini`.
- **Chủ đề B & Minh họa đặc trưng Đề 1:**
  - Chuyển đổi tức thời **4 chế độ hiển thị** trên cùng 1 mô hình: `Wireframe` (đường trục 1D) → `HiddenLine` (tô mặt nền ghi Z-Buffer che khuất cạnh sau + trích cạnh sắc) → `Shaded` (Extrude + Lambert Diffuse) → `Realistic` (Phong đầy đủ `Diffuse + Specular` chỉnh `SpecularPower`, 2 nguồn sáng xoay góc Azimuth/Elevation, độ trong suốt sàn `Opacity`) kèm **5 đèn trạng thái Graphics Pipeline**.
  - Khung phẳng biến dạng `P = P₀ + k·u` (`k = 0..200`), bản đồ màu `|u|` + nạp `Etabs/chuyenvi.csv` khớp 80/80 nút + **Contour chuyển vị trên phần tử vỏ sàn (B5)** nội suy song tuyến tính lưới con 4×4 (hỗ trợ cả Gouraud mượt lẫn phân bậc 8 dải màu).
- **Chủ đề E (Trọng tâm):** Sinh nhanh `O(N)` các mốc **`5.000 / 10.000 / 15.000 / 20.000` cấu kiện** (`60.000–240.000` tam giác), bật/tắt độc lập 3 kỹ thuật tối ưu (**`Mesh Batching`**, **`Freeze()`**, **`Frustum Culling` 6 mặt phẳng + Spatial Chunks**), HUD đo `FPS / Frame ms / Build ms / DrawCalls / Culled % / RAM MB`, chế độ `Auto-Orbit 360°`, nút `Zoom cận góc` kiểm chứng culling và nút **Chạy Benchmark 5 cấu hình & Xuất CSV**.
