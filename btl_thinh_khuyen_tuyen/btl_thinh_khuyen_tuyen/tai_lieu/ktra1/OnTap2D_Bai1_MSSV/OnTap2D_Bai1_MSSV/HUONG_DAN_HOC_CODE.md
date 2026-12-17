# Sổ tay học lập trình C# & WPF 2D (3 bài ôn tập sau Lab 05)

> Tài liệu này đi kèm các chú thích chi tiết đã viết trực tiếp trong code của cả 3 project (`OnTap2D_Bai1_MSSV`, `ontap_bai2`, `ontap_bai3`).  
> Theo quy định đề bài, **5 tệp khung không được sửa** (`P2.cs`, `DimensionSpec.cs`, `Painter.cs`, `DrawingView.cs`, `Hatch.cs`), nên phần giải thích 5 tệp đó được đặt tại mục 2 bên dưới để bạn vẫn nắm trọn vẹn từ gốc đến ngọn!

---

## 1. Bức tranh tổng thể: Kiến trúc OOP 4 tầng

Cả 3 bài đều tuân theo cùng một kiến trúc hướng đối tượng (OOP) cực kỳ gọn và chuẩn kỹ thuật:

```
[1] Giao diện XAML + MainWindow.xaml.cs   (Nhập số, bấm nút, in log kiểm tra)
                 │
                 ▼ tạo đối tượng dữ liệu thuần
[2] Lớp Model (SlabBeamSection / Footing / BoredPile)   (Số liệu + Công thức toán, KHÔNG dùng WPF)
                 │
                 ▼ truyền vào Constructor (Composition: "Có-một")
[3] Lớp Scene (SlabBeamScene / FootingScene / BoredPileScene) cài IDrawingScene   (Lệnh vẽ bản vẽ)
                 │
                 ▼ gán vào View.Scene (Đa hình / Polymorphism qua Interface)
[4] Khung vẽ DrawingView + Painter   (Biến đổi ma trận nhìn, zoom/pan, render lên màn hình)
```

### 4 trụ cột OOP bạn thấy ngay trong solution này:
1. **Đóng gói (Encapsulation):** Toàn bộ kích thước, số thanh thép và công thức tính của 1 cấu kiện được gom vào 1 lớp `Model` duy nhất (ví dụ `Footing`), với thuộc tính `{ get; init; }` để tránh bị sửa bừa bãi sau khi tạo.
2. **Tách biệt trách nhiệm (Separation of Concerns):** Lớp `Model` **không `using System.Windows`**. Nếu ngày mai bạn muốn lấy công thức tính thép móng đơn sang viết web hoặc plugin Revit/AutoCAD, bạn copy đúng file `Footing.cs` là chạy ngay!
3. **Quan hệ Composition ("Có-một"):** Lớp `FootingScene` chứa trường `private readonly Footing _f;`. `Scene` chỉ chịu trách nhiệm *vẽ*, còn khi cần tọa độ hay khoảng hở thì nó *hỏi* `_f`.
4. **Trừu tượng & Đa hình (Interface & Polymorphism):** `DrawingView` không hề biết `SlabBeamScene`, `FootingScene` hay `BoredPileScene` là ai. Nó chỉ nhận giao diện chung `IDrawingScene` (gồm đúng 2 thứ: `WorldBounds` và `Draw(Painter p)`). Nhờ đó **1 khung vẽ `DrawingView` dùng chung cho mọi bài toán!**

---

## 2. Giải mã 5 tệp khung (tại sao vẽ nét và chữ không bị phóng to khi zoom?)

