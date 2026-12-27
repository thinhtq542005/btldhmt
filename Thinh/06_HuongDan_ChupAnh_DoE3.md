# HƯỚNG DẪN CHỤP ẢNH THỰC NGHIỆM, ĐO E3 & QUAY VIDEO (4 LƯỢT GỌN GÀNG)

**Sinh viên:** Từ Quang Thịnh – `0313068` – Lớp `68TH1`  
**Mục tiêu:** Bạn chỉ cần bấm theo đúng thứ tự bên dưới, lưu toàn bộ ảnh vào thư mục **`Thinh/anh_khao_sat/`** đúng tên file gợi ý để khớp 100% với các khung màu vàng trong `BaoCao_0313068_TuQuangThinh_De1_NHAP.docx`.

*(Ghi nhớ: không nén file hướng dẫn này và thư mục ảnh rời vào file `.zip` nộp LMS — ảnh đã chèn vào báo cáo PDF.)*

---

## Lượt 0 — Xuất ảnh PNG từ 2 file `.drawio` đã vẽ sẵn (5 phút)

Mở lần lượt 2 file trong thư mục `so_do/` bằng **Draw.io** (`File > Export as > PNG...`, chọn **Zoom 200%**, tích *Transparent Background* hoặc nền trắng):
- [ ] Từ `so_do/01_KienTrucTongThe_ETABS.drawio` → xuất **`so_do/01_KienTrucTongThe_ETABS.png`** *(chèn Hình 2.1)*.
- [ ] Từ `so_do/02_SoDoChiTiet_CaNhan.drawio`:
  - [ ] Tab `B_GraphicsPipeline` → **`so_do/02_TabB_GraphicsPipeline.png`** *(chèn Hình 2.7)*.
  - [ ] Tab `D_Chon_BatDiem` → **`so_do/02_TabD_Chon_BatDiem.png`** *(chèn Hình 2.10)*.
  - [ ] Tab `ClassDiagram_EtabsMini` → **`so_do/02_Tab7_ClassDiagram_EtabsMini.png`** *(chèn Hình 3.1)*.
  - *(Các tab A, C, E, F còn lại giữ nguyên trong file `.drawio` nộp kèm, hoặc xuất PNG nếu muốn minh họa thêm).*

---

## Lượt 1 — Chạy app WPF `EtabsMini` & chụp 3 ảnh Chương 3 (10 phút)

Mở `Thinh.sln` bằng Visual Studio → đặt `Thinh` làm Startup Project → bấm **F5** (đồng thời tick thử 15 mục trong `README.md`):
- [ ] **`anh_khao_sat/Hinh_3_2_WPF_TongQuan.png`**: Tab **D Chọn & bắt điểm** (2D | 3D Extrude | Bảng phải, dải thông tin ở đáy), bấm chọn 1 cột để thấy tô sáng màu cam đồng bộ cả 2D và 3D + bảng Thuộc tính hiện `Cột ..., 300x300`.
- [ ] **`anh_khao_sat/Hinh_3_3_WPF_BienDang_CSV.png`**: Mở tab **Biến dạng** → bấm **Nạp CSV…** chọn `Thinh/Etabs/chuyenvi.csv` → chọn khung dọc theo X (trục A/B/C) → kéo thanh trượt **k ≈ 80–120** → tích **Bản đồ màu theo |u|** để thấy khung gốc xám, khung biến dạng dải màu cầu vồng và thang chú giải (`max ≈ 17,25 mm`).
- [ ] **`anh_khao_sat/Hinh_3_4_WPF_SetLimits_DungHinh.png`**: Mở tab **C Camera & giới hạn**, chọn tầng T2 và bấm **Chỉ hiện tầng này** (thanh trạng thái ghi 106 cấu kiện) hoặc kéo khung chọn Window/Crossing ở tab **D** + thử vẽ nhanh tường/lỗ sàn trên 2D ở tab **A Dựng hình** *(có thể ghép 2 ảnh cạnh nhau)*.

---

## Lượt 2 — Mở ETABS với mô hình 3 tầng (`NhaBaTang_Luoi3x4.EDB`): Ch. 1 + Chủ đề A, B, C (25 phút)

