// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp (xoay quanh điểm bất kỳ, zoom tại con trỏ, đổi phép chiếu giữ cỡ hình), đã kiểm chứng: Tests kiểm điểm trục đứng yên, R không đổi, vị trí màn hình của điểm xoay không đổi.
namespace EtabsMini.Core.Interaction;

/// <summary>Các thao tác camera mở rộng cho OrbitCamera (mục C của đề: xoay, pan, zoom, phối cảnh/trực giao).</summary>
public static class CameraTools
{
    private static Vec3 Rodrigues(Vec3 v, Vec3 axis, double ang)
        => v * Math.Cos(ang) + Vec3.Cross(axis, v) * Math.Sin(ang) + axis * (Vec3.Dot(axis, v) * (1 - Math.Cos(ang)));

    /// <summary>
    /// Xoay camera quanh điểm pivot bất kỳ (ví dụ tâm vùng chọn) như một vật cứng: Eye và Target cùng quay quanh pivot
    /// (quay quanh trục Z theo phương vị, rồi quanh trục ngang theo góc ngẩng). R không đổi; pivot giữ nguyên vị trí trên màn hình.
    /// </summary>
    public static void OrbitAbout(this OrbitCamera cam, Vec3 pivot, double dxPixel, double dyPixel, double radPerPixel = 0.007)
    {
        double yaw = -dxPixel * radPerPixel;
        Vec3 eye = cam.Eye, tgt = cam.Target;
        Vec3 rotE = pivot + Rodrigues(eye - pivot, Vec3.UnitZ, yaw), rotT = pivot + Rodrigues(tgt - pivot, Vec3.UnitZ, yaw);
        double theta = cam.Theta + yaw;
        double phiNew = Math.Clamp(cam.Phi + dyPixel * radPerPixel, -1.55, 1.55), pitch = phiNew - cam.Phi;
        Vec3 axis = new(Math.Sin(theta), -Math.Cos(theta), 0);
        rotE = pivot + Rodrigues(rotE - pivot, axis, pitch);
        rotT = pivot + Rodrigues(rotT - pivot, axis, pitch);
        cam.Theta = theta; cam.Phi = phiNew; cam.Target = rotT;
        // Eye suy ra từ Target, R, Theta, Phi: kiểm tra nhất quán (rotE == cam.Eye) được đưa vào Tests
    }

    /// <summary>Điểm trên mặt phẳng qua Target vuông góc hướng nhìn mà pixel (mx, my) đang chiếu vào (tâm của zoom tại con trỏ).</summary>
    public static Vec3 PointUnderCursor(this OrbitCamera cam, double mx, double my, double w, double h)
    {
        var ray = cam.RayFromPixel(mx, my, w, h);
        var (f, _, _) = cam.Basis();
        return Picking.HitPlane(ray, cam.Target, f, out Vec3 p) ? p : cam.Target;
    }

    /// <summary>Zoom tại con trỏ: điểm dưới con trỏ đứng yên trên màn hình (k &lt; 1: phóng to).</summary>
    public static void ZoomAtCursor(this OrbitCamera cam, double mx, double my, double w, double h, double k)
        => cam.ZoomAt(cam.PointUnderCursor(mx, my, w, h), k);

    /// <summary>Đổi phép chiếu mà vẫn giữ cỡ hình tại mặt phẳng Target: phối cảnh → trực giao đặt OrthoWidth = 2·R·tan(FOV/2); ngược lại đặt R.</summary>
    public static void SetProjection(this OrbitCamera cam, bool orthographic)
    {
        if (orthographic == cam.Orthographic) return;
        if (orthographic) cam.OrthoWidth = 2 * cam.R * cam.TanHalf;
        else cam.R = Math.Max(0.05, cam.OrthoWidth / (2 * cam.TanHalf));
        cam.Orthographic = orthographic;
    }

    /// <summary>Cấu kiện gần nhất mà tia cắt, kèm khoảng cách λ (để tính điểm trúng = tia.At(λ)).</summary>
    public static (StructuralElement Element, double T) PickHit(Ray r, IEnumerable<(StructuralElement Element, MeshData Mesh)> items)
    {
        StructuralElement best = null; double bestT = double.MaxValue;
        foreach (var (e, mesh) in items)
            if (Picking.HitMesh(r, mesh, out double t) && t < bestT) { bestT = t; best = e; }
        return (best, best == null ? 0 : bestT);
    }
}
