// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06b (Buổi 6) – Ví dụ layout cơ bản của WPF
//  Tệp       : Pages/P11_ColorStyles.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab06b_LayoutCoBan.Pages
{
    /// <summary>
    /// Trang 11: vẽ palette (tầng 1) từ khóa tài nguyên và đổi theme (tầng 2) lúc chạy.
    /// </summary>
    public partial class P11_ColorStyles : Page
    {
        private static readonly int[] Steps = { 50, 100, 200, 300, 400, 500, 600, 700, 800, 900 };

        public P11_ColorStyles()
        {
            InitializeComponent();
            BuildPalette();
            // Frame tạo trang mới mỗi lần mở: đồng bộ nút chọn với theme đang dùng
            bool isDark = Application.Current.Resources.MergedDictionaries
                .Any(d => d.Source != null && d.Source.OriginalString.Contains("Theme.Dark"));
            if (isDark) DarkRadio.IsChecked = true;
        }

        // ---------------------------------------------------------------- Tầng 1: đọc Color theo khóa "Blue600"…
        private void BuildPalette()
        {
            foreach (string family in new[] { "Blue", "Orange", "Gray" })
            {
                var row = new WrapPanel { Margin = new Thickness(0, 0, 0, 4) };
                var label = new TextBlock { Text = family, Width = 64, VerticalAlignment = VerticalAlignment.Center };
                label.SetResourceReference(TextBlock.ForegroundProperty, "Brush.Text");   // = {DynamicResource Brush.Text} viết bằng C#
                row.Children.Add(label);
                foreach (int step in Steps)
                {
                    var c = (Color)FindResource($"{family}{step}");     // khóa Color trong Palette.xaml
                    bool dark = 0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B < 140;   // chọn chữ đen/trắng (ước lượng nhanh)
                    row.Children.Add(new Border
                    {
                        Width = 64, Height = 40, Margin = new Thickness(0, 0, 2, 0),
                        Background = new SolidColorBrush(c),
                        Child = new TextBlock
                        {
                            Text = step.ToString(), FontSize = 11, Margin = new Thickness(4, 2, 0, 0),
                            Foreground = dark ? Brushes.White : Brushes.Black
                        }
                    });
                }
                PalettePanel.Children.Add(row);
            }
        }

        // ---------------------------------------------------------------- Tầng 2: thay ResourceDictionary theme
        private void Theme_Checked(object sender, RoutedEventArgs e)
        {
            if (LightRadio is null || DarkRadio is null) return;     // Checked có thể chạy trong InitializeComponent
            string file = DarkRadio.IsChecked == true ? "Theme.Dark.xaml" : "Theme.Light.xaml";
            var next = new ResourceDictionary
            {
                Source = new Uri($"/Lab06b_LayoutCoBan;component/Themes/{file}", UriKind.Relative)
            };

            var merged = Application.Current.Resources.MergedDictionaries;
            var current = merged.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme."));
            if (current is null) merged.Insert(0, next);
            else merged[merged.IndexOf(current)] = next;        // mọi DynamicResource Brush.* cập nhật ngay
        }
    }
}