Mở `Thinh/Etabs/NhaBaTang_Luoi3x4.EDB` trên ETABS 22.0.0:

### Chương 1
- [ ] **`Hinh_1_1_HelpAbout.png`**: Bấm `Help > About ETABS` → chụp rõ phiên bản + **ghi lại loại giấy phép** (Evaluation / Educational / Commercial) vào mục 1.2 báo cáo.
- [ ] **`Hinh_1_2_MoHinh3D.png`**: Bật góc nhìn 3D, bật **Extrude View** (`Ctrl+W` → tích *Extrude Frames* & *Extrude Shells*), chụp rõ toàn công trình 3 tầng.

### Chủ đề A
- [ ] **`Hinh_2_1_Menu_Tools.png`**: Chụp thanh menu chính khi đang mở menu `Tools`.
- [ ] **`Hinh_2_2_E2K.png`**: Mở `Thinh/Etabs/NhaBaTang_Luoi3x4.e2k` bằng Notepad / VS Code, chụp rõ các khối `$ FRAME SECTIONS`, `$ POINT COORDINATES`, `$ LINE ASSIGNS`.
- [ ] **`Hinh_2_3_DongBo2D3D.png`**: Mở song song cửa sổ **Plan (Story1)** và **3D View (Extrude)** → chọn 1 dầm, đổi tiết diện sang tiết diện lớn hơn (ví dụ tạo tạm hoặc gán tạm) → chụp trước & sau *(nhớ Ctrl+Z hoặc không lưu đè mô hình chuẩn)*.
- [ ] **Ghi số liệu A5 (điền Bảng 2.1 báo cáo):**
  - Dung lượng `NhaBaTang_Luoi3x4.EDB` (hiện đã chạy phân tích): `______ KB`; dung lượng `.e2k`: `______ KB`.
  - Thử copy **duy nhất** tệp `NhaBaTang_Luoi3x4.EDB` sang 1 thư mục trống khác rồi mở bằng ETABS → ghi lại còn xem được chuyển vị/kết quả hay phải Run Analysis lại: `__________________`.

### Chủ đề B
- [ ] **`Hinh_2_5_GraphicsMode.png`**: Vào `Options > Graphics Mode` → chụp hộp thoại (*Standard* / *DirectX*).
- [ ] **Kiểm tra B3:** Mở `View > Set Display Options` (`Ctrl+W`) xem có tùy chọn ánh sáng / đổ bóng / trong suốt (*Transparency*) không → ghi 1 dòng thật vào mục 2.2 báo cáo.
- [ ] **`Hinh_2_6_Extrude_Contour.png`**:
  - Chụp trước/sau bật **Extrude View** (B4).
  - Bấm `Display > Force/Stress Diagrams > Shell Stresses/Forces` (hoặc `Display > Deformed Shape` tải `WX` có bật *Contours*) → **phóng to 1 ô sàn kèm thanh thang màu** (B5), nhận xét màu chuyển mượt (nội suy) hay theo bậc.

### Chủ đề C
- [ ] **Thử tay C1 & C2:**
  - Xoay (`Shift + chuột giữa` hoặc nút *Rotate 3D View*) khi không chọn gì vs khi chọn 1 cột → ghi tâm xoay quan sát được.
  - Lăn chuột zoom khi con trỏ ở góc màn hình → điểm dưới con trỏ có đứng yên không?
  - Xác nhận ETABS 22.0.0 có ViewCube / Navigation Wheel / Walk mode không.
- [ ] **`Hinh_2_8_Camera_SetLimits.png`**:
  - Vào `View > Set 3D View` → ghi giá trị **Aperture** mặc định (`______ °`), chụp cùng góc nhìn ở **Phối cảnh (Aperture > 0)** vs **Song song (Aperture = 0)**.
  - Vào `View > Set Building View Limits` → đặt giới hạn **X từ 0 đến 9 m** (cắt ngang giữa nhịp `6–12 m`) → chụp ảnh xác nhận ETABS **ẩn trọn dầm/sàn vượt quá X = 9 m** chứ không cắt cụt giữa thanh.

