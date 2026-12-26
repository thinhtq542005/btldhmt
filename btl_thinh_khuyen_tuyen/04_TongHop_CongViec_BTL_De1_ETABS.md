# TỔNG HỢP TOÀN BỘ CÔNG VIỆC LÀM RA SẢN PHẨM – BTL ĐỀ 1: ETABS

**Cập nhật:** 26/12/2026  
**Học phần:** Đồ họa máy tính – NCM Tin học Xây dựng, HUCE (Giảng viên: ThS. Nguyễn Văn Hải)  
**Nhóm thực hiện:** Thịnh – Khuyến – Tuyến (**làm chung & nộp chung 1 bộ sản phẩm**)  
**Căn cứ:** `btl_thinh_khuyen_tuyen/tai_lieu/BÀI TẬP LỚN/BTL MiniProject - De bai_1.docx` và mã nguồn thực tế trong repo `btl_thinh_khuyen_tuyen`.  
**Ký hiệu trạng thái:** `[x]` Đã hoàn thành · `[~]` Xong một phần · `[ ]` Chưa thực hiện.

---

## 1. Bức tranh tổng quan theo 7 giai đoạn

| Giai đoạn | Nội dung chính | Trạng thái hiện tại |
|:-:|---|---|
| **1** | Khởi động, phân tích đề bài & thiết lập môi trường | `[~]` Đã lập repo/solution; còn chốt lịch nộp & tên file zip chung |
| **2** | Dựng mô hình thử & chạy phân tích trên ETABS thật | `[x]` **Đã hoàn thành** đủ 5 mô hình (`3/5/10/20/40` tầng, `.EDB` + `.e2k`, B25, ngàm chân cột, tải ngang `WX`), xuất 5 bảng Excel `output/` & `chuyenvi.csv` (khớp **80/80 nút** với lõi app WPF) |
| **3** | Khảo sát thực nghiệm ETABS đủ 6 chủ đề A–F | `[ ]` Chưa có ảnh chụp, số đo E3 & phiếu khảo sát |
| **4** | Thiết kế, lập trình & kiểm thử chương trình WPF/C# ("ETABS Mini") | `[~]` **Xong toàn bộ chức năng lõi & UI** (`0 Warning, 0 Error`, `128/128` test đạt); còn điền header SV, test thực tế & dọn gói |
| **5** | Vẽ hệ thống sơ đồ kiến trúc & kỹ thuật (`.drawio`) | `[ ]` Chưa có file `.drawio` của nhóm |
| **6** | Viết báo cáo PDF (Chương 1–4) & Phụ lục Nhật ký AI | `[ ]` Chưa có báo cáo & `AI_LOG` |
| **7** | Quay video demo 3–5 phút, đóng gói LMS & ôn vấn đáp | `[ ]` Chưa thực hiện |

---

## 2. Chi tiết toàn bộ công việc để làm ra sản phẩm

### Giai đoạn 1: Khởi động, phân tích đề & chuẩn bị môi trường
- `[x]` Nghiên cứu đề bài (`BTL MiniProject - De bai_1.docx`): bóc tách 6 chủ đề A–F, câu hỏi riêng Đề 1, Minh họa đặc trưng (B), quy định dùng AI, 5 sản phẩm nộp và thang điểm.
- `[x]` Khởi tạo repository Git và solution Visual Studio (`.NET 8`, WPF, không phụ thuộc gói NuGet để đảm bảo chạy offline).
- `[ ]` Chốt hạn nộp trên LMS, quy tắc đặt tên file `.zip` nộp chung theo thông báo của giảng viên, và danh sách thông tin đầy đủ 3 thành viên (Họ tên – MSSV – Lớp).
- `[ ]` Chuẩn bị đủ công cụ trên máy thực hành: **ETABS v22**, **AutoCAD** (kiểm tra file DXF/DWG ở mục F6), **Draw.io**, phần mềm quay màn hình **60 fps** (đo hiệu năng E3 và quay video demo).

---

