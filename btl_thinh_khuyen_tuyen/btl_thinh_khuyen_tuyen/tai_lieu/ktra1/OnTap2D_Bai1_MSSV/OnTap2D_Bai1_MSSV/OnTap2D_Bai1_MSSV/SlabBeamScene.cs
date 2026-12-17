// ============================================================================
//  [BÀI HỌC – INTERFACE, ĐA HÌNH (POLYMORPHISM) VÀ COMPOSITION TRONG OOP]
//  1. LIÊN KẾT OOP:
//     - "SlabBeamScene : IDrawingScene": lớp này CÀI ĐẶT (implement) giao diện IDrawingScene.
//       IDrawingScene quy định 2 thứ bắt buộc:
//         (a) Rect WorldBounds { get; }  → báo cho DrawingView biết khung bao bản vẽ (mm) để ZoomExtents().
//         (b) void Draw(Painter p)       → nhận cây bút Painter từ DrawingView và vẽ toàn bộ bản vẽ.
//     - ĐA HÌNH (Polymorphism): DrawingView KHÔNG HỀ BIẾT SlabBeamScene, FootingScene hay BoredPileScene!
//       Nó chỉ làm việc với kiểu trừu tượng IDrawingScene. Nhờ vậy, cùng 1 điều khiển DrawingView vẽ được
//       mọi loại bản vẽ kết cấu khác nhau!
//     - COMPOSITION (Quan hệ "Có-một" / Has-a):
//       SlabBeamScene chứa trường "private readonly SlabBeamSection _s;" → Scene "dùng" Model để lấy tọa độ,
//       còn việc vẽ ra màn hình giao cho Painter.
//
//  2. HỆ TỌA ĐỘ THẾ GIỚI (mm) vs MÀN HÌNH (DIP):
//     - Hình học (Polygon, Polyline, Line, Circle, DimensionSpec) dùng tọa độ THỰC (mm), trục Y HƯỚNG LÊN.
//     - Đường dẫn Leader(p, dxPx, dyPx, shelfPx, ...) lại dùng tọa độ MÀN HÌNH (DIP), trục Y HƯỚNG XUỐNG!
//       Do đó muốn đẩy đầu ghi chú ra NGOÀI mép bê tông ở mọi mức zoom, ta phải đổi khoảng cách mm → DIP
//       bằng cách nhân với "p.Scale" (số DIP trên 1 mm), rồi cộng thêm khoảng đệm DIP cố định.
// ============================================================================

using OnTap2D_Bai1_MSSV.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows; // Cần cho kiểu Rect của WorldBounds

namespace OnTap2D_Bai1_MSSV
{
    /// <summary>
    /// Bản vẽ mặt cắt dầm liền sàn. Thứ tự lớp vẽ (Painter's Algorithm – vẽ nền trước, nét nổi sau):
    /// tô bê tông → cạnh thấy (nét đậm) → nét cắt lìa (nét mảnh) → cốt đai → thép dọc → kích thước → ghi chú.
    /// </summary>
    public sealed class SlabBeamScene : IDrawingScene
    {
        // Các trường dữ liệu (fields) readonly: chỉ gán 1 lần trong Constructor
        private readonly SlabBeamSection _s;
        private readonly bool _symbols;

        /// <summary>
        /// Hàm khởi tạo (Constructor): nhận đối tượng mô hình SlabBeamSection và cờ bật/tắt chế độ ký hiệu.
        /// Tham số mặc định "bool symbols = false" cho phép gọi new SlabBeamScene(s) mà không cần truyền tham số 2.
        /// </summary>
        public SlabBeamScene(SlabBeamSection s, bool symbols = false)
        {
            _s = s;
            _symbols = symbols;
        }

        /// <summary>
        /// Toán tử null-conditional / string?:
        /// - Khi _symbols == true  → trả về chuỗi ký hiệu (vd "b", "hf").
        /// - Khi _symbols == false → trả về null → DimensionSpec sẽ tự đo độ dài đoạn AB và ghi con số mm!
        /// </summary>
        private string? Sym(string symbol) => _symbols ? symbol : null;

