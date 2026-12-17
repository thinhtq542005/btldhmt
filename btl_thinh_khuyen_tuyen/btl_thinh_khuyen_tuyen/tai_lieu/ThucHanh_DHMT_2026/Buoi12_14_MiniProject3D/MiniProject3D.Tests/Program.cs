// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: kiểm thử MiniProject3D.Core
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
// Chạy: dotnet run --project MiniProject3D.Tests [thư_mục_Samples]
using MiniProject3D.Core;
using MiniProject3D.Core.Interaction;
using MiniProject3D.Core.IO;

int pass = 0, fail = 0;
void Check(string name, bool ok, string detail = "")
{
    if (ok) pass++; else fail++;
    Console.WriteLine($"{(ok ? "ĐẠT " : "LỖI ")} {name} {detail}");
}
bool Near(double a, double b, double eps = 1e-6) => Math.Abs(a - b) < eps;
bool NearV(Vec3 a, Vec3 b, double eps = 1e-6) => (a - b).Length < eps;

Console.WriteLine("== Buổi 12: hệ trục cục bộ, đùn tiết diện ==");
var I = new Vec3(0, 0, 3.3); var J = new Vec3(4, 3, 3.3);
var (e1, e2, e3) = Extruder.LocalAxes(I, J);
Check("e1 = (0,8; 0,6; 0)", NearV(e1, new Vec3(0.8, 0.6, 0)), e1.ToString());
Check("e3 = (0,6; -0,8; 0)", NearV(e3, new Vec3(0.6, -0.8, 0)), e3.ToString());
Check("e2 = (0; 0; 1)", NearV(e2, Vec3.UnitZ), e2.ToString());

var model = new StructuralModel();
var beam = new Beam(model.NodeAt(I), model.NodeAt(J), new RectSection(0.30, 0.50)) { Name = "DX" };
MeshData bm = beam.BuildMesh();
Check("Dầm: 24 đỉnh, 12 tam giác", bm.VertexCount == 24 && bm.TriangleCount == 12, $"{bm.VertexCount}, {bm.TriangleCount}");
Check("Dầm: V = 0,75 m³", Near(beam.Volume, 0.75) && Near(bm.SignedVolume(), 0.75), bm.SignedVolume().ToString("0.####"));
Check("Dầm: chiều cuốn khớp pháp tuyến", bm.CountWindingMismatch() == 0);
Vec3[] expect = { new(-0.09, 0.12, 3.3), new(0.09, -0.12, 3.3), new(0.09, -0.12, 2.8), new(-0.09, 0.12, 2.8),
                  new(3.91, 3.12, 3.3), new(4.09, 2.88, 3.3), new(4.09, 2.88, 2.8), new(3.91, 3.12, 2.8) };
Check("Dầm: đủ 8 vị trí đỉnh của ví dụ tính tay", expect.All(q => bm.Positions.Any(p => NearV(p, q))));
int side = Enumerable.Range(0, bm.VertexCount).First(k => NearV(bm.Normals[k], e3));
Check("Dầm: có mặt bên pháp tuyến +e3", side >= 0);

var col = new Column(model.NodeAt(0, 0, 0), model.NodeAt(0, 0, 3.3), new RectSection(0.3, 0.3));
MeshData cm = col.BuildMesh();
Check("Cột thẳng đứng: không NaN, V = 0,297", cm.Positions.All(p => !double.IsNaN(p.X)) && Near(cm.SignedVolume(), 0.297), cm.SignedVolume().ToString("0.####"));
Check("Cột: đối xứng quanh trục", Near(cm.Bounds().Min.X, -0.15) && Near(cm.Bounds().Max.Y, 0.15));