---

## Lượt 3 — Vẫn mô hình 3 tầng + AutoCAD: Chủ đề D & F (20 phút)

### Chủ đề D
- [ ] **Thử tay D1 & D2:** Giữ `Ctrl + Click` tại nút giao cột–dầm–sàn để xem hộp thoại danh sách chọn chồng; thử bấm vẽ 1 dầm ghi lại chuỗi click (không cần lưu).
- [ ] **`Hinh_2_9_Chon_BatDiem.png`**:
  - Ở góc nhìn 3D hoặc Plan, quét **cùng 1 vùng khung** theo 2 chiều, ghi số đối tượng hiện ở góc dưới trái thanh trạng thái:
    - Kéo **Trái → Phải (Window)**: `______` đối tượng.
    - Kéo **Phải → Trái (Crossing)**: `______` đối tượng.
  - Mở `Draw > Snap Options` → chụp hộp thoại + chụp ký hiệu bắt điểm tại 1 nút lưới khi rê chuột vẽ dầm.
  - Kiểm tra nhanh `Select > Select > Properties > Frame Sections` và `Select > Select > Coordinate Specification`.

### Chủ đề F (ETABS + AutoCAD)
- [ ] **F2:** Bật nhãn tiết diện (`Ctrl+W` → tích *Sections* ở mục *Frames*), thử đổi tiết diện 1 dầm → xác nhận nhãn tự cập nhật ngay.
- [ ] **F3 & F6:** Chọn Plan **Story2** → vào `File > Export > .DXF/.DWG File` xuất ra tệp tạm `Story2_Export.dxf`.
  - Mở `Story2_Export.dxf` bằng **AutoCAD** → chụp ảnh so sánh với bản vẽ triển khai kết cấu (F6).
  - Quay lại ETABS đổi thử 1 cấu kiện (không lưu `.EDB`) rồi mở lại `Story2_Export.dxf` → xác nhận DXF cũ **không tự cập nhật** (F3).
- [ ] **`Hinh_2_12_Plan_RefPlane_AutoCAD.png`**:
  - Chụp Plan **Story2 (`Z = 7,2 m`)**.
  - Vào `Edit > Edit Stories and Grid Systems > Reference Planes` → tạo tạm 1 Reference Plane tại **`Z = 5,4 m`** (giữa tầng 2) → chuyển Plan tới cao độ đó → chụp ảnh (F4).
  - Chụp thêm 1 ảnh Elevation trục `1` và trục `A` (F5) và ảnh mở DXF trong AutoCAD (F6).

---

## Lượt 4 — Chủ đề E & Đo 40 lượt hiệu năng E3 bằng OBS Studio 60 fps (20 phút)

### Mục E2
- [ ] **`Hinh_2_11_ImportExport.png`**: Chụp menu `File > Export` và `File > Import`.

### Mục E3 — Cách đo chuẩn bằng OBS Studio 60 fps
1. Mở **OBS Studio** → `Settings > Video` → đặt **Common FPS Values = 60**.
2. Ghi lại cấu hình máy của bạn (mở Task Manager → Performance / `dxdiag`):
   - **CPU:** `______________________________`
   - **GPU:** `______________________________`
   - **RAM:** `________ GB` · **Độ phân giải màn hình:** `________ × ________`
3. Mở lần lượt 4 tệp trong `Thinh/Etabs/`:
   - `Nha05Tang_Luoi3x4.EDB` (315 phần tử)
   - `Nha10Tang_Luoi3x4.EDB` (630 phần tử)
   - `Nha20Tang_Luoi3x4.EDB` (1.260 phần tử)
   - `Nha40Tang_Luoi3x4.EDB` (2.520 phần tử)
