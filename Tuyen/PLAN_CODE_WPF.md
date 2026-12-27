# KẾ HOẠCH LẬP TRÌNH CHI TIẾT — SOLUTION WPF/C# `Tuyen`
## BTL Đồ họa máy tính (HUCE) — Đề 1: CSI ETABS — Trọng tâm: Minh họa đặc trưng B + Chủ đề A, B, E

**Sinh viên thực hiện:** Dương Văn Tuyến · **MSSV:** `0314968` · **Lớp:** `68TH1`  
**Giảng viên hướng dẫn:** ThS. Nguyễn Văn Hải (`hainv1@huce.edu.vn`) — NCM Tin học Xây dựng  
**Phạm vi kỹ thuật:** Minh họa đặc trưng Đề 1 (**Chủ đề B**: Biến dạng khung phẳng Slider `k` + bản đồ màu chuyển vị + mở rộng contour sàn) + 3 chủ đề cá nhân (**A**: Kiến trúc & mô hình dữ liệu đồng bộ 2D/3D, **B**: 4 chế độ hiển thị trên cùng 1 mô hình + điều khiển chiếu sáng/độ trong suốt & sơ đồ đường ống đồ họa, **E**: Sinh 5.000–20.000 cấu kiện, đo FPS & thời gian dựng trước/sau khi bật độc lập 3 kỹ thuật tối ưu `Mesh Batching`, `Freeze()`, `Frustum Culling` + xuất bảng Benchmark CSV).  
**Nguyên tắc thiết kế & phân bổ nội dung:**
- **Đồng bộ trọn vẹn Chủ đề A (Mức 2)** giữa cả 3 bài (`Thinh`, `Khuyen`, `Tuyen`): giữ đầy đủ nền Lab 12–14 (`MiniProject3D.Core`) cùng toàn bộ mô-đun Chủ đề A (Cột/Dầm/Sàn/Tường 4 nút, Sàn có lỗ mở `PolygonRegion`, Đổi tiết diện & chiều dày hàng loạt + Undo/Redo, Bộ công cụ dựng hình `DrawController`/`ElementBuilder`/`EditTools`, Sửa lưới trục & tầng `StructureEditor`, Lưu/Mở định dạng `.etabsmini` `ModelFile`), chuẩn hóa sang namespace riêng **`Tuyen.Core`** / **`Tuyen`** và cập nhật đầy đủ header cá nhân.
- **Tập trung phát triển chuyên sâu riêng cho Tuyến** ở **Chủ đề B** (4 chế độ hiển thị `Wireframe / HiddenLine / Shaded / Realistic`, chiếu sáng Phong Specular + 2 nguồn sáng xoay góc + độ trong suốt sàn + 5 đèn trạng thái Graphics Pipeline + Contour song tuyến tính trên vỏ sàn B5) và **Chủ đề E** (Bộ sinh nhanh `O(N)` 5.000–20.000 cấu kiện + công tắc bật/tắt độc lập `Mesh Batching`, `Freeze()`, `Frustum Culling` 6 mặt phẳng + Spatial Chunks + HUD FPS/DrawCalls/Culled%/RAM + Benchmark tự động xuất CSV), kèm Minh họa đặc trưng Đề 1.
- **Thuần .NET 8 + WPF, 0 gói NuGet** → biên dịch và chạy 100% offline. Có cả **`Tuyen.sln`** (cổ điển) và **`Tuyen.slnx`**.

---

## 1. Kiến trúc Solution & Cấu trúc thư mục

