// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 3: Mặt cắt ngang cọc khoan nhồi tiết diện tròn
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace OnTap2D_Bai3_CocKhoanNhoi
{
    /// <summary>
    /// Nhập dữ liệu → tạo mô hình BoredPile → tạo bản vẽ BoredPileScene → DrawingView hiển thị.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            View.WorldMouseMove += p => TxtCursor.Text = $"x = {p.X,9:0} mm   y = {p.Y,9:0} mm";
            View.ViewChanged += () =>
                TxtScale.Text = $"s = {View.Scale:0.0000} DIP/mm   tỷ lệ ≈ 1 : {View.ScaleDenominator:0}";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => DrawCurrent();

        private void BtnDraw_Click(object sender, RoutedEventArgs e) => DrawCurrent();

        private void BtnZoomExtents_Click(object sender, RoutedEventArgs e) => View.ZoomExtents();

        private void DrawCurrent()
        {
            try
            {
                View.Scene = BuildScene();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu chưa hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private IDrawingScene BuildScene()
        {
            var s = new BoredPile
            {
                D = Read(TxtD, "D"), Cover = Read(TxtCover, "c"),
                MainCount = (int)Read(TxtN, "số thanh thép chủ"), MainDia = Read(TxtMainD, "Ø thép chủ"),
                SpiralDia = Read(TxtSpiralD, "Ø đai xoắn"), SpiralPitch = Read(TxtSpiralS, "bước đai xoắn"),
                RingDia = Read(TxtRingD, "Ø đai gia cường"), RingSpacing = Read(TxtRingS, "bước đai gia cường"),
                TubeCount = (int)Read(TxtTubeN, "số ống siêu âm"), TubeDia = Read(TxtTubeD, "đường kính ống")
            };
            if (s.D <= 0 || s.MainCount < 3 || s.MainDia <= 0 || s.SpiralDia <= 0 || s.RingDia <= 0 || s.CageRadius <= 0
                || (s.TubeCount > 0 && s.TubeRadius - s.TubeDia / 2 <= 0))
                throw new FormatException(string.Join("\n", s.Validate()));

            var bars = s.BarCenters();
            var sb = new StringBuilder();
            sb.AppendLine($"R_t = D/2 − c − Øđ − Ø/2 = {s.CageRadius:0.#} mm");
            sb.AppendLine($"Δθ = 360°/n = {360.0 / s.MainCount:0.##}°");
            sb.AppendLine("Tâm thép chủ (x; y), mm:");
            for (int i = 0; i < bars.Count && i < 5; i++)
                sb.AppendLine($"  {i}: θ = {s.BarAngle(i),6:0.#}°  ({bars[i].X,7:0.0}; {bars[i].Y,7:0.0})");
            if (bars.Count > 5) sb.AppendLine("  …");
            sb.AppendLine($"s₀ = 2·R_t·sin(180°/n) − Ø = {s.ClearSpacing:0.#} mm");
            sb.AppendLine($"A_s = {s.SteelArea / 100:0.0} cm²;  μ = {s.ReinforcementRatio:0.00} %");
            sb.AppendLine($"Thép chủ: {s.MainSteelMassPerMeter:0.0} kg/m dài cọc");
            var msg = s.Validate();
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "ĐẠT yêu cầu cấu tạo." : string.Join("\n", msg));
            TxtLog.Text = sb.ToString();
            return new BoredPileScene(s, ChkSymbols.IsChecked == true);
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "Ảnh PNG (*.png)|*.png", FileName = "OnTap2D_Bai3_CocKhoanNhoi.png" };
            if (dlg.ShowDialog(this) != true) return;
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(View.Snapshot()));
            using var fs = File.Create(dlg.FileName);
            enc.Save(fs);
        }

        private static double Read(TextBox box, string name)
        {
            if (double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
                return v;
            throw new FormatException($"Giá trị \"{name}\" không hợp lệ: \"{box.Text}\".");
        }
    }
}
