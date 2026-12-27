# KẾ HOẠCH TỔNG THỂ HOÀN THIỆN BTL CÁ NHÂN — LÊ VĂN KHUYẾN
## Học phần Đồ họa máy tính (HUCE) — Đề 1: CSI ETABS (Chủ đề trọng tâm: A, C, F + Minh họa đặc trưng B)

**Sinh viên thực hiện:** Lê Văn Khuyến · **MSSV:** `0306368` · **Lớp:** `68TH1`  
**Giảng viên hướng dẫn:** ThS. Nguyễn Văn Hải (`hainv1@huce.edu.vn`) — NCM Tin học Xây dựng  
**Tệp nộp LMS cá nhân:** **`0306368_LeVanKhuyen_De1.zip`**  
**Căn cứ:** `BTL MiniProject - De bai_1.docx`, khung tổng hợp của nhóm trưởng (`Thinh/`) và hiện trạng thực tế trong thư mục `Khuyen/`.  
**Quy tắc bắt buộc:** Chỉ **Chương 1**, **mô hình thử ETABS** (`Etabs/`) và **Sơ đồ kiến trúc tổng thể** (`so_do/01_KienTrucTongThe_ETABS.drawio`) là phần chung nhóm. Từ Chương 2 trở đi (ảnh chụp màn hình, số đo A5/D3/E3, sơ đồ chi tiết A–F, mã nguồn `Khuyen`, báo cáo, Nhật ký AI và video 3–5 phút) đều do **Lê Văn Khuyến tự thực hiện 100%**.

---

## 1. Tổng quan hiện trạng 5 sản phẩm nộp (Mục 7 Đề bài)

| # | Sản phẩm nộp | Hiện trạng trong `Khuyen/` | Việc còn phải làm |
|:-:|---|---|---|
| 1 | **Báo cáo PDF** (Ch. 1 chung ≤ 2 tr + Ch. 2–4 cá nhân 5–8 tr) | Đã có khung `KhungBaoCao_ChungNhom_De1.docx` (có sẵn Ch. 1 chung nhóm) | Điền thông tin cá nhân, hoàn thành Ch. 2 (6 chủ đề A–F), Ch. 3 (app `Khuyen`: DT + A, C, F), Ch. 4, chèn ảnh tự chụp, rà soát link & xuất PDF |
| 2 | **Sơ đồ kiến trúc `.drawio`** (Tổng thể chung + Chi tiết cá nhân) | Đã có `so_do/01_KienTrucTongThe_ETABS.drawio` (chung nhóm) | Tự vẽ mới `so_do/02_SoDoChiTiet_LeVanKhuyen.drawio` (A–F + Class Diagram riêng của `Khuyen.Core`) và xuất PNG |
| 3 | **Mã nguồn WPF/C#** (chạy offline) | Mới có project trống `Khuyen/Khuyen.csproj` | Lập trình trọn bộ 3 project (`Khuyen.Core`, `Khuyen`, `Khuyen.Tests`) theo [`PLAN_CODE_WPF.md`](PLAN_CODE_WPF.md), chạy test đạt 100%, tạo `Khuyen.sln` |
| 4 | **Video demo 3–5 phút** (`.mp4`) | Đã có khung hướng dẫn `HuongDan_ChupAnh_DoE3.md` | Quay video cá nhân thao tác ETABS thật + chạy app `Khuyen` (Biến dạng B + A, C, F + mở DXF trong AutoCAD) |
| 5 | **Nhật ký AI** (Phụ lục báo cáo) | Chưa tạo `AI_LOG.md` | Ghi chép đầy đủ mọi lượt dùng AI (6 cột + nguyên văn prompt chính + kiểm chứng thực tế) và ghép vào cuối báo cáo |
| + | **Mô hình thử ETABS** (chung nhóm) | **Đã có đủ** trong `Khuyen/Etabs/` (5 mô hình 3/5/10/20/40 tầng `.EDB`/`.e2k`, `output/*.xlsx`, `chuyenvi.csv`) | Dùng để tự thao tác, tự chụp ảnh, tự đo A5/D3/E3 và nạp `chuyenvi.csv` vào app `Khuyen` |

---

## 2. Lộ trình thực hiện theo 7 Giai đoạn ưu tiên

