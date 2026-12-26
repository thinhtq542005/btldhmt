# plan.md – BTL Đồ họa máy tính, Đề 1 ETABS (WPF/C#)

**Cách làm việc: một chức năng = một session.** Xong chức năng nào thì **kết thúc session đó**, mở session mới cho chức năng kế tiếp.
Đề bài: `BTL MiniProject - De bai_1.docx` (15/12/2026). Chấm: phân tích 3,0 · chương trình 2,5 · liên hệ môn học 1,5 · nhật ký AI 1,0 · vấn đáp 2,0.

---

## 0. Quy tắc của mọi session

1. **Mở đầu:** đọc phần 1–3 của file này, rồi đọc đúng mục "Session Sx" cần làm và các file nó yêu cầu. Không đọc hay làm việc của session khác.
2. **Chỉ làm đúng một session.** Thấy việc của session khác chưa xong thì ghi vào "Vấn đề tồn đọng" ở khối bàn giao, không tự làm.
3. **Không sửa, không xóa, không di chuyển** bất cứ thứ gì trong `tai_lieu/`. Chỉ *sao chép* từ đó.
4. **Kết thúc session (bắt buộc, theo thứ tự):**
   - a. Điền khối bàn giao ở phần 7 (đã làm gì, file đã đổi, cách đã kiểm tra, tồn đọng).
   - b. Thêm một dòng vào `AI_LOG.md` (mẫu ở phần 6) với prompt chính của session.
   - c. Mỗi file `.cs`/`.xaml` mới hoặc sửa phải có dòng `// AI-assisted: ...` (mẫu ở phần 6).
   - d. Đổi trạng thái session trong bảng phần 3 thành `XONG` (hoặc `XONG – chưa build`).
   - e. Commit và push **lên nhánh của mình** (lệnh ở phần 9.5): `git add -A`, `git commit -m "Sx [TVn]: <tên chức năng>"`, `git push`. Sau đó **dừng**, không làm thêm.
5. **Trung thực về kiểm thử.** Môi trường của Claude **không có .NET SDK và không chạy được WPF**, nên Claude không build được. Mọi kết luận "chạy được" phải do người dùng build trong Visual Studio. Chưa build thì ghi `chưa build`, không ghi "đã kiểm tra". Logic thuần nằm trong Core có test console để người dùng chạy.
6. **Mọi khẳng định về ETABS** trong code hay báo cáo phải đã kiểm chứng; chưa kiểm chứng thì ghi rõ "suy luận".
7. **Ba thành viên (TV1, TV2, TV3), mỗi người một nhánh riêng.** Việc chung chỉ gồm S0 và các mục ở 9.2; còn lại ai cũng tự chạy đủ chuỗi session của mình, không làm hộ, không chép mã của nhau. Xem phần 9.

---

## 1. Hiện trạng dự án (đã xem ngày 21/12/2026)

Repo: `E:\BTLDHMT\btldhmt` (git, nhánh `main`, remote GitHub `thinhtq542005/btldhmt`).

```
btldhmt/
├─ .gitignore
├─ plan.md                                  ← file này
└─ btl_thinh_khuyen_tuyen/
   ├─ btl_thinh_khuyen_tuyen.slnx           ← chỉ có 1 project
   └─ btl_thinh_khuyen_tuyen/               ← project WPF rỗng (App + MainWindow trắng)
      ├─ btl_thinh_khuyen_tuyen.csproj      ← net8.0-windows, UseWPF, Nullable=enable
      ├─ App.xaml, MainWindow.xaml(.cs)
      └─ tai_lieu/                          ← tài liệu và bài lab của lớp (KHÔNG ĐƯỢC ĐỘNG VÀO)
```

**Hai phát hiện quan trọng**

- **Rủi ro build:** `tai_lieu/` nằm *trong* thư mục project và chứa hàng chục file `.cs`/`.xaml` của các bài lab. Project kiểu SDK mặc định biên dịch mọi `**/*.cs`, `**/*.xaml`, nên rất có thể build sẽ lỗi (trùng class, nhiều `Program.cs`...). Session S0 xử lý bằng cách loại trừ thư mục này trong csproj, không di chuyển file.
- **Có sẵn bộ mẫu của giảng viên đã chạy hoàn chỉnh** tại
  `tai_lieu/ThucHanh_DHMT_2026/Buoi12_14_MiniProject3D/` (Core + App + Tests + JSON mẫu). Nó đã có:

| Cần cho đề | Đã có trong bộ mẫu | Chỗ nào |
|---|---|---|
| Lớp OOP `Node`, `Story`, `GridSystem`, `StructuralElement`, `Column`, `Beam`, `Slab`, `ISection`, `RectSection` | Có | `Core/Model/*.cs` |
| Sinh khối đùn tiết diện, lưới tam giác, ear clipping | Có | `Core/Geometry/Extruder.cs`, `MeshData.cs`, `EarClipper.cs` |
| Camera orbit/pan/zoom về điểm, zoom extents, persp/ortho, Plan/Elevation, tia từ pixel, chiếu điểm | Có | `Core/Interaction/OrbitCamera.cs` |
| Giao tia–tam giác (Möller–Trumbore), tia–AABB, bắt điểm lưới, chọn Window/Crossing bằng hộp bao | Có | `Core/Interaction/Picking.cs` |
| Undo/Redo, công cụ vẽ cột/dầm/sàn, cửa sổ chính, bảng thuộc tính | Có | `Core/Commands`, `App/Tools.cs`, `MainWindow.*` |
| Dựng cảnh WPF: ánh sáng, vật liệu, thứ tự vẽ trong suốt, tô sáng | Có | `App/SceneBuilder.cs` |

- **Còn thiếu so với đề (đây là phần phải tự làm):** nhà 3 tầng 3×4 nhịp có sàn; **dữ liệu chuyển vị, biến dạng theo Slider và tô dải màu (minh họa đặc trưng bắt buộc của Đề 1)**; mặt bằng 2D đồng bộ với 3D; Set Limits; chế độ Wireframe/Extrude; chọn Crossing chính xác; marker bắt điểm.

