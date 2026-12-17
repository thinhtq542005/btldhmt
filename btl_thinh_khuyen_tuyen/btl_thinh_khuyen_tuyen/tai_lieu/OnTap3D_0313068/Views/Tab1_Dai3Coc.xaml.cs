// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Tab 1 – Đài 3 cọc
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using OnTap3D_0313068.Models;

namespace OnTap3D_0313068.Views;

public partial class Tab1_Dai3Coc : UserControl
{
    const double MM = 0.001;

    public Tab1_Dai3Coc() => InitializeComponent();

    private void Draw_Click(object sender, RoutedEventArgs e)
    {
        ErrText.Text = "";
        try
        {
            var m = new Bai1Model
            {
                D   = double.Parse(TbD.Text),
                S   = double.Parse(TbS.Text),
                C   = double.Parse(TbC.Text),
                Hd  = double.Parse(TbHd.Text),
                Lp  = double.Parse(TbLp.Text),
            };

            string err = m.Validate();
            if (err != null) { ErrText.Text = "LỖI: " + err; return; }

            var scene = BuildScene(m);
            double cx = 0, cy = 0, cz = m.Hd * MM / 2;
            double dist = Math.Max(m.S, m.Hd) * MM * 3;
            Vp.ResetCamera(new Point3D(cx, cy, cz), dist);
            Vp.SetScene(scene);

            ShowStats(m);
        }
        catch (Exception ex) { ErrText.Text = "LỖI: " + ex.Message; }
    }

    Model3DGroup BuildScene(Bai1Model m)
    {
        var scene = new Model3DGroup();
        scene.Children.Add(SceneHelpers.Lights());
        scene.Children.Add(SceneHelpers.Axes(1.0));

        int triCount = 0;

        // ── Bê tông lót (nâng cao) ───────────────────────────────────────────
        if (ChkLean.IsChecked == true)
        {
            var leanPts = Bai1Model.HexVertices(m.S, m.C + m.LeanExt);
            double lz0 = -(m.LeanT) * MM;
            double lz1 = 0;
            var leanMesh = BuildHexPrism(leanPts, lz0, lz1);
            triCount += leanMesh.TriangleIndices.Count / 3;
            scene.Children.Add(SceneHelpers.Geo(leanMesh, Color.FromRgb(200, 190, 170)));
        }

        // ── Thân đài ─────────────────────────────────────────────────────────
        var pts = m.GetHexVertices();
        double z0 = 0, z1 = m.Hd * MM;
        var daiMesh = BuildHexPrism(pts, z0, z1);
        triCount += daiMesh.TriangleIndices.Count / 3;
        scene.Children.Add(SceneHelpers.Geo(daiMesh, Color.FromRgb(180, 170, 155)));

        // ── Ba cọc ───────────────────────────────────────────────────────────
        double r = m.D / 2 * MM;
        double zPile0 = -m.Lp * MM, zPile1 = 0;
        var piles = new[] { m.PileA, m.PileB, m.PileC };
        foreach (var p in piles)
        {
            var pileMesh = SceneHelpers.BuildCylinder(p.X * MM, p.Y * MM, r, zPile0, zPile1, 32);
            triCount += pileMesh.TriangleIndices.Count / 3;
            scene.Children.Add(SceneHelpers.Geo(pileMesh, Color.FromRgb(140, 130, 120)));
        }

        // ── Cổ cột (nâng cao) ────────────────────────────────────────────────
        if (ChkCC.IsChecked == true)
        {
            var ccMesh = SceneHelpers.BuildBoxCentered(new Point3D(0, 0, m.Hd * MM), m.Bc * MM, m.Hc * MM, m.Hcc * MM);
            triCount += ccMesh.TriangleIndices.Count / 3;
            scene.Children.Add(SceneHelpers.Geo(ccMesh, Color.FromRgb(160, 150, 140)));
        }

        return scene;
    }

    // Xây lăng trụ lục giác: pts là 6 đỉnh mặt bằng (mm), z0/z1 là cao độ (m)
    static MeshGeometry3D BuildHexPrism(System.Windows.Point[] pts, double z0, double z1)
    {
        int n = pts.Length;
        var mesh = new MeshGeometry3D();

        // Mặt bên: n tứ giác
        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            var p0 = new Point3D(pts[i].X * MM, pts[i].Y * MM, z0);
            var p1 = new Point3D(pts[j].X * MM, pts[j].Y * MM, z0);
            var p2 = new Point3D(pts[j].X * MM, pts[j].Y * MM, z1);
            var p3 = new Point3D(pts[i].X * MM, pts[i].Y * MM, z1);

            // pháp tuyến mặt bên
            var e1 = p1 - p0; var e2 = p3 - p0;
            var nv = Vector3D.CrossProduct(e1, e2); nv.Normalize();

            int s = mesh.Positions.Count;
            mesh.Positions.Add(p0); mesh.Normals.Add(nv);
            mesh.Positions.Add(p1); mesh.Normals.Add(nv);
            mesh.Positions.Add(p2); mesh.Normals.Add(nv);
            mesh.Positions.Add(p3); mesh.Normals.Add(nv);
            mesh.TriangleIndices.Add(s);   mesh.TriangleIndices.Add(s+1); mesh.TriangleIndices.Add(s+2);
            mesh.TriangleIndices.Add(s);   mesh.TriangleIndices.Add(s+2); mesh.TriangleIndices.Add(s+3);
        }

        // Mặt đáy và mặt trên (chia thành 4 tam giác từ đỉnh 0)
        AddHexCap(mesh, pts, z0, false);
        AddHexCap(mesh, pts, z1, true);

        return mesh;
    }

    static void AddHexCap(MeshGeometry3D mesh, System.Windows.Point[] pts, double z, bool up)
    {
        var nv = new Vector3D(0, 0, up ? 1 : -1);
        int start = mesh.Positions.Count;
        foreach (var p in pts)
        {
            mesh.Positions.Add(new Point3D(p.X * MM, p.Y * MM, z));
            mesh.Normals.Add(nv);
        }
        // Fan từ đỉnh 0
        for (int i = 1; i < pts.Length - 1; i++)
        {
            if (up)
            {
                mesh.TriangleIndices.Add(start);
                mesh.TriangleIndices.Add(start + i);
                mesh.TriangleIndices.Add(start + i + 1);
            }
            else
            {
                mesh.TriangleIndices.Add(start);
                mesh.TriangleIndices.Add(start + i + 1);
                mesh.TriangleIndices.Add(start + i);
            }
        }
    }

    void ShowStats(Bai1Model m)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Diện tích mặt bằng đài: {m.HexArea() * 1e-6:F4} m²");
        sb.AppendLine($"Thể tích đài:            {m.VolDai():F4} m³");
        sb.AppendLine($"Thể tích 3 cọc:          {3 * m.VolPile():F4} m³");
        sb.AppendLine($"Khối lượng bê tông:      {m.MassDai() + m.MassPiles():F3} t");
        StatsText.Text = sb.ToString();
    }
}
