using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace KT1_LuoiTruc_0313068
{
    /// <summary>
    /// Bài 1: nhập chuỗi khoảng cách trục → GridSystem → GridScene.
    ///   • Cột lưu theo chỉ số trục (i, j) trong ColumnSet, không lưu theo pixel.
    ///   • Rê chuột: giao điểm gần nhất trong phạm vi 10 DIP được đánh dấu.
    ///   • Nhấp trái: vẽ cột a×a / nhấp lại để xóa cột.
    /// </summary>
    public partial class MainWindow : Window
    {
        private GridSystem? _grid;
        private GridScene? _scene;

        public MainWindow()
        {
            InitializeComponent();
            View.WorldMouseMove += p => TxtCursor.Text = $"x = {p.X,9:0} mm   y = {p.Y,9:0} mm";
            View.ViewChanged += () =>
                TxtScale.Text = $"s = {View.Scale:0.0000} DIP/mm   tỷ lệ ≈ 1 : {View.ScaleDenominator:0}";
            View.ScreenMouseMove += OnScreenMouseMove;
            View.LeftClick += OnLeftClick;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DrawGrid();

            // Chế độ xuất ảnh tự động: KT1_LuoiTruc_0313068.exe --shot <đường dẫn png>
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "--shot");
            if (i >= 0 && i + 1 < args.Length)
            {
                // Dữ liệu cá nhân: 4 cột góc + 1 cột giữa (B-2)
                if (_scene is not null && _grid is not null)
                {
                    _scene.Columns.Toggle((0, 0));
                    _scene.Columns.Toggle((_grid.Nx - 1, 0));
                    _scene.Columns.Toggle((0, _grid.Ny - 1));
                    _scene.Columns.Toggle((_grid.Nx - 1, _grid.Ny - 1));
                    _scene.Columns.Toggle((1, 1));
                    UpdateColumnInfo();
                    View.Refresh();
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
        //  Tạo bản vẽ
        // ------------------------------------------------------------------
        private void BtnDraw_Click(object sender, RoutedEventArgs e) => DrawGrid();

        private void DrawGrid()
        {
            try
            {
                var gx = GridSystem.ParseSpacings(TxtGridX.Text);
                var gy = GridSystem.ParseSpacings(TxtGridY.Text);
                double a = ReadPositive(TxtColumn.Text, "kích thước cột a");

                _grid = new GridSystem(gx, gy);
                _scene = new GridScene(_grid, a);
                View.Scene = _scene;
                TxtError.Text = string.Empty;
                TxtAction.Text = string.Empty;

                TxtAxisX.Text = string.Join("; ", _grid.CoordsX.Select(v => v.ToString("0.#", CultureInfo.InvariantCulture)));
                TxtAxisY.Text = string.Join("; ", _grid.CoordsY.Select(v => v.ToString("0.#", CultureInfo.InvariantCulture)));
                UpdateColumnInfo();
            }
            catch (FormatException ex)
            {
                // Dữ liệu sai: báo lỗi nhưng KHÔNG dừng chương trình, giữ bản vẽ cũ
                TxtError.Text = ex.Message;
                MessageBox.Show(this, ex.Message, "Dữ liệu chưa hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // ------------------------------------------------------------------
        //  Chọn / xóa cột tại giao điểm trục
        // ------------------------------------------------------------------
        private void OnScreenMouseMove(Point screen)
        {
            if (_scene is null) return;
            var key = double.IsNaN(screen.X) ? null : NearestIntersection(screen);
            if (key != _scene.Hover)
            {
                _scene.Hover = key;
                View.Refresh();
            }
        }

        private (int I, int J)? NearestIntersection(Point screen)
        {
            if (_grid is null) return null;
            (int I, int J)? best = null;
            double bestDist = 10.0;                       // ngưỡng 10 DIP theo yêu cầu
            for (int i = 0; i < _grid.Nx; i++)
                for (int j = 0; j < _grid.Ny; j++)
                {
                    Point s = View.ToScreen(new P2(_grid.CoordsX[i], _grid.CoordsY[j]));
                    double d = (s - screen).Length;        // so khoảng cách trên MÀN HÌNH (DIP)
                    if (d <= bestDist) { bestDist = d; best = (i, j); }
                }
            return best;
        }

        private void OnLeftClick(Point screen)
        {
            if (_scene is null || _grid is null) return;
            if (NearestIntersection(screen) is not (int i, int j)) return;   // cách xa mọi giao điểm: không đổi

            bool added = _scene.Columns.Toggle((i, j));
            _scene.Hover = (i, j);
            string name = $"{_grid.NameY(j)}-{_grid.NameX(i)}";
            TxtAction.Text = added ? $"Đã thêm cột tại {name} (a = {_scene.ColumnSize:0} mm)."
                                   : $"Đã xóa cột tại {name}.";
            UpdateColumnInfo();
            View.Refresh();
        }

        private void ColumnSize_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_scene is null) return;
            if (double.TryParse(TxtColumn.Text.Trim().Replace(',', '.'), NumberStyles.Float,
                                CultureInfo.InvariantCulture, out double a) && a > 0)
            {
                _scene.ColumnSize = a;
                View.Refresh();
            }
        }

        private void BtnClearColumns_Click(object sender, RoutedEventArgs e)
        {
            if (_scene is null) return;
            _scene.Columns.Clear();
            TxtAction.Text = "Đã xóa tất cả cột.";
            UpdateColumnInfo();
            View.Refresh();
        }

        private void UpdateColumnInfo()
        {
            if (_scene is null || _grid is null) return;
            var names = _scene.Columns.Names(_grid);
            TxtCount.Text = $"{names.Count} cột";
            TxtCols.Text = names.Count == 0 ? "–" : string.Join(", ", names);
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
                FileName = "KT1_LuoiTruc_0313068.png"
            };
            if (dlg.ShowDialog(this) != true) return;
            SaveWindowPng(dlg.FileName);
        }

        /// <summary>Chụp cả cửa sổ (bảng nhập + danh sách cột + vùng vẽ) để nộp bài.</summary>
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
        private static double ReadPositive(string text, string name)
        {
            if (double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float,
                                CultureInfo.InvariantCulture, out double v) && v > 0)
                return v;
            throw new FormatException($"Giá trị \"{name}\" không hợp lệ: \"{text}\" (phải là số dương, đơn vị mm).");
        }
    }
}
