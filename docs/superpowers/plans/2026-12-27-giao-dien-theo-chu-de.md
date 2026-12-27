# Giao diện theo chủ đề – Implementation Plan

> **For agentic workers:** thực hiện trực tiếp trong phiên này (superpowers:executing-plans), theo thứ tự Khuyến → Thịnh → Tuyến.

**Goal:** Sắp lại giao diện 3 solution theo chủ đề từng người, giữ nguyên tính năng.

**Architecture:** Mỗi solution thêm một tệp partial `MainWindow.Workspaces.cs` giữ danh sách tab và hàm `ShowWorkspace(Workspace)`, là nơi duy nhất quyết định vùng nào hiện. `BuildUi` xếp vùng, `Build*Panel` dựng từng thẻ. Màu và kiểu nút nằm trong `Window.Resources` của `MainWindow.xaml`; `App.xaml` (chép từ Lab) giữ nguyên.

**Tech Stack:** .NET 8, WPF, không NuGet.

**Spec:** `docs/superpowers/specs/2026-12-27-giao-dien-theo-chu-de-design.md`

## Global Constraints
- Không sửa `*.Core`, `*.Tests`, `App.xaml`.
- Giữ BOM và xuống dòng CRLF của từng tệp; cập nhật dòng `AI-assisted` ở tệp có sửa.
- Kiểm thử lõi giữ nguyên: Khuyến 232, Thịnh 214, Tuyến 229 đạt, 0 lỗi.

## Review Focus
- Chọn công cụ vẽ từ menu khi đang ở tab khác → về tab A, công cụ đang bật.
- Rời tab A khi đang vẽ dở → hủy hình đang vẽ, về công cụ Chọn.
- Đổi tab mô hình khi đang chọn cấu kiện → vùng chọn và góc nhìn không đổi.
- Từ E sang Biến dạng rồi về B (Tuyến) → đúng cảnh, đúng số cấu kiện, tắt tự xoay.
- Cửa sổ 920×500 → không vùng nào bị che mất nút.

Mỗi dòng được kiểm bằng trình lái giao diện ngoài màn hình (đổi tab, gọi hàm, chụp ảnh).

### Task 1: Khuyến
**Files:** Create `Khuyen/Khuyen/MainWindow.Workspaces.cs`; Modify `MainWindow.xaml`, `.Ui.cs`, `.Panels.cs`, `.Section2D.cs`, `.Deform.cs`, `.Draw.cs`, `.xaml.cs`, `Section2DView.cs`, `README.md`, `AI_LOG.md`.
**Produces:** `enum Workspace { Section, Elevation, Plan, Deform }`, `void ShowWorkspace(Workspace ws)`.
- [x] Thêm tab và bố cục mới, bỏ `_leftTabs`, `_rbModel`, `_rbDeform`.
- [x] Mặt đứng: tên tầng nằm trong lề trái riêng; mặt cắt: nhãn không vượt mép phải.
- [x] Build 0 cảnh báo, chụp 4 tab ở 1280×740 và 920×500, chạy Review Focus.

### Task 2: Thịnh
**Files:** Create `Thinh/Thinh/MainWindow.Workspaces.cs`; Modify `MainWindow.xaml`, `.Ui.cs`, `.Panels.cs`, `.Deform.cs`, `.Draw.cs`, `.View3D.cs`, `.File.cs`, `PlanView.cs`, `README.md`, `06_HuongDan_ChupAnh_DoE3.md`, `AI_LOG.md`.
**Produces:** `enum Workspace { Select, Model, Camera, Deform }`; `PlanView.Snap`, `PlanView.HoverEnded`, `PlanView.Gesture(bool? crossing)`.
- [x] Thêm tab, bố cục và dải thông tin tương tác.
- [x] Build 0 cảnh báo, chụp và kiểm như Task 1; kiểm thêm chữ trên dải khi bắt điểm và khi kéo khung.

### Task 3: Tuyến
**Files:** Create `Tuyen/Tuyen/MainWindow.Workspaces.cs`; Modify `MainWindow.xaml`, `.Ui.cs`, `.Panels.cs`, `.Performance.cs`, `.Deform.cs`, `.Draw.cs`, `.xaml.cs`, `SceneBuilder.cs`, `README.md`, `AI_LOG.md`.
**Produces:** `enum Workspace { Display, Performance, Model, Deform }`.
- [x] Sửa vật liệu phát sáng ở `SceneBuilder.Emissive`.
- [x] Thêm tab, hàng ô số đo, 4 nút chế độ hiển thị, dải đường ống, nền tối.
- [x] Build 0 cảnh báo, chụp và kiểm như Task 1; chụp đủ 4 chế độ hiển thị; chạy benchmark một lượt.

### Task 4: Kiểm tra cuối
- [x] Chạy song song 3 bộ kiểm thử, build Release cả 3 solution, ghép ảnh trước/sau.
