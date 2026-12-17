// Học phần Đồ họa máy tính (HUCE) – Lab 11b: sàn, tường và thư viện texture
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace Lab11b_SanTuongTexture;

/// <summary>Một vật liệu trong thư viện: ảnh texture + kích thước thật của một ô ảnh + độ bóng.</summary>
public sealed class TextureMaterial
{
    [JsonPropertyName("ten")] public string Name { get; set; } = "";
    [JsonPropertyName("tep")] public string File { get; set; } = "";
    [JsonPropertyName("rongO")] public double TileWidth { get; set; } = 1.0;   // một ô ảnh phủ bao nhiêu mét theo u
    [JsonPropertyName("caoO")] public double TileHeight { get; set; } = 1.0;   // … và theo v
    [JsonPropertyName("ks")] public double Specular { get; set; }              // hệ số phản xạ gương 0…1
    [JsonPropertyName("doBong")] public double Shininess { get; set; } = 16;   // số mũ n

    [JsonIgnore] public BitmapSource Image { get; set; }
    [JsonIgnore] public bool FromConfig { get; set; }
    [JsonIgnore] public string Info => Image == null ? "(không đọc được ảnh)"
        : $"{TileWidth:0.##} × {TileHeight:0.##} m  •  {Image.PixelWidth}×{Image.PixelHeight} px";
    public override string ToString() => Name;
}

/// <summary>Tệp cấu hình vatlieu.json: { "vatLieu": [ {...}, {...} ] }.</summary>
public sealed class MaterialConfig
{
    [JsonPropertyName("vatLieu")] public List<TextureMaterial> Materials { get; set; } = new();
}

public static class MaterialLibrary
{
    public const string ConfigFile = "vatlieu.json";
    private static readonly string[] ImageExt = { ".png", ".jpg", ".jpeg", ".bmp" };

