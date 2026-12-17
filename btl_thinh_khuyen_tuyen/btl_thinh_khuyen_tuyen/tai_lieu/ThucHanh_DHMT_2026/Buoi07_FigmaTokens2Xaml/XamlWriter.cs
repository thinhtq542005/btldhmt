/*
 * Học phần  : Đồ họa máy tính (Computer Graphics)
 * Bài       : Lab 07 (Buổi 7 – Thực hành 2) – FigmaTokens2Xaml
 * Tệp       : XamlWriter.cs – sinh ResourceDictionary theo quy ước tên của Lab 06 (Themes/Tokens.xaml)
 * Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
 * Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
 *
 * Quy tắc ánh xạ (Figma / DTCG → WPF):
 *   color                        → <Color x:Key="Color.X"> + <SolidColorBrush x:Key="Brush.X">
 *   dimension/number, nhóm pad*  → <Thickness>          (Pad.Panel)
 *   dimension/number, nhóm radius→ <CornerRadius>       (Radius.Control)
 *   dimension/number khác        → <sys:Double>         (Space.2, Size.Tool, Font.Body)
 *   fontFamily                   → <FontFamily>; fontWeight → <FontWeight>; string → <sys:String>; boolean → <sys:Boolean>
 * Tên khóa: từng đoạn đường dẫn viết PascalCase, nối bằng dấu chấm ("text-muted" → "TextMuted").
 * Màu CSS/DTCG viết #RRGGBBAA, WPF viết #AARRGGBB → phải đảo vị trí kênh alpha.
 */
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace FigmaTokens2Xaml;