        /// <summary>Lề tỷ lệ quanh hình (mm) dựa theo kích thước lớn nhất của hình để đặt dim & ghi chú không bị chật.</summary>
        private double Margin => 0.5 * Math.Max(_s.B + 2 * _s.SlabExt, _s.H);

        /// <summary>
        /// Khung bao toàn bộ bản vẽ theo tọa độ thế giới (xMin, yMin, width, height) tính bằng mm.
        /// DrawingView.ZoomExtents() đọc đúng hình chữ nhật này để căn giữa và tính tỷ lệ zoom vừa khít màn hình.
        /// </summary>
        public Rect WorldBounds
        {
            get
            {
                double m = Margin, e = _s.SlabExt;
                return new Rect(-e - 0.9 * m, -0.8 * m, _s.B + 2 * e + 2.2 * m, _s.H + 1.4 * m);
            }
        }

        /// <summary>
        /// Cài đặt tường minh (Explicit Interface Implementation) phương thức Draw của IDrawingScene.
        /// DrawingView sẽ tự gọi hàm này mỗi lần cửa sổ vẽ lại (OnRender khi zoom, pan, resize, đổi Scene).
        /// </summary>
        void IDrawingScene.Draw(Painter p)
        {
            SlabBeamSection s = _s;
            double m = Margin, e = s.SlabExt, ys = s.H - s.Hf;

            // 1. Tô ký hiệu bê tông cho đa giác 8 đỉnh chữ T (pen = null → không vẽ viền bao quanh hatch)
            p.Polygon(s.Outline(), Hatch.Concrete, null);

            // 2. Cạnh thấy – nét đậm (không vẽ 2 cạnh cắt lìa ở x = -e và x = b + e)
            foreach (P2[] edge in s.VisibleEdges())
            {
                p.Polyline(edge, DraftStyle.Outline);
            }

            // 3. Nét cắt lìa ở hai đầu sàn – nét mảnh, vươn ra ngoài 0,4·h_f, biên độ tia chớp 0,25·h_f
            foreach (var (a, b) in s.CutEdges())
                p.Polyline(BreakLine.Points(a, b, 0.4 * s.Hf, 0.25 * s.Hf), DraftStyle.Thin);

            // 4. Cốt đai (đường tâm hình chữ nhật bo góc bán kính 2·Ø_đ) và 2 râu móc 135° ở góc trên-trái
            //    Công thức móc 135° dài hook = 6·Ø_đ: chiếu lên X và Y đều bằng k = hook / √2 (do cos45° = sin45° = 1/√2)
            var (sx0, sy0, sx1, sy1) = s.StirrupCenterline();
            p.RoundedRect(sx0, sy0, sx1, sy1, 2 * s.StirrupDia, DraftStyle.Stirrup);
            double hook = 6 * s.StirrupDia, k = hook / Math.Sqrt(2);
            p.Line(new P2(sx0 + 2 * s.StirrupDia, sy1), new P2(sx0 + 2 * s.StirrupDia + k, sy1 - k), DraftStyle.Stirrup);
            p.Line(new P2(sx0, sy1 - 2 * s.StirrupDia), new P2(sx0 + k, sy1 - 2 * s.StirrupDia - k), DraftStyle.Stirrup);

            // 5. Thép dọc: vẽ các hình tròn tô đen bán kính Ø/2 tại tâm tính từ Model
            List<P2> top = s.BarCenters(top: true), bot = s.BarCenters(top: false);
            foreach (P2 c in top) p.Circle(c, s.TopDia / 2, DraftStyle.Bar, null);
            foreach (P2 c in bot) p.Circle(c, s.BottomDia / 2, DraftStyle.Bar, null);

            // 6. Kích thước (DimensionSpec):
            //    [MẸO QUAN TRỌNG VỀ HƯỚNG OFFSET]:
            //    DimensionSpec đẩy đường kích thước sang phía PHÁP TUYẾN TRÁI của vector A → B (quay 90° ngược KĐH).
            //      • Từ (B, 0) → (0, 0) (đi sang trái)  ⇒ pháp tuyến trái hướng XUỐNG DƯỚI → đặt dim b ở dưới dầm.
            //      • Từ (-e, 0) → (-e, H) (đi lên trên) ⇒ pháp tuyến trái hướng SANG TRÁI → đặt dim h ở bên trái.
            p.Dimension(new DimensionSpec(new P2(s.B, 0), new P2(0, 0), 0.22 * m, Sym("b")), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(-e, 0), new P2(-e, ys), 0.22 * m, Sym("h − hf")), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(-e, ys), new P2(-e, s.H), 0.22 * m, Sym("hf")), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(-e, 0), new P2(-e, s.H), 0.5 * m, Sym("h")), DraftStyle.Dim, DraftStyle.TextSize);
            if (_symbols)
            {
                // Chế độ sơ đồ tham số: vẽ thêm đoạn sàn e (phía trên) và khoảng cách a tới tâm thép dưới
                p.Dimension(new DimensionSpec(new P2(-e, s.H), new P2(0, s.H), 0.3 * m, "e"), DraftStyle.Dim, DraftStyle.TextSize);
                p.Dimension(new DimensionSpec(new P2(s.B, s.H), new P2(s.B + e, s.H), 0.3 * m, "e"), DraftStyle.Dim, DraftStyle.TextSize);
                p.Dimension(new DimensionSpec(new P2(0, 0), new P2(0, s.EdgeToCenter(s.BottomDia)), 0.12 * m, "a"),
                            DraftStyle.Dim, DraftStyle.TextSize);
            }

            // 7. Ghi chú thép (Leader):
            //    Hàm cục bộ Out(from) đổi khoảng cách từ điểm from tới mép sàn phải (s.B + e) sang đơn vị DIP
            //    rồi cộng thêm 26 DIP → đảm bảo chữ luôn nằm NGOÀI bê tông dù zoom to hay nhỏ.
            //    Lưu ý: top[^1] là cú pháp C# mới lấy phần tử CUỐI CÙNG trong danh sách (tương đương top[top.Count - 1]).
            double sc = p.Scale, ts = DraftStyle.TextSize + 1;
            double Out(P2 from) => (s.B + e - from.X) * sc + 26;
            if (top.Count > 0)
                p.Leader(top[^1], 34, -((s.H - top[^1].Y) * sc + 30), 80, _symbols ? "[1] TopCount Ø TopDia" : $"[{s.MarkTop}] {s.TopCount}Ø{s.TopDia:0}", DraftStyle.Thin, ts);
            p.Leader(new P2(sx1, 0.62 * ys), Out(new P2(sx1, 0)), -12, 100,
                     _symbols ? "[4] Ø StirrupDia a StirrupSpacing" : $"[{s.MarkStirrup}] Ø{s.StirrupDia:0} a{s.StirrupSpacing:0}",
                     DraftStyle.Thin, ts);
            var extra = s.ExtraIndices();
            if (extra.Count > 0)
            {
                int i = Max(extra); // Chọn thanh gia cường ngoài cùng bên phải để đường dẫn gọn nhất
                p.Leader(bot[i], Out(bot[i]), -34, 100, _symbols ? "[3] ExtraCount Ø BottomDia" : $"[{s.MarkExtra}] {s.ExtraCount}Ø{s.BottomDia:0}",
                         DraftStyle.Thin, ts);
            }
            if (s.BottomCount > 0 && bot.Count > 0)
                p.Leader(bot[^1], Out(bot[^1]), 26, 100, _symbols ? "[2] BottomCount Ø BottomDia" : $"[{s.MarkBottom}] {s.BottomCount}Ø{s.BottomDia:0}",
                         DraftStyle.Thin, ts);

            // 8. Tên bản vẽ đặt chính giữa phía dưới dim b (hAlign = 0: căn giữa ngang; vAlign = -1: treo dưới điểm neo)
            p.Text(new P2(s.B / 2, -0.42 * m),
                   _symbols ? "SƠ ĐỒ THAM SỐ – MẶT CẮT DẦM LIỀN SÀN" : $"MẶT CẮT DẦM {s.B:0}×{s.H:0} LIỀN SÀN DÀY {s.Hf:0}",
                   DraftStyle.TitleSize, 0, -1, bold: true);
        }

        private static int Max(HashSet<int> set)
        {
            int best = int.MinValue;
            foreach (int v in set) if (v > best) best = v;
            return best;
        }
    }
}