### Giai đoạn 2: Dựng mô hình & chạy phân tích trên ETABS thật
- `[x]` Dựng mô hình chuẩn **nhà 3 tầng, lưới 3×4 nhịp** (`X: 0/6/12/18 m`, `Y: 0/5/10/15/20 m`, cao tầng `3,6 m`): 60 cột `300×300`, 93 dầm `220×450`, 36 sàn dày `120 mm`; tĩnh tải thêm `1 kN/m²`, hoạt tải `4 kN/m²`.
- `[x]` Chốt điều kiện biên chân cột (**ngàm** chặn `UX, UY, UZ, RX, RY, RZ`) và mác bê tông (**B25**) — ghi thống nhất vào báo cáo.
- `[x]` Gán thêm **1 tải ngang theo phương X (`WX`)** để khung có chuyển vị ngang rõ rệt.
- `[x]` Chạy phân tích kết cấu (*Run Analysis* — 0 negative eigenvalues), lưu `.EDB` và **xuất lại file văn bản `.e2k`**.
- `[x]` Xuất bảng chuyển vị nút từ ETABS (`Etabs/output/batang.xlsx`, tải `WX`) & ghép tọa độ từ `.e2k` → tạo `btl_thinh_khuyen_tuyen/Etabs/chuyenvi.csv` đúng tiêu đề `X,Y,Z,Ux (mm),Uy (mm),Uz (mm)` (tọa độ **mét**, `max|Ux| = 17.246 mm`).
- `[x]` Kiểm chứng nạp `chuyenvi.csv` qua `DisplacementField.LoadCsv` của chương trình WPF: khớp **80/80 nút**, `unmatched = 0`, `IsSynthetic = false`, chân cột `Z = 0` có `|u| = 0`.
- `[x]` Nhân bản mô hình chuẩn thành **4 file 5, 10, 20, 40 tầng** (`Nha05/10/20/40Tang_Luoi3x4.EDB` & `.e2k`, đã Run Analysis & xuất Excel `output/`; `315 / 630 / 1.260 / 2.520` cấu kiện) phục vụ đo hiệu năng E3.
- `[x]` Gom toàn bộ file ETABS đầu ra (`.EDB`, `.e2k`, `output/*.xlsx`, `chuyenvi.csv`) vào `btl_thinh_khuyen_tuyen/Etabs/`.

---

### Giai đoạn 3: Khảo sát thực nghiệm & nghiên cứu kỹ thuật ETABS (6 chủ đề A–F)
*(Mỗi mục đều cần ảnh tự chụp, phân biệt rõ **[Dữ kiện]** / **[Suy luận]** kèm căn cứ và liên hệ môn học; không bịa số.)*

- `[ ]` **Chủ đề A – Kiến trúc phần mềm & mô hình dữ liệu:**
  - Chụp menu chính, menu *Tools*; tra cứu tài liệu chính thức CSI OAPI về API/plugin.
  - Mở `.e2k`, chụp và giải thích các bảng `$ POINT COORDINATES`, `$ LINE CONNECTIVITIES`, `$ AREA CONNECTIVITIES`, `$ FRAME SECTIONS`, `$ LINE ASSIGNS`, `$ AREA ASSIGNS`.
  - Mở song song Plan & 3D, thay đổi tiết diện 1 dầm, chụp trước/sau để chứng minh cơ chế đồng bộ từ 1 mô hình dữ liệu.
  - Đo dung lượng file trước/sau phân tích; copy riêng `.EDB` sang thư mục khác mở kiểm tra còn kết quả không; lập bảng so sánh `.EDB` vs `.e2k`.
- `[ ]` **Chủ đề B – Lõi đồ họa & đường ống đồ họa:**
  - Chụp *Options > Graphics Mode*, so sánh chế độ *Standard* và *DirectX*.
  - Chụp tất cả chế độ hiển thị có trong ETABS; lập bảng chỉ ra sự khác nhau ở từng giai đoạn của graphics pipeline.
  - Kiểm tra tùy chọn ánh sáng, đổ bóng, độ trong suốt (nếu không có ghi rõ không tìm thấy trong v22).
  - Chụp trước/sau khi bật **Extrude View**, giải thích cách dựng khối tiết diện từ phần tử thanh 1D.
  - Chụp **contour ứng suất/chuyển vị** trên phần tử vỏ kèm thang màu, phóng to nhận xét màu chuyển mượt (nội suy) hay theo bậc.
