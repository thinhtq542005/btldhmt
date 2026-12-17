using System;
using System.Collections.Generic;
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

namespace KT2_DamBTCT_0313068
{
    /// <summary>
    /// Bài 2:
    ///   • Mọi ô nhập cập nhật bản vẽ NGAY (TextChanged); giá trị sai thì giữ bản vẽ cũ + báo lỗi.
    ///   • Hit testing thanh thép trong TỌA ĐỘ THỰC: khoảng cách tới tâm ≤ Ø/2 → đúng ở mọi mức zoom/pan.
    ///   • Thanh được chọn tô sáng và hiển thị lớp, số thứ tự, đường kính, tọa độ tâm (mm).
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _ready;
        private BeamScene? _scene;

        public MainWindow()
        {
            InitializeComponent();
            View.WorldMouseMove += p => TxtCursor.Text = $"x = {p.X,9:0.0} mm   y = {p.Y,9:0.0} mm";
            View.ViewChanged += () =>
                TxtScale.Text = $"s = {View.Scale:0.0000} DIP/mm   tỷ lệ ≈ 1 : {View.ScaleDenominator:0}";
            View.LeftClick += OnLeftClick;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _ready = true;
            RebuildBeam(fit: true);

            // Chế độ xuất ảnh: KT2_DamBTCT_0313068.exe --shot <png>
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "--shot");
            if (i >= 0 && i + 1 < args.Length)
            {
                if (_scene is not null)
                {
                    _scene.Selected = (false, 1);          // thanh thứ 2 của lớp dưới
                    View.Refresh();
                    UpdateSelectionInfo();
                }
                string path = args[i + 1];
                Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
                {
                    SaveWindowPng(path);
                    Close();
                }));
            }
        }

        // ------------------------------------------------------------------
        //  Cập nhật bản vẽ
        // ------------------------------------------------------------------
        private void Input_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_ready) RebuildBeam(fit: false);
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e) => RebuildBeam(fit: true);

        private void RebuildBeam(bool fit)
        {
            BeamSection s;
            try
            {
                s = ReadSection();
            }
            catch (FormatException ex)
            {
                // Giá trị sai: giữ nguyên bản vẽ cũ, báo lỗi ngay cạnh ô nhập
                TxtError.Text = "⚠ " + ex.Message;
                return;
            }

            TxtError.Text = string.Empty;

            if (_scene is null)
            {
                _scene = new BeamScene(s);
                View.Scene = _scene;                       // ZoomExtents lần đầu
            }
            else
            {
                _scene.S = s;
                if (_scene.Selected is (bool t, int idx) && idx >= s.BarCount(t))
                    _scene.Selected = null;
                View.Refresh();
                if (fit) View.ZoomExtents();
            }

            UpdateLog(s);
            UpdateSelectionInfo();
        }

        private BeamSection ReadSection()
        {
            return new BeamSection
            {
                B = ReadPositive(TxtB, "bề rộng b"),
                H = ReadPositive(TxtH, "chiều cao h"),
                Cover = ReadNonNegative(TxtCover, "lớp bảo vệ c"),
                StirrupDia = ReadPositive(TxtStirrup, "Ø cốt đai"),
                StirrupSpacing = ReadPositive(TxtStirrupS, "bước đai"),
                TopCount = ReadCount(TxtTopN, "số thanh lớp trên"),
                TopDia = ReadPositive(TxtTopD, "Ø thép trên"),
                BottomCount = ReadCount(TxtBotN, "số thanh lớp dưới"),
                BottomDia = ReadPositive(TxtBotD, "Ø thép dưới")
            };
        }

        private void UpdateLog(BeamSection s)
        {
            var sb = new StringBuilder();
            double aB = s.EdgeToCenter(s.BottomDia);
            double aT = s.EdgeToCenter(s.TopDia);

            sb.AppendLine($"a dưới = c + Øđ + Ø/2 = {N(s.Cover)} + {N(s.StirrupDia)} + {N(s.BottomDia / 2)} = {N(aB)} mm");
            sb.AppendLine($"a trên = c + Øđ + Ø/2 = {N(s.Cover)} + {N(s.StirrupDia)} + {N(s.TopDia / 2)} = {N(aT)} mm");
            sb.AppendLine("Tâm thép dưới (x; y), mm:");
            sb.AppendLine("  " + string.Join(";  ", s.BarCenters(false).Select(c => $"({N(c.X)}; {N(c.Y)})")));
            sb.AppendLine("Tâm thép trên (x; y), mm:");
            sb.AppendLine("  " + string.Join(";  ", s.BarCenters(true).Select(c => $"({N(c.X)}; {N(c.Y)})")));
            sb.AppendLine();
            sb.AppendLine("s₀ = (b−2a)/(n−1) − Ø");
            sb.AppendLine($"  • dưới: {N(s.ClearSpacing(false))} mm ≥ {N(s.MinClear(false))} mm → {(s.ClearSpacingOk(false) ? "ĐẠT" : "KHÔNG ĐẠT")}");
            sb.AppendLine($"  • trên: {N(s.ClearSpacing(true))} mm ≥ {N(s.MinClear(true))} mm → {(s.ClearSpacingOk(true) ? "ĐẠT" : "KHÔNG ĐẠT")}");

            var msg = s.Validate();
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "Kết luận: ĐẠT yêu cầu cấu tạo." : string.Join("\n", msg));
            TxtBeamLog.Text = sb.ToString();
        }

        // ------------------------------------------------------------------
        //  Hit testing thanh thép (trong tọa độ thực, mm)
        // ------------------------------------------------------------------
        private void OnLeftClick(Point screen)
        {
            if (_scene is null) return;
            Point world = View.ToWorld(screen);              // màn hình → thực bằng ma trận nghịch đảo
            var hit = HitTestBar(world);
            _scene.Selected = hit;
            View.Refresh();
            UpdateSelectionInfo();
        }

        private (bool Top, int Index)? HitTestBar(Point world)
        {
            if (_scene is null) return null;
            (bool Top, int Index)? best = null;
            double bestDist = double.MaxValue;
            foreach (bool top in new[] { false, true })
            {
                var centers = _scene.S.BarCenters(top);
                double r = _scene.S.BarDia(top) / 2;         // bán kính thép trong tọa độ thực
                for (int i = 0; i < centers.Count; i++)
                {
                    double d = (centers[i] - new P2(world.X, world.Y)).Length;
                    if (d <= r && d < bestDist) { bestDist = d; best = (top, i); }
                }
            }
            return best;
        }

        private void UpdateSelectionInfo()
        {
            if (_scene?.Selected is not (bool isTop, int idx))
            {
                TxtSel.Text = "Chưa chọn thanh nào – nhấp trái vào một thanh thép.";
                return;
            }
            var centers = _scene.S.BarCenters(isTop);
            if (idx >= centers.Count)
            {
                _scene.Selected = null;
                TxtSel.Text = "Chưa chọn thanh nào – nhấp trái vào một thanh thép.";
                return;
            }
            P2 c = centers[idx];
            TxtSel.Text =
                $"Lớp {(isTop ? "TRÊN" : "DƯỚI")} – thanh {idx + 1}/{_scene.S.BarCount(isTop)}\n" +
                $"Đường kính Ø = {N(_scene.S.BarDia(isTop))} mm\n" +
                $"Tâm: x = {N(c.X)} mm;  y = {N(c.Y)} mm";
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
                FileName = "KT2_DamBTCT_0313068.png"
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

        private static double ReadNonNegative(TextBox box, string name)
        {
            if (double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float,
                                CultureInfo.InvariantCulture, out double v) && v >= 0)
                return v;
            throw new FormatException($"\"{name}\" = \"{box.Text}\" không hợp lệ (phải là số ≥ 0, mm).");
        }

        private static int ReadCount(TextBox box, string name)
        {
            if (int.TryParse(box.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) && v >= 2 && v <= 8)
                return v;
            throw new FormatException($"\"{name}\" = \"{box.Text}\" không hợp lệ (phải là số nguyên từ 2 đến 8).");
        }

        private static string N(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);
    }
}