**Cách dùng bộ mẫu (cần khai báo trung thực):** đây là tài liệu của giảng viên. Mỗi file sao chép phải ghi dòng `// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải; đã chỉnh: ...`, và phải ghi vào `AI_LOG.md`. Người nộp phải giải thích được từng hàm khi vấn đáp. Với nhóm 3 người: phần mô hình ETABS, Chương 1 và sơ đồ tổng thể là chung; **mã, ảnh, số đo, báo cáo là của riêng mỗi người**, không trao đổi file mã hoàn chỉnh cho nhau.

---

## 2. Quy ước chung

- Công nghệ: .NET 8 (giữ nguyên `net8.0-windows` của project có sẵn), WPF, **không thêm gói NuGet** (phải chạy khi không có Internet). Không dùng HelixToolkit, không dùng `VisualTreeHelper.HitTest` làm cách chọn chính.
- Cấu trúc đích:
  ```
  btl_thinh_khuyen_tuyen/
  ├─ btl_thinh_khuyen_tuyen.slnx
  ├─ btl_thinh_khuyen_tuyen/            ← App (WPF)
  ├─ btl_thinh_khuyen_tuyen.Core/       ← lớp thư viện net8.0, KHÔNG tham chiếu WPF
  └─ btl_thinh_khuyen_tuyen.Tests/      ← console kiểm thử logic của Core
  ```
- **Quy tắc kiến trúc:** mọi logic không cần WPF (toán, mô hình, chuyển vị, bảng màu, chọn, bắt điểm, giới hạn hiển thị) nằm trong Core, để kiểm thử được. App chỉ hiển thị và nhận sự kiện.
- Hệ tọa độ: tay phải, Z hướng lên, đơn vị **mét**. Chuyển vị lưu bằng mét; hiển thị mm.
- Mô hình chuẩn (khớp mô hình ETABS của nhóm): lưới X = 0, 6, 12, 18 m (3 nhịp, nhãn 1–4); lưới Y = 0, 5, 10, 15, 20 m (4 nhịp, nhãn A–E); 3 tầng cao độ 3,6 / 7,2 / 10,8 m; cột 300×300, dầm 220×450, sàn dày 120 mm.
- **Số liệu đúng (dùng làm test):** 60 cột, 93 dầm, 36 sàn, 80 nút; tổng thể tích ≈ 199,53 m³ (cột 19,44 + dầm 50,49 + sàn 129,6, tính tay).
- Bình luận bằng tiếng Việt, tên lớp và hàm bằng tiếng Anh như bộ mẫu.
- Dữ liệu chuyển vị thật: nếu có, đặt ở `btl_thinh_khuyen_tuyen/Data/chuyenvi.csv` (xuất từ ETABS, đơn vị N, m, cột `X,Y,Z,Ux,Uy,Uz`). Chưa có thì dùng dữ liệu giả lập và **ghi rõ "giả lập" trên giao diện và trong báo cáo**.

---

## 3. Bảng tiến độ

Ưu tiên: **P0** = bắt buộc, mất điểm nặng nếu thiếu · **P1** = nên có · ước lượng ~ thời gian một session.
**Mỗi người tự cập nhật cột "Trạng thái" trong bản `plan.md` trên nhánh của mình** (S0 là việc chung của TV1 trên `main`).

| Session | Chức năng | Mã đề | Ưu tiên | ~Thời gian | Phụ thuộc | Trạng thái |
|:-:|---|:-:|:-:|:-:|---|:-:|
| S0 | Dọn build, dựng Core + Tests, khung App | – | P0 | 40' | – | XONG – Core/Tests đã build, App WPF chưa build |
| S1 | Nhà 3 tầng 3×4 + hiển thị 3D | A-1 | P0 | 50' | S0 | CHƯA |
| S2 | Biến dạng khung phẳng theo Slider | DT1 | P0 | 55' | S1 | CHƯA |
| S3 | Tô dải màu chuyển vị + thang màu | DT2 | P0 | 55' | S2 | CHƯA |
| S4 | Nhấp chọn, tô sáng, bảng thuộc tính | D-1, D-2 | P0 | 45' | S1 | CHƯA |
| S5 | Camera: orbit quanh điểm chọn, zoom con trỏ, zoom extents, persp/ortho | C-1…C-4 | P0 | 50' | S4 | CHƯA |
| S6 | Mặt bằng 2D và đồng bộ 2D/3D khi đổi B×H | A-2 | P0 | 60' | S1 | CHƯA |
| S7 | Khung chọn Window / Crossing | D-3 | P0 | 45' | S4, S5 | CHƯA |
| S8 | Bắt điểm nút lưới + vẽ dầm | D-4 | P0 (vẽ dầm: P1) | 50' | S6 | CHƯA |
| S9 | Set Limits + chế độ Wireframe/Extrude | C-ext, B | P1 | 45' | S1, S2 | CHƯA |
| S10 | Hoàn thiện mã, kiểm thử, Release offline | – | P0 | 40' | S1–S8 | CHƯA |
| S11 | Báo cáo Chương 2–4 | – | P0 | 70' | S10 | CHƯA |
| S12 | Sơ đồ `.drawio` | – | P0 | 35' | S10 | CHƯA |
| S13 | Nhật ký AI, nghiệm thu, đóng gói | – | P0 | 35' | tất cả | CHƯA |

Tổng khoảng 10 giờ nối tiếp, chưa tính thời gian build và kiểm tay giữa các session. **Thứ tự làm đã sắp theo rủi ro:** S2 và S3 (phần đặc trưng của đề) đứng trước camera và chọn.
**Nếu thiếu giờ, cắt theo thứ tự:** S9 → phần "vẽ dầm" của S8 (giữ bắt điểm) → tính năng phụ trong S6. **Không bao giờ cắt:** S1, S2, S3, S4, S6, S7, phần bắt điểm của S8, S10, S11, S13.

---

## 4. Các session – nhóm mã nguồn

