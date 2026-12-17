// Học phần Đồ họa máy tính (HUCE) – Lab 14: công cụ vẽ là các máy trạng thái
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using MiniProject3D.Core;

namespace MiniProject3D.App;

/// <summary>Hợp đồng của mọi công cụ vẽ: cửa sổ chỉ chuyển sự kiện cho công cụ hiện hành (đa hình).</summary>
public interface ITool
{
    string Hint { get; }
    void OnMouseDown(Vec3 p);        // p: điểm trên mặt phẳng tầng, đã bắt điểm
    void OnMouseMove(Vec3 p);
    void Finish();                   // Enter / double-click
    void Cancel();                   // Esc
}

/// <summary>Ngữ cảnh mà công cụ cần: mô hình, ngăn xếp undo, cách hiện hình xem trước.</summary>
public sealed class ToolContext
{
    public StructuralModel Model;
    public UndoStack Undo;
    public Action<MeshData> ShowPreview;
    public Func<double> BaseElevation;           // cao độ tầng dưới của tầng làm việc
    public ISection ColumnSection = new RectSection(0.3, 0.3);
    public ISection BeamSection = new RectSection(0.22, 0.4);
    public double SlabThickness = 0.12;
}

/// <summary>Cột: 1 click → cột từ tầng dưới lên tầng làm việc.</summary>
public sealed class ColumnTool : ITool
{
    private readonly ToolContext _c;
    public ColumnTool(ToolContext c) { _c = c; }
    public string Hint => "Cột: click vào giao điểm trục";
    private Column Make(Vec3 p) => new(_c.Model.NodeAt(p.X, p.Y, _c.BaseElevation()), _c.Model.NodeAt(p), _c.ColumnSection)
                                   { Name = "C" + (_c.Model.Elements.OfType<Column>().Count() + 1) };
    public void OnMouseMove(Vec3 p)
    {
        if (p.Z - _c.BaseElevation() < 1e-6) { _c.ShowPreview(null); return; }
        _c.ShowPreview(Extruder.Extrude(new RectSection(0.3, 0.3).Outline().Select(q => new P2(q.X, q.Y + 0.15)).ToList(),
                                        new Vec3(p.X, p.Y, _c.BaseElevation()), p));
    }
    public void OnMouseDown(Vec3 p)
    {
        if (p.Z - _c.BaseElevation() < 1e-6) return;          // tầng làm việc trùng tầng dưới: không có chiều cao
        _c.Undo.Do(new AddElementCommand(_c.Model, Make(p)));
    }
    public void Finish() { }
    public void Cancel() => _c.ShowPreview(null);
}

/// <summary>Dầm: chờ điểm 1 → chờ điểm 2; sau click 2 điểm cuối thành điểm đầu của dầm kế tiếp.</summary>
public sealed class BeamTool : ITool
{
    private readonly ToolContext _c;
    private Node _first;                                       // null: đang chờ điểm 1
    public BeamTool(ToolContext c) { _c = c; }
    public string Hint => _first == null ? "Dầm: click điểm đầu" : "Dầm: click điểm cuối (Esc để dừng)";
    public void OnMouseMove(Vec3 p)
    {
        if (_first != null && (p - _first.Position).Length > 1e-3)
            _c.ShowPreview(Extruder.Extrude(_c.BeamSection.Outline(), _first.Position, p));
    }
    public void OnMouseDown(Vec3 p)
    {
        Node n = _c.Model.NodeAt(p);
        if (_first == null) { _first = n; return; }
        if (n != _first)
            _c.Undo.Do(new AddElementCommand(_c.Model, new Beam(_first, n, _c.BeamSection)
                       { Name = "D" + (_c.Model.Elements.OfType<Beam>().Count() + 1) }));
        _first = n;                                            // vẽ nối tiếp
    }
    public void Finish() => Cancel();
    public void Cancel() { _first = null; _c.ShowPreview(null); }
}

/// <summary>Sàn: click thêm đỉnh; Enter (hoặc double-click) khép đa giác.</summary>
public sealed class SlabTool : ITool
{
    private readonly ToolContext _c;
    private readonly List<Vec3> _pts = new();
    public SlabTool(ToolContext c) { _c = c; }
    public string Hint => $"Sàn: đã có {_pts.Count} đỉnh – click thêm đỉnh, Enter để khép";
    public void OnMouseDown(Vec3 p)
    {
        if (_pts.Count == 0 || (_pts[^1] - p).Length > 1e-3) _pts.Add(p);
    }
    public void OnMouseMove(Vec3 p)
    {
        var pts = _pts.Append(p).ToList();
        if (pts.Count < 3) { _c.ShowPreview(null); return; }
        try { _c.ShowPreview(Extruder.ExtrudeSlab(pts.Select(q => new P2(q.X, q.Y)).ToList(), p.Z, _c.SlabThickness)); }
        catch (InvalidOperationException) { _c.ShowPreview(null); }           // đa giác tạm thời tự cắt
    }
    public void Finish()
    {
        if (_pts.Count >= 3)
        {
            try
            {
                var slab = new Slab(_pts.Select(q => new P2(q.X, q.Y)), _pts[0].Z, _c.SlabThickness)
                           { Name = "S" + (_c.Model.Elements.OfType<Slab>().Count() + 1) };
                slab.BuildMesh();                                             // thử trước: đa giác tự cắt sẽ ném lỗi
                _c.Undo.Do(new AddElementCommand(_c.Model, slab));
            }
            catch (InvalidOperationException) { }
        }
        Cancel();
    }
    public void Cancel() { _pts.Clear(); _c.ShowPreview(null); }
}