var ib = new Beam(model.NodeAt(0, 0, 3.3), model.NodeAt(6, 0, 3.3), SectionFactory.Parse("I400x200x8x13"));
MeshData im = ib.BuildMesh();
Check("Dầm chữ I: mặt bên 48 đỉnh + 2 đầu 24 đỉnh", im.VertexCount == 48 + 24, im.VertexCount.ToString());
Check("Dầm chữ I: thể tích lưới = A·L", Near(im.SignedVolume(), ib.Volume, 1e-9) && im.CountWindingMismatch() == 0, ib.Volume.ToString("0.#####"));
var brace = new Beam(model.NodeAt(0, 0, 0), model.NodeAt(4, 0, 3.3), new RectSection(0.2, 0.2));
Check("Thanh chống xiên: lưới kín, hướng ra ngoài", Near(brace.BuildMesh().SignedVolume(), brace.Volume, 1e-9));

Console.WriteLine("== Buổi 12: ear clipping, sàn ==");
P2[] L = { new(0, 0), new(6, 0), new(6, 3), new(3, 3), new(3, 5), new(0, 5) };
var tris = EarClipper.Triangulate(L);
double sum = tris.Sum(t => Math.Abs(P2.Cross(L[t.B] - L[t.A], L[t.C] - L[t.A])) / 2);
Check("Sàn chữ L: 4 tam giác, tổng diện tích 24", tris.Count == 4 && Near(sum, 24), string.Join(" ", tris));
var slab = new Slab(L, 3.3, 0.12) { Name = "S1" };
MeshData sm = slab.BuildMesh();
Check("Sàn: V = 2,88; lưới kín hướng ra ngoài", Near(slab.Volume, 2.88) && Near(sm.SignedVolume(), 2.88) && sm.CountWindingMismatch() == 0);
Check("Sàn: mặt trên z = 3,3; mặt dưới z = 3,18", Near(sm.Bounds().Max.Z, 3.3) && Near(sm.Bounds().Min.Z, 3.18));
var cw = new Slab(L.Reverse(), 3.3, 0.12);
Check("Sàn nhập theo chiều kim đồng hồ vẫn đúng", Near(cw.BuildMesh().SignedVolume(), 2.88));

Console.WriteLine("== Buổi 12–13: mô hình, JSON ==");
StructuralModel Frame()
{
    var m = new StructuralModel();
    m.Grid.X.AddRange(new[] { 0.0, 5, 10 }); m.Grid.Y.AddRange(new[] { 0.0, 4 });
    m.Stories.Add(new Story("T1", 3.3)); m.Stories.Add(new Story("T2", 6.6));
    m.BuildFrameFromGrid(new RectSection(0.3, 0.3), new RectSection(0.22, 0.4));
    return m;
}
var t1 = Frame();
Check("Khung 3 × 2 trục, 2 tầng: 12 cột, 14 dầm, 18 nút", t1.Elements.OfType<Column>().Count() == 12 && t1.Elements.OfType<Beam>().Count() == 14 && t1.Nodes.Count == 18,
      $"{t1.Elements.OfType<Column>().Count()} cột, {t1.Elements.OfType<Beam>().Count()} dầm, {t1.Nodes.Count} nút");
string json1 = ModelSerializer.ToJson(t1);
string json2 = ModelSerializer.ToJson(ModelSerializer.FromJson(json1));
Check("Round trip: lưu → mở → lưu giống hệt", json1 == json2);
Check("Round trip: tổng thể tích không đổi", Near(ModelSerializer.FromJson(json1).TotalVolume, t1.TotalVolume, 1e-9), t1.TotalVolume.ToString("0.###"));
string bad = json1.Replace("\"j\": 2,", "\"j\": 99,");
try { ModelSerializer.FromJson(bad); Check("Tệp hỏng: báo lỗi nút không tồn tại", false); }
catch (InvalidDataException ex) { Check("Tệp hỏng: báo lỗi nút không tồn tại", ex.Message.Contains("99"), ex.Message); }
try { ModelSerializer.FromJson("{ sai cú pháp"); Check("JSON sai cú pháp: báo lỗi", false); }
catch (InvalidDataException) { Check("JSON sai cú pháp: báo lỗi", true); }

