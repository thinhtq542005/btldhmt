// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : Views/LayoutLabWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Lab06_MiniProject3D_UI.Views
{
    /// <summary>
    /// Thử các panel bố cục của WPF. Mọi panel làm việc qua hai lượt:
    ///   Measure: hỏi mỗi con "muốn rộng bao nhiêu" (DesiredSize);
    ///   Arrange: cấp cho mỗi con một hình chữ nhật (vị trí + kích thước).
    /// Canvas (Buổi 1 – 5) bỏ qua bước này: con tự đặt tọa độ tuyệt đối.
    /// </summary>
    public partial class LayoutLabWindow : Window
    {
        private static readonly string[] Materials =
            { "B20", "B25", "B30", "B35", "B40", "CB300-V", "CB400-V", "CB500-V", "SS400", "Q345", "Gạch", "Kính" };

        public LayoutLabWindow()
        {
            InitializeComponent();
            foreach (string m in Materials)
            {
                SampleWrap.Children.Add(MakeBlock(m, 96));
                SampleUniform.Children.Add(MakeBlock(m, double.NaN));
            }
            BuildGrid();
        }

        private Border MakeBlock(string text, double width) => new()
        {
            Style = (Style)FindResource("Block"),
            Width = width,                                  // NaN = Auto (để panel quyết định)
            Height = 48,
            Child = new TextBlock { Text = text, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };

        // ----------------------------------------------------------- StackPanel
        private void Orientation_Checked(object sender, RoutedEventArgs e)
        {
            if (SampleStack is null) return;                // sự kiện có thể chạy trong InitializeComponent
            SampleStack.Orientation = OrientV.IsChecked == true ? Orientation.Vertical : Orientation.Horizontal;
        }

        // ----------------------------------------------------------- DockPanel: thứ tự khai báo quyết định
        private bool _leftFirst;

        private void DockOrder_Click(object sender, RoutedEventArgs e)
        {
            _leftFirst = !_leftFirst;
            SampleDock.Children.Remove(DockLeft);
            SampleDock.Children.Remove(DockTop);
            if (_leftFirst)
            {
                SampleDock.Children.Insert(0, DockTop);
                SampleDock.Children.Insert(0, DockLeft);   // Left đứng đầu → chiếm trọn chiều cao bên trái
            }
            else
            {
                SampleDock.Children.Insert(0, DockLeft);
                SampleDock.Children.Insert(0, DockTop);    // Top đứng đầu → chiếm trọn chiều rộng phía trên
            }
            DockOrderButton.Content = _leftFirst ? "Đổi thứ tự: Top trước Left" : "Đổi thứ tự: Left trước Top";
        }

        // ----------------------------------------------------------- Grid: Fixed / Auto / Star
        private void ApplyColumns_Click(object sender, RoutedEventArgs e) => BuildGrid();

        private void BuildGrid()
        {
            var conv = new GridLengthConverter();
            GridLength[] defs;
            try
            {
                defs = ColumnsBox.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                                      .Select(t => (GridLength)conv.ConvertFromInvariantString(t)!)
                                      .ToArray();
                if (defs.Length == 0) throw new FormatException();
            }
            catch (Exception)
            {
                GridFormula.Text = "Cú pháp: 200, *, 2*, Auto (phân tách bằng dấu phẩy, số thập phân dùng dấu chấm)";
                return;
            }

            SampleGrid.Children.Clear();
            SampleGrid.ColumnDefinitions.Clear();
            for (int i = 0; i < defs.Length; i++)
            {
                SampleGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = defs[i] });
                var cell = new Border
                {
                    Style = (Style)FindResource("Block"),
                    Child = new TextBlock { Text = Describe(defs[i]), TextWrapping = TextWrapping.Wrap }
                };
                Grid.SetColumn(cell, i);
                SampleGrid.Children.Add(cell);
            }
        }

        private static string Describe(GridLength g) => g.GridUnitType switch
        {
            GridUnitType.Auto => "Auto (vừa nội dung)",
            GridUnitType.Star => g.Value == 1 ? "*" : $"{g.Value:0.##}*",
            _ => $"{g.Value:0} (cố định)"
        };

        // Sau mỗi lần Arrange: in độ rộng thực và công thức chia phần còn lại
        private void SampleGrid_SizeChanged(object sender, SizeChangedEventArgs e) => Dispatcher.BeginInvoke(new Action(ShowWidths));  // đợi Arrange xong mới đọc ActualWidth

        private void ShowWidths()
        {
            var cols = SampleGrid.ColumnDefinitions;
            if (cols.Count == 0) return;
            double total = SampleGrid.ActualWidth;
            double used = cols.Where(c => !c.Width.IsStar).Sum(c => c.ActualWidth);
            double stars = cols.Where(c => c.Width.IsStar).Sum(c => c.Width.Value);

            var sb = new StringBuilder();
            sb.AppendLine($"W = {total:0}; cột số + Auto = {used:0}; còn lại = {total - used:0}" +
                          (stars > 0 ? $"; 1* = {total - used:0} / {stars:0.##} = {(total - used) / stars:0.0}" : ""));
            sb.Append("ActualWidth: ").Append(string.Join("  |  ", cols.Select(c => $"{Describe(c.Width)} → {c.ActualWidth:0.0}")));
            GridFormula.Text = sb.ToString();
        }
    }
}
