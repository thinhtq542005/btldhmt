// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề E: cấu hình bật/tắt 3 kỹ thuật tối ưu và xuất bảng số liệu Benchmark FPS sang CSV), đã kiểm chứng bằng Tuyen.Tests/TopicBETests.cs.
using System.Globalization;
using System.Text;

namespace Tuyen.Core.Performance;

/// <summary>Bộ công tắc bật/tắt độc lập 3 kỹ thuật tối ưu hiệu năng (Chủ đề E).</summary>
public sealed record OptimizationFlags(bool UseBatching, bool UseFreeze, bool UseFrustumCulling)
{
    public string Label
    {
        get
        {
            var parts = new List<string>();
            if (UseBatching) parts.Add("Batching");
            if (UseFreeze) parts.Add("Freeze");
            if (UseFrustumCulling) parts.Add("FrustumCulling");
            return parts.Count == 0 ? "Baseline (Không tối ưu)" : string.Join(" + ", parts);
        }
    }
}

/// <summary>Một dòng kết quả đo hiệu năng cho bảng báo cáo Chương 3.</summary>
public sealed record BenchmarkRow(
    string ConfigName,
    int TotalElements,
    int VisibleElements,
    double CulledPercent,
    int DrawCalls,
    int TrianglesDrawn,
    double BuildMs,
    double AvgFps,
    double AvgFrameMs,
    double MemoryMb);

/// <summary>Tiện ích xuất bảng kết quả Benchmark ra định dạng CSV.</summary>
public static class BenchmarkModels
{
    public static string ToCsv(IEnumerable<BenchmarkRow> rows)
    {
        var ic = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("CauHinh,TongCauKien,HienThi,CulledPercent,DrawCalls,TamGiacVe,BuildMs,AvgFPS,AvgFrameMs,RamMB");
        foreach (BenchmarkRow r in rows)
        {
            sb.AppendLine(string.Join(",",
                $"\"{r.ConfigName}\"",
                r.TotalElements,
                r.VisibleElements,
                r.CulledPercent.ToString("0.0", ic),
                r.DrawCalls,
                r.TrianglesDrawn,
                r.BuildMs.ToString("0.00", ic),
                r.AvgFps.ToString("0.0", ic),
                r.AvgFrameMs.ToString("0.00", ic),
                r.MemoryMb.ToString("0.0", ic)));
        }
        return sb.ToString();
    }
}
