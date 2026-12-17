"""Dựng 7 phiếu thực hành Lab 10–16. Chạy: python build_phieu.py [thư mục ra]"""
import sys, os
from phieulib import Phieu, PERSONAL, SUBMIT

OUT = sys.argv[1] if len(sys.argv) > 1 else "out"
os.makedirs(OUT, exist_ok=True)


# ============================================================================ LAB 10
def lab10():
    d = Phieu("Phiếu thực hành Lab 10", "LightingLab – mô hình chiếu sáng Blinn-Phong", "Buổi 10 – Mô hình chiếu sáng")
    d.h("A. Mục tiêu")
    d.b("Nhận biết ba thành phần môi trường – khuếch tán – gương và vai trò của k_d, k_s, n.",
        "Tính tay màu tại một điểm theo Blinn-Phong (6 bước) và kiểm tra bằng chương trình.",
        "Giải thích sai khác giữa giá trị tính tay và pixel do WPF vẽ (tô bóng tại đỉnh).")
    d.h("B. Chuẩn bị")
    d.b("Mở `Buoi10_LightingLab/Lab10_LightingLab.csproj` bằng Visual Studio 2022 (hoặc project này trong `DoHoaMayTinh_ThucHanh.sln`) → F5.",
        "Tệp cần đọc: `LightingMath.cs` (công thức, không phụ thuộc WPF) và `MainWindow.xaml.cs` (dựng cảnh).",
        "Điều khiển: chuột phải kéo để xoay camera, lăn chuột để zoom, chuột trái click để chọn điểm P.")
    d.h("C. Hướng dẫn từng bước")
    d.step(1, "Quan sát ba thành phần ánh sáng")
    d.p("Bấm **Camera xiên**, tick **Hiện quả cầu**, kéo **Số ô sàn** lên 32. Lần lượt bỏ tick từng ô Môi trường / Khuếch tán / Gương và ghi nhận xét:", 0.6)
    d.table([["Chỉ bật", "Hình ảnh quan sát được", "Có phụ thuộc vị trí camera không?"],
             ["Môi trường", "", ""], ["Khuếch tán", "", ""], ["Gương", "", ""]], [3.2, 8.0, 5.0])
    d.check("chỉ bật Môi trường → quả cầu là một hình tròn phẳng một màu; chỉ thành phần Gương đổi khi xoay camera.")
    d.step(2, "Độ bóng n và hệ số k_s")
    d.p("Bật lại cả ba thành phần. Kéo thanh **n** qua 4, 16, 64, 256 và thanh **k_s** từ 0 đến 1. Trả lời: n tăng thì vệt bóng thay đổi thế nào? Vật liệu nào ứng với n nhỏ, n lớn?", 0.6)
    d.step(3, "Đèn điểm và suy giảm theo khoảng cách")
    d.p("Kéo **L.z** từ 1 đến 8: vùng sáng trên sàn rộng ra hay hẹp lại? Đặt K_c = 1, K_l = 0, K_q = 0 (không suy giảm) rồi trả về K = (1; 0,1; 0,02). "
        "Tính f_att tại d = 5 và so với dòng 6 của bảng tính.", 0.6)
    d.check("f_att = 1/(1 + 0,1·5 + 0,02·25) = 0,5.")
    d.step(4, "Lặp lại ví dụ tính tay của bài giảng")
    d.p("Bấm **Camera từ trên E (0; 0; 5)**; đặt L = (0; −3; 4), k_d = (0,8; 0,6; 0,4), k_s = 0,5, n = 16, I_A = 0,2, K = (1; 0,1; 0,02). "
        "Click vào **tâm sàn** (điểm P ≈ (0; 0; 0)). Đọc bảng 6 bước ở khung bên phải và đối chiếu với slide \"Ví dụ tính tay: lời giải\".", 0.6)
    d.check("dòng cuối của bảng: I = (0,588; 0,468; 0,348) → RGB (150; 119; 89). Chọn **Phong (r·v)**: RGB (124; 94; 63).")
    d.p("Bảng tính do hàm `LightingMath.Compute` sinh ra. Mở tệp và tìm các dòng ứng với 6 bước:", 0.6)
    d.code("""r.L = toL.Normalized();                                  // bước 1: l, d
r.V = (q.Eye - q.P).Normalized();                        // bước 2: v
r.NdotL = Math.Max(0, V3.Dot(n, r.L));                   // bước 3: n·l
r.H = (r.L + r.V).Normalized();                          // bước 4: h
r.SpecFactor = r.NdotL > 0 ? Math.Pow(r.SpecBase, q.Shininess) : 0;   // bước 5
r.Att = 1 / (q.Kc + q.Kl * r.D + q.Kq * r.D * r.D);      // bước 6: f_att""")
    d.step(5, "Vì sao pixel của WPF khác giá trị tính tay?")
    d.p("Giữ nguyên cảnh của bước 4. Ghi màu **Pixel của WPF** khi **Số ô sàn** = 1, 4, 16, 64 (mỗi lần click lại vào tâm sàn):", 0.6)
    d.table([["Số ô sàn", "1", "4", "16", "64"], ["Pixel WPF (R; G; B)", "", "", "", ""], ["Tính tay", "150; 119; 89", "150; 119; 89", "150; 119; 89", "150; 119; 89"]],
            [4.2, 3.0, 3.0, 3.0, 3.0])
    d.p("Giải thích: với 1 ô, sàn chỉ có 4 đỉnh ở bốn góc; WPF tính chiếu sáng tại 4 đỉnh đó rồi **nội suy màu** (Gouraud) nên tâm sàn không được tính trực tiếp. "
        "Lưới càng mịn, đỉnh càng gần P, màu càng tiến về giá trị tính tại P. Phần chênh còn lại do công thức gương của WPF không trùng hẳn công thức đang dùng.", 0.6)
    d.blank("Nhận xét của em:", 2)
    d.step(6, "Đọc mã dựng cảnh")
    d.p("Trong `MainWindow.Rebuild()` tìm chỗ tạo `AmbientLight`, `PointLight`, `DiffuseMaterial`, `SpecularMaterial`. Trả lời: cường độ I_A = 0,2 được đưa vào WPF bằng cách nào? "
        "Tắt thành phần khuếch tán bằng thuộc tính nào của `DiffuseMaterial`?", 0.6)
    d.check("I_A nằm trong `Color` của `AmbientLight` (0,2 → 51); tắt khuếch tán: `Color = Black`, tắt môi trường: `AmbientColor = Black`.")
    d.h("D. Bài tập về nhà 7")
    d.p(PERSONAL)
    d.p("Điểm P (0; 0; 0) trên sàn, n = (0; 0; 1). Đèn điểm **L = (a mod 5; −3; 4)**, I_L = 1, K = (1; 0,1; 0,02). Mắt **E = (0; 0; 5)**. I_A = 0,2; k_a = k_d = (0,8; 0,6; 0,4); k_s = 0,5; "
        "**n = 16 nếu b chẵn, n = 32 nếu b lẻ**.")
    d.b("**Câu 1.** Tính tay màu tại P theo Blinn-Phong; trình bày đủ 6 bước như slide, kết quả đổi ra thang 0 – 255.",
        "**Câu 2.** Tính lại theo mô hình Phong (r·v). Hai kết quả chênh nhau ở thành phần nào, vì sao?",
        "**Câu 3.** Nhập cùng số liệu vào LightingLab, chụp màn hình với Số ô sàn = 1 và = 64. Giải thích sai khác giữa tính tay và pixel của WPF.",
        "**Câu 4 (nâng cao).** Thêm vào `LightingMath` hệ số nón của đèn chiếu f_spot (slide \"Đèn chiếu: hệ số nón\") với trục đèn hướng thẳng xuống, φ_i = 15°, φ_o = 25°.")
    d.h("E. Nộp bài")
    d.p(SUBMIT)
    d.save(os.path.join(OUT, "PhieuThucHanh_Lab10.docx"))