### S0 – Dọn build, dựng Core + Tests, khung App
**Người làm: TV1, trên `main`, làm đầu tiên** (phần 9.2). TV2 và TV3 bắt đầu S1 sau khi S0 đã push.
**Mục tiêu:** solution 3 project build xanh, chạy ra cửa sổ trống; có sẵn các lớp lõi sao chép từ bộ mẫu.
**Đọc:** `btl_thinh_khuyen_tuyen.csproj`, `.slnx`, `App.xaml`, `.gitignore`; trong bộ mẫu: `MiniProject3D.Core/**/*.cs`, `MiniProject3D.Core.csproj`, `MiniProject3D.App.csproj`.
**Làm:**
1. Sửa `btl_thinh_khuyen_tuyen.csproj`: thêm loại trừ `tai_lieu` cho `Compile`, `Page`, `ApplicationDefinition`, `EmbeddedResource`, `None` (`Remove="tai_lieu\**"`); đổi `Nullable` thành `disable` cho khớp mã mẫu; thêm tham chiếu tới Core.
2. Tạo `btl_thinh_khuyen_tuyen.Core` (net8.0, WPF-free, `Nullable=disable`, `ImplicitUsings=enable`) và `btl_thinh_khuyen_tuyen.Tests` (console, tham chiếu Core). Thêm cả hai vào `.slnx`.
3. **Sao chép** (đổi namespace thành `EtabsMini.Core` và `EtabsMini.Core.Interaction`) các file: `Geometry/{Vec3,MeshData,Extruder,EarClipper}.cs`, `Model/{Elements,Sections,StructuralModel}.cs`, `Commands/Commands.cs`, `Interaction/{OrbitCamera,Picking}.cs`. **Bỏ qua** `IO/` (lưu JSON, xuất glTF không thuộc đề này).
4. Thêm vào `App.xaml` các resource màu mà `MainWindow.xaml` mẫu dùng (ví dụ `Brush.Surface`).
5. Mỗi file sao chép: thêm dòng nguồn và dòng `AI-assisted`.
**Xong khi:** (người dùng) *Build Solution* 0 lỗi; chạy `Tests` in "ĐẠT" (có thể chỉ cần 1 test đơn giản về `Vec3`); chạy App ra cửa sổ trống.
**Đầu ra:** 2 project mới, csproj sửa, Core đã chép.
**Không làm:** viết giao diện, dựng mô hình nhà.

### S1 – Nhà 3 tầng 3×4 + hiển thị 3D (A-1)
**Mục tiêu:** thấy khung nhà đúng số liệu ở 3D, xoay/zoom được bằng điều hướng cơ bản.
**Đọc:** `Core/Model/*`, mẫu `App/SceneBuilder.cs`, `App/MainWindow.xaml(.cs)`.
**Làm:**
1. Core: `ModelFactory.CreateHouse3x4()` dùng `BuildFrameFromGrid` theo thông số mục 2, và hàm `AddSlabs(thickness)` tạo **1 sàn cho mỗi ô lưới** (12 ô × 3 tầng = 36; mặt trên sàn ở cao độ tầng).
2. Core: `ModelSummary` (đếm cột/dầm/sàn/nút, tổng thể tích).
3. App: chép và chỉnh `SceneBuilder`; `MainWindow` có một vùng 3D (ghi chú: S6 sẽ thêm 2D bên cạnh nên chừa `Grid` 2 cột) + cột phải để sau này đặt bảng thuộc tính; chép điều hướng cơ bản của mẫu (chuột giữa xoay, Shift+giữa dời, lăn chuột zoom) và nút Zoom Extents.
4. Test: số lượng 60/93/36/80 nút; tổng thể tích ≈ 199,53 (sai số 0,01); mọi lưới `CountWindingMismatch() == 0`, `SignedVolume()` dương.
**Xong khi:** App hiện khung 3 tầng có sàn trong suốt, thanh trạng thái "60 cột, 93 dầm, 36 sàn – 80 nút"; test ĐẠT.
**Lưu ý kỹ thuật:** cột trong mẫu có chiều **B theo trục Y toàn cục và H theo trục X**; ghi lại vì S6 phải vẽ 2D cho khớp.

### S2 – Biến dạng khung phẳng theo Slider (DT1) ★ minh họa đặc trưng bắt buộc
**Mục tiêu:** chọn một khung phẳng, kéo Slider k từ 0 đến 200, hình biến dạng cập nhật tức thì.
**Đọc:** `Core/Model/StructuralModel.cs`, `Core/Geometry/Extruder.cs`, `App/SceneBuilder.cs`; nếu có thì `Data/chuyenvi.csv`.
**Làm:**
1. Core: `DisplacementField` giữ `Dictionary<int, Vec3>` theo `Node.Id`; `FromCsv(path, model)` ghép nút theo tọa độ (dung sai 1 mm), báo lỗi rõ khi không khớp; `Synthetic(model)` sinh dữ liệu giả lập (chuyển vị ngang tăng theo bậc hai của cao độ, co ngắn cột nhỏ) và gắn cờ `IsSynthetic`.
2. Core: `FramePlane` chọn khung phẳng: trục chữ A–E (mặt phẳng y = const) chứa 4 cột và 3 dầm mỗi tầng, hoặc trục số 1–4 (x = const).
3. Công thức: `P_display = P0 + k · u`. Core: `Deform(node, k)`.
4. App: chế độ "Biến dạng": ẩn khối đặc, vẽ **khung gốc nét mờ** (xám) và **khung biến dạng** (đỏ). Cạnh vẽ bằng các thanh vuông nhỏ (~6 cm) bằng `Extruder.Extrude` giữa hai nút (WPF không có chế độ line 3D). Thêm `Slider` 0–200, `ComboBox` chọn khung, ô chọn "hiện khung gốc", nhãn dữ liệu "giả lập / ETABS".
5. Test Core: k = 0 trả đúng `P0`; k = 100 trả `P0 + 100·u`; đọc CSV hỏng thì ném lỗi rõ ràng.
**Xong khi:** (tay) kéo Slider mượt; k = 0 hai khung trùng nhau; k lớn thấy rõ khung nghiêng; đổi khung A→E hình đổi theo.
**Không làm:** tô màu (S3).

