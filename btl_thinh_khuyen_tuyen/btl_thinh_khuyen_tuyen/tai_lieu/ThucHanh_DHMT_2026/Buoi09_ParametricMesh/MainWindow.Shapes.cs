// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : MainWindow.Shapes.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Tab 2 – ParametricMesh: chọn lớp con của Shape3D, đổi số phân đoạn, cạnh mềm / cứng; đếm đỉnh, tam giác.
    /// Mọi khối gọi chung CreateMesh() của lớp cơ sở – ví dụ đa hình (polymorphism).
    /// </summary>
    public partial class MainWindow
    {
        private Model3DGroup _dyn2 = null!;
        private OrbitController _orbit2 = null!;

        private void InitShapes()
        {
            _dyn2 = CreateScene(View2, 2.5);
            _orbit2 = new OrbitController(View2, Overlay2, new Point3D(0, 0, 0.8), 9);
        }

        private void Shape_Changed(object sender, RoutedEventArgs e) { if (_ready) RebuildShape(); }

        private Shape3D CurrentShape()
        {
            int seg = (int)SegS.Value;
            bool smooth = ChkSmooth.IsChecked == true;
            Shape3D s = CmbShape.SelectedIndex switch
            {
                0 => new BoxShape { Sx = 2, Sy = 1.5, Sz = 1.2 },
                2 => new ConeShape { R = 1, H = 2.4 },
                3 => new SphereShape { R = 1.4, Stacks = (int)StackS.Value },
                4 => new SlabShape { Lx = 6, Ly = 4.5, Z = 0, T = 0.15 },
                _ => new CylinderShape { R = 0.8, H = 3 }
            };
            s.Segments = seg;
            s.Smooth = smooth;
            return s;
        }

        private void RebuildShape()
        {
            _dyn2.Children.Clear();
            Shape3D shape = CurrentShape();
            MeshGeometry3D mesh = shape.CreateMesh();

            bool slab = shape is SlabShape;
            _orbit2.Target = slab ? new Point3D(3, 2.25, 0) : shape is SphereShape or BoxShape ? new Point3D(0, 0, 0) : new Point3D(0, 0, 1.2);
            _orbit2.Dist = slab ? 13 : 8;
            _orbit2.Update();

            Material front = ChkTex2.IsChecked == true ? SceneKit.Checker() : SceneKit.Solid(SceneKit.Body);
            Material? back = ChkBack2.IsChecked == true ? SceneKit.Solid(SceneKit.Back) : null;
            AddMesh(_dyn2, mesh, front, back, ChkWire2.IsChecked == true, ChkNormals2.IsChecked == true, slab ? 5 : 2.5, out string note);

            var log = new StringBuilder();
            log.AppendLine(shape.Describe(mesh));
            log.AppendLine($"Lớp: {shape.GetType().Name} : {shape.GetType().BaseType!.Name}");
            log.AppendLine($"Tam giác sai chiều cuốn: {MeshBuilder.CountWindingMismatch(mesh)}");
            log.AppendLine($"Số cạnh (khung dây): {MeshBuilder.UniqueEdges(mesh).Count}");
            log.AppendLine();
            int n = (int)SegS.Value, m = (int)StackS.Value;
            log.AppendLine("Công thức đếm (n = Segments, m = Stacks):");
            switch (shape)
            {
                case ConeShape:
                    log.AppendLine(" mềm : thân 2(n+1), đáy n+2 → 3n + 4 đỉnh;  2n tam giác");
                    log.AppendLine(" cứng: thân 3n, đáy n+2 → 4n + 2 đỉnh;  2n tam giác");
                    break;
                case CylinderShape:
                    log.AppendLine(" mềm : thân 2(n+1), 2 nắp 2(n+2) → 4n + 6 đỉnh");
                    log.AppendLine(" cứng: thân 4n, 2 nắp 2(n+2) → 6n + 4 đỉnh");
                    log.AppendLine(" tam giác: thân 2n + nắp 2n = 4n");
                    break;
                case SphereShape:
                    log.AppendLine(" mềm : (n+1)(m+1) đỉnh;  2n(m−1) tam giác");
                    log.AppendLine(" cứng: 3 × số tam giác đỉnh");
                    break;
                case BoxShape:
                    log.AppendLine(" cứng: 6 mặt × 4 = 24 đỉnh;  mềm: 8 đỉnh;  luôn 12 tam giác");
                    break;
                case SlabShape:
                    log.AppendLine(" 6 mặt × 4 = 24 đỉnh, 12 tam giác; UV theo mét / 0,6 m");
                    break;
            }
            log.AppendLine($" (n = {n}, m = {m})");
            if (note.Length > 0) log.AppendLine("\n" + note);
            log.AppendLine("\nCạnh mềm: đỉnh dùng chung, pháp tuyến đỉnh thay đổi\nliên tục → bóng mịn. Cạnh cứng: tách đỉnh, mỗi mặt\nmột pháp tuyến → thấy rõ cạnh.");
            TxtLog2.Text = log.ToString();
            Hud2.Text = $"{mesh.Positions.Count} đỉnh · {mesh.TriangleIndices.Count / 3} tam giác";
        }
    }
}