```text
Tuyen/
├── Tuyen.sln                              # Solution cổ điển (VS 2022/2026 mở được hết)
├── Tuyen.slnx                             # Solution XML mới (đồng bộ đủ 3 project)
├── README.md                              # Hướng dẫn chạy, thao tác, benchmark, tự kiểm tra & giới hạn
├── AI_LOG.md                              # Nhật ký AI cá nhân (phụ lục báo cáo)
│
├── Tuyen.Core/                            # [Class Library - net8.0, KHÔNG phụ thuộc WPF]
│   ├── Tuyen.Core.csproj                  # RootNamespace = Tuyen.Core, Nullable = disable
│   ├── Geometry/                          # Chủ đề A (đồng bộ Mức 2): Vec3, MeshData, MeshExtensions, EarClipper, Extruder, PolygonRegion
│   ├── Model/                             # Chủ đề A (đồng bộ Mức 2): Sections, Elements, Wall, StructuralModel, ModelFactory, ElementInfo, StructureEditor
│   ├── Commands/                          # Chủ đề A (đồng bộ Mức 2): Commands (UndoStack), BatchCommand, EditCommands
│   ├── Drawing/                           # Chủ đề A (đồng bộ Mức 2): DrawController, ElementBuilder, EditTools
│   ├── IO/                                # Chủ đề A (đồng bộ Mức 2): ModelFile (.etabsmini JSON)
│   ├── Analysis/                          # Minh họa đặc trưng Đề 1: DisplacementField (+CSV), FramePlane, ColorMap
│   ├── Display/                           # ViewLimits
│   ├── Interaction/                       # OrbitCamera, Picking, CameraTools, PlanMapper, PlanQuery, PlanSnap, SelectionBox
│   ├── Pipeline/                          # CHỦ ĐỀ B CHUYÊN SÂU — Lõi đồ họa, 4 chế độ hiển thị & Contour vỏ sàn (B5)
│   │   ├── DisplayPipeline.cs             # Enum DisplayStyle (Wireframe, HiddenLine, Shaded, Realistic), RenderOptions & 5 giai đoạn Pipeline
│   │   └── ShellContourBuilder.cs         # Chia lưới con sàn 4×4, nội suy song tuyến tính chuyển vị |u| (mượt / phân bậc 8 mức)
│   └── Performance/                       # CHỦ ĐỀ E CHUYÊN SÂU — Hiệu năng & Dữ liệu lớn (5.000–20.000 cấu kiện)
│       ├── MassiveModelFactory.cs         # Sinh nhanh O(N) mốc 5.000 / 10.000 / 15.000 / 20.000 cấu kiện
│       ├── MeshBatcher.cs                 # Kỹ thuật 1: Gộp MeshData cùng vật liệu giảm Draw Calls
│       ├── SpatialChunkIndex.cs           # Chia cụm không gian (2 tầng × cụm 4×4 ô) kèm AABB & lưới gộp sẵn
│       ├── FrustumCuller.cs               # Kỹ thuật 3: Trích xuất 6 mặt phẳng frustum từ OrbitCamera + p-vertex AABB test
│       └── BenchmarkModels.cs             # OptimizationFlags, BenchmarkRow, xuất bảng CSV
│
├── Tuyen/                                 # [WPF App - net8.0-windows, UseWPF = true]
│   ├── Tuyen.csproj                       # Reference tới ..\Tuyen.Core\Tuyen.Core.csproj
│   ├── App.xaml & App.xaml.cs
│   ├── MainWindow.xaml & MainWindow.xaml.cs
│   ├── MainWindow.Ui.cs / Panels.cs / Actions.cs / Draw.cs / File.cs / View3D.cs / Deform.cs / Performance.cs
│   ├── Dialogs.cs                         # Hộp thoại Mô hình mới & Sửa lưới/tầng (Chủ đề A)
│   ├── PlanView.cs                        # Mặt bằng tầng & Dựng hình 2D đồng bộ 3D (Chủ đề A)
│   ├── SceneBuilder.cs                    # Dựng cảnh 4 chế độ (Wireframe/HiddenLine/Shaded/Realistic) + tối ưu 5k–20k (Batch/Freeze/Frustum)
│   ├── DeformScene.cs                     # Khung phẳng biến dạng + Contour lưới con vỏ sàn (B5)
│   └── FpsMonitor.cs                      # Bộ đo FPS trung bình trượt 30 frame, Frame ms, Build ms, RAM (MB)
│
└── Tuyen.Tests/                           # [Console App - net8.0, KHÔNG NuGet]
    ├── Tuyen.Tests.csproj                 # Reference tới ..\Tuyen.Core\Tuyen.Core.csproj
    ├── Program.cs                         # Runner (36 test Lab + toàn bộ test Chủ đề A, B, E, DT)
    ├── BtlTestsModel.cs                   # Kiểm thử Chủ đề A + Biến dạng CSV + Set Limits
    ├── BtlTestsInteraction.cs             # Kiểm thử Camera, Picking, PlanMapper, SelectionBox
    ├── BtlTestsDrawing.cs                 # Kiểm thử Chủ đề A mở rộng (Tường, Sàn có lỗ, DrawController, StructureEditor, ModelFile)
    └── TopicBETests.cs                    # Kiểm thử chuyên sâu Chủ đề B (4 chế độ, 5 giai đoạn Pipeline, Contour sàn) & Chủ đề E (5k–20k, Batching, FrustumCuller, CSV)
```