### S3 – Tô dải màu chuyển vị + thang màu (DT2) ★
**Mục tiêu:** khung biến dạng tô màu theo |u| (xanh dương → xanh lục → vàng → đỏ), có thang chú giải min/max.
**Đọc:** code S2.
**Làm:**
1. Core: `ColorMap.Rainbow(t)` với `t` trong [0, 1], 4 mốc cách đều (xanh dương, xanh lục, vàng, đỏ); `t` ngoài khoảng thì kẹp lại.
2. Core: `t = (|u| − min) / (max − min)`, trong đó min/max lấy trên khung đang hiển thị; xử lý max = min (tránh chia 0).
3. Core: `VertexT(mesh, I, J, tI, tJ)`: với mỗi đỉnh của lưới đùn giữa hai nút, tính tham số `s = dot(P − I, J − I) / |J − I|²` (kẹp 0..1) rồi `t = tI + s·(tJ − tI)`. Cách này **không cần sửa `Extruder`**.
4. App: gán `MeshGeometry3D.TextureCoordinates = new Point(t, 0.5)`; vật liệu dùng `LinearGradientBrush` (`StartPoint 0,0`, `EndPoint 1,0`) với đúng 4 mốc của `ColorMap`. Thử `EmissiveMaterial` (hoặc cộng thêm) để màu không bị ánh sáng làm sẫm; nếu màu sai thì thử đổi `MappingMode`.
5. Thang màu: một `Rectangle` cùng gradient kèm nhãn min/max (mm) và đơn vị.
6. **Màu theo giá trị thật, không theo k:** kéo Slider không được làm đổi màu.
7. Test Core: `Rainbow(0)` xanh dương, `Rainbow(1)` đỏ; `VertexT` cho đúng `tI` ở đỉnh vòng I và `tJ` ở vòng J.
**Xong khi:** (tay) chân cột xanh dương, đỉnh cột và tầng trên đỏ; thang màu min/max khớp giá trị lớn nhất trong dữ liệu; k đổi mà màu không đổi.
**Ghi chú báo cáo:** nội suy tuyến tính theo đỉnh trên cạnh, tương đương tô Gouraud; ETABS nội suy theo nút lưới phần tử hữu hạn (suy luận, ghi rõ).
**Chia nhỏ thanh:** chỉ cần nếu muốn thể hiện võng dầm bằng hàm Hermite (P1); không bắt buộc.

### S4 – Nhấp chọn, tô sáng, bảng thuộc tính (D-1, D-2)
**Mục tiêu:** nhấp vào cột/dầm/sàn thì được chọn, tô sáng, hiện thuộc tính.
**Đọc:** mẫu `Core/Interaction/Picking.cs`, `App/MainWindow.xaml.cs` (phần chuột, `ShowProperties`).
**Làm:**
1. Dùng `Picking.PickElement` (tia → hộp bao → Möller–Trumbore), **không dùng** `VisualTreeHelper.HitTest`. (Khác file kế hoạch cũ vì đề hỏi cơ chế bắn tia và giao tia–lưới tam giác.)
2. Tô sáng bằng `EmissiveMaterial` (lớp phát sáng) như `SceneBuilder.Highlight`; Ctrl + click để thêm/bớt; Esc bỏ chọn.
3. Bảng thuộc tính: tên, loại, tiết diện B×H, vật liệu, chiều dài/diện tích, thể tích, khối lượng, **chuyển vị lớn nhất** (từ `DisplacementField`; sàn lấy theo các nút ở góc, thiếu thì hiện "—"). `ListBox` danh sách cấu kiện đồng bộ với chọn.
4. Chỉ hoạt động ở chế độ "Mô hình" (không phải chế độ Biến dạng).
5. Test Core: tia thẳng đứng từ trên xuống qua tâm một cột trúng đúng cột đó; tia ngoài khung không trúng gì; tia song song mặt tam giác không gây lỗi.
**Xong khi:** (tay) nhấp chọn đúng cấu kiện ở phía trước; chồng nhau thì chọn cái gần camera.

### S5 – Camera: orbit quanh điểm chọn, zoom về con trỏ, zoom extents, persp/ortho (C-1…C-4)
**Mục tiêu:** bốn cơ chế camera hoạt động đúng và kiểm chứng được bằng số.
**Đọc:** `Core/Interaction/OrbitCamera.cs`, phần camera của `MainWindow`.
**Làm:**
1. **C-1:** thêm `SetTargetKeepEye(Vec3 newTarget)` (đổi tâm xoay mà **không làm nhảy hình**: giữ nguyên `Eye`, tính lại `R`, `Theta`, `Phi` từ vector `Eye − newTarget`). Khi có chọn, tâm xoay là tâm hộp bao của phần được chọn; không chọn thì là tâm mô hình.
2. **C-2:** zoom về điểm dưới con trỏ, ưu tiên điểm trúng cấu kiện (`PickElement` rồi tính điểm trên tia), không trúng thì dùng mặt phẳng tầng. `ZoomAt` là phép vị tự tâm p nên điểm p đứng yên trên màn hình.
3. **C-3:** zoom extents: `d = R_bao / sin(FOV_nhỏ / 2)` như mẫu; kiểm tra nhiều góc nhìn.
4. **C-4:** nút "Phối cảnh / Song song" giữ nguyên cỡ hiển thị khi đổi (`OrthoWidth = 2·R·TanHalf`); các nút Plan / Elevation / 3D.
5. Test Core: sau `SetTargetKeepEye`, `Eye` không đổi (sai số 1e-9) và `Orbit` giữ khoảng cách tới tâm mới; `ZoomAt` giữ nguyên tọa độ màn hình của p (sai số < 1 px, cả persp lẫn ortho); sau `ZoomExtents` cả 8 góc hộp bao nằm trong khung ở ít nhất 5 góc nhìn.
**Xong khi:** (tay) xoay quanh cột đang chọn mà cột đứng yên giữa màn hình; lăn chuột ở góc màn hình thì điểm đó không trôi.

