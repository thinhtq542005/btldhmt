// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 05 (Buổi 5) – Thực hành 1 – Vẽ chi tiết bản vẽ xây dựng 2D
//  Tệp       : GridSystem.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Lab05_TH1_BanVe2D
{
    /// <summary>
    /// Hệ lưới trục định vị trên mặt bằng (mô hình thuần, KHÔNG phụ thuộc WPF – dùng lại cho MiniProject3D).
    ///   Trục dọc 1, 2, 3, … đặt theo phương X; trục ngang A, B, C, … đặt theo phương Y.
    ///   Tọa độ trục = cộng dồn khoảng cách:  x₀ = 0,  xᵢ = xᵢ₋₁ + Lᵢ.
    /// </summary>
    public sealed class GridSystem
    {
        public IReadOnlyList<double> SpacingsX { get; }
        public IReadOnlyList<double> SpacingsY { get; }
        public IReadOnlyList<double> CoordsX { get; }
        public IReadOnlyList<double> CoordsY { get; }
        
        public GridSystem(IReadOnlyList<double> spacingsX, IReadOnlyList<double> spacingsY)
        {
            SpacingsX = spacingsX;
            SpacingsY = spacingsY;
            CoordsX = Accumulate(spacingsX);
            CoordsY = Accumulate(spacingsY);
        }

        /// <summary>Tên trục theo phương X: 1, 2, 3, …</summary>
        public string NameX(int i) => (i + 1).ToString(CultureInfo.InvariantCulture);

        /// <summary>Tên trục theo phương Y: A, B, C, … (sau Z: A1, B1, …).</summary>
        public string NameY(int i) => i < 26 ? ((char)('A' + i)).ToString() : $"{(char)('A' + i % 26)}{i / 26}";

        public double TotalX => CoordsX[CoordsX.Count - 1];
        public double TotalY => CoordsY[CoordsY.Count - 1];

        private static List<double> Accumulate(IReadOnlyList<double> spacings)
        {
            var c = new List<double> { 0 };
            foreach (double s in spacings) 
                c.Add(c[^1] + s);
            return c;
        }

        /// <summary>
        /// Đọc danh sách khoảng cách (mm) từ chuỗi. Chấp nhận dấu phẩy, chấm phẩy hoặc khoảng trắng phân cách
        /// và cách viết lặp "3x6000" / "3*6000". Ví dụ: "6000, 2x4500 3600" → 6000, 4500, 4500, 3600.
        /// </summary>
        public static List<double> ParseSpacings(string text)
        {
            var result = new List<double>();
            var tokens = text.Split(new[] { ',', ';', ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string raw in tokens)
            {
                string t = raw.Trim().ToLowerInvariant().Replace('*', 'x');
                int count = 1;
                int ix = t.IndexOf('x');
                if (ix > 0)
                {
                    if (!int.TryParse(t[..ix], NumberStyles.Integer, CultureInfo.InvariantCulture, out count) || count < 1)
                        throw new FormatException($"Không đọc được số lần lặp trong \"{raw}\".");
                    t = t[(ix + 1)..];
                }
                if (!double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) || v <= 0)
                    throw new FormatException($"Khoảng cách không hợp lệ: \"{raw}\" (phải là số dương, đơn vị mm).");
                for (int k = 0; k < count; k++) result.Add(v);
            }
            if (result.Count == 0) throw new FormatException("Cần ít nhất một khoảng cách trục.");
            return result;
        }
    }
}
