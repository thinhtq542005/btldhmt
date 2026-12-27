// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 27/12/2026, sinh toàn bộ tệp (dải thông tin tương tác của chủ đề D: kiểu bắt điểm, tọa độ, kiểu khung chọn, số cấu kiện đang chọn), đã kiểm chứng: build và chụp giao diện từng trạng thái.
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using EtabsMini.Core;
using EtabsMini.Core.Interaction;

namespace btl_thinh_khuyen_tuyen;

/// <summary>Dải dưới của tab D và A. Chỉ hiển thị lại kết quả của PlanSnap và SelectionBox, không tự tính gì.</summary>
public partial class MainWindow
{
    private enum Gesture { Click, Window, Crossing }

    private Border _interactionBar;
    private TextBlock _barSnap, _barCoord, _barLevel, _barCount, _barKinds;
    private readonly Dictionary<SnapKind, Border> _snapChips = new();
    private readonly Dictionary<Gesture, Border> _gestureChips = new();

    private Border BuildInteractionBar()
    {
        _barSnap = Big("–"); _barCoord = Big("–"); _barCount = Big("0"); _barLevel = Lbl("", false, 11); _barKinds = Lbl("", false, 11);
        _barLevel.Foreground = _barKinds.Foreground = Theme("Muted");

        var red = new SolidColorBrush(Color.FromRgb(220, 30, 30));               // cùng màu, cùng hình với ký hiệu vẽ trên mặt bằng
        _snapChips[SnapKind.GridPoint] = Chip("Giao lưới", Glyph("M 1,8 H 15 M 8,1 V 15 M 8,3 A 5,5 0 1 1 7.99,3", red, 1.6));
        _snapChips[SnapKind.ElementPoint] = Chip("Đầu cấu kiện", Glyph("M 3,3 H 13 V 13 H 3 Z", red, 1.6));
        _snapChips[SnapKind.GridLine] = Chip("Đường trục", Glyph("M 3,3 L 13,13 M 3,13 L 13,3", red, 1.6));

        var crossing = Glyph("M 1,3 H 17 V 13 H 1 Z", Brushes.SeaGreen, 1.5); crossing.StrokeDashArray = new DoubleCollection { 2.5, 1.8 };
        _gestureChips[Gesture.Click] = Chip("Bấm: 1 cấu kiện", Glyph("M 4,1 L 13,9 L 8.6,9.6 L 6.4,14 Z", Theme("Ink"), 1.2));
        _gestureChips[Gesture.Window] = Chip("→ Window: nằm trọn", Glyph("M 1,3 H 17 V 13 H 1 Z", Brushes.RoyalBlue, 1.5));
        _gestureChips[Gesture.Crossing] = Chip("← Crossing: chạm là chọn", crossing);

        var g = new Grid { Margin = new Thickness(6, 6, 6, 6) };
        foreach (double w in new[] { 1.35, 0.95, 1.75, 0.95 }) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w, GridUnitType.Star) });
        void Cell(int col, string title, FrameworkElement main, FrameworkElement detail)
        {
            var sp = new StackPanel { Margin = new Thickness(10, 0, 6, 0) };
            sp.Children.Add(new TextBlock { Text = title, FontSize = 11.5, Foreground = Theme("Accent"), FontWeight = FontWeights.SemiBold, Margin = new Thickness(2, 0, 0, 0) });
            if (main != null) sp.Children.Add(main);
            sp.Children.Add(detail);
            var cell = new Border { Child = sp, BorderBrush = Theme("Line"), BorderThickness = new Thickness(col == 0 ? 0 : 1, 0, 0, 0) };
            Grid.SetColumn(cell, col); g.Children.Add(cell);
        }
        Cell(0, "Bắt điểm (trong 15 px)", _barSnap, Row(_snapChips.Values.ToArray<UIElement>()));
        Cell(1, "Tọa độ con trỏ (m)", _barCoord, _barLevel);
        Cell(2, "Kiểu chọn", null, Row(_gestureChips.Values.ToArray<UIElement>()));
        Cell(3, "Đang chọn", _barCount, _barKinds);

        ShowSnap(null); ShowGesture(null);
        return _interactionBar = new Border { Child = g, Background = Theme("Card"), BorderBrush = Theme("Line"), BorderThickness = new Thickness(0, 1, 0, 0) };
    }

    private TextBlock Big(string s) => new() { Text = s, FontSize = 18, FontWeight = FontWeights.SemiBold, Foreground = Theme("Ink"), TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(2, 0, 0, 1) };

    private static Path Glyph(string data, Brush stroke, double thickness)
        => new() { Data = Geometry.Parse(data), Stroke = stroke, StrokeThickness = thickness, Width = 18, Height = 16, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0) };

    private Border Chip(string text, Path glyph)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal };
        sp.Children.Add(glyph);
        sp.Children.Add(new TextBlock { Text = text, FontSize = 11.5, VerticalAlignment = VerticalAlignment.Center });
        return new Border { Child = sp, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(4), Padding = new Thickness(5, 2, 7, 2), Margin = new Thickness(0, 2, 4, 2) };
    }

    private void Mark(Border chip, bool on)
    {
        chip.Background = on ? Theme("AccentSoft") : Brushes.Transparent;
        chip.BorderBrush = on ? Theme("Accent") : Theme("Line");
    }

    /// <summary>Hiện kết quả bắt điểm dưới con trỏ; null: con trỏ không ở trên mặt bằng.</summary>
    private void ShowSnap(SnapResult? snap)
    {
        SnapKind kind = snap?.Kind ?? SnapKind.None;
        _barSnap.Text = snap == null ? "Đưa chuột vào mặt bằng" : kind == SnapKind.None ? "Điểm tự do" : char.ToUpper(snap.Value.Label[0]) + snap.Value.Label[1..];
        _barCoord.Text = snap is { } s ? FormattableString.Invariant($"{s.X:0.00} ; {s.Y:0.00}") : "–";
        _barLevel.Text = snap == null ? "" : FormattableString.Invariant($"z = {_plan.Level:0.00} ({_plan.LevelName})");
        foreach (var (k, chip) in _snapChips) Mark(chip, k == kind);
    }

    /// <summary>Đánh dấu kiểu chọn vừa dùng: null là bấm từng cấu kiện, true là Crossing, false là Window.</summary>
    private void ShowGesture(bool? crossing)
    {
        Gesture now = crossing switch { null => Gesture.Click, true => Gesture.Crossing, false => Gesture.Window };
        foreach (var (k, chip) in _gestureChips) Mark(chip, k == now);
    }

    private void UpdateSelectionReadout()
    {
        _barCount.Text = $"{_selected.Count} cấu kiện";
        _barKinds.Text = $"{_selected.OfType<Column>().Count()} cột · {_selected.OfType<Beam>().Count()} dầm · {_selected.OfType<Wall>().Count()} tường · {_selected.OfType<Slab>().Count()} sàn";
    }
}