| Tệp khung | Vai trò & Toán học bên trong |
| :--- | :--- |
| `P2.cs` | `readonly record struct P2(double X, double Y)`: biểu diễn điểm/vector 2D gọn nhẹ. Nạp chồng toán tử `+`, `-`, `*` nên viết được biểu thức vector y hệt toán học: `a - overshoot * u`. Có `P2.Lerp(a, b, 0.5)` tính trung điểm. |
| `DimensionSpec.cs` | Nhận 2 điểm `(A, B)` và khoảng dời `Offset`. Tính vector chỉ phương `u = (B - A)/|B - A|` và pháp tuyến TRÁI `n = (-u_y, u_x)` (quay `u` góc $+90^\circ$ ngược KĐH). Hai đầu đường kích thước là `DimA = A + Offset·n`, `DimB = B + Offset·n`. Nếu `Text == null`, nó tự làm tròn độ dài `|B - A|` để ghi số mm. |
| `DrawingView.cs` | Kế thừa `FrameworkElement`, tự vẽ trong `OnRender` (nhanh hơn tạo hàng trăm `Line`/`Ellipse` XAML). Giữ **ma trận nhìn `_view`** biến đổi thế giới (mm, trục Y hướng lên) → màn hình (DIP, trục Y hướng xuống): $x_s = s \cdot x + o_x$, $y_s = -s \cdot y + o_y$. Lăn chuột gọi `_view.ScaleAt(...)` (zoom tại đúng con trỏ); kéo chuột phải gọi `_view.Translate(...)` (pan); di chuột lấy **ma trận nghịch đảo** `_view.Invert()` để đổi ngược tọa độ chuột màn hình → mm! |
| `Painter.cs` | **Bí quyết đồ họa CAD:** (1) Với hình học (`Polygon`, `Line`, `Circle`), gắn `g.Transform = _viewTransform` để WPF biến đổi tọa độ hình học *trước* khi vẽ nét → **độ dày `Pen` (tính bằng DIP) luôn không đổi khi zoom**. (2) Với chữ, dấu chặn dim, vòng tròn trục, đường dẫn `Leader`: chỉ đổi *điểm neo* sang màn hình qua `ToScreen(p)`, còn kích thước vẽ thẳng bằng DIP → **cỡ chữ không đổi khi zoom**. |
| `Hatch.cs` | Dùng `DrawingBrush` lặp ô (`TileMode.Tile`) với `ViewportUnits = Absolute` (ô mẫu cố định 14×14 DIP trên màn hình) → mật độ nét gạch bê tông không đổi khi zoom, giống hatch theo khổ giấy trong AutoCAD. |

---

## 3. Cách kết nối giao diện XAML ↔ C# (Code-behind & Events)

Trong 3 bài này, giáo trình dùng cách kết nối **Code-behind** (trực tiếp, dễ học nhất cho người mới trước khi lên MVVM Data Binding):

1. **Nối 2 nửa của cùng 1 lớp:**
   * Trong `MainWindow.xaml`: `x:Class="ontap_bai2.MainWindow"`
   * Trong `MainWindow.xaml.cs`: `public partial class MainWindow : Window`
   * Khi biên dịch, WPF tự sinh mã từ XAML rồi ghép với file `.cs` thành 1 lớp `MainWindow` hoàn chỉnh. Hàm `InitializeComponent()` trong constructor chịu trách nhiệm dựng giao diện từ XAML.
2. **Đặt tên để C# đọc/ghi giá trị (`x:Name`):**
   * XAML: `<TextBox x:Name="TxtA" Text="2000" />`
   * C#: đọc bằng `TxtA.Text`, ghi log bằng `TxtLog.Text = ...`, gán bản vẽ bằng `View.Scene = ...`.
3. **Gắn sự kiện nút bấm từ XAML → C#:**
   * XAML: `<Button Content="Zoom Extents" Click="btnZoomExtents_Click" />`
   * C#: `private void btnZoomExtents_Click(object sender, RoutedEventArgs e) => View.ZoomExtents();`
   * Với `CheckBox`: cần gắn **cả `Checked` và `Unchecked`** thì khi bỏ tích mới tự vẽ lại.
4. **Lắng nghe sự kiện từ Control tùy biến bằng Lambda (`+=`):**
   * Trong `DrawingView`: khai báo `public event Action<Point>? WorldMouseMove;`
   * Trong `MainWindow`: đăng ký `View.WorldMouseMove += p => TxtCursor.Text = ...;` (mẫu thiết kế **Observer Pattern**).
