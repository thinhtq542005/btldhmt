using System.Collections.Generic;

namespace KT1_LuoiTruc_0313068
{
    /// <summary>
    /// Tập cột được lưu theo CHỈ SỐ TRỤC (i, j) – không lưu theo pixel.
    /// Nhờ vậy zoom, pan hay đổi kích thước cửa sổ thì cột vẫn nằm đúng giao điểm trục.
    /// </summary>
    public sealed class ColumnSet
    {
        private readonly HashSet<(int I, int J)> _set = new();

        public int Count => _set.Count;

        public IReadOnlyCollection<(int I, int J)> Items => _set;

        public bool Contains((int I, int J) key) => _set.Contains(key);

        /// <summary>Thêm cột nếu chưa có, xóa nếu đã có. Trả về true nếu vừa THÊM.</summary>
        public bool Toggle((int I, int J) key)
        {
            if (_set.Add(key)) return true;
            _set.Remove(key);
            return false;
        }

        public void Clear() => _set.Clear();

        /// <summary>Danh sách vị trí cột theo tên trục, sắp xếp theo trục Y rồi trục X (A-1, A-4, B-2, …).</summary>
        public List<string> Names(GridSystem g)
        {
            var list = new List<(int I, int J)>(_set);
            list.Sort((a, b) => a.J != b.J ? a.J.CompareTo(b.J) : a.I.CompareTo(b.I));
            var names = new List<string>(list.Count);
            foreach (var (i, j) in list) names.Add($"{g.NameY(j)}-{g.NameX(i)}");
            return names;
        }
    }
}
