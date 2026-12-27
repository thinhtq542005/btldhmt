# KẾ HOẠCH LẬP TRÌNH CHI TIẾT — SOLUTION WPF/C# `Khuyen`
## BTL Đồ họa máy tính (HUCE) — Đề 1: CSI ETABS — Trọng tâm: Minh họa đặc trưng B + Chủ đề A, C, F

**Sinh viên thực hiện:** Lê Văn Khuyến · **MSSV:** `0306368` · **Lớp:** `68TH1`  
**Giảng viên hướng dẫn:** ThS. Nguyễn Văn Hải (`hainv1@huce.edu.vn`) — NCM Tin học Xây dựng  
**Phạm vi kỹ thuật:** Minh họa đặc trưng Đề 1 (**Chủ đề B**: Biến dạng khung phẳng + bản đồ màu) + 3 chủ đề cá nhân (**A**: Kiến trúc & mô hình dữ liệu, **C**: Điều hướng & Camera + Set Limits, **F**: Sinh bản vẽ 2D tại cao độ mặt phẳng cắt bất kỳ + giao tuyến tam giác + Hatch + nét thấy mảnh + đối chiếu Story Plan / Elevation + xuất DXF).  
**Nguyên tắc thiết kế & phân bổ nội dung:**
- **Đồng bộ trọn vẹn Chủ đề A (Mức 2)** giữa cả 3 bài (`Thinh`, `Khuyen`, `Tuyen`): giữ đầy đủ nền Lab 12–14 (`MiniProject3D.Core`) cùng toàn bộ mô-đun Chủ đề A (Cột/Dầm/Sàn/Tường 4 nút, Sàn có lỗ mở `PolygonRegion`, Đổi tiết diện & chiều dày hàng loạt + Undo/Redo, Bộ công cụ dựng hình `DrawController`/`ElementBuilder`/`EditTools`, Sửa lưới trục & tầng `StructureEditor`, Lưu/Mở định dạng `.etabsmini` `ModelFile`), chuẩn hóa sang namespace riêng **`Khuyen.Core`** / **`Khuyen`** và cập nhật đầy đủ header cá nhân.
- **Tập trung phát triển chuyên sâu riêng cho Khuyến** ở **Chủ đề C** (Camera/Ma trận LookAt/FOV Aperture/Pivot/Set Limits) và **Chủ đề F** (Cắt giao tuyến `Plane–Triangle` tại cao độ bất kỳ `z_cut` cho cả Cột/Dầm/Tường/Sàn có lỗ mở + ghép vòng kín + tô `Hatch 45°` + phân biệt nét cắt đậm/nét thấy mảnh + mặt phẳng cắt 3D + đối chiếu `Story Plan` & `Elevation` + xuất `.DXF` R12 mở trong AutoCAD), kèm Minh họa đặc trưng Đề 1 (Biến dạng khung phẳng + bản đồ màu + nạp `Etabs/chuyenvi.csv`).
- **Thuần .NET 8 + WPF, 0 gói NuGet** → biên dịch và chạy 100% offline. Có cả **`Khuyen.sln`** (cổ điển, mở mọi bản Visual Studio) và **`Khuyen.slnx`**.

---

## 1. Kiến trúc Solution & Cấu trúc thư mục

