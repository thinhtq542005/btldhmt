# BTL MiniProject – Đề 1: ETABS (Đồ họa máy tính, HUCE)

Chương trình WPF/.NET 8 mô phỏng phần lõi đồ họa của ETABS. Chạy offline, không cần NuGet.

## Chạy chương trình
1. Mở **`Thinh.sln`** bằng *File → Open → Project/Solution* trong Visual Studio (định dạng `.sln` cổ điển, mọi phiên bản đều mở được). Tệp `Thinh.slnx` cùng nội dung chỉ dùng được với Visual Studio mới hỗ trợ định dạng đó – nếu không mở được thì bỏ qua nó.
2. Chờ Visual Studio khôi phục xong (gói NuGet: không có, nên rất nhanh), chọn **Build → Rebuild Solution**.
3. Đặt `Thinh` (project WPF) làm Startup Project rồi bấm **F5**.
4. Nếu mở bằng terminal: `dotnet run --project Thinh\Thinh.csproj`.
5. Chạy kiểm thử lõi: `dotnet run --project Thinh.Tests` (kết quả mong đợi: `KẾT QUẢ: 214 đạt, 0 lỗi`).

## Cấu trúc
| Thư mục | Nội dung |
|---|---|
| `Thinh.Core` | Lõi không phụ thuộc WPF: mô hình dữ liệu, hình học, camera, chọn, chuyển vị, thang màu, Set Limits |
| `Thinh` | Giao diện WPF chia tab theo chủ đề: `D Chọn & bắt điểm` \| `A Dựng hình` \| `C Camera & giới hạn` \| `Biến dạng`; dải thông tin bắt điểm và kiểu chọn ở đáy |
| `Thinh.Tests` | Kiểm thử bằng chương trình console (không cần gói NuGet) |
| `Thinh\tai_lieu` | Tài liệu giảng viên (nếu có) – **bị loại khỏi build**, không sửa |

## Chức năng và cách thao tác
| Nội dung đề | Cách demo |
|---|---|
| **Mô hình** (chủ đề A) | Nhà 3 nhịp (X) × 4 nhịp (Y) × 3 tầng: 60 cột 300×300, 93 dầm 220×450, 36 sàn dày 120 mm. Bảng "Thuộc tính" ở bên phải; Hoàn tác/Làm lại (Command + UndoStack) |
| **DT1 – khung phẳng biến dạng** | Chọn chế độ "Biến dạng khung phẳng", chọn khung theo trục lưới (A–E, 1–4), kéo thanh trượt **k = 0…200**. Hình = vị trí gốc + k·u; khung gốc vẽ xám mảnh |
| **DT2 – bản đồ màu chuyển vị** | Tích "Bản đồ màu theo \|u\|": xanh dương → xanh lá → vàng → đỏ, kèm chú giải và giá trị lớn nhất. Màu theo \|u\| thật (không phụ thuộc k) |
| **Số liệu chuyển vị** | Mặc định là số liệu **mô phỏng** (không phải kết quả tính). Có thể "Nạp CSV…" (cột X,Y,Z,Ux,Uy,Uz; hậu tố `(mm)` được hiểu; phân cách `,` `;` hoặc Tab) và "Xuất CSV…" |
| **Camera** (chủ đề C) | Chuột giữa/phải kéo = xoay quanh tâm vùng chọn; Shift+kéo = pan; lăn chuột = zoom tại con trỏ; nút 3D / Plan / Elevation / Zoom Extents / Trực giao↔Phối cảnh |
| **Chọn và bắt điểm** (chủ đề D) | Bấm chọn bằng tia; kéo trái→phải = **Window** (khung xanh dương), phải→trái = **Crossing** (khung xanh lá, nét đứt); Ctrl = cộng dồn. Trên mặt bằng 2D, điểm tự bắt trong 15 px theo thứ tự **giao điểm lưới → đầu cấu kiện → đường trục**, hiện ký hiệu và tọa độ; điểm tự do làm tròn 5 cm |
| **Mặt bằng 2D** (chủ đề F) | Cửa sổ trái: lưới trục có bóng chữ/số, cột/dầm/tường/sàn đúng kích thước; chọn đồng bộ với 3D; chọn tầng ở thanh công cụ |
| **Set Limits** | Hộp X/Y/Z và nút "Chỉ T1/T2/T3": **lọc đối tượng** (chỉ hiện cấu kiện nằm trọn trong hộp, không cắt cụt hình) |
| **Extrude / Wireframe** | Chọn kiểu vẽ trong bảng bên phải |
| **Đổi tiết diện hàng loạt** | Chọn nhiều cột/dầm, nhập B, H (mm), bấm "Đổi tiết diện" – một bước Undo cho cả nhóm |

