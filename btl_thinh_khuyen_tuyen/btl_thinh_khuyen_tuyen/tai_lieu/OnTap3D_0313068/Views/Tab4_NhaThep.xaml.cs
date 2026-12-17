// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Tab 4 – Nhà khung thép tiết diện chữ I
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using OnTap3D_0313068.Models;

namespace OnTap3D_0313068.Views;

public partial class Tab4_NhaThep : UserControl
{
    const double MM = 0.001;

    public Tab4_NhaThep() => InitializeComponent();

    static double[] ParseSemi(string s) =>
        s.Split(';', StringSplitOptions.RemoveEmptyEntries)
         .Select(x => double.Parse(x.Trim().Replace(',', '.')))
         .ToArray();

    static ISection ParseSection(string s)
    {
        var v = ParseSemi(s);
        return new ISection { H = v[0], Bf = v[1], Tw = v[2], Tf = v[3] };
    }

    private void Draw_Click(object sender, RoutedEventArgs e)
    {
        ErrText.Text = "";
        try
        {
            var m = new Bai4Model
            {
                SpansX  = ParseSemi(TbSpansX.Text),
                SpansY  = ParseSemi(TbSpansY.Text),
                Storeys = ParseSemi(TbStoreys.Text),
                Column  = ParseSection(TbCol.Text),
                Main    = ParseSection(TbMain.Text),
                Second  = ParseSection(TbSecond.Text),
                HasBasePlate = ChkPlate.IsChecked == true,
                HasBrace     = ChkBrace.IsChecked == true,
            };

            if (ChkPlate.IsChecked == true)
            {
                var pv = ParseSemi(TbPlate.Text);
                m.PlateX = pv[0]; m.PlateY = pv[1]; m.PlateT = pv[2];
            }
            if (ChkBrace.IsChecked == true)
                m.RodD = double.Parse(TbRodD.Text);

            BuildScene(m);
        }
        catch (Exception ex) { ErrText.Text = "LỖI: " + ex.Message; }
    }

