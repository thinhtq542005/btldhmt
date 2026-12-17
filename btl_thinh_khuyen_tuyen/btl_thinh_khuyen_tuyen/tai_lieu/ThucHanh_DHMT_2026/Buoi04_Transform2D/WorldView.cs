// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 04 (Buổi 4) – Phép biến đổi 2D
//  Tệp       : WorldView.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lab04_Transform2D
{
    /// <summary>
    /// Vùng vẽ theo hệ tọa độ toán học (y hướng lên, đơn vị tùy ý) trên một Canvas WPF.
    ///
    /// Gồm hai lớp:
    ///   • Layer  – chứa hình vẽ khai báo bằng TỌA ĐỘ THẾ GIỚI; bản thân Layer có
    ///              RenderTransform = MatrixTransform(s, 0, 0, −s, ox, oy) – chính là phép ánh xạ
    ///              window–viewport của Buổi 3 viết dưới dạng ma trận. Nhờ vậy RenderTransform của
    ///              từng hình con được WPF áp dụng trong hệ thế giới (kiểm chứng với Matrix3).
    ///   • Overlay – chữ và điểm đánh dấu, tính tọa độ màn hình thủ công để chữ không bị lật.
    /// </summary>
    public sealed class WorldView
    {
        private readonly Canvas _host;
        private readonly Canvas _layer = new();
        private readonly Canvas _overlay = new() { IsHitTestVisible = false };
        private readonly double _xMin, _xMax, _yMin, _yMax;

        /// <summary>Hệ số tỷ lệ s (DIP trên 1 đơn vị thế giới).</summary>
        public double Scale { get; private set; } = 40;
        private double _ox, _oy;   // tọa độ màn hình của gốc thế giới
        private bool _fitted;

        /// <summary>Gọi lại mỗi khi cần vẽ lại (đổi kích thước vùng vẽ).</summary>
        public event Action? Redraw;

        public WorldView(Canvas host, double xMin, double xMax, double yMin, double yMax)
        {
            _host = host;
            _xMin = xMin; _xMax = xMax; _yMin = yMin; _yMax = yMax;
            _host.ClipToBounds = true;
            _host.Children.Add(_layer);
            _host.Children.Add(_overlay);
            _host.SizeChanged += (_, _) => { Fit(); Redraw?.Invoke(); };
        }

        /// <summary>Ma trận thế giới → màn hình (quy ước vector cột): [[s, 0, ox], [0, −s, oy]].</summary>
        public Matrix3 WorldToScreenMatrix => new(Scale, 0, _ox, 0, -Scale, _oy);

        private void Fit()
        {
            double w = _host.ActualWidth, h = _host.ActualHeight;
            if (w <= 0 || h <= 0) return;
            _fitted = true;
            Scale = Math.Min(w / (_xMax - _xMin), h / (_yMax - _yMin));
            _ox = w / 2 - Scale * (_xMin + _xMax) / 2;
            _oy = h / 2 + Scale * (_yMin + _yMax) / 2;
            _layer.RenderTransform = new MatrixTransform(WpfConvert.ToWpfMatrix(WorldToScreenMatrix));
        }

        public Point ToScreen(P2 p) => new(_ox + Scale * p.X, _oy - Scale * p.Y);

        public P2 ToWorld(Point s) => new((s.X - _ox) / Scale, (_oy - s.Y) / Scale);

        /// <summary>Xóa hình và vẽ lại lưới tọa độ.</summary>
        public void Clear()
        {
            if (!_fitted) Fit();
            _layer.Children.Clear();
            _overlay.Children.Clear();
            var minor = new SolidColorBrush(Color.FromRgb(0xE3, 0xE8, 0xEF));
            var axis = new SolidColorBrush(Color.FromRgb(0x60, 0x60, 0x60));
            for (int x = (int)Math.Ceiling(_xMin); x <= _xMax; x++)
                AddLine(new P2(x, _yMin), new P2(x, _yMax), x == 0 ? axis : minor, x == 0 ? 1.5 : 1);
            for (int y = (int)Math.Ceiling(_yMin); y <= _yMax; y++)
                AddLine(new P2(_xMin, y), new P2(_xMax, y), y == 0 ? axis : minor, y == 0 ? 1.5 : 1);
            AddLabel(new P2(_xMax, 0), "x", Brushes.DimGray, -14, 2);
            AddLabel(new P2(0, _yMax), "y", Brushes.DimGray, 6, 0);
            for (int x = (int)Math.Ceiling(_xMin); x <= _xMax; x += 2)
                if (x != 0) AddLabel(new P2(x, 0), x.ToString(), Brushes.Gray, -4, 2, 11);
            for (int y = (int)Math.Ceiling(_yMin); y <= _yMax; y += 2)
                if (y != 0) AddLabel(new P2(0, y), y.ToString(), Brushes.Gray, 4, -8, 11);
        }

        /// <summary>Đa giác cho bằng tọa độ thế giới. strokePx: độ dày nét tính bằng DIP màn hình.</summary>
        public Polygon AddPolygon(IEnumerable<P2> pts, Brush? fill, Brush stroke, double strokePx,
                                  bool dashed = false, Transform? renderTransform = null)
        {
            var pg = new Polygon
            {
                Fill = fill,
                Stroke = stroke,
                StrokeThickness = strokePx / Scale,   // bù lại hệ số tỷ lệ của Layer
                StrokeLineJoin = PenLineJoin.Round,
                IsHitTestVisible = false
            };
            foreach (var p in pts) pg.Points.Add(new Point(p.X, p.Y));
            if (dashed) pg.StrokeDashArray = new DoubleCollection { 4, 3 };
            if (renderTransform is not null) pg.RenderTransform = renderTransform;
            _layer.Children.Add(pg);
            return pg;
        }

        public void AddLine(P2 a, P2 b, Brush stroke, double strokePx, bool dashed = false)
        {
            var ln = new Line
            {
                X1 = a.X, Y1 = a.Y, X2 = b.X, Y2 = b.Y,
                Stroke = stroke,
                StrokeThickness = strokePx / Scale,
                IsHitTestVisible = false
            };
            if (dashed) ln.StrokeDashArray = new DoubleCollection { 4, 3 };
            _layer.Children.Add(ln);
        }

        /// <summary>Chấm tròn bán kính rPx (DIP) tại điểm thế giới p.</summary>
        public void AddDot(P2 p, Brush fill, double rPx = 4)
        {
            Point s = ToScreen(p);
            var e = new Ellipse { Width = 2 * rPx, Height = 2 * rPx, Fill = fill };
            Canvas.SetLeft(e, s.X - rPx);
            Canvas.SetTop(e, s.Y - rPx);
            _overlay.Children.Add(e);
        }

        /// <summary>Chữ tại điểm thế giới p, lệch (dx, dy) DIP.</summary>
        public void AddLabel(P2 p, string text, Brush brush, double dx = 6, double dy = -20, double size = 14, bool bold = false)
        {
            Point s = ToScreen(p);
            var tb = new TextBlock
            {
                Text = text,
                Foreground = brush,
                FontSize = size,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal
            };
            Canvas.SetLeft(tb, s.X + dx);
            Canvas.SetTop(tb, s.Y + dy);
            _overlay.Children.Add(tb);
        }
    }
}
