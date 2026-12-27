// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề E: bộ đo tốc độ khung hình FPS trung bình trượt 30 frame, thời gian khung hình ms và bộ nhớ quản lý MB), đã biên dịch & kiểm chứng.
using System.Diagnostics;

namespace Tuyen;

/// <summary>Đo tốc độ khung hình thực (FPS) và thời gian mỗi khung hình (ms) theo cửa sổ trượt 30 frame.</summary>
public sealed class FpsMonitor
{
    private const int WindowSize = 30;
    private readonly double[] _frameMs = new double[WindowSize];
    private int _index, _count;
    private long _lastTicks;

    public double CurrentFps { get; private set; }
    public double AvgFrameMs { get; private set; }
    public double MemoryMb => GC.GetTotalMemory(false) / (1024.0 * 1024.0);

    public void Reset()
    {
        _index = 0; _count = 0; _lastTicks = Stopwatch.GetTimestamp();
        CurrentFps = 0; AvgFrameMs = 0;
    }

    /// <summary>Gọi trong mỗi nhịp CompositionTarget.Rendering để ghi nhận thời gian giữa 2 khung hình liên tiếp.</summary>
    public void Tick()
    {
        long now = Stopwatch.GetTimestamp();
        if (_lastTicks == 0) { _lastTicks = now; return; }
        double dtMs = (now - _lastTicks) * 1000.0 / Stopwatch.Frequency;
        _lastTicks = now;
        if (dtMs <= 0.1 || dtMs > 5000) return;

        _frameMs[_index] = dtMs;
        _index = (_index + 1) % WindowSize;
        if (_count < WindowSize) _count++;

        double sum = 0;
        for (int i = 0; i < _count; i++) sum += _frameMs[i];
        AvgFrameMs = sum / _count;
        CurrentFps = AvgFrameMs > 1e-3 ? 1000.0 / AvgFrameMs : 0;
    }
}
