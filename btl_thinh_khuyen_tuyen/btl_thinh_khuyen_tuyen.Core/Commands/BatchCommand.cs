// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (lệnh gộp theo mẫu Composite + Command), đã kiểm chứng: Tests đổi 60 cột sang 400x500 rồi Undo trả về thể tích cũ.
namespace EtabsMini.Core;

/// <summary>Lệnh gộp: nhiều lệnh con là một bước Undo/Redo (ví dụ đổi tiết diện của mọi cấu kiện đang chọn).</summary>
public sealed class BatchCommand : IUndoableCommand
{
    private readonly List<IUndoableCommand> _items;
    public BatchCommand(IEnumerable<IUndoableCommand> items) { _items = items.ToList(); }
    public int Count => _items.Count;
    public void Execute() { foreach (var c in _items) c.Execute(); }
    public void Undo() { for (int k = _items.Count - 1; k >= 0; k--) _items[k].Undo(); }
}
