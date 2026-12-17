// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : Views/PaletteWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab06_MiniProject3D_UI.Views
{
    /// <summary>Một ô màu hiển thị trong Palette lab.</summary>
    public record Swatch(string Name, string Hex, Brush Fill, Brush Fore, string Info);

    /// <summary>
    /// Dựng bảng màu từ một màu chính:
    ///   1. Color harmony trên bánh xe màu (xoay H);
    ///   2. Tonal scale (thang đậm nhạt) 50 – 900 (đổi L) – dùng cho nền chọn, viền, nút, tiêu đề;
    ///   3. Màu trung tính (neutral) ngả nhẹ theo H của màu chính;
    ///   4. Màu ngữ nghĩa (semantic) cố định: thành công, cảnh báo, lỗi, thông tin.
    /// </summary>
    public partial class PaletteWindow : Window
    {
        // Bậc của tonal scale và độ sáng L (HSL) tương ứng
        private static readonly (int Step, double L)[] Tones =
            { (50, 0.95), (100, 0.90), (200, 0.80), (300, 0.68), (400, 0.56), (500, 0.45), (600, 0.415), (700, 0.35), (800, 0.27), (900, 0.20) };

        private static readonly (string Name, string Hex)[] Semantic =
            { ("Thành công", "#2E7D32"), ("Cảnh báo", "#8A5300"), ("Lỗi", "#C62828"), ("Thông tin", "#1565C0") };

        public PaletteWindow()
        {
            InitializeComponent();
            Build();
        }

        private void Input_Changed(object sender, RoutedEventArgs e) => Build();

        private void Huce_Click(object sender, RoutedEventArgs e) => PrimaryBox.Text = "#003366";

        private void Build()
        {
            // Sự kiện có thể chạy trong InitializeComponent, khi các phần tử phía sau chưa tạo
            if (SchemeBox is null || HarmonyList is null || SemanticList is null) return;
            Color primary;
            try { primary = (Color)ColorConverter.ConvertFromString(PrimaryBox.Text.Trim()); }
            catch (Exception) { HslText.Text = "Mã màu không hợp lệ"; return; }
            primary.A = 255;

            var (h, s, l) = ColorMath.ToHsl(primary);
            HslText.Text = $"H = {h:0.0}°\nS = {s * 100:0} %\nL = {l * 100:0} %\nCR với trắng = {ContrastMath.Ratio(primary, Colors.White):0.00}";

            // 1. Color harmony
            double[] offsets = SchemeBox.SelectedIndex switch
            {
                0 => new[] { -30.0, 30.0 },
                1 => new[] { 180.0 },
                2 => new[] { 150.0, 210.0 },
                _ => new[] { 120.0, 240.0 }
            };
            var harmony = new List<Swatch> { Make("Màu chính", primary, $"H {h:0}°") };
            foreach (double dh in offsets)
            {
                Color c = ColorMath.FromHsl(h + dh, s, l);
                harmony.Add(Make(dh > 0 ? $"+{dh:0}°" : $"{dh:0}°", c, $"H {((h + dh) % 360 + 360) % 360:0}°"));
            }
            HarmonyList.ItemsSource = harmony;

            // 2. Tonal scale
            var tonal = new List<Swatch>();
            foreach (var (step, lt) in Tones)
                tonal.Add(Make(step.ToString(), ColorMath.FromHsl(h, s, lt), ""));
            TonalList.ItemsSource = tonal;

            // 3. Màu trung tính ngả theo màu chính
            var neutral = new List<Swatch>();
            foreach (var (name, lt) in new[] { ("background", 0.96), ("border", 0.84), ("border-input", 0.56), ("text-muted", 0.40), ("text", 0.12) })
                neutral.Add(Make(name, ColorMath.FromHsl(h, 0.08, lt), ""));
            NeutralList.ItemsSource = neutral;

            // 4. Màu ngữ nghĩa
            var semantic = new List<Swatch>();
            foreach (var (name, hex) in Semantic)
                semantic.Add(Make(name, (Color)ColorConverter.ConvertFromString(hex), ""));
            SemanticList.ItemsSource = semantic;
        }

        /// <summary>Tạo ô màu; chọn chữ đen/trắng theo tỷ lệ tương phản lớn hơn.</summary>
        private static Swatch Make(string name, Color c, string extra)
        {
            double onWhite = ContrastMath.Ratio(c, Colors.White);
            double onBlack = ContrastMath.Ratio(c, Colors.Black);
            Brush fore = onWhite >= onBlack ? Brushes.White : Brushes.Black;
            string info = $"CR trắng {onWhite:0.0}" + (onWhite >= 4.5 ? " · chữ trắng" : "") + (extra.Length > 0 ? $"\n{extra}" : "");
            return new Swatch(name, ColorMath.Hex(c), new SolidColorBrush(c), fore, info);
        }
    }
}