5. **Tái sử dụng kiểu dáng (`Window.Resources` & `StaticResource`):**
   * Định nghĩa `<Style x:Key="Field" TargetType="TextBox">` 1 lần ở đầu cửa sổ, sau đó gắn `Style="{StaticResource Field}"` cho hàng chục ô nhập.
6. **Ghi chú thêm về "Data Binding" trong WPF:**
   * Nếu sau này bạn học tiếp lên **MVVM**, thay vì đọc `TxtA.Text` bằng tay, bạn sẽ viết `Text="{Binding A}"` kết hợp `DataContext` và `INotifyPropertyChanged`. Còn với bài đồ họa 2D nhập xong bấm nút Vẽ (để tránh vẽ lại từng ký tự khi đang gõ dở số `2000`), cách Code-behind + `Model` bất biến (`init`) như Lab 05 là cực kỳ hợp lý và sạch sẽ!

---

## 4. Danh mục thư viện (`using`) thường dùng

| Thư viện (`using ...`) | Dùng để làm gì trong 3 bài này? |
| :--- | :--- |
| `System` | Kiểu cơ bản, `Math` (`Sin`, `Cos`, `Sqrt`, `Ceiling`, `Abs`, `Min`, `Max`, `Clamp`, `PI`), `Exception`, `FormatException`. |
| `System.Collections.Generic` | `List<T>` (mảng động co giãn), `HashSet<T>` (tập hợp không trùng). |
| `System.Linq` | Truy vấn danh sách gọn đẹp: `Select`, `Where`, `OrderBy`, `OrderByDescending`, `Take`, `First`, `ToHashSet`. |
| `System.Globalization` | `CultureInfo.InvariantCulture`: ép kiểu chuỗi sang `double` dùng dấu chấm `.` ổn định trên mọi máy Windows. |
| `System.Text` | `StringBuilder`: nối nhiều dòng văn bản cho khung log nhanh hơn cộng chuỗi `+`. |
| `System.IO` | `File`, `FileStream`: tạo và ghi tệp ảnh `.png` xuống ổ cứng. |
| `Microsoft.Win32` | `SaveFileDialog`: hộp thoại "Save As..." chuẩn của Windows. |
| `System.Windows` | `Window`, `Rect`, `Point`, `RoutedEventArgs` (cốt lõi WPF). |
| `System.Windows.Controls` | `TextBox`, `Button`, `CheckBox`, `TextBlock`... |
| `System.Windows.Media` | `Pen`, `Brush`, `SolidColorBrush`, `Colors`, `Color`, `DashStyle`, `Matrix`. |
| `System.Windows.Media.Imaging` | `PngBitmapEncoder`, `BitmapFrame`, `RenderTargetBitmap` (chụp và xuất ảnh PNG). |

---

## 5. Tổng hợp công thức toán & đồ họa của cả 3 bài

### Bài 1 – Dầm liền sàn & Nét cắt lìa (`SlabBeamSection`, `BreakLine`)
* Khoảng cách mép bê tông → tâm thép dọc: $a = c + \varnothing_{\text{đai}} + \varnothing/2$
* Chia đều $n$ thanh trong lòng dầm: $x_i = a + i \cdot \frac{b - 2a}{n - 1}$ ($i = 0 \dots n-1$)
* Khoảng hở thông thủy: $s_0 = \frac{b - 2a}{n - 1} - \varnothing$ (yêu cầu $\ge \max(\varnothing, 25)$ hàng dưới, $\ge \max(\varnothing, 30)$ hàng trên)
* Nét cắt lìa 6 điểm giữa $A, B$:
  $$\vec{u} = \frac{B - A}{|B - A|}, \quad \vec{n} = (-u_y; u_x), \quad M = \frac{A+B}{2}, \quad w = \frac{z}{2}$$
  6 đỉnh: $A - e\vec{u},\; M - w\vec{u},\; M - \frac{w}{2}\vec{u} + z\vec{n},\; M + \frac{w}{2}\vec{u} - z\vec{n},\; M + w\vec{u},\; B + e\vec{u}$.

