// Họ tên: Tú Quang Thịnh  |  MSSV: 0313068  |  Lớp: 69TH23
// Tab 3 – Nhà khung BTCT
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using OnTap3D_0313068.Models;

namespace OnTap3D_0313068.Views;

public partial class Tab3_NhaBTCT : UserControl
{
    const double MM = 0.001;

    // Lưu lại model và các group để ẩn/hiện
    private Model3DGroup _sceneRoot;
    private Model3DGroup _grpCol, _grpBeam, _grpSlab;
    private Bai3Model _lastModel;

    public Tab3_NhaBTCT() => InitializeComponent();

    static double[] ParseSemicolon(string s) =>
        s.Split(';', StringSplitOptions.RemoveEmptyEntries)
         .Select(x => double.Parse(x.Trim()))
         .ToArray();

    private void Draw_Click(object sender, RoutedEventArgs e)
    {
        ErrText.Text = "";
        try
        {
            var m = new Bai3Model
            {
                SpansX  = ParseSemicolon(TbSpansX.Text),
                SpansY  = ParseSemicolon(TbSpansY.Text),
                Storeys = ParseSemicolon(TbStoreys.Text),
                Bc = double.Parse(TbCbc.Text),
                Hc = double.Parse(TbChc.Text),
                B1 = double.Parse(TbD1b.Text),
                H1 = double.Parse(TbD1h.Text),
                B2 = double.Parse(TbD2b.Text),
                H2 = double.Parse(TbD2h.Text),
                Ts = double.Parse(TbTs.Text),
                Dc = double.Parse(TbDc.Text),
                RoundCol = ChkRnd.IsChecked == true,
            };

            if (m.SpansX.Length == 0 || m.SpansY.Length == 0 || m.Storeys.Length == 0)
            { ErrText.Text = "LỖI: cần ít nhất 1 nhịp và 1 tầng"; return; }

            _lastModel = m;
            RebuildScene(m);
        }
        catch (Exception ex) { ErrText.Text = "LỖI: " + ex.Message; }
    }

    private void Visibility_Click(object sender, RoutedEventArgs e)
    {
        if (_sceneRoot == null) return;
        ApplyVisibility();
    }

    void ApplyVisibility()
    {
        void SetVis(Model3DGroup g, bool vis)
        {
            if (g == null) return;
            // WPF không có Visible/Hidden trực tiếp trên Model3D,
            // dùng Transform Scale(0) để ẩn, Scale(1) để hiện
            g.Transform = vis ? Transform3D.Identity : new ScaleTransform3D(0, 0, 0);
        }
        SetVis(_grpCol,  ChkCol.IsChecked  == true);
        SetVis(_grpBeam, ChkBeam.IsChecked == true);
        SetVis(_grpSlab, ChkSlab.IsChecked == true);
    }