```text
Khuyen/
├── Khuyen.sln                             # Solution cổ điển (VS 2022/2026 mở được hết)
├── Khuyen.slnx                            # Solution XML mới (đồng bộ đủ 3 project)
├── README.md                              # Hướng dẫn chạy, thao tác, tự kiểm tra & giới hạn
├── AI_LOG.md                              # Nhật ký AI cá nhân (phụ lục báo cáo)
│
├── Khuyen.Core/                           # [Class Library - net8.0, KHÔNG phụ thuộc WPF]
│   ├── Khuyen.Core.csproj                 # RootNamespace = Khuyen.Core, Nullable = disable
│   ├── Geometry/                          # Chủ đề A (đồng bộ Mức 2): Vec3, MeshData, MeshExtensions, EarClipper, Extruder, PolygonRegion (sàn có lỗ)
│   ├── Model/                             # Chủ đề A (đồng bộ Mức 2): Sections, Elements, Wall, StructuralModel, ModelFactory, ElementInfo, StructureEditor
│   ├── Commands/                          # Chủ đề A (đồng bộ Mức 2): Commands (UndoStack), BatchCommand, EditCommands
│   ├── Drawing/                           # Chủ đề A (đồng bộ Mức 2): DrawController, ElementBuilder, EditTools
│   ├── IO/                                # Chủ đề A (đồng bộ Mức 2): ModelFile (.etabsmini JSON)
│   ├── Analysis/                          # Minh họa đặc trưng Đề 1: DisplacementField (+CSV), FramePlane, ColorMap
│   ├── Display/                           # Chủ đề C: ViewLimits (Set Building View Limits + preset cắt giữa nhịp C7)
│   ├── Interaction/                       # Chủ đề C & nền 2D/3D: OrbitCamera, Picking, CameraTools, CameraMatrixInfo, PlanMapper, PlanQuery, PlanSnap, SelectionBox
│   └── Section2D/                         # CHỦ ĐỀ F CHUYÊN SÂU — Sinh bản vẽ 2D tại cao độ cắt z_cut bất kỳ
│       ├── SectionSliceTypes.cs           # Segment2D, PolygonLoop2D, HatchLine2D, ProjectedItem2D, SectionDrawing2D
│       ├── MeshPlaneSlicer.cs             # Giao tuyến mặt phẳng z = z_cut với lưới tam giác (Cột/Dầm/Tường/Sàn có lỗ)
│       ├── ContourLoopBuilder.cs          # Ghép đoạn giao tuyến rời thành đa giác kín (Polygon Loops)
│       ├── HatchGenerator.cs              # Tô ký hiệu vật liệu (scanline 45° bê tông / 45°+135° thép)
│       ├── SectionPlanBuilder.cs          # Tổng hợp nét cắt đậm + hatch + nét thấy mảnh phía dưới + nhãn tự cập nhật
│       ├── ElevationBuilder.cs            # Mặt đứng chiếu song song theo trục lưới 1–4 / A–E
│       └── DxfExporter.cs                 # Xuất bản vẽ 2D sang tệp .DXF R12 (AC1009) nhiều Layer (mở bằng AutoCAD)
│
├── Khuyen/                                # [WPF App - net8.0-windows, UseWPF = true]
│   ├── Khuyen.csproj                      # Reference tới ..\Khuyen.Core\Khuyen.Core.csproj
│   ├── App.xaml & App.xaml.cs
│   ├── MainWindow.xaml & MainWindow.xaml.cs
│   ├── MainWindow.Ui.cs / Panels.cs / Actions.cs / Draw.cs / File.cs / View3D.cs / Deform.cs / Section2D.cs
│   ├── Dialogs.cs                         # Hộp thoại Mô hình mới & Sửa lưới/tầng (Chủ đề A)
│   ├── PlanView.cs                        # Mặt bằng tầng & Dựng hình 2D (Chủ đề A / Story Plan ETABS)
│   ├── Section2DView.cs                   # Canvas vẽ Mặt cắt cao độ z_cut (nét cắt đậm + hatch + nét thấy) & Mặt đứng Elevation (Chủ đề F)
│   ├── SceneBuilder.cs                    # Cảnh 3D + mặt phẳng cắt z_cut bán trong suốt + dấu tâm Pivot (Chủ đề C & F)
│   └── DeformScene.cs                     # Khung phẳng biến dạng & bản đồ màu (Minh họa đặc trưng B)
│
└── Khuyen.Tests/                          # [Console App - net8.0, KHÔNG NuGet]
    ├── Khuyen.Tests.csproj                # Reference tới ..\Khuyen.Core\Khuyen.Core.csproj
    ├── Program.cs                         # Runner (36 test Lab + toàn bộ test Chủ đề A, C, F, DT)
    ├── BtlTestsModel.cs                   # Kiểm thử Chủ đề A (nhà 3×4×3, đổi tiết diện, biến dạng CSV, Set Limits)
    ├── BtlTestsInteraction.cs             # Kiểm thử Camera, Picking, PlanMapper, SelectionBox
    ├── BtlTestsDrawing.cs                 # Kiểm thử Chủ đề A mở rộng (Tường, Sàn có lỗ, DrawController, StructureEditor, ModelFile)
    └── TopicCFTests.cs                    # Kiểm thử chuyên sâu Chủ đề C (CameraMatrixInfo, Pivot, FOV, C7) & Chủ đề F (cắt tam giác, vòng kín, hatch, elevation, DXF)
```

---

## 2. Quy chuẩn Header & Quy trình lọc sạch 10 tệp nền Lab 12–14

### 2.1. Quy chuẩn Header bắt buộc ở đầu mọi tệp `.cs` và `.xaml` (Mục 6 & 7 Đề bài)
```csharp
// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: CSI ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – MSSV: 0306368 – Lớp: 68TH1
// AI-assisted: <Công cụ>, <Ngày>, <Phần AI hỗ trợ>, <Phần sinh viên kiểm chứng/chỉnh sửa>
```
*(Với 10 tệp trong `LabBase/`, ghi thêm dòng `// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (MiniProject3D.Core); đã chỉnh: đổi namespace sang Khuyen.Core`.)*

