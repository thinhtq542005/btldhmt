// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : MainWindow.Layout.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace Lab04_Transform2D
{
    /// <summary>
    /// Tab 3 – So sánh RenderTransform và LayoutTransform trên cùng một phần tử (Border "Dầm D1").
    ///   • LayoutTransform: áp dụng TRƯỚC bước bố cục (Measure/Arrange) → các phần tử khác nhường chỗ.
    ///   • RenderTransform: áp dụng SAU bố cục, chỉ lúc vẽ → bố cục giữ nguyên, hình có thể đè lên phần tử khác.
    /// </summary>
    public partial class MainWindow
    {
        private void InitLayoutTab() => ApplyLayoutTransform();

        private void Layout_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!IsLoaded) return;
            ApplyLayoutTransform();
        }

        private void Layout_Click(object sender, RoutedEventArgs e) => ApplyLayoutTransform();

        private void ApplyLayoutTransform()
        {
            double angle = SldLayoutAngle.Value, scale = SldLayoutScale.Value;
            TxtLayoutAngle.Text = $"Góc quay = {angle:0}°";
            TxtLayoutScale.Text = $"Tỷ lệ = {scale:0.0}";

            var g = new TransformGroup();
            g.Children.Add(new ScaleTransform(scale, scale));
            g.Children.Add(new RotateTransform(angle));

            if (RdoLayout.IsChecked == true)
            {
                LayoutTarget.RenderTransform = Transform.Identity;
                LayoutTarget.LayoutTransform = g;
            }
            else
            {
                LayoutTarget.LayoutTransform = Transform.Identity;
                LayoutTarget.RenderTransform = g;
            }
            LayoutTarget.RenderTransformOrigin = ChkOriginCenter.IsChecked == true ? new Point(0.5, 0.5) : new Point(0, 0);

            // Đọc kích thước sau khi WPF bố cục lại xong
            Dispatcher.BeginInvoke(new Action(WriteLayoutLog), DispatcherPriority.Render);
        }

        private void WriteLayoutLog()
        {
            if (LayoutTarget.Parent is not Visual parent) return;
            Rect bounds = LayoutTarget.TransformToVisual(parent).TransformBounds(new Rect(LayoutTarget.RenderSize));
            Point slot = LayoutTarget.TranslatePoint(new Point(0, 0), (UIElement)parent);
            var sb = new StringBuilder();
            sb.AppendLine($"Chế độ      : {(RdoLayout.IsChecked == true ? "LayoutTransform" : "RenderTransform")}");
            sb.AppendLine($"Width×Height: {LayoutTarget.Width:0} × {LayoutTarget.Height:0}");
            sb.AppendLine($"DesiredSize : {LayoutTarget.DesiredSize.Width:0} × {LayoutTarget.DesiredSize.Height:0}");
            sb.AppendLine($"RenderSize  : {LayoutTarget.RenderSize.Width:0} × {LayoutTarget.RenderSize.Height:0}");
            sb.AppendLine("Hộp bao trên màn hình:");
            sb.AppendLine($"  {bounds.Width:0} × {bounds.Height:0} tại ({bounds.X:0}; {bounds.Y:0})");
            sb.AppendLine($"Gốc (0;0) phần tử: ({slot.X:0}; {slot.Y:0})");
            sb.AppendLine();
            sb.AppendLine("DesiredSize lớn hơn kích thước gốc");
            sb.AppendLine("khi dùng LayoutTransform.");
            TxtLayoutLog.Text = sb.ToString();
        }
    }
}