# ============================================================================ LAB 11
def lab11():
    d = Phieu("Phiếu thực hành Lab 11", "Vật liệu và Texture", "Buổi 11 – Vật liệu và Texture")
    d.h("A. Mục tiêu")
    d.b("Khai báo vật liệu bằng `MaterialGroup` (Diffuse + Specular + Emissive); hiểu trộn alpha và thứ tự vẽ vật trong suốt.",
        "Tính UV theo mét để texture lặp đúng kích thước thật; phân biệt các `TileMode`.",
        "Đưa nội dung 2D lên bề mặt 3D bằng `VisualBrush` và `Viewport2DVisual3D`.")
    d.h("B. Chuẩn bị")
    d.b("Mở `Buoi11_MaterialTexture/Lab11_MaterialTexture.csproj` bằng Visual Studio 2022 → F5. Không cần tệp ảnh: texture sinh bằng hàm trong `TextureMath.cs`.",
        "Tệp cần đọc: `MainWindow.xaml.cs` (ba tab), `MeshFactory.cs` (hộp, trụ, cầu có UV), `TextureMath.cs`.")
    d.h("C. Hướng dẫn từng bước")
    d.step(1, "Tab 1 – tham số vật liệu")
    d.p("Chọn lần lượt Bê tông, Gạch xây, Thép hình, Gỗ sơn. Với mỗi vật liệu ghi k_s, n và mô tả vệt bóng trên quả cầu bên phải. Kéo **Phát sáng** lên 0,5: vật có chiếu sáng sàn xung quanh không?", 0.6)
    d.check("thành phần phát sáng chỉ làm chính vật đó sáng lên, không chiếu sáng vật khác.")
    d.p("Vật liệu được tạo trong `BuildMaterialScene()`:", 0.6)
    d.code("""var mat = new MaterialGroup();
mat.Children.Add(new DiffuseMaterial(new SolidColorBrush(
    Color.FromArgb(B(alpha), B(p.R), B(p.G), B(p.B)))));          // k_d và α
mat.Children.Add(new SpecularMaterial(..., SShin.Value));       // k_s, n – cộng thêm
mat.Children.Add(new EmissiveMaterial(...));                    // phát sáng – cộng thêm""")
    d.step(2, "Tab 1 – trộn alpha và thứ tự vẽ")
    d.p("Chọn **Kính**, α = 0,4. Đọc dòng \"C = α·k_d + (1 − α)·cột\" và tự tính lại bằng tay. Sau đó tick **Vẽ tấm TRƯỚC cột (sai thứ tự)** và xoay camera nhìn cột qua tấm kính.", 0.6)
    d.blank("Hiện tượng quan sát được và giải thích bằng z-buffer:", 2)
    d.check("khi tấm được vẽ trước, phần cột nằm sau tấm biến mất: tấm đã ghi độ sâu, cột bị loại ở phép thử độ sâu. WPF vẽ theo thứ tự trong `Children`, không tự sắp xếp.")
    d.p("Bỏ tick **Đặt BackMaterial cho tấm** rồi xoay camera ra sau tấm: tấm còn thấy không? Vì sao vật trong suốt nên có BackMaterial?", 0.6)
    d.step(3, "Tab 2 – UV theo mét")
    d.p("Chọn Tường (hộp), ảnh Gạch xây, TileMode = Tile. Đặt tường 4,0 × 3,0 m, ô ảnh 1,0 × 0,6 m. Đối chiếu khung thông tin với slide \"UV theo mét: ví dụ bức tường\".", 0.6)
    d.check("u_max = 4, v_max = 5; UV bốn góc mặt trước: (0; 5), (4; 5), (4; 0), (0; 0).")
    d.p("Kéo **Dài** lên 6 m: viên gạch có bị kéo giãn không? Mở `MeshFactory.Box` và chỉ ra dòng tính UV của mặt trước:", 0.6)
    d.code("""// Mặt trước (−Y): u = khoảng cách ngang / tileW; v = khoảng cách từ mép trên / tileH
Quad(m, new(x0, y0, z0), new(x1, y0, z0), new(x1, y0, z1), new(x0, y0, z1), new(0, -1, 0),
     new(0, h / tileH), new(w / tileW, h / tileH), new(w / tileW, 0), new(0, 0));""")
    d.step(4, "Tab 2 – ViewportUnits và TileMode")
    d.p("Bỏ tick **ViewportUnits = Absolute**: texture thay đổi thế nào? Tick lại rồi thử FlipXY, FlipX, None với ảnh **Caro UV** (tam giác cam đánh dấu góc (0; 0)).", 0.6)
    d.check("không có Absolute, WPF co toàn bộ ảnh vào hộp bao UV của lưới nên ảnh không lặp theo giá trị UV.")
    d.step(5, "Tab 2 – trụ và cầu")
    d.p("Chọn **Trụ** với ảnh Caro UV: tìm đường nối (seam) tại θ = 0. Chọn **Cầu**: các ô caro ở gần cực có còn vuông không?", 0.6)
    d.step(6, "Tab 3 – 2D lên 3D")
    d.p("Bấm nút \"Cột C1 – 300 × 300\" nằm trên mặt 3D. Mở `MainWindow.xaml` phần TAB 3, so sánh `VisualBrush` (hình ảnh) với `Viewport2DVisual3D` (điều khiển tương tác được). "
        "Sửa `Canvas` trong `VisualBrush` để thêm một thanh thép ở giữa lớp trên.", 0.6)
    d.h("D. Bài tập về nhà 8")
    d.p(PERSONAL)
    d.p("Khối hộp (bức tường) dài **(3 + a/2) m**, cao **(2,4 + b/10) m**, dày 0,22 m. Ô ảnh gạch xây có kích thước thật 1,0 × 0,6 m; ô ảnh bê tông 1,2 × 1,2 m.")
    d.b("**Câu 1.** Lập bảng UV của 4 đỉnh cho mặt trước và mặt trên của hộp với ảnh gạch; nêu số lần lặp theo mỗi phương.",
        "**Câu 2.** Nhập kích thước vào tab 2, chụp màn hình với ảnh gạch và ảnh bê tông; đối chiếu u_max, v_max với câu 1.",
        "**Câu 3.** Tạo vật liệu kính α = 0,3 + a/20, màu (0,35; 0,65; 0,80). Tính tay màu khi nhìn cột (0,55; 0,43; 0,39) qua kính. Chụp hai ảnh: thứ tự vẽ đúng và sai.",
        "**Câu 4 (nâng cao).** Thêm vào `TextureMath.Sample` một texture mới \"Gỗ\" (vân chạy dọc, dùng hàm `Fbm`) và đưa vào danh sách của tab 2.")
    d.h("E. Nộp bài")
    d.p(SUBMIT)
    d.save(os.path.join(OUT, "PhieuThucHanh_Lab11.docx"))