### Giai đoạn 1 — Chuẩn bị môi trường & thông tin cá nhân
- `[x]` Chốt thông tin cá nhân: **Lê Văn Khuyến – `0306368` – Lớp `68TH1`** → gói nộp `0306368_LeVanKhuyen_De1.zip`.
- `[x]` Đã có bộ mô hình ETABS chung nhóm trong `Khuyen/Etabs/` (`NhaBaTang_Luoi3x4.EDB`, `Nha05/10/20/40Tang_Luoi3x4.EDB`, `chuyenvi.csv`).
- `[ ]` Kiểm tra đủ phần mềm trên máy cá nhân: **ETABS 22.0.0**, **Visual Studio / .NET 8 SDK**, **AutoCAD** (kiểm chứng F6 & file DXF xuất từ app `Khuyen`), **Draw.io**, **OBS Studio (60 fps)**.
- `[ ]` Tạo thư mục `Khuyen/anh_khao_sat/` để lưu toàn bộ ảnh tự chụp đúng quy ước đặt tên.

---

### Giai đoạn 2 — Xây dựng & kiểm thử Chương trình minh họa WPF/C# `Khuyen` *(2,5 điểm)*
Thực hiện chi tiết theo **[`PLAN_CODE_WPF.md`](PLAN_CODE_WPF.md)**:
- `[ ]` **P1:** Tạo 3 project (`Khuyen.Core`, `Khuyen`, `Khuyen.Tests`), đồng bộ đầy đủ **Chủ đề A (Mức 2)** từ khung chuẩn của nhóm sang namespace `Khuyen.Core` / `Khuyen`, tạo `Khuyen.sln` + `Khuyen.slnx`, chạy đạt `214/214` test nền A + DT.
- `[ ]` **P2:** Cài đặt **Chủ đề A** (mô hình 3×4×3 = 189 cấu kiện, đổi tiết diện & chiều dày sàn + Undo/Redo) và **Minh họa đặc trưng Đề 1** (khung phẳng biến dạng Slider `k = 0..200`, bản đồ màu `|u|`, nạp `Etabs/chuyenvi.csv` khớp 80/80 nút).
- `[ ]` **P3:** Cài đặt **Chủ đề C** (Orbit quanh cấu kiện được chọn không nhảy góc nhìn, Zoom tại con trỏ chuột, Zoom Extents, chuyển Phối cảnh ↔ Trực giao + FOV, Set Limits lọc hộp X/Y/Z và preset cắt giữa nhịp).
- `[ ]` **P4:** Cài đặt **Chủ đề F** (giao tuyến mặt phẳng `z = z_cut` với lưới tam giác → ghép vòng kín → tô Hatch 45° → phân biệt nét cắt đậm & nét thấy mảnh phía dưới → đối chiếu Story Plan kiểu ETABS & Elevation theo trục → xuất `.DXF` R12 mở bằng AutoCAD).
- `[ ]` **P5:** Dựng giao diện WPF `Khuyen` (bố cục 2 khung nhìn 3D | Studio 2D + thanh trượt `z_cut` + mặt phẳng cắt bán trong suốt trên 3D), kiểm chứng đồng bộ 2D–3D khi đổi tiết diện/chiều dày sàn.
- `[ ]` **P6:** Bổ sung header đầy đủ mọi tệp `.cs`/`.xaml`, chạy toàn bộ `~120+` test ĐẠT, build **Release** `0 Warning / 0 Error`, chụp bộ ảnh Chương 3 (`Hinh_3_2` đến `Hinh_3_5`, bao gồm ảnh mở tệp `.DXF` do app `Khuyen` xuất ra trong AutoCAD).

---

