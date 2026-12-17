// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : MainWindow.Surface.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Tab 3 – mặt z = f(x, y): lưới đều, pháp tuyến giải tích hoặc trung bình, tô bản đồ màu bằng tọa độ u.
    /// Các hàm lấy từ bài toán xây dựng: độ võng bản sàn, mái vỏ hypar, phễu lún nền.
    /// </summary>
    public partial class MainWindow
    {
        private Model3DGroup _dyn3 = null!;
        private OrbitController _orbit3 = null!;

        private void InitSurface()
        {
            _dyn3 = CreateScene(View3, 2);
            _orbit3 = new OrbitController(View3, Overlay3, new Point3D(0, 0, 0), 11);
            Legend.Background = SceneKit.ColorMapBrush();
        }

        private void Surface_Changed(object sender, RoutedEventArgs e) { if (_ready) RebuildSurface(); }

        private SurfaceShape CurrentSurface()
        {
            double k = ScaleS.Value;
            var s = new SurfaceShape { Nx = (int)GridS.Value, Ny = (int)GridS.Value, Smooth = ChkAnalytic.IsChecked == true };
            switch (CmbFunc.SelectedIndex)
            {
                case 1:   // paraboloid hyperbolic: mái vỏ yên ngựa
                    s.F = (x, y) => k * (x * x - y * y) / 6;
                    s.Formula = $"z = {k:0.#}·(x² − y²)/6";
                    break;
                case 2:   // phễu lún dạng Gauss quanh tải tập trung tại gốc
                    s.F = (x, y) => -k * 0.8 * Math.Exp(-(x * x + y * y) / (2 * 1.2 * 1.2));
                    s.Formula = $"w = −{0.8 * k:0.##}·exp(−r²/2σ²), σ = 1,2";
                    break;
                case 3:
                    s.F = (x, y) => k * 0.5 * Math.Sin(x) * Math.Cos(y);
                    s.Formula = $"z = {0.5 * k:0.##}·sin x·cos y";
                    break;
                default:  // bản chữ nhật a × b tựa khớp 4 cạnh, tải phân bố đều – số hạng đầu chuỗi Navier
                    s.X0 = 0; s.X1 = 6; s.Y0 = 0; s.Y1 = 4.5;
                    s.F = (x, y) => -k * 0.6 * Math.Sin(Math.PI * x / 6) * Math.Sin(Math.PI * y / 4.5);
                    s.Formula = $"w = −{0.6 * k:0.##}·sin(πx/a)·sin(πy/b), a = 6, b = 4,5";
                    break;
            }
            return s;
        }

        private void RebuildSurface()
        {
            _dyn3.Children.Clear();
            SurfaceShape s = CurrentSurface();
            MeshGeometry3D mesh = s.CreateMesh();
            _orbit3.Target = new Point3D((s.X0 + s.X1) / 2, (s.Y0 + s.Y1) / 2, 0);
            _orbit3.Update();

            Material front = ChkMap.IsChecked == true ? new DiffuseMaterial(SceneKit.ColorMapBrush()) : SceneKit.Solid(SceneKit.Body);
            AddMesh(_dyn3, mesh, front, front, ChkWire3.IsChecked == true, ChkNormals3.IsChecked == true, 3, out string note);

            TxtZMin.Text = $"{s.ZMin:0.###}";
            TxtZMax.Text = $"{s.ZMax:0.###}";
            var log = new StringBuilder();
            log.AppendLine(s.Describe(mesh));
            log.AppendLine();
            log.AppendLine("Đỉnh (i, j) → chỉ số j·(N + 1) + i");
            log.AppendLine("Ô (i, j) → 2 tam giác:");
            log.AppendLine("   (i,j) (i+1,j) (i+1,j+1)  và  (i,j) (i+1,j+1) (i,j+1)");
            log.AppendLine("Pháp tuyến giải tích: n = (−f'x; −f'y; 1)");
            log.AppendLine("Tọa độ u = (z − zmin)/(zmax − zmin) → màu trên dải.");
            if (note.Length > 0) log.AppendLine("\n" + note);
            TxtLog3.Text = log.ToString();
        }
    }
}