# ============================================================================ LAB 12
def lab12():
    d = Phieu("Phiếu thực hành Lab 12", "MiniProject3D.Core – kiến trúc hướng đối tượng và sinh hình", "Buổi 12 – MiniProject3D (1)")
    d.h("A. Mục tiêu")
    d.b("Đọc hiểu mô hình lớp: `StructuralElement` → `Column`, `Beam`, `Slab`; `ISection`; `Node`; `StructuralModel`.",
        "Tính tay hệ trục cục bộ, 8 đỉnh của dầm và kiểm tra bằng chương trình kiểm thử.",
        "Thêm một loại cấu kiện mới mà không sửa mã cũ (đa hình).")
    d.h("B. Chuẩn bị")
    d.b("Thư mục `Buoi12_14_MiniProject3D`: mở `MiniProject3D_Lab12_14.sln`. Ba project: `MiniProject3D.Core` (thư viện, không có WPF), `MiniProject3D.Tests` (console), `MiniProject3D.App` (WPF).",
        "Chạy kiểm thử: đặt `MiniProject3D.Tests` làm Startup Project → Ctrl + F5, hoặc `dotnet run --project MiniProject3D.Tests`. Kết quả mong đợi: **41 đạt, 0 lỗi**.",
        "Sơ đồ lớp: `MiniProject3D_ClassDiagram.drawio` (mở bằng draw.io).")
    d.note("mã nguồn này là bản mẫu để học cách tổ chức. Bài tập lớn được phát triển từ mã nguồn lab nhưng phải ghi rõ trong báo cáo và có phần của nhóm (đề BTL, mục 4 và 8).")
    d.h("C. Hướng dẫn từng bước")
    d.step(1, "Đọc lớp cơ sở và một lớp con")
    d.p("Mở `Model/Elements.cs`. Gạch chân trên sơ đồ lớp: thành viên nào của `StructuralElement` là `abstract`? `Weight` được viết ở đâu, dùng `Volume` của lớp nào?", 0.6)
    d.code("""public abstract class StructuralElement
{
    public abstract string TypeName { get; }
    public abstract double Volume { get; }            // m³
    public abstract MeshData BuildMesh();             // sinh hình
    public double Weight => Volume * Material.Density;   // viết một lần, đúng cho mọi lớp con
}""")
    d.step(2, "Tính tay hệ trục cục bộ rồi đối chiếu")
    d.p("Dầm I (0; 0; 3,3) → J (4; 3; 3,3), tiết diện 0,30 × 0,50. Tự tính e₁, e₃ = e₁ × Z, e₂ = e₃ × e₁ và 8 đỉnh (bảng trên slide). Sau đó đọc `Extruder.LocalAxes` và ba dòng kiểm thử đầu tiên trong `Program.cs`.", 0.6)
    d.check("e₁ = (0,8; 0,6; 0); e₃ = (0,6; −0,8; 0); e₂ = (0; 0; 1). Đỉnh 1 tại I: (0,09; −0,12; 3,30).")
    d.step(3, "Thử làm hỏng trường hợp cột")
    d.p("Trong `LocalAxes`, tạm đổi ngưỡng `0.999` thành `2` (để nhánh cột không bao giờ chạy) rồi chạy lại kiểm thử. Dòng kiểm thử nào báo LỖI? Vì sao e₁ × Z bằng vector 0 khi cột thẳng đứng? Trả mã về như cũ.", 0.6)
    d.step(4, "Đùn tiết diện và kiểm tra lưới")
    d.p("Đọc `Extruder.Sweep`: mỗi cạnh tiết diện sinh một `AddFlatQuad` (cạnh cứng), hai đầu tam giác hóa bằng `EarClipper`. Dầm chữ nhật: 4 × 4 = 16 đỉnh mặt bên + 2 × 4 = 8 đỉnh hai đầu = **24 đỉnh, 12 tam giác**.", 0.6)
    d.p("Ba phép tự kiểm tra có sẵn trong `MeshData` (dùng lại cho bài tập lớn):", 0.6)
    d.table([["Hàm", "Kiểm tra điều gì", "Giá trị đúng"],
             ["`CountWindingMismatch()`", "chiều cuốn tam giác khớp pháp tuyến đỉnh", "0"],
             ["`SignedVolume()`", "lưới kín, mọi mặt hướng ra ngoài", "= thể tích cấu kiện (dương)"],
             ["`Bounds()`", "hộp bao", "khớp kích thước"]], [5.0, 7.0, 4.6])
    d.step(5, "Sàn chữ L và ear clipping")
    d.p("Trong `Program.cs` tìm đoạn \"Sàn chữ L\". Vẽ đa giác (0; 0), (6; 0), (6; 3), (3; 3), (3; 5), (0; 5) ra giấy, đánh số đỉnh 0 – 5, rồi vẽ 4 tam giác mà chương trình in ra. "
        "Đỉnh nào là đỉnh lõm? Tổng diện tích 4 tam giác có bằng 24 không?", 0.6)
    d.step(6, "Thêm tiết diện tròn (interface)")
    d.p("Trong `Model/Sections.cs` thêm lớp `CircleSection(double D, int Segments = 24) : ISection`:", 0.6)
    d.code("""public sealed record CircleSection(double D, int Segments = 24) : ISection
{
    public string Name => FormattableString.Invariant($"D{D * 1000:0}");
    public double Area => Math.PI * D * D / 4;
    public IReadOnlyList<P2> Outline() => Enumerable.Range(0, Segments)
        .Select(k => new P2(D / 2 * Math.Cos(-2 * Math.PI * k / Segments),          // cùng chiều với RectSection
                            -D / 2 + D / 2 * Math.Sin(-2 * Math.PI * k / Segments))).ToList();
}""")
    d.p("Thêm một dòng kiểm thử: cột tròn D400 cao 3,3 m có `SignedVolume()` xấp xỉ thể tích đa giác đều 24 cạnh và `CountWindingMismatch() == 0`. "
        "Lưu ý: không phải sửa `Extruder`, `Column`, `Beam` – đó là lợi ích của interface.", 0.6)
    d.step(7, "Thêm loại cấu kiện Tường (đa hình)")
    d.p("Viết lớp `Wall : StructuralElement` gồm hai nút chân tường I, J, chiều cao H, chiều dày T. `BuildMesh()` dựng một `RectSection(T, H)` rồi gọi `Extruder.Extrude` giữa hai điểm ở **đỉnh** tường. "
        "Kiểm tra: `model.TotalVolume` tự cộng thêm thể tích tường mà không sửa `StructuralModel`.", 0.6)
    d.h("D. Bài tập")
    d.p(PERSONAL)
    d.p("Dầm **I (a; 0; 3,3) → J (a + 4; 3; 3,3)**, tiết diện b × h = 0,22 × **(0,30 + 0,05·(b mod 5))** m, mặt trên trùng cao độ tầng.")
    d.b("**Câu 1.** Tính L, e₁, e₂, e₃ và tọa độ 8 đỉnh; tính thể tích.",
        "**Câu 2.** Viết pháp tuyến của 6 mặt theo e₁, e₂, e₃.",
        "**Câu 3.** Thêm dầm này vào `Program.cs` (như đoạn \"Dầm: đủ 8 vị trí đỉnh\") và chụp kết quả ĐẠT.",
        "**Câu 4 (nhóm).** Vẽ sơ đồ lớp của nhóm cho bài tập lớn trên draw.io, có ít nhất một lớp nhóm tự thêm.")
    d.h("E. Nộp bài")
    d.p(SUBMIT)
    d.save(os.path.join(OUT, "PhieuThucHanh_Lab12.docx"))