### Giai đoạn 3 — Khảo sát thực nghiệm ETABS cá nhân đủ 6 chủ đề A–F *(3,0 + 1,5 điểm)*
Làm theo từng lượt trong [`HuongDan_ChupAnh_DoE3.md`](HuongDan_ChupAnh_DoE3.md), **tự thao tác & tự chụp 100% trên máy cá nhân**, mọi nhận định phân rõ **`[Dữ kiện]`** và **`[Suy luận]` + căn cứ**:
- `[ ]` **Chương 1:** Chụp `Help > About ETABS` (ghi chính xác loại giấy phép) & ảnh 3D tổng thể mô hình `NhaBaTang_Luoi3x4.EDB`.
- `[ ]` **Chủ đề A:** Menu chính & `Tools` (kèm tra cứu CSI OAPI), chụp các khối `.e2k`, đổi tiết diện 1 dầm khi mở song song Plan & 3D, đo dung lượng & thử copy riêng `.EDB` (Bảng 2.1).
- `[ ]` **Chủ đề B:** Chụp `Options > Graphics Mode` (*Standard* vs *DirectX*), bảng so sánh chế độ hiển thị theo Graphics Pipeline, kiểm tra ánh sáng/đổ bóng/trong suốt, chụp trước/sau **Extrude View** và phóng to **Contour sàn**.
- `[ ]` **Chủ đề C *(đào sâu thêm vì là chủ đề trọng tâm)*:** Thử Orbit (có chọn vs không chọn), Zoom ở góc màn hình, kiểm tra ViewCube/Walk mode, chụp Phối cảnh vs Song song + ghi `Aperture`, công thức `Zoom Extents`, phép chiếu Plan/Elevation/3D, `Set Display Options`, thí nghiệm `Set Building View Limits` X từ `0..9 m` cắt giữa nhịp.
- `[ ]` **Chủ đề D:** `Ctrl+Click` chỗ chồng đối tượng, chuỗi sự kiện vẽ 1 dầm, đo số đối tượng quét Window vs Crossing cùng 1 vùng, chọn theo mặt phẳng/thuộc tính, chụp bắt điểm nút lưới & `Snap Options`.
- `[ ]` **Chủ đề E:** Giải thích instancing/LOD/frustum culling/BVH/batching (`[Suy luận]` + căn cứ), chụp `File > Export / Import`, **tự đo 40 lượt E3** trên máy cá nhân (`5/10/20/40` tầng × Wireframe & Extrude × 5 lần bằng OBS 60 fps, ghi rõ cấu hình CPU/GPU/RAM/độ phân giải).
- `[ ]` **Chủ đề F *(đào sâu thêm vì là chủ đề trọng tâm)*:** Nhận xét nét vẽ Plan/Elevation, thử đổi tiết diện kiểm tra nhãn tự cập nhật, kiểm chứng DXF xuất ra không tự cập nhật, chụp đối chiếu **Plan Story2 (`Z = 7.2 m`)** vs **Reference Plane giữa tầng (`Z = 5.4 m`)** (chứng minh ETABS lọc theo cao độ tầng chứ không cắt hình học như Revit hay app `Khuyen`!), chụp Elevation 2 trục, xuất DXF/DWG mở bằng AutoCAD so sánh với bản vẽ triển khai.

---

### Giai đoạn 4 — Vẽ hệ thống sơ đồ kiến trúc & kỹ thuật (`.drawio` + PNG)
- `[ ]` Mở kiểm tra `so_do/01_KienTrucTongThe_ETABS.drawio` (chung nhóm) và xuất `01_KienTrucTongThe_ETABS.png` (Zoom 200%).
- `[ ]` Tự vẽ tệp sơ đồ chi tiết cá nhân **`so_do/02_SoDoChiTiet_LeVanKhuyen.drawio`** gồm 7 tab (bố cục & màu sắc do Khuyến tự trình bày):
  1. `A_MoHinhDuLieu_E2K`: cấu trúc bảng nút–thanh–vỏ–tiết diện trong ETABS & quan hệ 1 nguồn dữ liệu → đa khung nhìn.
  2. `B_GraphicsPipeline`: đường ống đồ họa từ thanh/vỏ → Extrude / biến dạng `P = P₀ + k·u` → tô màu contour.
  3. `C_Camera_PhepChieu`: hệ tọa độ Model → View (LookAt) → Projection (Perspective/Ortho), cơ chế `RebasePivot`, `ZoomAtCursor` & `Set Limits`.
  4. `D_Chon_BatDiem`: chuỗi sự kiện Ray Casting / Window–Crossing / Object Snap.
  5. `E_HieuNang_TraoDoi`: kỹ thuật tối ưu dữ liệu lớn & luồng xuất/nhập IFC, DXF, `.e2k`.
  6. `F_CatMatPhang_SinhBanVe2D` *(sơ đồ nổi bật của Khuyến)*: luồng `MeshData` → lọc AABB theo `z_cut` → `Plane–Triangle Intersection` → `ContourLoopBuilder` → `HatchGenerator (45°)` + chiếu nét thấy mảnh → `Drawing2DCanvas` & `DxfExporter`.
  7. `ClassDiagram_KhuyenCore`: sơ đồ lớp UML khớp 100% kiến trúc `Khuyen.Core` (`LabBase`, `TopicA_Model`, `TopicB_Deformation`, `TopicC_Camera`, `TopicF_Drawing2D`).
