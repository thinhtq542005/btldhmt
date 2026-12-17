"""Sinh phần khung (sao từ dự án mẫu Lab 05, đổi namespace) và MainWindow.xaml cho 3 project ôn tập."""
import os, re, sys
SRC = "/home/claude/lab05x/src/Lab05_TH1_BanVe2DMCDAMHCN_MSSV_69TH23/Lab05_TH1_BanVe2DMCDAMHCN_MSSV_69TH23"
OLDNS = "Lab05_TH1_BanVe2DMCDAMHCN_MSSV_69TH23"
HERE = os.path.dirname(os.path.abspath(__file__))

XAML = '''<Window x:Class="{ns}.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:{ns}"
        Title="{title}" Height="760" Width="1240" MinHeight="560" MinWidth="900"
        WindowStartupLocation="CenterScreen" Loaded="Window_Loaded">

    <Window.Resources>
        <Style x:Key="PanelTitle" TargetType="TextBlock">
            <Setter Property="FontWeight" Value="Bold" />
            <Setter Property="Margin" Value="0,8,0,4" />
        </Style>
        <Style x:Key="Field" TargetType="TextBox">
            <Setter Property="Margin" Value="0,2,0,4" />
        </Style>
        <Style x:Key="LogBox" TargetType="TextBox">
            <Setter Property="IsReadOnly" Value="True" />
            <Setter Property="FontFamily" Value="Consolas" />
            <Setter Property="FontSize" Value="13" />
            <Setter Property="TextWrapping" Value="Wrap" />
            <Setter Property="VerticalScrollBarVisibility" Value="Auto" />
        </Style>
    </Window.Resources>

    <DockPanel>
        <!-- ===== Bảng nhập liệu bên trái ===== -->
        <DockPanel DockPanel.Dock="Left" Width="340" Margin="8">
            <StackPanel DockPanel.Dock="Bottom">
                <CheckBox x:Name="ChkSymbols" Content="Hiện ký hiệu tham số thay cho con số" Margin="0,8,0,0" Click="BtnDraw_Click" />
                <UniformGrid Columns="2" Margin="0,8,0,0">
                    <Button Content="Zoom Extents" Margin="0,0,4,0" Click="BtnZoomExtents_Click" />
                    <Button Content="Xuất ảnh PNG…" Click="BtnExport_Click" />
                </UniformGrid>
                <TextBlock Style="{{StaticResource PanelTitle}}" Text="Trạng thái" />
                <TextBlock x:Name="TxtCursor" FontFamily="Consolas" Text="–" />
                <TextBlock x:Name="TxtScale" FontFamily="Consolas" Text="–" />
            </StackPanel>

            <TabControl x:Name="TabInput">
                <TabItem Header="{tab}">
                    <ScrollViewer VerticalScrollBarVisibility="Auto">
                        <Grid Margin="6">
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width="190" />
                                <ColumnDefinition Width="*" />
                            </Grid.ColumnDefinitions>
                            <Grid.RowDefinitions>
{rowdefs}
                            </Grid.RowDefinitions>
{rows}
                            <Button Grid.Row="{rb}" Grid.ColumnSpan="2" Content="{button}" Margin="0,8,0,0" Click="BtnDraw_Click" />
                            <TextBlock Grid.Row="{rt}" Grid.ColumnSpan="2" Style="{{StaticResource PanelTitle}}" Text="{logtitle}" />
                            <TextBox Grid.Row="{rl}" Grid.ColumnSpan="2" x:Name="TxtLog" Style="{{StaticResource LogBox}}" Height="{logh}" />
                        </Grid>
                    </ScrollViewer>
                </TabItem>
            </TabControl>
        </DockPanel>

        <!-- ===== Vùng vẽ: lăn chuột = zoom tại con trỏ; giữ chuột phải / chuột giữa = pan ===== -->
        <Border BorderBrush="Gray" BorderThickness="1" Margin="0,8,8,8">
            <local:DrawingView x:Name="View" />
        </Border>
    </DockPanel>
</Window>
'''