# ============================================================================ TH3 (BUỔI 13)
def th3():
    d = Phieu("Phiếu thực hành 3 (Buổi 13)", "MiniProject3D – lõi mô hình, nộp bài tập lớn mốc 2", "Buổi 13 – Thực hành 3")
    d.h("A. Mục tiêu")
    d.b("Dựng lưới trục, tầng, cột, dầm, sàn từ dữ liệu; hiển thị bằng `SceneBuilder`.", "Lưu / mở mô hình JSON và tự kiểm tra round trip.",
        "Hoàn thành và bảo vệ bài tập lớn mốc 2 (30 % điểm BTL).")
    d.h("B. Chuẩn bị")
    d.b("Mã nguồn của nhóm, build được không cần Internet; sơ đồ lớp; báo cáo 2 trang.",
        "Bốn tệp kiểm tra trong `Buoi12_14_MiniProject3D/Samples`: `T1_khung.json`, `T2_xien.json`, `T3_sanL.json`, `T4_hong.json`.",
        "Bản mẫu tham khảo: `MiniProject3D.App` (Tệp → Mở… để xem bốn tệp trên).")
    d.h("C. Hướng dẫn từng bước")
    d.step(1, "Cấu trúc solution của nhóm")
    d.p("Hai project: thư viện lõi (không có `<UseWPF>`) và ứng dụng WPF tham chiếu lõi. Kiểm tra: mở tệp `.csproj` của lõi, không được có dòng `<UseWPF>true</UseWPF>`.", 0.6)
    d.step(2, "Nút dùng chung, cột và dầm từ lưới trục")
    d.p("Đọc `StructuralModel.NodeAt` và `BuildFrameFromGrid` của bản mẫu. Với lưới 3 × 2 trục, 2 tầng phải có **12 cột, 14 dầm, 18 nút** (không phải 52 nút).", 0.6)
    d.code("""public Node NodeAt(double x, double y, double z)
{
    var p = new Vec3(x, y, z);
    Node n = Nodes.FirstOrDefault(k => (k.Position - p).Length < 1e-3);    // nút đã có?
    if (n == null) Nodes.Add(n = new Node(_nextId++, p));
    return n;
}""")
    d.check("mở `T1_khung.json` bằng chương trình của nhóm; khung hiện đủ 2 tầng, cây mô hình liệt kê 26 cấu kiện.")
    d.step(3, "Từ MeshData đến Viewport3D")
    d.p("`SceneBuilder.ToGeometry` đổi `MeshData` (số) thành `MeshGeometry3D`. Giữ hai nhóm `Model3DGroup`: vật đặc và vật trong suốt; thêm nhóm trong suốt **sau** nhóm đặc.", 0.6)
    d.step(4, "Tự kiểm tra mesh")
    d.table([["Kiểm tra", "Cách làm", "Đạt (✔)"],
             ["Chiều cuốn", "đặt `BackMaterial` màu đỏ: không được thấy mặt đỏ từ bên ngoài", ""],
             ["Cạnh cứng", "góc dầm, cột phải sắc nét", ""],
             ["Dầm xiên", "mở `T2_xien.json`: dầm DX (0; 0) → (4; 3) không méo, thanh chống TC1 đúng hướng", ""],
             ["Cột", "cột hiện đủ, không NaN", ""],
             ["Sàn chữ L", "mở `T3_sanL.json`: không có tam giác phủ ra ngoài phần lõm", ""],
             ["Số liệu", "dầm DX: 24 đỉnh, 12 tam giác, V = 0,75 m³", ""]], [3.0, 11.6, 2.0])
    d.step(5, "Đèn, vật liệu theo loại, cây mô hình")
    d.p("Ambient + đèn định hướng chính + đèn phụ ngược hướng (Buổi 10). Cột xám, dầm cam, sàn xanh α ≈ 0,6 có `BackMaterial`. Cây mô hình hiện tên và loại từng cấu kiện.", 0.6)
    d.step(6, "Lưu / mở và round trip")
    d.p("Trình tự mở tệp: tạo đủ nút trước, sau đó tạo cấu kiện tra nút theo id. Phép thử round trip: mở A.json → lưu thành B.json → hai tệp giống hệt (so bằng `fc A.json B.json` trong Command Prompt).", 0.6)
    d.note("với System.Text.Json của .NET 8, trường `\"type\"` phải đứng **đầu** mỗi cấu kiện trong tệp JSON thì mới đọc được lớp con.")
    d.step(7, "Tệp hỏng")
    d.p("Mở `T4_hong.json` (dầm tham chiếu nút id = 99 không tồn tại). Chương trình phải hiện thông báo lỗi rõ ràng và tiếp tục chạy, không được treo hay thoát.", 0.6)
    d.h("D. Bảng tự đánh giá trước khi chấm")
    d.table([["Tiêu chí (trọng số đề xuất)", "Nhóm tự chấm", "GV chấm"],
             ["Thiết kế hướng đối tượng (30 %)", "", ""], ["Sinh hình (30 %)", "", ""], ["Lưu / mở JSON (15 %)", "", ""],
             ["Đèn, vật liệu, cây mô hình (10 %)", "", ""], ["Sơ đồ lớp, báo cáo, mã nguồn (15 %)", "", ""]], [8.6, 4.0, 4.0])
    d.h("E. Nộp bài")
    d.p("Trưởng nhóm nộp `MP3D_Nhom<số>_Moc2.zip` trên LMS trước thời hạn mốc 2: mã nguồn (đã xóa `bin/`, `obj/`, `.vs/`), sơ đồ lớp, báo cáo tối đa 2 trang, ít nhất một tệp mô hình do nhóm tạo. "
        "Báo cáo ghi rõ phần phát triển từ mã nguồn lab, thư viện và công cụ AI đã dùng.")
    d.save(os.path.join(OUT, "PhieuThucHanh_TH3_Buoi13.docx"))


