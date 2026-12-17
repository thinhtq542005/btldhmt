// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 3: Mặt cắt ngang cọc khoan nhồi tiết diện tròn
//  Tệp       : BoredPileScene.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace OnTap2D_Bai3_CocKhoanNhoi
{
    /// <summary>Bút vẽ bổ sung cho bài cọc (ngoài DraftStyle của dự án mẫu).</summary>
    internal static class PileStyle
    {
        public static readonly Pen Spiral = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.6);
        public static readonly Pen Ring = Painter.MakePen(Color.FromRgb(0xB7, 0x1C, 0x1C), 1.6);
        public static readonly Pen Tube = Painter.MakePen(Color.FromRgb(0x0D, 0x47, 0xA1), 1.4);
    }

    /// <summary>
    /// Bản vẽ mặt cắt ngang cọc khoan nhồi. Thứ tự lớp vẽ:
    /// bê tông → trục → đai xoắn → đai gia cường → thép chủ → ống siêu âm → kích thước → ghi chú.
    /// </summary>
    public sealed class BoredPileScene : IDrawingScene
    {
        private readonly BoredPile _s;
        private readonly bool _symbols;

        /// <param name="symbols">true: ghi KÝ HIỆU tham số (D, c, Rt…) thay cho con số – dùng làm sơ đồ tham số của đề bài.</param>
        public BoredPileScene(BoredPile s, bool symbols = false) { _s = s; _symbols = symbols; }

        /// <summary>Chữ ghi trên đường kích thước: ký hiệu (chế độ sơ đồ tham số) hoặc null = tự ghi chiều dài.</summary>
        private string? Sym(string symbol) => _symbols ? symbol : null;

        private double Margin => 0.22 * _s.D;

        public Rect WorldBounds
        {
            get
            {
                double r = _s.R, m = Margin;
                return new Rect(-r - 1.6 * m, -r - 2.6 * m, 2 * r + 1.6 * m + 4.6 * m, 2 * r + 2.6 * m + 1.4 * m);
            }
        }

        public void Draw(Painter p)
        {
            var s = _s;
            double r = s.R, m = Margin, sc = p.Scale, ts = DraftStyle.TextSize + 1;
            P2 o = new(0, 0);

            // 1. Bê tông cọc
            p.Circle(o, r, Hatch.Concrete, DraftStyle.Outline);

            // 2. Hai trục đối xứng (nét chấm gạch) vươn ra ngoài 0,35·m
            p.Line(new P2(-r - 0.35 * m, 0), new P2(r + 0.35 * m, 0), DraftStyle.Axis);
            p.Line(new P2(0, -r - 0.35 * m), new P2(0, r + 0.35 * m), DraftStyle.Axis);

            // 3. Đai xoắn: một vòng tròn (đường tâm) + cung nối chồng lệch vào trong một đường kính đai
            p.Circle(o, s.SpiralRadius, null, PileStyle.Spiral);
            p.Polyline(BoredPile.Arc(s.SpiralRadius - 1.2 * s.SpiralDia, 100, 150), PileStyle.Spiral);

            // 4. Đai gia cường (vòng định vị) nằm phía trong thép chủ
            p.Circle(o, s.RingRadius, null, PileStyle.Ring);

            // 5. Thép chủ: n thanh chia đều theo góc – tọa độ cực → tọa độ Đề-các
            List<P2> bars = s.BarCenters();
            foreach (P2 c in bars) p.Circle(c, s.MainDia / 2, DraftStyle.Bar, null);

            // 6. Ống siêu âm: hai vòng tròn đồng tâm (thành ống), lòng ống để trắng
            List<P2> tubes = s.TubeCenters();
            foreach (P2 c in tubes)
            {
                p.Circle(c, s.TubeDia / 2, Brushes.White, PileStyle.Tube);
                p.Circle(c, Math.Max(1, s.TubeDia / 2 - s.TubeThickness), null, PileStyle.Tube);
            }

            // 7. Kích thước: D (dưới), đường kính lồng thép tính tới mép ngoài đai (trên), lớp bảo vệ c (trên, bên trái)
            p.Dimension(new DimensionSpec(new P2(r, 0), new P2(-r, 0), r + 0.9 * m, Sym("D")), DraftStyle.Dim, DraftStyle.TextSize);
            //    Điểm gióng của hai kích thước phía trên lấy ngay trên đường tròn cọc, y_q = √(r² − r_c²),
            //    để đường gióng không chạy xuyên qua phần bê tông.
            double rc = r - s.Cover, yq = Math.Sqrt(r * r - rc * rc), off = r - yq + 0.55 * m;
            p.Dimension(new DimensionSpec(new P2(-rc, yq), new P2(rc, yq), off, Sym("D − 2c")), DraftStyle.Dim, DraftStyle.TextSize);
            p.Dimension(new DimensionSpec(new P2(-r, yq), new P2(-rc, yq), off, Sym("c")), DraftStyle.Dim, DraftStyle.TextSize);
            if (_symbols && bars.Count > 2)
            {
                // Sơ đồ tham số: bán kính Rt tới tâm thanh thép số 2 và ký hiệu góc θ của thanh đó
                P2 b2 = bars[2];
                p.Line(o, b2, DraftStyle.Dim);
                p.Text(P2.Lerp(o, b2, 0.55), "Rt", ts + 1, -1, 1, 4, -2, brush: DraftStyle.Dim.Brush, bold: true);
                p.Text(b2, "P₂ (θ₂)", ts, -1, 1, 8, -6, brush: DraftStyle.Dim.Brush);
                p.Text(bars[0], "P₀", ts, -1, 1, 8, -6, brush: DraftStyle.Dim.Brush);
                p.Text(bars[1], "P₁", ts, -1, 1, 8, -6, brush: DraftStyle.Dim.Brush);
            }

            // 8. Ghi chú: bốn dòng chữ xếp thẳng hàng bên phải, cách đều theo phương đứng (tính bằng DIP).
            //    Leader nhận độ dịch dx, dy theo DIP nên phải đổi: dx = (khoảng cách mm tới mép phải)·s + 30;
            //    dy = (tung độ màn hình của dòng chữ) − (tung độ màn hình của điểm được ghi chú).
            double yCenter = p.ToScreen(o).Y;
            void Note(P2 from, double row, double shelf, string text)
            {
                double dx = (r - from.X) * sc + 30;
                double dy = yCenter + row * r * sc - p.ToScreen(from).Y;
                p.Leader(from, dx, dy, shelf, text, DraftStyle.Thin, ts);
            }
            if (bars.Count > 0)
                Note(bars[IndexNear(s, 15)], -0.66, 120, _symbols ? "[1] MainCount Ø MainDia" : $"[1] {s.MainCount}Ø{s.MainDia:0}");
            Note(BoredPile.Polar(s.SpiralRadius, 3), -0.24, 150,
                 _symbols ? "[2] Ø SpiralDia a SpiralPitch" : $"[2] Ø{s.SpiralDia:0} a{s.SpiralPitch:0} (đai xoắn)");
            Note(BoredPile.Polar(s.RingRadius, -14), 0.24, 170,
                 _symbols ? "[3] Ø RingDia a RingSpacing" : $"[3] Ø{s.RingDia:0} a{s.RingSpacing:0} (đai gia cường)");
            if (tubes.Count > 0)
            {
                P2 t = Rightmost(tubes);
                Note(new P2(t.X + s.TubeDia / 2, t.Y), 0.66, 170,
                     _symbols ? "[4] TubeCount ống, đường kính TubeDia" : $"[4] {s.TubeCount} ống siêu âm D{s.TubeDia:0}");
            }

            // 9. Tên bản vẽ và dòng thông số
            p.Text(new P2(0, -r - 1.55 * m),
                   _symbols ? "SƠ ĐỒ THAM SỐ – MẶT CẮT CỌC KHOAN NHỒI" : $"MẶT CẮT NGANG CỌC KHOAN NHỒI D{s.D:0}",
                   DraftStyle.TitleSize, 0, -1, bold: true);
            p.Text(new P2(0, -r - 1.55 * m),
                   _symbols ? "Rt = D/2 − c − Øđai − Ø/2;   θᵢ = 90° − i·360°/n;   Pᵢ = (Rt·cos θᵢ ; Rt·sin θᵢ)"
                            : $"Lớp bảo vệ c = {s.Cover:0};  μ = {s.ReinforcementRatio:0.00} %;  s₀ = {s.ClearSpacing:0} mm",
                   DraftStyle.TextSize, 0, -1, 0, 22);
        }

        /// <summary>Chỉ số thanh thép chủ có góc gần giá trị cho trước nhất (để đặt ghi chú ở góc phần tư thứ nhất).</summary>
        private static int IndexNear(BoredPile s, double angleDeg)
        {
            int best = 0; double bestDiff = double.MaxValue;
            for (int i = 0; i < s.MainCount; i++)
            {
                double a = ((s.BarAngle(i) - angleDeg) % 360 + 540) % 360 - 180;     // hiệu góc đưa về (−180°; 180°]
                if (Math.Abs(a) < bestDiff) { bestDiff = Math.Abs(a); best = i; }
            }
            return best;
        }

        private static P2 Rightmost(List<P2> pts)
        {
            P2 best = pts[0];
            foreach (P2 q in pts) if (q.X > best.X + 1e-6 || (Math.Abs(q.X - best.X) <= 1e-6 && q.Y < best.Y)) best = q;
            return best;
        }
    }
}