### 2.2. Danh sách thao tác lọc sạch 10 tệp nền Lab 12–14 từ `Thinh.Core`
- **7 tệp giữ nguyên logic (chỉ đổi namespace `EtabsMini.Core` → `Khuyen.Core` và cập nhật header):**
  `Vec3.cs`, `MeshData.cs`, `EarClipper.cs`, `Extruder.cs`, `Sections.cs`, `OrbitCamera.cs`, `Picking.cs`.
- **3 tệp cần lược bỏ phần mở rộng riêng của Thịnh để về đúng nền Lab 12–14 sạch:**
  1. `Elements.cs`: bỏ thuộc tính `Openings` trên `Slab`, bỏ `SetNode`; đổi `Slab.BuildMesh()` gọi trực tiếp **`Extruder.ExtrudeSlab(Boundary, Elevation, Thickness)`** (đã có sẵn trong `Extruder.cs`).
  2. `StructuralModel.cs`: giữ `Grid`, `Stories`, `Nodes`, `Elements`, `ElementAdded`, `ElementRemoved`, `ElementChanged`, `NodeAt`, `Add`, `Remove`, `NotifyChanged`, `TotalVolume`, `BuildFrameFromGrid`, `Bounds()`; bỏ `PeekNode`, `AddNode`, `CaptureState`, `RestoreState`, `ModelState`, `StructureChanged` (chỉ dùng cho phần vẽ tường/lưu file của Thịnh).
  3. `Commands.cs`: giữ nguyên `IUndoableCommand`, `AddElementCommand`, `RemoveElementCommand`, `ChangeSectionCommand`, `UndoStack` (bỏ `Last` không cần thiết).

---

## 3. Đặc tả kỹ thuật chi tiết từng chủ đề

### 3.1. Chủ đề A — Kiến trúc phần mềm và mô hình dữ liệu (`TopicA_Model/`)
1. **`BuildingPreset.CreateStandard3x4x3()`**:
   - Lưới trục khớp 100% mô hình ETABS chung nhóm (`Etabs/NhaBaTang_Luoi3x4.EDB`):
     - `X = { 0, 6, 12, 18 }` (trục `1–4`), `Y = { 0, 5, 10, 15, 20 }` (trục `A–E`).
     - `Stories = { ("Story1", 3.6), ("Story2", 7.2), ("Story3", 10.8) }`.
   - Cấu kiện:
     - **60 cột** `C300×300` (`0.30 × 0.30 m`, V = `19.44 m³`).
     - **93 dầm** `B220×450` (`0.22 × 0.45 m`, V = `50.49 m³`).
     - **36 ô sàn** `S120` (ô `6 × 5 m`, dày `0.12 m`, V = `129.60 m³`).
     - Tổng cộng: **80 nút**, **189 cấu kiện**, tổng thể tích **`199.53 m³`**.
2. **`ModelCommands.cs` (Command Pattern + Undo/Redo)**:
   - `GroupSectionCommand`: đổi tiết diện (`RectSection` hoặc `ISectionProfile` chữ I) cho 1 hoặc nhiều cột/dầm (ví dụ: đang chọn, hoặc "Tất cả cột tầng 1", "Tất cả dầm tầng 2") trong **1 bước Undo duy nhất**.
   - `ChangeSlabThicknessCommand`: đổi chiều dày sàn (ví dụ `120 mm → 200 mm`) có hỗ trợ Undo/Redo — đặc biệt trực quan khi kết hợp Chủ đề F (mặt cắt đi qua sàn thấy độ dày/vùng cắt thay đổi ngay!).
3. **Đồng bộ 1 nguồn dữ liệu → 2 khung nhìn (Single Source of Truth)**:
   - Mọi thay đổi tham số đi qua `UndoStack.Do(...)` → gọi `model.NotifyChanged(e)` → `MainWindow` tự động:
     1. Cập nhật lại lưới tam giác 3D (`Viewport3DBuilder`),
     2. Chạy lại bộ cắt mặt phẳng 2D (`PlanProjectionBuilder` / `StoryAndElevationBuilder`) và vẽ lại `Drawing2DCanvas`,
     3. Cập nhật bảng thuộc tính & thống kê (`ModelStats`).

---

### 3.2. Minh họa đặc trưng Đề 1 (Chủ đề B bắt buộc — `TopicB_Deformation/`)
1. **`NodalDisplacementSet.cs`**:
   - **`CreateSimulated(StructuralModel model)`**: sinh trường chuyển vị mô phỏng theo phương ngang X dạng uốn + cắt (`Ux(z) = u_max · (z/H)^1.35 · (1 + 0.08·sin(π·y/L_y))`, `Uz` nhỏ ngược dấu 2 biên cột), đảm bảo chân cột `z = 0` có `u = (0, 0, 0)` và ghi nhãn `IsSynthetic = true`.
   - **`LoadCsv(string path, StructuralModel model)`**: đọc tệp `Etabs/chuyenvi.csv` (`X,Y,Z,Ux (mm),Uy (mm),Uz (mm)`), tự nhận diện phân cách `,` `;` `\t`, tự nhận đơn vị `(mm)` để đổi sang mét khi cộng tọa độ, khớp nút theo sai số `1 mm`, ném lỗi rõ số dòng nếu tệp sai định dạng. Khi nạp `Etabs/chuyenvi.csv` thật phải đạt **khớp 80/80 nút, `Unmatched = 0`, `MaxMagnitudeMm ≈ 17.246 mm`**.
   - **`SaveCsv(string path, StructuralModel model)`**: xuất lại CSV chuẩn để test vòng khép kín.