    void RebuildScene(Bai3Model m)
    {
        double[] xs = m.XCoords();
        double[] ys = m.YCoords();
        double[] zs = m.FloorZ();

        _grpCol  = new Model3DGroup();
        _grpBeam = new Model3DGroup();
        _grpSlab = new Model3DGroup();

        int nCol = 0, nD1 = 0, nD2 = 0;
        double lenD1 = 0, lenD2 = 0, lenCol = 0;
        double volCol = 0, volD1 = 0, volD2 = 0, volSlab = 0;

        Color colColor  = Color.FromRgb(130, 130, 130);
        Color beamColor = Color.FromRgb(230, 150, 100);
        Color slabColor = Color.FromRgb(144, 200, 144);

        // Xác định các cột tròn (nâng cao): tại B-2 và B-3 (j=1, i=1 và i=2)
        // Trục B = j=1, trục 2 = i=1, trục 3 = i=2
        bool IsRoundColPos(int i, int j) =>
            m.RoundCol && j == 1 && (i == 1 || i == 2);

        // ── CỘT ──────────────────────────────────────────────────────────────
        for (int k = 0; k < m.Storeys.Length; k++)
        {
            double zBot = zs[k] * MM;
            double zTop = (zs[k + 1] - m.Ts) * MM;
            double colH = zTop - zBot;

            for (int j = 0; j < ys.Length; j++)
            {
                for (int i = 0; i < xs.Length; i++)
                {
                    double cx = xs[i] * MM, cy = ys[j] * MM;
                    MeshGeometry3D mesh;

                    if (IsRoundColPos(i, j))
                    {
                        double r = m.Dc / 2 * MM;
                        mesh = SceneHelpers.BuildCylinder(cx, cy, r, zBot, zTop, 32);
                    }
                    else
                    {
                        mesh = SceneHelpers.BuildBox(
                            new Point3D(cx - m.Bc / 2 * MM, cy - m.Hc / 2 * MM, zBot),
                            new Point3D(cx + m.Bc / 2 * MM, cy + m.Hc / 2 * MM, zTop));
                    }

                    _grpCol.Children.Add(SceneHelpers.Geo(mesh, colColor));
                    nCol++;
                    lenCol += colH;
                    volCol += IsRoundColPos(i, j)
                        ? Math.PI * (m.Dc / 2 * MM) * (m.Dc / 2 * MM) * colH
                        : m.Bc * MM * m.Hc * MM * colH;
                }
            }
        }

        // ── DẦM D1 (phương Y) ────────────────────────────────────────────────
        for (int k = 0; k < m.Storeys.Length; k++)
        {
            double zTop = (zs[k + 1] - m.Ts) * MM;
            double zBot = zTop - (m.H1 - m.Ts) * MM;

            for (int i = 0; i < xs.Length; i++)
            {
                double cx = xs[i] * MM;
                for (int j = 0; j < ys.Length - 1; j++)
                {
                    // Dầm bắt đầu tại mặt cột, kết thúc tại mặt cột kế
                    double yStart = (ys[j]   + (IsRoundColPos(i, j)   ? m.Dc / 2 : m.Hc / 2)) * MM;
                    double yEnd   = (ys[j+1] - (IsRoundColPos(i, j+1) ? m.Dc / 2 : m.Hc / 2)) * MM;
                    if (yEnd <= yStart) continue;

                    var mesh = SceneHelpers.BuildBox(
                        new Point3D(cx - m.B1 / 2 * MM, yStart, zBot),
                        new Point3D(cx + m.B1 / 2 * MM, yEnd,   zTop));
                    _grpBeam.Children.Add(SceneHelpers.Geo(mesh, beamColor));
                    nD1++;
                    double len = yEnd - yStart;
                    lenD1 += len;
                    volD1 += m.B1 * MM * (m.H1 - m.Ts) * MM * len;
                }
            }
        }

        // ── DẦM D2 (phương X) ────────────────────────────────────────────────
        for (int k = 0; k < m.Storeys.Length; k++)
        {
            double zTop = (zs[k + 1] - m.Ts) * MM;
            double zBot = zTop - (m.H2 - m.Ts) * MM;

            for (int j = 0; j < ys.Length; j++)
            {
                double cy = ys[j] * MM;
                for (int i = 0; i < xs.Length - 1; i++)
                {
                    double xStart = (xs[i]   + m.Bc / 2) * MM;
                    double xEnd   = (xs[i+1] - m.Bc / 2) * MM;
                    if (xEnd <= xStart) continue;

                    var mesh = SceneHelpers.BuildBox(
                        new Point3D(xStart, cy - m.B2 / 2 * MM, zBot),
                        new Point3D(xEnd,   cy + m.B2 / 2 * MM, zTop));
                    _grpBeam.Children.Add(SceneHelpers.Geo(mesh, Color.FromRgb(200, 130, 80)));
                    nD2++;
                    double len = xEnd - xStart;
                    lenD2 += len;
                    volD2 += m.B2 * MM * (m.H2 - m.Ts) * MM * len;
                }
            }
        }

        // ── SÀN ──────────────────────────────────────────────────────────────
        for (int k = 0; k < m.Storeys.Length; k++)
        {
            double zTop = zs[k + 1] * MM;
            double zBot = zTop - m.Ts * MM;

            double xMin = (xs[0]           - m.Bc / 2) * MM;
            double xMax = (xs[xs.Length-1] + m.Bc / 2) * MM;
            double yMin = (ys[0]           - m.Hc / 2) * MM;
            double yMax = (ys[ys.Length-1] + m.Hc / 2) * MM;

            var mesh = SceneHelpers.BuildBox(new Point3D(xMin, yMin, zBot), new Point3D(xMax, yMax, zTop));
            _grpSlab.Children.Add(SceneHelpers.Geo(mesh, slabColor));

            double w = xMax - xMin, d = yMax - yMin;
            volSlab += w * d * m.Ts * MM;
        }

        // ── Ghép scene ───────────────────────────────────────────────────────
        _sceneRoot = new Model3DGroup();
        _sceneRoot.Children.Add(SceneHelpers.Lights());
        _sceneRoot.Children.Add(SceneHelpers.Axes(1.0));
        _sceneRoot.Children.Add(_grpCol);
        _sceneRoot.Children.Add(_grpBeam);
        _sceneRoot.Children.Add(_grpSlab);

        ApplyVisibility();

        double totalH = zs[zs.Length - 1] * MM;
        double midX = xs[xs.Length - 1] / 2 * MM;
        double midY = ys[ys.Length - 1] / 2 * MM;
        double dist = Math.Max(xs[xs.Length-1], Math.Max(ys[ys.Length-1], zs[zs.Length-1])) * MM * 1.8;
        Vp.ResetCamera(new Point3D(midX, midY, totalH / 2), dist);
        Vp.SetScene(_sceneRoot);

        // Thống kê
        double totalVol = volCol + volD1 + volD2 + volSlab;
        var sb = new StringBuilder();
        sb.AppendLine($"Cột C1:  {nCol} cái, dài={lenCol:F2}m, V={volCol:F3}m³");
        sb.AppendLine($"Dầm D1: {nD1} cái, dài={lenD1:F2}m, V={volD1:F3}m³");
        sb.AppendLine($"Dầm D2: {nD2} cái, dài={lenD2:F2}m, V={volD2:F3}m³");
        sb.AppendLine($"Sàn:     {m.Storeys.Length} tấm, V={volSlab:F3}m³");
        sb.AppendLine($"Tổng V bê tông: {totalVol:F3} m³");
        sb.AppendLine($"Khối lượng:    {totalVol * 2500 / 1000:F3} t");
        StatsText.Text = sb.ToString();
    }
}
