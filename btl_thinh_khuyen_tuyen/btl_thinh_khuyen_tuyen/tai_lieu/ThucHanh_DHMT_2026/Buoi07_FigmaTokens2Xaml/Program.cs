/*
 * Học phần  : Đồ họa máy tính (Computer Graphics)
 * Bài       : Lab 07 (Buổi 7 – Thực hành 2) – FigmaTokens2Xaml
 * Tệp       : Program.cs – giao diện dòng lệnh
 * Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
 * Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
 *
 * Cách dùng:
 *   dotnet run -- <tệp.tokens.json> [-o <tệp.xaml>]
 *   dotnet run                         (không tham số: chuyển mọi tệp trong Samples/ sang thư mục out/)
 * Ví dụ:
 *   dotnet run -- Samples/Light.tokens.json -o ../MiniProject3D/Themes/Theme.Light.xaml
 */
using System.Text;
using FigmaTokens2Xaml;

Console.OutputEncoding = Encoding.UTF8;

var jobs = new List<(string input, string output)>();
if (args.Length == 0)
{
    string samples = Path.Combine(AppContext.BaseDirectory, "Samples");
    Directory.CreateDirectory("out");
    foreach (var f in Directory.GetFiles(samples, "*.json").OrderBy(x => x))
        jobs.Add((f, Path.Combine("out", Path.GetFileName(f).Replace(".tokens.json", "").Replace(".json", "") + ".xaml")));
}
else
{
    string input = args[0];
    int o = Array.IndexOf(args, "-o");
    string output = o >= 0 && o + 1 < args.Length ? args[o + 1] : Path.ChangeExtension(input.Replace(".tokens", ""), ".xaml");
    jobs.Add((input, output));
}

int exit = 0;
foreach (var (input, output) in jobs)
{
    Console.WriteLine($"▶ {Path.GetFileName(input)}");
    if (!File.Exists(input)) { Console.WriteLine($"  Không tìm thấy tệp {input}"); exit = 1; continue; }

    List<Token> tokens;
    try { tokens = TokenReader.Read(File.ReadAllText(input)); }
    catch (System.Text.Json.JsonException ex) { Console.WriteLine($"  JSON lỗi: {ex.Message}"); exit = 1; continue; }

    var errors = TokenReader.Resolve(tokens);
    var writer = new XamlWriter();
    string xaml = writer.Write(tokens, Path.GetFileName(input));

    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
    File.WriteAllText(output, xaml, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

    Console.WriteLine($"  {tokens.Count} token đọc được, {writer.Count} tài nguyên ghi ra {output}");
    foreach (var g in tokens.GroupBy(t => t.Type)) Console.WriteLine($"    {g.Key,-11}{g.Count(),4}");
    foreach (var e in errors) { Console.WriteLine($"  LỖI   {e}"); exit = 1; }
    foreach (var w in writer.Warnings) Console.WriteLine($"  CẢNH BÁO {w}");
}
return exit;
