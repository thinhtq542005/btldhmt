# KẾ HOẠCH TỔNG THỂ HOÀN THIỆN BTL CÁ NHÂN — DƯƠNG VĂN TUYẾN
## Học phần Đồ họa máy tính (HUCE) — Đề 1: CSI ETABS (Chủ đề trọng tâm: A, B, E + Minh họa đặc trưng B)

**Sinh viên thực hiện:** Dương Văn Tuyến · **MSSV:** `0314968` · **Lớp:** `68TH1`  
**Giảng viên hướng dẫn:** ThS. Nguyễn Văn Hải (`hainv1@huce.edu.vn`) — NCM Tin học Xây dựng  
**Tệp nộp LMS cá nhân:** **`0314968_DuongVanTuyen_De1.zip`**  
**Căn cứ:** `BTL MiniProject - De bai_1.docx`, khung tổng hợp của nhóm trưởng (`Thinh/`) và hiện trạng thực tế trong thư mục `Tuyen/`.  
**Quy tắc bắt buộc:** Chỉ **Chương 1**, **mô hình thử ETABS** (`Etabs/`) và **Sơ đồ kiến trúc tổng thể** (`so_do/01_KienTrucTongThe_ETABS.drawio`) là phần chung nhóm. Từ Chương 2 trở đi (ảnh chụp màn hình, số đo A5/D3/E3, sơ đồ chi tiết A–F, mã nguồn `Tuyen`, báo cáo, Nhật ký AI và video 3–5 phút) đều do **Dương Văn Tuyến tự thực hiện 100%**.

---

## 1. Tổng quan hiện trạng 5 sản phẩm nộp (Mục 7 Đề bài)

| # | Sản phẩm nộp | Hiện trạng trong `Tuyen/` | Việc còn phải làm |
|:-:|---|---|---|
| 1 | **Báo cáo PDF** (Ch. 1 chung ≤ 2 tr + Ch. 2–4 cá nhân 5–8 tr) | Đã có khung `KhungBaoCao_ChungNhom_De1.docx` (có sẵn Ch. 1 chung nhóm) | Điền thông tin cá nhân, hoàn thành Ch. 2 (6 chủ đề A–F), Ch. 3 (app `Tuyen`: DT + A, B, E + bảng đo FPS 5k–20k), Ch. 4, chèn ảnh tự chụp, rà soát link & xuất PDF |
| 2 | **Sơ đồ kiến trúc `.drawio`** (Tổng thể chung + Chi tiết cá nhân) | Đã có `so_do/01_KienTrucTongThe_ETABS.drawio` (chung nhóm) | Tự vẽ mới `so_do/02_SoDoChiTiet_DuongVanTuyen.drawio` (A–F + Class Diagram riêng của `Tuyen.Core`, nhấn mạnh Đường ống đồ họa B & Kiến trúc Batching/Frustum Culling E) và xuất PNG |
| 3 | **Mã nguồn WPF/C#** (chạy offline) | Mới có project trống `Tuyen/Tuyen.csproj` | Lập trình trọn bộ 3 project (`Tuyen.Core`, `Tuyen`, `Tuyen.Tests`) theo [`PLAN_CODE_WPF.md`](PLAN_CODE_WPF.md), chạy test đạt 100%, tạo `Tuyen.sln` |
| 4 | **Video demo 3–5 phút** (`.mp4`) | Đã có khung hướng dẫn `HuongDan_ChupAnh_DoE3.md` | Quay video cá nhân thao tác ETABS thật + chạy app `Tuyen` (4 chế độ đồ họa B, Biến dạng & Contour sàn, Benchmark nhảy FPS trên 5.000–20.000 cấu kiện E) |
| 5 | **Nhật ký AI** (Phụ lục báo cáo) | Chưa tạo `AI_LOG.md` | Ghi chép đầy đủ mọi lượt dùng AI (6 cột + nguyên văn prompt chính + kiểm chứng thực tế) và ghép vào cuối báo cáo |
| + | **Mô hình thử ETABS** (chung nhóm) | **Đã có đủ** trong `Tuyen/Etabs/` (5 mô hình 3/5/10/20/40 tầng `.EDB`/`.e2k`, `output/*.xlsx`, `chuyenvi.csv`) | Dùng để tự thao tác, tự chụp ảnh, tự đo A5/D3/E3 và nạp `chuyenvi.csv` vào app `Tuyen` |

---

## 2. Lộ trình thực hiện theo 7 Giai đoạn ưu tiên

