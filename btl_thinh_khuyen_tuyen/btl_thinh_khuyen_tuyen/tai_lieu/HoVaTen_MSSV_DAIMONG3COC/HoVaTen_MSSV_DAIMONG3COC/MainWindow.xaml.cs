using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HoVaTen_MSSV_DAIMONG3COC
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const double MM = 0.001;              // dữ liệu nhập mm → mô hình m
        private BitmapSource _texture;                // ảnh PNG đang dùng
        private Point3D _origin;                      // điểm đặt (m)
        private double _a;                            // cạnh (m)
        private bool _ready;

        // Camera quỹ đạo: mắt nằm trên mặt cầu bán kính _r quanh tâm khối
        private double _theta = -2.2, _phi = 0.5, _r = 4;
        private Point _lastMouse;
        public MainWindow()
        {
            InitializeComponent();
            //_origin = new Point3D(0, 0, 0);
        }
        private void btnDraw_Click(object sender, RoutedEventArgs e)
        {
            DrawScene(resetCamera: true);
        }
        /// <summary>
        /// Hàm vẽ cọc HCN : vẽ 1 cọc
        /// </summary>
        private GeometryModel3D DrawPile(Point3D origin_coc, double b_coc, double l_coc)
        {
            //bước 0: Khởi tạo đối tượng cọc 
            Pile CocHCN = new Pile(origin_coc, b_coc, l_coc);     
            // Bước 1–5: lưới
            MeshGeometry3D mesh = new MeshGeometry3D();
            //bước 1: khai báo tọa độ gốc
            Point3D Origin = origin_coc;
            //bước 2: Khai báo tọa độ đỉnh , trong đó Corners là các đỉnh (8 đỉnh)
            //kích thước cọc
            double b = CocHCN.B;//lấy thông tin cọc gán vào b
            double l = CocHCN.L;//lấy thông tin cọc gán vào b

            double h = b / 2;
            Point3D[] Corners = new Point3D[]
                {
                    new Point3D(Origin.X-h, Origin.Y-h, Origin.Z), //0
                    new Point3D(Origin.X+h, Origin.Y-h, Origin.Z), //1
                    new Point3D(Origin.X+h, Origin.Y+h, Origin.Z), //2
                    new Point3D(Origin.X-h, Origin.Y+h, Origin.Z), //3

                    new Point3D(Origin.X-h, Origin.Y-h, Origin.Z-l), //4
                    new Point3D(Origin.X+h, Origin.Y-h, Origin.Z-l), //5
                    new Point3D(Origin.X+h, Origin.Y+h, Origin.Z-l), //6
                    new Point3D(Origin.X-h, Origin.Y+h, Origin.Z-l), //7
                };
            //thêm các tọa độ đỉnh Corners vào thuộc tính Positions của mesh
            //mặt trước (front)
            mesh.Positions.Add(Corners[0]); //0
            mesh.Positions.Add(Corners[1]); //1
            mesh.Positions.Add(Corners[5]); //2
            mesh.Positions.Add(Corners[4]); //3
            //mặt phải (right)
            mesh.Positions.Add(Corners[1]); //4
            mesh.Positions.Add(Corners[2]); //5
            mesh.Positions.Add(Corners[6]); //6
            mesh.Positions.Add(Corners[5]); //7
            //mặt sau  (back)
            mesh.Positions.Add(Corners[2]); //8
            mesh.Positions.Add(Corners[3]); //9
            mesh.Positions.Add(Corners[7]); //10
            mesh.Positions.Add(Corners[6]); //11
            //mặt trái  (left)
            mesh.Positions.Add(Corners[3]); //12
            mesh.Positions.Add(Corners[0]); //13
            mesh.Positions.Add(Corners[4]); //14
            mesh.Positions.Add(Corners[7]); //15
            //mặt trên  (top)
            mesh.Positions.Add(Corners[4]); //16
            mesh.Positions.Add(Corners[5]); //17
            mesh.Positions.Add(Corners[6]); //18
            mesh.Positions.Add(Corners[7]); //19
            //mặt đáy  (bottom)
            mesh.Positions.Add(Corners[1]); //20
            mesh.Positions.Add(Corners[0]); //21
            mesh.Positions.Add(Corners[3]); //22
            mesh.Positions.Add(Corners[2]); //23
            //bước 3: khai báo Triangle indices cho từng mặt
            //mặt trước (front)
            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(1);
            mesh.TriangleIndices.Add(2);

            mesh.TriangleIndices.Add(0);
            mesh.TriangleIndices.Add(2);
            mesh.TriangleIndices.Add(3);
            //mặt right 
            mesh.TriangleIndices.Add(4);
            mesh.TriangleIndices.Add(5);
            mesh.TriangleIndices.Add(6);

            mesh.TriangleIndices.Add(4);
            mesh.TriangleIndices.Add(6);
            mesh.TriangleIndices.Add(7);
            //mặt back 
            mesh.TriangleIndices.Add(8);
            mesh.TriangleIndices.Add(9);
            mesh.TriangleIndices.Add(10);

            mesh.TriangleIndices.Add(8);
            mesh.TriangleIndices.Add(10);
            mesh.TriangleIndices.Add(11);
            //mặt left 
            mesh.TriangleIndices.Add(12);
            mesh.TriangleIndices.Add(13);
            mesh.TriangleIndices.Add(14);

            mesh.TriangleIndices.Add(12);
            mesh.TriangleIndices.Add(14);
            mesh.TriangleIndices.Add(15);
            //mặt top 
            mesh.TriangleIndices.Add(16);
            mesh.TriangleIndices.Add(17);
            mesh.TriangleIndices.Add(18);

            mesh.TriangleIndices.Add(16);
            mesh.TriangleIndices.Add(18);
            mesh.TriangleIndices.Add(19);
            //mặt bottom 
            mesh.TriangleIndices.Add(20);
            mesh.TriangleIndices.Add(21);
            mesh.TriangleIndices.Add(22);

            mesh.TriangleIndices.Add(20);
            mesh.TriangleIndices.Add(22);
            mesh.TriangleIndices.Add(23);

            ///bước 4, khai báo tọa độ texture
            //mặt trước front
            mesh.TextureCoordinates.Add(new Point(0, 1));
            mesh.TextureCoordinates.Add(new Point(1, 1));
            mesh.TextureCoordinates.Add(new Point(1, 0));
            mesh.TextureCoordinates.Add(new Point(0, 0));
            //mặt right 
            mesh.TextureCoordinates.Add(new Point(0, 1));
            mesh.TextureCoordinates.Add(new Point(1, 1));
            mesh.TextureCoordinates.Add(new Point(1, 0));
            mesh.TextureCoordinates.Add(new Point(0, 0));
            //mặt back 
            mesh.TextureCoordinates.Add(new Point(0, 1));
            mesh.TextureCoordinates.Add(new Point(1, 1));
            mesh.TextureCoordinates.Add(new Point(1, 0));
            mesh.TextureCoordinates.Add(new Point(0, 0));
            //mặt left 
            mesh.TextureCoordinates.Add(new Point(0, 1));
            mesh.TextureCoordinates.Add(new Point(1, 1));
            mesh.TextureCoordinates.Add(new Point(1, 0));
            mesh.TextureCoordinates.Add(new Point(0, 0));
            //mặt top 
            mesh.TextureCoordinates.Add(new Point(0, 1));
            mesh.TextureCoordinates.Add(new Point(1, 1));
            mesh.TextureCoordinates.Add(new Point(1, 0));
            mesh.TextureCoordinates.Add(new Point(0, 0));
            //mặt đáy bottom 
            mesh.TextureCoordinates.Add(new Point(0, 1));
            mesh.TextureCoordinates.Add(new Point(1, 1));
            mesh.TextureCoordinates.Add(new Point(1, 0));
            mesh.TextureCoordinates.Add(new Point(0, 0));
            /////bước 5: bỏ qua
            ///bước 6 gán vật liệu
            //vật liệu mặt ngoài (Material)
            MaterialGroup mat = new MaterialGroup();
            //khai báo vật liệu diffuse
            Brush brushblue = new SolidColorBrush(Color.FromRgb(0, 0, 255));
            //khai báo texture
            var img = new BitmapImage(
                  new Uri("Textures/caro_uv.png", UriKind.Relative));
            var brush_texture = new ImageBrush(img)
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, 0.2, 0.2)
            };   // 1 đơn vị UV = 1 ảnh
            brush_texture.Freeze();

            DiffuseMaterial diffuseMaterial = new DiffuseMaterial(brushblue);
            //khai báo vật liệu specular
            SpecularMaterial specularMaterial =
                new SpecularMaterial(new SolidColorBrush(Color.FromRgb(92, 92, 92)), 8);

            EmissiveMaterial emissive = new EmissiveMaterial(new SolidColorBrush(Colors.HotPink));
            //thêm vật liệu vào
            mat.Children.Add(diffuseMaterial);
            mat.Children.Add(specularMaterial);
            //mat.Children.Add(emissive);
            //đóng gói thành đối tượng GeometryModel3D cọc
            GeometryModel3D geo3d_coc = new GeometryModel3D(mesh, mat)
            {
                BackMaterial = new DiffuseMaterial(Brushes.Red)    // mặt sau màu đỏ: lộ lỗi thứ tự đỉnh
            };

            return geo3d_coc;//dữ liệu trả về của hàm
        }
        /// <summary>
        /// Hàm vẽ đài cọc (Nhiệm vụ 2)
        /// </summary>
        private void DrawPileCap()
        {

        }
        /// <summary>
        /// DrawScene Hàm vẽ tổng thể bối cảnh 3D
        /// </summary>
        /// <param name="resetCamera"></param>
        private void DrawScene(bool resetCamera = false)
        {
            

            // Bước cuối khai báo Scene
            var scene = new Model3DGroup();
            scene.Children.Add(SceneHelpers.Lights());
            ///VẼ ĐÀI DM1
            //vẽ cọc C1
            GeometryModel3D cocC1=DrawPile(new Point3D(3, 0, 0), 0.3, 10);
            scene.Children.Add(cocC1);
            //vẽ cọc C2
            GeometryModel3D cocC2 = DrawPile(new Point3D(3, 3, 0), 0.3, 10);
            scene.Children.Add(cocC2);
            //vẽ cọc C3
            GeometryModel3D cocC3= DrawPile(new Point3D(0, 3, 0), 0.3, 10);
            scene.Children.Add(cocC3);
            //vẽ đài cọc DM1 (tự code) (Nhiệm vụ 3)
            //tối thiểu vẽ 3 đài móng

            View3D.Children.Clear();
            View3D.Children.Add(new ModelVisual3D { Content = scene });
            UpdateCamera();
        }

        // ================================================================ CAMERA
        private void UpdateCamera()
        {
            var target = new Point3D(_origin.X, _origin.Y, _origin.Z + _a / 2);   // nhìn vào tâm khối
            var eye = target + new Vector3D(_r * Math.Cos(_phi) * Math.Cos(_theta),
                                            _r * Math.Cos(_phi) * Math.Sin(_theta),
                                            _r * Math.Sin(_phi));
            View3D.Camera = new PerspectiveCamera(eye, target - eye, new Vector3D(0, 0, 1), 45)
            { NearPlaneDistance = 0.01, FarPlaneDistance = 1000 };
        }

        private void View_MouseDown(object sender, MouseButtonEventArgs e) => _lastMouse = e.GetPosition(this);


        private void View_MouseMove(object sender, MouseEventArgs e)
        {
            Point p = e.GetPosition(this);
            if (e.RightButton == MouseButtonState.Pressed)
            {
                _theta -= (p.X - _lastMouse.X) * 0.008;
                _phi = Math.Clamp(_phi + (p.Y - _lastMouse.Y) * 0.008, -1.4, 1.4);
                UpdateCamera();
            }
            _lastMouse = p;
        }

        private void View_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            _r = Math.Clamp(_r * (e.Delta > 0 ? 0.9 : 1 / 0.9), 0.3, 200);
            UpdateCamera();
        }
    }
}