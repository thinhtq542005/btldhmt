// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06 (Buổi 6) – Thiết kế giao diện người dùng và hoạt ảnh
//  Tệp       : ViewModels/MainViewModel.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab06_MiniProject3D_UI.Models;

namespace Lab06_MiniProject3D_UI.ViewModels
{
    /// <summary>
    /// ViewModel của cửa sổ chính (mẫu MVVM: Model – View – ViewModel).
    ///   • View (MainWindow.xaml) chỉ BIND vào thuộc tính và lệnh ở đây, không chứa nghiệp vụ.
    ///   • [ObservableProperty] sinh thuộc tính có thông báo thay đổi.
    ///   • [RelayCommand] sinh thuộc tính ICommand tên ...Command để gắn vào nút bấm.
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        public MainViewModel()
        {
            var t1 = new StoryNode("Tầng 1", 0);
            var t2 = new StoryNode("Tầng 2", 3600);
            foreach (var t in new[] { t1, t2 })
            {
                for (int i = 1; i <= 4; i++)
                    t.Add(new StructuralItem(ElementKind.Column, $"C{i}", "400×400", "B25", 3600));
                t.Add(new StructuralItem(ElementKind.Beam, "D1", "300×600", "B25", 6000));
                t.Add(new StructuralItem(ElementKind.Beam, "D2", "300×600", "B25", 6000));
                t.Add(new StructuralItem(ElementKind.Slab, "S1", "dày 150", "B25", 6000));
            }
            Stories.Add(t1);
            Stories.Add(t2);
        }

        // ------------------------------------------------------------------ dữ liệu
        public ObservableCollection<StoryNode> Stories { get; } = new();

        public string[] Materials { get; } = { "B20", "B25", "B30", "B35", "CB400-V", "SS400" };

        public int ElementCount => Stories.Sum(s => s.Elements.Count);

        // ------------------------------------------------------------------ trạng thái giao diện
        [ObservableProperty] private string _activeTool = "Chọn";
        [ObservableProperty] private string _viewMode = "Mặt bằng";
        [ObservableProperty] private string _cursorText = "x = –    y = –";
        [ObservableProperty] private bool _snapEnabled = true;
        [ObservableProperty] private bool _isPropertyPanelOpen = true;

        // Khi SelectedElement đổi: báo cho lệnh Xóa kiểm tra lại CanExecute (nút Xóa sáng/mờ)
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DeleteElementCommand))]
        private StructuralItem? _selectedElement;

        /// <summary>View đăng ký sự kiện này để hiện toast notification (thông báo nổi) có hoạt ảnh.</summary>
        public event Action<string>? ToastRequested;

        // Phương thức partial do source generator gọi sau khi ActiveTool đổi giá trị
        partial void OnActiveToolChanged(string value) => ToastRequested?.Invoke($"Công cụ: {value}");

        partial void OnViewModeChanged(string value) => ToastRequested?.Invoke($"Chế độ xem: {value}");

        // ------------------------------------------------------------------ lệnh
        [RelayCommand]                                   // → SelectToolCommand
        private void SelectTool(string tool) => ActiveTool = tool;

        [RelayCommand]                                   // → SelectViewCommand
        private void SelectView(string view) => ViewMode = view;

        [RelayCommand]                                   // → TogglePropertyPanelCommand
        private void TogglePropertyPanel() => IsPropertyPanelOpen = !IsPropertyPanelOpen;

        [RelayCommand]                                   // → AddColumnCommand
        private void AddColumn()
        {
            var story = SelectedElement?.Story ?? Stories[0];
            int n = story.Elements.Count(e => e.Kind == ElementKind.Column) + 1;
            SelectedElement = story.Add(new StructuralItem(ElementKind.Column, $"C{n}", "400×400", "B25", 3600));
            OnPropertyChanged(nameof(ElementCount));
            ToastRequested?.Invoke($"Đã thêm {SelectedElement.Name} vào {story.Name}");
        }

        [RelayCommand(CanExecute = nameof(CanDeleteElement))]   // → DeleteElementCommand
        private void DeleteElement()
        {
            var item = SelectedElement!;
            item.Story?.Elements.Remove(item);
            SelectedElement = null;
            OnPropertyChanged(nameof(ElementCount));
            ToastRequested?.Invoke($"Đã xóa {item.Name}");
        }

        private bool CanDeleteElement() => SelectedElement is not null;
    }
}
