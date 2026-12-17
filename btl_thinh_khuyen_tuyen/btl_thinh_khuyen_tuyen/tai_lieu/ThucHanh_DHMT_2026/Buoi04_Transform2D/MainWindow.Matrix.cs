// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : MainWindow.Matrix.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab04_Transform2D
{
    /// <summary>
    /// Tab 1 – Chuỗi biến đổi và ma trận biến đổi kết hợp (composite transformation matrix).
    ///   • Hình xanh: đỉnh được biến đổi bằng Matrix3 tự cài đặt (M = Mₙ·…·M₁).
    ///   • Hình viền đỏ nét đứt: hình GỐC gắn RenderTransform = TransformGroup của WPF.
    ///     Hai hình trùng nhau chứng tỏ ma trận tính tay khớp với WPF.
    /// </summary>
    public partial class MainWindow
    {
        private WorldView? _view1;
        private readonly List<TransformStep> _steps = new();

        private static readonly P2[][] SampleShapes =
        {
            // Chữ F: không có trục đối xứng → thấy rõ quay, đối xứng
            new P2[] { new(0, 0), new(1, 0), new(1, 2), new(2, 2), new(2, 3), new(1, 3), new(1, 4), new(3, 4), new(3, 5), new(0, 5) },
            // Tiết diện chữ L
            new P2[] { new(0, 0), new(3, 0), new(3, 1), new(1, 1), new(1, 4), new(0, 4) },
            // Hình vuông (1; 1) – (2; 2): dùng cho ví dụ tỷ lệ quanh điểm
            new P2[] { new(3, 2), new(4, 2), new(4, 3), new(3, 3) }
        };

        private static readonly Brush ResultFill = new SolidColorBrush(Color.FromArgb(0x70, 0x15, 0x65, 0xC0));
        private static readonly Brush ResultStroke = new SolidColorBrush(Color.FromRgb(0x15, 0x65, 0xC0));
        private static readonly Brush OriginalFill = new SolidColorBrush(Color.FromArgb(0x40, 0x9E, 0x9E, 0x9E));
        private static readonly Brush StepStroke = new SolidColorBrush(Color.FromRgb(0x8E, 0x24, 0xAA));
        private static readonly Brush OrangeBrush = new SolidColorBrush(Color.FromRgb(0xE0, 0x7A, 0x1F));

        private void InitMatrixTab()
        {
            _view1 = new WorldView(Canvas1, -8, 8, -6, 7);
            _view1.Redraw += RedrawMatrixTab;
            UpdateParamLabels();
            RedrawMatrixTab();
        }

        private P2[] CurrentShape() => SampleShapes[Math.Max(0, CboShape.SelectedIndex)];

        // -----------------------------------------------------------------
        // Điều khiển
        // -----------------------------------------------------------------

        private void CboShape_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            RedrawMatrixTab();
        }

        private void CboKind_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            UpdateParamLabels();
        }

        private void Option1_Click(object sender, RoutedEventArgs e) => RedrawMatrixTab();

        /// <summary>Đổi nhãn và giá trị gợi ý của hai ô tham số theo loại biến đổi.</summary>
        private void UpdateParamLabels()
        {
            var kind = (StepKind)Math.Max(0, CboKind.SelectedIndex);
            (string a, string b, string va, string vb) = kind switch
            {
                StepKind.Translate => ("tx =", "ty =", "3", "0"),
                StepKind.Scale => ("sx =", "sy =", "2", "2"),
                StepKind.Rotate => ("θ (°) =", "", "90", ""),
                StepKind.Shear => ("shx =", "shy =", "0.5", "0"),
                _ => ("", "", "", "")
            };
            int n = TransformStep.ParameterCount(kind);
            LblA.Text = a; LblB.Text = b;
            TxtA.Text = va; TxtB.Text = vb;
            TxtA.IsEnabled = n >= 1;
            TxtB.IsEnabled = n >= 2;
        }

        private void BtnAddStep_Click(object sender, RoutedEventArgs e)
        {
            var kind = (StepKind)Math.Max(0, CboKind.SelectedIndex);
            int n = TransformStep.ParameterCount(kind);
            double a = 0, b = 0;
            if ((n >= 1 && !TryRead(TxtA, out a)) || (n >= 2 && !TryRead(TxtB, out b)))
            {
                MessageBox.Show("Tham số không hợp lệ. Ví dụ: 2, -1.5 hoặc 0,5", "Lab 04");
                return;
            }
            _steps.Add(new TransformStep(kind, a, b));
            RefreshStepList(_steps.Count - 1);
        }

        private void BtnUp_Click(object sender, RoutedEventArgs e) => MoveSelected(-1);
        private void BtnDown_Click(object sender, RoutedEventArgs e) => MoveSelected(+1);

        private void MoveSelected(int delta)
        {
            int i = LstSteps.SelectedIndex, j = i + delta;
            if (i < 0 || j < 0 || j >= _steps.Count) return;
            (_steps[i], _steps[j]) = (_steps[j], _steps[i]);
            RefreshStepList(j);
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            int i = LstSteps.SelectedIndex;
            if (i < 0) return;
            _steps.RemoveAt(i);
            RefreshStepList(Math.Min(i, _steps.Count - 1));
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _steps.Clear();
            RefreshStepList(-1);
        }

        // --- Ví dụ trên slide ---------------------------------------------------
        private void BtnPresetPivot_Click(object sender, RoutedEventArgs e)
            => LoadPreset(0, new TransformStep(StepKind.Translate, -2, -1), new TransformStep(StepKind.Rotate, 90), new TransformStep(StepKind.Translate, 2, 1));

        private void BtnPresetRT_Click(object sender, RoutedEventArgs e)
            => LoadPreset(0, new TransformStep(StepKind.Rotate, 90), new TransformStep(StepKind.Translate, 3, 0));

        private void BtnPresetTR_Click(object sender, RoutedEventArgs e)
            => LoadPreset(0, new TransformStep(StepKind.Translate, 3, 0), new TransformStep(StepKind.Rotate, 90));

        private void BtnPresetScaleAbout_Click(object sender, RoutedEventArgs e)
            => LoadPreset(2, new TransformStep(StepKind.Translate, -1, -1), new TransformStep(StepKind.Scale, 2, 2), new TransformStep(StepKind.Translate, 1, 1));

        private void LoadPreset(int shapeIndex, params TransformStep[] steps)
        {
            _steps.Clear();
            _steps.AddRange(steps);
            if (CboShape.SelectedIndex != shapeIndex) CboShape.SelectedIndex = shapeIndex;
            RefreshStepList(-1);
        }

        private void RefreshStepList(int select)
        {
            LstSteps.Items.Clear();
            for (int k = 0; k < _steps.Count; k++)
                LstSteps.Items.Add($"{k + 1}. {_steps[k]}");
            LstSteps.SelectedIndex = select;
            RedrawMatrixTab();
        }

        // -----------------------------------------------------------------
        // Vẽ và in ma trận
        // -----------------------------------------------------------------

        private void RedrawMatrixTab()
        {
            if (_view1 is null) return;
            var v = _view1;
            v.Clear();

            P2[] orig = CurrentShape();
            Matrix3 m = TransformStep.Compose(_steps);

            // 1. Hình gốc
            v.AddPolygon(orig, OriginalFill, Brushes.Gray, 1.5, dashed: true);

            // 2. Hình sau từng bước (kết hợp dần M₁, M₂·M₁, …)
            if (ChkSteps.IsChecked == true)
            {
                Matrix3 partial = Matrix3.Identity;
                for (int k = 0; k + 1 < _steps.Count; k++)
                {
                    partial = _steps[k].ToMatrix() * partial;
                    var pts = orig.Select(p => partial.Apply(p)).ToArray();
                    v.AddPolygon(pts, null, StepStroke, 1.5, dashed: true);
                    v.AddLabel(pts[0], $"sau bước {k + 1}", StepStroke, 6, -20, 12);
                }
            }

            // 3. Kết quả tính bằng Matrix3
            var res = orig.Select(p => m.Apply(p)).ToArray();
            v.AddPolygon(res, ResultFill, ResultStroke, 2.5);

            // 4. Đối chiếu: hình gốc + RenderTransform = TransformGroup (WPF tự biến đổi khi vẽ)
            TransformGroup group = WpfConvert.ToGroup(_steps);
            if (ChkWpf.IsChecked == true)
                v.AddPolygon(orig, null, Brushes.Red, 1.5, dashed: true, renderTransform: group);

            // 5. Đánh dấu đỉnh P0 để thấy chiều của hình (đối xứng làm đảo chiều)
            v.AddDot(orig[0], Brushes.Gray, 4);
            v.AddLabel(orig[0], "P0", Brushes.DimGray, -26, -4);
            v.AddDot(res[0], OrangeBrush, 5);
            v.AddLabel(res[0], "P0'", OrangeBrush, 6, -4, 14, true);

            WriteMatrixLog(orig, res, m, group.Value);
        }

        private void WriteMatrixLog(P2[] orig, P2[] res, Matrix3 m, Matrix wpf)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Chuỗi (làm từ trên xuống):");
            if (_steps.Count == 0) sb.AppendLine("  (trống – ma trận đơn vị)");
            for (int k = 0; k < _steps.Count; k++) sb.AppendLine($"  M{k + 1} = {_steps[k]}");
            if (_steps.Count > 0)
            {
                sb.Append("M = ");
                sb.AppendLine(string.Join("·", Enumerable.Range(1, _steps.Count).Reverse().Select(k => $"M{k}")));
            }
            sb.AppendLine();
            sb.AppendLine("Ma trận biến đổi kết hợp – composite transformation matrix (vector cột):");
            sb.AppendLine(m.ToMultilineString());
            sb.AppendLine($"det = {Fmt(m.Determinant)}" + (m.Determinant < 0 ? "  (< 0: có đối xứng)" : ""));
            sb.AppendLine();
            sb.AppendLine("WPF TransformGroup.Value");
            sb.AppendLine("(vector hàng = chuyển vị):");
            sb.AppendLine($"  M11 = {Fmt(wpf.M11)}   M12 = {Fmt(wpf.M12)}");
            sb.AppendLine($"  M21 = {Fmt(wpf.M21)}   M22 = {Fmt(wpf.M22)}");
            sb.AppendLine($"  OffsetX = {Fmt(wpf.OffsetX)}   OffsetY = {Fmt(wpf.OffsetY)}");
            bool same = WpfConvert.FromWpf(wpf).ApproxEquals(m, 1e-6);
            sb.AppendLine(same ? "→ KHỚP với ma trận tự tính" : "→ KHÁC ma trận tự tính!");
            sb.AppendLine();
            sb.AppendLine("Đỉnh:  P  →  P' = M·P");
            for (int i = 0; i < orig.Length; i++)
                sb.AppendLine($"  P{i}: ({Fmt(orig[i].X)}; {Fmt(orig[i].Y)}) → ({Fmt(res[i].X)}; {Fmt(res[i].Y)})");
            TxtMatrixLog.Text = sb.ToString();
        }
    }
}
