// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : Views/ContrastWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab06_MiniProject3D_UI.Views
{
    /// <summary>Nhập hai mã màu → độ chói tương đối, tỷ lệ tương phản, đạt/không đạt WCAG.</summary>
    public partial class ContrastWindow : Window
    {
        public ContrastWindow()
        {
            InitializeComponent();
            Update();
        }

        private void Color_Changed(object sender, TextChangedEventArgs e) => Update();

        private void Swap_Click(object sender, RoutedEventArgs e)
            => (FgBox.Text, BgBox.Text) = (BgBox.Text, FgBox.Text);

        private void Preset_Click(object sender, RoutedEventArgs e)
        {
            var parts = ((string)((Button)sender).Tag).Split('|');
            FgBox.Text = parts[0];
            BgBox.Text = parts[1];
        }

        private static bool TryParse(string text, out Color color)
        {
            try
            {
                color = (Color)ColorConverter.ConvertFromString(text.Trim());
                return true;
            }
            catch (Exception)          // FormatException, NotSupportedException, … khi mã màu sai
            {
                color = Colors.Transparent;
                return false;
            }
        }

        private void Update()
        {
            // TextChanged của FgBox có thể chạy trong InitializeComponent, khi các phần tử sau chưa tạo
            if (BgBox is null || RatioText is null || DetailText is null) return;

            if (!TryParse(FgBox.Text, out Color fg) || !TryParse(BgBox.Text, out Color bg))
            {
                RatioText.Text = "Mã màu không hợp lệ";
                DetailText.Text = "Ví dụ hợp lệ: #1F1F1F, #FFF, Navy";
                return;
            }
            fg.A = 255; bg.A = 255;    // WCAG tính cho màu đục; bỏ kênh alpha

            Preview.Background = new SolidColorBrush(bg);
            SampleSmall.Foreground = SampleLarge.Foreground = new SolidColorBrush(fg);

            double lf = ContrastMath.RelativeLuminance(fg), lb = ContrastMath.RelativeLuminance(bg);
            double cr = ContrastMath.Ratio(fg, bg);
            var ok = ContrastMath.Check(cr);
            string Mark(bool b) => b ? "ĐẠT  " : "KHÔNG";

            RatioText.Text = $"Tỷ lệ tương phản = {cr:0.00} : 1";
            DetailText.Text =
                $"L(chữ) = {lf:0.0000}\nL(nền) = {lb:0.0000}\n" +
                $"CR = ({Math.Max(lf, lb):0.0000} + 0,05) / ({Math.Min(lf, lb):0.0000} + 0,05)\n\n" +
                $"{Mark(ok.AaText)}  AA  chữ thường    ≥ 4,5\n" +
                $"{Mark(ok.AaLarge)}  AA  chữ lớn       ≥ 3\n" +
                $"{Mark(ok.AaaText)}  AAA chữ thường    ≥ 7\n" +
                $"{Mark(ok.NonText)}  Thành phần giao diện (viền ô, biểu tượng) ≥ 3";
        }
    }
}