## Dựng mô hình (cột công cụ bên trái mặt bằng)
| Công cụ | Cách làm | Lệnh tương ứng của ETABS (theo tài liệu CSI) |
|---|---|---|
| **Cột** | Bấm nút lưới: cột đi từ tầng dưới lên tầng đang xem | Quick Draw Columns |
| **Dầm** | Bấm 2 điểm | Draw Beam/Column/Brace |
| **Tường 2 điểm** | Bấm 2 điểm, tường cao đúng một tầng | Draw Walls (Plan) |
| **Tường trên trục** | Bấm gần một đoạn trục giữa hai nút lưới | Quick Draw Walls |
| **Sàn đa giác** | Bấm các đỉnh; khép kín bằng cách bấm lại điểm đầu, bấm đúp, chuột phải hoặc Enter | Draw Floor/Wall |
| **Sàn chữ nhật** | Bấm 2 góc | Draw Rectangular Floor/Wall |
| **Sàn theo ô** | Bấm vào trong ô lưới | Quick Draw Floor/Wall |
| **Lỗ chữ nhật, lỗ đa giác** | Vẽ như sàn, bên trong một tấm sàn | Vẽ shell với thuộc tính Opening |

- Kích thước cấu kiện sắp vẽ nhập ở thanh phía trên mặt bằng. Ô **Vẽ cho: Một tầng / Mọi tầng** giống *One Story / All Stories* của ETABS.
- **Esc** hủy hình đang vẽ, Esc lần nữa về chế độ chọn. Mỗi lần vẽ là một bước Ctrl+Z, kể cả khi vẽ cho mọi tầng.
- **Sao chép / di chuyển** (bảng bên phải): nhập dx, dy hoặc bấm 2 điểm; "Nhân lên mọi tầng" chép vùng chọn sang các tầng còn lại.
- **Sửa lưới, tầng…**: thêm, xóa, dời trục; thêm, chèn, xóa tầng, đổi chiều cao. Cấu kiện đi theo trục và tầng.
- **Tệp**: Mới (Ctrl+N), Mở (Ctrl+O), Lưu (Ctrl+S). Tệp `.etabsmini` là văn bản JSON: lưới, tầng, điểm có số hiệu, cấu kiện tham chiếu điểm (cùng ý tưởng với `.e2k`).

### Mỗi cơ chế nằm ở đâu trong mã (để trả lời vấn đáp)
| Cơ chế | Tệp |
|---|---|
| Chuỗi sự kiện của lệnh vẽ (máy trạng thái) | `Core/Drawing/DrawController.cs` |
| Từ điểm bấm thành cột, dầm, tường, sàn, lỗ | `Core/Drawing/ElementBuilder.cs` |
| Tường: 4 nút + chiều dày, đùn thành khối | `Core/Model/Wall.cs` |
| Sàn có lỗ: chia dải đứng thành hình thang rồi tam giác | `Core/Geometry/PolygonRegion.cs` |
| Bắt điểm, đoạn trục, ô lưới | `Core/Interaction/PlanSnap.cs` |
| Sao chép, di chuyển, nhân tầng (phép tịnh tiến) | `Core/Drawing/EditTools.cs` |
| Sửa lưới và tầng, cấu kiện đi theo (nội suy tuyến tính) | `Core/Model/StructureEditor.cs` |
| Lưu, mở mô hình | `Core/IO/ModelFile.cs` |