# ============================================================================ LAB 14
def lab14():
    d = Phieu("Phiếu thực hành Lab 14", "MiniProject3D.Interaction – navigation, công cụ vẽ, selection", "Buổi 14 – MiniProject3D (2)")
    d.h("A. Mục tiêu")
    d.b("Cài đặt camera orbit, pan, zoom về con trỏ, zoom extents.", "Dựng tia từ chuột, giao với mặt phẳng tầng, bắt điểm lưới trục.",
        "Chọn cấu kiện bằng tia (hộp bao → tam giác) và bằng khung window / crossing.")
    d.h("B. Chuẩn bị")
    d.b("Solution `MiniProject3D_Lab12_14.sln`; chạy `MiniProject3D.App`. Mã cần đọc: `Core/Interaction/OrbitCamera.cs`, `Core/Interaction/Picking.cs`, `App/Tools.cs`, `App/MainWindow.xaml.cs`.",
        "Điều khiển: chuột giữa kéo – xoay; Shift + chuột giữa – dời; lăn chuột – zoom về con trỏ; chuột trái – theo công cụ đang chọn.")
    d.h("C. Hướng dẫn từng bước")
    d.step(1, "Navigation")
    d.p("Thử orbit, pan, zoom vào một nút khung, bấm Plan / Elevation / 3D / Zoom extents. Khi zoom, điểm dưới con trỏ có đứng yên không? Đọc `OrbitCamera.ZoomAt`:", 0.6)
    d.code("""public void ZoomAt(Vec3 p, double k)          // phép vị tự tâm p, tỷ số k
{
    Target = p + k * (Target - p);
    R = Math.Max(0.05, R * k); OrthoWidth *= k;
}""")
    d.step(2, "Tính tay tia chuột rồi đối chiếu kiểm thử")
    d.p("Camera: Eye (0; −12; 9), Target (0; 0; 0), FOV ngang 90°, viewport 800 × 600. Chuột (500; 200), tầng z = 3. Tự tính x_n, y_n, D, λ, P, điểm bắt (lưới X = 0, 4, 8; Y = 0, 2, 4; ngưỡng 0,5 m). "
        "Đối chiếu với nhóm kiểm thử \"Buổi 14\" trong `MiniProject3D.Tests/Program.cs`.", 0.6)
    d.check("D = (0,25; 0,95; −0,4); λ = 15; P = (3,75; 2,25; 3); bắt về (4; 2; 3).")
    d.p("Trong `OrbitCamera.RayFromPixel`, chỉ ra dòng ứng với từng bước của bảng \"Dựng tia qua một pixel\" trên slide.", 0.6)
    d.step(3, "Xem tọa độ dưới con trỏ")
    d.p("Di chuột trên viewport và đọc thanh trạng thái: x, y, z của điểm trên mặt phẳng tầng làm việc; chữ **[bắt điểm]** xuất hiện khi con trỏ cách giao điểm trục dưới 12 pixel. "
        "Zoom ra xa rồi lại gần: cảm giác bắt điểm có đổi không? Tìm dòng đổi 12 pixel ra mét trong `MainWindow.WorkPoint`.", 0.6)
    d.step(4, "Vẽ cột, dầm, sàn")
    d.p("Chọn tầng làm việc T1. Công cụ **Cột**: click vào một giao điểm trục. Công cụ **Dầm**: click hai điểm, tiếp tục click để vẽ nối tiếp, Esc để dừng. Công cụ **Sàn**: click các đỉnh, Enter để khép. "
        "Quan sát hình xem trước màu xanh. Thử Undo / Redo (Ctrl + Z, Ctrl + Y).", 0.6)
    d.p("Vẽ sơ đồ trạng thái của `BeamTool` (hai trạng thái: chờ điểm 1, chờ điểm 2) kèm sự kiện chuyển trạng thái:", 0.6)
    d.blank("", 3)
    d.step(5, "Chọn cấu kiện")
    d.p("Công cụ **Chọn**: click một dầm; Ctrl + click thêm cấu kiện; kéo khung từ trái sang phải (window, viền liền xanh lam) và từ phải sang trái (crossing, viền nét đứt xanh lục). Ghi số cấu kiện được chọn của hai cách trên cùng một vùng.", 0.6)
    d.p("Đọc `Picking.PickElement` → `HitMesh` → `HitAabb`, `HitTriangle`. Vì sao thử hộp bao trước? Hai dầm chồng nhau trên màn hình thì dầm nào được chọn?", 0.6)
    d.check("ví dụ slab trên slide: tia O (0; 0), D (1; 0,5) với hộp x ∈ [2; 4], y ∈ [0,5; 3] → λ_vào = 2, λ_ra = 4.")
    d.step(6, "Bảng thuộc tính")
    d.p("Chọn một dầm, sửa ô Tiết diện thành `300x600` rồi Enter. Hình 3D, thể tích, khối lượng đổi theo. Lần theo đường đi của dữ liệu: `PropSection_KeyDown` → `ChangeSectionCommand` → `StructuralModel.NotifyChanged` → sự kiện `ElementChanged` → `SceneBuilder.Update`. "
        "Thử nhập `I400x200x8x13`.", 0.6)
    d.step(7, "Bài làm tại lớp: bắt điểm vào trục")
    d.p("Hiện tại `Picking.SnapToGrid` chỉ bắt vào **giao điểm** hai trục. Bổ sung: nếu không gần giao điểm nào nhưng cách một trục dưới ngưỡng thì bắt vào **điểm trên trục** đó (chỉ sửa một tọa độ). "
        "Thêm kiểm thử: P (0; −4; 3), ngưỡng 0,5 → bắt về (0; −4; 3) trên trục x = 0 (không đổi), và P (0,3; 1; 3) → (0; 1; 3).", 0.6)
    d.h("D. Bài tập")
    d.p(PERSONAL)
    d.p("Camera như bước 2. Chuột tại **(400 + 20a; 300 − 10b)**. Lưới X = 0, 4, 8; Y = 0, 2, 4; tầng z = 3; ngưỡng bắt điểm 0,5 m.")
    d.b("**Câu 1.** Tính x_n, y_n, D, λ, P.", "**Câu 2.** P có bắt vào giao điểm trục nào không? Khoảng cách tới giao điểm gần nhất?",
        "**Câu 3.** Zoom về P với k = 0,8: tính Eye' và Target'.", "**Câu 4.** Thêm số liệu của em vào `Program.cs` thành một dòng kiểm thử, chụp kết quả ĐẠT.",
        "**Câu 5 (nhóm).** Liệt kê các chức năng navigation, vẽ, chọn sẽ làm cho bài tập lớn và người phụ trách.")
    d.h("E. Nộp bài")
    d.p(SUBMIT)
    d.save(os.path.join(OUT, "PhieuThucHanh_Lab14.docx"))


