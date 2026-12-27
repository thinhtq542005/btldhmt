// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề B5: chia lưới con phần tử vỏ sàn N×N, nội suy song tuyến tính chuyển vị |u| và tô contour mượt/phân bậc), đã kiểm chứng bằng Tuyen.Tests/TopicBETests.cs.
namespace Tuyen.Core.Pipeline;

/// <summary>Kết quả dựng lưới contour chuyển vị trên các phần tử vỏ (sàn) phục vụ câu hỏi B5 của Đề 1.</summary>
public sealed record ShellContourResult(MeshData Mesh, IReadOnlyList<double> VertexT, double MaxMm, int SubQuads);

/// <summary>
/// Chia lưới con các ô sàn 4 góc thành lưới con (subdivisions × subdivisions) và nội suy song tuyến tính
/// vector chuyển vị từ 4 nút góc để tạo bản đồ dải màu (contour) trên bề mặt vỏ (Chủ đề B5).
/// </summary>
public static class ShellContourBuilder
{
    public static ShellContourResult Build(
        StructuralModel model,
        DisplacementField field,
        double scaleK,
        int subdivisions = 4,
        bool steppedBands = false,
        int bandCount = 8,
        double? filterElevation = null)
    {
        subdivisions = Math.Clamp(subdivisions, 1, 16);
        var mesh = new MeshData();
        var tex = new List<double>();
        int subQuads = 0;

        // Xác định giá trị |u| lớn nhất trên toàn mô hình để chuẩn hóa thang màu đồng nhất
        double maxU = 0;
        foreach (Node n in model.Nodes)
            maxU = Math.Max(maxU, field.Get(n).Length);
        if (maxU < 1e-12) maxU = 1e-12;

        // Bảng tra nút theo tọa độ (làm tròn 1 mm)
        static (long, long, long) Key(double x, double y, double z)
            => ((long)Math.Round(x * 1000), (long)Math.Round(y * 1000), (long)Math.Round(z * 1000));
        var nodeMap = new Dictionary<(long, long, long), Node>();
        foreach (Node n in model.Nodes)
            nodeMap[Key(n.Position.X, n.Position.Y, n.Position.Z)] = n;

        Vec3 DispAt(double x, double y, double z)
            => nodeMap.TryGetValue(Key(x, y, z), out Node n) ? field.Get(n) : Vec3.Zero;

        foreach (Slab s in model.Elements.OfType<Slab>())
        {
            if (s.Boundary.Count != 4 || s.Openings.Count > 0) continue;
            if (filterElevation.HasValue && Math.Abs(s.Elevation - filterElevation.Value) > 0.05) continue;

            // 4 góc ô sàn theo thứ tự CCW: p00, p10, p11, p01
            P2[] b = s.Boundary.ToArray();
            if (EarClipper.SignedArea(b) < 0) Array.Reverse(b);
            Vec3 p00 = new(b[0].X, b[0].Y, s.Elevation);
            Vec3 p10 = new(b[1].X, b[1].Y, s.Elevation);
            Vec3 p11 = new(b[2].X, b[2].Y, s.Elevation);
            Vec3 p01 = new(b[3].X, b[3].Y, s.Elevation);

            Vec3 u00 = DispAt(p00.X, p00.Y, p00.Z);
            Vec3 u10 = DispAt(p10.X, p10.Y, p10.Z);
            Vec3 u11 = DispAt(p11.X, p11.Y, p11.Z);
            Vec3 u01 = DispAt(p01.X, p01.Y, p01.Z);

            int stride = subdivisions + 1;
            int baseIdx = mesh.Positions.Count;

            for (int j = 0; j <= subdivisions; j++)
            {
                double v = (double)j / subdivisions;
                for (int i = 0; i <= subdivisions; i++)
                {
                    double u = (double)i / subdivisions;
                    Vec3 pos = Bilinear(p00, p10, p11, p01, u, v);
                    Vec3 disp = Bilinear(u00, u10, u11, u01, u, v);
                    Vec3 defPos = pos + scaleK * disp + new Vec3(0, 0, 0.01);

                    double tVal = ColorMap.Normalize(disp.Length, 0, maxU);
                    if (steppedBands && bandCount >= 2)
                        tVal = Math.Min(0.999, Math.Floor(tVal * bandCount) / bandCount);

                    mesh.Positions.Add(defPos);
                    mesh.Normals.Add(Vec3.UnitZ);
                    tex.Add(tVal);
                }
            }

            for (int j = 0; j < subdivisions; j++)
            {
                for (int i = 0; i < subdivisions; i++)
                {
                    int i00 = baseIdx + j * stride + i;
                    int i10 = i00 + 1;
                    int i01 = i00 + stride;
                    int i11 = i01 + 1;
                    mesh.Indices.AddRange(new[] { i00, i10, i11, i00, i11, i01 });
                    subQuads++;
                }
            }
        }

        return new ShellContourResult(mesh, tex, maxU * 1000.0, subQuads);
    }

    public static Vec3 Bilinear(Vec3 q00, Vec3 q10, Vec3 q11, Vec3 q01, double u, double v)
        => (1 - u) * (1 - v) * q00 + u * (1 - v) * q10 + u * v * q11 + (1 - u) * v * q01;
}
