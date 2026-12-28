// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề E: bộ đo tốc độ khung hình FPS trung bình trượt 30 frame, thời gian khung hình ms và bộ nhớ quản lý MB), đã biên dịch & kiểm chứng. Claude, 28/12/2026: viết lại cách tính FPS = số khung / thời gian thật (bản cũ lấy trung bình 1–2 khoảng ngắn nên báo sai hàng trăm FPS).
using System.Diagnostics;

namespace Tuyen;

/// <summary>
/// Đo tốc độ khung hình: FPS = số khung / thời gian thật đã trôi qua, kể cả lúc khựng.
/// CurrentFps tính trên khoảng 1 giây gần nhất (ô số đo); AverageFps tính từ khung đầu tiên sau Reset (Benchmark).
/// </summary>
public sealed class FpsMonitor
{
    private const double WindowSeconds = 1.0;
    private readonly List<double> _recent = new();   // thời điểm các khung gần đây (giây)
    private double _first, _last;

    /// <summary>Số khung đã vẽ sau khung mốc đầu tiên kể từ Reset.</summary>
    public int FrameCount { get; private set; } = -1;
    public double ElapsedSeconds => FrameCount > 0 ? _last - _first : 0;
    public double AverageFps => ElapsedSeconds > 0 ? FrameCount / ElapsedSeconds : 0;
    public double AverageFrameMs => FrameCount > 0 ? ElapsedSeconds * 1000.0 / FrameCount : 0;

    public double CurrentFps { get; private set; }
    public double CurrentFrameMs => CurrentFps > 0 ? 1000.0 / CurrentFps : 0;
    public double MemoryMb => GC.GetTotalMemory(false) / (1024.0 * 1024.0);

    public void Reset()
    {
        _recent.Clear();
        FrameCount = -1;
        CurrentFps = 0;
    }

    /// <summary>Gọi trong mỗi nhịp CompositionTarget.Rendering.</summary>
    public void Tick() => Tick(Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency);

    public void Tick(double nowSeconds)
    {
        if (FrameCount < 0) _first = nowSeconds;
        _last = nowSeconds;
        FrameCount++;

        _recent.Add(nowSeconds);
        // Giữ lại một mốc cũ hơn cửa sổ để một lần khựng dài vẫn được tính vào FPS.
        while (_recent.Count > 2 && _recent[1] < nowSeconds - WindowSeconds) _recent.RemoveAt(0);
        double span = nowSeconds - _recent[0];
        CurrentFps = span > 0 ? (_recent.Count - 1) / span : 0;
    }
}