### Bài 2 – Móng đơn 2 hình chiếu (`Footing`, `FootingScene`)
* Rải thanh theo bước trên cạnh dài $L$, bảo vệ $c$, bước thiết kế $s$:
  $$n = \left\lceil \frac{L - 2c}{s} \right\rceil + 1, \quad s' = \frac{L - 2c}{n - 1}, \quad p_i = -\frac{L}{2} + c + i\cdot s'$$
* Phép tịnh tiến mặt bằng xuống dưới mặt cắt: $T(x, y) = (x;\; y + \Delta y)$ với $\Delta y < 0$.
* Khối lượng thép đáy (hệ số $0.006165 \approx \frac{\pi}{4} \cdot 7850 \cdot 10^{-6}$ kg/m): $W = n \cdot \frac{L_{\text{thanh}}}{1000} \cdot 0.006165 \cdot \varnothing^2$ (kg).
* Thể tích bê tông móng: $V = A B h_1 + \frac{H - h_1}{6}\big[A B + (A + a')(B + b') + a' b'\big]$ với $a' = b_c + 2\cdot\text{NeckOffset},\; b' = h_c + 2\cdot\text{NeckOffset}$.

### Bài 3 – Cọc khoan nhồi tròn (`BoredPile`, `BoredPileScene`)
* Bốn bán kính đồng tâm:
  $$R_đ = \frac{D}{2} - c - \frac{\varnothing_đ}{2}, \quad R_t = \frac{D}{2} - c - \varnothing_đ - \frac{\varnothing}{2}, \quad R_g = R_t - \frac{\varnothing}{2} - \frac{\varnothing_g}{2}, \quad R_o = R_t - \frac{\varnothing}{2} - \varnothing_g - \frac{D_o}{2}$$
* Tọa độ cực: $\theta_i = 90^\circ - i \cdot \frac{360^\circ}{n}$, $P_i = (R_t \cos\theta_i;\; R_t \sin\theta_i)$ (đổi độ sang radian: $\text{rad} = \text{deg}\cdot\pi/180$).
* Khoảng hở thông thủy theo dây cung: $s_0 = 2 R_t \sin\left(\frac{180^\circ}{n}\right) - \varnothing \ge 100\text{ mm}$.
* Hàm lượng thép chủ: $\mu = \frac{n \varnothing^2}{D^2} \cdot 100\%$.
* Tung độ điểm gióng trên đường tròn tại $x = \pm(R - c)$: $y = \sqrt{R^2 - (R - c)^2}$ (để đường gióng không xuyên vào bê tông).

---

## 6. Từ điển nhanh các cú pháp C# mới hay gặp trong bài

| Cú pháp | Ý nghĩa dễ hiểu |
| :--- | :--- |
| `{ get; init; } = 200;` | Thuộc tính chỉ được gán lúc `new ... { ... }`, sau đó chỉ đọc. |
| `=>` | Viết gọn cho hàm/thuộc tính 1 dòng (Expression-bodied) hoặc hàm ẩn danh (Lambda `p => ...`). |
| `string?` / `int?` | Kiểu **Nullable**: cho phép nhận giá trị `null` (rỗng / không có). |
| `top[^1]` | Chỉ số tính từ cuối mảng/danh sách (`^1` = phần tử cuối cùng, `^3` = phần tử thứ 3 từ dưới lên). |
| `var (a, b) = ...;` | Tách **Tuple** ra 2 biến riêng lẻ `a` và `b` trong 1 dòng. |
| `using FileStream fs = ...;` | Tự động đóng file (`Dispose()`) ngay khi ra khỏi khối lệnh, chống rò rỉ tài nguyên. |
| `try { ... } catch (Exception ex)` | Bắt lỗi (ví dụ người dùng nhập chữ vào ô số) để chương trình báo lỗi nhẹ nhàng thay vì crash. |
| `$"Dầm {b:0}×{h:0}"` | **String Interpolation**: chèn thẳng giá trị biến vào chuỗi; `:0` làm tròn nguyên, `:0.##` tối đa 2 số lẻ. |