    void BuildScene(Bai4Model m)
    {
        double[] xs = m.XCoords();
        double[] ys = m.YCoords();
        double[] zs = m.FloorZ();

        var scene = new Model3DGroup();
        scene.Children.Add(SceneHelpers.Lights());
        scene.Children.Add(SceneHelpers.Axes(1.0));

        Color steelColor = Color.FromRgb(170, 180, 190);
        Color plateColor = Color.FromRgb(100, 110, 120);
        Color braceColor = Color.FromRgb(220, 180, 100);

        int nCol = 0, nMain = 0, nSec = 0, nBrace = 0;
        double lenCol = 0, lenMain = 0, lenSec = 0, lenBrace = 0;

        double totalH = zs[zs.Length - 1] * MM;

        // ── CỘT (liền từ z=0 đến mái, bụng song song Y) ─────────────────────
        // Hướng "lên" của tiết diện cột: Y (vì h theo Y)
        var colUp = new Vector3D(0, 1, 0);
        var colProfile = ScaleProfile(m.Column.Profile(), MM);

        for (int j = 0; j < ys.Length; j++)
        {
            for (int i = 0; i < xs.Length; i++)
            {
                var p0 = new Point3D(xs[i] * MM, ys[j] * MM, 0);
                var p1 = new Point3D(xs[i] * MM, ys[j] * MM, totalH);
                var mesh = SceneHelpers.ExtrudeProfile(colProfile, p0, p1, colUp);
                scene.Children.Add(SceneHelpers.Geo(mesh, steelColor));
                nCol++; lenCol += totalH;

                // Bản đế (nâng cao)
                if (m.HasBasePlate)
                {
                    double px = m.PlateX * MM, py = m.PlateY * MM, pt = m.PlateT * MM;
                    var plateMesh = SceneHelpers.BuildBox(
                        new Point3D(xs[i] * MM - px / 2, ys[j] * MM - py / 2, -pt),
                        new Point3D(xs[i] * MM + px / 2, ys[j] * MM + py / 2, 0));
                    scene.Children.Add(SceneHelpers.Geo(plateMesh, plateColor));
                }
            }
        }

        // ── DẦM CHÍNH DC (phương Y) ───────────────────────────────────────────
        // h theo Z, mặt trên cánh trên tại cao độ tầng; bụng dọc theo Y
        var mainUp = new Vector3D(0, 0, 1);  // "lên" = Z → h theo Z
        var mainProfile = ScaleProfile(m.Main.Profile(), MM);

        for (int k = 0; k < m.Storeys.Length; k++)
        {
            double zk = zs[k + 1] * MM;
            // Tâm bụng dầm tại z = zk - H/2 (mặt trên tại zk)
            double zCenter = zk - m.Main.H / 2 * MM;

            for (int i = 0; i < xs.Length; i++)
            {
                double cx = xs[i] * MM;
                for (int j = 0; j < ys.Length - 1; j++)
                {
                    // Từ mặt cánh cột đến mặt cánh cột kế
                    double yStart = ys[j]   * MM + m.Column.H / 2 * MM;
                    double yEnd   = ys[j+1] * MM - m.Column.H / 2 * MM;
                    if (yEnd <= yStart) continue;

                    var p0 = new Point3D(cx, yStart, zCenter);
                    var p1 = new Point3D(cx, yEnd,   zCenter);
                    var mesh = SceneHelpers.ExtrudeProfile(mainProfile, p0, p1, mainUp);
                    scene.Children.Add(SceneHelpers.Geo(mesh, steelColor));
                    nMain++; lenMain += yEnd - yStart;
                }
            }
        }

        // ── DẦM PHỤ DP (phương X) ────────────────────────────────────────────
        // h theo Z tương tự DC; bụng dọc theo X
        var secProfile = ScaleProfile(m.Second.Profile(), MM);
        var secUp = new Vector3D(0, 0, 1);

        for (int k = 0; k < m.Storeys.Length; k++)
        {
            double zk = zs[k + 1] * MM;
            double zCenter = zk - m.Second.H / 2 * MM;

            for (int j = 0; j < ys.Length; j++)
            {
                double cy = ys[j] * MM;
                for (int i = 0; i < xs.Length - 1; i++)
                {
                    double xStart = xs[i]   * MM + m.Column.Bf / 2 * MM;
                    double xEnd   = xs[i+1] * MM - m.Column.Bf / 2 * MM;
                    if (xEnd <= xStart) continue;

                    var p0 = new Point3D(xStart, cy, zCenter);
                    var p1 = new Point3D(xEnd,   cy, zCenter);
                    var mesh = SceneHelpers.ExtrudeProfile(secProfile, p0, p1, secUp);
                    scene.Children.Add(SceneHelpers.Geo(mesh, Color.FromRgb(150, 160, 170)));
                    nSec++; lenSec += xEnd - xStart;
                }
            }
        }

        // ── GIẰNG CHÉO (nâng cao) ────────────────────────────────────────────
        if (m.HasBrace)
        {
            double r = m.RodD / 2 * MM;
            // Khoang biên: i=0 (trục 1-2) và i=xs.Length-2 (trục 4-5)
            int[] braceX = { 0, xs.Length - 2 };
            // Trục A (j=0) và trục C (j=ys.Length-1)
            int[] braceY = { 0, ys.Length - 1 };

            foreach (int bi in braceX)
            {
                foreach (int bj in braceY)
                {
                    for (int k = 0; k < m.Storeys.Length; k++)
                    {
                        double x0 = xs[bi]   * MM, x1 = xs[bi+1] * MM;
                        double cy = ys[bj] * MM;
                        double zBot = zs[k]   * MM;
                        double zTop = zs[k+1] * MM;

                        // Giằng chéo 1: (x0,cy,zBot) → (x1,cy,zTop)
                        var bMesh1 = SceneHelpers.BuildCylinder(0, 0, r, 0,
                            Math.Sqrt((x1-x0)*(x1-x0) + (zTop-zBot)*(zTop-zBot)), 12);
                        // Dùng Transform để xoay & đặt vị trí
                        var g1 = SceneHelpers.Geo(bMesh1, braceColor);
                        g1.Transform = BraceTransform(new Point3D(x0, cy, zBot), new Point3D(x1, cy, zTop));
                        scene.Children.Add(g1);

                        // Giằng chéo 2: (x1,cy,zBot) → (x0,cy,zTop)
                        var bMesh2 = SceneHelpers.BuildCylinder(0, 0, r, 0,
                            Math.Sqrt((x1-x0)*(x1-x0) + (zTop-zBot)*(zTop-zBot)), 12);
                        var g2 = SceneHelpers.Geo(bMesh2, braceColor);
                        g2.Transform = BraceTransform(new Point3D(x1, cy, zBot), new Point3D(x0, cy, zTop));
                        scene.Children.Add(g2);

                        nBrace += 2;
                        lenBrace += 2 * Math.Sqrt((x1-x0)*(x1-x0) + (zTop-zBot)*(zTop-zBot));
                    }
                }
            }
        }

        double midX = xs[xs.Length - 1] / 2 * MM;
        double midY = ys[ys.Length - 1] / 2 * MM;
        double dist = Math.Max(xs[xs.Length-1], Math.Max(ys[ys.Length-1], zs[zs.Length-1])) * MM * 1.8;
        Vp.ResetCamera(new Point3D(midX, midY, totalH / 2), dist);
        Vp.SetScene(scene);

        // Thống kê
        var sb = new StringBuilder();
        sb.AppendLine($"Cột C:   {nCol} cái, dài={lenCol:F1}m");
        sb.AppendLine($"  kg/m={m.Column.KgPerM:F2}, M={lenCol*m.Column.KgPerM/1000:F3}t");
        sb.AppendLine($"DC:      {nMain} cái, dài={lenMain:F1}m");
        sb.AppendLine($"  kg/m={m.Main.KgPerM:F2}, M={lenMain*m.Main.KgPerM/1000:F3}t");
        sb.AppendLine($"DP:      {nSec} cái, dài={lenSec:F1}m");
        sb.AppendLine($"  kg/m={m.Second.KgPerM:F2}, M={lenSec*m.Second.KgPerM/1000:F3}t");
        if (m.HasBrace)
            sb.AppendLine($"Giằng:   {nBrace} cái, dài={lenBrace:F1}m");
        double totalMass = (lenCol*m.Column.KgPerM + lenMain*m.Main.KgPerM + lenSec*m.Second.KgPerM) / 1000;
        sb.AppendLine($"Tổng khối lượng thép: {totalMass:F3} t");
        StatsText.Text = sb.ToString();
    }

    // Scale profile từ mm sang m
    static System.Windows.Point[] ScaleProfile(System.Windows.Point[] pts, double scale) =>
        pts.Select(p => new System.Windows.Point(p.X * scale, p.Y * scale)).ToArray();

    // Transform để đặt hình trụ dọc đoạn thẳng p0→p1
    static Transform3D BraceTransform(Point3D p0, Point3D p1)
    {
        var dir = p1 - p0; dir.Normalize();
        // Hình trụ BuildCylinder kéo theo Z; cần xoay Z → dir
        var zAxis = new Vector3D(0, 0, 1);
        var axis  = Vector3D.CrossProduct(zAxis, dir);
        double angle = Math.Acos(Vector3D.DotProduct(zAxis, dir)) * 180 / Math.PI;

        var tg = new Transform3DGroup();
        if (axis.Length > 1e-6)
            tg.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(axis, angle)));
        tg.Children.Add(new TranslateTransform3D(p0.X, p0.Y, p0.Z));
        return tg;
    }
}