- `[ ]` Xuất toàn bộ sơ đồ sang PNG rõ nét để chèn vào báo cáo Word.

---

### Giai đoạn 5 — Viết báo cáo cá nhân & Hoàn thiện Nhật ký AI *(Phụ lục 1,0 điểm)*
- `[ ]` Lưu bản sao `KhungBaoCao_ChungNhom_De1.docx` thành **`BaoCao_0306368_LeVanKhuyen_De1.docx`** và điền bìa/header cá nhân (`Lê Văn Khuyến – 0306368 – 68TH1`).
- `[ ]` **Chương 1 chung (≤ 2 trang):** Điền đúng loại giấy phép hiển thị, chèn `Hinh_1_1_HelpAbout.png` và `Hinh_1_2_MoHinh3D.png`.
- `[ ]` **Chương 2 cá nhân (~4 trang):** Viết phân tích đủ 6 chủ đề A–F từ kết quả tự khảo sát Giai đoạn 3 (chèn ảnh cá nhân, bảng A5, bảng E3 40 lượt, sơ đồ chi tiết, đánh dấu rõ `[Dữ kiện]`/`[Suy luận]` và liên hệ kiến thức môn học).
- `[ ]` **Chương 3 cá nhân (~2–2,5 trang):** Trình bày kiến trúc 3 project `Khuyen`, `ClassDiagram_KhuyenCore`, hệ thống công thức toán đồ họa đã cài đặt (`P = P₀ + k·u`, `RebasePivot`, `ZoomAtCursor`, `ZoomExtents`, giao tuyến `Plane–Triangle`, scanline `Hatch 45°`), ảnh chụp app `Khuyen` + ảnh mở DXF trên AutoCAD, và Bảng đối chiếu *Cơ chế – Tệp – Hàm*.
- `[ ]` **Chương 4 cá nhân (~1 trang):** Đối chiếu ETABS 22.0.0 với chương trình `Khuyen` (đặc biệt nhấn mạnh điểm khác biệt giữa *Story Plan của ETABS* và *Geometric Cut Plane tại cao độ bất kỳ* đã cài đặt) và nêu trung thực giới hạn kỹ thuật.
- `[ ]` **Phụ lục Nhật ký AI (`AI_LOG.md` → ghép cuối báo cáo):** Đủ bảng 6 cột (`Ngày | Công cụ | Mục đích | Câu hỏi chính | Kết quả dùng vào đâu | Đã kiểm chứng/sửa gì`) + nguyên văn các prompt chính dùng sinh mã/phân tích.
- `[ ]` Kiểm tra 100% đường dẫn trích dẫn (không có nguồn bịa hoặc link chết), kiểm soát số trang (**Ch. 1 ≤ 2 trang; Ch. 2–4 trong khoảng 5–8 trang**) → xuất **`BaoCao_0306368_LeVanKhuyen_De1.pdf`**.

---

