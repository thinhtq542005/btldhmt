// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 02 (Buổi 2) – Raster hóa với WriteableBitmap
//  Tệp       : RasterAlgorithms.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;

namespace Lab02_Raster
{
    /// <summary>
    /// Các thuật toán raster hóa (rasterization) cơ bản – Buổi 2, học phần Đồ họa máy tính.
    /// Lớp này KHÔNG phụ thuộc WPF: mỗi thuật toán chỉ gọi hàm plot(x, y) cho từng điểm ảnh,
    /// nhờ vậy có thể kiểm thử độc lập (unit test) hoặc dùng lại trên nền tảng khác.
    ///
    /// Tài liệu tham khảo:
    ///   [1] J. E. Bresenham, "Algorithm for computer control of a digital plotter",
    ///       IBM Systems Journal, 4(1):25–30, 1965. doi:10.1147/sj.41.0025
    ///   [2] J. Bresenham, "A linear algorithm for incremental digital display of circular arcs",
    ///       Communications of the ACM, 20(2):100–106, 1977. doi:10.1145/359423.359432
    ///   [3] D. Hearn, M. P. Baker, W. Carithers, Computer Graphics with OpenGL, 4th ed., Pearson, 2014, ch. 6.
    /// </summary>
    public static class RasterAlgorithms
    {
        // =====================================================================
        // 1. DDA – Digital Differential Analyzer
        // =====================================================================

        /// <summary>
        /// Vẽ đoạn thẳng bằng DDA: bước đều theo trục có độ biến thiên lớn hơn,
        /// trục còn lại tăng một lượng số thực rồi làm tròn.
        /// </summary>
        public static void LineDDA(int x0, int y0, int x1, int y1, Action<int, int> plot)
        {
            int dx = x1 - x0, dy = y1 - y0;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
            if (steps == 0) { plot(x0, y0); return; }

            double xInc = dx / (double)steps;
            double yInc = dy / (double)steps;
            double x = x0, y = y0;

            for (int k = 0; k <= steps; k++)
            {
                plot(Round(x), Round(y));
                x += xInc; y += yInc;
            }
        }

        /// <summary>
        /// Làm tròn "nửa lên": 2,5 → 3. Không dùng Math.Round mặc định vì .NET làm tròn
        /// kiểu ngân hàng (2,5 → 2), dễ gây khác biệt so với tính tay.
        /// </summary>
        private static int Round(double v) => (int)Math.Floor(v + 0.5);

        // =====================================================================
        // 2. BRESENHAM – phiên bản giảng dạy (0 ≤ m ≤ 1, x0 < x1)
        // =====================================================================

        /// <summary>
        /// Bresenham cho góc phần tám thứ nhất (0 ≤ hệ số góc ≤ 1, vẽ từ trái sang phải).
        /// Tham số quyết định p_k chỉ dùng phép cộng/trừ số nguyên.
        /// </summary>
        public static void LineBresenhamOctant1(int x0, int y0, int x1, int y1, Action<int, int> plot)
        {
            int dx = x1 - x0, dy = y1 - y0;
            if (dx < 0 || dy < 0 || dy > dx)
                throw new ArgumentException("Phiên bản này chỉ áp dụng cho 0 <= m <= 1 và x0 <= x1.");

            int twoDy = 2 * dy;
            int twoDyMinusDx = 2 * (dy - dx);
            int p = 2 * dy - dx;         // p0 = 2Δy − Δx
            int x = x0, y = y0;
            plot(x, y);

            while (x < x1)
            {
                x++;
                if (p < 0)
                {
                    p += twoDy;          // chọn điểm (x+1, y)
                }
                else
                {
                    y++;
                    p += twoDyMinusDx;   // chọn điểm (x+1, y+1)
                }
                plot(x, y);
            }
        }

        // =====================================================================
        // 3. BRESENHAM – phiên bản tổng quát cho cả 8 góc phần tám
        // =====================================================================