2. **`PlanarFrameExtractor.cs`**:
   - Lấy danh sách cột và dầm thuộc mặt phẳng trục X (`x = Grid.X[idx]`, ví dụ trục `1–4` có 15 cột + 12 dầm) hoặc trục Y (`y = Grid.Y[idx]`, ví dụ trục `A–E` có 12 cột + 9 dầm).
   - Công thức vị trí biến dạng: `P_def = P₀ + k · u_plane`, với `k ∈ [0, 200]` điều chỉnh bằng Slider.
   - Cho phép chọn giữa hiển thị chuyển vị thật 3D hoặc chiếu vào mặt phẳng khung.
3. **`DisplacementColorScale.cs`**:
   - Chuẩn hóa **theo độ lớn thật `|u|`** (không phụ thuộc hệ số phóng đại `k`):
     `t = Clamp(|u| / |u|_max, 0, 1)`.
   - Dải màu 4 mốc mượt: `t = 0.00` Xanh dương `(0, 70, 220)` → `t = 0.33` Xanh lục `(0, 190, 90)` → `t = 0.67` Vàng `(245, 210, 20)` → `t = 1.00` Đỏ `(220, 30, 30)`.
   - Trong `Deformation3DBuilder.cs`, mỗi thanh biến dạng được gán `TextureCoordinates` bằng `(t_I, 0.5)` ở đầu `I` và `(t_J, 0.5)` ở đầu `J` ánh xạ lên `LinearGradientBrush` 1D → GPU nội suy màu mượt dọc theo chiều dài thanh! Khung chưa biến dạng vẽ nét xám mảnh phía sau để đối chiếu.

---

### 3.3. Chủ đề C — Điều hướng, Camera & Set Limits (`TopicC_Camera/`)
1. **`CameraRig.cs`** (bọc quanh `OrbitCamera` từ Lab 12–14):
   - **Orbit quanh điểm được chọn (`OrbitAboutSelection`)**:
     - Khi người dùng bấm chọn 1 cấu kiện (ví dụ cột C12), lấy tâm hộp bao `C = (Min + Max) / 2` làm tâm xoay mới.
     - Hàm **`RebasePivot(Vec3 newPivot)`**: chuyển `Target` về `newPivot` nhưng tính lại `(R, Theta, Phi)` từ vector `Eye - newPivot` để góc nhìn hiện tại **không bị nhảy giật** khi bắt đầu xoay!
     - Hiển thị một dấu chữ thập / khối cầu nhỏ màu vàng tại tâm xoay `Pivot` để dễ quan sát khi demo và vấn đáp.
   - **Zoom tại vị trí con trỏ chuột (`ZoomAtCursor(mx, my, w, h, wheelDelta, hitPointOptional)`)**:
     - Xác định điểm neo `P`: nếu tia qua `(mx, my)` cắt cấu kiện → lấy giao điểm trên cấu kiện; nếu không → cắt mặt phẳng ngang `z = Target.Z` (hoặc mặt phẳng đi qua `Target` vuông góc tia nhìn nếu đang nhìn Elevation).
     - Gọi `Camera.ZoomAt(P, factor)` (`factor = 0.85` khi lăn lên, `1/0.85` khi lăn xuống): điểm `P` sau zoom chiếu lại đúng pixel `(mx, my)`.
   - **Zoom Extents (`ZoomToBounds`)**: tính theo toàn bộ mô hình đang hiện (sau khi áp dụng `ViewVolumeLimits`) với công thức `R = r_b / sin(min(FOV_H, FOV_V) / 2)`.
   - **Chuyển Phối cảnh ↔ Trực giao (`ToggleProjection`)**:
     - Phối cảnh → Trực giao: `OrthoWidth = 2 · R · tan(FOV_H / 2)`.
     - Trực giao → Phối cảnh: `R = OrthoWidth / (2 · tan(FOV_H / 2))`.
     - Đảm bảo đối tượng ở khoảng cách `Target` giữ nguyên kích thước màn hình.
   - **Preset góc nhìn**: `3D`, `Plan (Top)`, `Elevation X (Nhìn +Y)`, `Elevation Y (Nhìn -X)` và thanh chỉnh `FOV (Aperture)` từ `20°..90°` (liên hệ trực tiếp thông số *Aperture* của ETABS ở mục C3!).
