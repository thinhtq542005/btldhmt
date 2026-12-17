using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace KT3_ThepI_0313068
{
    /// <summary>
    /// Bài 3: nhập h, bf, tw, tf (mm) → ISection (12 đỉnh) → ISectionScene.
    /// Dữ liệu sai: báo lỗi, giữ bản vẽ cũ, chương trình không dừng.
    /// </summary>
    public partial class MainWindow : Window
    {
        private ISection? _section;

        public MainWindow()
        {
            InitializeComponent();
            View.WorldMouseMove += p => TxtCursor.Text = $"x = {p.X,9:0.0} mm   y = {p.Y,9:0.0} mm";
            View.ViewChanged += () =>
                TxtScale.Text = $"s = {View.Scale:0.0000} DIP/mm   tỷ lệ ≈ 1 : {View.ScaleDenominator:0}";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DrawISection();

            // Chế độ xuất ảnh: KT3_ThepI_0313068.exe --shot <png>
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "--shot");
            if (i >= 0 && i + 1 < args.Length)
            {
                string path = args[i + 1];
                Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
                {
                    SaveWindowPng(path);
                    Close();
                }));
            }
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e) => DrawISection();

        private void DrawISection()
        {
            try
            {
                var s = new ISection
                {
                    H = ReadPositive(TxtIH, "h"),
                    Bf = ReadPositive(TxtIBf, "bf"),
                    Tw = ReadPositive(TxtITw, "tw"),
                    Tf = ReadPositive(TxtITf, "tf")
                };

                string err = s.Validate();
                if (err.Length > 0) throw new FormatException(err);

                _section = s;
                View.Scene = new ISectionScene(s);
                TxtError.Text = string.Empty;
                UpdateLog(s);
            }
            catch (FormatException ex)
            {
                // Giữ bản vẽ cũ, chỉ báo lỗi
                TxtError.Text = "⚠ " + ex.Message;
            }
        }

        private void UpdateLog(ISection s)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Tiết diện: I {N(s.H)}×{N(s.Bf)}×{N(s.Tw)}×{N(s.Tf)}");
            sb.AppendLine($"Đường bao: {s.Outline().Length} đỉnh, ngược chiều kim đồng hồ");
            sb.AppendLine();
            sb.AppendLine("A = 2·bf·tf + (h − 2tf)·tw");
            sb.AppendLine($"   = 2·{N(s.Bf)}·{N(s.Tf)} + ({N(s.H)} − 2·{N(s.Tf)})·{N(s.Tw)}");
            sb.AppendLine($"   = {s.Area:0} mm²");
            sb.AppendLine();
            sb.AppendLine("Ix = [bf·h³ − (bf − tw)(h − 2tf)³]/12");
            sb.AppendLine($"   = [{N(s.Bf)}·{N(s.H)}³ − {N(s.Bf - s.Tw)}·{N(s.H - 2 * s.Tf)}³]/12");
            sb.AppendLine($"   = {s.Ix:0} mm⁴ = {s.Ix / 1e4:0.0} cm⁴");
            sb.AppendLine();
            sb.AppendLine($"Wx = 2Ix/h = {s.Wx:0} mm³");
            sb.AppendLine($"   = {s.Wx / 1e3:0.0} cm³");
            sb.AppendLine($"Iy = {s.Iy / 1e4:0.0} cm⁴");
            sb.AppendLine();
            sb.AppendLine($"Khối lượng = A·7850 kg/m³ = {s.MassPerMeter:0.00} kg/m");
            TxtILog.Text = sb.ToString();
        }

        // ------------------------------------------------------------------
        //  Zoom / xuất ảnh
        // ------------------------------------------------------------------
        private void BtnZoomExtents_Click(object sender, RoutedEventArgs e) => View.ZoomExtents();

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Ảnh PNG (*.png)|*.png",
                FileName = "KT3_ThepI_0313068.png"
            };
            if (dlg.ShowDialog(this) != true) return;
            SaveWindowPng(dlg.FileName);
        }

        private void SaveWindowPng(string path)
        {
            UpdateLayout();
            const double dpi = 144;
            int w = Math.Max(1, (int)Math.Ceiling(ActualWidth * dpi / 96));
            int h = Math.Max(1, (int)Math.Ceiling(ActualHeight * dpi / 96));
            var bmp = new RenderTargetBitmap(w, h, dpi, dpi, PixelFormats.Pbgra32);
            bmp.Render(this);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using var fs = File.Create(path);
            enc.Save(fs);
        }

        // ------------------------------------------------------------------
        //  Đọc số
        // ------------------------------------------------------------------
        private static double ReadPositive(TextBox box, string name)
        {
            if (double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float,
                                CultureInfo.InvariantCulture, out double v) && v > 0)
                return v;
            throw new FormatException($"\"{name}\" = \"{box.Text}\" không hợp lệ (phải là số dương, mm).");
        }

        private static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    }
}
