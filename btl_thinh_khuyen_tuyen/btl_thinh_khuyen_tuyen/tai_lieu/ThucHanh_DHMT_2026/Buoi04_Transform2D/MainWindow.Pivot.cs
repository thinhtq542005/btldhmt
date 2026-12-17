// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : MainWindow.Pivot.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Lab04_Transform2D
{
    /// <summary>
    /// Tab 2 – Quay (và tỷ lệ) quanh điểm bất kỳ C:
    ///   M = T(C) · R(θ) · S(k) · T(−C)
    /// Hiển thị hình sau từng bước và đối chiếu với RotateTransform(θ, Cx, Cy) / ScaleTransform(k, k, Cx, Cy).
    /// </summary>
    public partial class MainWindow
    {
        private WorldView? _view2;
        private P2 _pivot = new(2, 1);

        private static readonly Brush Step1Stroke = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32));

        private void InitPivotTab()
        {
            _view2 = new WorldView(Canvas2, -8, 8, -6, 7);
            _view2.Redraw += RedrawPivotTab;
            RedrawPivotTab();
        }

        private void Pivot_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!IsLoaded) return;
            RedrawPivotTab();
        }

        private void Pivot_Click(object sender, RoutedEventArgs e) => RedrawPivotTab();

        private void Canvas2_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_view2 is null) return;
            P2 w = _view2.ToWorld(e.GetPosition(Canvas2));
            // Làm tròn về bội số 0,5 để dễ tính tay
            _pivot = new P2(Math.Round(w.X * 2) / 2, Math.Round(w.Y * 2) / 2);
            RedrawPivotTab();
        }

        private void RedrawPivotTab()
        {
            if (_view2 is null) return;
            var v = _view2;
            double theta = SldAngle.Value, k = SldPivotScale.Value;
            TxtAngle.Text = $"Góc quay θ = {theta:0}°";
            TxtPivotScale.Text = $"Hệ số tỷ lệ k = {k:0.00}";
            v.Clear();

            P2[] orig = SampleShapes[0];
            Matrix3 toOrigin = Matrix3.Translation(-_pivot.X, -_pivot.Y);
            Matrix3 linear = Matrix3.Rotation(theta) * Matrix3.Scaling(k, k);
            Matrix3 back = Matrix3.Translation(_pivot.X, _pivot.Y);
            Matrix3 m = back * linear * toOrigin;

            v.AddPolygon(orig, OriginalFill, Brushes.Gray, 1.5, dashed: true);
            if (ChkPivotSteps.IsChecked == true)
            {
                var s1 = orig.Select(p => toOrigin.Apply(p)).ToArray();
                var s2 = s1.Select(p => linear.Apply(p)).ToArray();
                v.AddPolygon(s1, null, Step1Stroke, 1.5, dashed: true);
                v.AddLabel(s1[0], "① sau T(−C)", Step1Stroke, 6, -20, 12);
                v.AddPolygon(s2, null, StepStroke, 1.5, dashed: true);
                v.AddLabel(s2[0], "② sau R·S", StepStroke, 6, -20, 12);
            }
            var res = orig.Select(p => m.Apply(p)).ToArray();
            v.AddPolygon(res, ResultFill, ResultStroke, 2.5);
            v.AddLabel(res[0], "③ kết quả", ResultStroke, 6, -20, 12, true);

            if (ChkPivotWpf.IsChecked == true)
            {
                var g = new TransformGroup();
                g.Children.Add(new ScaleTransform(k, k, _pivot.X, _pivot.Y));
                g.Children.Add(new RotateTransform(theta, _pivot.X, _pivot.Y));
                v.AddPolygon(orig, null, Brushes.Red, 1.5, dashed: true, renderTransform: g);
            }

            v.AddDot(_pivot, OrangeBrush, 6);
            v.AddLabel(_pivot, $"C({Fmt(_pivot.X)}; {Fmt(_pivot.Y)})", OrangeBrush, 8, 4, 14, true);
            v.AddDot(new P2(0, 0), Brushes.Black, 3);

            var sb = new StringBuilder();
            sb.AppendLine($"C = ({Fmt(_pivot.X)}; {Fmt(_pivot.Y)}),  θ = {theta:0}°,  k = {Fmt(k)}");
            sb.AppendLine();
            sb.AppendLine("T(−C):"); sb.AppendLine(toOrigin.ToMultilineString());
            sb.AppendLine("R(θ)·S(k):"); sb.AppendLine(linear.ToMultilineString());
            sb.AppendLine("T(C):"); sb.AppendLine(back.ToMultilineString());
            sb.AppendLine();
            sb.AppendLine("M = T(C)·R(θ)·S(k)·T(−C):");
            sb.AppendLine(m.ToMultilineString());
            // Dạng rút gọn: phần tịnh tiến t = C − L·C
            P2 lc = linear.Apply(_pivot);
            sb.AppendLine();
            sb.AppendLine("Rút gọn: t = C − L·C");
            sb.AppendLine($"  L·C = ({Fmt(lc.X)}; {Fmt(lc.Y)})");
            sb.AppendLine($"  t   = ({Fmt(_pivot.X - lc.X)}; {Fmt(_pivot.Y - lc.Y)})");
            sb.AppendLine();
            sb.AppendLine($"Kiểm tra: M·C = ({Fmt(m.Apply(_pivot).X)}; {Fmt(m.Apply(_pivot).Y)}) = C");
            TxtPivotLog.Text = sb.ToString();
        }
    }
}