- `[ ]` **Chủ đề C – Điều hướng & camera:**
  - Thử xoay (Orbit) khi không chọn vs khi chọn 1 cột; thử Zoom ở góc màn hình kiểm tra điểm dưới con trỏ có cố định không.
  - Kiểm tra sự tồn tại của ViewCube, navigation wheel, Walk mode.
  - Chụp cùng góc nhìn ở phối cảnh vs song song, ghi giá trị *Aperture*.
  - Thử *Restore Full View* và trình bày công thức tính *Zoom Extents*.
  - Chụp Plan, Elevation, 3D và xác định phép chiếu từng view.
  - Thử *Set Display Options* (bật/tắt 2–3 tùy chọn) và đặt **Set Limits** X cắt ngang **giữa một nhịp** để kiểm chứng ETABS lọc cả đối tượng hay cắt đôi hình học.
- `[ ]` **Chủ đề D – Chọn đối tượng, bắt điểm & tương tác:**
  - Thử `Ctrl + click` tại chỗ nhiều đối tượng chồng nhau.
  - Thực hiện vẽ 1 dầm, ghi chuỗi sự kiện thao tác; kiểm tra nhập tọa độ/chiều dài.
  - Quét cùng 1 vùng theo 2 chiều (trái→phải vs phải→trái), đếm và so sánh số đối tượng chọn được.
  - Thử chọn theo mặt phẳng tọa độ và chọn theo tiết diện/thuộc tính.
  - Chụp ký hiệu bắt điểm tại nút lưới và hộp thoại *Snap Options*.
- `[ ]` **Chủ đề E – Hiệu năng & dữ liệu lớn:**
  - Giải thích các kỹ thuật instancing, LOD, frustum culling, BVH, batching (suy luận về ETABS phải ghi rõ căn cứ).
  - Chụp menu *File > Export* và *Import* (IFC, DWG/DXF, `.e2k`…).
  - **Đo thời gian làm mới view (E3):** 4 mô hình (`5 / 10 / 20 / 40` tầng) × 2 chế độ (*Wireframe* & *Extrude*) × 5 lần đo = **40 lượt đo** bằng quay màn hình 60 fps (giữ nguyên cửa sổ & góc nhìn, ghi rõ CPU/GPU/RAM/độ phân giải).
- `[ ]` **Chủ đề F – Sinh bản vẽ 2D từ mô hình 3D:**
  - Chụp Plan và Elevation, nhận xét nét cắt, nét thấy, nét khuất, ký hiệu vật liệu.
  - Bật nhãn tiết diện, đổi tiết diện thanh, kiểm tra nhãn có tự cập nhật hay không.
  - Xuất DXF, sửa mô hình trong ETABS rồi mở lại DXF cũ để chứng minh file xuất không tự cập nhật.
  - Chụp Plan Story 2 và tạo thêm *Reference Plane* giữa tầng rồi chụp Plan tại đó để chứng minh cơ chế hiển thị theo cao độ tầng hay mặt phẳng cắt.
  - Chụp Elevation theo 2 trục vuông góc.
  - Xuất *File > Export > .DXF/.DWG File*, mở trong AutoCAD và so sánh với bản vẽ triển khai kết cấu.
- `[ ]` **Kiểm chứng nguồn trích dẫn:** đối chiếu mọi nhận định với tài liệu chính thức CSI (Knowledge Base, OAPI, Snap Options…), bảo đảm mọi liên kết đều truy cập được.

---

### Giai đoạn 4: Thiết kế, lập trình & kiểm thử chương trình minh họa WPF/C# ("ETABS Mini")

