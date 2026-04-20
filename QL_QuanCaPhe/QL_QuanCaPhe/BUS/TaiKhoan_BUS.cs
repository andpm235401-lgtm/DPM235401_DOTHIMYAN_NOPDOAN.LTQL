using DAO;
using DTO;
using System.Collections.Generic;

namespace BUS
{
    public class TaiKhoan_BUS
    {
        public static List<TaiKhoan_DTO> LayDanhSach()
        {
            return TaiKhoan_DAO.LayDanhSach();
        }

        public static bool KiemTraTonTai(string tenDangNhap)
        {
            return TaiKhoan_DAO.KiemTraTonTai(tenDangNhap);
        }

        public static bool Them(TaiKhoan_DTO tk)
        {
            return TaiKhoan_DAO.Them(tk);
        }

        public static bool Sua(string tenDangNhapCu, TaiKhoan_DTO tkMoi)
        {
            return TaiKhoan_DAO.Sua(tenDangNhapCu, tkMoi);
        }

        public static bool Xoa(string tenDangNhap)
        {
            return TaiKhoan_DAO.Xoa(tenDangNhap);
        }
        public static TaiKhoan_DTO DangNhap(string ten, string mk)
        {
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(mk))
                return null;

            // Mã hóa mật khẩu người dùng nhập vào để so sánh với mã hash trong DB
            string mkHash = TaiKhoan_DAO.MaHoaMD5(mk);
            return TaiKhoan_DAO.DangNhap(ten, mkHash);
        }
        public static bool DatLaiMatKhau(string tenDangNhap)
        {
            return TaiKhoan_DAO.DatLaiMatKhau(tenDangNhap);
        }
        public static string DoiMatKhau(string tenDN, string mkCu, string mkMoi, string xacNhan)
        {
            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi) || string.IsNullOrEmpty(xacNhan))
                return "Vui lòng nhập đầy đủ thông tin!";

            if (mkMoi != xacNhan)
                return "Xác nhận mật khẩu mới không khớp!";

            // Mã hóa mật khẩu cũ để so sánh với DB
            string mkCuHash = TaiKhoan_DAO.MaHoaMD5(mkCu);
            if (!TaiKhoan_DAO.KiemTraMatKhauCu(tenDN, mkCuHash))
                return "Mật khẩu cũ không chính xác!";

            // Mã hóa mật khẩu mới để lưu
            string mkMoiHash = TaiKhoan_DAO.MaHoaMD5(mkMoi);
            if (TaiKhoan_DAO.CapNhatMatKhau(tenDN, mkMoiHash))
                return "Thành công";

            return "Lỗi hệ thống, không thể đổi mật khẩu!";
        }
        public static TaiKhoan_DTO LayTaiKhoan(string ten, string mk)
        {
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(mk))
                return null;

            // Mã hóa mật khẩu người dùng nhập vào để so sánh với mã hash trong DB
            string mkHash = TaiKhoan_DAO.MaHoaMD5(mk);
            return TaiKhoan_DAO.DangNhap(ten, mkHash);
        }
    }
}