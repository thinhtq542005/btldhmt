// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (máy trạng thái của lệnh vẽ: chọn công cụ → bấm điểm → tạo lệnh), đã kiểm chứng: Tests chạy chuỗi bấm chuột giả lập cho từng công cụ.
namespace EtabsMini.Core.Drawing;

public enum DrawTool { Select, Column, Beam, Wall, WallOnGrid, SlabPolygon, SlabRect, SlabBay, OpeningRect, OpeningPolygon, Measure }

/// <summary>
/// Chuỗi sự kiện của lệnh vẽ: chọn công cụ → mỗi lần bấm chuột đưa một điểm (đã bắt điểm) vào Click →
/// đủ điểm thì trả về EditOutcome (lệnh để đưa vào UndoStack hoặc lỗi), chưa đủ thì trả về null.
/// </summary>
public sealed class DrawController
{
    private readonly ElementBuilder _b;
    private readonly List<P2> _pts = new();
    public DrawController(ElementBuilder builder) { _b = builder; }

    public DrawTool Tool { get; private set; } = DrawTool.Select;
    public IReadOnlyList<P2> Points => _pts;
    public bool Started => _pts.Count > 0;
    public bool IsPolygon => Tool is DrawTool.SlabPolygon or DrawTool.OpeningPolygon;
    /// <summary>Công cụ bấm một lần vào ô lưới hoặc đoạn trục: dùng tọa độ chuột thật, không dùng điểm bắt.</summary>
    public bool UsesRawPoint => Tool is DrawTool.SlabBay or DrawTool.WallOnGrid;

    /// <summary>Lý do tạm khóa lệnh vẽ (ví dụ ô kích thước đang nhập sai); null: được vẽ.</summary>
    public string Blocked { get; set; }

    public void SetTool(DrawTool t) { Tool = t; _pts.Clear(); }
    public void Cancel() => _pts.Clear();

    /// <summary>raw: điểm dưới con trỏ; snap: điểm sau khi bắt; tol: phạm vi bắt (m); level: cao độ tầng đang xem.</summary>
    public EditOutcome Click(P2 raw, P2 snap, double tol, double level)
    {
        if (Tool != DrawTool.Select && Blocked != null) return EditOutcome.Fail(Blocked);
        switch (Tool)
        {
            case DrawTool.Select: return null;
            case DrawTool.Column: return _b.Column(snap, level);
            case DrawTool.SlabBay: return _b.SlabInBay(raw.X, raw.Y, level);
            case DrawTool.WallOnGrid: return _b.WallOnGrid(raw.X, raw.Y, tol, level);
        }
        if (IsPolygon)
        {
            if (_pts.Count >= 3 && Near(snap, _pts[0])) return Finish(level);                // bấm lại điểm đầu: khép kín
            if (_pts.Count > 0 && Near(snap, _pts[^1])) return null;                         // bấm hai lần cùng chỗ: bỏ qua
            _pts.Add(snap); return null;
        }
        if (_pts.Count == 0) { _pts.Add(snap); return null; }
        P2 a = _pts[0]; _pts.Clear();
        return Tool switch
        {
            DrawTool.Beam => _b.Beam(a, snap, level),
            DrawTool.Wall => _b.Wall(a, snap, level),
            DrawTool.SlabRect => _b.Slab(Rect(a, snap), level),
            DrawTool.OpeningRect => _b.Opening(Rect(a, snap), level),
            _ => new EditOutcome { Vector = new Vec3(snap.X - a.X, snap.Y - a.Y, 0), Message = FormattableString.Invariant($"Khoảng dời: dx = {snap.X - a.X:0.###} m, dy = {snap.Y - a.Y:0.###} m.") }
        };
    }

    /// <summary>Kết thúc đa giác (Enter, bấm đúp, chuột phải hoặc bấm lại điểm đầu). Lỗi thì xóa các điểm để vẽ lại.</summary>
    public EditOutcome Finish(double level)
    {
        if (!IsPolygon || _pts.Count == 0) return null;
        if (Blocked != null) return EditOutcome.Fail(Blocked);
        var p = _pts.ToList(); _pts.Clear();
        return Tool == DrawTool.SlabPolygon ? _b.Slab(p, level) : _b.Opening(p, level);
    }

    /// <summary>Hình xem trước theo vị trí con trỏ: đường gấp khúc hoặc đa giác kín (rỗng nếu chưa bắt đầu).</summary>
    public (List<P2> Points, bool Closed) Preview(P2 cursor)
    {
        if (_pts.Count == 0) return (new List<P2>(), false);
        if (Tool is DrawTool.SlabRect or DrawTool.OpeningRect) return (Rect(_pts[0], cursor), true);
        var p = _pts.Append(cursor).ToList();
        return (p, IsPolygon && p.Count >= 3);
    }

    public static List<P2> Rect(P2 a, P2 b)
    {
        double x0 = Math.Min(a.X, b.X), x1 = Math.Max(a.X, b.X), y0 = Math.Min(a.Y, b.Y), y1 = Math.Max(a.Y, b.Y);
        return new List<P2> { new(x0, y0), new(x1, y0), new(x1, y1), new(x0, y1) };
    }
    private static bool Near(P2 a, P2 b) => Math.Abs(a.X - b.X) < 1e-3 && Math.Abs(a.Y - b.Y) < 1e-3;
}
