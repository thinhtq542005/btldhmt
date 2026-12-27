# TỔNG HỢP TOÀN BỘ CÔNG VIỆC LÀM RA SẢN PHẨM – BTL ĐỀ 1: ETABS (CÁ NHÂN)

**Cập nhật:** 27/12/2026  
**Học phần:** Đồ họa máy tính – NCM Tin học Xây dựng, HUCE (Giảng viên: ThS. Nguyễn Văn Hải)  
**Sinh viên thực hiện:** Từ Quang Thịnh – MSSV: `0313068` – Lớp: `68TH1`  
**Hình thức thực hiện:** **Cá nhân tự thực hiện & nộp riêng (`0313068_TuQuangThinh_De1.zip`)**, vẫn dùng chung phần nhóm theo đề gốc (Mô hình thử ETABS 3 tầng 3×4 nhịp, Chương 1 ≤ 2 trang và Sơ đồ kiến trúc tổng thể `.drawio`).  
**Căn cứ:** `BTL MiniProject - De bai_1.docx` và mã nguồn thực tế trong repo `btl_thinh_khuyen_tuyen` (bản **214 kiểm thử**).  
**Ký hiệu trạng thái:** `[x]` Đã hoàn thành · `[~]` Xong một phần · `[ ]` Chưa thực hiện.

---

## 1. Bức tranh tổng quan theo 7 giai đoạn (sắp theo thứ tự ưu tiên)

| Giai đoạn | Nội dung chính | Phạm vi | Trạng thái hiện tại |
|:-:|---|:-:|---|
| **1** | Khởi động, phân tích đề & chuẩn bị môi trường | Cá nhân / Nhóm | `[~]` Đã đủ công cụ (ETABS, VS/.NET 8, AutoCAD, Draw.io, OBS Studio) & chốt thông tin SV; còn hạn nộp LMS & chốt phần chung với nhóm |
| **2** | Dựng mô hình thử & chạy phân tích trên ETABS thật | Chung nhóm | `[x]` **Đã hoàn thành** đủ 5 mô hình (`3/5/10/20/40` tầng, `.EDB` + `.e2k`, B25, ngàm chân cột, tải ngang `WX`), xuất 5 bảng Excel `output/` & `chuyenvi.csv` (khớp **80/80 nút**) |
| **3** | Khảo sát thực nghiệm ETABS đủ 6 chủ đề A–F | Cá nhân | `[ ]` Chưa có ảnh tự chụp, số đo E3 (40 lượt) & phiếu khảo sát |
| **4** | Thiết kế, lập trình & kiểm thử chương trình WPF/C# ("ETABS Mini") | Cá nhân | `[~]` **Đã xong code, header 51/51 file, build Release `0 Warning/0 Error` & `214/214` test đạt**; còn tự chạy 15 mục `README.md`, chụp ảnh Chương 3 & test offline sau nén |
| **5** | Vẽ hệ thống sơ đồ kiến trúc & kỹ thuật (`.drawio`) | Tổng thể (chung) + Chi tiết (cá nhân) | `[ ]` Chưa có file `.drawio` (cả sơ đồ tổng thể chung lẫn sơ đồ chi tiết A–F & Class Diagram) |
| **6** | Viết báo cáo PDF (Ch. 1 chung + Ch. 2–4 cá nhân) & Phụ lục Nhật ký AI | Ch. 1 (chung) + Ch. 2–4 & AI Log (cá nhân) | `[~]` Đã có nền `AI_LOG.md` (4 dòng code WPF); chưa có Chương 1–4 và chưa hoàn thiện phụ lục Nhật ký AI |
| **7** | Quay video demo 3–5 phút, đóng gói LMS & ôn vấn đáp | Cá nhân | `[ ]` Chưa thực hiện |

---

## 2. Chi tiết toàn bộ công việc để làm ra sản phẩm

