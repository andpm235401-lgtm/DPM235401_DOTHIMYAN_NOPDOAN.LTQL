using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietHoaDon_DTO
    {
        private int maChiTiet;
        private string tenMon;
        private int soLuong;
        private double donGia;
        private double thanhTien;
        private string ghiChu;
        private int maBan; 
        private int maMon;

        public int MaChiTiet { get => maChiTiet; set => maChiTiet = value; }
        public string TenMon { get => tenMon; set => tenMon = value; }
        public int SoLuong { get => soLuong; set => soLuong = value; }
        public double DonGia { get => donGia; set => donGia = value; }
        public double ThanhTien { get => thanhTien; set => thanhTien = value; }
        public string GhiChu { get => ghiChu; set => ghiChu = value; }
        public int MaBan { get => maBan; set => maBan = value; }
        public int MaMon { get => maMon; set => maMon = value; }
    }
}
