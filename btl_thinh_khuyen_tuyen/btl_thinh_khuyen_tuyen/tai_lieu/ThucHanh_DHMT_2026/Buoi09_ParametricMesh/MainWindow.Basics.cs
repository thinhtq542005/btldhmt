// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : MainWindow.Basics.cs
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
    /// Tab 1 – GraphicsBasics3D: nhập trực tiếp 4 thuộc tính của MeshGeometry3D, xem kết quả và kiểm tra lưới:
    /// số lượng có khớp không, chỉ số có vượt phạm vi không, pháp tuyến mặt (tích có hướng) có cùng chiều pháp tuyến đỉnh không.
    /// </summary>
    public partial class MainWindow
    {
        private Model3DGroup _dyn1 = null!;

        private void InitBasics()
        {
            _dyn1 = CreateScene(View1, 3);
            _ = new OrbitController(View1, Overlay1, new Point3D(1, 1, 0.5), 9);
            SampleQuad_Click(this, new RoutedEventArgs());
        }

        private void SampleTriangle_Click(object sender, RoutedEventArgs e)
        {
            TxtPositions.Text = "0,0,0  2,0,0  0,2,0";
            TxtIndices.Text = "0 1 2";
            TxtNormals.Text = "0,0,1  0,0,1  0,0,1";
            TxtUV.Text = "0,1  1,1  0,0";
            RebuildBasics();
        }

        private void SampleQuad_Click(object sender, RoutedEventArgs e)
        {
            TxtPositions.Text = "0,0,0  2,0,0  2,2,0  0,2,0";
            TxtIndices.Text = "0 1 2  0 2 3";
            TxtNormals.Text = "0,0,1  0,0,1  0,0,1  0,0,1";
            TxtUV.Text = "0,1  1,1  1,0  0,0";
            RebuildBasics();
        }

        private void SampleBox8_Click(object sender, RoutedEventArgs e)
        {
            // Hộp 2 × 2 × 2 dùng chung 8 đỉnh (chỉ số i + 2j + 4k); bỏ trống Normals để WPF tự tính → hộp bị "mềm"
            TxtPositions.Text = "0,0,0 2,0,0 0,2,0 2,2,0 0,0,2 2,0,2 0,2,2 2,2,2";
            TxtIndices.Text = "1 3 7 1 7 5  2 0 4 2 4 6  3 2 6 3 6 7  0 1 5 0 5 4  4 5 7 4 7 6  2 3 1 2 1 0";
            TxtNormals.Text = "";
            TxtUV.Text = "";
            RebuildBasics();
        }

        private void ApplyBasics_Click(object sender, RoutedEventArgs e) => RebuildBasics();
        private void Basics_Changed(object sender, RoutedEventArgs e) { if (_ready) RebuildBasics(); }

        /// <summary>Đổi chỗ đỉnh thứ 2 và thứ 3 của mọi tam giác → đảo chiều cuốn (CCW ↔ CW).</summary>
        private void FlipWinding_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var idx = Int32Collection.Parse(Clean(TxtIndices.Text));
                var sb = new StringBuilder();
                for (int t = 0; t + 2 < idx.Count; t += 3)
                    sb.Append($"{idx[t]} {idx[t + 2]} {idx[t + 1]}  ");
                TxtIndices.Text = sb.ToString().TrimEnd();
                RebuildBasics();
            }
            catch (FormatException) { TxtLog1.Text = "TriangleIndices không đọc được."; }
        }

        /// <summary>Cho phép xuống dòng, dấu chấm phẩy trong ô nhập; WPF Parse cần dấu cách hoặc dấu phẩy.</summary>
        private static string Clean(string s) => s.Replace(';', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim();

        private void RebuildBasics()
        {
            if (!_ready) return;
            _dyn1.Children.Clear();
            var log = new StringBuilder();
            var mesh = new MeshGeometry3D();
            try
            {
                mesh.Positions = Point3DCollection.Parse(Clean(TxtPositions.Text));
                mesh.TriangleIndices = Int32Collection.Parse(Clean(TxtIndices.Text));
                if (Clean(TxtNormals.Text).Length > 0) mesh.Normals = Vector3DCollection.Parse(Clean(TxtNormals.Text));
                if (Clean(TxtUV.Text).Length > 0) mesh.TextureCoordinates = PointCollection.Parse(Clean(TxtUV.Text));
            }
            catch (Exception ex) when (ex is FormatException or InvalidOperationException)
            {
                TxtLog1.Text = "Lỗi cú pháp: " + ex.Message + "\nMỗi điểm: x,y,z; các điểm cách nhau dấu cách.";
                return;
            }

            int nv = mesh.Positions.Count, ni = mesh.TriangleIndices.Count;
            log.AppendLine($"Positions          : {nv} đỉnh");
            log.AppendLine($"TriangleIndices    : {ni} số → {ni / 3} tam giác" + (ni % 3 != 0 ? "  ⚠ không chia hết cho 3" : ""));
            log.AppendLine($"Normals            : {mesh.Normals.Count}" + (mesh.Normals.Count == 0 ? " (WPF tự tính)" : mesh.Normals.Count != nv ? "  ⚠ phải bằng số đỉnh" : ""));
            log.AppendLine($"TextureCoordinates : {mesh.TextureCoordinates.Count}" + (mesh.TextureCoordinates.Count is > 0 and var c && c != nv ? "  ⚠ phải bằng số đỉnh" : ""));

            foreach (int i in mesh.TriangleIndices)
                if (i < 0 || i >= nv) { log.AppendLine($"⚠ Chỉ số {i} ngoài phạm vi 0..{nv - 1}"); TxtLog1.Text = log.ToString(); return; }

            log.AppendLine();
            log.AppendLine("Tam giác   pháp tuyến mặt (B−A)×(C−A)   diện tích   so với Normals");
            int bad = 0;
            for (int t = 0; t < ni / 3; t++)
            {
                Vector3D fn = MeshBuilder.FaceNormal(mesh, t);
                string cmp = "–";
                if (mesh.Normals.Count == nv)
                {
                    var vn = mesh.Normals[mesh.TriangleIndices[3 * t]] + mesh.Normals[mesh.TriangleIndices[3 * t + 1]] + mesh.Normals[mesh.TriangleIndices[3 * t + 2]];
                    double d = Vector3D.DotProduct(fn, vn);
                    cmp = d > 0 ? "cùng chiều" : d < 0 ? "NGƯỢC" : "suy biến";
                    if (d < 0) bad++;
                }
                log.AppendLine($"{t,3} ({mesh.TriangleIndices[3 * t]},{mesh.TriangleIndices[3 * t + 1]},{mesh.TriangleIndices[3 * t + 2]})  {Fmt(fn),-24} {fn.Length / 2,8:0.###}   {cmp}");
            }
            if (bad > 0)
                log.AppendLine($"\n⚠ {bad} tam giác có thứ tự đỉnh ngược với pháp tuyến:\n  mặt trước sẽ quay vào trong; thử bật BackMaterial đỏ.");
            log.AppendLine("\nQuy ước WPF: mặt TRƯỚC là mặt thấy các đỉnh theo\nthứ tự ngược chiều kim đồng hồ (CCW).\nMặt sau chỉ được vẽ khi có BackMaterial.");

            Material front = ChkTex1.IsChecked == true && mesh.TextureCoordinates.Count == nv ? SceneKit.Checker() : SceneKit.Solid(SceneKit.Body);
            Material? back = ChkBack1.IsChecked == true ? SceneKit.Solid(SceneKit.Back) : null;
            mesh.Freeze();
            AddMesh(_dyn1, mesh, front, back, ChkWire1.IsChecked == true, ChkNormals1.IsChecked == true, 2.5, out string note);
            if (note.Length > 0) log.AppendLine(note);
            TxtLog1.Text = log.ToString();
        }
    }
}
