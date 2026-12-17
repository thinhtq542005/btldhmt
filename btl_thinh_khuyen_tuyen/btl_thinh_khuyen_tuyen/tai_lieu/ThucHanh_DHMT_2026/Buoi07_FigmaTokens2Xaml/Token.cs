/*
 * Học phần  : Đồ họa máy tính (Computer Graphics)
 * Bài       : Lab 07 (Buổi 7 – Thực hành 2) – FigmaTokens2Xaml
 * Tệp       : Token.cs – mô hình một design token sau khi đọc từ JSON
 * Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
 * Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
 */
using System.Text.Json;

namespace FigmaTokens2Xaml;

/// <summary>Loại token theo DTCG (W3C Design Tokens Community Group, bản 2025.10).</summary>
public enum TokenType { Color, Dimension, Number, String, Boolean, FontFamily, FontWeight, Unknown }

/// <summary>
/// Một token: đường dẫn nhóm (ví dụ ["color", "primary"]), loại, giá trị gốc trong JSON.
/// Giá trị có thể là tham chiếu (alias) dạng "{color.blue.700}" – được giải ở <see cref="TokenReader.Resolve"/>.
/// </summary>
public sealed class Token
{
    public required string[] Path { get; init; }
    public TokenType Type { get; set; }
    public JsonElement RawValue { get; set; }
    public string? Description { get; init; }

    /// <summary>Giá trị đã giải alias (vẫn là JsonElement để giữ nguyên dạng số / chuỗi / object).</summary>
    public JsonElement? ResolvedValue { get; set; }

    /// <summary>Token này là alias của token khác (để ghi chú trong XAML).</summary>
    public string? AliasOf { get; set; }

    public string DottedPath => string.Join('.', Path);

    public override string ToString() => $"{DottedPath} ({Type})";
}
