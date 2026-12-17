// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Tab 2 – Cột, Dầm, Sàn
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using OnTap3D_0313068.Models;

namespace OnTap3D_0313068.Views;

public partial class Tab2_CauKien : UserControl
{
    const double MM = 0.001;

    public Tab2_CauKien() => InitializeComponent();

    // ── Hàm dựng hình hộp chung (dùng cho cột, dầm, sàn) ───────────────────
    static MeshGeometry3D BuildMemberBox(double x0, double y0, double z0,
                                          double x1, double y1, double z1)
        => SceneHelpers.BuildBox(new Point3D(x0, y0, z0), new Point3D(x1, y1, z1));

    // ════════════════════════════════════════════════════════════════════════
    // CỘT
    // ════════════════════════════════════════════════════════════════════════
    private void DrawCol_Click(object sender, RoutedEventArgs e)
    {
        ErrCol.Text = "";
        try
        {
            var m = new ColModel
            {
                Bc     = double.Parse(TbColBc.Text),
                Hc     = double.Parse(TbColHc.Text),
                Height = double.Parse(TbColH.Text),
            };
            string err = m.Validate();
            if (err != null) { ErrCol.Text = "LỖI: " + err; return; }

            // Cột: tâm tại O, chân tại z=0, đỉnh tại z=Height
            var mesh = BuildMemberBox(
                -m.Bc / 2 * MM, -m.Hc / 2 * MM, 0,
                 m.Bc / 2 * MM,  m.Hc / 2 * MM, m.Height * MM);

            var scene = new Model3DGroup();
            scene.Children.Add(SceneHelpers.Lights());
            scene.Children.Add(SceneHelpers.Axes(1.0));
            scene.Children.Add(SceneHelpers.Geo(mesh, Color.FromRgb(130, 130, 130)));

            double dist = Math.Max(Math.Max(m.Bc, m.Hc), m.Height) * MM * 2.5;
            VpCol.ResetCamera(new Point3D(0, 0, m.Height / 2 * MM), dist);
            VpCol.SetScene(scene);

            var sb = new StringBuilder();
            sb.AppendLine($"Kích thước: {m.Bc}×{m.Hc}×{m.Height} mm");
            sb.AppendLine($"Thể tích:   {m.Volume():F4} m³");
            sb.AppendLine($"Khối lượng: {m.Mass():F4} t");
            sb.AppendLine($"Số đỉnh:    24");
            sb.AppendLine($"Số tam giác: 12");
            StatsCol.Text = sb.ToString();
        }
        catch (Exception ex) { ErrCol.Text = "LỖI: " + ex.Message; }
    }

    // ════════════════════════════════════════════════════════════════════════
    // DẦM
    // ════════════════════════════════════════════════════════════════════════
    private void DrawBeam_Click(object sender, RoutedEventArgs e)
    {
        ErrBeam.Text = "";
        try
        {
            var m = new BeamModel
            {
                Bd   = double.Parse(TbBd.Text),
                Hd   = double.Parse(TbHd.Text),
                Span = double.Parse(TbSpan.Text),
            };
            string err = m.Validate();
            if (err != null) { ErrBeam.Text = "LỖI: " + err; return; }

            // Dầm: từ O theo X, tâm bụng trùng trục, đáy dầm tại z=0
            var mesh = BuildMemberBox(
                0,               -m.Bd / 2 * MM, 0,
                m.Span * MM,      m.Bd / 2 * MM, m.Hd * MM);

            var scene = new Model3DGroup();
            scene.Children.Add(SceneHelpers.Lights());
            scene.Children.Add(SceneHelpers.Axes(1.0));
            scene.Children.Add(SceneHelpers.Geo(mesh, Color.FromRgb(230, 150, 100)));

            double dist = Math.Max(m.Span, Math.Max(m.Bd, m.Hd)) * MM * 2;
            VpBeam.ResetCamera(new Point3D(m.Span / 2 * MM, 0, m.Hd / 2 * MM), dist);
            VpBeam.SetScene(scene);

            var sb = new StringBuilder();
            sb.AppendLine($"Kích thước: {m.Bd}×{m.Hd}×{m.Span} mm");
            sb.AppendLine($"Thể tích:   {m.Volume():F4} m³");
            sb.AppendLine($"Khối lượng: {m.Mass():F4} t");
            sb.AppendLine($"Số đỉnh:    24");
            sb.AppendLine($"Số tam giác: 12");
            StatsBeam.Text = sb.ToString();
        }
        catch (Exception ex) { ErrBeam.Text = "LỖI: " + ex.Message; }
    }