2. **`CameraMatrixInfo.cs`**:
   - Xuất trực tiếp hệ trục `(F, S, U)`, tọa độ `Eye`, `Target`, `FOV / OrthoWidth`, tỷ lệ `m/px` và công thức ma trận `LookAt` 4×4 để hiển thị trên panel kiểm tra (giúp trả lời trực tiếp câu hỏi liên hệ ma trận quan sát / ma trận chiếu khi vấn đáp).
3. **`ViewVolumeLimits.cs` (Set Building View Limits)**:
   - Hộp lọc `[XMin..XMax] × [YMin..YMax] × [ZMin..ZMax]`.
   - Luật lọc giống ETABS (C7): cấu kiện chỉ hiển thị khi **toàn bộ hộp bao** (hoặc mọi điểm định vị của cấu kiện) nằm trong hộp giới hạn (sai số `1e-3 m`) — **lọc cả đối tượng, không cắt cụt hình học**.
   - Preset nhanh: `Toàn nhà`, `Chỉ Story1`, `Chỉ Story2`, `Chỉ Story3`, `Thí nghiệm C7: X ∈ [0..9 m]` (cắt giữa nhịp 2 để đối chiếu trực tiếp với ETABS thật!).

---

### 3.4. Chủ đề F — Sinh bản vẽ 2D từ mô hình 3D (`TopicF_Drawing2D/`) — TRỌNG TÂM CHÍNH

Đây là phần làm nổi bật bài của Khuyến so với các bài khác, cài đặt trọn vẹn thuật toán cắt hình học theo đúng yêu cầu Mục 2 Đề bài:

1. **Bước 1 — Giao tuyến Mặt phẳng ngang `z = z_cut` với Lưới tam giác (`MeshPlaneSlicer.cs`)**:
   - Đầu vào: `MeshData` của 1 `StructuralElement` và cao độ cắt `double zCut`.
   - Kiểm tra nhanh bằng AABB: nếu `zCut <= minZ || zCut >= maxZ` → cấu kiện không bị cắt (bỏ qua cắt, chuyển sang phân loại nét thấy/ẩn).
   - **Xử lý suy biến đỉnh trùng mặt phẳng cắt**: dịch vi phân có dấu `zEff = zCut + 1e-6` nếu có đỉnh nào của lưới có `|v.Z - zCut| < 1e-7` (đảm bảo mọi đỉnh đều phân rõ phía trên `> 0` hoặc phía dưới `< 0`, tránh tạo đoạn trùng lặp hoặc khe hở).
   - Với mỗi tam giác `(A, B, C)`:
     - Tính `da = A.Z - zEff`, `db = B.Z - zEff`, `dc = C.Z - zEff`.
     - Nếu 3 giá trị cùng dấu → không cắt.
     - Nếu khác dấu → có đúng 1 đỉnh một phía và 2 đỉnh phía kia → tính 2 giao điểm trên 2 cạnh cắt mặt phẳng:
       $$P = V_1 + \frac{z_{\text{eff}} - V_{1z}}{V_{2z} - V_{1z}}(V_2 - V_1)$$
     - Lưu đoạn thẳng 2D `(new P2(P1.X, P1.Y), new P2(P2.X, P2.Y))` (loại bỏ đoạn độ dài `< 1e-6 m`).

2. **Bước 2 — Ghép đoạn giao tuyến thành đa giác kín (`ContourLoopBuilder.cs`)**:
   - Đánh chỉ số các điểm đầu/cuối bằng bảng băm tọa độ lượng tử hóa (`gridKey` bước `1e-4 m`) để ghép nhanh các đoạn có đầu mút chung thành chuỗi vòng khép kín `PolygonLoop2D`.
   - Loại bỏ điểm thẳng hàng dư thừa (collinear simplification với `|cross| < 1e-7`) để đa giác cắt gọn sạch (cột chữ nhật đúng 4 đỉnh, dầm chữ I đúng 12 đỉnh).
   - Chuẩn hóa hướng vòng (CCW) để tính đúng diện tích mặt cắt và chạy thuật toán tô hatch ổn định.

