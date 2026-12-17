// Học phần Đồ họa máy tính (HUCE) – Lab 12–14: MiniProject3D
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
using System.Globalization;
using System.Text;
namespace MiniProject3D.Core.IO;

/// <summary>Xuất mô hình ra glTF 2.0 (.gltf + .bin): mỗi cấu kiện một node mang tên cấu kiện.
/// Đổi hệ trục Z lên → Y lên: (x; y; z) → (x; z; −y). Đơn vị mét.</summary>
public static class GltfExporter
{
    public static void Export(StructuralModel model, string gltfPath)
    {
        string binName = Path.GetFileNameWithoutExtension(gltfPath) + ".bin";
        using var bin = new MemoryStream(); using var w = new BinaryWriter(bin);
        var inv = CultureInfo.InvariantCulture;
        var nodes = new List<string>(); var meshes = new List<string>(); var accessors = new List<string>(); var views = new List<string>();
        (string, double[]) Mat(StructuralElement e) => e switch
        {
            Column => ("Cot", new[] { 0.47, 0.56, 0.61 }), Beam => ("Dam", new[] { 0.94, 0.54, 0.24 }), _ => ("San", new[] { 0.61, 0.80, 0.40 })
        };
        var matNames = new List<string>(); var materials = new List<string>();
        foreach (StructuralElement e in model.Elements)
        {
            MeshData m = e.BuildMesh();
            var pos = m.Positions.Select(p => new Vec3(p.X, p.Z, -p.Y)).ToList();
            var nor = m.Normals.Select(p => new Vec3(p.X, p.Z, -p.Y)).ToList();
            int View(int byteLen, int target) { views.Add($"{{\"buffer\":0,\"byteOffset\":{bin.Length - byteLen},\"byteLength\":{byteLen},\"target\":{target}}}"); return views.Count - 1; }
            foreach (Vec3 p in pos) { w.Write((float)p.X); w.Write((float)p.Y); w.Write((float)p.Z); }
            w.Flush(); int vPos = View(pos.Count * 12, 34962);
            foreach (Vec3 p in nor) { w.Write((float)p.X); w.Write((float)p.Y); w.Write((float)p.Z); }
            w.Flush(); int vNor = View(nor.Count * 12, 34962);
            foreach (int i in m.Indices) w.Write((uint)i);
            w.Flush(); int vIdx = View(m.Indices.Count * 4, 34963);
            string F(double v) => ((float)v).ToString("R", inv);
            string min = $"[{F(pos.Min(p => p.X))},{F(pos.Min(p => p.Y))},{F(pos.Min(p => p.Z))}]";
            string max = $"[{F(pos.Max(p => p.X))},{F(pos.Max(p => p.Y))},{F(pos.Max(p => p.Z))}]";
            int a0 = accessors.Count;
            accessors.Add($"{{\"bufferView\":{vPos},\"componentType\":5126,\"count\":{pos.Count},\"type\":\"VEC3\",\"min\":{min},\"max\":{max}}}");
            accessors.Add($"{{\"bufferView\":{vNor},\"componentType\":5126,\"count\":{nor.Count},\"type\":\"VEC3\"}}");
            accessors.Add($"{{\"bufferView\":{vIdx},\"componentType\":5125,\"count\":{m.Indices.Count},\"type\":\"SCALAR\"}}");
            var (mn, col) = Mat(e);
            int mi = matNames.IndexOf(mn);
            if (mi < 0)
            {
                mi = matNames.Count; matNames.Add(mn);
                materials.Add($"{{\"name\":\"{mn}\",\"pbrMetallicRoughness\":{{\"baseColorFactor\":[{F(col[0])},{F(col[1])},{F(col[2])},1],\"metallicFactor\":0,\"roughnessFactor\":0.8}}}}");
            }
            meshes.Add($"{{\"primitives\":[{{\"mode\":4,\"attributes\":{{\"POSITION\":{a0},\"NORMAL\":{a0 + 1}}},\"indices\":{a0 + 2},\"material\":{mi}}}]}}");
            string name = (string.IsNullOrEmpty(e.Name) ? e.TypeName : e.Name).Replace("\"", "'");
            nodes.Add($"{{\"name\":\"{name}\",\"mesh\":{meshes.Count - 1},\"extras\":{{\"loai\":\"{e.TypeName}\",\"theTich\":{F(e.Volume)}}}}}");
        }
        var sb = new StringBuilder();
        sb.Append("{\n  \"asset\": {\"version\": \"2.0\", \"generator\": \"MiniProject3D (HUCE - Do hoa may tinh)\"},\n");
        sb.Append("  \"scene\": 0,\n  \"scenes\": [{\"nodes\": [" + string.Join(",", Enumerable.Range(0, nodes.Count)) + "]}],\n");
        sb.Append("  \"nodes\": [\n    " + string.Join(",\n    ", nodes) + "],\n");
        sb.Append("  \"meshes\": [\n    " + string.Join(",\n    ", meshes) + "],\n");
        sb.Append("  \"materials\": [\n    " + string.Join(",\n    ", materials) + "],\n");
        sb.Append("  \"accessors\": [\n    " + string.Join(",\n    ", accessors) + "],\n");
        sb.Append("  \"bufferViews\": [\n    " + string.Join(",\n    ", views) + "],\n");
        sb.Append($"  \"buffers\": [{{\"uri\": \"{binName}\", \"byteLength\": {bin.Length}}}]\n}}\n");
        File.WriteAllText(gltfPath, sb.ToString(), new UTF8Encoding(false));
        File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(gltfPath)), binName), bin.ToArray());
    }
}