### S6 – Mặt bằng 2D và đồng bộ 2D/3D (A-2)
**Mục tiêu:** đổi B×H một lần thì **cả mặt bằng 2D lẫn 3D cùng cập nhật**.
**Đọc:** `StructuralModel` (sự kiện), `Commands.cs`; tham khảo kỹ thuật vẽ `OnRender` ở `tai_lieu/ThucHanh_DHMT_2026/Buoi05_TH1_BanVe2D/DrawingView.cs` (chỉ đọc).
**Làm:**
1. `PlanView : FrameworkElement` vẽ bằng `OnRender`: lưới trục nét chấm-gạch, **bong bóng nhãn** (X: 1–4, Y: A–E), sàn tô nhạt, dầm theo bề rộng B, cột là hình chữ nhật. **Cột phải khớp 3D: B theo trục Y, H theo trục X.** Phép biến đổi thế giới ↔ màn hình đặt trong Core (`PlanMapper`) để test.
2. Hộp chọn tầng: mặt bằng tầng k hiện dầm và sàn ở cao độ tầng đó, cột có nút đầu trên ở tầng đó (theo cách Plan View của ETABS: hiện đối tượng theo cao độ tầng, không phải mặt phẳng cắt).
3. Bố cục: 2D bên trái, 3D bên phải, có `GridSplitter`.
4. Panel "Tiết diện": nhập B, H (mm) cho **mọi cột** hoặc **mọi dầm**, nút Áp dụng → `BatchCommand` gồm nhiều `ChangeSectionCommand`. Thêm cơ chế **gom sự kiện** (một sự kiện `ModelChanged` cho cả lô) để không vẽ lại 60 lần. Undo/Redo hoạt động.
5. Test Core: sau Áp dụng cột 400×500, mọi cột có `Section` đúng; thể tích tổng thay đổi đúng theo tính tay; một sự kiện gom được phát đúng 1 lần.
**Xong khi:** (tay) đổi cột thành 400×500, hình chữ nhật cột ở 2D to ra đúng chiều và khối cột ở 3D cũng đổi; Ctrl+Z hoàn tác cả hai.

### S7 – Khung chọn Window / Crossing (D-3)
**Mục tiêu:** kéo trái→phải = Window; phải→trái = Crossing; kết quả khác nhau đúng.
**Đọc:** mẫu `Picking.InSelectionBox`, phần `View_MouseMove/Up`.
**Làm:**
1. Khung nét liền xanh dương khi Window, nét đứt xanh lá khi Crossing (như mẫu); chọn trên cả 3D và 2D.
2. Core `SelectionBox`: **Window** = mọi đỉnh (hoặc 8 góc hộp bao) sau khi chiếu nằm trong khung. **Crossing** chính xác hơn mẫu: với dầm/cột, đoạn I–J đã chiếu **giao hoặc nằm trong** khung (Liang–Barsky hoặc Cohen–Sutherland), hoặc có đỉnh mặt cắt nằm trong khung; với sàn, đa giác mặt trên đã chiếu giao khung (hộp bao 2D được chấp nhận).
3. Điểm nằm sau camera xử lý an toàn (không ném lỗi, không chọn nhầm).
4. Thanh trạng thái hiện "Window: n cấu kiện" / "Crossing: n cấu kiện".
5. Test Core (camera Plan, trực giao): khung phủ một nửa dầm → Window không chọn, Crossing chọn; phủ trọn → cả hai chọn; ngoài hẳn → cả hai không chọn; khung chỉ lướt qua góc hộp bao nhưng không chạm đoạn tim → Crossing mới (chính xác) không chọn.
**Xong khi:** (tay) cùng một vùng quét, hai chiều kéo cho hai số lượng khác nhau; ghi lại 2 số này để so với ETABS trong báo cáo.

### S8 – Bắt điểm nút lưới + vẽ dầm (D-4)
**Mục tiêu:** rê chuột gần giao điểm lưới thì nhảy vào đúng nút, có marker và tọa độ; vẽ dầm giữa hai nút bắt được.
**Đọc:** `Picking.SnapToGrid`, `App/Tools.cs` (`BeamTool`), `PlanView` của S6.
**Làm:**
1. Làm trên `PlanView` (2D): đổi con trỏ sang tọa độ thế giới; ngưỡng **15 px** đổi ra mét theo tỷ lệ hiện tại; gọi `SnapToGrid`.
2. Marker: ô vuông đỏ tại điểm bắt + nhãn `(X, Y)`; khi không bắt thì không hiện.
3. **P1 – Vẽ dầm:** công cụ "Vẽ dầm": click điểm đầu, click điểm cuối (đều đã bắt), có đường cao su (rubber band); thêm bằng `AddElementCommand` ở cao độ tầng đang chọn; **dầm mới hiện ngay ở 3D** (chứng minh đồng bộ); Esc hủy; Undo được.
4. Ghi chú để báo cáo: ETABS chọn điểm bắt theo **thứ tự ưu tiên loại điểm** (nút/giao điểm lưới trước, rồi đầu mút và trung điểm, giao điểm, vuông góc, đường, lưới mịn; phím N để đổi ứng viên), còn chương trình này chọn theo **khoảng cách gần nhất**.
5. Test Core: cách giao điểm 10 px → bắt; cách 20 px → không bắt; luôn bắt về giao điểm gần nhất khi có nhiều ứng viên.
**Xong khi:** (tay) thấy marker nhảy vào nút; vẽ được một dầm giữa hai nút lưới và thấy nó ở 3D.

### S9 – Set Limits + chế độ Wireframe/Extrude (P1)
**Mục tiêu:** mô phỏng *Set Limits* của ETABS và chuyển đổi hiển thị.
**Làm:**
1. Core `ViewLimits`: giới hạn theo tầng (tầng trên, tầng dưới) và X, Y tùy chọn; hộp "bỏ qua giới hạn". **Quy tắc đúng theo tài liệu CSI:** chỉ hiển thị đối tượng nằm **hoàn toàn** trong giới hạn; lưới trục không bị ảnh hưởng; đây là **lọc theo đối tượng, không phải cắt hình học**. Dùng **đường tim** (tọa độ nút; sàn dùng cao độ của nó) chứ không dùng hộp bao của mesh, vì dầm có mesh thấp hơn cao độ tầng.
2. App: thanh trượt hoặc hai ComboBox tầng; ẩn/hiện bằng cách đổi `Visibility`/dựng lại.
3. Chế độ hiển thị: *Extrude Shaded* (khối đặc, như hiện tại) và *Wireframe* (đường tim bằng thanh mảnh, sàn chỉ vẽ biên).
4. Test Core: giới hạn tầng 1: cột tầng 1 hiện, cột tầng 2 ẩn, dầm ở cao độ tầng 1 hiện; giới hạn tầng 2 (3,6–7,2): dầm tầng 2 hiện dù mesh nằm dưới 3,6.
**Xong khi:** (tay) đặt giới hạn thì phần tử vắt qua ranh giới biến mất cả thanh (không bị cắt đôi).