3. **Bước 3 — Thuật toán tô ký hiệu vật liệu (`HatchGenerator.cs`)**:
   - Phép xoay hệ tọa độ góc `-θ` (mặc định `θ = 45°` cho bê tông cốt thép; tùy chọn lưới chéo `45° + 135°` cho thép chữ I):
     $$u = x\cos\theta + y\sin\theta, \qquad v = -x\sin\theta + y\cos\theta$$
   - Quét các đường song song `v = v_k` với bước `spacing` (ví dụ `0.08 m` cho cột/dầm, `0.25 m` cho sàn).
   - Với mỗi đường `v = v_k`, tìm tất cả giao điểm `u_i` với các cạnh của đa giác (quy tắc nửa mở `min(v1, v2) <= v_k < max(v1, v2)` để không bị đếm đúp tại đỉnh).
   - Sắp xếp `u_0 <= u_1 <= u_2 <= ...`, nối từng cặp `(u_{2m}, u_{2m+1})`, xoay ngược góc `+θ` về `(x, y)` → danh sách `HatchLine2D`.

4. **Bước 4 — Phân loại Nét cắt đậm / Nét thấy mảnh & Khử nét bị che (`PlanProjectionBuilder.cs`)**:
   - Input: `StructuralModel`, `zCut`, `viewDepth` (mặc định `3.8 m` — nhìn xuống 1 tầng dưới mặt cắt), `ViewVolumeLimits`.
   - Phân loại từng cấu kiện:
     - **Bị cắt (`Cut`)**: `bounds.Min.Z < zCut && bounds.Max.Z > zCut` → sinh `PolygonLoop2D` (vẽ **nét cắt đậm**, độ dày `2.4 px`, màu đen/xanh đậm) + `HatchLine2D` (nét `0.9 px`, góc 45°).
     - **Nét thấy phía dưới (`VisibleBelow`)**: `bounds.Max.Z <= zCut && bounds.Max.Z >= zCut - viewDepth` → chiếu song song hình chiếu mặt bằng `(x, y)` của cấu kiện (dầm/sàn/cột dưới) xuống 2D, vẽ **nét thấy mảnh** (`1.0 px`, màu xám đậm `#556070`). Khi vẽ trên Canvas, vẽ lớp nền `VisibleBelow` trước (sắp xếp theo `Max.Z` tăng dần — thuật toán họa sĩ), rồi mới vẽ tô nền trắng mờ + `Hatch` + `Cut` lên trên để nét cắt luôn che sạch nét thấy phía dưới!
     - **Phía trên mặt cắt (`Above`)**: `bounds.Min.Z >= zCut` → ẩn hoàn toàn trên bản vẽ 2D (tùy chọn vẽ nét đứt mảnh "Overhead Beam" nếu người dùng bật để so sánh!).
   - Ghi **nhãn cấu kiện & kích thước tiết diện** (ví dụ `C1 (300×300)`, `D5 (220×450)`) tự động lấy từ thuộc tính đối tượng → khi đổi tiết diện ở Chủ đề A, cả kích thước nét cắt, vùng hatch và chữ ghi chú đều tự cập nhật tức thì!

5. **Bước 5 — Đối chiếu Story Plan (ETABS) & Mặt đứng Elevation (`StoryAndElevationBuilder.cs`)**:
   - **Tab 1 — Mặt cắt cao độ bất kỳ `z_cut` (Geometric Cut Plane)**: có thanh trượt `z_cut` từ `0.10 m` đến `10.75 m` kèm nút nhảy nhanh:
     - `z = 1.80 m` (giữa tầng 1: cắt 20 cột),
     - `z = 5.40 m` (giữa tầng 2: cắt 20 cột + nét thấy dầm/sàn tầng 1),
     - `z = 6.95 m` (cắt bụng dầm T2 + cột T2),
     - `z = 7.14 m` (cắt qua sàn T2 + dầm T2 + cột T2).
     - Đồng thời trên khung nhìn 3D hiển thị một **mặt phẳng cắt bán trong suốt màu xanh ngọc** tại đúng cao độ `z = z_cut` di chuyển theo thanh trượt (có nút bật/tắt cắt ẩn phần phía trên trong 3D để quan sát trực quan!).
   - **Tab 2 — Mặt bằng tầng kiểu ETABS (Story Plan)**: lọc cấu kiện thuộc tầng được chọn (`Story1/2/3`) để sinh viên chứng minh trực tiếp sự khác biệt giữa *cơ chế Story Plan của ETABS* và *cơ chế Cut Plane hình học* (trả lời câu hỏi F4 Đề 1!).
   - **Tab 3 — Mặt đứng theo trục (Elevation View)**: chọn trục `1–4` hoặc `A–E`, chiếu song song lên `(X, Z)` hoặc `(Y, Z)`, vẽ đủ cột, dầm, cạnh sàn, đường cao độ tầng (`+3.60`, `+7.20`, `+10.80`), nhãn trục và nhãn tiết diện.