## Tự kiểm tra sau khi chạy (đánh dấu từng mục)
- [ ] Tab **D Chọn & bắt điểm** mở đầu tiên, hiện mặt bằng 2D | khung nhìn 3D | bảng bên phải, dải thông tin ở đáy; nhà 3 tầng hiện đủ cột, dầm, sàn xanh trong suốt.
- [ ] Bấm một cột: được tô cam ở cả 3D và 2D; bảng thuộc tính hiện "Cột …, 300x300".
- [ ] Kéo khung trái→phải và phải→trái ở 3D: Crossing chọn nhiều hơn Window.
- [ ] Đổi B = 400, H = 500 cho các cột đang chọn rồi Ctrl+Z: tiết diện trả về cũ.
- [ ] Tab **Biến dạng**: kéo k từ 0 lên 100 thấy khung đỏ lệch khỏi khung xám; k = 0 hai khung trùng nhau.
- [ ] Bật bản đồ màu: chân cột xanh dương, đỉnh khung đỏ; chú giải nằm cạnh khung hình.
- [ ] "Xuất CSV…" rồi "Nạp CSV…" đúng tệp đó: hình không đổi. Nạp tệp sai định dạng: hiện thông báo lỗi có số dòng.
- [ ] Tab **C Camera & giới hạn**, chọn tầng T2 rồi bấm "Chỉ hiện tầng này": thanh trạng thái ghi hiện 106 cấu kiện (20 cột, 62 dầm, 24 sàn); các tầng khác biến mất.
- [ ] Mặt bằng 2D: rê chuột gần giao điểm lưới → hiện vòng đỏ và nhãn "giao điểm lưới"; dải ở đáy ghi "Giao điểm lưới".
- [ ] Tệp → Mô hình mới, bấm Đồng ý: chỉ còn lưới trục, 0 cấu kiện.
- [ ] Tab **A Dựng hình**: "Vẽ cho: Mọi tầng", công cụ Cột, bấm một nút lưới: 3 cột chồng nhau hiện ở 3D.
- [ ] Tường trên trục: bấm vào một đoạn trục, tường màu đỏ gạch hiện ở cả hai khung nhìn; Ctrl+Z thì mất.
- [ ] Sàn theo ô rồi Lỗ chữ nhật bên trong ô đó: ở 3D nhìn xuyên qua được lỗ.
- [ ] Sửa lưới, tầng: đổi trục X từ 12 thành 14 → cấu kiện trên trục 3 dời theo.
- [ ] Lưu, mở lại mô hình mẫu, rồi mở tệp vừa lưu: mô hình như cũ.

## Giới hạn đã biết (nêu trung thực khi vấn đáp)
- Chuyển vị mặc định là **mô phỏng**; chương trình không giải bài toán kết cấu. Giữa hai nút, hình dạng thanh được nội suy **tuyến tính** (thực tế là đường cong bậc ba).
- Khung biến dạng là khung **phẳng** nên bỏ thành phần chuyển vị vuông góc mặt phẳng khung.
- Chỉ vẽ trên mặt bằng, chưa vẽ trực tiếp ở 3D hay mặt đứng. Tường thẳng đứng, chưa có lỗ cửa; chưa có thanh xiên, dầm phụ tự động, tường cong.
- Thể tích cột, dầm, tường, sàn tính riêng từng cấu kiện, **không trừ phần giao nhau**.
- Chưa có tải trọng, chưa tối ưu hiệu năng cho mô hình hàng chục nghìn cấu kiện (mỗi lần đổi mô hình dựng lại cả cảnh).
