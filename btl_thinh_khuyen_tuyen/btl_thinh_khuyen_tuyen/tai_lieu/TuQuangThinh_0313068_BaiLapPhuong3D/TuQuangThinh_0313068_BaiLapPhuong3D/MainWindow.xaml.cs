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

namespace TuQuangThinh_0313068_BaiLapPhuong3D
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
            Draw(resetCamera: true);
        }
        private void Draw(bool resetCamera = false)
        {
            // Bước 1–5: lưới
            MeshGeometry3D mesh = new MeshGeometry3D();
            //bước 1: khai báo tọa độ gốc
            double x = 0; double y = 0; double z = 0;
            Point3D Origin = new Point3D(x, y, z);
            _origin = Origin;
            //bước 2: Khai báo tọa độ đỉnh , trong đó Corners là các đỉnh (8 đỉnh)
            double a = 10; //kích thước hình lập phương a X a X a
            _a = a;
            double h = a / 2;
            Point3D[] Corners = new Point3D[]
                {
                    new Point3D(Origin.X-h, Origin.Y-h, Origin.Z), //0
                    new Point3D(Origin.X+h, Origin.Y-h, Origin.Z), //1
                    new Point3D(Origin.X+h, Origin.Y+h, Origin.Z), //2
                    new Point3D(Origin.X-h, Origin.Y+h, Origin.Z), //3

                    new Point3D(Origin.X-h, Origin.Y-h, Origin.Z+a), //4
                    new Point3D(Origin.X+h, Origin.Y-h, Origin.Z+a), //5
                    new Point3D(Origin.X+h, Origin.Y+h, Origin.Z+a), //6
                    new Point3D(Origin.X-h, Origin.Y+h, Origin.Z+a), //7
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

            ///bước 4,5: bỏ qua
            ///bước 6 gán vật liệu
            //vật liệu mặt ngoài (Material)
            MaterialGroup mat = new MaterialGroup();
            //khai báo vật liệu diffuse
            Brush brushRed = new SolidColorBrush(Color.FromRgb(0, 0, 255));
            DiffuseMaterial diffuseMaterial = new DiffuseMaterial(brushRed);
            //khai báo vật liệu specular
            SpecularMaterial specularMaterial =
                new SpecularMaterial(new SolidColorBrush(Colors.LightGray), 8);
            //thêm vật liệu vào
            mat.Children.Add(diffuseMaterial);
            // khai báo cube
            GeometryModel3D cube = new GeometryModel3D(mesh, mat)
            {
                BackMaterial = new DiffuseMaterial(Brushes.Red)    // mặt sau màu đỏ: lộ lỗi thứ tự đỉnh
            };

            // Bước cuối khai báo Scene
            var scene = new Model3DGroup();
            scene.Children.Add(SceneHelpers.Lights());
            scene.Children.Add(cube);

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