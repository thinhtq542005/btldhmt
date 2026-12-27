// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Từ Quang Thịnh – 0313068 – Lớp 68TH1
// AI-assisted: Claude, 26/12/2026, sinh toàn bộ tệp (mô hình mới, mở, lưu, hỏi khi chưa lưu, sửa lưới và tầng), đã sửa/kiểm chứng: đọc/ghi tệp và sửa lưới nằm ở Core có kiểm thử; phần giao diện biên dịch thử, chạy thật do sinh viên kiểm. 27/12/2026: tiêu đề cửa sổ ghi rõ chủ đề A, C, D.
using System.IO;
using System.Windows;
using Microsoft.Win32;
using EtabsMini.Core;
using EtabsMini.Core.Drawing;
using EtabsMini.Core.IO;

namespace btl_thinh_khuyen_tuyen;

public partial class MainWindow
{
    private const string FileFilter = "Mô hình ETABS Mini (*" + ModelFile.Extension + ")|*" + ModelFile.Extension + "|Tất cả (*.*)|*.*";
    private string _filePath;                          // null: chưa lưu lần nào
    private IUndoableCommand _savedMark;               // lệnh gần nhất tại thời điểm lưu

    private bool IsDirty => !ReferenceEquals(_undo.Last, _savedMark);
    private void UpdateTitle() => Title = $"{(IsDirty ? "● " : "")}{(_filePath == null ? "Chưa đặt tên" : Path.GetFileName(_filePath))} – ETABS Mini (Thịnh: A, C, D) – Đề 1 – HUCE";

    /// <summary>Có thay đổi chưa lưu thì hỏi. Trả về false nếu người dùng muốn dừng lại.</summary>
    private bool ConfirmDiscard()
    {
        if (!IsDirty) return true;
        return MessageBox.Show(this, "Mô hình có thay đổi chưa lưu. Lưu trước khi tiếp tục?", "ETABS Mini", MessageBoxButton.YesNoCancel, MessageBoxImage.Question) switch
        {
            MessageBoxResult.Yes => SaveModel(false),
            MessageBoxResult.No => true,
            _ => false
        };
    }

    /// <summary>Thay mô hình đang mở: lịch sử Undo bắt đầu lại từ đầu.</summary>
    private void Replace(ModelState state, string path, string message)
    {
        _undo.Clear(); _savedMark = null; _filePath = path;
        _cbLevel.SelectedIndex = -1; _cbFrame.SelectedIndex = -1;
        _model.RestoreState(state);
        SetTool(DrawTool.Select); UpdateTitle(); SetStatus(message);
    }

    private void NewModel()
    {
        if (!ConfirmDiscard()) return;
        var dlg = new NewModelDialog { Owner = this };
        if (dlg.ShowDialog() == true) Replace(dlg.Result.CaptureState(), null, "Đã tạo mô hình mới. Chọn công cụ ở cột bên trái để bắt đầu vẽ.");
    }

    private void OpenSample() { if (ConfirmDiscard()) Replace(ModelFactory.CreateHouse3x4().CaptureState(), null, "Đã mở nhà mẫu 3 nhịp × 4 nhịp × 3 tầng."); }

    private void OpenModel()
    {
        if (!ConfirmDiscard()) return;
        var dlg = new OpenFileDialog { Title = "Mở mô hình", Filter = FileFilter };
        if (dlg.ShowDialog(this) != true) return;
        try { Replace(ModelFile.Load(dlg.FileName), dlg.FileName, "Đã mở " + Path.GetFileName(dlg.FileName) + "."); }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            SetStatus("Không mở được tệp: " + ex.Message, true);
            MessageBox.Show(this, ex.Message, "Không mở được tệp", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private bool SaveModel(bool saveAs)
    {
        string path = _filePath;
        if (path == null || saveAs)
        {
            var dlg = new SaveFileDialog { Title = "Lưu mô hình", Filter = FileFilter, DefaultExt = ModelFile.Extension, FileName = path == null ? "MoHinh" + ModelFile.Extension : Path.GetFileName(path) };
            if (dlg.ShowDialog(this) != true) return false;
            path = dlg.FileName;
        }
        try
        {
            ModelFile.Save(_model, path);
            _filePath = path; _savedMark = _undo.Last; UpdateTitle(); SetStatus("Đã lưu " + Path.GetFileName(path) + ".");
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus("Không lưu được: " + ex.Message, true);
            MessageBox.Show(this, ex.Message, "Không lưu được tệp", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    private void EditGrid()
    {
        var dlg = new GridStoryDialog(_model) { Owner = this };
        if (dlg.ShowDialog() != true) return;
        int before = _model.Elements.Count;
        _undo.Do(new ReplaceStateCommand(_model, dlg.Result));
        int diff = _model.Elements.Count - before;
        SetStatus($"Đã cập nhật lưới và tầng{(diff == 0 ? "" : diff > 0 ? $", thêm {diff} cấu kiện" : $", bớt {-diff} cấu kiện")} (Ctrl+Z để hoàn tác).");
    }
}
