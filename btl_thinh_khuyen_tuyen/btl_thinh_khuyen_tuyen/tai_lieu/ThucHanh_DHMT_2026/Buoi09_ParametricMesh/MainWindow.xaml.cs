// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 09 (Buổi 9) – Lưới đa giác và thuộc tính đỉnh
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lab09_ParametricMesh
{
    /// <summary>
    /// Khung chung: mỗi tab một Viewport3D, một camera quỹ đạo, một nhóm mô hình "động" được dựng lại khi đổi tham số.
    /// Tab 1: MainWindow.Basics.cs · Tab 2: MainWindow.Shapes.cs · Tab 3: MainWindow.Surface.cs
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _ready;    // các sự kiện ValueChanged/Checked chạy cả trong InitializeComponent → bỏ qua đến khi dựng xong

        public MainWindow()
        {
            InitializeComponent();
            InitBasics();
            InitShapes();
            InitSurface();
            _ready = true;
            RebuildBasics();
            RebuildShape();
            RebuildSurface();
        }

        /// <summary>Tạo cảnh: đèn + trục + nhóm động (trả về nhóm động để các tab thay nội dung).</summary>
        private static Model3DGroup CreateScene(Viewport3D view, double axisLen)
        {
            var root = new Model3DGroup();
            root.Children.Add(SceneKit.Lights());
            root.Children.Add(SceneKit.Axes(axisLen, axisLen * 0.012));
            var dynamic = new Model3DGroup();
            root.Children.Add(dynamic);
            view.Children.Add(new ModelVisual3D { Content = root });
            return dynamic;
        }

        /// <summary>Thêm mesh chính + khung dây + pháp tuyến vào nhóm động.</summary>
        private static void AddMesh(Model3DGroup g, MeshGeometry3D mesh, Material front, Material? back,
                                    bool wire, bool normals, double scale, out string note)
        {
            note = "";
            g.Children.Add(new GeometryModel3D(mesh, front) { BackMaterial = back });
            if (wire)
            {
                var w = DebugGeometry.Wireframe(mesh, scale * 0.008);
                if (w is null) note = "Quá nhiều cạnh: tắt khung dây hoặc giảm số phân đoạn.";
                else g.Children.Add(SceneKit.Lines(w, Color.FromRgb(0x26, 0x32, 0x38)));
            }
            if (normals && mesh.Normals.Count == mesh.Positions.Count)
                g.Children.Add(SceneKit.Lines(DebugGeometry.Normals(mesh, scale * 0.12, scale * 0.01), Color.FromRgb(0xE0, 0x7A, 0x1F)));
        }

        private static string Fmt(Point3D p) => $"({p.X:0.###}; {p.Y:0.###}; {p.Z:0.###})";
        private static string Fmt(Vector3D v) => $"({v.X:0.###}; {v.Y:0.###}; {v.Z:0.###})";
    }
}
