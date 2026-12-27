# HƯỚNG DẪN CHỤP ẢNH THỰC NGHIỆM, ĐO E3 & QUAY VIDEO (PHẦN CÁ NHÂN — ĐỀ 1: ETABS)

**Sinh viên:** `[Điền Họ tên – MSSV – Lớp]`  
**Mục tiêu:** Dùng chung bộ mô hình ETABS trong thư mục `Etabs/` để **tự thao tác, tự đo đạc và tự chụp toàn bộ ảnh trên máy của bạn**, lưu vào thư mục `anh_khao_sat/` đúng tên file gợi ý để chèn vào `KhungBaoCao_ChungNhom_De1.docx`.

*(Lưu ý quy chế: ảnh chụp màn hình, số liệu đo A5/D3/E3, sơ đồ chi tiết A–F, mã nguồn WPF/C#, nội dung Chương 2–4, Nhật ký AI và video 3–5 phút phải do chính bạn tự thực hiện; không chép của thành viên khác. Không nén file hướng dẫn này vào file `.zip` nộp LMS.)*

---

## Lượt 0 — Xuất ảnh PNG sơ đồ kiến trúc (5 phút)
- [ ] Mở `so_do/01_KienTrucTongThe_ETABS.drawio` (sơ đồ chung nhóm) bằng **Draw.io** → `File > Export as > PNG...` (Zoom 200%) → lưu `so_do/01_KienTrucTongThe_ETABS.png` *(chèn Hình 2.1)*.
- [ ] Tự vẽ bộ **sơ đồ chi tiết cá nhân** (`.drawio`: đường ống đồ họa B, chuỗi sự kiện chọn/bắt điểm D, sơ đồ lớp chương trình WPF của riêng bạn…) và xuất PNG tương ứng.

---

## Lượt 1 — Chạy chương trình WPF cá nhân & chụp ảnh Chương 3 (10 phút)
*(Tự xây dựng trên nền bộ mẫu gốc Lab 12–14 `Buoi12_14_MiniProject3D` của ThS. Nguyễn Văn Hải: Minh họa đặc trưng B + ít nhất 3 chủ đề tự chọn.)*
- [ ] **`anh_khao_sat/Hinh_3_2_WPF_TongQuan.png`**: Giao diện chính chương trình WPF của bạn (mô hình 3 tầng 3×4 nhịp).
- [ ] **`anh_khao_sat/Hinh_3_3_WPF_BienDang.png`**: Minh họa đặc trưng (B) — biến dạng khung phẳng theo Slider `k` + bản đồ màu chuyển vị (nên nạp thử `Etabs/chuyenvi.csv` thật).
- [ ] **`anh_khao_sat/Hinh_3_4_WPF_ChuDeTuChon.png`**: Minh chứng 3 chủ đề tự chọn mà chương trình của bạn đã cài đặt.

---

## Lượt 2 — Mở `Etabs/NhaBaTang_Luoi3x4.EDB` trên ETABS: Chương 1 + Chủ đề A, B, C (25 phút)

### Chương 1 (phần chung nhóm)
- [ ] **`Hinh_1_1_HelpAbout.png`**: `Help > About ETABS` → chụp phiên bản & ghi đúng loại giấy phép.
- [ ] **`Hinh_1_2_MoHinh3D.png`**: Góc nhìn 3D tổng thể mô hình 3 tầng (Extrude View).

### Chủ đề A
- [ ] **`Hinh_2_1_Menu_Tools.png`**: Menu chính và menu `Tools` (kèm tra cứu tài liệu chính thức CSI OAPI).
- [ ] **`Hinh_2_2_E2K.png`**: Mở `Etabs/NhaBaTang_Luoi3x4.e2k`, chụp các khối `$ FRAME SECTIONS`, `$ POINT COORDINATES`, `$ LINE ASSIGNS`, `$ AREA ASSIGNS`.
- [ ] **`Hinh_2_3_DongBo2D3D.png`**: Mở song song Plan & 3D, đổi tiết diện 1 dầm, chụp trước & sau *(không lưu đè mô hình gốc)*.
- [ ] **Đo & ghi mục A5:** dung lượng `.EDB` và `.e2k` trước/sau khi chạy phân tích; copy riêng `.EDB` sang thư mục trống mở kiểm tra còn kết quả hay không.

### Chủ đề B
- [ ] **`Hinh_2_5_GraphicsMode.png`**: Chụp `Options > Graphics Mode` (*Standard* vs *DirectX*).
- [ ] **Kiểm tra B3:** Kiểm tra tùy chọn ánh sáng, đổ bóng, trong suốt trong *Set Display Options* (không có thì ghi rõ).
- [ ] **`Hinh_2_6_Extrude_Contour.png`**: Chụp trước/sau bật **Extrude View** (B4) và chụp phóng to **Contour ứng suất/chuyển vị sàn** kèm thang màu (B5).

### Chủ đề C
- [ ] **Thử tay C1 & C2:** Orbit khi không chọn vs chọn 1 cột; Zoom tại góc màn hình; kiểm tra ViewCube / Navigation Wheel / Walk mode.
- [ ] **`Hinh_2_8_Camera_SetLimits.png`**: Chụp cùng góc nhìn ở Phối cảnh vs Song song + ghi *Aperture* (C3); đặt `View > Set Building View Limits` X từ `0` đến `9 m` cắt giữa nhịp để xác nhận lọc đối tượng hay cắt hình (C7).

---

## Lượt 3 — Mô hình 3 tầng + AutoCAD: Chủ đề D & F (20 phút)

### Chủ đề D
- [ ] **D1–D2:** Thử `Ctrl + Click` chỗ đối tượng chồng nhau; vẽ 1 dầm ghi chuỗi sự kiện & nhập tọa độ.
- [ ] **`Hinh_2_9_Chon_BatDiem.png`**: Quét cùng 1 vùng Trái→Phải (Window) vs Phải→Trái (Crossing) và ghi số đối tượng góc dưới trái (D3); kiểm tra chọn theo mặt phẳng & theo tiết diện (D4); chụp ký hiệu bắt điểm & hộp thoại `Draw > Snap Options` (D5).

### Chủ đề F
- [ ] **F2–F3:** Bật nhãn tiết diện rồi đổi tiết diện 1 thanh xem có tự cập nhật không; xuất DXF, sửa mô hình trong ETABS rồi mở lại DXF cũ chứng minh DXF không tự cập nhật.
- [ ] **`Hinh_2_12_Plan_RefPlane_AutoCAD.png`**: Chụp Plan **Story2 (`Z = 7,2 m`)**, tạo tạm *Reference Plane* giữa tầng (`Z = 5,4 m`) chụp Plan tại đó (F4); chụp Elevation theo 2 trục vuông góc (F5); xuất `.DXF/.DWG` mở bằng **AutoCAD** so sánh với bản vẽ triển khai kết cấu (F6).

---

## Lượt 4 — Chủ đề E & Đo 40 lượt hiệu năng E3 bằng phần mềm quay 60 fps (20 phút)
- [ ] **`Hinh_2_11_ImportExport.png`**: Chụp menu `File > Export` và `File > Import`.
- [ ] **Đo E3 trên máy của bạn** (giữ nguyên cửa sổ & góc nhìn 3D, quay cố định 60 fps → `t (ms) = số_frame × 16,67`; ghi rõ CPU / GPU / RAM / độ phân giải):

| Mô hình (trong `Etabs/`) | Số phần tử | Wireframe TB 5 lần (ms) | Extrude TB 5 lần (ms) |
|---|:-:|:-:|:-:|
| `Nha05Tang_Luoi3x4.EDB` (5 tầng) | 315 | | |
| `Nha10Tang_Luoi3x4.EDB` (10 tầng) | 630 | | |
| `Nha20Tang_Luoi3x4.EDB` (20 tầng) | 1.260 | | |
| `Nha40Tang_Luoi3x4.EDB` (40 tầng) | 2.520 | | |

---

## Khung kịch bản Video demo cá nhân 3–5 phút
1. `0:00–0:20`: Giới thiệu Họ tên, MSSV, Lớp và Đề 1 – ETABS.
2. `0:20–1:40`: Thao tác trên ETABS thật (Extrude View, biến dạng/contour, Set Limits, Window/Crossing, Snap Options).
3. `1:40–4:30`: Chạy **chương trình WPF cá nhân** của bạn (Minh họa đặc trưng biến dạng Slider `k` + bản đồ màu + 3 chủ đề bạn tự chọn).