PROJECTS = {
    "OnTap2D_Bai1_DamSan": dict(
        bai="Ôn tập vẽ 2D – Bài 1: Mặt cắt dầm chữ nhật liền sàn, có nét cắt lìa (break line)",
        title="Ôn tập 2D – Bài 1: Mặt cắt dầm chữ nhật liền sàn (có nét cắt lìa)", tab="Dầm liền sàn",
        button="Vẽ mặt cắt dầm – sàn", logtitle="Kiểm tra cấu tạo", logh=190,
        fields=[("Bề rộng sườn b (mm)", "TxtB", "220"), ("Chiều cao dầm h (mm)", "TxtH", "400"), ("Chiều dày sàn h_f (mm)", "TxtHf", "100"),
                ("Đoạn sàn thể hiện e (mm)", "TxtExt", "250"), ("Lớp bảo vệ c (mm)", "TxtCover", "25"), ("Ø cốt đai (mm)", "TxtStirrup", "6"),
                ("Bước đai (mm)", "TxtStirrupS", "200"), ("Số thanh trên", "TxtTopN", "2"), ("Ø thép trên (mm)", "TxtTopD", "16"),
                ("Số thanh dưới chạy suốt", "TxtBotN", "2"), ("Số thanh dưới gia cường", "TxtExtraN", "1"), ("Ø thép dưới (mm)", "TxtBotD", "18")]),
    "OnTap2D_Bai2_MongDon": dict(
        bai="Ôn tập vẽ 2D – Bài 2: Móng đơn – mặt cắt và mặt bằng bố trí cốt thép",
        title="Ôn tập 2D – Bài 2: Móng đơn – mặt cắt và mặt bằng bố trí cốt thép", tab="Móng đơn",
        button="Vẽ móng đơn", logtitle="Thống kê và kiểm tra", logh=230,
        fields=[("Cạnh đáy A – phương x (mm)", "TxtA", "2000"), ("Cạnh đáy B – phương y (mm)", "TxtB", "1600"), ("Chiều cao móng H (mm)", "TxtH", "500"),
                ("Chiều cao mép móng h₁ (mm)", "TxtH1", "250"), ("Cột b_c – phương x (mm)", "TxtBc", "300"), ("Cột h_c – phương y (mm)", "TxtHc", "220"),
                ("Lớp bảo vệ c (mm)", "TxtCover", "50"), ("Ø thép phương x (mm)", "TxtDiaX", "12"), ("Bước thép phương x (mm)", "TxtSX", "150"),
                ("Ø thép phương y (mm)", "TxtDiaY", "12"), ("Bước thép phương y (mm)", "TxtSY", "200"), ("Ø thép chờ cột (mm)", "TxtColDia", "18")]),
    "OnTap2D_Bai3_CocKhoanNhoi": dict(
        bai="Ôn tập vẽ 2D – Bài 3: Mặt cắt ngang cọc khoan nhồi tiết diện tròn",
        title="Ôn tập 2D – Bài 3: Mặt cắt ngang cọc khoan nhồi tiết diện tròn", tab="Cọc khoan nhồi",
        button="Vẽ mặt cắt cọc", logtitle="Tọa độ và kiểm tra", logh=250,
        fields=[("Đường kính cọc D (mm)", "TxtD", "1000"), ("Lớp bảo vệ c (mm)", "TxtCover", "75"), ("Số thanh thép chủ n", "TxtN", "16"),
                ("Ø thép chủ (mm)", "TxtMainD", "22"), ("Ø đai xoắn (mm)", "TxtSpiralD", "10"), ("Bước đai xoắn (mm)", "TxtSpiralS", "200"),
                ("Ø đai gia cường (mm)", "TxtRingD", "16"), ("Bước đai gia cường (mm)", "TxtRingS", "2000"), ("Số ống siêu âm", "TxtTubeN", "3"),
                ("Đường kính ngoài ống (mm)", "TxtTubeD", "60")]),
}


def write(path, text, bom=True):
    with open(path, "w", encoding="utf-8-sig" if bom else "utf-8", newline="\r\n") as f:
        f.write(text)


for ns, cfg in PROJECTS.items():
    d = os.path.join(HERE, ns)
    # 1. Khung của dự án mẫu Lab 05: giữ nguyên mã, chỉ đổi namespace và dòng "Bài" ở đầu tệp
    for f in ("P2.cs", "DimensionSpec.cs", "Painter.cs", "DrawingView.cs", "Hatch.cs", "Scene.cs", "App.xaml", "App.xaml.cs", "AssemblyInfo.cs"):
        t = open(os.path.join(SRC, f), encoding="utf-8-sig").read().replace("\r\n", "\n").replace(OLDNS, ns)
        t = re.sub(r"//  Bài       : .*", "//  Bài       : " + cfg["bai"] + " (khung lấy từ dự án mẫu Lab 05)", t)
        write(os.path.join(d, f), t)
    write(os.path.join(d, ns + ".csproj"), open(os.path.join(SRC, OLDNS + ".csproj"), encoding="utf-8-sig").read().replace("\r\n", "\n"))
    write(os.path.join(d, ns + ".slnx"), f'<Solution>\n  <Project Path="{ns}.csproj" />\n</Solution>\n', bom=False)
    # 2. MainWindow.xaml
    n = len(cfg["fields"])
    rowdefs = "\n".join('                                <RowDefinition Height="Auto" />' for _ in range(n + 3))
    rows = "\n".join(
        f'                            <TextBlock Grid.Row="{i}" Text="{lab}" VerticalAlignment="Center" />\n'
        f'                            <TextBox Grid.Row="{i}" Grid.Column="1" x:Name="{name}" Style="{{StaticResource Field}}" Text="{val}" />'
        for i, (lab, name, val) in enumerate(cfg["fields"]))
    write(os.path.join(d, "MainWindow.xaml"), XAML.format(ns=ns, title=cfg["title"], tab=cfg["tab"], rowdefs=rowdefs, rows=rows, rb=n, rt=n + 1, rl=n + 2,
                                                         button=cfg["button"], logtitle=cfg["logtitle"], logh=cfg["logh"]))
    # 3. Tệp do giảng viên viết thêm (mô hình, bản vẽ, MainWindow.xaml.cs): chuẩn hóa BOM + CRLF
    for f in os.listdir(d):
        if f.endswith(".cs") and f not in ("P2.cs", "DimensionSpec.cs", "Painter.cs", "DrawingView.cs", "Hatch.cs", "Scene.cs", "App.xaml.cs", "AssemblyInfo.cs"):
            t = open(os.path.join(d, f), encoding="utf-8-sig").read().replace("\r\n", "\n")
            write(os.path.join(d, f), t)
    print("ok", ns, sorted(os.listdir(d)))
