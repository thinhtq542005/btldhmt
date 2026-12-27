// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Model/Sections.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: chỉ namespace.
using System.Globalization;
namespace EtabsMini.Core;

/// <summary>Hợp đồng của mọi tiết diện: Extruder chỉ cần Outline().</summary>
public interface ISection
{
    string Name { get; }
    double Area { get; }                 // m²
    /// <summary>Đường biên trong hệ (y theo trục 3, z theo trục 2), đơn vị m. Gốc: giữa mặt trên.</summary>
    IReadOnlyList<P2> Outline();
}

/// <summary>Tiết diện chữ nhật b × h (m).</summary>
public sealed record RectSection(double B, double H) : ISection
{
    public string Name => FormattableString.Invariant($"{B * 1000:0}x{H * 1000:0}");
    public double Area => B * H;
    public IReadOnlyList<P2> Outline() => new P2[] { new(-B / 2, 0), new(B / 2, 0), new(B / 2, -H), new(-B / 2, -H) };
}

/// <summary>Tiết diện thép chữ I: cao h, rộng cánh bf, dày bụng tw, dày cánh tf (m) – 12 đỉnh.</summary>
public sealed record ISectionShape(double H, double Bf, double Tw, double Tf) : ISection
{
    public string Name => FormattableString.Invariant($"I{H * 1000:0}x{Bf * 1000:0}x{Tw * 1000:0}x{Tf * 1000:0}");
    public double Area => 2 * Bf * Tf + (H - 2 * Tf) * Tw;
    public IReadOnlyList<P2> Outline()
    {
        double b = Bf / 2, w = Tw / 2;
        return new P2[] { new(-b, 0), new(b, 0), new(b, -Tf), new(w, -Tf), new(w, -H + Tf), new(b, -H + Tf),
                          new(b, -H), new(-b, -H), new(-b, -H + Tf), new(-w, -H + Tf), new(-w, -Tf), new(-b, -Tf) };
    }
}

public static class SectionFactory
{
    /// <summary>"300x500" → chữ nhật; "I400x200x8x13" → chữ I (đơn vị mm).</summary>
    public static ISection Parse(string name)
    {
        string s = name.Trim();
        double[] v = s.TrimStart('I', 'i').Split('x', 'X').Select(t => double.Parse(t, CultureInfo.InvariantCulture) / 1000).ToArray();
        if (v.Any(d => d <= 0)) throw new FormatException("Kích thước tiết diện phải dương: " + name);
        if (s.StartsWith("I", StringComparison.OrdinalIgnoreCase) && v.Length == 4) return new ISectionShape(v[0], v[1], v[2], v[3]);
        if (v.Length == 2) return new RectSection(v[0], v[1]);
        throw new FormatException("Không hiểu tên tiết diện: " + name);
    }
}

/// <summary>Vật liệu: tên và khối lượng riêng (kg/m³). Màu hiển thị do tầng hiển thị quyết định.</summary>
public sealed record MaterialDef(string Name, double Density)
{
    public static readonly MaterialDef Concrete = new("B25", 2500);
    public static readonly MaterialDef Steel = new("CT3", 7850);
    public static MaterialDef ByName(string name) => name == Steel.Name ? Steel : name == Concrete.Name ? Concrete : new MaterialDef(name, 2500);
}