---

## 2. Quy chuẩn Header & Quy trình lọc sạch 10 tệp nền Lab 12–14

### 2.1. Quy chuẩn Header bắt buộc ở đầu mọi tệp `.cs` và `.xaml`
```csharp
// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: CSI ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – MSSV: 0314968 – Lớp: 68TH1
// AI-assisted: <Công cụ>, <Ngày>, <Phần AI hỗ trợ>, <Phần sinh viên kiểm chứng/chỉnh sửa>
```
*(Với 10 tệp trong `LabBase/`, ghi thêm dòng `// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (MiniProject3D.Core); đã chỉnh: đổi namespace sang Tuyen.Core`.)*

### 2.2. Danh sách thao tác lọc sạch 10 tệp nền Lab 12–14 từ `Thinh.Core`
- **7 tệp giữ nguyên logic (chỉ đổi namespace `EtabsMini.Core` → `Tuyen.Core` và cập nhật header):**
  `Vec3.cs`, `MeshData.cs`, `EarClipper.cs`, `Extruder.cs`, `Sections.cs`, `OrbitCamera.cs`, `Picking.cs`.
- **3 tệp cần lược bỏ phần mở rộng riêng của Thịnh:**
  1. `Elements.cs`: bỏ `Openings` và `SetNode`; `Slab.BuildMesh()` gọi trực tiếp **`Extruder.ExtrudeSlab(Boundary, Elevation, Thickness)`**.
  2. `StructuralModel.cs`: chỉ giữ lõi Lab 12–14 (`Grid`, `Stories`, `Nodes`, `Elements`, `ElementAdded/Removed/Changed`, `NodeAt`, `Add`, `Remove`, `NotifyChanged`, `TotalVolume`, `BuildFrameFromGrid`, `Bounds()`) — bổ sung thêm phương thức nhẹ `AddFast(StructuralElement e)` hoặc để `MassiveModelFactory` điền trực tiếp danh sách nút/cấu kiện trong `O(N)` mà không phá vỡ cấu trúc Lab!
  3. `Commands.cs`: giữ nguyên `IUndoableCommand`, `AddElementCommand`, `RemoveElementCommand`, `ChangeSectionCommand`, `UndoStack`.

---

## 3. Đặc tả kỹ thuật chi tiết từng chủ đề

### 3.1. Chủ đề A — Kiến trúc dữ liệu & Đồng bộ khung nhìn 2D–3D (`TopicA_Model/`)
1. **`StructureTemplates.CreateStandard3x4x3()`**:
   - Lưới trục khớp mô hình ETABS chung nhóm (`Etabs/NhaBaTang_Luoi3x4.EDB`): `X = { 0, 6, 12, 18 }`, `Y = { 0, 5, 10, 15, 20 }`, `Stories = { Story1: 3.6, Story2: 7.2, Story3: 10.8 }`.
   - Cấu kiện: **60 cột** `C300×300`, **93 dầm** `B220×450`, **36 sàn** `S120` → **80 nút**, **189 cấu kiện**, tổng thể tích **`199.53 m³`**.
2. **`BatchEditCommands.cs`**:
   - `UpdateSectionGroupCommand`: đổi tiết diện cột/dầm (chữ nhật `B×H` hoặc chữ I `I400x200x8x13`) cho 1 cấu kiện đang chọn hoặc nhóm cấu kiện cùng loại/tầng trong 1 bước `UndoStack`.
   - `UpdateSlabDepthCommand`: đổi chiều dày sàn kèm Undo/Redo.
3. **Đồng bộ 2D–3D (`PlanSyncCanvas.cs`)**:
   - Khi đổi tiết diện (ví dụ cột `300×300 → 550×550`, hoặc dầm `220×450 → 350×650`) → cả `Viewport3D` (3D) lẫn `PlanSyncCanvas` (mặt bằng 2D tầng đang xem) cập nhật kích thước vẽ & bảng thuộc tính ngay lập tức; bấm `Ctrl+Z` cả 2 khung nhìn cùng hoàn nguyên.

---

### 3.2. Minh họa đặc trưng Đề 1 + Chủ đề B — Lõi đồ họa & Đường ống đồ họa (`TopicB_GraphicsPipeline/`)

#### Phần B1 — 4 chế độ hiển thị trên cùng 1 mô hình (`DisplayPipelineConfig.cs` + `GraphicsPipelineRenderer.cs`)
Người dùng chuyển đổi tức thời giữa **4 chế độ hiển thị** trên cùng mô hình `StructuralModel`:

| Chế độ (`DisplayStyle`) | Cơ chế cài đặt trong WPF (`Viewport3D`) | Giai đoạn Đường ống Đồ họa bị thay đổi |
|---|---|---|
| **1. `Wireframe` (Khung dây / Đường trục)** | `WireframeMeshBuilder` dựng thanh mảnh theo trục 1D `I–J` (cột, dầm) và đường biên sàn; dùng `EmissiveMaterial` thuần không tính ánh sáng | **Geometry** chỉ xuất đoạn khung dây (không đùn mặt đặc Extrude); **Fragment Shading** bỏ qua tính toán chiếu sáng Phong |
| **2. `HiddenLine` (Khử nét khuất)** | Vẽ 2 lớp trên cùng lưới 3D: (a) mặt khối đặc tô bằng **`EmissiveMaterial` đồng màu nền** ghi sâu vào **Z-Buffer** để che vật phía sau, (b) lưới cạnh biên khối đặc màu đen dịch nhẹ `offset = 0.004 m` theo pháp tuyến mặt | Kích hoạt đầy đủ **Rasterization + Z-Buffer Depth Test** để khử mặt/nét khuất, nhưng tắt **Lighting/Shading** trên bề mặt |
| **3. `Shaded` (Tô bóng Extrude chuẩn)** | Đùn tiết diện thật 3D (`Extruder.Extrude`), vật liệu **`DiffuseMaterial`** phân màu theo loại cấu kiện + `AmbientLight` + 1 `DirectionalLight` cố định | Bật **Vertex Extrude + Z-Buffer + Lambert Diffuse Lighting** (mô hình chiếu sáng khuếch tán theo `max(0, N·L)`) |
| **4. `Realistic` (Chân thực — Phong đầy đủ + Độ trong suốt)** | `MaterialGroup` kết hợp **`DiffuseMaterial` + `SpecularMaterial`** (slider chỉnh `SpecularPower ∈ [8..128]`), **2 nguồn sáng định hướng** (`KeyLight` chỉnh được góc Azimuth/Elevation + `FillLight`), sàn hỗ trợ **Alpha Blending** (`Opacity ∈ [0.20..1.00]`), sắp xếp vật thể trong suốt vẽ sau vật đục | Bật toàn bộ đường ống: **Phong Specular `I_s = k_s·(R·V)^n`**, đa nguồn sáng, và **Alpha Blending** cho bề mặt trong suốt |

- Ngay trên Tab `Chủ đề B`, hiển thị **bảng đèn trạng thái 5 giai đoạn Graphics Pipeline** (*1. Model/Extrude → 2. View/Projection → 3. Rasterization → 4. Depth/Z-Buffer → 5. Phong Lighting & Alpha*) tự đổi màu sáng/tắt khi người dùng đổi giữa 4 chế độ — liên hệ trực tiếp với sơ đồ đường ống đồ họa trong báo cáo!

#### Phần B2 — Minh họa đặc trưng Đề 1 + Contour vỏ (B5) (`DisplacementStore.cs`, `FrameAndShellContour.cs`, `ColorRamp.cs`)
1. **Dữ liệu chuyển vị (`DisplacementStore.cs`)**:
   - Mặc định sinh chuyển vị mô phỏng theo phương X (`Z = 0` có `u = 0`, đánh dấu rõ `IsSynthetic = true`).
   - Hỗ trợ **Nạp CSV…** (`Tuyen/Etabs/chuyenvi.csv`: khớp chính xác **80/80 nút**, `Unmatched = 0`, `max|Ux| = 17.246 mm`, báo lỗi chi tiết số dòng nếu sai) và **Xuất CSV…**.
2. **Khung phẳng biến dạng (`FrameAndShellContour.BuildDeformedFrame`)**:
   - Chọn mặt phẳng khung theo trục `1–4` hoặc `A–E`.
   - Kéo thanh trượt **`k ∈ [0..200]`**: tính `P = P₀ + k·u`, vẽ khung gốc màu xám mảnh phía sau và khung biến dạng đùn tiết diện phía trước.
   - Tích **"Bản đồ màu theo |u|"**: chuẩn hóa `t = |u| / |u|_max` (không phụ thuộc `k`), gán tọa độ texture 1D `(t, 0.5)` lên `LinearGradientBrush` (Xanh dương → Xanh lục → Vàng → Đỏ) kèm thanh chú giải **Legend** có giá trị `0` → `|u|_max (mm)`.
