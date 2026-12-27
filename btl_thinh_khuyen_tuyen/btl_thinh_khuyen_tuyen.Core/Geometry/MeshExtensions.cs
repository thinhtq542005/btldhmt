// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (gộp lưới, hộp mảnh quanh đoạn thẳng cho chế độ khung dây), đã kiểm chứng: Tests kiểm thể tích hộp mảnh và lưới kín.
namespace EtabsMini.Core;

public static class MeshExtensions
{
    /// <summary>Nối lưới other vào lưới mesh (đỉnh, pháp tuyến, chỉ số).</summary>
    public static void Append(this MeshData mesh, MeshData other)
    {
        int b = mesh.Positions.Count;
        mesh.Positions.AddRange(other.Positions);
        mesh.Normals.AddRange(other.Normals);
        mesh.Indices.AddRange(other.Indices.Select(i => i + b));
    }

    /// <summary>Hộp mảnh tiết diện vuông cạnh 2·halfWidth quanh đoạn a–b: dùng vẽ thanh dạng khung dây và khung biến dạng.</summary>
    public static MeshData Segment(Vec3 a, Vec3 b, double halfWidth)
    {
        double w = halfWidth;
        var outline = new[] { new P2(-w, w), new P2(w, w), new P2(w, -w), new P2(-w, -w) };
        return Extruder.Extrude(outline, a, b);
    }
}
