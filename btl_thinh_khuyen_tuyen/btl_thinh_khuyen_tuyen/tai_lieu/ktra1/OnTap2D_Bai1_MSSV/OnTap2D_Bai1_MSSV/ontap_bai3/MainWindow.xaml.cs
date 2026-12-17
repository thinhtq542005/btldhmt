// Họ tên: [Điền họ tên] | MSSV: [Điền MSSV] | Lớp: [Điền lớp]
// ============================================================================
//  [BÀI HỌC – ĐIỀU PHỐI UI → MODEL (BOREDPILE) → SCENE (BOREDPILESCENE) → VIEW]
//  Luồng dữ liệu giống hệt Bài 1 và Bài 2 — đây là sức mạnh của thiết kế OOP chuẩn:
//    • MainWindow chỉ làm 3 việc: đọc ô nhập, in log kiểm tra, và gán View.Scene.
//    • Mọi công thức lượng giác / khoảng hở / hàm lượng nằm gọn trong Model/BoredPile.cs.
//    • Mọi lệnh vẽ đường tròn / cung tròn / dim / leader nằm gọn trong BoredPileScene.cs.
//    • DrawingView dùng chung cho cả 3 bài mà không cần sửa dù chỉ 1 chữ!
// ============================================================================

using Microsoft.Win32;                 // SaveFileDialog (hộp thoại lưu file của Windows)
using ontap_bai3.Model;                // Lớp mô hình BoredPile
using System;                          // Math, Exception, FormatException
using System.Globalization;            // CultureInfo.InvariantCulture (đọc dấu thập phân ".")
using System.IO;                       // File, FileStream (ghi file PNG xuống ổ cứng)
using System.Text;                     // StringBuilder (ghép chuỗi log hiệu quả)
using System.Windows;                  // Window, RoutedEventArgs
using System.Windows.Controls;         // TextBox
using System.Windows.Media.Imaging;    // PngBitmapEncoder, BitmapFrame

namespace ontap_bai3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Nối sự kiện từ DrawingView lên 2 dòng trạng thái (Observer Pattern qua Lambda)
            View.WorldMouseMove += p => TxtCursor.Text = $"X = {p.X,7:0.#} mm   Y = {p.Y,7:0.#} mm";
            View.ViewChanged += () => TxtScale.Text = View.ScaleDenominator > 0 ? $"Tỷ lệ ~ 1 : {View.ScaleDenominator:0.#}" : "–";

            // Tự vẽ ngay khi cửa sổ mở lên xong
            Loaded += (_, _) => DrawCurrent();
        }

        private void btnDraw_Click(object sender, RoutedEventArgs e) => DrawCurrent();

        private void btnZoomExtents_Click(object sender, RoutedEventArgs e) => View.ZoomExtents();

        private void btnExportPng_Click(object sender, RoutedEventArgs e)
        {
            if (View.Scene is null) return;
            var dlg = new SaveFileDialog
            {
                Filter = "PNG Image (*.png)|*.png",
                FileName = "OnTap2D_Bai3.png"
            };
            if (dlg.ShowDialog() != true) return;

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(View.Snapshot(192)));
            using FileStream fs = File.Create(dlg.FileName);
            encoder.Save(fs);
        }

        private void DrawCurrent()
        {
            try
            {
                View.Scene = BuildScene();
            }
            catch (Exception ex)
            {
                TxtLog.Text = "Lỗi dữ liệu:\n" + ex.Message;
            }
        }

        private IDrawingScene BuildScene()
        {
            // Bước 1 & 2: Đọc thông số từ TextBox → tạo đối tượng Model BoredPile
            var pile = new BoredPile
            {
                D = Read(TxtD, "D"),
                Cover = Read(TxtCover, "c"),
                MainCount = (int)Read(TxtMainN, "n"),
                MainDia = Read(TxtMainD, "Ø thép chủ"),
                SpiralDia = Read(TxtSpiralD, "Ø đai xoắn"),
                SpiralPitch = Read(TxtSpiralS, "bước đai xoắn"),
                RingDia = Read(TxtRingD, "Ø đai gia cường"),
                RingSpacing = Read(TxtRingS, "bước đai gia cường"),
                TubeCount = (int)Read(TxtTubeN, "số ống siêu âm"),
                TubeDia = Read(TxtTubeD, "Do"),
                TubeWall = Read(TxtTubeW, "thành ống")
            };

            // Bước 3: Hỏi Model tính các bán kính, góc Δθ, tọa độ 5 thanh đầu, s₀, μ, khối lượng và kiểm tra
            var msg = pile.Validate();
            var sb = new StringBuilder();
            sb.AppendLine($"Rđ = {pile.SpiralRadius:0.#} mm; Rt = {pile.CageRadius:0.#} mm");
            sb.AppendLine($"Rg = {pile.RingRadius:0.#} mm; Ro = {pile.TubeRadius:0.#} mm");
            double dTheta = pile.MainCount > 0 ? 360.0 / pile.MainCount : 0;
            sb.AppendLine($"Δθ = {dTheta:0.##}°");

            var bars = pile.BarCenters();
            int showCount = Math.Min(5, bars.Count);
            sb.AppendLine($"Tọa độ {showCount} thanh đầu (mm):");
            for (int i = 0; i < showCount; i++)
                sb.AppendLine($"  P{i} (θ={pile.BarAngle(i):0.#}°): ({bars[i].X:0.##}; {bars[i].Y:0.##})");

            sb.AppendLine($"s₀ = {pile.ClearSpacing:0.##} mm (yêu cầu ≥ {pile.MinClearSpacing:0} mm)");
            sb.AppendLine($"μ  = {pile.SteelRatioPercent:0.##} %");
            sb.AppendLine($"Khối lượng thép chủ = {pile.MainSteelMassPerMeter:0.##} kg/m");
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "ĐẠT yêu cầu khoảng hở s₀ ≥ 100 mm." : string.Join("\n", msg));
            TxtLog.Text = sb.ToString();

            if (pile.D <= 0 || pile.MainCount < 2 || pile.MainDia <= 0 || pile.SpiralDia <= 0 || pile.RingDia <= 0)
                throw new FormatException(string.Join("\n", msg));

            // Bước 4: Đóng gói Model vào Scene để DrawingView hiển thị
            return new BoredPileScene(pile, ChkSymbols.IsChecked == true);
        }

        private static double Read(TextBox box, string name)
        {
            if (double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
                return v;
            throw new FormatException($"Giá trị \"{name}\" không hợp lệ: \"{box.Text}\".");
        }
    }
}
