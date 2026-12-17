// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : MainWindow.Shapes.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab03_Vector2D
{
    /// <summary>
    /// Tab 2 – Shape, Geometry, FillRule và hit testing.
    /// Hit testing hai mức:
    ///   (1) VisualTreeHelper.HitTest: WPF tìm Visual trên cùng tại điểm nhấp (dựa trên hình học đã render).
    ///   (2) Geometry.StrokeContains với bút dày hơn: mở rộng dung sai cho các đường mảnh (Line, Polyline).
    /// Ngoài ra tự tính số lần cắt (EvenOdd) và chỉ số cuốn (Nonzero) cho ngôi sao bằng Geometry2D.
    /// </summary>
    public partial class MainWindow
    {
        private const double HitTolerance = 6;   // DIP

        private Shape? _selected;
        private Brush? _savedStroke;
        private double _savedThickness;

        private void CboFillRule_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            FillRule rule = CboFillRule.SelectedIndex == 0 ? FillRule.EvenOdd : FillRule.Nonzero;
            ShpStar.FillRule = rule;      // Polygon có thuộc tính FillRule riêng
            RingGroup.FillRule = rule;    // GeometryGroup / PathGeometry cũng có FillRule
            TxtHitLog.Text = $"Đã đặt FillRule = {rule} cho Polygon ngôi sao và GeometryGroup.";
        }

        private void ShapesCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(ShapesCanvas);
            var log = new StringBuilder();
            log.AppendLine($"Điểm nhấp: ({p.X:0.0}; {p.Y:0.0})");

            // (1) Hit testing của WPF: trả về Visual trên cùng chứa điểm p
            HitTestResult? result = VisualTreeHelper.HitTest(ShapesCanvas, p);
            Shape? hit = result?.VisualHit as Shape;
            string method = "VisualTreeHelper.HitTest";

            // (2) Không trúng hình nào → thử lại với dung sai cho các nét (duyệt từ hình vẽ sau cùng)
            if (hit is null && ChkTolerance.IsChecked == true)
            {
                foreach (Shape s in ShapesCanvas.Children.OfType<Shape>().Reverse())
                {
                    Point local = ShapesCanvas.TranslatePoint(p, s);   // đổi sang tọa độ cục bộ của Shape
                    var pen = new Pen(Brushes.Black, s.StrokeThickness + 2 * HitTolerance);
                    if (s.RenderedGeometry.StrokeContains(pen, local))
                    {
                        hit = s;
                        method = $"Geometry.StrokeContains (dung sai {HitTolerance} px)";
                        break;
                    }
                }
            }

            Highlight(hit);

            if (hit is null)
            {
                log.AppendLine("Không chọn được hình nào (trúng nền Canvas).");
            }
            else
            {
                log.AppendLine($"Phương pháp : {method}");
                log.AppendLine($"Đối tượng   : {hit.Name}");
                log.AppendLine($"Kiểu        : {hit.GetType().Name}");
                log.AppendLine($"Mô tả       : {hit.Tag}");
                Rect b = hit.RenderedGeometry.Bounds;
                log.AppendLine($"Hộp bao     : {b.Width:0} × {b.Height:0}");
            }

            // Phân tích FillRule tại điểm nhấp với đa giác ngôi sao (dùng thuật toán tự cài đặt)
            var star = ShpStar.Points.Select(q => new P2(q.X, q.Y)).ToList();
            var pp = new P2(p.X, p.Y);
            int crossings = Geometry2D.CrossingCount(star, pp);
            int winding = Geometry2D.WindingNumber(star, pp);
            log.AppendLine();
            log.AppendLine("Kiểm tra với đa giác ngôi sao:");
            log.AppendLine($"  Số lần cắt tia   = {crossings} → EvenOdd: {(crossings % 2 == 1 ? "TRONG" : "NGOÀI")}");
            log.AppendLine($"  Chỉ số cuốn |wn| = {Math.Abs(winding)} → Nonzero: {(winding != 0 ? "TRONG" : "NGOÀI")}");

            // Khoảng cách tới đoạn thẳng ShpLine (công thức trên slide)
            double d = Geometry2D.DistancePointSegment(pp, new P2(ShpLine.X1, ShpLine.Y1),
                                                       new P2(ShpLine.X2, ShpLine.Y2), out double t);
            log.AppendLine();
            log.AppendLine($"Khoảng cách tới Line: d = {d:0.0} (t = {t:0.00})");

            TxtHitLog.Text = log.ToString();
        }

        /// <summary>Tô đỏ đường viền hình được chọn, khôi phục hình chọn trước đó.</summary>
        private void Highlight(Shape? shape)
        {
            if (_selected is not null)
            {
                _selected.Stroke = _savedStroke;
                _selected.StrokeThickness = _savedThickness;
            }
            _selected = shape;
            if (shape is null) return;
            _savedStroke = shape.Stroke;
            _savedThickness = shape.StrokeThickness;
            shape.Stroke = Brushes.Red;
            shape.StrokeThickness = Math.Max(3, _savedThickness);
        }
    }
}
