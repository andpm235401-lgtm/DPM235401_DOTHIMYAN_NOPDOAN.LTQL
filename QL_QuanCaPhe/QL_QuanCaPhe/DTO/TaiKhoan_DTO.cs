using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TaiKhoan_DTO
    {
        private string tenDangNhap;
        private string tenHienThi;
        private int loaiTaiKhoan;
        private string matKhau;

        public string TenDangNhap { get => tenDangNhap; set => tenDangNhap = value; }
        public string TenHienThi { get => tenHienThi; set => tenHienThi = value; }
        public int LoaiTaiKhoan { get => loaiTaiKhoan; set => loaiTaiKhoan = value; }
        public string MatKhau { get => matKhau; set => matKhau = value; }
    }
}