### S10 – Hoàn thiện mã, kiểm thử, Release offline
**Làm:**
1. Kiểm tra mọi file `.cs`/`.xaml` có đủ phần chú thích đầu file (học phần, giảng viên, sinh viên, nguồn, `AI-assisted`).
2. Chạy toàn bộ Tests; sửa các test hỏng; dọn cảnh báo build.
3. Tạo `CO_CHE_HAM.md`: bảng "cơ chế → file → hàm → giải thích 1 câu" cho DT1, DT2, A-1, A-2, C-1…C-4, D-1…D-4 (dùng để ôn vấn đáp).
4. Viết `README_ChayThu.md` ngắn: cách mở, cách chạy, thao tác chính.
5. Hướng dẫn người dùng: build `Release`, **tắt mạng**, chạy file `.exe` từ `bin/Release/net8.0-windows`; chép solution sang thư mục khác, xóa `bin`, `obj`, `.vs`, build lại từ đầu.
**Xong khi:** (tay) build Release 0 lỗi; chạy offline đủ 12 chức năng bắt buộc; Tests toàn ĐẠT.

---

## 5. Các session – nhóm tài liệu

Các session này cần **đầu vào do người dùng cung cấp**. Thiếu thì ghi rõ "[CHƯA KIỂM CHỨNG]", **không bịa ảnh, số đo, hay quan sát ETABS**.

### S11 – Báo cáo Chương 2–4 (5–8 trang)
**Đầu vào (đính kèm khi mở session):** `01_TongHop_YeuCau_BTL_De1_ETABS.md` (danh sách 31 câu hỏi A1…F6 và quy tắc), các phiếu khảo sát ETABS, ảnh chụp, bảng đo hiệu năng 5–40 tầng; `CO_CHE_HAM.md`; ảnh chụp chương trình.
**Làm:** Chương 2 (A–F, mỗi khẳng định gắn **[Dữ kiện]** hoặc **[Suy luận]** kèm căn cứ), Chương 3 (sơ đồ lớp, công thức, ảnh các trạng thái chương trình), Chương 4 (ánh xạ ETABS và chương trình lên đường ống đồ họa: Application → Geometry → Rasterization).
**Công thức phải có:** `P = P0 + k·u`; `t = (|u| − min)/(max − min)`; đỉnh đùn `P_I + s·(P_J − P_I) ± (B/2)·e₃ ± (H/2)·e₂`; zoom extents `d = R / sin(FOV/2)`; giao tia–tam giác Möller–Trumbore; cắt đoạn–khung của Crossing.
**Đầu ra:** `.md` hoặc `.docx` để người dùng ghép vào báo cáo cuối. Mọi nguồn trích dẫn phải mở được; nguồn nào không kiểm chứng được thì bỏ.

### S12 – Sơ đồ `.drawio`
**Đầu vào:** mã đã hoàn thành; mẫu `tai_lieu/.../Buoi12_14_MiniProject3D/MiniProject3D_ClassDiagram.drawio`.
**Làm:** (a) sơ đồ chi tiết cá nhân: đường ống đồ họa từ phần tử thanh đến pixel, chuỗi sự kiện chọn/bắt điểm, sơ đồ lớp thực tế của mã; khối suy luận vẽ viền nét đứt; (b) kiểm tra lại sơ đồ tổng thể chung của nhóm. Người dùng tự xuất PNG từ diagrams.net để chèn báo cáo.

### S13 – Nhật ký AI, nghiệm thu, đóng gói
**Làm:** gộp `AI_LOG.md` thành bảng 6 cột của đề kèm các prompt chính; đối chiếu với các dòng `// AI-assisted` trong mã (không khớp thì sửa cột "Đã kiểm chứng/sửa gì" cho trung thực, **người dùng tự điền phần đã sửa thật**); chạy danh sách kiểm tra phần 8; hướng dẫn tạo `MSSV_HoTen_De1.zip`.

---

## 6. Mẫu dùng chung

**Prompt mở một session mới**
```
Tôi là TV<n>, đang làm trên nhánh tv<n>.
Đọc E:\BTLDHMT\btldhmt\plan.md (phần 0–3, phần 9 và mục "Session Sx").
Làm đúng Session Sx, không làm việc của session khác.
Khi xong: điền khối bàn giao, thêm dòng AI_LOG.md, ghi header AI-assisted, đổi trạng thái trong bảng, rồi dừng.
```

**Dòng đầu mỗi file mã**
```csharp
// Học phần: Đồ họa máy tính – NCM Tin học Xây dựng, HUCE | Giảng viên: ThS. Nguyễn Văn Hải
// Sinh viên: <Họ tên> – MSSV: <MSSV> – Lớp: <Lớp> | Đề 1: ETABS
// Nguồn (nếu sao chép): Lab 12–14 của giảng viên; đã chỉnh: <...>
// AI-assisted: Claude, <ngày>, <phần do AI sinh>, <phần đã sửa>
```

**`AI_LOG.md` (đúng 6 cột của đề)**
| Ngày | Công cụ | Mục đích | Câu hỏi chính (tóm tắt) | Kết quả dùng vào đâu | Đã kiểm chứng/sửa gì |
|---|---|---|---|---|---|

Quy tắc ghi: cột cuối chỉ ghi điều **thực sự đã làm** (đã build, đã chạy test, đã đối chiếu tài liệu nào). Chưa làm thì để trống để người dùng điền.

---

## 7. Nhật ký bàn giao (mỗi session điền một khối khi kết thúc)

```
### Sx – <tên chức năng> – <ngày giờ>
- Đã làm:
- File thêm/sửa:
- Cách kiểm tra (nói rõ: đã build / chưa build; test nào ĐẠT):
- Vấn đề tồn đọng:
- Session kế tiếp: S<y>
```

### S0 – Dọn build, dựng Core + Tests, khung App – 21/12/2026 (TV1, trên `main`)
- Đã làm:
  - Loại `tai_lieu/` khỏi build của App (khối `Remove` trong csproj), đổi `Nullable` sang `disable`, thêm tham chiếu tới Core.
  - Tạo `btl_thinh_khuyen_tuyen.Core` (net8.0, không WPF) và `btl_thinh_khuyen_tuyen.Tests` (console); thêm cả hai vào `.slnx`.
  - Chép 10 file lõi từ bộ mẫu Lab 12–14 (Geometry 4, Model 3, Commands 1, Interaction 2), đổi namespace sang `EtabsMini.Core` / `EtabsMini.Core.Interaction`, thêm dòng `Nguồn` và `AI-assisted`. Không chép thư mục `IO/`.
  - Chép chương trình kiểm thử của giảng viên sang Tests, cắt phần JSON/glTF vì chưa có `IO/`.
  - Chép phần Resources (màu, kiểu nút) vào `App.xaml`. `MainWindow` giữ nguyên (cửa sổ trống).
  - Tạo `AI_LOG.md` (cạnh `.slnx`) với dòng đầu tiên.