#### 4.1. Thư viện lõi `btl_thinh_khuyen_tuyen.Core` (22 file `.cs`, không phụ thuộc WPF)
- `[x]` **Toán & Hình học 3D (`Geometry/` – 5 file):**
  - `Vec3.cs`: kiểu vector/điểm 3D (`Vec3`) và 2D (`P2`), các phép toán chuẩn hóa, tích vô hướng, tích có hướng.
  - `MeshData.cs`: cấu trúc lưới tam giác (`AddTriangle`, `AddFlatQuad`, kiểm tra chiều cuốn `CountWindingMismatch`, thể tích có dấu `SignedVolume`).
  - `MeshExtensions.cs`: ghép lưới (`Append`) và dựng đoạn ống (`Segment`) phục vụ Wireframe/lưới trục.
  - `EarClipper.cs`: chia tam giác đa giác bất kỳ cho mặt sàn (`SignedArea`, ear clipping).
  - `Extruder.cs`: dựng hệ trục cục bộ `(e1, e2, e3)`, đùn tiết diện thanh (`Extrude`, `Sweep`) và đùn bản sàn (`ExtrudeSlab`).
- `[x]` **Mô hình dữ liệu kết cấu (`Model/` – 5 file, Chủ đề A):**
  - `Sections.cs`: `ISection`, tiết diện chữ nhật `RectSection`, chữ I `ISectionShape`, bộ phân tích chuỗi `SectionFactory`, vật liệu `MaterialDef`.
  - `Elements.cs`: hệ lớp hướng đối tượng `Node`, `Story`, `GridSystem`, `StructuralElement`, `Column`, `Beam`, `Slab` kèm `BuildMesh`.
  - `StructuralModel.cs`: quản lý nút/lưới/tầng/cấu kiện, sự kiện thay đổi mô hình, hàm dựng khung từ lưới (`BuildFrameFromGrid`).
  - `ModelFactory.cs`: sinh tự động nhà mẫu 3×4 nhịp × 3 tầng (`CreateHouse3x4`: 60 cột, 93 dầm, 36 sàn) và thống kê (`Summarize`).
  - `ElementInfo.cs`: lấy kích thước hình chiếu mặt bằng (`BeamPlanWidth`, hình dạng 2D) và lưới hiển thị (`DisplayMesh`).
- `[x]` **Lệnh & Hoàn tác (`Commands/` – 2 file):**
  - `Commands.cs`: mẫu *Command* (`IUndoableCommand`, `AddElementCommand`, `RemoveElementCommand`, `ChangeSectionCommand`, `UndoStack`).
  - `BatchCommand.cs`: gom nhiều lệnh đổi tiết diện thành 1 bước Undo/Redo duy nhất.
- `[x]` **Lọc hiển thị (`Display/` – 1 file):**
  - `ViewLimits.cs`: hộp lọc đối tượng (`Allows`, `SetBox`, `ResetTo`) mô phỏng *Set Limits* của ETABS (ẩn trọn phần tử ngoài hộp, không cắt cụt).
- `[x]` **Biến dạng khung phẳng & Bản đồ màu (`Analysis/` – 3 file, Minh họa đặc trưng Đề 1):**
  - `FramePlane.cs`: lọc các phần tử cột/dầm thuộc một trục lưới phẳng (`All`).
  - `DisplacementField.cs`: tính tọa độ biến dạng `P = P₀ + k·u` (`Deformed`), tìm chuyển vị lớn nhất (`MaxMagnitudeOf`), tạo dữ liệu mô phỏng (`Synthetic`), đọc/ghi CSV (`FromCsv`, `ToCsv`) có kiểm lỗi dòng và nhận đơn vị `(mm)`.
  - `ColorMap.cs`: chuẩn hóa `Normalize`, dải màu cầu vồng `Rainbow` (xanh dương → xanh lá → vàng → đỏ), nội suy tham số đỉnh dọc thanh `VertexParameter`.
