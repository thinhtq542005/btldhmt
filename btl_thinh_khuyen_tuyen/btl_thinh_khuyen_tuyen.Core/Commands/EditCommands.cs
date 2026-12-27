// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (lệnh đổi chiều dày, đổi lỗ sàn, thay cả trạng thái mô hình), đã kiểm chứng: Tests kiểm Undo/Redo của từng lệnh.
namespace EtabsMini.Core;

/// <summary>Đổi chiều dày sàn hoặc tường.</summary>
public sealed class ChangeThicknessCommand : IUndoableCommand
{
    private readonly StructuralModel _m; private readonly StructuralElement _e; private readonly double _new; private double _old;
    public ChangeThicknessCommand(StructuralModel m, StructuralElement e, double thickness)
    {
        if (e is not (Slab or Wall)) throw new ArgumentException("Chỉ sàn và tường có chiều dày");
        if (thickness <= 0) throw new ArgumentException("Chiều dày phải dương");
        _m = m; _e = e; _new = thickness;
    }
    public void Execute() { _old = _e is Slab s ? s.Thickness : ((Wall)_e).Thickness; Set(_new); }
    public void Undo() => Set(_old);
    private void Set(double t) { if (_e is Slab s) s.Thickness = t; else ((Wall)_e).Thickness = t; _m.NotifyChanged(_e); }
}

/// <summary>Thay danh sách lỗ mở của một tấm sàn (thêm lỗ hoặc lấp hết lỗ).</summary>
public sealed class ChangeOpeningsCommand : IUndoableCommand
{
    private readonly StructuralModel _m; private readonly Slab _s; private readonly List<List<P2>> _new; private List<List<P2>> _old;
    public ChangeOpeningsCommand(StructuralModel m, Slab s, IEnumerable<IEnumerable<P2>> openings) { _m = m; _s = s; _new = openings.Select(o => o.ToList()).ToList(); }
    public void Execute() { _old = _s.Openings.ToList(); Set(_new); }
    public void Undo() => Set(_old);
    private void Set(List<List<P2>> l) { _s.Openings.Clear(); _s.Openings.AddRange(l); _m.NotifyChanged(_s); }
}

/// <summary>Thay cả lưới, tầng và cấu kiện (sửa lưới trục): nhớ trạng thái trước để hoàn tác.</summary>
public sealed class ReplaceStateCommand : IUndoableCommand
{
    private readonly StructuralModel _m; private readonly ModelState _after; private ModelState _before;
    public ReplaceStateCommand(StructuralModel m, ModelState after) { _m = m; _after = after; }
    public void Execute() { _before = _m.CaptureState(); _m.RestoreState(_after); }
    public void Undo() => _m.RestoreState(_before);
}
