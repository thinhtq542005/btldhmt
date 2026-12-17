// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : Models/StructuralItem.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using CommunityToolkit.Mvvm.ComponentModel;

namespace Lab06_MiniProject3D_UI.Models
{
    /// <summary>Loại cấu kiện – Buổi 12 sẽ thay bằng cây kế thừa StructuralElement → Column, Beam, Slab.</summary>
    public enum ElementKind { Column, Beam, Slab }

    /// <summary>
    /// Một cấu kiện trong cây mô hình (bản rút gọn cho Buổi 6, chỉ phục vụ giao diện).
    /// ObservableObject + [ObservableProperty]: source generator của CommunityToolkit.Mvvm sinh ra
    /// thuộc tính công khai (Name, Section, …) có phát sự kiện PropertyChanged → giao diện tự cập nhật.
    /// Lớp phải khai báo partial để trình sinh mã thêm phần còn lại vào.
    /// </summary>
    public partial class StructuralItem : ObservableObject
    {
        public StructuralItem(ElementKind kind, string name, string section, string material, double length)
        {
            Kind = kind;
            Name = name;            // gán qua thuộc tính sinh tự động, không gán trực tiếp vào trường
            Section = section;
            Material = material;
            Length = length;
        }

        public ElementKind Kind { get; }

        /// <summary>Tên hiển thị tiếng Việt của loại cấu kiện.</summary>
        public string KindName => Kind switch
        {
            ElementKind.Column => "Cột",
            ElementKind.Beam => "Dầm",
            _ => "Sàn"
        };

        [ObservableProperty] private string _name = "";      // → public string Name { get; set; }
        [ObservableProperty] private string _section = "";   // ví dụ "400×400", "300×600", "dày 150"
        [ObservableProperty] private string _material = "";  // "B25", "B30", …
        [ObservableProperty] private double _length;      // mm (cột: chiều cao, dầm: nhịp, sàn: cạnh dài)

        /// <summary>Tầng chứa cấu kiện – để lệnh Xóa biết xóa khỏi danh sách nào.</summary>
        public StoryNode? Story { get; set; }
    }
}