# ============================================================================ LAB 15
def lab15():
    d = Phieu("Phiếu thực hành Lab 15", "Three.js, shader Blinn-Phong và nạp mô hình glTF", "Buổi 15 – Đồ họa web")
    d.h("A. Mục tiêu")
    d.b("Dựng scene Three.js và lưới `BufferGeometry` từ mảng đỉnh.", "Viết vertex / fragment shader Blinn-Phong, đối chiếu pixel với bài tính tay Buổi 10.",
        "Nạp mô hình glTF xuất từ MiniProject3D và click chọn cấu kiện.")
    d.h("B. Chuẩn bị")
    d.b("Cần Node.js (bất kỳ bản LTS) và một trình duyệt. **Không cần Internet**: Three.js nằm sẵn trong `lib/three`.",
        "Mở Command Prompt tại thư mục `Buoi15_16_ThreeJS` và chạy `node server.js`, sau đó mở `http://localhost:8080`.",
        "Sửa mã bằng VS Code; sau mỗi lần sửa nhấn F5 trên trình duyệt. Mở Console (F12) để xem lỗi.")
    d.note("mở trực tiếp tệp `index.html` (địa chỉ `file://…`) sẽ không chạy vì trình duyệt chặn module; phải đi qua `server.js`.")
    d.h("C. Hướng dẫn từng bước")
    d.step(1, "ThreeStarter: đọc mã")
    d.p("Mở `01_ThreeStarter/main.js`. Điền bảng đối chiếu với WPF:", 0.6)
    d.table([["Three.js (trong main.js)", "Tương ứng trong WPF (Lab 08, 09)"],
             ["`new THREE.Scene()`", ""], ["`new THREE.PerspectiveCamera(50, …)`", ""], ["`BufferGeometry` + `setAttribute('position', …)`", ""],
             ["`setIndex([0, 1, 2, 0, 2, 3])`", ""], ["`renderer.setAnimationLoop(…)`", ""]], [8.3, 8.3])
    d.check("FOV của Three.js là FOV **dọc**; trục lên là **Y**. FOV ngang 90° của WPF trên khung 4 : 3 ứng với FOV dọc 73,74°.")
    d.step(2, "ThreeStarter: hộp 24 đỉnh")
    d.p("Thay hình vuông bằng hộp 2 × 1 × 3 gồm 6 mặt × 4 đỉnh. Viết hàm `addQuad(a, b, c, d, n)` đẩy 4 vị trí, 4 pháp tuyến và 6 chỉ số:", 0.6)
    d.code("""function addQuad(a, b, c, d, n) {           // a, b, c, d ngược chiều kim đồng hồ nhìn từ ngoài
    const i = pos.length / 3;
    for (const p of [a, b, c, d]) { pos.push(...p); nor.push(...n); }
    idx.push(i, i + 1, i + 2,   i, i + 2, i + 3);
}""")
    d.p("Đổi `side: THREE.DoubleSide` thành `THREE.FrontSide`: mặt nào sai chiều cuốn sẽ biến mất. Đáp án để đối chiếu: `01_ThreeStarter/dapan/`.", 0.6)
    d.check("khung thông tin hiện \"Số đỉnh: 24, Số tam giác: 12\"; xoay quanh hộp không thấy mặt nào thủng.")
    d.step(3, "ShaderBlinnPhong: bốn bước viết shader")
    d.p("Mở `http://localhost:8080/02_ShaderBlinnPhong/` và `02_ShaderBlinnPhong/main.js`. Chọn lần lượt chế độ 1 → 4 và tìm nhánh tương ứng trong fragment shader. "
        "Ở chế độ 2 (màu = pháp tuyến): vùng nào của quả cầu có màu đỏ, lục, lam? Vì sao?", 0.6)
    d.step(4, "Đối chiếu với bài tính tay Buổi 10")
    d.p("Bấm **Đặt cảnh như ví dụ tính tay**. Camera nhìn thẳng xuống sàn, ô vuông nhỏ giữa màn hình là pixel được đo.", 0.6)
    d.check("pixel giữa màn hình = RGB (150; 119; 89) ở chế độ Blinn-Phong và (124; 94; 63) ở chế độ Phong – trùng với Buổi 10 vì fragment shader tính **tại pixel**.")
    d.p("Điền bảng nối từng dòng shader với bước tính tay:", 0.6)
    d.table([["Dòng GLSL", "Bước tính tay"], ["`vec3 l = normalize(uLight);`", ""], ["`vec3 v = normalize(-vPos);`", ""], ["`vec3 h = normalize(l + v);`", ""],
             ["`float diff = max(dot(n, l), 0.0);`", ""], ["`pow(max(dot(n, h), 0.0), uShin)`", ""]], [8.3, 8.3])
    d.step(5, "Sửa shader")
    d.p("(a) Xóa `normalize` ở dòng `vec3 n = normalize(vN);` và quan sát vệt bóng trên quả cầu (bấm F5 để về cảnh đầu). (b) Thêm chế độ 6: tô bóng \"toon\" – lượng tử `diff` thành 3 mức bằng `floor(diff * 3.0) / 3.0`. "
        "Nhớ thêm `<option value=\"6\">` trong `index.html`.", 0.6)
    d.step(6, "ModelViewer: nạp glTF và chọn đối tượng")
    d.p("Mở `03_ModelViewer/`. Click một cột, một dầm, một sàn; đọc tên node, loại, thể tích. Mở `models/khung.gltf` bằng VS Code: tìm node có `\"name\": \"C1\"` và trường `extras`. "
        "Trong `main.js` tìm hai dòng tính `ndc.x`, `ndc.y` và so với công thức x_n, y_n của Buổi 14.", 0.6)
    d.step(7, "Xuất mô hình của mình")
    d.p("Chạy `MiniProject3D.App` (Lab 12 – 14), vẽ thêm vài cấu kiện, chọn Tệp → Xuất glTF…, lưu đè lên `models/khung.gltf` (kèm `khung.bin`), rồi F5 trang ModelViewer. "
        "Đọc `Core/IO/GltfExporter.cs`: dòng nào đổi hệ trục Z lên → Y lên?", 0.6)
    d.check("`new Vec3(p.X, p.Z, -p.Y)` – phép quay −90° quanh trục X.")
    d.h("D. Bài tập về nhà")
    d.b("**Câu 1.** Hoàn thành hộp 24 đỉnh và chế độ toon; nộp `main.js` của hai thư mục và ảnh màn hình.",
        "**Câu 2.** Đặt shader theo số liệu BTVN 7 của em (đèn định hướng với l và f_att đã tính), chụp pixel đo được và so với kết quả tính tay.",
        "**Câu 3.** Trong ModelViewer, hiện thêm trong khung thông tin **khoảng cách từ camera tới điểm trúng** (`hits[0].distance`) và tọa độ điểm trúng.",
        "**Câu 4 (nhóm, điểm cộng BTL).** Xuất mô hình bài tập lớn ra glTF và mở được trong ModelViewer.")
    d.h("E. Nộp bài")
    d.p("Nộp trên LMS trước Buổi 16: các tệp `main.js` đã sửa và một tệp PDF ảnh màn hình. Không nộp thư mục `lib/`.")
    d.save(os.path.join(OUT, "PhieuThucHanh_Lab15.docx"))


