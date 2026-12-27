// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề F: xuất bản vẽ mặt cắt 2D & mặt đứng sang định dạng DXF chuẩn AutoCAD R12 AC1009 nhiều Layer không cần thư viện ngoài), đã kiểm chứng bằng Khuyen.Tests/TopicCFTests.cs.
using System.Globalization;
using System.Text;

namespace Khuyen.Core.Section2D;

/// <summary>Xuất bản vẽ 2D (Mặt cắt z_cut hoặc Mặt đứng Elevation) sang tệp văn bản .DXF chuẩn R12 (AC1009) mở trực tiếp trong AutoCAD.</summary>
public static class DxfExporter
{
    private static string F(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);

    /// <summary>Xuất bản vẽ mặt cắt ngang 2D (gồm đủ Layer: GRID, VISIBLE_LINES, HATCH, CUT_LINES, LABELS).</summary>
    public static string ExportSectionPlan(SectionDrawing2D drawing, GridSystem grid)
    {
        var sb = new StringBuilder();
        WriteHeader(sb);
        WriteLayers(sb);
        sb.AppendLine("0\nSECTION\n2\nENTITIES");

        // 1. Lưới trục
        double gx0 = (grid.X.Count > 0 ? grid.X.Min() : drawing.MinX) - 1.5;
        double gx1 = (grid.X.Count > 0 ? grid.X.Max() : drawing.MaxX) + 1.5;
        double gy0 = (grid.Y.Count > 0 ? grid.Y.Min() : drawing.MinY) - 1.5;
        double gy1 = (grid.Y.Count > 0 ? grid.Y.Max() : drawing.MaxY) + 1.5;

        for (int i = 0; i < grid.X.Count; i++)
        {
            double x = grid.X[i];
            WriteLine(sb, "GRID", x, gy0, x, gy1);
            WriteText(sb, "LABELS", x - 0.15, gy1 + 0.35, 0.35, GridSystem.XLabel(i));
        }
        for (int j = 0; j < grid.Y.Count; j++)
        {
            double y = grid.Y[j];
            WriteLine(sb, "GRID", gx0, y, gx1, y);
            WriteText(sb, "LABELS", gx0 - 0.55, y - 0.15, 0.35, GridSystem.YLabel(j));
        }

        // 2. Nét thấy mảnh phía dưới mặt cắt
        foreach (ProjectedElement2D item in drawing.VisibleBelow)
            foreach (P2[] poly in item.Outlines)
                WriteClosedPolyline(sb, "VISIBLE_LINES", poly);

        // 3. Ký hiệu vật liệu (Hatch)
        foreach (CutElement2D item in drawing.CutItems)
            foreach (Segment2D seg in item.HatchLines)
                WriteLine(sb, "HATCH", seg.A.X, seg.A.Y, seg.B.X, seg.B.Y);

        // 4. Nét cắt đậm & nhãn cấu kiện
        foreach (CutElement2D item in drawing.CutItems)
        {
            foreach (PolygonLoop2D loop in item.Loops)
                WriteClosedPolyline(sb, "CUT_LINES", loop.Points);
            WriteText(sb, "LABELS", item.LabelPos.X + 0.20, item.LabelPos.Y + 0.20, 0.22, item.Label);
        }

        WriteText(sb, "LABELS", gx0, gy0 - 0.9, 0.40, $"MAT CAT NGANG Z = +{F(drawing.CutZ)} m (Khuyen - 0306368)");
        sb.AppendLine("0\nENDSEC\n0\nEOF");
        return sb.ToString();
    }