    // ════════════════════════════════════════════════════════════════════════
    // SÀN
    // ════════════════════════════════════════════════════════════════════════
    private void DrawSlab_Click(object sender, RoutedEventArgs e)
    {
        ErrSlab.Text = "";
        try
        {
            var m = new SlabModel
            {
                Lx      = double.Parse(TbLx.Text),
                Ly      = double.Parse(TbLy.Text),
                T       = double.Parse(TbTs.Text),
                HasHole = ChkHole.IsChecked == true,
                Ox      = double.Parse(TbOx.Text),
                Oy      = double.Parse(TbOy.Text),
                Ax      = double.Parse(TbAx.Text),
                Ay      = double.Parse(TbAy.Text),
            };
            string err = m.Validate();
            if (err != null) { ErrSlab.Text = "LỖI: " + err; return; }

            var scene = new Model3DGroup();
            scene.Children.Add(SceneHelpers.Lights());
            scene.Children.Add(SceneHelpers.Axes(1.0));

            int vtxCount, triCount;

            if (!m.HasHole)
            {
                // Sàn đặc: góc tại O, đáy tại z=0
                var mesh = BuildMemberBox(0, 0, 0, m.Lx * MM, m.Ly * MM, m.T * MM);
                scene.Children.Add(SceneHelpers.Geo(mesh, Color.FromRgb(144, 200, 144)));
                vtxCount = 24; triCount = 12;
            }
            else
            {
                // Sàn có lỗ: chia thành các hộp bao quanh lỗ
                var meshes = BuildSlabWithHole(m);
                foreach (var msh in meshes)
                    scene.Children.Add(SceneHelpers.Geo(msh, Color.FromRgb(144, 200, 144)));
                vtxCount = meshes.Sum(msh => msh.Positions.Count);
                triCount = meshes.Sum(msh => msh.TriangleIndices.Count / 3);
            }

            double dist = Math.Max(m.Lx, m.Ly) * MM * 2;
            VpSlab.ResetCamera(new Point3D(m.Lx / 2 * MM, m.Ly / 2 * MM, m.T * MM), dist);
            VpSlab.SetScene(scene);

            var sb = new StringBuilder();
            sb.AppendLine($"Kích thước: {m.Lx}×{m.Ly}×{m.T} mm");
            if (m.HasHole) sb.AppendLine($"Lỗ: {m.Ax}×{m.Ay} tại ({m.Ox},{m.Oy})");
            sb.AppendLine($"Thể tích:   {m.Volume():F4} m³");
            sb.AppendLine($"Khối lượng: {m.Mass():F4} t");
            sb.AppendLine($"Số đỉnh:    {vtxCount}");
            sb.AppendLine($"Số tam giác: {triCount}");
            StatsSlab.Text = sb.ToString();
        }
        catch (Exception ex) { ErrSlab.Text = "LỖI: " + ex.Message; }
    }

    // Sàn có lỗ: chia thành 4 dải hình chữ nhật xung quanh lỗ
    static List<MeshGeometry3D> BuildSlabWithHole(SlabModel m)
    {
        var list = new List<MeshGeometry3D>();
        double lx = m.Lx * MM, ly = m.Ly * MM, t = m.T * MM;
        double ox = m.Ox * MM, oy = m.Oy * MM;
        double ax = m.Ax * MM, ay = m.Ay * MM;

        // Dải dưới (y: 0 → oy)
        if (oy > 0)
            list.Add(BuildMemberBox(0, 0, 0, lx, oy, t));
        // Dải trên (y: oy+ay → ly)
        if (oy + ay < ly)
            list.Add(BuildMemberBox(0, oy + ay, 0, lx, ly, t));
        // Dải trái (x: 0 → ox, y: oy → oy+ay)
        if (ox > 0)
            list.Add(BuildMemberBox(0, oy, 0, ox, oy + ay, t));
        // Dải phải (x: ox+ax → lx, y: oy → oy+ay)
        if (ox + ax < lx)
            list.Add(BuildMemberBox(ox + ax, oy, 0, lx, oy + ay, t));
        return list;
    }
}