- File thêm/sửa: `btl_thinh_khuyen_tuyen.slnx`; `btl_thinh_khuyen_tuyen/{btl_thinh_khuyen_tuyen.csproj, App.xaml}`; `btl_thinh_khuyen_tuyen.Core/**` (11 file); `btl_thinh_khuyen_tuyen.Tests/**` (2 file); `AI_LOG.md`. Không đụng `tai_lieu/`.
- Cách kiểm tra:
  - **Đã chạy (sandbox Linux của AI, .NET SDK 8.0.134, restore offline):** build Release Core và Tests: 0 lỗi, 0 cảnh báo; chạy Tests: **36 đạt, 0 lỗi**.
  - **Đã kiểm gián tiếp:** khối loại trừ `tai_lieu`, bằng một project giả lập không WPF trên bản sao 16 file của `tai_lieu`: không có khối `Remove` thì 14 file `.cs` của `tai_lieu` lọt vào `Compile`; có khối đó thì 0. Đây chưa phải build thật trên toàn bộ 583 file.
  - **Chưa chạy:** build project App (WPF) và mở `.slnx` trong Visual Studio. Sandbox không có WindowsDesktop SDK và không tải được NuGet. **Người dùng phải Build Solution trong Visual Studio.**
- Vấn đề tồn đọng:
  - Chạy Build Solution và F5 trong Visual Studio; nếu có lỗi thì dán nguyên văn vào đây.
  - Sinh viên tự điền cột cuối của dòng S0 trong `AI_LOG.md` và tự đọc, giải thích được các lớp đã chép.
  - Các file Core chưa có dòng "Sinh viên: họ tên – MSSV" vì là mã của giảng viên; file tự viết từ S1 phải có.
  - Chưa chép `IO/` (JSON, glTF); đề không yêu cầu nên chỉ chép nếu cần.
- Session kế tiếp: S1

---

## 8. Việc làm tay song song (không cần session)

Phần này người dùng tự làm trên ETABS, chi tiết xem các file 01, 02, 03 đã được tạo trước.
- **Trước S2:** xuất bảng chuyển vị nút từ ETABS (Joint Displacements, đơn vị N–m) ra `Data/chuyenvi.csv`; chưa có thì S2 dùng dữ liệu giả lập.
- **Trước S11:** hoàn tất ảnh chụp và phiếu khảo sát cho 31 mục A1–F6, và bảng đo 5–40 tầng.
- **Trước S13:** quay video 3–5 phút (ETABS rồi chương trình WPF), xuất PDF báo cáo.
- **Danh sách kiểm tra nộp bài:** `MSSV_HoTen_De1.zip` gồm báo cáo PDF (Chương 1 ≤ 2 trang, Chương 2–4 từ 5 đến 8 trang, phụ lục nhật ký AI), 2 file `.drawio`, solution Visual Studio đã xóa `bin`/`obj`/`.vs` và build lại được, video `.mp4`.
- **Vấn đáp 7–10 phút, không dùng AI:** ôn bằng `CO_CHE_HAM.md`; tập sửa nhỏ như đổi thang màu 4 màu thành 2 màu, đổi ngưỡng bắt điểm 15 px, đổi màu tô sáng.

---

## 9. Phân công 3 thành viên và quy trình Git

### 9.1 Vì sao không chia kiểu "mỗi người một chức năng rồi ghép lại"

Đề bài (mục "Thực hiện chung / Thực hiện và nộp cá nhân") quy định:
- Điểm là **điểm cá nhân**. Các thành viên được dùng chung mô hình thử, nhưng **báo cáo, ảnh chụp, số liệu đo và chương trình minh họa do từng sinh viên tự thực hiện và nộp riêng**.
- Bài sao chép báo cáo, ảnh chụp hoặc mã của thành viên khác bị xử lý theo quy chế; mã không giải thích được bị trừ toàn bộ điểm tiêu chí liên quan.
- Mỗi sinh viên đều phải nộp chương trình có minh họa đặc trưng (DT1, DT2) cộng ít nhất 3 chủ đề.

Nếu TV1 làm S2 còn TV2 làm S3 rồi ghép, TV2 sẽ nộp mã mình không viết và không giải thích được lúc vấn đáp. Vì vậy chia **hai lớp**: lớp chung (đề cho phép) chia cho 3 người; lớp cá nhân mỗi người tự chạy đủ chuỗi session.

### 9.2 Lớp 1 – Việc chung: chia cho 3 người, commit lên `main`

| Người | Việc chung | Commit vào | Phải xong trước |
|---|---|---|---|
| **TV1** | **S0** dựng khung dự án từ bộ mẫu giảng viên (mã của giảng viên, đã khai nguồn) | `main` | Mọi người bắt đầu S1 |
| **TV2** | **Mô hình ETABS chung**: dựng nhà 3 tầng 3×4 theo mục 2, chạy phân tích, xuất bảng chuyển vị nút (N–m) thành `shared/etabs/chuyenvi.csv`, kèm `shared/etabs/README.md` ghi phiên bản, đơn vị, cách xuất | `main`, thư mục `shared/etabs/` | S2 của mọi người (chưa có thì dùng dữ liệu giả lập) |
| **TV3** | **Chương 1 chung** (≤ 2 trang: phần mềm, phiên bản, loại giấy phép) và **sơ đồ tổng thể** `.drawio` chung; kiểm tra repo (xem 9.5) | `main`, thư mục `shared/chuong1/`, `shared/drawio/` | S11–S13 |

Mỗi người chỉ ghi vào thư mục của mình nên không bị xung đột khi push.

### 9.3 Lớp 2 – Việc cá nhân: mỗi người tự làm đủ, chạy song song

