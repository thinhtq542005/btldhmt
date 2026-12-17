// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 05 (Buổi 5) – Thực hành 1 – Vẽ chi tiết bản vẽ xây dựng 2D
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

namespace ltinh
{
    /// <summary>
    /// Thực hành 1 (Buổi 5): nhập dữ liệu → tạo mô hình (GridSystem, BeamSection, ISection)
    /// → tạo bản vẽ (IDrawingScene) → DrawingView hiển thị, zoom/pan giữ nguyên nét và cỡ chữ.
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

        private void TabInput_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || e.Source != TabInput) return;   // bỏ qua sự kiện nổi bọt từ control con
            DrawCurrent();
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e) => DrawCurrent();

        private void BtnZoomExtents_Click(object sender, RoutedEventArgs e) => View.ZoomExtents();

        /// <summary>Đọc dữ liệu của tab đang chọn, tạo bản vẽ tương ứng.</summary>
        private void DrawCurrent()
        {
            try
            {
                View.Scene = TabInput.SelectedIndex switch
                {
                    0 => BuildGrid(),
                    1 => BuildBeam()
                };
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu chưa hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private IDrawingScene BuildGrid()
        {
            var g = new GridSystem(GridSystem.ParseSpacings(TxtGridX.Text), GridSystem.ParseSpacings(TxtGridY.Text));
            return new GridScene(g, ChkColumns.IsChecked == true, Read(TxtColumn, "Kích thước cột"));
        }

        private IDrawingScene BuildBeam()
        {
            var s = new BeamSection
            {
                B = Read(TxtB, "b"),
                H = Read(TxtH, "h"),
                Hf = Read(TxtHf, "h_f"),
                SlabExt = Read(TxtExt, "e"),
                Cover = Read(TxtCover, "c"),
                StirrupDia = Read(TxtStirrup, "Ø đai"),
                StirrupSpacing = Read(TxtStirrupS, "bước đai"),
                TopCount = (int)Read(TxtTopN, "số thanh trên"),
                TopDia = Read(TxtTopD, "Ø trên"),
                BottomCount = (int)Read(TxtBotN, "số thanh dưới chạy suốt"),
                ExtraCount = (int)Read(TxtExtraN, "số thanh dưới gia cường"),
                BottomDia = Read(TxtBotD, "Ø dưới")
            };

            var msg = s.Validate();
            var sb = new StringBuilder();
            sb.AppendLine($"a dưới = c + Øđ + Ø/2 = {s.EdgeToCenter(s.BottomDia):0.#} mm");
            sb.AppendLine($"a trên = {s.EdgeToCenter(s.TopDia):0.#} mm");
            sb.AppendLine($"s₀ dưới = {Fmt(s.ClearSpacing(false))} mm");
            sb.AppendLine($"s₀ trên = {Fmt(s.ClearSpacing(true))} mm");
            sb.AppendLine("Tâm thép dưới (x, mm):");
            sb.AppendLine("  " + string.Join("; ", s.BarCenters(false).Select(c => c.X.ToString("0.#", CultureInfo.InvariantCulture))));
            sb.AppendLine($"Diện tích bê tông phần vẽ = {s.ConcreteArea / 100:0.#} cm²");
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "ĐẠT yêu cầu cấu tạo." : string.Join("\n", msg));
            TxtBeamLog.Text = sb.ToString();

            if (s.Hf <= 0 || s.Hf >= s.H || s.B <= 0 || s.SlabExt <= 0 || s.StirrupDia <= 0)
                throw new FormatException(string.Join("\n", msg));

            return new BeamScene(s, ChkSymbols.IsChecked == true);
        }

        

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "Ảnh PNG (*.png)|*.png", FileName = "TH1_BanVe.png" };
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