public sealed class XamlWriter
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public List<string> Warnings { get; } = new();
    public int Count { get; private set; }

    public string Write(IEnumerable<Token> tokens, string sourceName)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!--");
        sb.AppendLine("    TỆP SINH TỰ ĐỘNG bởi FigmaTokens2Xaml (Lab 07 – Đồ họa máy tính, HUCE). Không sửa tay:");
        sb.AppendLine("    sửa biến trong Figma → Export → chạy lại công cụ.");
        sb.AppendLine($"    Nguồn: {Escape(sourceName)}");
        sb.AppendLine("-->");
        sb.AppendLine("<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"");
        sb.AppendLine("                    xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"");
        sb.AppendLine("                    xmlns:sys=\"clr-namespace:System;assembly=mscorlib\">");

        var keys = new HashSet<string>(StringComparer.Ordinal);
        var brushes = new List<string>();
        string? lastGroup = null;

        foreach (var token in tokens)
        {
            if (token.ResolvedValue is not JsonElement v) continue;
            string group = token.Path.Length > 0 ? token.Path[0] : "";
            if (group != lastGroup)
            {
                sb.AppendLine();
                sb.AppendLine($"    <!-- {Escape(group)} -->");
                lastGroup = group;
            }
            string note = token.AliasOf is null ? "" : $"  <!-- = {{{Escape(token.AliasOf)}}} -->";
            string? line = token.Type switch
            {
                TokenType.Color => ColorLine(token, v, keys, brushes),
                TokenType.Dimension or TokenType.Number => NumberLine(token, v, keys),
                // Figma không có kiểu padding 4 cạnh: lưu dạng chuỗi CSS "4px 8px" trong nhóm pad
                TokenType.String when group.StartsWith("pad", StringComparison.OrdinalIgnoreCase) => NumberLine(token, v, keys),
                TokenType.FontFamily => Simple(token, keys, "FontFamily", FontFamilyText(v)),
                TokenType.FontWeight => Simple(token, keys, "FontWeight", FontWeightText(token, v)),
                TokenType.String => Simple(token, keys, "sys:String", v.ValueKind == JsonValueKind.String ? v.GetString() : v.GetRawText()),
                TokenType.Boolean => Simple(token, keys, "sys:Boolean", v.ValueKind == JsonValueKind.True ? "True" : "False"),
                _ => Skip(token, "loại token chưa hỗ trợ")
            };
            if (line is not null) sb.AppendLine("    " + line + note);
        }

        if (brushes.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("    <!-- Brush tương ứng từng màu (dùng cho Background, Foreground, BorderBrush...) -->");
            foreach (var b in brushes) sb.AppendLine("    " + b);
        }
        sb.AppendLine("</ResourceDictionary>");
        return sb.ToString();
    }

    // ------------------------------------------------------------------ màu
    private string? ColorLine(Token t, JsonElement v, HashSet<string> keys, List<string> brushes)
    {
        string? argb = ToWpfColor(v);
        if (argb is null) return Skip(t, $"giá trị màu không đọc được: {v.GetRawText()}");

        // Bỏ đoạn đầu "color"/"colors" để tên gọn: color.text.muted → Color.Text.Muted
        var tail = t.Path.Length > 1 && t.Path[0].ToLowerInvariant() is "color" or "colors" or "colour" ? t.Path[1..] : t.Path;
        string name = string.Join('.', tail.Select(Pascal));
        string colorKey = "Color." + name, brushKey = "Brush." + name;
        if (!AddKey(keys, colorKey, t) || !AddKey(keys, brushKey, t)) return null;

        brushes.Add($"<SolidColorBrush x:Key=\"{brushKey}\" Color=\"{{StaticResource {colorKey}}}\"/>");
        Count++;
        return $"<Color x:Key=\"{colorKey}\">{argb}</Color>";
    }

    /// <summary>
    /// Nhận "#RGB", "#RRGGBB", "#RRGGBBAA" (thứ tự CSS) hoặc object DTCG 2025.10
    /// { "colorSpace": "srgb", "components": [r, g, b] (0–1), "alpha": a, "hex": "#rrggbb" }.
    /// Trả về chuỗi WPF "#AARRGGBB" (hoặc "#RRGGBB" khi không trong suốt).
    /// </summary>
    public static string? ToWpfColor(JsonElement v)
    {
        double a = 1;
        byte r, g, b;
        if (v.ValueKind == JsonValueKind.String)
        {
            string s = v.GetString()!.Trim().TrimStart('#');
            if (s.Length == 3 || s.Length == 4) s = string.Concat(s.Select(c => $"{c}{c}"));
            if (s.Length != 6 && s.Length != 8) return null;
            if (!uint.TryParse(s, NumberStyles.HexNumber, Inv, out _)) return null;
            r = Convert.ToByte(s[0..2], 16); g = Convert.ToByte(s[2..4], 16); b = Convert.ToByte(s[4..6], 16);
            if (s.Length == 8) a = Convert.ToByte(s[6..8], 16) / 255.0;          // CSS: alpha ở CUỐI
        }
        else if (v.ValueKind == JsonValueKind.Object)
        {
            if (v.TryGetProperty("alpha", out var al) && al.ValueKind == JsonValueKind.Number) a = al.GetDouble();
            bool srgb = !v.TryGetProperty("colorSpace", out var cs) || cs.GetString() == "srgb";
            if (srgb && v.TryGetProperty("components", out var comp) && comp.ValueKind == JsonValueKind.Array
                && comp.GetArrayLength() == 3 && comp.EnumerateArray().All(c => c.ValueKind == JsonValueKind.Number))
            {
                var c = comp.EnumerateArray().Select(x => (byte)Math.Round(Math.Clamp(x.GetDouble(), 0, 1) * 255)).ToArray();
                (r, g, b) = (c[0], c[1], c[2]);
            }
            else if (v.TryGetProperty("hex", out var hex) && hex.ValueKind == JsonValueKind.String)
            {
                // Không gian màu khác sRGB (display-p3...): dùng "hex" dự phòng mà DTCG yêu cầu kèm theo
                using var tmp = JsonDocument.Parse($"\"{hex.GetString()}\"");
                var rgb = ToWpfColor(tmp.RootElement);
                if (rgb is null) return null;
                r = Convert.ToByte(rgb[^6..^4], 16); g = Convert.ToByte(rgb[^4..^2], 16); b = Convert.ToByte(rgb[^2..], 16);
            }
            else return null;
        }
        else return null;

        byte aa = (byte)Math.Round(Math.Clamp(a, 0, 1) * 255);
        return aa == 255 ? $"#{r:X2}{g:X2}{b:X2}" : $"#{aa:X2}{r:X2}{g:X2}{b:X2}";   // WPF: alpha ở ĐẦU
    }

    // ------------------------------------------------------------------ số, kích thước
    private string? NumberLine(Token t, JsonElement v, HashSet<string> keys)
    {
        string group0 = t.Path[0].ToLowerInvariant();
        if (group0.StartsWith("pad") && v.ValueKind == JsonValueKind.String && v.GetString()!.Trim().Contains(' '))
        {
            // Viết tắt kiểu CSS "trên phải dưới trái" (1–4 giá trị) → WPF Thickness "trái,trên,phải,dưới"
            string? th = CssToThickness(v.GetString()!);
            if (th is null) return Skip(t, $"padding không đọc được: {v.GetString()}");
            string k = string.Join('.', t.Path.Select(Pascal));
            if (!AddKey(keys, k, t)) return null;
            Count++;
            return $"<Thickness x:Key=\"{k}\">{th}</Thickness>";
        }
        double? n = ToDip(v, out string? unitWarning);
        if (n is null) return Skip(t, $"giá trị số không đọc được: {v.GetRawText()}");
        if (unitWarning is not null) Warnings.Add($"{t.DottedPath}: {unitWarning}");

        string key = string.Join('.', t.Path.Select(Pascal));
        if (!AddKey(keys, key, t)) return null;
        string num = n.Value.ToString("0.###", Inv);
        string group = t.Path[0].ToLowerInvariant();
        Count++;
        if (group.StartsWith("pad")) return $"<Thickness x:Key=\"{key}\">{num}</Thickness>";
        if (group.StartsWith("radius") || group.StartsWith("corner")) return $"<CornerRadius x:Key=\"{key}\">{num}</CornerRadius>";
        return $"<sys:Double x:Key=\"{key}\">{num}</sys:Double>";
    }

    /// <summary>
    /// Đổi sang đơn vị độc lập thiết bị của WPF (DIP = 1/96 inch). Ở tỷ lệ 1x, 1 px Figma = 1 DIP.
    /// Chấp nhận 8, "8px", "0.5rem" và object DTCG { "value": 8, "unit": "px" }; 1 rem = 16 px.
    /// </summary>
    public static double? ToDip(JsonElement v, out string? warning)
    {
        warning = null;
        double value; string unit = "px";
        switch (v.ValueKind)
        {
            case JsonValueKind.Number: value = v.GetDouble(); break;
            case JsonValueKind.String:
                string s = v.GetString()!.Trim();
                int i = s.Length; while (i > 0 && char.IsLetter(s[i - 1])) i--;
                if (!double.TryParse(s[..i], NumberStyles.Float, Inv, out value)) return null;
                if (i < s.Length) unit = s[i..];
                break;
            case JsonValueKind.Object when v.TryGetProperty("value", out var val) && val.ValueKind == JsonValueKind.Number:
                value = val.GetDouble();
                if (v.TryGetProperty("unit", out var u)) unit = u.GetString() ?? "px";
                break;
            default: return null;
        }
        switch (unit)
        {
            case "px": return value;
            case "rem": return value * 16;
            default: warning = $"đơn vị '{unit}' chưa hỗ trợ, giữ nguyên số"; return value;
        }
    }

    /// <summary>CSS: "8" | "4 8" | "4 8 2" | "4 8 2 6" (trên phải dưới trái) → WPF "trái,trên,phải,dưới".</summary>
    public static string? CssToThickness(string css)
    {
        var p = css.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x =>
        {
            using var d = JsonDocument.Parse($"\"{x}\"");
            return ToDip(d.RootElement, out _);
        }).ToArray();
        if (p.Length is < 1 or > 4 || p.Any(x => x is null)) return null;
        double top = p[0]!.Value, right = p.Length > 1 ? p[1]!.Value : top,
               bottom = p.Length > 2 ? p[2]!.Value : top, left = p.Length > 3 ? p[3]!.Value : right;
        return string.Join(',', new[] { left, top, right, bottom }.Select(x => x.ToString("0.###", Inv)));
    }

    // ------------------------------------------------------------------ font
    private static string FontFamilyText(JsonElement v) => v.ValueKind == JsonValueKind.Array
        ? string.Join(", ", v.EnumerateArray().Select(x => x.GetString()))          // danh sách dự phòng
        : v.GetString() ?? "";

    private string? FontWeightText(Token t, JsonElement v)
    {
        int w = v.ValueKind == JsonValueKind.Number ? v.GetInt32() : (v.GetString()?.ToLowerInvariant()) switch
        {
            "thin" => 100, "extra-light" or "extralight" => 200, "light" => 300, "normal" or "regular" => 400,
            "medium" => 500, "semi-bold" or "semibold" => 600, "bold" => 700, "extra-bold" or "extrabold" => 800,
            "black" => 900, _ => 400
        };
        return w switch
        {
            <= 100 => "Thin", <= 200 => "ExtraLight", <= 300 => "Light", <= 400 => "Normal", <= 500 => "Medium",
            <= 600 => "SemiBold", <= 700 => "Bold", <= 800 => "ExtraBold", _ => "Black"
        };
    }

    // ------------------------------------------------------------------ tiện ích
    private string? Simple(Token t, HashSet<string> keys, string element, string? text)
    {
        string key = string.Join('.', t.Path.Select(Pascal));
        if (text is null || !AddKey(keys, key, t)) return null;
        Count++;
        return $"<{element} x:Key=\"{key}\">{Escape(text)}</{element}>";
    }

    private string? Skip(Token t, string reason)
    {
        Warnings.Add($"{t.DottedPath}: bỏ qua – {reason}");
        return null;
    }

    private bool AddKey(HashSet<string> keys, string key, Token t)
    {
        if (keys.Add(key)) return true;
        Warnings.Add($"{t.DottedPath}: trùng khóa {key} – bỏ qua");
        return false;
    }

    /// <summary>"text-muted" → "TextMuted", "panel_left" → "PanelLeft", "Primary 500" → "Primary500".</summary>
    public static string Pascal(string segment)
    {
        var parts = segment.Split(new[] { '-', '_', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(parts.Select(p => char.ToUpperInvariant(p[0]) + p[1..]));
    }

    private static string Escape(string s) => s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("--", "‑‑");
}
