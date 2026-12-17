// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 03 (Buổi 3) – Đồ họa vector 2D, màu sắc và Brush
//  Tệp       : ViewportMapper.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;

namespace Lab03_Vector2D
{
    /// <summary>
    /// Ánh xạ window – viewport (cửa sổ thế giới → khung nhìn màn hình) có giữ tỷ lệ và lật trục y.
    ///
    ///   Hệ thế giới (world): đơn vị mm, trục y hướng LÊN (như bản vẽ kỹ thuật).
    ///   Hệ màn hình (screen): đơn vị DIP của WPF (1/96 inch), gốc trên-trái, trục y hướng XUỐNG.
    ///
    /// Công thức tổng quát (slide Buổi 3):
    ///   xs = xvmin + (xw − xwmin)·s
    ///   ys = yvmax − (yw − ywmin)·s          (dấu trừ: lật trục y)
    /// Gom các hằng số lại thành dạng gọn được lưu trong lớp này:
    ///   xs = OffsetX + Scale·xw
    ///   ys = OffsetY − Scale·yw
    ///
    /// Lớp KHÔNG phụ thuộc WPF nên có thể kiểm thử độc lập.
    /// Tài liệu: Hearn, Baker, Carithers (2014), phần Two-Dimensional Viewing.
    /// </summary>
    public sealed class ViewportMapper
    {
        /// <summary>Hệ số tỷ lệ s (DIP trên 1 mm).</summary>
        public double Scale { get; private set; } = 1.0;

        /// <summary>Tọa độ màn hình của gốc thế giới (0, 0).</summary>
        public double OffsetX { get; private set; }
        public double OffsetY { get; private set; }

        /// <summary>
        /// Đặt cửa sổ thế giới [xwMin, xwMax] × [ywMin, ywMax] vừa khít khung nhìn rộng vw, cao vh (DIP),
        /// chừa lề margin, giữ nguyên tỷ lệ (s = min(sx, sy)) và căn giữa.
        /// </summary>
        public void FitWindow(double xwMin, double ywMin, double xwMax, double ywMax,
                              double vw, double vh, double margin = 0)
        {
            if (xwMax <= xwMin || ywMax <= ywMin)
                throw new ArgumentException("Cửa sổ thế giới phải có chiều rộng và chiều cao dương.");
            if (vw <= 2 * margin || vh <= 2 * margin) return;   // khung nhìn chưa có kích thước

            double sx = (vw - 2 * margin) / (xwMax - xwMin);
            double sy = (vh - 2 * margin) / (ywMax - ywMin);
            Scale = Math.Min(sx, sy);                           // giữ tỷ lệ: không méo hình

            // Căn giữa: tâm cửa sổ thế giới trùng tâm khung nhìn
            double cxw = (xwMin + xwMax) / 2, cyw = (ywMin + ywMax) / 2;
            OffsetX = vw / 2 - Scale * cxw;
            OffsetY = vh / 2 + Scale * cyw;
        }

        /// <summary>Thế giới (mm) → màn hình (DIP).</summary>
        public (double Xs, double Ys) WorldToScreen(double xw, double yw)
            => (OffsetX + Scale * xw, OffsetY - Scale * yw);

        /// <summary>Màn hình (DIP) → thế giới (mm): phép biến đổi ngược.</summary>
        public (double Xw, double Yw) ScreenToWorld(double xs, double ys)
            => ((xs - OffsetX) / Scale, (OffsetY - ys) / Scale);

        /// <summary>
        /// Zoom với hệ số k tại điểm màn hình (xs, ys): điểm thế giới nằm dưới con trỏ được giữ cố định.
        ///   s' = k·s;   OffsetX' = xs − s'·xw;   OffsetY' = ys + s'·yw
        /// </summary>
        public void ZoomAt(double xs, double ys, double k)
        {
            var (xw, yw) = ScreenToWorld(xs, ys);
            Scale *= k;
            OffsetX = xs - Scale * xw;
            OffsetY = ys + Scale * yw;
        }

        /// <summary>Pan: dịch khung nhìn một lượng (dxs, dys) DIP trên màn hình.</summary>
        public void Pan(double dxs, double dys)
        {
            OffsetX += dxs;
            OffsetY += dys;
        }

        /// <summary>Cửa sổ thế giới đang nhìn thấy trong khung nhìn vw × vh.</summary>
        public (double XMin, double YMin, double XMax, double YMax) VisibleWindow(double vw, double vh)
        {
            var (x0, y1) = ScreenToWorld(0, 0);     // góc trên-trái màn hình = (xmin, ymax) thế giới
            var (x1, y0) = ScreenToWorld(vw, vh);   // góc dưới-phải màn hình = (xmax, ymin) thế giới
            return (x0, y0, x1, y1);
        }

        /// <summary>
        /// Tỷ lệ bản vẽ tương đương 1 : N trên màn hình 96 DPI (1 DIP = 25,4/96 ≈ 0,2646 mm).
        /// </summary>
        public double DrawingScaleDenominator => 1.0 / (Scale * 25.4 / 96.0);
    }
}
