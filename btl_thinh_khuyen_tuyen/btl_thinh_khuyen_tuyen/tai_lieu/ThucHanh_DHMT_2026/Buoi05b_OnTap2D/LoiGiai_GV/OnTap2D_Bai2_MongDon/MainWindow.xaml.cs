// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Ôn tập vẽ 2D – Bài 2: Móng đơn – mặt cắt và mặt bằng bố trí cốt thép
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

namespace OnTap2D_Bai2_MongDon
{
    /// <summary>
    /// Nhập dữ liệu → tạo mô hình Footing → tạo bản vẽ FootingScene (mặt cắt + mặt bằng) → DrawingView hiển thị.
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
            var f = new Footing
            {
                A = Read(TxtA, "A"), B = Read(TxtB, "B"), H = Read(TxtH, "H"), H1 = Read(TxtH1, "h₁"),
                Bc = Read(TxtBc, "b_c"), Hc = Read(TxtHc, "h_c"), Cover = Read(TxtCover, "c"),
                DiaX = Read(TxtDiaX, "Ø phương x"), SpacingX = Read(TxtSX, "bước phương x"),
                DiaY = Read(TxtDiaY, "Ø phương y"), SpacingY = Read(TxtSY, "bước phương y"),
                ColDia = Read(TxtColDia, "Ø thép chờ")
            };
            var msg = f.Validate();
            if (msg.Exists(m => !m.StartsWith("Lưu ý")) && (f.XBarOffsets().Count == 0 || f.H1 <= 0 || f.H1 > f.H || f.TopFlatX > f.A || f.TopFlatY > f.B))
                throw new FormatException(string.Join("\n", msg));

            var xs = f.YBarOffsets();
            var ys = f.XBarOffsets();
            var sb = new StringBuilder();
            sb.AppendLine($"[1] thép phương x: {ys.Count} thanh Ø{f.DiaX:0}");
            sb.AppendLine($"    bước thực tế {Pitch(ys):0.#} mm, dài {f.BarLengthX:0} mm");
            sb.AppendLine($"[2] thép phương y: {xs.Count} thanh Ø{f.DiaY:0}");
            sb.AppendLine($"    bước thực tế {Pitch(xs):0.#} mm, dài {f.BarLengthY:0} mm");
            sb.AppendLine($"Khối lượng thép đáy = {f.MeshMass:0.0} kg");
            sb.AppendLine($"Bê tông móng  V = {f.ConcreteVolume:0.000} m³");
            sb.AppendLine($"Bê tông lót   V = {f.LeanVolume:0.000} m³");
            if (f.IsSloped) sb.AppendLine($"Góc vát theo x = {f.SlopeAngleX:0.0}°");
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "ĐẠT kiểm tra dữ liệu." : string.Join("\n", msg));
            TxtLog.Text = sb.ToString();
            return new FootingScene(f, ChkSymbols.IsChecked == true);
        }

        private static double Pitch(System.Collections.Generic.List<double> offsets)
            => offsets.Count < 2 ? 0 : offsets[1] - offsets[0];

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "Ảnh PNG (*.png)|*.png", FileName = "OnTap2D_Bai2_MongDon.png" };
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