### Giai đoạn 1: Khởi động, phân tích đề & chuẩn bị môi trường
- `[x]` Nghiên cứu đề bài (`BTL MiniProject - De bai_1.docx`): bóc tách 6 chủ đề A–F, câu hỏi riêng Đề 1, Minh họa đặc trưng (B), quy định dùng AI, 5 sản phẩm nộp và thang điểm cá nhân (3,0 + 2,5 + 1,5 + 1,0 + 2,0 = 10,0).
- `[x]` Khởi tạo repository Git và solution Visual Studio (`.NET 8`, WPF, không phụ thuộc gói NuGet để đảm bảo chạy offline).
- `[x]` Chuẩn bị đủ công cụ trên máy: **ETABS**, **Visual Studio / .NET 8 SDK**, **AutoCAD** (kiểm tra DXF/DWG ở F6), **Draw.io**, **OBS Studio (60 fps)** phục vụ đo hiệu năng E3 và quay video demo 3–5 phút.
- `[x]` Chốt thông tin cá nhân (**Từ Quang Thịnh – 0313068 – 68TH1**) và tên file nộp **`0313068_TuQuangThinh_De1.zip`**.
- `[ ]` Chốt hạn nộp trên LMS khi có thông báo chính thức.
- `[ ]` Thống nhất với nhóm tiến độ 2 phần chung còn lại theo đề gốc (**Chương 1 ≤ 2 trang** và **Sơ đồ kiến trúc tổng thể `.drawio`**) — nếu nhóm chưa làm thì chủ động thực hiện để không bị chặn điều kiện chấm bài.

---

### Giai đoạn 2: Dựng mô hình & chạy phân tích trên ETABS thật *(Đã xong)*
- `[x]` Dựng mô hình chuẩn **nhà 3 tầng, lưới 3×4 nhịp** (`X: 0/6/12/18 m`, `Y: 0/5/10/15/20 m`, cao tầng `3,6 m`): 60 cột `300×300`, 93 dầm `220×450`, 36 sàn dày `120 mm`; tĩnh tải thêm `1 kN/m²`, hoạt tải `4 kN/m²`.
- `[x]` Chốt điều kiện biên chân cột (**ngàm** chặn `UX, UY, UZ, RX, RY, RZ`) và mác bê tông (**B25**) — ghi thống nhất vào báo cáo.
- `[x]` Gán thêm **1 tải ngang theo phương X (`WX`)** để khung có chuyển vị ngang rõ rệt.
- `[x]` Chạy phân tích kết cấu (*Run Analysis* — 0 negative eigenvalues), lưu `.EDB` và **xuất lại file văn bản `.e2k`**.
- `[x]` Xuất bảng chuyển vị nút từ ETABS (`Etabs/output/batang.xlsx`, tải `WX`) & ghép tọa độ từ `.e2k` → tạo `btl_thinh_khuyen_tuyen/Etabs/chuyenvi.csv` đúng tiêu đề `X,Y,Z,Ux (mm),Uy (mm),Uz (mm)` (tọa độ **mét**, `max|Ux| = 17.246 mm`).
- `[x]` Kiểm chứng nạp `chuyenvi.csv` qua `DisplacementField.LoadCsv` của chương trình WPF: khớp **80/80 nút**, `unmatched = 0`, `IsSynthetic = false`, chân cột `Z = 0` có `|u| = 0`.
- `[x]` Nhân bản mô hình chuẩn thành **4 file 5, 10, 20, 40 tầng** (`Nha05/10/20/40Tang_Luoi3x4.EDB` & `.e2k`, đã Run Analysis & xuất Excel `output/`; `315 / 630 / 1.260 / 2.520` cấu kiện) phục vụ đo hiệu năng E3.
- `[x]` Gom toàn bộ file ETABS đầu ra (`.EDB`, `.e2k`, `output/*.xlsx`, `chuyenvi.csv`) vào `btl_thinh_khuyen_tuyen/Etabs/`.

---

### Giai đoạn 3: Khảo sát thực nghiệm & nghiên cứu kỹ thuật ETABS (6 chủ đề A–F, làm cá nhân)
*(Mỗi mục đều phải có ảnh do chính bạn tự chụp, phân biệt rõ **[Dữ kiện]** / **[Suy luận]** kèm căn cứ và liên hệ môn học; không bịa số, không dùng chung ảnh/số đo với thành viên khác.)*

- `[ ]` **Chủ đề A – Kiến trúc phần mềm & mô hình dữ liệu:**
  - Chụp menu chính, menu *Tools*; tra cứu tài liệu chính thức CSI OAPI về API/plugin.
  - Mở `.e2k`, chụp và giải thích các bảng `$ POINT COORDINATES`, `$ LINE CONNECTIVITIES`, `$ AREA CONNECTIVITIES`, `$ FRAME SECTIONS`, `$ LINE ASSIGNS`, `$ AREA ASSIGNS`.
  - Mở song song Plan & 3D, thay đổi tiết diện 1 dầm, chụp trước/sau để chứng minh cơ chế đồng bộ từ 1 mô hình dữ liệu.
  - Đo dung lượng file trước/sau phân tích; copy riêng `.EDB` sang thư mục khác mở kiểm tra còn kết quả không; lập bảng so sánh `.EDB` vs `.e2k`.