3. **Mở rộng ăn điểm cho câu hỏi B5 Đề 1 — Tô Contour chuyển vị trên phần tử vỏ (Sàn)**:
   - Tùy chọn bật **"Hiển thị Contour sàn (Shell)"**: chia mỗi ô sàn chữ nhật thành lưới con `4 × 4` (16 ô nhỏ = 32 tam giác), nội suy song tuyến tính chuyển vị tại mỗi điểm lưới `(s, t) ∈ [0,1]²` từ 4 nút góc của ô sàn:
     $$\mathbf{u}(s, t) = (1-s)(1-t)\mathbf{u}_{00} + s(1-t)\mathbf{u}_{10} + st\mathbf{u}_{11} + (1-s)t\mathbf{u}_{01}$$
   - Gán `TextureCoordinates = (Normalize(|u(s,t)|), 0.5)` tại từng đỉnh lưới con để WPF nội suy Gouraud dải màu chuyển mượt trên bề mặt vỏ (có thể chuyển giữa *Contour mượt* và *Contour phân bậc 8 mức* để đối chiếu trực tiếp thí nghiệm B5 trên ETABS!).

---

### 3.3. Chủ đề E — Hiệu năng và dữ liệu lớn 5.000–20.000 cấu kiện (`TopicE_Performance/`) — ĐIỂM NHẤN CHÍNH

#### 1. Bộ sinh mô hình quy mô lớn chính xác (`MassiveModelFactory.cs`)
- Dùng lưới chuẩn **`12 × 12` nhịp** (`X: 0, 6, ..., 72 m`; `Y: 0, 5, ..., 60 m`; cao tầng `3.6 m`):
  - Mỗi tầng có đúng: `13 × 13 = 169` cột + `12×13 + 12×13 = 312` dầm + `12 × 12 = 144` ô sàn = **`625` cấu kiện/tầng** (`7.500` tam giác/tầng).
  - Bảng 4 mốc preset tròn đẹp (khớp chính xác phạm vi `5.000–20.000` của Đề bài):

| Preset quy mô | Lưới & Tầng | Cột | Dầm | Sàn | Tổng cấu kiện | Tổng tam giác |
|---|:-:|:-:|:-:|:-:|:-:|:-:|
| **Chuẩn Đề 1** | `3×4` × `3` tầng | 60 | 93 | 36 | **189** | 2.268 |
| **Mốc 5.000** | `12×12` × `8` tầng | 1.352 | 2.496 | 1.152 | **5.000** | 60.000 |
| **Mốc 10.000** | `12×12` × `16` tầng | 2.704 | 4.992 | 2.304 | **10.000** | 120.000 |
| **Mốc 15.000** | `12×12` × `24` tầng | 4.056 | 7.488 | 3.456 | **15.000** | 180.000 |
| **Mốc 20.000** | `12×12` × `32` tầng | 5.408 | 9.984 | 4.608 | **20.000** | 240.000 |

- **Lưu ý tối ưu thuật toán sinh mô hình:** Thay vì gọi `StructuralModel.NodeAt()` tìm tuyến tính `O(N)` trên hàng nghìn nút (tổng `O(N²)` sẽ mất hàng chục giây), `MassiveModelFactory` cấp phát mảng 3 chiều `Node[nx+1, ny+1, ns+1]` trong **`O(N)`** → tạo xong 20.000 cấu kiện chỉ mất **`< 50 ms`**!

#### 2. Ba kỹ thuật tối ưu hóa độc lập + Baseline (4 cấu hình so sánh công bằng)