Mỗi người trên nhánh riêng `tv1` / `tv2` / `tv3` tự chạy **S1 → S13**: viết mã, khảo sát ETABS (ảnh tự chụp, số đo tự đo), báo cáo Chương 2–4, sơ đồ `.drawio` chi tiết, nhật ký AI, video, file zip. Việc chung của người khác (CSV, Chương 1, sơ đồ tổng thể) thì được dùng lại.

Mỗi người mở **session Claude riêng** cho chuỗi của mình, và dòng đầu prompt mở session ghi rõ "Tôi là TVn, làm trên nhánh tvn".

**Khối lượng thật:** cộng thời gian ước lượng ở phần 3 là khoảng **11 giờ phiên làm cho mỗi người** (10,5 giờ nếu bỏ S9), chưa tính build và sửa lỗi. Lớp cá nhân không chia được cho nhau, nên cách giảm tải duy nhất là cắt theo thứ tự ở phần 3 (S9 → vẽ dầm). Ba người chạy song song nên tổng thời gian không nhân ba.

### 9.4 Giảm nguy cơ ba bài giống nhau

Ba người cùng chạy một `plan.md` thì mã rất dễ giống nhau, và đó là rủi ro thật cho điểm cá nhân. Cách giảm (giảm chứ không loại bỏ được):
- Mỗi người dùng **session và prompt của chính mình**, tự ghi `AI_LOG.md`, tự đọc và giải thích được từng hàm.
- **Khác nhau có chủ ý**, gợi ý:

| | TV1 | TV2 | TV3 |
|---|---|---|---|
| Khung phẳng minh họa DT1/DT2 | trục B | trục C | trục 2 |
| Tiết diện thử ở S6 (cột B×H) | 400×500 | 350×350 | 300×600 |
| Tính năng thêm (P1) | Set Limits (S9) | Vẽ dầm (S8) | Wireframe/Extrude (S9) |
| Màu tô sáng, tên lớp phụ, ghi chú | tự chọn khác nhau | tự chọn khác nhau | tự chọn khác nhau |

- **Không gửi file mã hoàn chỉnh cho nhau.** Thấy mã của bạn thì chỉ trao đổi ý tưởng, không chép.

### 9.5 Git

**Nhánh**
- `main`: chỉ chứa phần chung (S0, `shared/`, `plan.md` gốc).
- `tv1`, `tv2`, `tv3`: bài cá nhân. **Không merge nhánh cá nhân vào nhau, không merge vào `main`.** Nộp bài = file zip làm từ nhánh của mình.
- **Không sửa `plan.md` trên `main`.** Cập nhật tiến độ (bảng phần 3, nhật ký phần 7) chỉ trên nhánh cá nhân, nên `git merge origin/main` sẽ không bị xung đột.

**Danh tính commit:** mỗi người đặt `git config` bằng **tài khoản của chính mình** trên máy của mình. Không commit hộ nhau: lịch sử commit theo từng người là bằng chứng bạn tự làm.

**Lệnh (chép dán được; chạy trong thư mục `E:\BTLDHMT\btldhmt` hoặc bản clone)**

Một lần, mỗi người:
```
git config user.name "Họ tên của bạn"
git config user.email "email-github-của-bạn"
git pull origin main
```

TV1 – S0 (trên `main`; TV2, TV3 chờ lệnh này xong):
```
git checkout main
git add -A
git commit -m "S0 [TV1]: dọn build, Core + Tests, khung App"
git push origin main
```

TV2 / TV3 – việc chung (trên `main`, chỉ thêm thư mục của mình):
```
git checkout main
git pull origin main
git add shared/etabs                      # TV3: git add shared/chuong1 shared/drawio
git commit -m "Chung [TV2]: mô hình ETABS + chuyenvi.csv"
git push origin main
```
Nếu push bị từ chối vì người khác đã push trước: `git pull --rebase origin main` rồi push lại.

Cả 3 người – tạo nhánh cá nhân, **sau khi S0 đã lên `main`**:
```
git checkout main
git pull origin main
git checkout -b tv2                       # tv1 / tv2 / tv3
git push -u origin tv2
```

Mỗi session xong (quy tắc 0.4.e):
```
git add -A
git commit -m "S3 [TV2]: tô dải màu chuyển vị"
git push
```
Chưa build được thì vẫn commit, nhưng ghi `(chưa build)` vào cuối message.

Khi `shared/` có thêm nội dung mới (ví dụ `chuyenvi.csv`), kéo về nhánh cá nhân:
```
git fetch origin
git merge origin/main
```

**Lưu ý về repo**
- `tai_lieu/` (**583 file**, gồm cả bài lab và đề bài của lớp) đã nằm trong git và đã push. Đừng sửa hay xóa, chỉ loại khỏi build (S0). `.gitignore` đã loại `obj/`, `.vs/`, `Debug/`, `Release/` (nên `bin/Debug` và `bin/Release` không bị theo dõi; thư mục `bin/` nói chung thì không có dòng riêng).
- Nếu repo GitHub đang để **Public**, các nhóm khác cùng đề (mỗi đề tối đa 3 nhóm) xem được mã của bạn. Nên chuyển sang Private (Settings → General → Danger Zone → Change visibility) và thêm 2 bạn còn lại làm Collaborator.

### 9.6 Lịch song song

| Mốc | TV1 | TV2 | TV3 |
|---|---|---|---|
| Giờ 0 (≈ 14:00) | S0 (40') rồi push `main` | Dựng và chạy mô hình ETABS chung, xuất CSV | Chương 1 + sơ đồ tổng thể; kiểm tra repo |
| Sau S0 (≈ 14:45) | Tạo nhánh `tv1`, S1 → S2 → S3 | Tạo nhánh `tv2`, S1 → S2 (dùng dữ liệu giả lập nếu chưa có CSV) | Tạo nhánh `tv3`, S1 → S2 |
| Tiếp theo | S4 → S8, S10 | S4 → S8, S10 | S4 → S8, S10 |
| 22:00 | Đóng băng mã (như file 03) | như TV1 | như TV1 |
| Sau đó | S11 → S13 | S11 → S13 | S11 → S13 |

S2 và S3 là đường găng (phần đặc trưng bắt buộc), nên lệch lịch thì cắt S9 và vẽ dầm trước, không đụng S2–S3.