- `[ ]` **Chủ đề B – Lõi đồ họa & đường ống đồ họa:**
  - Chụp *Options > Graphics Mode*, so sánh chế độ *Standard* và *DirectX*.
  - Chụp tất cả chế độ hiển thị có trong ETABS; lập bảng chỉ ra sự khác nhau ở từng giai đoạn của graphics pipeline.
  - Kiểm tra tùy chọn ánh sáng, đổ bóng, độ trong suốt (nếu không có ghi rõ không tìm thấy trong phiên bản đang dùng).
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
  - Xuất *File > Export > .DXF/.DWG File*, mở trong **AutoCAD** và so sánh với bản vẽ triển khai kết cấu.
- `[ ]` **Kiểm chứng nguồn trích dẫn:** đối chiếu mọi nhận định với tài liệu chính thức CSI (Knowledge Base, OAPI, Snap Options…), bảo đảm mọi liên kết đều truy cập được.

---

### Giai đoạn 4: Thiết kế, lập trình & kiểm thử chương trình minh họa WPF/C# ("ETABS Mini")

#### 4.1. Thư viện lõi `btl_thinh_khuyen_tuyen.Core` (31 file `.cs`, không phụ thuộc WPF)
- `[x]` **Toán & Hình học 3D (`Geometry/` – 6 file):**
  - `Vec3.cs`, `MeshData.cs`, `MeshExtensions.cs`, `EarClipper.cs`, `Extruder.cs`: vector 2D/3D, lưới tam giác, kiểm tra chiều cuốn/thể tích, đùn tiết diện thanh & sàn.
  - `PolygonRegion.cs`: chia dải đứng thành hình thang rồi tam giác cho **sàn có lỗ mở (Opening)**.
- `[x]` **Mô hình dữ liệu kết cấu (`Model/` – 7 file, Chủ đề A):**
  - `Sections.cs`, `Elements.cs`, `Wall.cs`, `StructuralModel.cs`, `ModelFactory.cs`, `ElementInfo.cs`: `Node`, `Story`, `GridSystem`, `Column`, `Beam`, `Slab`, `Wall` (4 nút + chiều dày), nhà mẫu 3×4×3 (`60 cột, 93 dầm, 36 sàn`).
  - `StructureEditor.cs`: sửa lưới trục & tầng (thêm/xóa/dời trục, thêm/chèn/xóa tầng, đổi cao tầng) với nội suy tuyến tính giữ cấu kiện đi theo.
- `[x]` **Dựng hình & Chỉnh sửa (`Drawing/` – 3 file):**
  - `DrawController.cs`: máy trạng thái chuỗi sự kiện vẽ cột, dầm, tường, sàn đa giác/chữ nhật/ô lưới, lỗ mở.
  - `ElementBuilder.cs`: chuyển điểm bấm thành đối tượng kết cấu (hỗ trợ *Một tầng / Mọi tầng*).
  - `EditTools.cs`: sao chép, di chuyển, nhân lên mọi tầng.
- `[x]` **Lưu/Mở mô hình (`IO/` – 1 file):**
  - `ModelFile.cs`: lưu/mở định dạng văn bản `.etabsmini` (JSON lưu lưới, tầng, nút có số hiệu và cấu kiện tham chiếu nút — cùng tư duy với `.e2k`).
- `[x]` **Lệnh & Hoàn tác (`Commands/` – 3 file):**
  - `Commands.cs`, `BatchCommand.cs`, `EditCommands.cs`: mẫu *Command* + `UndoStack`, hỗ trợ đổi tiết diện đơn/hàng loạt và các lệnh vẽ/chỉnh sửa hoàn tác theo từng bước.
- `[x]` **Lọc hiển thị (`Display/` – 1 file):**
  - `ViewLimits.cs`: hộp lọc đối tượng mô phỏng *Set Limits* của ETABS (ẩn trọn phần tử ngoài hộp, không cắt cụt).
- `[x]` **Biến dạng khung phẳng & Bản đồ màu (`Analysis/` – 3 file, Minh họa đặc trưng Đề 1):**
  - `FramePlane.cs`, `DisplacementField.cs`, `ColorMap.cs`: biến dạng `P = P₀ + k·u`, dữ liệu mô phỏng và nạp/xuất CSV (`FromCsv`, `ToCsv`), bản đồ màu cầu vồng theo `|u|`.