4. Giữ nguyên **1 cửa sổ 3D phóng to tối đa** và cùng góc nhìn (bấm nút `3-d` mặc định).
5. Bấm **Start Recording** trong OBS → thực hiện **5 lần làm mới view** (bấm biểu tượng *Refresh View* / phím tắt hoặc xoay nhẹ rồi thả chuột) ở **Wireframe**, sau đó bật **Extrude View** và lặp lại **5 lần**.
6. Mở video vừa quay bằng trình phát cho phép tua từng khung hình (VLC: bấm phím `E` để nhảy từng frame; hoặc kéo vào timeline CapCut/Shotcut) → đếm số frame `Δf` từ lúc bắt đầu vẽ lại đến lúc khung hình vẽ xong → tính **`t (ms) = Δf × 16,67`**:

| Mô hình | Số phần tử | Wireframe 5 lần (ms) | TB Wireframe (ms) | Extrude 5 lần (ms) | TB Extrude (ms) |
|---|:-:|---|:-:|---|:-:|
| 5 tầng | 315 | `..., ..., ..., ..., ...` | | `..., ..., ..., ..., ...` | |
| 10 tầng | 630 | `..., ..., ..., ..., ...` | | `..., ..., ..., ..., ...` | |
| 20 tầng | 1.260 | `..., ..., ..., ..., ...` | | `..., ..., ..., ..., ...` | |
| 40 tầng | 2.520 | `..., ..., ..., ..., ...` | | `..., ..., ..., ..., ...` | |

---

## Kịch bản quay Video demo 3–5 phút bằng OBS Studio (làm sau khi xong báo cáo)

Đặt OBS độ phân giải **1920×1080, 30 hoặc 60 fps**, bật mic kiểm tra âm lượng trước khi quay:
1. **`0:00 – 0:20` (Giới thiệu):** *"Xin chào thầy, em là Từ Quang Thịnh, MSSV 0313068, lớp 68TH1. Hôm nay em trình bày BTL Đồ họa máy tính Đề 1: phân tích phần mềm CSI ETABS và chương trình minh họa EtabsMini bằng WPF/C#."*
2. **`0:20 – 1:40` (ETABS 22.0.0 thật — mở sẵn `NhaBaTang_Luoi3x4.EDB`):**
   - Bật/tắt **Extrude View** → xoay 3D.
   - Bật **Deformed Shape / Contour** tải `WX` thấy thang màu.
   - Thử **Set Limits** cắt ngang giữa nhịp X (chỉ rõ ETABS ẩn nguyên đối tượng).
   - Quét khung chọn **Trái→Phải (Window)** vs **Phải→Trái (Crossing)** và chỉ hộp thoại **Snap Options**.
3. **`1:40 – 2:45` (EtabsMini — Minh họa đặc trưng B):**
   - Mở tab **Biến dạng** → bấm **Nạp CSV…** chọn `chuyenvi.csv` (nói rõ khớp 80/80 nút từ ETABS thật).
   - Kéo thanh trượt **k** từ `0 → 120` → bật **Bản đồ màu theo |u|** (chỉ rõ màu xanh ở chân cột ngàm đến đỏ ở đỉnh, không phụ thuộc hệ số `k`).
4. **`2:45 – 3:35` (EtabsMini — Chủ đề A & Dựng hình):**
   - Mở tab **A Dựng hình** → chọn nhiều cột → đổi tiết diện B×H hàng loạt → thấy cả **2D & 3D cùng cập nhật** → bấm `Ctrl+Z` hoàn tác 1 bước.
   - Bấm thử công cụ **Tường trên trục** hoặc **Lỗ chữ nhật trên sàn** ở mặt bằng 2D → thấy 3D cập nhật ngay.
5. **`3:35 – 4:30` (EtabsMini — Chủ đề C & D + Kết):**
   - Mở tab **C Camera & giới hạn**: xoay quanh cột đang chọn (**OrbitAbout**), lăn chuột **Zoom tại con trỏ**, bấm **Zoom Extents**, chuyển **Phối cảnh ↔ Trực giao**, chọn tầng T2 rồi bấm **Chỉ hiện tầng này**.
   - Mở tab **D Chọn & bắt điểm**: kéo khung **Window** (xanh dương) vs **Crossing** (xanh lá nét đứt), rê chuột 2D thấy vòng đỏ bắt điểm nút lưới. Chào kết thúc *(tổng 4 phút – 4 phút 30 giây, chuẩn khung 3–5 phút)*.