    /// <summary>Xuất bản vẽ mặt đứng theo trục lưới sang tệp .DXF chuẩn R12.</summary>
    public static string ExportElevation(ElevationDrawing2D elev)
    {
        var sb = new StringBuilder();
        WriteHeader(sb);
        WriteLayers(sb);
        sb.AppendLine("0\nSECTION\n2\nENTITIES");

        double uMin = elev.CrossCoords.Length > 0 ? elev.CrossCoords.Min() - 1.5 : -1;
        double uMax = elev.CrossCoords.Length > 0 ? elev.CrossCoords.Max() + 1.5 : 10;
        double zMax = elev.Stories.Length > 0 ? elev.Stories.Max(s => s.Elevation) + 1.2 : 10;

        for (int i = 0; i < elev.CrossCoords.Length; i++)
        {
            double u = elev.CrossCoords[i];
            WriteLine(sb, "GRID", u, -0.5, u, zMax);
            WriteText(sb, "LABELS", u - 0.15, zMax + 0.25, 0.35, elev.CrossLabels[i]);
        }
        WriteLine(sb, "GRID", uMin, 0, uMax, 0);
        WriteText(sb, "LABELS", uMin - 0.2, 0.1, 0.28, "+0.00");
        foreach (Story st in elev.Stories)
        {
            WriteLine(sb, "GRID", uMin, st.Elevation, uMax, st.Elevation);
            WriteText(sb, "LABELS", uMin - 0.2, st.Elevation + 0.12, 0.28, $"{st.Name} (+{F(st.Elevation)})");
        }
        foreach (ElevationItem2D item in elev.Items)
        {
            var rect = new[] { new P2(item.U0, item.Z0), new P2(item.U1, item.Z0), new P2(item.U1, item.Z1), new P2(item.U0, item.Z1) };
            WriteClosedPolyline(sb, "CUT_LINES", rect);
            WriteText(sb, "LABELS", (item.U0 + item.U1) / 2.0, (item.Z0 + item.Z1) / 2.0, 0.18, item.Label);
        }

        WriteText(sb, "LABELS", uMin, -1.2, 0.38, $"MAT DUNG {elev.AxisLabel} (Khuyen - 0306368)");
        sb.AppendLine("0\nENDSEC\n0\nEOF");
        return sb.ToString();
    }

    private static void WriteHeader(StringBuilder sb)
    {
        sb.AppendLine("0\nSECTION\n2\nHEADER");
        sb.AppendLine("9\n$ACADVER\n1\nAC1009");
        sb.AppendLine("0\nENDSEC");
    }

    private static void WriteLayers(StringBuilder sb)
    {
        sb.AppendLine("0\nSECTION\n2\nTABLES\n0\nTABLE\n2\nLAYER\n70\n5");
        void Layer(string name, int color) => sb.AppendLine($"0\nLAYER\n2\n{name}\n70\n0\n62\n{color}\n6\nCONTINUOUS");
        Layer("GRID", 8);
        Layer("VISIBLE_LINES", 9);
        Layer("HATCH", 252);
        Layer("CUT_LINES", 1);
        Layer("LABELS", 3);
        sb.AppendLine("0\nENDTAB\n0\nENDSEC");
    }

    private static void WriteLine(StringBuilder sb, string layer, double x1, double y1, double x2, double y2)
        => sb.AppendLine($"0\nLINE\n8\n{layer}\n10\n{F(x1)}\n20\n{F(y1)}\n30\n0\n11\n{F(x2)}\n21\n{F(y2)}\n31\n0");

    private static void WriteClosedPolyline(StringBuilder sb, string layer, IReadOnlyList<P2> pts)
    {
        if (pts.Count < 2) return;
        sb.AppendLine($"0\nPOLYLINE\n8\n{layer}\n66\n1\n70\n1");
        foreach (P2 p in pts)
            sb.AppendLine($"0\nVERTEX\n8\n{layer}\n10\n{F(p.X)}\n20\n{F(p.Y)}\n30\n0");
        sb.AppendLine($"0\nSEQEND\n8\n{layer}");
    }

    private static void WriteText(StringBuilder sb, string layer, double x, double y, double height, string text)
        => sb.AppendLine($"0\nTEXT\n8\n{layer}\n10\n{F(x)}\n20\n{F(y)}\n30\n0\n40\n{F(height)}\n1\n{text}");
}