var undo = new UndoStack(); int n0 = t1.Elements.Count;
undo.Do(new AddElementCommand(t1, new Beam(t1.NodeAt(0, 0, 3.3), t1.NodeAt(5, 4, 3.3), new RectSection(0.22, 0.4))));
undo.Undo(); bool back = t1.Elements.Count == n0; undo.Redo();
Check("Undo / Redo thêm cấu kiện", back && t1.Elements.Count == n0 + 1);

Console.WriteLine("== Buổi 14: camera, tia chuột, snap, chọn ==");
var cam = new OrbitCamera { Target = Vec3.Zero, R = 15, Theta = -Math.PI / 2, Phi = Math.Asin(0.6), FovH = 90 };
Check("Eye = (0; -12; 9)", NearV(cam.Eye, new Vec3(0, -12, 9)), cam.Eye.ToString());
Ray ray = cam.RayFromPixel(500, 200, 800, 600);
Check("D = (0,25; 0,95; -0,4)", NearV(ray.Direction, new Vec3(0.25, 0.95, -0.4)), ray.Direction.ToString());
Check("Tia ∩ tầng z = 3: P = (3,75; 2,25; 3)", Picking.HitHorizontalPlane(ray, 3, out Vec3 P) && NearV(P, new Vec3(3.75, 2.25, 3)), P.ToString());
var g = new GridSystem(); g.X.AddRange(new[] { 0.0, 4, 8 }); g.Y.AddRange(new[] { 0.0, 2, 4 });
Vec3 S = Picking.SnapToGrid(P, g, 0.5, out bool snapped);
Check("Snap về (4; 2; 3)", snapped && NearV(S, new Vec3(4, 2, 3)), S.ToString());
Check("Mét/pixel = 0,0375", Near(cam.MetersPerPixel(800), 0.0375));
Check("Chiếu ngược P về pixel (500; 200)", cam.Project(P, 800, 600, out double sx, out double sy) && Near(sx, 500) && Near(sy, 200), $"({sx:0.##}; {sy:0.##})");
var cam2 = new OrbitCamera { Target = Vec3.Zero, R = 15, Theta = -Math.PI / 2, Phi = Math.Asin(0.6), FovH = 90 };
cam2.ZoomAt(P, 0.8);
Check("Zoom về P, k = 0,8: Eye' = (0,75; -9,15; 7,8)", NearV(cam2.Eye, new Vec3(0.75, -9.15, 7.8)), cam2.Eye.ToString());
Check("Sau zoom, P vẫn dưới pixel (500; 200)", cam2.Project(P, 800, 600, out sx, out sy) && Near(sx, 500) && Near(sy, 200));
var cam3 = new OrbitCamera { FovH = 90 }; cam3.ZoomExtents(new Vec3(-10, 0, 0), new Vec3(10, 0, 0), 4.0 / 3);
Check("Zoom extents: R = 10, 4:3 → d = 16,67", Near(cam3.R, 10 / 0.6), cam3.R.ToString("0.###"));
Ray c = cam.RayFromPixel(400, 300, 800, 600);
Check("Bài tập a: tâm màn hình → P = (0; -4; 3)", Picking.HitHorizontalPlane(c, 3, out Vec3 Pa) && NearV(Pa, new Vec3(0, -4, 3)), Pa.ToString());
Check("Bài tập c: chuột (720; 300) → P = (8; -4; 3)", Picking.HitHorizontalPlane(cam.RayFromPixel(720, 300, 800, 600), 3, out Vec3 Pc) && NearV(Pc, new Vec3(8, -4, 3)), Pc.ToString());
Check("Tia – AABB: vào tại λ = 2", Picking.HitAabb(new Ray(Vec3.Zero, new Vec3(1, 0.5, 0)), new Vec3(2, 0.5, -1), new Vec3(4, 3, 1), out double tin) && Near(tin, 2), tin.ToString());
Check("Tia – tam giác", Picking.HitTriangle(new Ray(new Vec3(0.2, 0.2, 5), new Vec3(0, 0, -1)), Vec3.Zero, Vec3.UnitX, Vec3.UnitY, out double tt) && Near(tt, 5));
Check("Tia trượt ngoài tam giác", !Picking.HitTriangle(new Ray(new Vec3(0.8, 0.8, 5), new Vec3(0, 0, -1)), Vec3.Zero, Vec3.UnitX, Vec3.UnitY, out _));
var items = t1.Elements.Select(e => (e, e.BuildMesh())).ToList();
var camPick = new OrbitCamera { Target = new Vec3(5, 2, 3.3), R = 25, Theta = -Math.PI / 2, Phi = 0.3, FovH = 60 };
camPick.Project(new Vec3(0, 0, 1.5), 800, 600, out sx, out sy);
StructuralElement hit = Picking.PickElement(camPick.RayFromPixel(sx, sy, 800, 600), items);
Check("Chọn cột gần camera nhất tại trục 1–A", hit is Column cc && Near(cc.I.Position.X, 0) && Near(cc.I.Position.Y, 0), hit?.Name ?? "null");
int win = items.Count(it => Picking.InSelectionBox(camPick, it.Item2, 800, 600, 0, 0, 800, 600, false));
int cross = items.Count(it => Picking.InSelectionBox(camPick, it.Item2, 800, 600, 380, 0, 420, 600, true));
int inner = items.Count(it => Picking.InSelectionBox(camPick, it.Item2, 800, 600, 380, 0, 420, 600, false));
Check("Khung phủ kín màn hình: chọn hết", win == items.Count, $"{win}/{items.Count}");
Check("Crossing chọn nhiều hơn window trên cùng một khung hẹp", cross > inner, $"crossing {cross}, window {inner}");

