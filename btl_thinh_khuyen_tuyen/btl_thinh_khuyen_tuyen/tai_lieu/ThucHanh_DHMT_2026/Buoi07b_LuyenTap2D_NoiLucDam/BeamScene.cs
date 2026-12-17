// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 07b (Buổi 7) – Luyện tập 2D: biểu đồ nội lực dầm đơn giản
//  Tệp       : BeamScene.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================
//  BƯỚC 2 – 7 – Bản vẽ: sơ đồ dầm, tải, kích thước, biểu đồ V, M, con trỏ đọc giá trị.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Lab07b_NoiLucDam
{
    /// <summary>
    /// Bản vẽ dầm theo tọa độ thực (mm, y hướng lên), dùng lại DrawingView + Painter của Lab 05.
    /// Bố cục theo phương đứng (Lm = nhịp tính bằng mm):
    ///   y = 0          : trục dầm; tải phía trên, gối và kích thước phía dưới
    ///   y = YV = −0,42Lm : trục biểu đồ lực cắt, tung độ lớn nhất HV = 0,13Lm (dương vẽ lên trên)
    ///   y = YM = −0,80Lm : trục biểu đồ mômen,  tung độ lớn nhất HM = 0,17Lm (dương vẽ xuống – thớ căng)
    /// Tung độ biểu đồ dùng TỶ LỆ RIÊNG (kN → mm bản vẽ): phép biến đổi không đều như window–viewport Buổi 3.
    /// </summary>
    public sealed class BeamScene : IDrawingScene
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly Pen BeamPen = Painter.MakePen(Colors.Black, 2.6);
        private static readonly Pen Thin = Painter.MakePen(Color.FromRgb(0x30, 0x30, 0x30), 0.9);
        private static readonly Pen LoadPen = Painter.MakePen(Color.FromRgb(0x15, 0x65, 0xC0), 1.3);
        private static readonly Pen DimPen = Painter.MakePen(Color.FromRgb(0x1A, 0x3D, 0x7C), 0.8);
        private static readonly Pen DiagramPen = Painter.MakePen(Color.FromRgb(0x10, 0x10, 0x10), 1.6);
        private static readonly Pen HatchPen = Painter.MakePen(Color.FromRgb(0x78, 0x90, 0x9C), 0.6);
        private static readonly Pen CursorPen = Painter.MakePen(Color.FromRgb(0xE0, 0x7A, 0x1F), 1.2, new DashStyle(new double[] { 6, 3 }, 0));
        private static readonly Brush LoadBrush = new SolidColorBrush(Color.FromRgb(0x15, 0x65, 0xC0));
        private static readonly Brush PosFill = new SolidColorBrush(Color.FromArgb(0x30, 0x15, 0x65, 0xC0));
        private static readonly Brush CursorBrush = new SolidColorBrush(Color.FromRgb(0xB3, 0x54, 0x0F));
        private const double TextSize = 13;

        private readonly BeamModel _b;
        private readonly double _lm;                       // nhịp (mm)

        public bool ShowShear { get; set; } = true;
        public bool ShowMoment { get; set; } = true;

        /// <summary>Vị trí con trỏ khảo sát (m), null nếu không hiển thị.</summary>
        public double? CursorX { get; set; }

        public BeamScene(BeamModel beam)
        {
            _b = beam;
            _lm = beam.L * 1000;
        }

        private double YV => -0.42 * _lm;
        private double YM => -0.80 * _lm;
        private double HV => 0.13 * _lm;
        private double HM => 0.17 * _lm;
        private double Top => 0.25 * _lm;
        private double Bottom => YM - HM - 0.13 * _lm;

        public Rect WorldBounds => new(-0.22 * _lm, Bottom, 1.44 * _lm, Top - Bottom);

        private static string F(double v) => v.ToString("0.##", Vi);
        private P2 W(double xMeter, double y) => new(xMeter * 1000, y);   // x theo m → mm

        public void Draw(Painter p)
        {
            DrawBeamAndSupports(p);        // bước 2
            DrawLoads(p);                  // bước 3
            DrawDimensions(p);             // bước 4
            if (ShowShear) DrawShear(p);   // bước 5
            if (ShowMoment) DrawMoment(p); // bước 6
            if (CursorX is double x && x >= 0 && x <= _b.L) DrawCursor(p, x);   // bước 7
        }

        // ------------------------------------------------------------------ BƯỚC 2
        private void DrawBeamAndSupports(Painter p)
        {
            p.Line(W(0, 0), W(_b.L, 0), BeamPen);
            double s = 0.035 * _lm;
            Support(p, 0, s, roller: false);
            Support(p, _lm, s, roller: true);
            p.Text(W(0, 0), "A", TextSize, 1, 1, -6, -4, bold: true);
            p.Text(W(_b.L, 0), "B", TextSize, -1, 1, 6, -4, bold: true);
            // Phản lực ghi ra hai bên gối để không vướng đường kích thước
            p.Text(new P2(-1.7 * s, -0.7 * s), $"R_A = {F(_b.RA)} kN", TextSize, 1, 0, brush: LoadBrush);
            p.Text(new P2(_lm + 1.7 * s, -0.7 * s), $"R_B = {F(_b.RB)} kN", TextSize, -1, 0, brush: LoadBrush);
        }

        /// <summary>Gối: tam giác đỉnh tại trục dầm; gối di động thêm hai con lăn.</summary>
        private static void Support(Painter p, double x, double s, bool roller)
        {
            double yb = -1.4 * s;
            p.Polygon(new[] { new P2(x, 0), new P2(x - s, yb), new P2(x + s, yb) }, Brushes.White, Thin);
            if (roller)
            {
                double r = 0.18 * s;
                p.Circle(new P2(x - 0.5 * s, yb - r), r, Brushes.White, Thin);
                p.Circle(new P2(x + 0.5 * s, yb - r), r, Brushes.White, Thin);
                yb -= 2 * r;
            }
            p.Line(new P2(x - 1.5 * s, yb), new P2(x + 1.5 * s, yb), Thin);
            for (int i = 0; i < 6; i++)                 // nét gạch mặt đất
            {
                double xi = x - 1.4 * s + i * 0.55 * s;
                p.Line(new P2(xi, yb), new P2(xi - 0.35 * s, yb - 0.35 * s), Thin);
            }
        }

        // ------------------------------------------------------------------ BƯỚC 3
        private void DrawLoads(Painter p)
        {
            double head = 0.022 * _lm;
            if (_b.Q > 0)
            {
                double hq = 0.09 * _lm;
                p.Line(W(0, hq), W(_b.L, hq), LoadPen);
                int n = 12;
                for (int i = 0; i <= n; i++)
                {
                    double x = _lm * i / n;
                    Arrow(p, new P2(x, hq), new P2(x, 0.004 * _lm), head * 0.7);
                }
                p.Text(W(_b.L / 2, hq), $"q = {F(_b.Q)} kN/m", TextSize, 0, 1, 0, -4, brush: LoadBrush);
            }
            if (_b.P > 0)
            {
                double hp = 0.2 * _lm;
                Arrow(p, W(_b.A, hp), W(_b.A, 0.004 * _lm), head);
                p.Text(W(_b.A, hp), $"P = {F(_b.P)} kN", TextSize, 0, 1, 0, -4, brush: LoadBrush, bold: true);
            }
        }

        /// <summary>Mũi tên theo tọa độ thực: thân + đầu tam giác tô kín.</summary>
        private static void Arrow(Painter p, P2 from, P2 to, double head)
        {
            P2 d = to - from;
            double len = d.Length;
            if (len < 1e-9) return;
            P2 u = (1 / len) * d, nrm = new(-u.Y, u.X);
            P2 b = to - head * u;
            p.Line(from, b, LoadPen);
            p.Polygon(new[] { to, b + 0.35 * head * nrm, b - 0.35 * head * nrm }, LoadBrush, null);
        }

        // ------------------------------------------------------------------ BƯỚC 4
        private void DrawDimensions(Painter p)
        {
            double y1 = -0.13 * _lm, y2 = -0.19 * _lm;
            if (_b.A > 1e-9 && _b.A < _b.L - 1e-9)
            {
                p.Dimension(new DimensionSpec(W(0, 0), W(_b.A, 0), y1), DimPen, TextSize);
                p.Dimension(new DimensionSpec(W(_b.A, 0), W(_b.L, 0), y1), DimPen, TextSize);
            }
            p.Dimension(new DimensionSpec(W(0, 0), W(_b.L, 0), y2), DimPen, TextSize);
        }

        // ------------------------------------------------------------------ BƯỚC 5
        private void DrawShear(Painter p)
        {
            double k = HV / Math.Max(_b.MaxAbsShear(), 1e-9);          // mm bản vẽ trên 1 kN
            P2 S(double x, double v) => W(x, YV + k * v);

            // q đều → V tuyến tính từng đoạn: chỉ cần các điểm gãy, có bước nhảy tại x = a
            var pts = new List<P2> { W(0, YV), S(0, _b.V(0)), S(_b.A, _b.V(_b.A)), S(_b.A, _b.VRight(_b.A)), S(_b.L, _b.V(_b.L)), W(_b.L, YV) };
            Hatch(p, YV, x => YV + k * _b.V(x));
            p.Polygon(pts, null, DiagramPen);
            p.Line(W(0, YV), W(_b.L, YV), Thin);

            ValueLabel(p, S(0, _b.V(0)), _b.V(0), -1);
            ValueLabel(p, S(_b.L, _b.V(_b.L)), _b.V(_b.L), 1);
            if (_b.A > 1e-9 && _b.A < _b.L - 1e-9 && _b.P > 0)
            {
                ValueLabel(p, S(_b.A, _b.V(_b.A)), _b.V(_b.A), -1);
                ValueLabel(p, S(_b.A, _b.VRight(_b.A)), _b.VRight(_b.A), 1);
            }
            p.Text(W(0, YV), "V (kN)", TextSize, 1, 0, -14, 0, bold: true);
        }

        // ------------------------------------------------------------------ BƯỚC 6
        private void DrawMoment(Painter p)
        {
            var (xMax, mMax) = _b.MaxMoment();
            double k = HM / Math.Max(Math.Abs(mMax), 1e-9);
            P2 S(double x) => W(x, YM - k * _b.M(x));                  // DẤU TRỪ: M dương vẽ xuống (thớ căng)

            // Lấy mẫu đều + chèn các điểm đặc biệt (x = a, x = xMax) để đỉnh biểu đồ đúng
            var xs = new SortedSet<double> { _b.A, xMax };
            const int N = 120;
            for (int i = 0; i <= N; i++) xs.Add(_b.L * i / N);
            var pts = new List<P2> { W(0, YM) };
            foreach (double x in xs) pts.Add(S(x));
            pts.Add(W(_b.L, YM));

            Hatch(p, YM, x => YM - k * _b.M(x));
            p.Polygon(pts, PosFill, DiagramPen);
            p.Line(W(0, YM), W(_b.L, YM), Thin);

            p.Leader(new P2(xMax * 1000, YM - k * mMax), 40, 24, 30, $"Mmax = {F(mMax)} kNm (x = {F(xMax)} m)", Thin, TextSize);
            if (_b.P > 0 && _b.A > 0.05 * _b.L && _b.A < 0.95 * _b.L && Math.Abs(_b.A - xMax) > 0.05 * _b.L)
                ValueLabel(p, S(_b.A), _b.M(_b.A), 0, below: true);
            p.Text(W(0, YM), "M (kNm)", TextSize, 1, 0, -14, 0, bold: true);
        }

        /// <summary>Nét gạch vuông góc trục biểu đồ, cách đều L/50 (quy ước vẽ biểu đồ nội lực).</summary>
        private void Hatch(Painter p, double baseY, Func<double, double> yOfX)
        {
            const int n = 50;
            for (int i = 1; i < n; i++)
            {
                double x = _b.L * i / n;
                p.Line(W(x, baseY), W(x, yOfX(x)), HatchPen);
            }
        }

        /// <summary>
        /// Ghi giá trị cạnh điểm: side = −1 bên trái, +1 bên phải, 0 chính giữa;
        /// giá trị dương ghi phía trên điểm, âm (hoặc below = true) ghi phía dưới.
        /// </summary>
        private void ValueLabel(Painter p, P2 at, double value, int side, bool below = false)
        {
            bool up = !below && value >= 0;
            p.Text(at, F(value), TextSize, -side, up ? 1 : -1, side * 4, up ? -3 : 3);
        }

        // ------------------------------------------------------------------ BƯỚC 7
        private void DrawCursor(Painter p, double x)
        {
            double kV = HV / Math.Max(_b.MaxAbsShear(), 1e-9);
            double kM = HM / Math.Max(Math.Abs(_b.MaxMoment().M), 1e-9);
            p.Line(W(x, 0.16 * _lm), W(x, YM - HM - 0.08 * _lm), CursorPen);
            if (ShowShear) p.Circle(W(x, YV + kV * _b.V(x)), 0.006 * _lm, CursorBrush, null);
            if (ShowMoment) p.Circle(W(x, YM - kM * _b.M(x)), 0.006 * _lm, CursorBrush, null);
            // Nhãn đặt dưới biểu đồ M để không chồng lên nhãn tải trọng
            p.Text(W(x, YM - HM - 0.08 * _lm), $"x = {F(x)} m   V = {F(_b.V(x))} kN   M = {F(_b.M(x))} kNm",
                   TextSize, x < _b.L / 2 ? -1 : 1, -1, 0, 4, brush: CursorBrush, bold: true);
        }
    }
}
