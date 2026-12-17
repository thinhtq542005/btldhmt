# Lab 07 – FigmaTokens2Xaml

Học phần **Đồ họa máy tính** – Buổi 7 (Thực hành 2). ThS. Nguyễn Văn Hải, hainv1@huce.edu.vn, NCM Tin học Xây dựng – HUCE.

Công cụ dòng lệnh chuyển **Figma Variables** (xuất ra JSON theo định dạng DTCG – W3C Design Tokens Community Group, bản 2025.10)
thành **ResourceDictionary XAML** theo quy ước tên của Lab 06 (`Color.*`, `Brush.*`, `Space.*`, `Pad.*`, `Radius.*`, `Font.*`).

## Chạy

```
dotnet run                                              # chuyển mọi tệp Samples/*.json → out/*.xaml
dotnet run -- Samples/Light.tokens.json -o Light.xaml   # một tệp
```

Ứng dụng console .NET 8 thuần, **không cần gói NuGet**, chạy trên Windows, macOS, Linux.

## Xuất biến từ Figma

1. Bảng **Local variables** → chọn collection → menu → **Export** (mỗi mode một tệp JSON).
   Phiên bản Figma chưa có nút này: dùng plugin xuất DTCG, hoặc viết tay theo `Samples/Light.tokens.json`.
2. Chạy công cụ cho từng tệp mode: `Light.tokens.json → Themes/Theme.Light.xaml`, `Dark.tokens.json → Themes/Theme.Dark.xaml`.
3. Thêm từ điển vào `App.xaml` **trước** `Controls.xaml`.

## Quy tắc ánh xạ

| DTCG | XAML |
|---|---|
| `color` | `<Color x:Key="Color.X">` và `<SolidColorBrush x:Key="Brush.X">` |
| `dimension`/`number` trong nhóm `pad…` | `<Thickness>` (chuỗi CSS "4px 8px" → "8,4,8,4") |
| `dimension`/`number` trong nhóm `radius…` | `<CornerRadius>` |
| `dimension`/`number` khác | `<sys:Double>` (px = DIP; 1 rem = 16) |
| `fontFamily`, `fontWeight`, `string`, `boolean` | `FontFamily`, `FontWeight`, `sys:String`, `sys:Boolean` |

Alias `{nhom.ten}` được giải theo chuỗi tham chiếu; báo lỗi khi không tìm thấy hoặc tham chiếu vòng (thử `Samples/LoiMau.tokens.json`).
Màu 8 chữ số: CSS/DTCG `#RRGGBBAA` → WPF `#AARRGGBB`.

## Cấu trúc

| Tệp | Vai trò |
|---|---|
| `Program.cs` | Dòng lệnh, in thống kê, lỗi, cảnh báo |
| `TokenReader.cs` | Đọc JSON (System.Text.Json), làm phẳng cây nhóm, kế thừa `$type`, giải alias |
| `XamlWriter.cs` | Sinh XAML, đổi màu, đơn vị, padding; kiểm tra trùng khóa |
| `Token.cs` | Mô hình token |
| `Samples/` | `Light`, `Dark` (theo bảng màu Lab 06), `LoiMau` (tệp lỗi cố ý) |

## Hạn chế (gợi ý mở rộng)

- Chưa đọc tham chiếu sang **tệp khác** (biến của collection khác): gộp các tệp hoặc mở rộng `TokenReader`.
- Chưa xuất `typography` dạng composite, `shadow`, `gradient` của DTCG.
- Tên khóa trùng sau khi đổi PascalCase bị bỏ qua và cảnh báo.