| Cấu hình | Cơ chế kỹ thuật | Điểm nghẽn giải quyết |
|---|---|---|
| **0. Baseline (Tắt tất cả)** | Mỗi cấu kiện = 1 `MeshGeometry3D` + 1 `GeometryModel3D` riêng lẻ, **không** `Freeze()`, không culling | Tạo tới `20.000` `DependencyObject` / draw calls trong scene graph WPF → tốn RAM lớn, dựng cảnh chậm, FPS tụt sâu khi xoay |
| **1. `Mesh Batching` (`MeshBatcher.cs`)** | Gộp đỉnh `Positions`, `Normals` và dịch chỉ số `Indices + vertexOffset` của các cấu kiện cùng vật liệu thành 1 `MeshData` lớn (hoặc theo Spatial Chunk) | Giảm số `GeometryModel3D` / draw calls từ `20.000` xuống còn **`3`** (hoặc vài chục chunk) → giảm mạnh chi phí duyệt Scene Graph & GPU submit |
| **2. `Freeze()` (Đóng băng hình học)** | Gọi `.Freeze()` lên `MeshGeometry3D`, `Material`, `GeometryModel3D` ngay sau khi khởi tạo | Chuyển `Freezable` của WPF sang bất biến: tắt cơ chế theo dõi thay đổi DependencyProperty và cho render thread dùng trực tiếp không copy |
| **3. `Frustum Culling` (`FrustumCuller.cs` + `SpatialChunkIndex.cs`)** | Trích xuất **6 mặt phẳng khối nhìn** *(Left, Right, Bottom, Top, Near, Far)* từ `OrbitCamera`, kiểm tra giao với **AABB** của từng cấu kiện (nếu không Batching) hoặc từng **Spatial Chunk** `(2 tầng × cụm 4×4 ô)` (khi kết hợp Batching) bằng phép thử **p-vertex** `n·p_pos + d >= 0` | Loại bỏ tức thì các cấu kiện / cụm nằm ngoài tầm nhìn khi zoom gần hoặc xoay ngang (không gửi tam giác thừa lên đường ống dựng hình) |

- **Thiết kế cộng hưởng khi bật cả 3 kỹ thuật (`Batching + Freeze + Frustum Culling`):**
  - Nếu gộp cả 20.000 cấu kiện thành duy nhất 1 khối lưới thì Frustum Culling không thể ẩn từng phần.
  - Vì vậy khi bật cả `Batching` + `Frustum Culling`, `SpatialChunkIndex` chia lưới `12×12` thành `3×3 = 9` vùng mặt bằng × từng nhóm 2 tầng (`9 × 16 = 144` Spatial Chunks cho nhà 32 tầng): mỗi Chunk gộp sẵn 3 lưới `(Cột, Dầm, Sàn)` và **`Freeze()` một lần duy nhất**. Khi xoay/zoom camera, mỗi frame chỉ kiểm tra `144` AABB với 6 mặt phẳng frustum (`< 0.1 ms` trên CPU) rồi gắn/gỡ các `GeometryModel3D` đã đóng băng vào `Model3DGroup` → **giữ trọn lợi ích của cả 3 kỹ thuật!**

#### 3. Hệ thống đo đạc thời gian thực & Benchmark tự động (`FpsMonitor.cs`, `BenchmarkModels.cs`)
- **HUD góc trên trái Viewport3D** (cập nhật mượt mỗi 200 ms):
  - `FPS` (trung bình trượt 30 frame qua `CompositionTarget.Rendering` + `Stopwatch`)
  - `Frame Time (ms)` & `Scene Build Time (ms)`
  - `Visible / Total Elements` & `Culled (%)`
  - `Draw Calls (GeometryModel3D)` & `Triangles Drawn`
  - `Managed RAM (MB)` (`GC.GetTotalMemory(false)`)
- **Nút "Auto-Orbit 360° (Stress Test)"**: tự xoay camera đều đặn quanh mô hình (có tùy chọn góc nhìn *Toàn nhà* và *Zoom cận cảnh góc công trình* để thấy rõ sức mạnh của Frustum Culling khi culled > 60%).
- **Nút "Chạy Benchmark & Xuất CSV"**: chạy lần lượt 5 cấu hình (`Baseline`, `+Freeze`, `+Batching`, `+Batching+Freeze`, `+Batching+Freeze+FrustumCulling`) trong 3 giây Auto-Orbit mỗi cấu hình → ghi kết quả vào bảng trên giao diện và xuất file **`Benchmark_Tuyen_<N>elem.csv`** để đưa thẳng số liệu thật vào Chương 3 báo cáo!

---

## 4. Thiết kế Giao diện WPF (`Tuyen`) — Bố cục riêng biệt