### Giai đoạn 6 — Quay Video Demo 3–5 phút & Đóng gói nộp LMS
- `[ ]` **Kịch bản video `0306368_LeVanKhuyen_De1.mp4` (4 phút 00 giây — nằm đẹp trong khung 3–5 phút):**
  - `0:00–0:20`: Giới thiệu Lê Văn Khuyến – 0306368 – 68TH1, Đề 1 ETABS, trọng tâm A, C, F + Minh họa đặc trưng B.
  - `0:20–1:30`: Thao tác trên **ETABS thật**: Extrude View, biến dạng & contour, đổi Phối cảnh/Song song + Set Limits cắt giữa nhịp, so sánh Story2 Plan vs Reference Plane, xuất DXF.
  - `1:30–2:20`: Chạy **App `Khuyen` — Minh họa đặc trưng B**: chọn khung phẳng trục B/2, nạp `Etabs/chuyenvi.csv` thật (80/80 nút), kéo Slider `k = 0..200`, bật bản đồ màu + Legend.
  - `2:20–3:05`: Chạy **App `Khuyen` — Chủ đề A & C**: chọn cột/nhóm cột → Orbit quanh đúng tâm cột vừa chọn, Zoom tại con trỏ ở góc màn hình, Zoom Extents, chuyển Phối cảnh ↔ Trực giao, thử Set Limits `Chỉ T2` và `X∈[0..9]`; đổi tiết diện cột `300×300 → 500×500` và chiều dày sàn → thấy 3D & 2D tự cập nhật đồng thời + Ctrl+Z hoàn tác.
  - `3:05–4:00`: Chạy **App `Khuyen` — Chủ đề F (điểm nhấn)**: kéo thanh trượt cao độ cắt `z_cut` từ `1.80 m → 5.40 m → 6.95 m → 7.14 m` (thấy mặt phẳng cắt 3D di chuyển, nét cắt đậm + hatch 45° + nét thấy mảnh tự cập nhật tức thì); chuyển sang tab Story Plan & Elevation để đối chiếu; bấm **Xuất DXF** và mở nhanh tệp `.dxf` trong AutoCAD kiểm chứng!
- `[ ]` **Làm sạch & nén `0306368_LeVanKhuyen_De1.zip`:**
  - Xóa sạch `bin/`, `obj/`, `.vs/`.
  - **KHÔNG nén kèm** các tệp quản lý công việc (`PLAN_CODE_WPF.md`, `PLAN_TONGTHE_BTL.md`, `HuongDan_ChupAnh_DoE3.md`, `KhungBaoCao_ChungNhom_De1.docx`, ảnh thô thừa).
  - Bên trong gói `.zip` chứa đủ: (1) `BaoCao_0306368_LeVanKhuyen_De1.pdf` (đã có Ch. 1 + Ch. 2–4 + Phụ lục Nhật ký AI), (2) `so_do/` (2 tệp `.drawio`), (3) Solution `Khuyen` sạch (`Khuyen.sln`, `Khuyen.slnx`, `Khuyen.Core/`, `Khuyen/`, `Khuyen.Tests/`, `README.md`), (4) Video `.mp4`, (5) `chuyenvi.csv` mẫu để giảng viên test ngay.
- `[ ]` Giải nén sang thư mục mới, **ngắt mạng**, mở `Khuyen.sln` build Release + chạy app + chạy `dotnet run --project Khuyen.Tests` → nộp LMS → tải lại từ LMS kiểm tra lần cuối.

---

### Giai đoạn 7 — Ôn Vấn đáp cá nhân *(2,0 điểm — 7–10 phút, không dùng AI)*
- `[ ]` Thuộc lòng Bảng *Cơ chế – Tệp – Hàm* ở Mục 6 của [`PLAN_CODE_WPF.md`](PLAN_CODE_WPF.md).
- `[ ]` Giải thích trôi chảy bằng công thức trên giấy/code:
  - Giao tuyến mặt phẳng `z = z_cut` với tam giác `(A, B, C)` và cách xử lý đỉnh nằm đúng trên mặt phẳng cắt.
  - Scanline tô Hatch 45° trong đa giác kín.
  - Công thức `OrbitCamera.ZoomAt`, `ZoomExtents`, `RebasePivot` và quy đổi `OrthoWidth = 2·R·tan(FOV_H/2)`.
  - Biến dạng `P = P₀ + k·u` và chuẩn hóa màu theo `|u| / |u|_max` (vì sao màu không đổi khi kéo `k`?).
- `[ ]` Tự tập sửa nhỏ trực tiếp trên máy khi tắt AI:
  1. Đổi góc Hatch từ `45°` sang `60°` hoặc đổi bước gạch (`spacing`) trong `HatchGenerator.cs`.
  2. Đổi khoảng phóng đại Slider `k` từ `0..200` lên `0..500`.
  3. Đổi màu nét cắt hoặc màu mặt phẳng cắt bán trong suốt trong `Drawing2DCanvas.cs` / `Viewport3DBuilder.cs`.
  4. Đổi kích thước cột mặc định của nhà mẫu từ `300×300` sang `400×400` trong `BuildingPreset.cs`.
  5. Thêm 1 preset cao độ `z_cut` mới (ví dụ `z = 9.00 m` giữa tầng 3).