- `[x]` **Camera 3D, Chọn đối tượng & Bắt điểm (`Interaction/` – 6 file, Chủ đề C & D):**
  - `OrbitCamera.cs`: camera 3D (`Pan`, `ZoomAt`, `ZoomExtents`, `SetView`, sinh tia `RayFromPixel`, chiếu tọa độ `Project`).
  - `CameraTools.cs`: mở rộng camera (`OrbitAbout` xoay quanh vùng chọn, `ZoomAtCursor`, `SetProjection` giữ cỡ hình khi chuyển Phối cảnh ↔ Trực giao, `PickHit`).
  - `Picking.cs`: cắt mặt phẳng ngang/bất kỳ (`HitHorizontalPlane`, `HitPlane`), lọc hộp bao (`HitAabb`), giao tia–tam giác *Möller–Trumbore* (`HitTriangle`, `HitMesh`), bắt điểm nút lưới (`SnapToGrid`).
  - `SelectionBox.cs`: chọn khung *Window / Crossing* 2D & 3D (`SelectPlan`, `Select3D`), thuật toán cắt đoạn *Liang–Barsky* (`SegmentHitsRect`), kiểm tra điểm trong đa giác (`PointInPolygon`), cắt mặt phẳng gần (`ClipNear`).
  - `PlanMapper.cs` & `PlanQuery.cs`: ánh xạ tọa độ thế giới ↔ màn hình 2D (`ZoomAt`, `Fit`, `Pan`) và chọn điểm trên mặt bằng theo độ ưu tiên cột → dầm → sàn (`Pick`, `DistanceToSegment`).

#### 4.2. Ứng dụng giao diện WPF `btl_thinh_khuyen_tuyen` (13 file `.cs`/`.xaml`)
- `[x]` **Khung giao diện 3 vùng & hệ style:** `App.xaml`, `MainWindow.xaml`, `MainWindow.Ui.cs` (toolbar, thanh trạng thái, viewport 3D), `MainWindow.Panels.cs` (bảng chế độ Mô hình & chế độ Biến dạng, Slider `k`, ô nhập B/H, Set Limits).
- `[x]` **Dựng cảnh 3D (`SceneBuilder.cs`):** chuyển `MeshData` → `MeshGeometry3D`, chế độ Extrude khối đặc / Wireframe / highlight cam, dựng hệ lưới trục 3D, cập nhật `PerspectiveCamera` / `OrthographicCamera`.
- `[x]` **Dựng cảnh biến dạng (`DeformScene.cs`):** dựng khung gốc màu xám mảnh, dựng khung biến dạng theo hệ số `k`, áp vật liệu dải màu `LinearGradientBrush` theo tọa độ texture UV từ `VertexParameter`, cập nhật chú giải & thống kê `DeformStats`.
- `[x]` **Tương tác chuột 3D (`MainWindow.View3D.cs`):** kéo chuột Orbit/Pan, lăn chuột Zoom tại con trỏ, nhấp chọn bằng tia, kéo khung chọn rubber-band phân biệt Window (xanh dương) & Crossing (xanh lá nét đứt), giữ Ctrl cộng dồn.
- `[x]` **Mặt bằng 2D tự vẽ (`PlanView.cs`):** vẽ lưới trục có bóng chữ/số, cột/dầm/sàn đúng tỷ lệ, đồng bộ chọn với 3D, Pan/Zoom 2D, công cụ vẽ dầm 2 điểm có bắt điểm nút lưới trong `15 px` kèm nhãn tọa độ.
- `[x]` **Điều phối nghiệp vụ (`MainWindow.Actions.cs`, `MainWindow.Deform.cs`, `MainWindow.xaml.cs`):** đổi tiết diện đơn/hàng loạt, xóa cấu kiện, Undo/Redo, chuyển tầng, Set Limits theo hộp hoặc nút *Chỉ T1/T2/T3*, chuyển chế độ Mô hình ↔ Biến dạng, Nạp/Xuất CSV, bảng Thuộc tính, phím tắt.