# ============================================================================ LAB 16
def lab16():
    d = Phieu("Phiếu quan sát Lab 16", "Advanced Lighting và PBR trên Three.js", "Buổi 16 – Advanced Lighting, PBR (giới thiệu)", time="30 phút (xem demo, không yêu cầu cài đặt)")
    d.h("A. Mục tiêu")
    d.b("Nhận ra bằng mắt: ảnh chưa hiệu chỉnh gamma, shadow acne, peter panning, mép bóng cứng / mềm, tường có và không có normal map, cháy sáng.",
        "Giải thích được hai lượt vẽ của shadow mapping và ý nghĩa của metallic, roughness.")
    d.h("B. Chuẩn bị")
    d.b("`node server.js` trong thư mục `Buoi15_16_ThreeJS` → mở `http://localhost:8080/04_AdvancedLighting_PBR/`.", "Mã nguồn: `04_AdvancedLighting_PBR/main.js` (chỉ đọc hàm `apply()`).")
    d.h("C. Quan sát theo từng bước")
    d.step(1, "Gamma")
    d.p("Bỏ tick **Xuất sRGB**: ảnh tối và gắt hơn. Giải thích bằng đường cong C^2,2 của màn hình. Giá trị tuyến tính 0,5 phải ghi ra pixel bao nhiêu để mắt thấy sáng một nửa?", 0.6)
    d.check("0,5^(1/2,2) = 0,73 → pixel 186.")
    d.step(2, "HDR và tone mapping")
    d.p("Kéo **Cường độ đèn** lên 10 với tone mapping \"Không (cắt về 1)\": vùng nào mất chi tiết? Đổi sang Reinhard, ACES. Tính Reinhard cho C = 4 và C = 1.", 0.6)
    d.check("4 → 0,8; 1 → 0,5.")
    d.step(3, "Shadow mapping")
    d.p("Tắt / bật **Bật bóng đổ**: vật có còn \"lơ lửng\" không? Đặt Shadow map = 256, Lọc = Không lọc: mép bóng thế nào? Đổi sang PCF.", 0.6)
    d.p("Kéo **bias** về 0 rồi sang giá trị dương: tìm sọc trên các mặt quay về đèn (shadow acne). Kéo bias về −6: bóng có tách khỏi chân cột không (peter panning)?", 0.6)
    d.table([["Thiết lập", "Hiện tượng", "Nguyên nhân"], ["map 256, không lọc", "", ""], ["bias dương", "", ""], ["bias rất âm", "", ""]], [4.6, 6.0, 6.0])
    d.blank("Mô tả hai lượt vẽ của shadow mapping bằng lời của em:", 3)
    d.step(4, "Normal mapping")
    d.p("Bỏ tick **Dùng normal map**: tường gạch thành tấm phẳng dán ảnh. Bật lại và xoay camera nhìn dọc theo mặt tường: đường viền tường có lồi lõm không? Vì sao?", 0.6)
    d.check("normal map chỉ đổi pháp tuyến dùng để tính sáng; hình học vẫn là một hộp phẳng.")
    d.step(5, "PBR metallic – roughness")
    d.p("Quan sát hàng cầu (roughness 0,1 → 0,9). Tick **metallic = 1**. Bỏ tick **Ánh sáng môi trường (IBL)**: cầu kim loại biến thành gì? Vì sao kim loại cần môi trường để phản chiếu?", 0.6)
    d.check("kim loại không có thành phần khuếch tán (k_d = (1 − F)(1 − metallic) = 0); không có gì để phản chiếu thì gần như đen, chỉ còn vệt bóng của đèn.")
    d.step(6, "Đọc mã")
    d.p("Trong `apply()` gạch chân dòng bật từng kỹ thuật: `outputColorSpace`, `toneMapping`, `shadowMap.enabled`, `shadow.bias`, `normalMap`, `metalness`, `roughness`, `scene.environment`.", 0.6)
    d.h("D. Câu hỏi tự ôn (không nộp)")
    d.b("Vì sao texture màu phải đặt `colorSpace = SRGBColorSpace` còn normal map thì không?", "Shadow map của đèn định hướng dùng phép chiếu gì? Của đèn chiếu?",
        "F₀ = 0,04, góc giữa v và h bằng 60°: tính F theo Schlick.", "Nêu ba tham số của quy trình metallic – roughness và ý nghĩa.")
    d.save(os.path.join(OUT, "PhieuQuanSat_Lab16.docx"))


if __name__ == "__main__":
    for f in (lab10, lab11, lab12, th3, lab14, lab15, lab16): f()