### Giai đoạn 1 — Chuẩn bị môi trường & thông tin cá nhân
- `[x]` Chốt thông tin cá nhân: **Dương Văn Tuyến – `0314968` – Lớp `68TH1`** → gói nộp `0314968_DuongVanTuyen_De1.zip`.
- `[x]` Đã có bộ mô hình ETABS chung nhóm trong `Tuyen/Etabs/` (`NhaBaTang_Luoi3x4.EDB`, `Nha05/10/20/40Tang_Luoi3x4.EDB`, `chuyenvi.csv`).
- `[ ]` Kiểm tra đủ phần mềm trên máy cá nhân: **ETABS 22.0.0**, **Visual Studio / .NET 8 SDK**, **AutoCAD** (kiểm chứng F6), **Draw.io**, **OBS Studio (60 fps)** và ghi lại cấu hình phần cứng (CPU, GPU, RAM, độ phân giải) phục vụ cả đo E3 trên ETABS lẫn đo Benchmark FPS trên app `Tuyen`.
- `[ ]` Tạo thư mục `Tuyen/anh_khao_sat/` để lưu toàn bộ ảnh tự chụp đúng quy ước đặt tên.

---

### Giai đoạn 2 — Xây dựng & kiểm thử Chương trình minh họa WPF/C# `Tuyen` *(2,5 điểm)*
Thực hiện chi tiết theo **[`PLAN_CODE_WPF.md`](PLAN_CODE_WPF.md)**:
- `[ ]` **P1:** Tạo 3 project (`Tuyen.Core`, `Tuyen`, `Tuyen.Tests`), đồng bộ đầy đủ **Chủ đề A (Mức 2)** từ khung chuẩn của nhóm sang namespace `Tuyen.Core` / `Tuyen`, tạo `Tuyen.sln` + `Tuyen.slnx`, chạy đạt `214/214` test nền A + DT.
- `[ ]` **P2:** Cài đặt **Chủ đề A** (mô hình 3×4×3 = 189 cấu kiện, đổi tiết diện & chiều dày sàn + Undo/Redo đồng bộ 2D–3D) và **Chủ đề B + Minh họa đặc trưng Đề 1** (4 chế độ hiển thị `Wireframe / HiddenLine / Shaded / Realistic`, chiếu sáng Phong + độ trong suốt sàn + trạng thái 5 giai đoạn Pipeline, biến dạng khung phẳng Slider `k = 0..200`, nạp `Etabs/chuyenvi.csv` khớp 80/80 nút, contour song tuyến tính trên phần tử vỏ sàn).
- `[ ]` **P3:** Cài đặt **Chủ đề E** (`MassiveModelFactory` sinh nhanh `5.000 / 10.000 / 15.000 / 20.000` cấu kiện, `MeshBatcher`, `SpatialChunkIndex`, `FrustumCuller` 6 mặt phẳng + p-vertex AABB test, `BenchmarkModels` xuất CSV).
- `[ ]` **P4–P5:** Dựng giao diện WPF `Tuyen` (Viewport3D + HUD FPS/DrawCalls/Culled% + Mặt bằng 2D đồng bộ + 3 Tab chức năng) và chạy thử Benchmark thật trên máy ở các mốc `5.000 / 10.000 / 20.000` cấu kiện (lưu tệp `Benchmark_Tuyen.csv` để đưa số liệu vào Chương 3!).
- `[ ]` **P6:** Bổ sung header đầy đủ mọi tệp `.cs`/`.xaml`, chạy toàn bộ `~110+` test ĐẠT, build **Release** `0 Warning / 0 Error`, chụp bộ ảnh Chương 3 (4 chế độ hiển thị B, biến dạng + contour sàn, HUD so sánh FPS trước và sau tối ưu ở 20.000 cấu kiện).

---