- `[x]` **Camera 3D, Chọn đối tượng & Bắt điểm (`Interaction/` – 7 file, Chủ đề C & D):**
  - `OrbitCamera.cs`, `CameraTools.cs`: Orbit quanh vùng chọn, Pan, Zoom tại con trỏ, Zoom Extents, chuyển Phối cảnh ↔ Trực giao.
  - `Picking.cs`, `SelectionBox.cs`: giao tia–tam giác *Möller–Trumbore*, chọn khung *Window/Crossing* 2D & 3D (*Liang–Barsky*).
  - `PlanMapper.cs`, `PlanQuery.cs`, `PlanSnap.cs`: ánh xạ mặt bằng 2D, chọn đối tượng, bắt điểm theo ưu tiên giao điểm lưới → đầu cấu kiện → đường trục.

#### 4.2. Ứng dụng giao diện WPF `btl_thinh_khuyen_tuyen` (16 file `.cs`/`.xaml`)
- `[x]` **Khung giao diện 3 vùng & hộp thoại:** `App.xaml`, `MainWindow.xaml`, `MainWindow.Ui.cs`, `MainWindow.Panels.cs`, `Dialogs.cs` (sửa lưới/tầng, nhập thông số, căn vừa màn hình `FitToScreen`).
- `[x]` **Dựng cảnh 3D & Biến dạng:** `SceneBuilder.cs` (Extrude/Wireframe, highlight cam, camera), `DeformScene.cs` (khung gốc xám + khung biến dạng + thang màu `LinearGradientBrush`).
- `[x]` **Tương tác 3D & Mặt bằng 2D:** `MainWindow.View3D.cs`, `PlanView.cs` (mặt bằng 2D đồng bộ 3D, bắt điểm 15 px, vẽ cột/dầm/tường/sàn/lỗ).
- `[x]` **Điều phối nghiệp vụ:** `MainWindow.Actions.cs`, `MainWindow.Deform.cs`, `MainWindow.Draw.cs`, `MainWindow.File.cs`, `MainWindow.xaml.cs`.

#### 4.3. Kiểm thử tự động & hoàn thiện chuẩn nộp cá nhân
- `[x]` **Bộ kiểm thử `btl_thinh_khuyen_tuyen.Tests` (4 file `.cs`):** `Program.cs`, `BtlTestsModel.cs`, `BtlTestsInteraction.cs`, `BtlTestsDrawing.cs` với **214 kiểm thử đơn vị** (không cần gói NuGet).
- `[x]` Thay `[ĐIỀN HỌ TÊN – MSSV]` ở **36 file `.cs`** (21 `Core`, 12 WPF, 3 `Tests`) bằng thông tin cá nhân (**Từ Quang Thịnh – 0313068 – Lớp 68TH1**) kèm dòng giảng viên; bổ sung header + `// AI-assisted:` cho `App.xaml.cs`, `AssemblyInfo.cs`, `MainWindow.xaml`, `App.xaml` và thêm thông tin SV vào **11 file** kế thừa Lab 12–14.
- `[x]` Build bản **Release** (`0 Warning, 0 Error`) và chạy `dotnet run --project btl_thinh_khuyen_tuyen.Tests` xác nhận **`214 đạt, 0 lỗi`**.
- `[ ]` Cập nhật `git config --local user.name "Tu Quang Thinh"` trên máy (thay cho `Ten Cua Ban` / `bigdickboy54`).
- `[ ]` Thực hiện đủ **15 mục tự kiểm tra** trong `README.md` (gồm nạp `chuyenvi.csv`) và chụp bộ ảnh giao diện cho Chương 3.
- `[ ]` Test build bản **Release** và chạy ứng dụng trong điều kiện **ngắt Internet** ở một thư mục mới sạch `bin/`/`obj/`.

---

