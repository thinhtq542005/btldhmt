# BTL MiniProject – Đề 1: ETABS (Đồ họa máy tính, HUCE)

Chương trình WPF/.NET 8 mô phỏng phần lõi đồ họa của ETABS. Chạy offline, không cần NuGet.

## Chạy chương trình
1. Mở **`btl_thinh_khuyen_tuyen.sln`** bằng *File → Open → Project/Solution* trong Visual Studio (định dạng `.sln` cổ điển, mọi phiên bản đều mở được). Tệp `.slnx` cùng nội dung chỉ dùng được với Visual Studio mới hỗ trợ định dạng đó – nếu không mở được thì bỏ qua nó.
2. Chờ Visual Studio khôi phục xong (gói NuGet: không có, nên rất nhanh), chọn **Build → Rebuild Solution**.
3. Đặt `btl_thinh_khuyen_tuyen` (project WPF) làm Startup Project rồi bấm **F5**.
4. Nếu mở bằng terminal: `dotnet run --project btl_thinh_khuyen_tuyen\btl_thinh_khuyen_tuyen.csproj`.
5. Chạy kiểm thử lõi: `dotnet run --project btl_thinh_khuyen_tuyen.Tests` (kết quả mong đợi: `KẾT QUẢ: 128 đạt, 0 lỗi`).

## Cấu trúc
| Thư mục | Nội dung |
|---|---|
| `btl_thinh_khuyen_tuyen.Core` | Lõi không phụ thuộc WPF: mô hình dữ liệu, hình học, camera, chọn, chuyển vị, thang màu, Set Limits |
| `btl_thinh_khuyen_tuyen` | Giao diện WPF: dựng cảnh 3D, khung biến dạng, mặt bằng 2D, cửa sổ chính |
| `btl_thinh_khuyen_tuyen.Tests` | Kiểm thử bằng chương trình console (không cần gói NuGet) |
| `btl_thinh_khuyen_tuyen\tai_lieu` | Tài liệu giảng viên – **bị loại khỏi build**, không sửa |

## Chức năng và cách thao tác
| Nội dung đề | Cách demo |
|---|---|
| **Mô hình** (chủ đề A) | Nhà 3 nhịp (X) × 4 nhịp (Y) × 3 tầng: 60 cột 300×300, 93 dầm 220×450, 36 sàn dày 120 mm. Bảng "Thuộc tính" ở bên phải; Hoàn tác/Làm lại (Command + UndoStack) |
| **DT1 – khung phẳng biến dạng** | Chọn chế độ "Biến dạng khung phẳng", chọn khung theo trục lưới (A–E, 1–4), kéo thanh trượt **k = 0…200**. Hình = vị trí gốc + k·u; khung gốc vẽ xám mảnh |
| **DT2 – bản đồ màu chuyển vị** | Tích "Bản đồ màu theo \|u\|": xanh dương → xanh lá → vàng → đỏ, kèm chú giải và giá trị lớn nhất. Màu theo \|u\| thật (không phụ thuộc k) |
| **Số liệu chuyển vị** | Mặc định là số liệu **mô phỏng** (không phải kết quả tính). Có thể "Nạp CSV…" (cột X,Y,Z,Ux,Uy,Uz; hậu tố `(mm)` được hiểu; phân cách `,` `;` hoặc Tab) và "Xuất CSV…" |
| **Camera** (chủ đề C) | Chuột giữa/phải kéo = xoay quanh tâm vùng chọn; Shift+kéo = pan; lăn chuột = zoom tại con trỏ; nút 3D / Plan / Elevation / Zoom Extents / Trực giao↔Phối cảnh |
| **Chọn và bắt điểm** (chủ đề D) | Bấm chọn bằng tia; kéo trái→phải = **Window** (khung xanh dương), phải→trái = **Crossing** (khung xanh lá, nét đứt); Ctrl = cộng dồn. Trên mặt bằng 2D, điểm tự **bắt vào giao điểm lưới trong 15 px** và hiện nhãn tọa độ |
| **Mặt bằng 2D** (chủ đề F) | Cửa sổ trái: lưới trục có bóng chữ/số, cột/dầm/sàn đúng kích thước; chọn đồng bộ với 3D; chọn tầng ở thanh công cụ; nút "Vẽ dầm" bấm 2 điểm |
| **Set Limits** | Hộp X/Y/Z và nút "Chỉ T1/T2/T3": **lọc đối tượng** (chỉ hiện cấu kiện nằm trọn trong hộp, không cắt cụt hình) |
| **Extrude / Wireframe** | Chọn kiểu vẽ trong bảng bên phải |
| **Đổi tiết diện hàng loạt** | Chọn nhiều cột/dầm, nhập B, H (mm), bấm "Đổi tiết diện" – một bước Undo cho cả nhóm |

## Tự kiểm tra sau khi chạy (đánh dấu từng mục)
- [ ] Cửa sổ hiện 3 vùng: mặt bằng 2D | khung nhìn 3D | bảng bên phải; nhà 3 tầng hiện đủ cột, dầm, sàn xanh trong suốt.
- [ ] Bấm một cột: được tô cam ở cả 3D và 2D; bảng thuộc tính hiện "Cột …, 300x300".
- [ ] Kéo khung trái→phải và phải→trái ở 3D: Crossing chọn nhiều hơn Window.
- [ ] Đổi B = 400, H = 500 cho các cột đang chọn rồi Ctrl+Z: tiết diện trả về cũ.
- [ ] Chế độ biến dạng: kéo k từ 0 lên 100 thấy khung đỏ lệch khỏi khung xám; k = 0 hai khung trùng nhau.
- [ ] Bật bản đồ màu: chân cột xanh dương, đỉnh khung đỏ; chú giải bên phải trên.
- [ ] "Xuất CSV…" rồi "Nạp CSV…" đúng tệp đó: hình không đổi. Nạp tệp sai định dạng: hiện thông báo lỗi có số dòng.
- [ ] Set Limits "Chỉ T2": thanh trạng thái ghi hiện 106 cấu kiện (20 cột, 62 dầm, 24 sàn); các tầng khác biến mất.
- [ ] Mặt bằng 2D: rê chuột gần giao điểm lưới → hiện vòng đỏ và nhãn "giao điểm lưới".

## Giới hạn đã biết (nêu trung thực khi vấn đáp)
- Chuyển vị mặc định là **mô phỏng**; chương trình không giải bài toán kết cấu. Giữa hai nút, hình dạng thanh được nội suy **tuyến tính** (thực tế là đường cong bậc ba).
- Khung biến dạng là khung **phẳng** nên bỏ thành phần chuyển vị vuông góc mặt phẳng khung.
- Chưa có lưu/mở dự án, chưa có tải trọng, chưa tối ưu hiệu năng cho mô hình hàng chục nghìn cấu kiện (mỗi lần đổi mô hình dựng lại cả cảnh).
