# Bài mẫu – Hình lập phương 3D có màu và texture PNG

Đồ họa máy tính – HUCE. Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng

## Chạy chương trình
1. Mở `BaiMau_LapPhuong3D.csproj` bằng Visual Studio 2022 (cần .NET 8, workload ".NET desktop development").
2. Bấm F5. Không cần Internet, không dùng gói NuGet.
3. Ảnh trong `Textures/` tự chép ra thư mục chạy (khai báo `CopyToOutputDirectory` trong `.csproj`).

## Cấu trúc
| Tệp | Nội dung |
|---|---|
| `CubeBuilder.cs` | **Bước 1–5**: điểm đặt, 8 góc, 24 đỉnh + 36 chỉ số tam giác, UV, pháp tuyến |
| `MaterialFactory.cs` | **Bước 6**: vật liệu màu, texture, texture lặp, texture phủ màu, đọc PNG |
| `SceneHelpers.cs` | đèn, trục tọa độ, que pháp tuyến, dấu điểm đặt |
| `MainWindow.xaml(.cs)` | ô nhập (mm), chọn vật liệu, camera xoay, bảng dữ liệu lưới |

## 6 bước dựng một khối
1. **Điểm đặt** – tâm mặt đáy O' (X0; Y0; Z0). Tọa độ thế giới = O' + tọa độ cục bộ.
2. **Tọa độ đỉnh** – 8 góc: 0..3 ở đáy, 4..7 ở trên, ngược kim đồng hồ nhìn từ trên.
3. **Triangle indices** – mỗi mặt 4 đỉnh riêng (24 đỉnh), chia (0,1,2) + (0,2,3), ngược kim đồng hồ nhìn từ ngoài.
4. **Tọa độ texture** – (0;1) (1;1) (1;0) (0;0): v hướng xuống.
5. **Pháp tuyến** – vector đơn vị hướng ra ngoài; mặt nghiêng tính bằng tích có hướng.
6. **Vật liệu** – `DiffuseMaterial` + `SolidColorBrush` / `ImageBrush`; `BackMaterial` đỏ để phát hiện mặt sai chiều.

Đọc kèm: `HuongDan_BaiMau_LapPhuong3D.docx`. Bài thực hành tiếp theo: `DeBai_ThucHanh_Mong3D.docx`.
