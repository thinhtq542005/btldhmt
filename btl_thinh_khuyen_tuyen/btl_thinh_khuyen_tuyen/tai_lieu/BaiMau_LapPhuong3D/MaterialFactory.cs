// Bài mẫu: vẽ hình lập phương 3D có màu và texture PNG – Đồ họa máy tính (HUCE)
// Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn – NCM Tin học Xây dựng
//
// BƯỚC 6 – GÁN VẬT LIỆU. Vật liệu (Material) quyết định màu của bề mặt khi được chiếu sáng.
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace BaiMau_LapPhuong3D;

public static class MaterialFactory
{
    /// <summary>Vật liệu một màu: DiffuseMaterial + cọ màu đặc.</summary>
    public static Material Color(Color color) => new DiffuseMaterial(new SolidColorBrush(color));

    /// <summary>
    /// Vật liệu texture: DiffuseMaterial + ImageBrush. WPF dùng TextureCoordinates của lưới để biết
    /// điểm (u; v) nào của ảnh dán vào đỉnh nào.
    /// </summary>
    public static Material Texture(BitmapSource image) => new DiffuseMaterial(new ImageBrush(image));

    /// <summary>
    /// Texture LẶP LẠI (dùng khi UV vượt quá 1, ví dụ 1 ảnh cho mỗi mét chiều dài).
    /// Mặc định WPF co giãn ảnh theo hình bao của toàn bộ TextureCoordinates; đặt Viewport tuyệt đối
    /// (0; 0; 1; 1) và TileMode = Tile thì mỗi ô UV dài 1 đơn vị là một ảnh.
    /// </summary>
    public static Material TextureTiled(BitmapSource image) => new DiffuseMaterial(new ImageBrush(image)
    {
        ViewportUnits = BrushMappingMode.Absolute,
        Viewport = new System.Windows.Rect(0, 0, 1, 1),
        TileMode = TileMode.Tile
    });

    /// <summary>Texture phủ lên màu: lớp dưới là màu, lớp trên là ảnh có độ trong suốt opacity (0…1).</summary>
    public static Material ColorAndTexture(Color color, BitmapSource image, double opacity)
    {
        var group = new MaterialGroup();
        group.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
        group.Children.Add(new DiffuseMaterial(new ImageBrush(image) { Opacity = opacity }));
        return group;
    }

    /// <summary>
    /// Đọc ảnh PNG từ đĩa. CacheOption = OnLoad: đọc xong đóng tệp ngay (không khóa tệp ảnh).
    /// Freeze(): ảnh bất biến, dùng chung an toàn.
    /// </summary>
    public static BitmapSource LoadPng(string path)
    {
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.UriSource = new Uri(Path.GetFullPath(path));
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
    }
}
