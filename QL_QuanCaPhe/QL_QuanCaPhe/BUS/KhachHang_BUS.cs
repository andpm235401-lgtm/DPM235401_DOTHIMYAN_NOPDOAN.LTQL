using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class KhachHang_BUS
    {
        public static KhachHang_DTO LayKhachHang(string sdt)
        {
            return KhachHang_DAO.LayKhachHangTheoSDT(sdt);
        }
        public static bool ThemKhachHangNhanh(string ten, string sdt)
        {
            return KhachHang_DAO.ThemKhachHangNhanh(ten, sdt);
        }
        public static bool CongDiem(int maKH, int diemCong)
        {
            // Gọi sang DAO để thực thi lệnh SQL
            return KhachHang_DAO.CapNhatDiem(maKH, diemCong);
        }
        public static List<KhachHang_DTO> LayDanhSach()
        {
            return KhachHang_DAO.LayTatCaKhachHang();
        }
        public static bool Sua(KhachHang_DTO kh)
        {
            return KhachHang_DAO.SuaKhachHang(kh);
        }
        public static bool Xoa(int maKH)
        {
            return KhachHang_DAO.XoaKhachHang(maKH);
        }
    }
}
