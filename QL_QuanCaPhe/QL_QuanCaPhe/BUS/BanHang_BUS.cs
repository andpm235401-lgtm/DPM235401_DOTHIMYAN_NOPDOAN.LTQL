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
        // Lấy danh sách sơ đồ bàn
        public static List<Ban_DTO> LoadSoDoBan()
        {
            return BanHang_DAO.LayDanhSachBan();
        }

        // Lấy hóa đơn (chi tiết món ăn) theo mã bàn
        public static List<ChiTietHoaDon_DTO> LayHoaDonTheoBan(int maBan)
        {
            return BanHang_DAO.LayHoaDonTheoBan(maBan);
        }

        // Lấy tất cả danh mục món
        public static List<DanhMuc_DTO> LayDanhMuc()
        {
            return BanHang_DAO.LayTatCaDanhMuc();
        }

        // Lấy danh sách món theo mã loại
        public static List<Mon_DTO> LayMonTheoLoai(int maLoai)
        {
            return BanHang_DAO.LayMonTheoLoai(maLoai);
        }

        // Thêm món ăn vào bàn (gom các biến vào ChiTietHoaDon_DTO)
        public static bool ThemMon(ChiTietHoaDon_DTO cthd)
        {
            return BanHang_DAO.ThucHienThemMon(cthd);
        }

        // Thanh toán hóa đơn
        public static bool ThanhToan(int maBan, string user, int? maKH, int giamGia)
        {
            // Phải nhận thêm maKH và giamGia để truyền xuống DAO
            return BanHang_DAO.ThanhToan(maBan, user, maKH, giamGia);
        }

        public static bool CongDiem(int maKH, int diemCong)
        {
            return BanHang_DAO.CapNhatDiem(maKH, diemCong);
        }
    }
}