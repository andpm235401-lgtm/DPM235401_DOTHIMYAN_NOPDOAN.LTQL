using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAO;

namespace BUS
{
    public class BanHang_BUS
    {
        public static List<Ban_DTO> LoadSoDoBan()
        {
            return BanHang_DAO.LayDanhSachBan();
        }

        public static List<ChiTietHoaDon_DTO> LayHoaDonTheoBan(int maBan)
        {
            return BanHang_DAO.LayHoaDonTheoBan(maBan);
        }

        public static List<DanhMuc_DTO> LayDanhMuc()
        {
            return BanHang_DAO.LayTatCaDanhMuc();
        }

        public static List<Mon_DTO> LayMonTheoLoai(int maLoai)
        {
            return BanHang_DAO.LayMonTheoLoai(maLoai);
        }

        public static bool ThemMon(ChiTietHoaDon_DTO cthd)
        {
            return BanHang_DAO.ThucHienThemMon(cthd);
        }

        public static bool ThanhToan(int maBan, string user, int? maKH, int giamGia)
        {
            return BanHang_DAO.ThanhToan(maBan, user, maKH, giamGia);
        }

        public static bool CongDiem(int maKH, int diemCong)
        {
            return BanHang_DAO.CapNhatDiem(maKH, diemCong);
        }
    }
}