6. **Bước 6 — Xuất tệp `.DXF` chuẩn R12 (`DxfExporter.cs`)**:
   - Không cần thư viện ngoài: ghi văn bản ASCII chuẩn AutoCAD DXF R12 (`AC1009`) gồm `SECTION HEADER`, `SECTION TABLES` (định nghĩa 5 `LAYER` kèm mã màu AutoCAD ACI: `GRID` màu 8, `VISIBLE_LINES` màu 9, `HATCH` màu 252, `CUT_LINES` màu 7/1 đậm, `LABELS` màu 3), `SECTION ENTITIES` (`LINE`, `LWPOLYLINE`/`POLYLINE` kín, `TEXT`) và `EOF`.
   - Cho phép bấm nút **"Xuất DXF…"** → mở thẳng bằng **AutoCAD** trên máy để kiểm chứng và đưa ảnh vào Chương 3 báo cáo!

---

## 4. Thiết kế Giao diện WPF (`Khuyen`) — Bố cục riêng biệt

```text
┌────────────────────────────────────────────────────────────────────────────────────────┐
│ Thanh công cụ trên: [Chế độ: Mô hình 3D | Biến dạng khung phẳng]  [Undo] [Redo]       │
│ Camera: [3D] [Plan] [Elev X] [Elev Y] [Zoom Extents] [Phối cảnh/Trực giao] [FOV 60°]  │
├───────────────────────────────────┬────────────────────────────────┬───────────────────┤
│                                   │ Tab: [Mặt cắt Z] [Story] [Elev]│ Panel bên phải:   │
│        KHUNG NHÌN 3D              │ ┌──┬─────────────────────────┐ │ 1. Thuộc tính &   │
│   (Viewport3D + Mặt phẳng z_cut   │ │z │                         │ │    Đổi tiết diện  │
│    bán trong suốt + Tâm Pivot)    │ │c │   CANVAS BẢN VẼ 2D      │ │    (Chủ đề A)     │
│                                   │ │u │  - Lưới trục + bóng     │ │ 2. Set Limits     │
│   Góc dưới: Thông số Camera       │ │t │  - Nét cắt đậm + Hatch  │ │    (Chủ đề C)     │
│   Eye / Target / Proj / m/px      │ │  │  - Nét thấy mảnh        │ │ 3. Biến dạng k &  │
│                                   │ │S │  - Nhãn tiết diện       │ │    Nạp CSV / Màu  │
│                                   │ │l │                         │ │    (Đặc trưng B)  │
│                                   │ │i │  [Preset Z] [Xuất DXF]  │ │ 4. Thống kê cấu   │
│                                   │ └──┴─────────────────────────┘ │    kiện & cắt 2D  │
├───────────────────────────────────┴────────────────────────────────┴───────────────────┤
│ Thanh trạng thái: 189 cấu kiện | Đang chọn: C21 (300×300) | z_cut = 5.40 m (20 cắt)   │
└────────────────────────────────────────────────────────────────────────────────────────┘
```

---

## 5. Lộ trình triển khai & Kế hoạch kiểm thử (6 Phase)

| Phase | Công việc cụ thể | Tiêu chí nghiệm thu (Verify) |
|:-:|---|---|
| **P1** | Tạo `Khuyen.Core.csproj`, `Khuyen.Tests.csproj`, cập nhật `Khuyen.csproj`, tạo `Khuyen.sln` & `Khuyen.slnx`; lọc sạch 10 tệp `LabBase/` + 36 test `LabBaseTests.cs`. | `dotnet build Khuyen.sln` → `0 Warning, 0 Error`; `dotnet run --project Khuyen.Tests` → `36 đạt, 0 lỗi`. |
| **P2** | Cài đặt `TopicA_Model/` (`BuildingPreset`, `ModelCommands`, `ModelStats`) + `TopicB_Deformation/` (`NodalDisplacementSet`, `PlanarFrameExtractor`, `DisplacementColorScale`) + viết `TopicAAndDeformTests.cs`. | Nhà mẫu đúng `60 cột / 93 dầm / 36 sàn / V = 199.53 m³`; nạp `Khuyen/Etabs/chuyenvi.csv` khớp `80/80 nút`; test đạt `100%`. |
| **P3** | Cài đặt `TopicC_Camera/` (`CameraRig`, `CameraMatrixInfo`, `ViewVolumeLimits`) + viết `TopicCCameraTests.cs`. | Orbit quanh chọn không nhảy Eye; ZoomAtCursor sai số `< 1e-6 px`; ZoomExtents đúng công thức; Set Limits lọc đúng `T2 = 106` và `X∈[0..9]`. |
| **P4** | Cài đặt `TopicF_Drawing2D/` (`MeshPlaneSlicer`, `ContourLoopBuilder`, `HatchGenerator`, `PlanProjectionBuilder`, `StoryAndElevationBuilder`, `DxfExporter`) + viết `TopicFSectionSliceTests.cs`. | Cắt `z=1.80` đúng `20 cột / 0 dầm / 0 sàn` (mỗi cột diện tích `0.09 m²`); cắt `z=6.95` đúng `20 cột + 31 dầm`; cắt `z=7.14` cắt cả `12 sàn`; đổi tiết diện tự đổi diện tích vòng cắt; DXF xuất đủ layer chuẩn R12. |
| **P5** | Dựng giao diện WPF `Khuyen` (`MainWindow.xaml`, `Viewport3DBuilder`, `Deformation3DBuilder`, `Drawing2DCanvas`, các controller) và ghép đồng bộ sự kiện 2D–3D. | `dotnet build Khuyen.sln -c Release` → `0 Warning, 0 Error`; chạy thử đủ các tính năng giao diện, nạp `chuyenvi.csv`, kéo `z_cut`, xuất DXF mở kiểm tra bằng AutoCAD. |
| **P6** | Viết `README.md`, điền header đầy đủ mọi tệp, cập nhật `AI_LOG.md`, kiểm thử toàn bộ danh mục tự kiểm tra (offline). | Toàn bộ `~120+` test ĐẠT; mở `Khuyen.sln` và build Release khi tắt mạng không lỗi. |

