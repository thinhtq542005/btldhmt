// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: kiểm thử tương tác (chọn khung, camera, mặt bằng 2D)
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 21/12/2026, sinh toàn bộ tệp; số kỳ vọng của ca Window/Crossing được đếm tay từ lưới trục (xem chú thích từng ca).
using EtabsMini.Core;
using EtabsMini.Core.Interaction;

namespace EtabsMini.Tests;

public static partial class BtlTests
{
    private static void RunInteraction(CheckFn check)
    {
        var house = ModelFactory.CreateHouse3x4();

        Console.WriteLine("== BTL: hình học chọn khung ==");
        check("Đoạn cắt hình chữ nhật: xuyên qua / nằm ngoài / song song ngoài / chạm góc",
              SelectionBox.SegmentHitsRect(-1, 0.5, 3, 0.5, 0, 0, 2, 1) && !SelectionBox.SegmentHitsRect(-1, 2, 3, 2, 0, 0, 2, 1)
              && !SelectionBox.SegmentHitsRect(3, -1, 3, 5, 0, 0, 2, 1) && SelectionBox.SegmentHitsRect(-1, 1, 0, 2, -1, 0, 0, 3));
        check("Đoạn chéo đi sát ngoài góc không cắt", !SelectionBox.SegmentHitsRect(2.5, 0, 0, 2.5, 0, 0, 1, 1) );
        var sq = new List<(double X, double Y)> { (0, 0), (4, 0), (4, 4), (0, 4) };
        check("Điểm trong đa giác: trong / ngoài", SelectionBox.PointInPolygon(2, 2, sq) && !SelectionBox.PointInPolygon(5, 2, sq));
        check("Window yêu cầu trọn; Crossing chỉ cần chạm", !SelectionBox.Test(sq, true, 1, 1, 5, 5, false) && SelectionBox.Test(sq, true, 1, 1, 5, 5, true));
        check("Crossing: khung nằm hẳn trong đa giác vẫn chọn đa giác", SelectionBox.Test(sq, true, 1, 1, 2, 2, true) && !SelectionBox.Test(sq, true, 1, 1, 2, 2, false));
        check("Khung ngoài hẳn: không chọn", !SelectionBox.Test(sq, true, 6, 6, 8, 8, true));

        Console.WriteLine("== BTL: mặt bằng tầng (2D) ==");
        var lvl = PlanQuery.AtLevel(house, 7.2);
        check("Mặt bằng cao độ 7,2: 20 cột + 31 dầm + 12 sàn = 63", lvl.Count == 63 && lvl.OfType<Column>().Count() == 20 && lvl.OfType<Beam>().Count() == 31 && lvl.OfType<Slab>().Count() == 12,
              $"{lvl.Count}");
        check("Cao độ 0 không có phần tử nào", PlanQuery.AtLevel(house, 0).Count == 0);
        var win = SelectionBox.SelectPlan(lvl, -1, -1, 7, 1, false);
        var crs = SelectionBox.SelectPlan(lvl, -1, -1, 7, 1, true);
        check("Khung x ∈ [−1,7], y ∈ [−1,1]: Window = 2 cột + 1 dầm", win.Count == 3 && win.OfType<Column>().Count() == 2 && win.OfType<Beam>().Count() == 1, $"{win.Count}");
        check("Cùng khung, Crossing = 2 cột + 4 dầm + 2 sàn = 8", crs.Count == 8 && crs.OfType<Column>().Count() == 2 && crs.OfType<Beam>().Count() == 4 && crs.OfType<Slab>().Count() == 2, $"{crs.Count}");
        var inSlab = SelectionBox.SelectPlan(lvl, 1, 1, 2, 2, true);
        check("Khung nhỏ nằm giữa một ô sàn: Crossing chọn đúng 1 sàn, Window chọn 0", inSlab.Count == 1 && inSlab[0] is Slab && SelectionBox.SelectPlan(lvl, 1, 1, 2, 2, false).Count == 0);

        Console.WriteLine("== BTL: chọn điểm trên mặt bằng ==");
        check("Điểm (0,0): cột", PlanQuery.Pick(lvl, 0, 0, 0.0) is Column);
        check("Điểm (3; 0,05): dầm (cách trục 0,05 < B/2 = 0,11)", PlanQuery.Pick(lvl, 3, 0.05, 0) is Beam);
        check("Điểm (3; 0,2) với tol 0: sàn (ngoài mép dầm 0,11)", PlanQuery.Pick(lvl, 3, 0.2, 0) is Slab);
        check("Điểm (3; 2,5): sàn", PlanQuery.Pick(lvl, 3, 2.5, 0) is Slab);
        check("Điểm ngoài nhà: không chọn gì", PlanQuery.Pick(lvl, -5, -5, 0.1) == null);
        check("Cột có ưu tiên hơn dầm tại nút (6; 5)", PlanQuery.Pick(lvl, 6.1, 5.0, 0.0) is Column);
        check("Khoảng cách điểm–đoạn: vuông góc, ngoài đầu mút", Near(PlanQuery.DistanceToSegment(1, 1, 0, 0, 4, 0), 1) && Near(PlanQuery.DistanceToSegment(6, 0, 0, 0, 4, 0), 2) && Near(PlanQuery.DistanceToSegment(1, 1, 2, 2, 2, 2), Math.Sqrt(2)));

        Console.WriteLine("== BTL: chọn khung trong cảnh 3D ==");
        var plan = new OrbitCamera { Target = new Vec3(9, 10, 5), R = 50, FovH = 60 };
        plan.SetView("Plan"); plan.OrthoWidth = 40;
        plan.Project(new Vec3(0, 0, 0), 800, 600, out double px, out double py);
        check("Nhìn Plan: (0,0) chiếu vào (220; 500) với viewport 800×600, OrthoWidth 40", Near(px, 220, 1e-6) && Near(py, 500, 1e-6), $"({px}; {py})");
        var w3 = SelectionBox.Select3D(plan, house.Elements, 800, 600, 200, 480, 360, 520, false);
        var c3 = SelectionBox.Select3D(plan, house.Elements, 800, 600, 360, 520, 200, 480, true);
        check("Plan, khung quanh dãy trục A: Window = 6 cột + 3 dầm = 9", w3.Count == 9 && w3.OfType<Column>().Count() == 6 && w3.OfType<Beam>().Count() == 3, $"{w3.Count}");
        check("Cùng khung, Crossing (kéo ngược chiều) = 6 cột + 12 dầm + 6 sàn = 24", c3.Count == 24 && c3.OfType<Column>().Count() == 6 && c3.OfType<Beam>().Count() == 12 && c3.OfType<Slab>().Count() == 6, $"{c3.Count}");
        var persp = new OrbitCamera(); persp.SetView("3D");
        var (lo, hi) = house.Bounds(); persp.ZoomExtents(lo, hi, 800.0 / 600);
        check("Phối cảnh Zoom Extents + Window phủ màn hình: chọn hết 189", SelectionBox.Select3D(persp, house.Elements, 800, 600, 0, 0, 800, 600, false).Count == 189);
        check("Khung ngoài màn hình: Crossing chọn 0", SelectionBox.Select3D(persp, house.Elements, 800, 600, 5000, 5000, 5100, 5100, true).Count == 0);
        var away = new OrbitCamera { Target = new Vec3(9, 30, 5), R = 1, Theta = -Math.PI / 2, Phi = 0 };
        check("Camera quay lưng về nhà: không chọn gì (cắt theo mặt phẳng gần)", SelectionBox.Select3D(away, house.Elements, 800, 600, 0, 0, 800, 600, true).Count == 0);

        Console.WriteLine("== BTL: camera ==");
        var cam = new OrbitCamera { Target = new Vec3(9, 10, 5), R = 30, Theta = -Math.PI / 3, Phi = 0.5 };
        Vec3 pivot = new(0, 0, 0);
        double dist0 = (cam.Eye - pivot).Length; double r0 = cam.R;
        cam.Project(pivot, 800, 600, out double a0x, out double a0y);
        Vec3 t0 = cam.Target;
        cam.OrbitAbout(pivot, 60, -20);
        cam.Project(pivot, 800, 600, out double a1x, out double a1y);
        check("OrbitAbout: khoảng cách Eye–pivot và R không đổi", Near((cam.Eye - pivot).Length, dist0, 1e-9) && cam.R == r0);
        check("OrbitAbout: điểm xoay giữ nguyên vị trí trên màn hình (như vật cứng)", Near(a0x, a1x, 1e-6) && Near(a0y, a1y, 1e-6), $"({a0x:0.###}; {a0y:0.###}) → ({a1x:0.###}; {a1y:0.###})");
        check("OrbitAbout: tâm nhìn Target thực sự dời (khác Orbit quanh Target)", (cam.Target - t0).Length > 1);
        var cam2 = new OrbitCamera { Target = new Vec3(9, 10, 5), R = 30, Theta = -1, Phi = 0.5 }; var eyeBefore = cam2.Eye;
        cam2.OrbitAbout(new Vec3(1, 2, 3), 0, 0);
        check("OrbitAbout 0 pixel: không đổi", NearV(cam2.Eye, eyeBefore, 1e-12));
        var cam3 = new OrbitCamera { Target = new Vec3(9, 10, 5), R = 30, Theta = -1, Phi = 1.5 };
        cam3.OrbitAbout(new Vec3(9, 10, 5), 0, 10000);
        check("OrbitAbout: góc ngẩng bị kẹp ở 1,55 rad", Near(cam3.Phi, 1.55, 1e-12));
        var camT = new OrbitCamera { Target = new Vec3(9, 10, 5), R = 30, Theta = -1, Phi = 0.5 };
        var tgt = camT.Target; camT.OrbitAbout(tgt, 40, 15);
        var camO = new OrbitCamera { Target = new Vec3(9, 10, 5), R = 30, Theta = -1, Phi = 0.5 }; camO.Orbit(40, 15);
        check("OrbitAbout quanh chính Target = Orbit cũ của giảng viên", NearV(camT.Eye, camO.Eye, 1e-9) && NearV(camT.Target, camO.Target, 1e-9));

        var pc = new OrbitCamera { Target = new Vec3(9, 10, 5), R = 30, Theta = -1, Phi = 0.5, FovH = 60 };
        double R0 = pc.R; var (_, ss, _) = pc.Basis(); Vec3 onPlane = pc.Target + 2 * ss;
        pc.Project(onPlane, 800, 600, out double p1x, out double p1y);
        pc.SetProjection(true);
        pc.Project(onPlane, 800, 600, out double o1x, out double o1y);
        check("Phối cảnh → trực giao: điểm trên mặt phẳng Target giữ nguyên vị trí màn hình", pc.Orthographic && Near(p1x, o1x, 1e-6) && Near(p1y, o1y, 1e-6), $"({p1x:0.###}) → ({o1x:0.###})");
        pc.SetProjection(false);
        check("Trực giao → phối cảnh: R trở lại giá trị cũ", !pc.Orthographic && Near(pc.R, R0, 1e-9));
        pc.SetProjection(false);
        check("SetProjection cùng chế độ: không đổi", Near(pc.R, R0, 1e-12));

        foreach (bool ortho in new[] { false, true })
        {
            var z = new OrbitCamera { Target = new Vec3(9, 10, 5), R = 40, Theta = -1, Phi = 0.5, FovH = 60 };
            if (ortho) z.SetProjection(true);
            double mx = 300, my = 200;
            Vec3 under = z.PointUnderCursor(mx, my, 800, 600);
            z.ZoomAtCursor(mx, my, 800, 600, 0.7);
            Vec3 after = z.PointUnderCursor(mx, my, 800, 600);
            z.Project(under, 800, 600, out double ux, out double uy);
            check($"Zoom tại con trỏ ({(ortho ? "trực giao" : "phối cảnh")}): điểm dưới con trỏ đứng yên", NearV(under, after, 1e-9) && Near(ux, mx, 1e-6) && Near(uy, my, 1e-6), $"({ux:0.###}; {uy:0.###})");
        }

        foreach (string view in new[] { "Plan", "Elevation", "3D" })
        {
            var ze = new OrbitCamera(); ze.SetView(view); ze.ZoomExtents(lo, hi, 800.0 / 600);
            bool all = true;
            for (int k = 0; k < 8; k++)
            {
                var c = new Vec3((k & 1) == 0 ? lo.X : hi.X, (k & 2) == 0 ? lo.Y : hi.Y, (k & 4) == 0 ? lo.Z : hi.Z);
                all &= ze.Project(c, 800, 600, out double sx, out double sy) && sx >= 0 && sx <= 800 && sy >= 0 && sy <= 600;
            }
            check($"Zoom Extents ({view}): 8 góc hộp bao nằm trong viewport 800×600", all);
        }

        var pick = CameraTools.PickHit(new Ray(new Vec3(0, -10, 1.8), Vec3.UnitY),
                                       house.Elements.Take(1).Select(e => (e, e.BuildMesh())));
        check("PickHit: tia ngang cắt cột đầu tiên tại khoảng cách 10 − 0,15", pick.Element is Column && Near(pick.T, 9.85, 1e-9), pick.T.ToString("0.###"));
        check("PickHit: tia trượt trả về null", CameraTools.PickHit(new Ray(new Vec3(5, -10, 1.8), Vec3.UnitY), house.Elements.Take(1).Select(e => (e, e.BuildMesh()))).Element == null);

        Console.WriteLine("== BTL: phép biến đổi mặt bằng ==");
        var pm = new PlanMapper(); pm.Fit(0, 0, 18, 20, 800, 600, 40);
        var s00 = pm.ToScreen(0, 0); var s1820 = pm.ToScreen(18, 20); var back = pm.ToWorld(s1820.X, s1820.Y);
        check("PlanMapper.Fit: nhà nằm trong khung 800×600 (trục y màn hình đảo dấu)", s00.X >= 0 && s1820.X <= 800 && s1820.Y >= 0 && s00.Y <= 600 && s1820.Y < s00.Y);
        check("ToWorld(ToScreen(p)) = p", Near(back.X, 18, 1e-9) && Near(back.Y, 20, 1e-9));
        var before = pm.ToWorld(250, 180); pm.ZoomAt(250, 180, 1.5); var afterW = pm.ToWorld(250, 180);
        check("PlanMapper.ZoomAt: điểm dưới con trỏ đứng yên", Near(before.X, afterW.X, 1e-9) && Near(before.Y, afterW.Y, 1e-9));
        var pw = pm.ToWorld(100, 100); pm.Pan(30, -10); var pw2 = pm.ToWorld(130, 90);
        check("PlanMapper.Pan: kéo (+30; −10) pixel thì cảnh đi theo", Near(pw.X, pw2.X, 1e-9) && Near(pw.Y, pw2.Y, 1e-9));
    }
}