#### 4.3. Kiểm thử tự động & hoàn thiện chuẩn nộp bài
- `[x]` **Bộ kiểm thử `btl_thinh_khuyen_tuyen.Tests` (3 file `.cs`):** `Program.cs`, `BtlTestsModel.cs`, `BtlTestsInteraction.cs` với **128 kiểm thử đơn vị** (hình học, thể tích, chiều cuốn, biến dạng, thang màu, Set Limits, Undo/Batch, chọn khung 2D/3D, camera, mặt bằng) — hiện đạt **128/128**, build **0 Warning, 0 Error**.
- `[ ]` Thay `[ĐIỀN HỌ TÊN – MSSV]` ở **23 file `.cs`**, bổ sung header đầy đủ (học phần, GV, nhóm SV, `// AI-assisted:`) cho `App.xaml.cs`, `AssemblyInfo.cs`, `MainWindow.xaml` và các file kế thừa Lab 12–14.
- `[ ]` Cập nhật `git config user.name` và `user.email` thật (thay cho `Ten Cua Ban <email@cuaban.com>`).
- `[ ]` Kiểm thử thủ công đủ **9 mục checklist** trong `README.md` + chụp ảnh giao diện chương trình đưa vào Chương 3.
- `[ ]` Test build bản **Release** và chạy ứng dụng trong điều kiện **ngắt Internet** ở một thư mục mới sạch `bin/`/`obj/`.

---

### Giai đoạn 5: Thiết kế hệ thống sơ đồ kiến trúc & kỹ thuật (`.drawio`)
- `[ ]` **Sơ đồ kiến trúc tổng thể ETABS:** các khối giao diện, CSDL mô hình, sinh hình học, lõi đồ họa, bộ giải, nhập/xuất, OAPI; mũi tên ghi rõ luồng dữ liệu; khối suy luận vẽ nét đứt kèm chú thích.
- `[ ]` **Các sơ đồ chi tiết theo chủ đề A–F:**
  - Đường ống đồ họa từ phần tử thanh/vỏ → Extrude / biến dạng → raster hóa & tô màu pixel.
  - Chuỗi sự kiện chọn đối tượng (ray casting / Window / Crossing) và bắt điểm 2D.
  - Sơ đồ lớp (Class Diagram) của chương trình `EtabsMini` khớp đúng mã nguồn hiện tại.
  - Sơ đồ bổ sung cho cấu trúc dữ liệu `.EDB`/`.e2k`, ma trận camera/phép chiếu và cơ chế sinh bản vẽ 2D.
- `[ ]` Xuất toàn bộ sơ đồ sang PNG rõ nét để chèn báo cáo; giữ file `.drawio` gốc mở kiểm tra không lỗi.

---

### Giai đoạn 6: Viết báo cáo PDF & hoàn thiện Phụ lục Nhật ký AI
- `[ ]` **Chương 1 (≤ 2 trang):** giới thiệu CSI & ETABS, phiên bản + ảnh chụp *Help > About* + loại giấy phép, mô tả mô hình thử 3 tầng 3×4 kèm ảnh 3D và bảng số phần tử (`60 cột, 93 dầm, 36 sàn = 189`).
- `[ ]` **Chương 2 (4–4,5 trang):** trình bày phân tích đủ 6 chủ đề A–F và câu hỏi riêng Đề 1 từ kết quả Giai đoạn 3 (ảnh chụp thật, bảng đo E3, gắn nhãn `[Dữ kiện]`/`[Suy luận]`, liên hệ môn học).
- `[ ]` **Chương 3 (2–2,5 trang):** kiến trúc 2 project (`Core` + `WPF`), sơ đồ lớp, hệ thống công thức toán đồ họa, ảnh chụp giao diện thực tế, bảng *Cơ chế – File – Hàm* (Mục 5 bên dưới).
- `[ ]` **Chương 4 (1 trang):** đánh giá, đối chiếu giữa ETABS thật và chương trình minh họa, nêu trung thực giới hạn kỹ thuật (nội suy tuyến tính giữa 2 nút, khung phẳng, số liệu mô phỏng nếu chưa nạp CSV, chưa tối ưu hàng chục nghìn cấu kiện).
- `[ ]` **Phụ lục Nhật ký AI:** lập bảng đúng **6 cột** (`Ngày | Công cụ | Mục đích | Câu hỏi chính | Kết quả dùng vào đâu | Đã kiểm chứng/sửa gì`) + chép nguyên văn các prompt chính dùng để sinh mã/tài liệu.
- `[ ]` Rà soát toàn văn: mở kiểm tra 100% link trích dẫn (không để nguồn bịa), đánh số & nhắc tên mọi hình/bảng, kiểm soát đúng số trang (Chương 1 ≤ 2 trang; Chương 2–4 từ 5–8 trang) và xuất **PDF**.

