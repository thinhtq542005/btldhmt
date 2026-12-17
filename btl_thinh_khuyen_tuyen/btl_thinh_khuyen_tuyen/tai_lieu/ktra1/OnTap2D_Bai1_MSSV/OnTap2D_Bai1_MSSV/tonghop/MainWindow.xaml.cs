using Microsoft.Win32;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using tonghop.Model;

namespace tonghop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            View.WorldMouseMove += p => TxtCursor.Text = $"X = {p.X,7:0.#} mm   Y = {p.Y,7:0.#} mm";
            View.ViewChanged += () => TxtScale.Text = View.ScaleDenominator > 0 ? $"Tỷ lệ ~ 1 : {View.ScaleDenominator:0.#}" : "–";

            Loaded += (_, _) => DrawCurrent();
        }

        private TextBox ActiveLogBox => TabInput.SelectedIndex switch
        {
            0 => BeamTxtLog,
            1 => FootTxtLog,
            _ => PileTxtLog
        };

        private void TabInput_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.OriginalSource == TabInput && IsLoaded)
                DrawCurrent();
        }

        private void btnDraw_Click(object sender, RoutedEventArgs e) => DrawCurrent();

        private void btnZoomExtents_Click(object sender, RoutedEventArgs e) => View.ZoomExtents();

        private void btnExportPng_Click(object sender, RoutedEventArgs e)
        {
            if (View.Scene is null) return;
            string defaultName = TabInput.SelectedIndex switch
            {
                0 => "TongHop_Bai1_DamBTCT.png",
                1 => "TongHop_Bai2_MongDon.png",
                _ => "TongHop_Bai3_CocKhoanNhoi.png"
            };
            var dlg = new SaveFileDialog
            {
                Filter = "PNG Image (*.png)|*.png",
                FileName = defaultName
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
                View.Scene = TabInput.SelectedIndex switch
                {
                    0 => BuildBeamScene(),
                    1 => BuildFootingScene(),
                    _ => BuildBoredPileScene()
                };
            }
            catch (Exception ex)
            {
                ActiveLogBox.Text = "Lỗi dữ liệu:\n" + ex.Message;
            }
        }

        private IDrawingScene BuildBeamScene()
        {
            var s = new SlabBeamSection
            {
                B = Read(BeamTxtB, "b"),
                H = Read(BeamTxtH, "h"),
                Hf = Read(BeamTxtHf, "h_f"),
                SlabExt = Read(BeamTxtExt, "e"),
                Cover = Read(BeamTxtCover, "c"),
                StirrupDia = Read(BeamTxtStirrup, "Ø đai"),
                StirrupSpacing = Read(BeamTxtStirrupS, "bước đai"),
                TopCount = (int)Read(BeamTxtTopN, "số thanh trên"),
                TopDia = Read(BeamTxtTopD, "Ø trên"),
                BottomCount = (int)Read(BeamTxtBotN, "số thanh dưới chạy suốt"),
                ExtraCount = (int)Read(BeamTxtExtraN, "số thanh dưới gia cường"),
                BottomDia = Read(BeamTxtBotD, "Ø dưới")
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
            BeamTxtLog.Text = sb.ToString();

            if (s.Hf <= 0 || s.Hf >= s.H || s.B <= 0 || s.SlabExt <= 0 || s.StirrupDia <= 0)
                throw new FormatException(string.Join("\n", msg));

            return new SlabBeamScene(s, ChkSymbols.IsChecked == true);
        }

        private IDrawingScene BuildFootingScene()
        {
            var f = new Footing
            {
                A = Read(FootTxtA, "A"),
                B = Read(FootTxtB, "B"),
                H = Read(FootTxtH, "H"),
                H1 = Read(FootTxtH1, "h1"),
                Bc = Read(FootTxtBc, "bc"),
                Hc = Read(FootTxtHc, "hc"),
                NeckOffset = Read(FootTxtNeck, "NeckOffset"),
                StubHeight = Read(FootTxtStub, "hs"),
                LeanThickness = Read(FootTxtLeanT, "t"),
                LeanExt = Read(FootTxtLeanExt, "e_l"),
                Cover = Read(FootTxtCover, "c"),
                DiaX = Read(FootTxtDiaX, "ØX"),
                SpacingX = Read(FootTxtSpX, "bước X"),
                DiaY = Read(FootTxtDiaY, "ØY"),
                SpacingY = Read(FootTxtSpY, "bước Y"),
                ColBarCount = (int)Read(FootTxtColN, "số thanh chờ"),
                ColDia = Read(FootTxtColD, "Ø thép chờ"),
                ColTieDia = Read(FootTxtTieD, "Ø đai cột"),
                ColTieSpacing = Read(FootTxtTieS, "bước đai cột")
            };

            var msg = f.Validate();
            var sb = new StringBuilder();
            sb.AppendLine($"Phương X [1]: n1 = {f.CountX} thanh Ø{f.DiaX:0}");
            sb.AppendLine($"  bước s1' = {f.ActualSpacingX:0.##} mm; L1 = {f.BarLengthX:0.#} mm");
            sb.AppendLine($"Phương Y [2]: n2 = {f.CountY} thanh Ø{f.DiaY:0}");
            sb.AppendLine($"  bước s2' = {f.ActualSpacingY:0.##} mm; L2 = {f.BarLengthY:0.#} mm");
            sb.AppendLine($"Khối lượng thép đáy: {f.MassXKg:0.##} + {f.MassYKg:0.##} = {f.TotalBottomSteelKg:0.##} kg");
            sb.AppendLine($"Thể tích bê tông móng = {f.FootingVolumeM3:0.####} m³");
            sb.AppendLine($"Thể tích bê tông lót  = {f.LeanVolumeM3:0.####} m³");
            sb.AppendLine();
            sb.AppendLine(msg.Count == 0 ? "ĐẠT yêu cầu cấu tạo." : string.Join("\n", msg));
            FootTxtLog.Text = sb.ToString();

            if (f.A <= 0 || f.B <= 0 || f.H <= 0 || f.H1 <= 0 || f.Bc <= 0 || f.Hc <= 0 || f.StubHeight <= 0)
                throw new FormatException(string.Join("\n", msg));

            return new FootingScene(f, ChkSymbols.IsChecked == true);
        }

        private IDrawingScene BuildBoredPileScene()
        {
            var pile = new BoredPile
            {
                D = Read(PileTxtD, "D"),
                Cover = Read(PileTxtCover, "c"),
                MainCount = (int)Read(PileTxtMainN, "n"),
                MainDia = Read(PileTxtMainD, "Ø thép chủ"),
                SpiralDia = Read(PileTxtSpiralD, "Ø đai xoắn"),
                SpiralPitch = Read(PileTxtSpiralS, "bước đai xoắn"),
                RingDia = Read(PileTxtRingD, "Ø đai gia cường"),
                RingSpacing = Read(PileTxtRingS, "bước đai gia cường"),
                TubeCount = (int)Read(PileTxtTubeN, "số ống siêu âm"),
                TubeDia = Read(PileTxtTubeD, "Do"),
                TubeWall = Read(PileTxtTubeW, "thành ống")
            };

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
            PileTxtLog.Text = sb.ToString();

            if (pile.D <= 0 || pile.MainCount < 2 || pile.MainDia <= 0 || pile.SpiralDia <= 0 || pile.RingDia <= 0)
                throw new FormatException(string.Join("\n", msg));

            return new BoredPileScene(pile, ChkSymbols.IsChecked == true);
        }

        private static string Fmt(double v) => double.IsInfinity(v) ? "– (1 thanh)" : v.ToString("0.#", CultureInfo.InvariantCulture);

        private static double Read(TextBox box, string name)
        {
            if (double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
                return v;
            throw new FormatException($"Giá trị \"{name}\" không hợp lệ: \"{box.Text}\".");
        }
    }
}
