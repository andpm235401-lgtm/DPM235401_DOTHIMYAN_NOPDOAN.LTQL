using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class HoaDon_DTO
    {
        private int maHoaDon;
        private DateTime ngayVao;
        private DateTime? ngayRa;
        private int trangThai;
        private int maBan;
        private string nguoiBan;
        private double tongTien;

        public int MaHoaDon { get => maHoaDon; set => maHoaDon = value; }
        public DateTime NgayVao { get => ngayVao; set => ngayVao = value; }
        public DateTime? NgayRa { get => ngayRa; set => ngayRa = value; }
        public int TrangThai { get => trangThai; set => trangThai = value; }
        public int MaBan { get => maBan; set => maBan = value; }
        public string NguoiBan { get => nguoiBan; set => nguoiBan = value; }
        public double TongTien { get => tongTien; set => tongTien = value; }
    }
}
