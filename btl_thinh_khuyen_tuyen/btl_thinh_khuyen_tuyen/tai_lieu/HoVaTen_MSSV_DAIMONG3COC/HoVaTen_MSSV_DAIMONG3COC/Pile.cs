using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace HoVaTen_MSSV_DAIMONG3COC
{
    public class Pile
    {
        //field - trường
        private double b;  ///bề rộng cọc
        private double l;  ///chiều dài cọc
        private Point3D origin; //vị trí điểm đặt

        //property thuộc tính
        public double B 
        {
            get { return b; }
            set { b = value; }
        }
        public double L
        {
            get { return l; }
            set { l = value; }
        }
        public Point3D Origin 
        {
            get { return origin; }
            set { origin = value; }
        }
        //Constructor - hàm khởi
        /// <summary>
        /// Hàm khởi tạo cọc với đầu vào (parameter) là 
        ///     _insert: tọa độ chèn người dùng đưa vào
        ///     kích thước: _b, _l
        /// </summary>
        public Pile(Point3D _insert, double _b, double _l) 
        { 
            //lấy dữ liệu người dùng đưa vào để khởi tạo
            origin = _insert;
            b= _b;
            l= _l;
            //khởi tạo đối tượng 3D (buổi sau bổ sung sau)
        }
    }
}