---

## 6. Bảng đối chiếu "Cơ chế – Tệp – Hàm" (dùng cho Chương 3 & Vấn đáp cá nhân)

| Mã | Cơ chế đồ họa | Tệp mã nguồn (`Khuyen`) | Lớp / Hàm chính |
|:-:|---|---|---|
| **DT1** | Biến dạng khung phẳng `P = P₀ + k·u` + nạp `chuyenvi.csv` | `TopicB_Deformation/NodalDisplacementSet.cs`, `PlanarFrameExtractor.cs`, `Rendering/Deformation3DBuilder.cs` | `LoadCsv`, `ExtractByGridLine`, `BuildDeformedFrame` |
| **DT2** | Bản đồ màu theo độ lớn `|u|` (không phụ thuộc `k`) + Legend | `TopicB_Deformation/DisplacementColorScale.cs`, `Rendering/Deformation3DBuilder.cs` | `Normalize`, `SampleRgb`, `CreateGradientBrush` |
| **A-1** | Mô hình OOP (`Column, Beam, Slab, Grid`) & đùn lưới tam giác | `LabBase/Model/Elements.cs`, `LabBase/Geometry/Extruder.cs`, `TopicA_Model/BuildingPreset.cs` | `BuildMesh`, `Extrude`, `ExtrudeSlab`, `CreateStandard3x4x3` |
| **A-2** | Thay đổi tham số cập nhật đồng bộ 2D & 3D + Undo/Redo | `LabBase/Commands/Commands.cs`, `TopicA_Model/ModelCommands.cs`, `MainWindow.xaml.cs` | `GroupSectionCommand`, `ChangeSlabThicknessCommand`, `SyncAllViews` |
| **C-1** | Orbit quanh tâm cấu kiện chọn (không nhảy góc nhìn) | `LabBase/Interaction/OrbitCamera.cs`, `TopicC_Camera/CameraRig.cs` | `RebasePivot`, `Orbit` |
| **C-2** | Zoom về vị trí con trỏ chuột (phép vị tự) | `LabBase/Interaction/OrbitCamera.cs`, `TopicC_Camera/CameraRig.cs` | `ZoomAtCursor`, `ZoomAt` |
| **C-3** | Zoom Extents & chuyển Phối cảnh ↔ Trực giao + FOV | `TopicC_Camera/CameraRig.cs`, `CameraMatrixInfo.cs` | `ZoomToBounds`, `ToggleProjection`, `ComputeLookAtMatrix` |
| **C-4** | Lọc hiển thị `Set Limits` (không cắt cụt hình) | `TopicC_Camera/ViewVolumeLimits.cs` | `ContainsElement`, `ApplyPreset` |
| **F-1** | Giao tuyến mặt phẳng `z = z_cut` với lưới tam giác | `TopicF_Drawing2D/MeshPlaneSlicer.cs` | `SliceMesh`, `IntersectTriangle` |
| **F-2** | Ghép đoạn giao tuyến thành vòng kín & tô Hatch 45° | `TopicF_Drawing2D/ContourLoopBuilder.cs`, `HatchGenerator.cs` | `BuildLoops`, `GenerateHatchLines` |
| **F-3** | Phân biệt nét cắt đậm / nét thấy mảnh & đối chiếu Story/Elev | `TopicF_Drawing2D/PlanProjectionBuilder.cs`, `StoryAndElevationBuilder.cs`, `Rendering/Drawing2DCanvas.cs` | `BuildCutPlan`, `BuildStoryPlan`, `BuildElevation` |
| **F-4** | Xuất bản vẽ 2D sang tệp `.DXF` mở được trong AutoCAD | `TopicF_Drawing2D/DxfExporter.cs` | `ExportToDxf` |