    /// <summary>
    /// Tìm thư mục Textures: ưu tiên thư mục nằm cạnh tệp .csproj (sửa ảnh ở đó rồi bấm "Tải lại" là thấy ngay),
    /// nếu không có thì dùng bản sao trong thư mục chạy bin\…\Textures.
    /// </summary>
    public static string FindDefaultFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (int k = 0; k < 6 && dir != null; k++, dir = dir.Parent)
            if (dir.GetFiles("*.csproj").Length > 0 && Directory.Exists(Path.Combine(dir.FullName, "Textures")))
                return Path.Combine(dir.FullName, "Textures");
        return Path.Combine(AppContext.BaseDirectory, "Textures");
    }

    /// <summary>Đọc vatlieu.json (nếu có) rồi bổ sung mọi ảnh chưa khai báo trong thư mục. Mọi lỗi ghi vào log, không ném ngoại lệ.</summary>
    public static List<TextureMaterial> Load(string folder, List<string> log)
    {
        var list = new List<TextureMaterial>();
        if (!Directory.Exists(folder)) { log.Add($"Không thấy thư mục: {folder}"); return list; }

        // 1) Vật liệu khai báo trong vatlieu.json
        string cfg = Path.Combine(folder, ConfigFile);
        if (File.Exists(cfg))
        {
            try
            {
                var opt = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,   // cho phép ghi chú // trong tệp json
                    AllowTrailingCommas = true
                };
                var config = JsonSerializer.Deserialize<MaterialConfig>(File.ReadAllText(cfg), opt);
                foreach (var m in config?.Materials ?? new())
                {
                    m.FromConfig = true;
                    if (m.TileWidth <= 0 || m.TileHeight <= 0)
                    {
                        log.Add($"{m.Name}: kích thước ô phải > 0, tạm dùng 1 × 1 m");
                        m.TileWidth = m.TileHeight = 1;
                    }
                    list.Add(m);
                }
                log.Add($"Đọc {ConfigFile}: {list.Count} vật liệu.");
            }
            catch (Exception ex) { log.Add($"Lỗi đọc {ConfigFile}: {ex.Message}"); }
        }
        else log.Add($"Không có {ConfigFile}: mọi ảnh dùng ô 1 × 1 m.");

        // 2) Ảnh có trong thư mục nhưng chưa khai báo → thêm với ô 1 × 1 m
        var declared = new HashSet<string>(list.Select(m => m.File), StringComparer.OrdinalIgnoreCase);
        foreach (string path in Directory.GetFiles(folder).OrderBy(p => p))
        {
            string name = Path.GetFileName(path);
            if (!ImageExt.Contains(Path.GetExtension(path).ToLowerInvariant()) || declared.Contains(name)) continue;
            list.Add(new TextureMaterial { Name = Path.GetFileNameWithoutExtension(path), File = name });
            log.Add($"{name}: chưa khai báo trong {ConfigFile}, dùng ô 1 × 1 m.");
        }

        // 3) Đọc ảnh
        foreach (var m in list)
        {
            string path = Path.Combine(folder, m.File);
            try { m.Image = LoadImage(path); }
            catch (Exception ex)
            {
                log.Add($"{m.Name}: không đọc được \"{m.File}\" ({ex.GetType().Name}) → dùng ảnh caro thay thế.");
                m.Image = FallbackChecker();
            }
        }
        return list;
    }

    /// <summary>
    /// Đọc ảnh từ đĩa. CacheOption = OnLoad: đọc hết vào bộ nhớ rồi đóng tệp ngay
    /// (nếu không, tệp bị khóa và sinh viên không ghi đè ảnh được khi chương trình đang chạy).
    /// Freeze(): ảnh thành bất biến, dùng chung an toàn và vẽ nhanh hơn.
    /// </summary>
    public static BitmapSource LoadImage(string path)
    {
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.UriSource = new Uri(Path.GetFullPath(path));
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.CreateOptions = BitmapCreateOptions.IgnoreImageCache;   // "Tải lại" đọc lại tệp, không lấy bản cũ trong bộ nhớ đệm
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
    }

    /// <summary>
    /// Tạo vật liệu WPF từ một mục thư viện.
    /// UV của lưới đo bằng mét, nên đặt Viewport = (0, 0, rộng ô, cao ô) theo đơn vị tuyệt đối:
    /// một ảnh phủ đúng rongO × caoO mét và lặp lại (TileMode.Tile) trên toàn mặt.
    /// byMetre = false: kéo giãn MỘT ảnh lên toàn bộ phần mô hình (để so sánh – thường là sai).
    /// </summary>
    public static Material CreateMaterial(TextureMaterial m, bool byMetre)
    {
        var brush = new ImageBrush(m.Image) { Stretch = Stretch.Fill, TileMode = TileMode.Tile };
        if (byMetre)
        {
            brush.ViewportUnits = BrushMappingMode.Absolute;
            brush.Viewport = new Rect(0, 0, m.TileWidth, m.TileHeight);
        }
        brush.Freeze();

        var group = new MaterialGroup();
        group.Children.Add(new DiffuseMaterial(brush));
        if (m.Specular > 0)
        {
            byte k = (byte)Math.Round(255 * Math.Clamp(m.Specular, 0, 1));
            group.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(k, k, k)), m.Shininess));
        }
        group.Freeze();
        return group;
    }

    /// <summary>Ảnh caro 2 × 2 ô dùng khi tệp ảnh hỏng hoặc thiếu.</summary>
    public static BitmapSource FallbackChecker()
    {
        const int n = 64;
        var px = new byte[n * n * 4];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                bool dark = (x < n / 2) ^ (y < n / 2);
                int i = (y * n + x) * 4;
                px[i] = dark ? (byte)200 : (byte)255; px[i + 1] = dark ? (byte)0 : (byte)255; px[i + 2] = dark ? (byte)200 : (byte)255; px[i + 3] = 255;
            }
        var bmp = BitmapSource.Create(n, n, 96, 96, PixelFormats.Bgra32, null, px, n * 4);
        bmp.Freeze();
        return bmp;
    }
}
