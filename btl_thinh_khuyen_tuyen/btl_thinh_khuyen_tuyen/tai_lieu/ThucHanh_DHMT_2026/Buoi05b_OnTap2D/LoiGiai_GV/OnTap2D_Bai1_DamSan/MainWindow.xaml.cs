// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 1: Mặt cắt dầm chữ nhật liền sàn, có nét cắt lìa (break line)
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace OnTap2D_Bai1_DamSan
{
    /// <summary>
    /// Nhập dữ liệu → tạo mô hình SlabBeamSection → tạo bản vẽ SlabBeamScene → DrawingView hiển thị.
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
            var s = new SlabBeamSection
            {
                B = Read(TxtB, "b"), H = Read(TxtH, "h"), Hf = Read(TxtHf, "h_f"), SlabExt = Read(TxtExt, "e"),
                Cover = Read(TxtCover, "c"),
                StirrupDia = Read(TxtStirrup, "Ø đai"), StirrupSpacing = Read(TxtStirrupS, "bước đai"),
                TopCount = (int)Read(TxtTopN, "số thanh trên"), TopDia = Read(TxtTopD, "Ø trên"),
                BottomCount = (int)Read(TxtBotN, "số thanh dưới chạy suốt"),
                ExtraCount = (int)Read(TxtExtraN, "số thanh dưới gia cường"),
                BottomDia = Read(TxtBotD, "Ø dưới")
            };
            if (s.Hf <= 0 || s.Hf >= s.H || s.B <= 0 || s.SlabExt <= 0 || s.StirrupDia <= 0)
                throw new FormatException(string.Join("\n", s.Validate()));

            var sb = new StringBuilder();
            sb.AppendLine($"a dưới = c + Øđ + Ø/2 = {s.EdgeToCenter(s.BottomDia):0.#} mm");
            sb.AppendLine($"a trên = {s.EdgeToCenter(s.TopDia):0.#} mm");
            sb.AppendLine($"s₀ dưới = {Fmt(s.ClearSpacing(false))} mm");
            sb.AppendLine($"s₀ trên = {Fmt(s.ClearSpacing(true))} mm");
            sb.AppendLine("Tâm thép dưới (x, mm):");
            sb.AppendLine("  " + string.Join("; ", s.BarCenters(false).Select(c => c.X.ToString("0.#", CultureInfo.InvariantCulture))));
            sb.AppendLine($"Diện tích bê tông phần vẽ = {s.ConcreteArea / 100:0.#} cm²");
            var msg = s.Validate();
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "ĐẠT yêu cầu cấu tạo." : string.Join("\n", msg));
            TxtLog.Text = sb.ToString();
            return new SlabBeamScene(s, ChkSymbols.IsChecked == true);
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "Ảnh PNG (*.png)|*.png", FileName = "OnTap2D_Bai1_DamSan.png" };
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

        private static string Fmt(double v) => double.IsInfinity(v) ? "– (1 thanh)" : v.ToString("0.#", CultureInfo.InvariantCulture);
    }
}
