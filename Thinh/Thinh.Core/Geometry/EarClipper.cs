// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// Nguồn: Lab 12–14 của ThS. Nguyễn Văn Hải (Buoi12_14_MiniProject3D/MiniProject3D.Core/Geometry/EarClipper.cs); đã chỉnh: đổi namespace MiniProject3D.Core -> EtabsMini.Core.
// AI-assisted: Claude, 21/12/2026, sao chép từ bộ mẫu và đổi namespace (không sinh logic mới), đã sửa: chỉ namespace.
namespace EtabsMini.Core;

/// <summary>Tam giác hóa đa giác đơn (lồi hoặc lõm, không có lỗ) bằng thuật toán cắt tai.</summary>
public static class EarClipper
{
    /// <summary>Diện tích có dấu (công thức shoelace): dương khi đa giác ngược chiều kim đồng hồ (CCW).</summary>
    public static double SignedArea(IReadOnlyList<P2> p)
    {
        double s = 0;
        for (int i = 0; i < p.Count; i++) s += P2.Cross(p[i], p[(i + 1) % p.Count]);
        return s / 2;
    }

    /// <summary>Trả về các bộ ba chỉ số (CCW). Đa giác n đỉnh cho n − 2 tam giác.</summary>
    public static List<(int A, int B, int C)> Triangulate(IReadOnlyList<P2> poly)
    {
        if (poly.Count < 3) throw new ArgumentException("Đa giác phải có ít nhất 3 đỉnh");
        var idx = Enumerable.Range(0, poly.Count).ToList();
        if (SignedArea(poly) < 0) idx.Reverse();                 // đưa về CCW
        var tris = new List<(int, int, int)>();
        int guard = 0;
        while (idx.Count > 3)
        {
            bool cut = false;
            for (int j = 1; j <= idx.Count; j++)
            {
                int k = j % idx.Count;
                int i0 = idx[(k + idx.Count - 1) % idx.Count], i1 = idx[k], i2 = idx[(k + 1) % idx.Count];
                if (P2.Cross(poly[i1] - poly[i0], poly[i2] - poly[i1]) <= 1e-12) continue;      // đỉnh lõm: không là tai
                if (idx.Any(m => m != i0 && m != i1 && m != i2 && Inside(poly[m], poly[i0], poly[i1], poly[i2]))) continue;
                tris.Add((i0, i1, i2)); idx.RemoveAt(k); cut = true; break;
            }
            if (!cut)                                             // còn đỉnh thẳng hàng: bỏ đỉnh đó, không sinh tam giác
            {
                int k = Enumerable.Range(0, idx.Count).FirstOrDefault(q => Math.Abs(P2.Cross(
                    poly[idx[q]] - poly[idx[(q + idx.Count - 1) % idx.Count]], poly[idx[(q + 1) % idx.Count]] - poly[idx[q]])) <= 1e-12, -1);
                if (k < 0 || ++guard > 10000) throw new InvalidOperationException("Đa giác tự cắt hoặc suy biến");
                idx.RemoveAt(k);
            }
        }
        if (idx.Count == 3 && Math.Abs(P2.Cross(poly[idx[1]] - poly[idx[0]], poly[idx[2]] - poly[idx[1]])) > 1e-12)
            tris.Add((idx[0], idx[1], idx[2]));
        return tris;
    }

    private static bool Inside(P2 q, P2 a, P2 b, P2 c)
        => P2.Cross(b - a, q - a) >= -1e-12 && P2.Cross(c - b, q - b) >= -1e-12 && P2.Cross(a - c, q - c) >= -1e-12;   // tính cả đỉnh nằm trên cạnh
}
