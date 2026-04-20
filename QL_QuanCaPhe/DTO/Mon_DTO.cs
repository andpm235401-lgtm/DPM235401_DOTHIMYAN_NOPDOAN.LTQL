using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class Mon_DTO
    {
        private int maMon;
        private string tenMon;
        private int maLoai;
        private decimal donGia;

        public int MaMon { get => maMon; set => maMon = value; }
        public string TenMon { get => tenMon; set => tenMon = value; }
        public int MaLoai { get => maLoai; set => maLoai = value; }
        public decimal DonGia { get => donGia; set => donGia = value; }
    }
}
