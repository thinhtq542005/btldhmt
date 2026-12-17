// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 02 (Buổi 2) – Raster hóa với WriteableBitmap
//  Tệp       : PixelCanvas.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Lab02_Raster
{
    /// <summary>
    /// "Màn hình raster" mô phỏng: một lưới Cols × Rows điểm ảnh logic, mỗi điểm ảnh
    /// được phóng to thành ô vuông Cell × Cell pixel thật để sinh viên quan sát được.
    /// Dữ liệu ảnh được ghi vào WriteableBitmap (định dạng Bgra32).
    ///
    /// Quy ước tọa độ: gốc (0,0) ở góc DƯỚI-TRÁI, trục y hướng LÊN (giống hệ Descartes
    /// dùng trong lý thuyết). Hàm SetPixel tự đổi sang chỉ số hàng của bộ nhớ ảnh.
    ///
    /// Tham khảo: Microsoft Learn – WriteableBitmap Class,
    /// https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.imaging.writeablebitmap
    /// </summary>
    public sealed class PixelCanvas
    {
        // Màu dạng 0xAARRGGBB (A: độ đục – alpha, R, G, B: 0..255)
        public const uint White = 0xFFFFFFFF;
        public const uint GridColor = 0xFFD9D9D9;

        public int Cols { get; }
        public int Rows { get; }
        public int Cell { get; }
        public bool ShowGrid { get; set; } = true;
        public WriteableBitmap Bitmap { get; }

        private readonly uint[] _cells;   // bộ đệm khung (frame buffer) logic: 1 phần tử = 1 điểm ảnh
        private readonly uint[] _pixels;  // dữ liệu điểm ảnh thật của bitmap đã phóng to

        public PixelCanvas(int cols, int rows, int cell)
        {
            Cols = cols; Rows = rows; Cell = cell;
            _cells = new uint[cols * rows];
            _pixels = new uint[cols * cell * rows * cell];
            Bitmap = new WriteableBitmap(cols * cell, rows * cell, 96, 96, PixelFormats.Bgra32, null);
            Clear(White);
        }

        public bool Contains(int x, int y) => x >= 0 && y >= 0 && x < Cols && y < Rows;

        public void Clear(uint color) => Array.Fill(_cells, color);

        /// <summary>Đặt màu cho điểm ảnh (x, y); bỏ qua nếu nằm ngoài vùng vẽ (xén – clipping).</summary>
        public void SetPixel(int x, int y, uint color)
        {
            if (!Contains(x, y)) return;
            _cells[(Rows - 1 - y) * Cols + x] = color;
        }

        public uint GetPixel(int x, int y)
            => Contains(x, y) ? _cells[(Rows - 1 - y) * Cols + x] : 0u;

        /// <summary>Đổi tọa độ chuột (pixel trên bitmap) sang chỉ số điểm ảnh logic.</summary>
        public (int X, int Y) FromBitmapPoint(double bx, double by)
        {
            int col = (int)Math.Floor(bx / Cell);
            int rowFromTop = (int)Math.Floor(by / Cell);
            return (col, Rows - 1 - rowFromTop);
        }

        /// <summary>Chép bộ đệm logic ra bitmap (kèm đường lưới) và cập nhật lên màn hình.</summary>
        public void Present()
        {
            int w = Cols * Cell, h = Rows * Cell;
            for (int py = 0; py < h; py++)
            {
                int row = py / Cell;
                bool hLine = ShowGrid && py % Cell == 0;
                for (int px = 0; px < w; px++)
                {
                    bool vLine = ShowGrid && px % Cell == 0;
                    _pixels[py * w + px] = (hLine || vLine) ? GridColor : _cells[row * Cols + px / Cell];
                }
            }
            // stride = số byte của một hàng ảnh = chiều rộng × 4 byte (Bgra32)
            Bitmap.WritePixels(new Int32Rect(0, 0, w, h), _pixels, w * 4, 0);
        }
    }
}