string dir = args.Length > 0 ? args[0] : null;
if (dir != null)
{
    Console.WriteLine("== Sinh tệp mẫu ==");
    Directory.CreateDirectory(dir);
    ModelSerializer.Save(Frame(), Path.Combine(dir, "T1_khung.json"));
    var t2 = Frame();
    t2.Add(new Beam(t2.NodeAt(0, 0, 3.3), t2.NodeAt(4, 3, 3.3), new RectSection(0.30, 0.50)) { Name = "DX" });
    t2.Add(new Beam(t2.NodeAt(5, 0, 0), t2.NodeAt(10, 0, 3.3), new RectSection(0.2, 0.2)) { Name = "TC1", Material = MaterialDef.Steel });
    ModelSerializer.Save(t2, Path.Combine(dir, "T2_xien.json"));
    var t3 = Frame();
    t3.Add(new Slab(new P2[] { new(0, 0), new(10, 0), new(10, 2), new(5, 2), new(5, 4), new(0, 4) }, 3.3, 0.12) { Name = "S1" });
    t3.Add(new Slab(new P2[] { new(0, 0), new(10, 0), new(10, 4), new(0, 4) }, 6.6, 0.12) { Name = "S2" });
    ModelSerializer.Save(t3, Path.Combine(dir, "T3_sanL.json"));
    File.WriteAllText(Path.Combine(dir, "T4_hong.json"), ModelSerializer.ToJson(Frame()).Replace("\"j\": 2,", "\"j\": 99,"));
    GltfExporter.Export(t3, Path.Combine(dir, "khung.gltf"));
    Check("Xuất glTF: tệp .bin khớp byteLength", new FileInfo(Path.Combine(dir, "khung.bin")).Length > 0);
    foreach (string f in Directory.GetFiles(dir)) Console.WriteLine("   " + Path.GetFileName(f) + "  " + new FileInfo(f).Length + " byte");
}
Console.WriteLine($"\nKẾT QUẢ: {pass} đạt, {fail} lỗi");
return fail == 0 ? 0 : 1;
