// ============================================================================
//  Học phần  : Đồ họa máy tính (Computer Graphics)
//  Bài       : Lab 06b (Buổi 6) – Ví dụ layout cơ bản của WPF
//  Tệp       : MainWindow.xaml.cs
//  Giảng viên: ThS. Nguyễn Văn Hải – hainv1@huce.edu.vn
//  Đơn vị    : NCM Tin học Xây dựng – Trường Đại học Xây dựng Hà Nội (HUCE)
// ============================================================================

using System;
using System.Windows;
using System.Windows.Controls;

namespace Lab06b_LayoutCoBan
{
    /// <summary>Danh sách ví dụ bên trái; chọn một mục → Frame nạp trang Pages/Pxx_….xaml tương ứng (trang 11 có code-behind để đổi theme).</summary>
    public partial class MainWindow : Window
    {
        private static readonly (string Title, string File)[] Pages =
        {
            ("01. Margin, Padding, Alignment", "P01_MarginPaddingAlignment.xaml"),
            ("02. StackPanel",                 "P02_StackPanel.xaml"),
            ("03. WrapPanel",                  "P03_WrapPanel.xaml"),
            ("04. DockPanel",                  "P04_DockPanel.xaml"),
            ("05. Grid: hàng, cột, star sizing", "P05_Grid.xaml"),
            ("06. Grid: biểu mẫu thuộc tính",  "P06_GridForm.xaml"),
            ("07. UniformGrid",                "P07_UniformGrid.xaml"),
            ("08. Canvas và layout panel",     "P08_CanvasVsLayout.xaml"),
            ("09. ScrollViewer, Viewbox",      "P09_ScrollViewerViewbox.xaml"),
            ("10. Kết hợp: khung ứng dụng",    "P10_AppShell.xaml"),
            ("11. Màu chính – phụ, theme",     "P11_ColorStyles.xaml")
        };

        public MainWindow()
        {
            InitializeComponent();
            foreach (var p in Pages) PageList.Items.Add(p.Title);
            PageList.SelectedIndex = 0;
        }

        private void PageList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int i = PageList.SelectedIndex;
            if (i < 0) return;
            PageFrame.Navigate(new Uri("Pages/" + Pages[i].File, UriKind.Relative));
        }
    }
}
