// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 07b (Buổi 7) – Luyện tập 2D: biểu đồ nội lực dầm đơn giản
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================
//  BƯỚC 8 – Nhập liệu, kiểm tra dữ liệu, nối sự kiện con trỏ, xuất ảnh.
// ============================================================================

using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Lab07b_NoiLucDam
{
    public partial class MainWindow : Window
    {
        private BeamScene? _scene;
        private BeamModel? _beam;

        public MainWindow()
        {
            InitializeComponent();
            // Bước 7: tọa độ thực dưới con trỏ (DrawingView đã đổi màn hình → thế giới bằng ma trận nghịch đảo)
            View.WorldMouseMove += OnWorldMouseMove;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => Draw();
        private void BtnDraw_Click(object sender, RoutedEventArgs e) => Draw();
        private void BtnZoomExtents_Click(object sender, RoutedEventArgs e) => View.ZoomExtents();

        private void Draw()
        {
            try
            {
                var beam = new BeamModel { L = Read(TxtL, "L"), Q = Read(TxtQ, "q"), P = Read(TxtP, "P"), A = Read(TxtA, "a") };
                string err = beam.Validate();
                if (err.Length > 0) throw new FormatException(err);
                _beam = beam;
                _scene = new BeamScene(beam);
                ApplyOptions();
                View.Scene = _scene;        // gán Scene → DrawingView tự Zoom Extents
                ShowResult(beam);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Dữ liệu chưa hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Option_Changed(object sender, RoutedEventArgs e)
        {
            if (_scene is null) return;
            ApplyOptions();
            View.InvalidateVisual();        // vẽ lại, KHÔNG đổi khung nhìn
        }

        private void ApplyOptions()
        {
            if (_scene is null) return;
            _scene.ShowShear = ChkShear.IsChecked == true;
            _scene.ShowMoment = ChkMoment.IsChecked == true;
            if (ChkCursor.IsChecked != true) _scene.CursorX = null;
        }

        private void OnWorldMouseMove(Point world)
        {
            if (_scene is null || _beam is null) return;
            double x = world.X / 1000;      // mm → m
            TxtCursor.Text = $"x = {x,7:0.000} m";
            if (ChkCursor.IsChecked != true) return;
            _scene.CursorX = x >= 0 && x <= _beam.L ? x : null;
            View.InvalidateVisual();
        }

        private void ShowResult(BeamModel b)
        {
            var (xm, mm) = b.MaxMoment();
            var ci = CultureInfo.GetCultureInfo("vi-VN");
            TxtResult.Text = string.Format(ci,
                "R_A  = {0,9:0.00} kN\nR_B  = {1,9:0.00} kN\nKiểm tra: R_A + R_B = {2:0.00} = qL + P = {3:0.00}\n\n" +
                "V(0)  = {4,9:0.00} kN\nV(a−) = {5,9:0.00} kN\nV(a+) = {6,9:0.00} kN\nV(L)  = {7,9:0.00} kN\n\n" +
                "Mmax = {8:0.00} kNm tại x = {9:0.000} m",
                b.RA, b.RB, b.RA + b.RB, b.Q * b.L + b.P, b.V(0), b.V(b.A), b.VRight(b.A), b.V(b.L), mm, xm);
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "Ảnh PNG (*.png)|*.png", FileName = "Lab07b_NoiLucDam.png" };
            if (dlg.ShowDialog(this) != true) return;
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(View.Snapshot()));
            using var fs = File.Create(dlg.FileName);
            enc.Save(fs);
        }

        /// <summary>Đọc số thực, chấp nhận cả dấu phẩy thập phân.</summary>
        private static double Read(TextBox box, string name)
        {
            if (double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                return v;
            throw new FormatException($"Giá trị \"{name}\" không hợp lệ: \"{box.Text}\".");
        }
    }
}
