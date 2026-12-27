// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Lê Văn Khuyến – 0306368 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề C: thông số camera, ma trận LookAt 4×4 và đổi tâm xoay RebasePivot không nhảy góc nhìn), đã kiểm chứng bằng Khuyen.Tests/TopicCFTests.cs.
using System.Globalization;
using System.Text;

namespace Khuyen.Core.Interaction;

/// <summary>Ảnh chụp trạng thái hình học và ma trận quan sát (View Matrix) của camera phục vụ phân tích Chủ đề C.</summary>
public sealed record CameraSnapshot(
    Vec3 Eye, Vec3 Target, Vec3 Forward, Vec3 Right, Vec3 Up,
    double R, double ThetaDeg, double PhiDeg, double FovH, double OrthoWidth,
    bool Orthographic, double MetersPerPixel, double[,] ViewMatrix);

/// <summary>Công cụ nâng sâu Chủ đề C: đổi tâm xoay giữ nguyên vị trí mắt và tính ma trận LookAt 4×4.</summary>
public static class CameraMatrixInfo
{
    /// <summary>
    /// Đổi tâm xoay (Target) về điểm mới (ví dụ trọng tâm cấu kiện đang chọn) nhưng GIỮ NGUYÊN vị trí mắt (Eye)
    /// để góc nhìn không bị giật/nhảy khi bắt đầu thao tác Orbit.
    /// </summary>
    public static void RebasePivot(OrbitCamera cam, Vec3 newPivot)
    {
        Vec3 eye = cam.Eye;
        Vec3 v = eye - newPivot;
        double r = v.Length;
        if (r < 1e-6) return;
        cam.Target = newPivot;
        cam.R = r;
        cam.Phi = Math.Clamp(Math.Asin(Math.Clamp(v.Z / r, -1.0, 1.0)), -1.55, 1.55);
        cam.Theta = Math.Atan2(v.Y, v.X);
    }

    /// <summary>Tính ma trận quan sát LookAt 4×4 (hệ tay phải, hướng nhìn -Z_cam) và thông số camera hiện tại.</summary>
    public static CameraSnapshot Inspect(OrbitCamera cam, double viewportWidth)
    {
        Vec3 eye = cam.Eye;
        var (f, s, u) = cam.Basis();
        double[,] m =
        {
            {  s.X,  s.Y,  s.Z, -Vec3.Dot(s, eye) },
            {  u.X,  u.Y,  u.Z, -Vec3.Dot(u, eye) },
            { -f.X, -f.Y, -f.Z,  Vec3.Dot(f, eye) },
            {    0,    0,    0,                 1 }
        };
        return new CameraSnapshot(
            eye, cam.Target, f, s, u, cam.R,
            cam.Theta * 180.0 / Math.PI, cam.Phi * 180.0 / Math.PI,
            cam.FovH, cam.OrthoWidth, cam.Orthographic,
            cam.MetersPerPixel(Math.Max(viewportWidth, 1)), m);
    }

    /// <summary>Biến đổi điểm tọa độ thế giới p sang hệ tọa độ camera bằng ma trận View 4×4: p_cam = M_view · [p; 1].</summary>
    public static Vec3 WorldToCamera(double[,] viewMatrix, Vec3 p) => new(
        viewMatrix[0, 0] * p.X + viewMatrix[0, 1] * p.Y + viewMatrix[0, 2] * p.Z + viewMatrix[0, 3],
        viewMatrix[1, 0] * p.X + viewMatrix[1, 1] * p.Y + viewMatrix[1, 2] * p.Z + viewMatrix[1, 3],
        viewMatrix[2, 0] * p.X + viewMatrix[2, 1] * p.Y + viewMatrix[2, 2] * p.Z + viewMatrix[2, 3]);

    /// <summary>Định dạng thông số camera & ma trận LookAt để hiển thị trực tiếp trên bảng Chủ đề C.</summary>
    public static string FormatPanelText(CameraSnapshot s)
    {
        var ic = CultureInfo.InvariantCulture;
        string F(double v) => v.ToString("0.00", ic);
        var sb = new StringBuilder();
        sb.AppendLine($"Phép chiếu: {(s.Orthographic ? $"Trực giao (W = {F(s.OrthoWidth)} m)" : $"Phối cảnh (FOV = {s.FovH.ToString("0.#", ic)}°)")}");
        sb.AppendLine($"Eye    = ({F(s.Eye.X)}; {F(s.Eye.Y)}; {F(s.Eye.Z)}) m");
        sb.AppendLine($"Target = ({F(s.Target.X)}; {F(s.Target.Y)}; {F(s.Target.Z)}) m  ·  R = {F(s.R)} m");
        sb.AppendLine($"Tỷ lệ  = {s.MetersPerPixel.ToString("0.0000", ic)} m/px  ·  θ={s.ThetaDeg.ToString("0.#", ic)}°, φ={s.PhiDeg.ToString("0.#", ic)}°");
        sb.AppendLine("Ma trận View (LookAt 4×4):");
        for (int r = 0; r < 4; r++)
            sb.AppendLine($"  [{s.ViewMatrix[r, 0],6:0.00} {s.ViewMatrix[r, 1],6:0.00} {s.ViewMatrix[r, 2],6:0.00} {s.ViewMatrix[r, 3],7:0.00}]");
        return sb.ToString().TrimEnd();
    }
}