```text
┌────────────────────────────────────────────────────────────────────────────────────────┐
│ Thanh trên: [Quy mô: 189 | 5.000 | 10.000 | 15.000 | 20.000]  [3D|Plan|Elev|Extents]   │
│             [Chế độ: 4 kiểu B | Biến dạng Đề 1]   [Auto-Orbit]   [Undo] [Redo]         │
├──────────────────────────────────────────────────────────────┬─────────────────────────┤
│  ┌──────────────────────────────┐                            │ TabPanel bên phải:      │
│  │ HUD HIỆU NĂNG & PIPELINE     │                            │                         │
│  │ FPS: 60.0 | Frame: 16.6 ms   │      KHUNG NHÌN 3D CHÍNH   │ [Tab 1: Mô hình & B]    │
│  │ Build: 42 ms | DrawCalls: 3  │    (Viewport3D trung tâm)  │ - 4 chế độ hiển thị     │
│  │ Visible: 11.200/20.000 (44%) │                            │ - Specular/Opacity/Sáng │
│  │ Tris: 134.400 | RAM: 68 MB   │                            │ - 5 đèn Pipeline Stage  │
│  │ Mode: Realistic (Phong+Alpha)│                            │ - Đổi tiết diện (A)     │
│  └──────────────────────────────┘                            │                         │
├──────────────────────────────────────────────────────────────┤ [Tab 2: Biến dạng Đề 1] │
│  KHUNG NHÌN MẶT BẰNG 2D ĐỒNG BỘ (Chủ đề A — chọn tầng T1-T3) │ - Khung trục 1–4 / A–E  │
│  [T1] [T2] [T3]  Bấm chọn cột/dầm → đồng bộ 3D & đổi B×H     │ - Slider k (0..200)     │
│  (Tự ẩn gọn khi chuyển sang chế độ Stress Test 5k–20k)       │ - Màu khung + Contour   │
│                                                              │   sàn + Nạp CSV/Legend  │
│                                                              │                         │
│                                                              │ [Tab 3: Hiệu năng E]    │
│                                                              │ - ☑ Mesh Batching       │
│                                                              │ - ☑ Freeze()            │
│                                                              │ - ☑ Frustum Culling     │
│                                                              │ - [Benchmark & Xuất CSV]│
│                                                              │ - Bảng so sánh FPS/ms   │
├──────────────────────────────────────────────────────────────┴─────────────────────────┤
│ Thanh trạng thái: Mô hình 20.000 cấu kiện (240.000 tam giác) | Tối ưu: Batch+Freeze+FC │
└────────────────────────────────────────────────────────────────────────────────────────┘
```

---

## 5. Lộ trình triển khai & Kế hoạch kiểm thử (6 Phase)

| Phase | Công việc cụ thể | Tiêu chí nghiệm thu (Verify) |
|:-:|---|---|
| **P1** | Tạo `Tuyen.Core.csproj`, `Tuyen.Tests.csproj`, cập nhật `Tuyen.csproj`, tạo `Tuyen.sln` & `Tuyen.slnx`; lọc sạch 10 tệp `LabBase/` + 36 test `LabBaseTests.cs`. | `dotnet build Tuyen.sln` → `0 Warning, 0 Error`; `dotnet run --project Tuyen.Tests` → `36 đạt, 0 lỗi`. |
| **P2** | Cài đặt `TopicA_Model/` (`StructureTemplates`, `BatchEditCommands`, `ModelMetrics`) + `TopicB_GraphicsPipeline/` (`DisplayPipelineConfig`, `WireframeMeshBuilder`, `DisplacementStore`, `ColorRamp`, `FrameAndShellContour`) + viết `TopicAAndPipelineTests.cs`. | Nhà mẫu đúng `60/93/36` (`199.53 m³`); nạp `Tuyen/Etabs/chuyenvi.csv` khớp `80/80 nút`; nội suy song tuyến tính contour sàn khớp 4 góc & tâm; sinh cạnh Wireframe/HiddenLine hợp lệ. |
| **P3** | Cài đặt `TopicE_Performance/` (`MassiveModelFactory`, `MeshBatcher`, `SpatialChunkIndex`, `FrustumCuller`, `BenchmarkModels`) + viết `TopicEPerformanceTests.cs`. | Sinh đúng `5.000 / 10.000 / 15.000 / 20.000` cấu kiện trong `< 100 ms`; `MeshBatcher` bảo toàn tổng đỉnh, tổng tam giác, `SignedVolume()` và `0 WindingMismatch`; `FrustumCuller` loại đúng vật sau lưng/ngoài biên FOV và giữ đúng vật cắt biên. |
| **P4** | Dựng tầng Rendering WPF (`GraphicsPipelineRenderer`, `OptimizedSceneRenderer`, `DeformationRenderer`, `PlanSyncCanvas`, `FpsMonitor`). | Kiểm tra 4 chế độ hiển thị, ánh sáng Key/Fill, độ trong suốt sàn, khung biến dạng + contour sàn, và cả 4 tổ hợp tối ưu 5k–20k cấu kiện. |
| **P5** | Dựng `MainWindow.xaml` và 3 controller (`Pipeline`, `Deform`, `Benchmark`); chạy thử Stress Test & Benchmark thật trên máy ở các mốc `5.000 / 10.000 / 20.000` cấu kiện, xuất tệp CSV. | `dotnet build Tuyen.sln -c Release` → `0 Warning, 0 Error`; quan sát rõ FPS nhảy vọt và `Build ms` giảm mạnh khi bật `Batching + Freeze + Frustum Culling`. |
| **P6** | Viết `README.md`, điền header đầy đủ mọi tệp, cập nhật `AI_LOG.md`, kiểm thử offline toàn bộ danh mục tự kiểm tra. | Toàn bộ `~110+` test ĐẠT; mở `Tuyen.sln` build Release khi ngắt mạng không lỗi. |