        /// <summary>
        /// Bresenham tổng quát: dùng sai số tích lũy err = dx + dy (dy âm),
        /// mỗi bước quyết định có tăng x, tăng y hay cả hai.
        /// </summary>
        public static void LineBresenham(int x0, int y0, int x1, int y1, Action<int, int> plot)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = -Math.Abs(y1 - y0);    // dy âm theo quy ước của dạng sai số tích lũy
            int sx = Math.Sign(x1 - x0);    // hướng bước theo x: -1, 0 hoặc 1
            int sy = Math.Sign(y1 - y0);    // hướng bước theo y
            int err = dx + dy;

            while (true)
            {
                plot(x0, y0);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; } // bước theo x
                if (e2 <= dx) { err += dx; y0 += sy; } // bước theo y
            }
        }

        // =====================================================================
        // 4. MIDPOINT CIRCLE – thuật toán điểm giữa vẽ đường tròn
        // =====================================================================

        /// <summary>
        /// Vẽ đường tròn tâm (xc, yc), bán kính r. Chỉ tính 1/8 cung (từ x = 0 đến x = y),
        /// 7 phần còn lại suy ra nhờ tính đối xứng 8 phần (8-way symmetry).
        /// </summary>
        public static void CircleMidpoint(int xc, int yc, int r, Action<int, int> plot)
        {
            if (r < 0) throw new ArgumentOutOfRangeException(nameof(r));
            int x = 0, y = r;
            int p = 1 - r;               // p0 = 5/4 − r, làm tròn thành 1 − r
            PlotOctants(xc, yc, x, y, plot);

            while (x < y)
            {
                x++;
                if (p < 0)
                {
                    p += 2 * x + 1;      // điểm giữa nằm trong đường tròn: giữ y
                }
                else
                {
                    y--;
                    p += 2 * (x - y) + 1; // điểm giữa nằm ngoài: giảm y
                }
                PlotOctants(xc, yc, x, y, plot);
            }
        }

        private static void PlotOctants(int xc, int yc, int x, int y, Action<int, int> plot)
        {
            plot(xc + x, yc + y); plot(xc - x, yc + y);
            plot(xc + x, yc - y); plot(xc - x, yc - y);
            plot(xc + y, yc + x); plot(xc - y, yc + x);
            plot(xc + y, yc - x); plot(xc - y, yc - x);
        }

        // =====================================================================
        // 5. FLOOD FILL – tô loang 4 liên thông, dùng ngăn xếp tường minh
        // =====================================================================

        /// <summary>
        /// Tô loang (flood fill) 4 liên thông bắt đầu từ (x, y).
        /// Dùng Stack thay cho đệ quy để tránh tràn ngăn xếp (stack overflow) khi vùng tô lớn.
        /// </summary>
        /// <param name="getColor">Hàm đọc màu tại (x, y).</param>
        /// <param name="setColor">Hàm ghi màu tại (x, y).</param>
        /// <returns>Số điểm ảnh đã tô.</returns>
        public static int FloodFill4(int x, int y, int width, int height, uint newColor,
                                     Func<int, int, uint> getColor, Action<int, int, uint> setColor)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return 0;
            uint target = getColor(x, y);
            if (target == newColor) return 0;

            bool Inside(int px, int py) => px >= 0 && py >= 0 && px < width && py < height;

            int count = 0;
            var stack = new Stack<(int X, int Y)>();
            stack.Push((x, y));

            while (stack.Count > 0)
            {
                var (cx, cy) = stack.Pop();
                if (!Inside(cx, cy) || getColor(cx, cy) != target)
                    continue;

                setColor(cx, cy, newColor);
                count++;

                stack.Push((cx + 1, cy)); stack.Push((cx - 1, cy));
                stack.Push((cx, cy + 1)); stack.Push((cx, cy - 1));
            }
            return count;
        }

        // =====================================================================
        // Tiện ích: trả về danh sách điểm (phục vụ kiểm thử, in bảng)
        // =====================================================================

        public static List<(int X, int Y)> Collect(Action<Action<int, int>> algorithm)
        {
            var pts = new List<(int, int)>();
            algorithm((px, py) => pts.Add((px, py)));
            return pts;
        }
    }
}