### Giai đoạn 3 — Khảo sát thực nghiệm ETABS cá nhân đủ 6 chủ đề A–F *(3,0 + 1,5 điểm)*
Làm theo từng lượt trong [`HuongDan_ChupAnh_DoE3.md`](HuongDan_ChupAnh_DoE3.md), **tự thao tác & tự chụp 100% trên máy cá nhân**, mọi nhận định phân rõ **`[Dữ kiện]`** và **`[Suy luận]` + căn cứ**:
- `[ ]` **Chương 1:** Chụp `Help > About ETABS` (ghi chính xác loại giấy phép) & ảnh 3D tổng thể mô hình `NhaBaTang_Luoi3x4.EDB`.
- `[ ]` **Chủ đề A:** Menu chính & `Tools` (kèm tra cứu CSI OAPI), chụp các khối `.e2k`, đổi tiết diện 1 dầm khi mở song song Plan & 3D, đo dung lượng & thử copy riêng `.EDB` (Bảng 2.1).
- `[ ]` **Chủ đề B *(đào sâu thêm vì là chủ đề trọng tâm)*:** Chụp `Options > Graphics Mode` (*Standard* vs *DirectX*), chụp đủ các chế độ hiển thị trong ETABS & lập bảng đối chiếu từng giai đoạn Graphics Pipeline, kiểm tra tùy chọn ánh sáng/đổ bóng/độ trong suốt, chụp trước/sau **Extrude View** (giải thích quét tiết diện theo hệ trục cục bộ `(e1, e2, e3)`) và chụp phóng to **Contour ứng suất/chuyển vị sàn** (nhận xét nội suy màu mượt hay theo bậc — đối chiếu với phần contour sàn trong app `Tuyen`!).
- `[ ]` **Chủ đề C:** Thử Orbit (có chọn vs không chọn), Zoom ở góc màn hình, kiểm tra ViewCube/Walk mode, chụp Phối cảnh vs Song song + ghi `Aperture`, công thức `Zoom Extents`, phép chiếu Plan/Elevation/3D, `Set Display Options`, thí nghiệm `Set Building View Limits` X từ `0..9 m`.
- `[ ]` **Chủ đề D:** `Ctrl+Click` chỗ chồng đối tượng, chuỗi sự kiện vẽ 1 dầm, đo số đối tượng Window vs Crossing cùng 1 vùng, chọn theo mặt phẳng/thuộc tính, chụp bắt điểm & `Snap Options`.
- `[ ]` **Chủ đề E *(đào sâu thêm vì là chủ đề trọng tâm)*:** Giải thích rõ cơ chế instancing, LOD, frustum culling, BVH, batching (`[Suy luận]` + căn cứ từ hành vi thực tế của ETABS), chụp `File > Export / Import`, **tự đo 40 lượt E3** trên máy cá nhân (`5/10/20/40` tầng × Wireframe & Extrude × 5 lần bằng OBS 60 fps, phân tích độ tăng thời gian theo số phần tử & so sánh Wireframe vs Extrude).
- `[ ]` **Chủ đề F:** Nhận xét nét vẽ Plan/Elevation, nhãn tiết diện tự cập nhật, kiểm chứng DXF tĩnh không tự cập nhật, chụp đối chiếu Plan Story2 vs Reference Plane giữa tầng, Elevation 2 trục, xuất DXF/DWG mở bằng AutoCAD.

---

### Giai đoạn 4 — Vẽ hệ thống sơ đồ kiến trúc & kỹ thuật (`.drawio` + PNG)
- `[ ]` Mở kiểm tra `so_do/01_KienTrucTongThe_ETABS.drawio` (chung nhóm) và xuất `01_KienTrucTongThe_ETABS.png` (Zoom 200%).
- `[ ]` Tự vẽ tệp sơ đồ chi tiết cá nhân **`so_do/02_SoDoChiTiet_DuongVanTuyen.drawio`** gồm 7 tab (bố cục & màu sắc do Tuyến tự trình bày):
  1. `A_MoHinhDuLieu_E2K`: cấu trúc bảng `.e2k`/`.EDB` & đồng bộ 1 nguồn dữ liệu → 2D/3D.
  2. `B_GraphicsPipeline_4CheDo` *(sơ đồ nổi bật 1 của Tuyến)*: đường ống đồ họa 5 bước (Vertex/Extrude → Transform → Rasterization → Z-Buffer → Phong Lighting & Alpha) chỉ rõ nhánh đi khác nhau của **Wireframe / HiddenLine / Shaded / Realistic** và nhánh **Biến dạng + Contour sàn**.
  3. `C_Camera_PhepChieu`: hệ tọa độ Model–View–Projection & cơ chế `Set Limits`.
  4. `D_Chon_BatDiem`: chuỗi sự kiện Ray Casting, Window/Crossing và Snap.
  5. `E_ToiUuHieuNang_Batch_Freeze_FC` *(sơ đồ nổi bật 2 của Tuyến)*: so sánh luồng **Baseline** (`20.000 GeometryModel3D` chưa Freeze → nghẽn CPU/Scene Graph) vs luồng **Tối ưu** (`MassiveModel` → `SpatialChunkIndex` → `MeshBatcher` → `Freeze()` → `FrustumCuller 6 mặt phẳng` → chỉ render các Chunk trong khối nhìn).
  6. `F_SinhBanVe2D`: cơ chế Story Plan / Elevation / xuất DXF tĩnh của ETABS.
  7. `ClassDiagram_TuyenCore`: sơ đồ lớp UML khớp 100% kiến trúc `Tuyen.Core` (`LabBase`, `TopicA_Model`, `TopicB_GraphicsPipeline`, `TopicE_Performance`).