---

## 6. Bảng đối chiếu "Cơ chế – Tệp – Hàm" (dùng cho Chương 3 & Vấn đáp cá nhân)

| Mã | Cơ chế đồ họa | Tệp mã nguồn (`Tuyen`) | Lớp / Hàm chính |
|:-:|---|---|---|
| **DT1** | Biến dạng khung phẳng `P = P₀ + k·u` + nạp `chuyenvi.csv` | `TopicB_GraphicsPipeline/DisplacementStore.cs`, `FrameAndShellContour.cs`, `Rendering/DeformationRenderer.cs` | `LoadCsv`, `BuildDeformedFrame`, `RenderDeformation` |
| **DT2** | Bản đồ màu `|u|` trên khung & Contour song tuyến tính trên sàn (B5) | `TopicB_GraphicsPipeline/ColorRamp.cs`, `FrameAndShellContour.cs` | `Normalize`, `BuildSubdividedSlabContour` |
| **A-1** | Mô hình OOP (`Column, Beam, Slab, Grid`) & đùn tiết diện | `LabBase/Model/Elements.cs`, `LabBase/Geometry/Extruder.cs`, `TopicA_Model/StructureTemplates.cs` | `BuildMesh`, `Extrude`, `CreateStandard3x4x3` |
| **A-2** | Thay đổi tham số cập nhật đồng bộ 2D & 3D + Undo/Redo | `TopicA_Model/BatchEditCommands.cs`, `Rendering/PlanSyncCanvas.cs`, `MainWindow.xaml.cs` | `UpdateSectionGroupCommand`, `Refresh2DAnd3D` |
| **B-1** | Chuyển 4 chế độ hiển thị (`Wireframe / HiddenLine / Shaded / Realistic`) | `TopicB_GraphicsPipeline/DisplayPipelineConfig.cs`, `WireframeMeshBuilder.cs`, `Rendering/GraphicsPipelineRenderer.cs` | `GetPipelineStages`, `BuildWireframe`, `ApplyDisplayStyle` |
| **B-2** | Chiếu sáng Phong (Ambient/Diffuse/Specular) & độ trong suốt sàn | `Rendering/GraphicsPipelineRenderer.cs`, `Controllers/MainWindow.Pipeline.cs` | `CreatePhongMaterial`, `UpdateLighting` |
| **E-1** | Sinh nhanh mô hình 5.000–20.000 cấu kiện (`O(N)`) | `TopicE_Performance/MassiveModelFactory.cs` | `CreateMassiveBuilding` |
| **E-2** | Tối ưu 1 — Gộp lưới theo vật liệu (`Mesh Batching`) | `TopicE_Performance/MeshBatcher.cs` | `MergeMeshes` |
| **E-3** | Tối ưu 2 — Đóng băng hình học (`Freeze()`) | `Rendering/OptimizedSceneRenderer.cs` | `BuildFrozenGeometry` |
| **E-4** | Tối ưu 3 — Loại bỏ ngoài khối nhìn (`Frustum Culling` + Spatial Chunks) | `TopicE_Performance/FrustumCuller.cs`, `SpatialChunkIndex.cs` | `ExtractPlanes`, `IntersectsAabb`, `QueryVisibleChunks` |
| **E-5** | Đo FPS thời gian thực & Benchmark tự động xuất CSV | `Rendering/FpsMonitor.cs`, `TopicE_Performance/BenchmarkModels.cs`, `Controllers/MainWindow.Benchmark.cs` | `OnRendering`, `RunSuiteAsync`, `ExportCsv` |
