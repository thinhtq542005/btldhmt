/*
 * Học phần  : Đồ họa máy tính (Computer Graphics)
 * Bài       : Lab 07 (Buổi 7 – Thực hành 2) – FigmaTokens2Xaml
 * Tệp       : TokenReader.cs – đọc tệp DTCG JSON, làm phẳng cây nhóm, giải tham chiếu (alias)
 * Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
 * Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
 *
 * Định dạng đầu vào (DTCG): cây JSON lồng nhau; nút nào có khóa "$value" là token, còn lại là nhóm.
 *   { "color": { "$type": "color",
 *                "primary": { "$value": "#1565C0" },
 *                "text":    { "$value": "{color.neutral.900}" } } }
 * "$type" khai báo ở nhóm được kế thừa cho mọi token con. Khóa bắt đầu bằng "$" (ví dụ $extensions,
 * $description) không phải tên token. Figma (Variables → Export) xuất mỗi mode thành một tệp.
 */
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FigmaTokens2Xaml;

public static partial class TokenReader
{
    [GeneratedRegex(@"^\{([^{}]+)\}$")]
    private static partial Regex AliasRegex();

    public static List<Token> Read(string jsonText)
    {
        var options = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
        using var doc = JsonDocument.Parse(jsonText, options);
        var list = new List<Token>();
        Walk(doc.RootElement, new List<string>(), inheritedType: null, list);
        return list;
    }

    private static void Walk(JsonElement node, List<string> path, string? inheritedType, List<Token> output)
    {
        if (node.ValueKind != JsonValueKind.Object) return;

        string? groupType = node.TryGetProperty("$type", out var t) && t.ValueKind == JsonValueKind.String
            ? t.GetString() : inheritedType;

        if (node.TryGetProperty("$value", out var value))
        {
            output.Add(new Token
            {
                Path = path.ToArray(),
                Type = ParseType(groupType, value),
                // Clone: JsonElement sống cùng JsonDocument; Clone() cho phép dùng sau khi document bị hủy
                RawValue = value.Clone(),
                Description = node.TryGetProperty("$description", out var d) ? d.GetString() : null
            });
            return;
        }

        foreach (var prop in node.EnumerateObject())
        {
            if (prop.Name.StartsWith('$')) continue;      // $type, $description, $extensions...
            path.Add(prop.Name);
            Walk(prop.Value, path, groupType, output);
            path.RemoveAt(path.Count - 1);
        }
    }

    private static TokenType ParseType(string? type, JsonElement value) => type?.ToLowerInvariant() switch
    {
        "color" => TokenType.Color,
        "dimension" => TokenType.Dimension,
        "number" => TokenType.Number,
        "string" => TokenType.String,
        "boolean" => TokenType.Boolean,
        "fontfamily" => TokenType.FontFamily,
        "fontweight" => TokenType.FontWeight,
        // Không có $type: đoán theo giá trị (một số plugin cũ bỏ $type)
        null => value.ValueKind switch
        {
            JsonValueKind.Number => TokenType.Number,
            JsonValueKind.True or JsonValueKind.False => TokenType.Boolean,
            JsonValueKind.String when value.GetString()!.StartsWith('#') => TokenType.Color,
            JsonValueKind.String => TokenType.String,
            _ => TokenType.Unknown
        },
        _ => TokenType.Unknown
    };

    /// <summary>
    /// Giải alias "{a.b.c}" lần theo chuỗi tham chiếu. Báo lỗi khi tham chiếu không tồn tại hoặc vòng lặp
    /// (a → b → a). Token alias không khai báo $type sẽ nhận loại của token đích.
    /// </summary>
    public static List<string> Resolve(List<Token> tokens)
    {
        var errors = new List<string>();
        var byPath = tokens.ToDictionary(x => x.DottedPath, StringComparer.Ordinal);

        foreach (var token in tokens)
        {
            var visited = new List<string> { token.DottedPath };
            var current = token;
            while (true)
            {
                var alias = AsAlias(current.RawValue);
                if (alias is null) break;
                if (!byPath.TryGetValue(alias, out var target))
                {
                    errors.Add($"{token.DottedPath}: không tìm thấy token được tham chiếu {{{alias}}}");
                    current = null!;
                    break;
                }
                if (visited.Contains(alias))
                {
                    errors.Add($"{token.DottedPath}: tham chiếu vòng {string.Join(" → ", visited)} → {alias}");
                    current = null!;
                    break;
                }
                visited.Add(alias);
                token.AliasOf ??= alias;
                current = target;
            }
            if (current is null) continue;
            token.ResolvedValue = current.RawValue;
            if (token.Type == TokenType.Unknown) token.Type = current.Type;
        }
        return errors;
    }

    private static string? AsAlias(JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.String) return null;
        var m = AliasRegex().Match(value.GetString()!);
        return m.Success ? m.Groups[1].Value : null;
    }
}