- `[ ]` Xuất toàn bộ sơ đồ sang PNG rõ nét để chèn vào báo cáo Word.

---

### Giai đoạn 5 — Viết báo cáo cá nhân & Hoàn thiện Nhật ký AI *(Phụ lục 1,0 điểm)*
- `[ ]` Lưu bản sao `KhungBaoCao_ChungNhom_De1.docx` thành **`BaoCao_0314968_DuongVanTuyen_De1.docx`** và điền bìa/header cá nhân (`Dương Văn Tuyến – 0314968 – 68TH1`).
- `[ ]` **Chương 1 chung (≤ 2 trang):** Điền đúng loại giấy phép hiển thị, chèn `Hinh_1_1_HelpAbout.png` và `Hinh_1_2_MoHinh3D.png`.
- `[ ]` **Chương 2 cá nhân (~4 trang):** Viết phân tích đủ 6 chủ đề A–F từ kết quả tự khảo sát Giai đoạn 3 (chèn ảnh cá nhân, bảng A5, bảng E3 40 lượt, sơ đồ chi tiết, đánh dấu rõ `[Dữ kiện]`/`[Suy luận]` và liên hệ kiến thức môn học).
- `[ ]` **Chương 3 cá nhân (~2–2,5 trang):** Trình bày kiến trúc 3 project `Tuyen`, `ClassDiagram_TuyenCore`, công thức toán đồ họa (`P = P₀ + k·u`, nội suy song tuyến tính contour vỏ, mô hình chiếu sáng Phong `I = I_a + I_d + I_s`, trích xuất 6 mặt phẳng frustum & p-vertex AABB test), **bảng kết quả thực nghiệm FPS / Build ms / Draw Calls / Culled % trên 5.000–20.000 cấu kiện** kèm ảnh chụp app `Tuyen`, và Bảng đối chiếu *Cơ chế – Tệp – Hàm*.
- `[ ]` **Chương 4 cá nhân (~1 trang):** Đối chiếu ETABS 22.0.0 với chương trình `Tuyen` (so sánh cơ chế tăng tốc phần cứng DirectX của ETABS với các tối ưu WPF CPU/DirectX9 như Batching, Freeze, Frustum Culling) và nêu trung thực giới hạn kỹ thuật (WPF 3D không hỗ trợ custom HLSL shader/GPU instancing nên phải tối ưu bằng Mesh Batching & Spatial Chunks).
- `[ ]` **Phụ lục Nhật ký AI (`AI_LOG.md` → ghép cuối báo cáo):** Đủ bảng 6 cột + nguyên văn các prompt chính dùng sinh mã/phân tích.
- `[ ]` Kiểm tra 100% đường dẫn trích dẫn (không có nguồn bịa hoặc link chết), kiểm soát số trang (**Ch. 1 ≤ 2 trang; Ch. 2–4 trong khoảng 5–8 trang**) → xuất **`BaoCao_0314968_DuongVanTuyen_De1.pdf`**.

---

### Giai đoạn 6 — Quay Video Demo 3–5 phút & Đóng gói nộp LMS
- `[ ]` **Kịch bản video `0314968_DuongVanTuyen_De1.mp4` (4 phút 00 giây — nằm đẹp trong khung 3–5 phút):**
  - `0:00–0:20`: Giới thiệu Dương Văn Tuyến – 0314968 – 68TH1, Đề 1 ETABS, trọng tâm A, B, E + Minh họa đặc trưng B.
  - `0:20–1:25`: Thao tác trên **ETABS thật**: `Options > Graphics Mode`, chuyển Wireframe ↔ Extrude View, hiển thị biến dạng & phóng to Contour sàn, mở đối chiếu tốc độ xoay giữa mô hình 5 tầng và 40 tầng.
  - `1:25–2:15`: Chạy **App `Tuyen` — Chủ đề A & B**: trên nhà 3×4×3, đổi tiết diện cột/dầm thấy 2D & 3D cùng cập nhật + Ctrl+Z; chuyển lần lượt **4 chế độ hiển thị** (`Wireframe → HiddenLine → Shaded → Realistic`), kéo slider Specular/Opacity/góc sáng, chỉ vào 5 đèn trạng thái Graphics Pipeline.
  - `2:15–2:55`: Chạy **App `Tuyen` — Minh họa đặc trưng Đề 1**: nạp `Etabs/chuyenvi.csv` thật (80/80 nút), kéo Slider `k = 0..200` trên khung phẳng, bật bản đồ màu + bật thêm **Contour sàn (Shell)** kèm thang chú giải Legend.
  - `2:55–4:00`: Chạy **App `Tuyen` — Chủ đề E (điểm nhấn bùng nổ)**: nạp mốc **10.000 → 20.000 cấu kiện** (`240.000` tam giác), bật `Auto-Orbit` ở chế độ **Baseline** (chỉ rõ HUD: `20.000 DrawCalls`, FPS tụt thấp) → lần lượt tích bật `Freeze()` → `Mesh Batching` (`DrawCalls` tụt xuống `3`, FPS nhảy vọt!) → zoom cận góc nhà bật `Frustum Culling` (thấy `Culled %` tăng cao, số tam giác vẽ giảm mạnh, FPS giữ mượt ~60!) → bấm xuất bảng Benchmark CSV.
