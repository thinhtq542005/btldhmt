// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (hộp thoại Mô hình mới và Sửa lưới, tầng dựng bằng mã), đã sửa/kiểm chứng: phần kiểm tra dữ liệu nằm ở Core (StructureEditor.Validate/Apply) có kiểm thử; phần giao diện biên dịch thử, chạy thật do sinh viên kiểm.
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EtabsMini.Core;

namespace btl_thinh_khuyen_tuyen;

/// <summary>Phần chung của hai hộp thoại: nút Đồng ý/Hủy, dòng báo lỗi, đọc số (chấp nhận cả dấu phẩy thập phân).</summary>
public abstract class FormDialog : Window
{
    private readonly TextBlock _error = new() { Foreground = Brushes.Firebrick, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 6), MaxWidth = 640, HorizontalAlignment = HorizontalAlignment.Left };

    protected void Build(string title, UIElement body, Action accept)
    {
        Title = title; SizeToContent = SizeToContent.WidthAndHeight; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; MaxHeight = SystemParameters.WorkArea.Height; Background = (Brush)Application.Current.Resources["Brush.Surface"];
        var ok = new Button { Content = "Đồng ý", IsDefault = true, MinWidth = 80 }; var cancel = new Button { Content = "Hủy", IsCancel = true, MinWidth = 80 };
        ok.Click += (_, _) => { try { accept(); DialogResult = true; } catch (ArgumentException ex) { _error.Text = ex.Message; } };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right }; buttons.Children.Add(ok); buttons.Children.Add(cancel);
        var sp = new StackPanel { Margin = new Thickness(14) }; sp.Children.Add(body); sp.Children.Add(_error); sp.Children.Add(buttons);
        Content = sp;
    }

    protected static double Num(TextBox t, string what)
        => double.TryParse(t.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && double.IsFinite(v) ? v : throw new ArgumentException($"{what}: \"{t.Text}\" không phải số.");
    protected static int Int(TextBox t, string what) => int.TryParse(t.Text.Trim(), out int v) ? v : throw new ArgumentException($"{what}: \"{t.Text}\" không phải số nguyên.");
    protected static TextBox Box(string text, double width = 64) => new() { Text = text, Width = width, Margin = new Thickness(3), Padding = new Thickness(2) };
    protected static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
}

/// <summary>Mô hình mới: lưới đều, số tầng, chiều cao tầng (như New Model Quick Templates của ETABS).</summary>
public sealed class NewModelDialog : FormDialog
{
    public StructuralModel Result { get; private set; }

    public NewModelDialog()
    {
        var g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        TextBox Field(string label, string value)
        {
            int r = g.RowDefinitions.Count; g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var l = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) }; var b = Box(value);
            Grid.SetRow(l, r); Grid.SetRow(b, r); Grid.SetColumn(b, 1); g.Children.Add(l); g.Children.Add(b); return b;
        }
        var nx = Field("Số đường trục theo phương X (1, 2, 3…)", "4"); var ny = Field("Số đường trục theo phương Y (A, B, C…)", "5");
        var dx = Field("Khoảng cách trục theo X (m)", "6"); var dy = Field("Khoảng cách trục theo Y (m)", "5");
        var ns = Field("Số tầng", "3"); var h = Field("Chiều cao tầng (m)", "3.6");
        var frame = new CheckBox { Content = "Dựng sẵn cột 300×300, dầm 220×450, sàn 120", Margin = new Thickness(0, 8, 0, 0) };
        var sp = new StackPanel(); sp.Children.Add(g); sp.Children.Add(frame);
        sp.Children.Add(new TextBlock { Text = "Không tích: chỉ có lưới trục, tự vẽ từ đầu.", Foreground = Brushes.Gray, FontSize = 11, Margin = new Thickness(18, 2, 0, 0) });
        Build("Mô hình mới", sp, () => Result = ModelFactory.CreateNew(Count(nx, "Số trục X", 26), Count(ny, "Số trục Y", 26), Num(dx, "Khoảng cách trục X"), Num(dy, "Khoảng cách trục Y"), Count(ns, "Số tầng", 60), Num(h, "Chiều cao tầng"), frame.IsChecked == true));
    }

    private static int Count(TextBox t, string what, int max) { int v = Int(t, what); return v >= 1 && v <= max ? v : throw new ArgumentException($"{what} phải từ 1 đến {max}."); }
}

/// <summary>Sửa lưới trục và tầng: mỗi đường trục/tầng là một dòng, có thể thêm, xóa, đổi số.</summary>
public sealed class GridStoryDialog : FormDialog
{
    private sealed class Line { public int? Old; public TextBox Value; public TextBox Name; public UIElement View; }
    private readonly List<Line> _x = new(), _y = new(), _z = new();        // _z: từ dưới lên
    public ModelState Result { get; private set; }

