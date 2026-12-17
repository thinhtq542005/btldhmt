// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : Models/StoryNode.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System.Collections.ObjectModel;

namespace Lab06_MiniProject3D_UI.Models
{
    /// <summary>
    /// Nút "tầng" trong cây mô hình. ObservableCollection phát sự kiện CollectionChanged
    /// khi thêm/xóa phần tử → TreeView tự thêm/xóa dòng tương ứng.
    /// </summary>
    public class StoryNode
    {
        public StoryNode(string name, double elevation)
        {
            Name = name;
            Elevation = elevation;
        }

        public string Name { get; }
        public double Elevation { get; }   // cao độ sàn (mm)
        public string Header => $"{Name}  (+{Elevation / 1000:0.000})";
        public ObservableCollection<StructuralItem> Elements { get; } = new();

        public StructuralItem Add(StructuralItem item)
        {
            item.Story = this;
            Elements.Add(item);
            return item;
        }
    }
}