- `[ ]` **Làm sạch & nén `0314968_DuongVanTuyen_De1.zip`:**
  - Xóa sạch `bin/`, `obj/`, `.vs/`.
  - **KHÔNG nén kèm** các tệp quản lý công việc (`PLAN_CODE_WPF.md`, `PLAN_TONGTHE_BTL.md`, `HuongDan_ChupAnh_DoE3.md`, `KhungBaoCao_ChungNhom_De1.docx`, ảnh thô thừa).
  - Bên trong gói `.zip` chứa đủ: (1) `BaoCao_0314968_DuongVanTuyen_De1.pdf` (đã có Ch. 1 + Ch. 2–4 + Phụ lục Nhật ký AI), (2) `so_do/` (2 tệp `.drawio`), (3) Solution `Tuyen` sạch (`Tuyen.sln`, `Tuyen.slnx`, `Tuyen.Core/`, `Tuyen/`, `Tuyen.Tests/`, `README.md`), (4) Video `.mp4`, (5) `chuyenvi.csv` mẫu để giảng viên test ngay.
- `[ ]` Giải nén sang thư mục mới, **ngắt mạng**, mở `Tuyen.sln` build Release + chạy app + chạy `dotnet run --project Tuyen.Tests` → nộp LMS → tải lại từ LMS kiểm tra lần cuối.

---

### Giai đoạn 7 — Ôn Vấn đáp cá nhân *(2,0 điểm — 7–10 phút, không dùng AI)*
- `[ ]` Thuộc lòng Bảng *Cơ chế – Tệp – Hàm* ở Mục 6 của [`PLAN_CODE_WPF.md`](PLAN_CODE_WPF.md).
- `[ ]` Giải thích trôi chảy bằng công thức trên giấy/code:
  - Sự khác nhau giữa 4 chế độ `Wireframe`, `HiddenLine` (Z-Buffer depth occlusion), `Shaded` (Diffuse), `Realistic` (Phong Specular + Alpha Blending) ở từng giai đoạn của Graphics Pipeline.
  - Công thức mô hình chiếu sáng Phong (`I = k_a I_a + k_d I_d (N·L) + k_s I_s (R·V)^n`) và nội suy song tuyến tính contour trên sàn.
  - Vì sao `Mesh Batching` + `Freeze()` tăng FPS mạnh trong WPF (giảm số `DependencyObject` / draw calls & chuyển Freezable sang bất biến).
  - Cách trích xuất 6 mặt phẳng frustum từ `OrbitCamera` và phép kiểm đỉnh cực dương (**p-vertex test**) `AABB–Frustum`; lý do chia **Spatial Chunks** khi kết hợp Batching + Frustum Culling.
- `[ ]` Tự tập sửa nhỏ trực tiếp trên máy khi tắt AI:
  1. Đổi độ bóng mặc định `SpecularPower` hoặc độ trong suốt mặc định của sàn trong `DisplayPipelineConfig.cs` / `GraphicsPipelineRenderer.cs`.
  2. Thêm 1 mốc quy mô mới (ví dụ `12.500` cấu kiện = `20` tầng lưới `12×12`) trong `MassiveModelFactory.cs`.
  3. Đổi kích thước cụm Spatial Chunk (ví dụ từ `4×4` ô sang `3×3` ô) trong `SpatialChunkIndex.cs`.
  4. Đổi độ mịn lưới con contour sàn từ `4×4` lên `8×8` trong `FrameAndShellContour.cs`.
  5. Đổi khoảng phóng đại Slider `k` từ `0..200` lên `0..500`.