---

### Giai đoạn 7: Quay video demo, đóng gói nộp LMS & ôn vấn đáp
- `[ ]` Lên kịch bản, quay màn hình thao tác ETABS thật + chạy chương trình minh họa WPF (biến dạng/màu, đổi tiết diện 2D–3D + Undo, camera, chọn/bắt điểm, Set Limits), biên tập âm thanh/hình ảnh gọn trong **3–5 phút**.
- `[ ]` Làm sạch gói nộp: xóa `bin/`, `obj/`, `.vs/`; **không nén** thư mục `tai_lieu/` và các file quản lý công việc nội bộ (`02_ChiaCongViec_...`, `03_ViecConThieu_...`, `04_TongHop_...`).
- `[ ]` Đóng gói `.zip` gồm đủ: (1) Báo cáo `.pdf` (đã kèm Phụ lục Nhật ký AI), (2) File `.drawio`, (3) Solution WPF/C# sạch, (4) Video `.mp4` 3–5 phút, (5) `chuyenvi.csv` mẫu (khuyến nghị).
- `[ ]` Giải nén file `.zip` sang thư mục mới, ngắt mạng, build & chạy kiểm chứng → nộp lên LMS → tải lại từ LMS mở kiểm tra lần cuối.
- `[ ]` Cả 3 thành viên họp giảng chéo toàn bộ báo cáo, mã nguồn (Mục 5) và tập sửa nhanh code khi tắt AI để thi **vấn đáp cá nhân 7–10 phút (2,0 điểm)**.

---

## 3. Phân công gợi ý cho nhóm 3 người (chế độ nộp chung)

| Thành viên | Đầu việc phụ trách chính | Sản phẩm giao cho nhóm |
|---|---|---|
| **SV1 – Thịnh** | Hoàn thiện mô hình ETABS + xuất `.e2k`, `chuyenvi.csv`, 4 file 5/10/20/40 tầng; Khảo sát **E & F** (gồm 40 lượt đo E3); Hoàn thiện header/build/test mã nguồn WPF + đóng gói `.zip` | File ETABS & `chuyenvi.csv`; ảnh & số liệu E–F; code sạch chạy offline |
| **SV2 – Khuyến** | Viết **Chương 1** (≤ 2 trang); Khảo sát **A & B**; Tổng hợp biên tập **Chương 2–4**, rà soát trích dẫn, ghép **Phụ lục Nhật ký AI** & xuất **PDF** | `BaoCao_De1_ETABS.pdf` (đủ Chương 1–4 + Nhật ký AI) |
| **SV3 – Tuyến** | Vẽ toàn bộ **`.drawio`** (tổng thể + chi tiết A–F + sơ đồ lớp) & xuất PNG; Khảo sát **C & D**; Quay & dựng **Video demo 3–5 phút** | File `.drawio` + ảnh PNG; ảnh & số liệu C–D; `Video_Demo.mp4` |

---

## 4. Thành quả đạt được khi hoàn thiện toàn bộ project