### Giai đoạn 5: Thiết kế hệ thống sơ đồ kiến trúc & kỹ thuật (`.drawio`)
- `[ ]` **Sơ đồ kiến trúc tổng thể ETABS** *(phần chung của nhóm — tự vẽ hoặc thống nhất với nhóm)*: các khối giao diện, CSDL mô hình, sinh hình học, lõi đồ họa, bộ giải, nhập/xuất, OAPI; mũi tên ghi rõ luồng dữ liệu; khối suy luận vẽ nét đứt kèm chú thích.
- `[ ]` **Các sơ đồ chi tiết cá nhân theo chủ đề A–F:**
  - Đường ống đồ họa từ phần tử thanh/vỏ → Extrude / biến dạng → raster hóa & tô màu pixel.
  - Chuỗi sự kiện chọn đối tượng (ray casting / Window / Crossing) và bắt điểm 2D.
  - **Sơ đồ lớp (Class Diagram)** của chương trình `EtabsMini` khớp đúng bản **214 test**.
  - Sơ đồ bổ sung cho cấu trúc dữ liệu `.EDB`/`.e2k`, ma trận camera/phép chiếu và cơ chế sinh bản vẽ 2D.
- `[ ]` Xuất toàn bộ sơ đồ sang PNG rõ nét để chèn báo cáo; giữ file `.drawio` gốc mở kiểm tra không lỗi.

---

### Giai đoạn 6: Viết báo cáo PDF & hoàn thiện Phụ lục Nhật ký AI
- `[ ]` **Chương 1 chung (≤ 2 trang)** *(phối hợp với nhóm hoặc tự làm)*: giới thiệu CSI & ETABS, phiên bản + ảnh chụp *Help > About* + loại giấy phép, mô tả mô hình thử 3 tầng 3×4 (ngàm chân cột, B25, tải `WX`) kèm ảnh 3D và bảng số phần tử (`60 cột, 93 dầm, 36 sàn = 189`).
- `[ ]` **Chương 2 cá nhân (4–4,5 trang):** trình bày phân tích đủ 6 chủ đề A–F và câu hỏi riêng Đề 1 từ kết quả Giai đoạn 3 (ảnh tự chụp, bảng đo E3, gắn nhãn `[Dữ kiện]`/`[Suy luận]`, liên hệ môn học).
- `[ ]` **Chương 3 cá nhân (2–2,5 trang):** kiến trúc 2 project (`Core` + `WPF`), sơ đồ lớp, hệ thống công thức toán đồ họa, ảnh chụp giao diện thực tế (kể cả khi nạp `chuyenvi.csv`), bảng *Cơ chế – File – Hàm* (Mục 3 bên dưới).
- `[ ]` **Chương 4 cá nhân (~1 trang):** đánh giá, đối chiếu giữa ETABS thật và chương trình minh họa, nêu trung thực giới hạn kỹ thuật (nội suy tuyến tính giữa 2 nút, khung phẳng, chỉ vẽ trên mặt bằng, thể tích không trừ phần giao, chưa tối ưu hàng chục nghìn cấu kiện).
- `[~]` **Phụ lục Nhật ký AI:** hoàn thiện từ `AI_LOG.md` sẵn có — điền hết phần `[Sinh viên tự điền / SINH VIÊN GHI]`, bổ sung các lượt dùng AI cho ETABS/tài liệu/báo cáo, đính kèm nguyên văn các prompt chính và ghép vào cuối báo cáo.
- `[ ]` Rà soát toàn văn: mở kiểm tra 100% link trích dẫn (không có nguồn bịa), đánh số & nhắc tên mọi hình/bảng, kiểm soát đúng số trang (Chương 1 ≤ 2 trang; Chương 2–4 từ 5–8 trang) và xuất **PDF**.

---

### Giai đoạn 7: Quay video demo, đóng gói nộp LMS & ôn vấn đáp cá nhân
- `[ ]` Lên kịch bản, quay màn hình thao tác ETABS thật + chạy chương trình minh họa WPF (biến dạng/màu/CSV, đổi tiết diện 2D–3D + Undo + dựng hình, camera, chọn/bắt điểm, Set Limits), biên tập gọn trong **3–5 phút**.
- `[ ]` Làm sạch gói nộp: xóa `bin/`, `obj/`, `.vs/`; **không nén** các file quản lý công việc nội bộ (`03_ViecConThieu_CaNhan.md`, `04_TongHop_CongViec_BTL_De1_ETABS.md`, `Dang ky...`, `HuongDan...`, `BTL MiniProject - De bai_1.docx`, thư mục `tai_lieu/` nếu có).
- `[ ]` Đóng gói **`0313068_TuQuangThinh_De1.zip`** gồm đủ: (1) Báo cáo `.pdf` (gồm Ch. 1 chung + Ch. 2–4 cá nhân + Phụ lục Nhật ký AI), (2) File `.drawio` (tổng thể + chi tiết), (3) Solution WPF/C# sạch, (4) Video `.mp4` 3–5 phút, (5) `chuyenvi.csv` mẫu (khuyến nghị).
- `[ ]` Giải nén file `.zip` sang thư mục mới, ngắt mạng, build Release & chạy kiểm chứng → nộp lên LMS → tải lại từ LMS mở kiểm tra lần cuối.
- `[ ]` Ôn toàn bộ báo cáo, bảng *Cơ chế – File – Hàm* và tự tập sửa nhanh code khi tắt AI để thi **vấn đáp cá nhân 7–10 phút (2,0 điểm)**.

