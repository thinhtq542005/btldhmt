// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Commands/Commands.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: namespace; 26/12/2026 thêm Last và Clear cho UndoStack (biết mô hình đã lưu hay chưa, xóa lịch sử khi mở tệp).
namespace EtabsMini.Core;

/// <summary>Command pattern: mỗi thao tác đổi mô hình biết tự thực hiện và tự hoàn tác.</summary>
public interface IUndoableCommand
{
    void Execute();
    void Undo();
}

public sealed class AddElementCommand : IUndoableCommand
{
    private readonly StructuralModel _m; private readonly StructuralElement _e;
    public AddElementCommand(StructuralModel m, StructuralElement e) { _m = m; _e = e; }
    public void Execute() => _m.Add(_e);
    public void Undo() => _m.Remove(_e);
}

public sealed class RemoveElementCommand : IUndoableCommand
{
    private readonly StructuralModel _m; private readonly StructuralElement _e;
    public RemoveElementCommand(StructuralModel m, StructuralElement e) { _m = m; _e = e; }
    public void Execute() => _m.Remove(_e);
    public void Undo() => _m.Add(_e);
}

/// <summary>Đổi tiết diện của dầm/cột; nhớ tiết diện cũ để hoàn tác.</summary>
public sealed class ChangeSectionCommand : IUndoableCommand
{
    private readonly StructuralModel _m; private readonly StructuralElement _e; private readonly ISection _new; private ISection _old;
    public ChangeSectionCommand(StructuralModel m, StructuralElement e, ISection section) { _m = m; _e = e; _new = section; }
    public void Execute() { _old = Get(); Set(_new); }
    public void Undo() => Set(_old);
    private ISection Get() => _e is Beam b ? b.Section : ((Column)_e).Section;
    private void Set(ISection s) { if (_e is Beam b) b.Section = s; else ((Column)_e).Section = s; _m.NotifyChanged(_e); }
}

/// <summary>Hai ngăn xếp undo / redo. Thực hiện lệnh mới thì xóa ngăn xếp redo.</summary>
public sealed class UndoStack
{
    private readonly Stack<IUndoableCommand> _undo = new(), _redo = new();
    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;
    /// <summary>Lệnh gần nhất đã thực hiện (null nếu chưa có): so với mốc lúc lưu để biết mô hình có thay đổi chưa lưu.</summary>
    public IUndoableCommand Last => _undo.Count > 0 ? _undo.Peek() : null;
    public void Clear() { _undo.Clear(); _redo.Clear(); }
    public void Do(IUndoableCommand c) { c.Execute(); _undo.Push(c); _redo.Clear(); }
    public void Undo() { if (!CanUndo) return; var c = _undo.Pop(); c.Undo(); _redo.Push(c); }
    public void Redo() { if (!CanRedo) return; var c = _redo.Pop(); c.Execute(); _undo.Push(c); }
}