1. **Bộ hồ sơ sản phẩm đầy đủ đúng chuẩn đề:** mô hình ETABS thực nghiệm (5 cấp độ tầng + `chuyenvi.csv`), phần mềm desktop "ETABS Mini" (`.NET 8`/WPF chạy offline, 128 kiểm thử đạt), bộ sơ đồ kiến trúc `.drawio`, báo cáo khoa học PDF kèm Nhật ký AI minh bạch, và video đối chiếu thực tế 3–5 phút.
2. **Làm chủ kiến thức lõi môn Đồ họa máy tính gắn với phần mềm xây dựng:** nắm rõ cách ETABS tổ chức dữ liệu (`.EDB`/`.e2k`), dựng khối 3D (Extrude), chiếu 2D/3D, lọc đối tượng (*Set Limits*), chọn (*Window/Crossing*, ray casting) và trực tiếp hiện thực hóa các công thức/thuật toán cốt lõi bằng C#/WPF mà không phụ thuộc engine ngoài.
3. **Kỹ năng làm việc nhóm & dùng AI có kiểm chứng:** tách lớp kiến trúc rõ ràng, tự kiểm chứng bằng unit test và thí nghiệm đo đạc, sẵn sàng giải thích và chỉnh sửa trực tiếp mã nguồn khi vấn đáp không dùng AI.

---

## 5. Bảng "Cơ chế – File – Hàm" đối chiếu mã nguồn (dùng cho Chương 3 & ôn vấn đáp)

| Mã | Cơ chế | File thực tế trong repo | Hàm / Thành phần chính |
|:-:|---|---|---|
| **DT1** | Biến dạng khung phẳng `P = P₀ + k·u` | `Core/Analysis/DisplacementField.cs`, `Core/Analysis/FramePlane.cs`, `DeformScene.cs` | `Deformed`, `DeformScene.Build` |
| **DT2** | Tô màu theo chuyển vị `\|u\|` | `Core/Analysis/ColorMap.cs`, `DeformScene.cs` | `Normalize`, `VertexParameter`, `Rainbow` |
| **A-1** | Lớp cấu kiện & đùn tiết diện 3D | `Core/Model/Elements.cs`, `Core/Geometry/Extruder.cs` | `BuildMesh`, `LocalAxes`, `Extrude`, `ExtrudeSlab` |
| **A-2** | Đổi tiết diện đơn/hàng loạt, đồng bộ 2D & 3D + Undo | `Core/Commands/Commands.cs`, `Core/Commands/BatchCommand.cs`, `MainWindow.xaml.cs` | `ChangeSectionCommand`, `BatchCommand`, `RefreshAll` |
| **C-1** | Xoay quanh tâm vùng chọn (Orbit) | `Core/Interaction/CameraTools.cs` | `OrbitAbout` |
| **C-2** | Zoom giữ nguyên điểm dưới con trỏ | `Core/Interaction/CameraTools.cs`, `Core/Interaction/OrbitCamera.cs` | `ZoomAtCursor`, `ZoomAt` |
| **C-3** | Zoom toàn bộ mô hình | `Core/Interaction/OrbitCamera.cs` | `ZoomExtents` |
| **C-4** | Đổi phép chiếu Phối cảnh ↔ Trực giao | `Core/Interaction/CameraTools.cs` | `SetProjection` |
| **D-1** | Nhấp chọn bằng tia (Möller–Trumbore) | `Core/Interaction/Picking.cs`, `Core/Interaction/CameraTools.cs` | `HitAabb`, `HitTriangle`, `PickHit` |
| **D-2** | Bảng thuộc tính & tô sáng đồng bộ | `MainWindow.Actions.cs`, `SceneBuilder.cs` | `UpdateProperties`, `Highlight` |
| **D-3** | Khung chọn Window / Crossing (Liang–Barsky) | `Core/Interaction/SelectionBox.cs` | `SegmentHitsRect`, `Test`, `SelectPlan`, `Select3D` |
| **D-4** | Bắt điểm nút lưới 2D | `Core/Interaction/Picking.cs`, `PlanView.cs` | `SnapToGrid`, `SnapPixels` |
| **Limits** | Lọc hiển thị Set Limits (không cắt hình) | `Core/Display/ViewLimits.cs` | `Allows`, `SetBox`, `ResetTo` |

*(Ghi nhớ: không nén file này, `02_ChiaCongViec_...`, `03_ViecConThieu_...` và thư mục `tai_lieu/` vào gói `.zip` nộp trên LMS.)*