    public GridStoryDialog(StructuralModel m)
    {
        var cols = new StackPanel { Orientation = Orientation.Horizontal };
        cols.Children.Add(LineColumn("Trục phương X (m)", _x, m.Grid.X));
        cols.Children.Add(LineColumn("Trục phương Y (m)", _y, m.Grid.Y));
        cols.Children.Add(StoryColumn(m));
        var follow = new CheckBox { Content = "Cấu kiện đi theo khi dời trục", IsChecked = true, Margin = new Thickness(0, 10, 0, 2) };
        var copy = new CheckBox { Content = "Tầng mới: sao chép cấu kiện của tầng ngay dưới", IsChecked = true, Margin = new Thickness(0, 2, 0, 0) };
        var sp = new StackPanel(); sp.Children.Add(cols); sp.Children.Add(follow); sp.Children.Add(copy);
        sp.Children.Add(new TextBlock { Text = "Trục được đánh số/chữ lại theo thứ tự tọa độ. Xóa trục không xóa cấu kiện; xóa tầng thì xóa cấu kiện của tầng đó. Có thể hoàn tác bằng Ctrl+Z.", Foreground = Brushes.Gray, FontSize = 11, TextWrapping = TextWrapping.Wrap, MaxWidth = 640, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 6, 0, 0) });
        Build("Sửa lưới trục và tầng", sp, () => Result = StructureEditor.Apply(m,
            _x.Select(l => new GridLineRow(l.Old, Num(l.Value, "Trục X"))).ToList(), _y.Select(l => new GridLineRow(l.Old, Num(l.Value, "Trục Y"))).ToList(),
            _z.Select(l => new StoryRow(l.Old, l.Name.Text, Num(l.Value, "Chiều cao tầng " + l.Name.Text))).ToList(), follow.IsChecked == true, copy.IsChecked == true));
    }

    private static GroupBox Column(string title, StackPanel rows, Button add)
    {
        var sp = new StackPanel { Margin = new Thickness(4) };
        sp.Children.Add(new ScrollViewer { Content = rows, Height = 250, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }); sp.Children.Add(add);
        return new GroupBox { Header = title, Content = sp, Margin = new Thickness(0, 0, 8, 0) };
    }
    private static Button Small(string text, string tip, Action act) { var b = new Button { Content = text, ToolTip = tip, Focusable = false, Padding = new Thickness(6, 1, 6, 1), Margin = new Thickness(1) }; b.Click += (_, _) => act(); return b; }

    private static GroupBox LineColumn(string title, List<Line> list, IReadOnlyList<double> values)
    {
        var rows = new StackPanel();
        void AddRow(int? old, double v)
        {
            var l = new Line { Old = old, Value = Box(F(v)) };
            var row = new StackPanel { Orientation = Orientation.Horizontal }; row.Children.Add(l.Value);
            row.Children.Add(Small("Xóa", "Xóa đường trục này", () => { list.Remove(l); rows.Children.Remove(row); }));
            l.View = row; list.Add(l); rows.Children.Add(row);
        }
        for (int i = 0; i < values.Count; i++) AddRow(i, values[i]);
        double step = values.Count > 1 ? values[^1] - values[^2] : 6;
        return Column(title, rows, Small("Thêm trục", "Thêm một đường trục; sửa tọa độ để đặt vào vị trí bất kỳ", () =>
            AddRow(null, list.Select(l => double.TryParse(l.Value.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : 0).DefaultIfEmpty(-step).Max() + step)));
    }

    private GroupBox StoryColumn(StructuralModel m)
    {
        var rows = new StackPanel();
        void Redraw() { rows.Children.Clear(); foreach (var l in Enumerable.Reverse(_z)) rows.Children.Add(l.View); }                 // tầng trên cùng nằm trên cùng
        void Insert(int at, int? old, string name, double h)
        {
            var l = new Line { Old = old, Name = Box(name, 70), Value = Box(F(h)) };
            var row = new StackPanel { Orientation = Orientation.Horizontal }; row.Children.Add(l.Name); row.Children.Add(l.Value);
            row.Children.Add(Small("Chèn trên", "Chèn một tầng mới ngay trên tầng này", () => Insert(_z.IndexOf(l) + 1, null, NewName(), h)));
            row.Children.Add(Small("Xóa", "Xóa tầng này và cấu kiện của nó", () => { _z.Remove(l); Redraw(); }));
            l.View = row; _z.Insert(at, l); Redraw();
        }
        string NewName() { int k = _z.Count + 1; while (_z.Any(l => l.Name.Text.Trim() == "T" + k)) k++; return "T" + k; }
        double z = 0;
        for (int i = 0; i < m.Stories.Count; i++) { Insert(i, i, m.Stories[i].Name, m.Stories[i].Elevation - z); z = m.Stories[i].Elevation; }
        return Column("Tầng: tên, chiều cao (m) – tầng trên cùng ở trên", rows, Small("Thêm tầng trên cùng", "", () => Insert(_z.Count, null, NewName(), 3.6)));
    }
}