---

## 3. Bảng "Cơ chế – File – Hàm" đối chiếu mã nguồn (bản 214 test, dùng cho Chương 3 & ôn vấn đáp)

| Mã | Cơ chế | File thực tế trong repo | Hàm / Thành phần chính |
|:-:|---|---|---|
| **DT1** | Biến dạng khung phẳng `P = P₀ + k·u` | `Core/Analysis/DisplacementField.cs`, `Core/Analysis/FramePlane.cs`, `DeformScene.cs` | `Deformed`, `FromCsv`, `DeformScene.Build` |
| **DT2** | Tô màu theo chuyển vị `\|u\|` | `Core/Analysis/ColorMap.cs`, `DeformScene.cs` | `Normalize`, `VertexParameter`, `Rainbow` |
| **A-1** | Lớp cấu kiện & đùn tiết diện 3D (cột/dầm/sàn/tường) | `Core/Model/Elements.cs`, `Core/Model/Wall.cs`, `Core/Geometry/Extruder.cs` | `BuildMesh`, `LocalAxes`, `Extrude`, `ExtrudeSlab` |
| **A-2** | Đổi tiết diện đơn/hàng loạt, đồng bộ 2D & 3D + Undo | `Core/Commands/Commands.cs`, `Core/Commands/BatchCommand.cs`, `MainWindow.xaml.cs` | `ChangeSectionCommand`, `BatchCommand`, `RefreshAll` |
| **A-3** | Dựng hình (cột/dầm/tường/sàn/lỗ), sửa lưới/tầng & lưu `.etabsmini` | `Core/Drawing/DrawController.cs`, `ElementBuilder.cs`, `EditTools.cs`, `Core/Model/StructureEditor.cs`, `Core/IO/ModelFile.cs`, `Core/Geometry/PolygonRegion.cs` | Máy trạng thái vẽ, chia đa giác có lỗ, nội suy sửa lưới/tầng, đọc/ghi JSON |
| **C-1** | Xoay quanh tâm vùng chọn (Orbit) | `Core/Interaction/CameraTools.cs` | `OrbitAbout` |
| **C-2** | Zoom giữ nguyên điểm dưới con trỏ | `Core/Interaction/CameraTools.cs`, `Core/Interaction/OrbitCamera.cs` | `ZoomAtCursor`, `ZoomAt` |
| **C-3** | Zoom toàn bộ mô hình | `Core/Interaction/OrbitCamera.cs` | `ZoomExtents` |
| **C-4** | Đổi phép chiếu Phối cảnh ↔ Trực giao | `Core/Interaction/CameraTools.cs` | `SetProjection` |
| **D-1** | Nhấp chọn bằng tia (Möller–Trumbore) | `Core/Interaction/Picking.cs`, `Core/Interaction/CameraTools.cs` | `HitAabb`, `HitTriangle`, `PickHit` |
| **D-2** | Bảng thuộc tính & tô sáng đồng bộ | `MainWindow.Actions.cs`, `SceneBuilder.cs` | `UpdateProperties`, tô sáng cam |
| **D-3** | Khung chọn Window / Crossing (Liang–Barsky) | `Core/Interaction/SelectionBox.cs` | `SegmentHitsRect`, `SelectPlan`, `Select3D` |
| **D-4** | Bắt điểm lưới, đầu cấu kiện & trục trên mặt bằng 2D | `Core/Interaction/Picking.cs`, `Core/Interaction/PlanSnap.cs`, `PlanView.cs` | `SnapToGrid`, `PlanSnap`, `SnapPixels` |
| **Limits** | Lọc hiển thị Set Limits (không cắt hình) | `Core/Display/ViewLimits.cs` | `Allows`, `SetBox`, `ResetTo` |

*(Ghi nhớ: không nén file này, `03_ViecConThieu_CaNhan.md` và các tài liệu quản lý nội bộ vào gói `0313068_TuQuangThinh_De1.zip` nộp trên LMS.)*
