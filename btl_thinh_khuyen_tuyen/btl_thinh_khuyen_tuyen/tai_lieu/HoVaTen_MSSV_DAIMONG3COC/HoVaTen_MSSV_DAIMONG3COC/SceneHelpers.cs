// Bài mẫu: vẽ hình lập phương 3D có màu và texture PNG – Đồ họa máy tính (HUCE)
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
//
// Các hình phụ để quan sát: đèn, trục tọa độ, pháp tuyến, dấu điểm đặt. Không phải nội dung chính của bài.
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace HoVaTen_MSSV_DAIMONG3COC
{
    public static class SceneHelpers
    {
        public static Model3DGroup Lights()
        {
            var g = new Model3DGroup();
            g.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(90, 90, 90)));
            g.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(200, 200, 200), new Vector3D(1, 2, -3)));
            g.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(80, 80, 80), new Vector3D(-2, -1, -1)));
            return g;
        }



    }
}
