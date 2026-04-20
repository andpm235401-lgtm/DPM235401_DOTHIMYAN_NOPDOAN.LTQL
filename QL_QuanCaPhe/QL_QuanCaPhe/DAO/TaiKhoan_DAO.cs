using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
namespace DAO
{
    public class TaiKhoan_DAO
    {
        public static List<TaiKhoan_DTO> LayDanhSach()
        {
            List<TaiKhoan_DTO> ds = new List<TaiKhoan_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM TaiKhoan", kn);
            DataProvider.DongKetNoi(kn);

            foreach (DataRow row in dt.Rows)
            {
                TaiKhoan_DTO tk = new TaiKhoan_DTO();
                tk.TenDangNhap = row["TenDangNhap"].ToString();
                tk.TenHienThi = row["TenHienThi"].ToString();
                tk.LoaiTaiKhoan = Convert.ToInt32(row["LoaiTaiKhoan"]);
                tk.MatKhau = row["MatKhau"].ToString();

                ds.Add(tk);
            }
            return ds;
        }

        public static bool KiemTraTonTai(string tenDangNhap)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("SELECT * FROM TaiKhoan WHERE TenDangNhap = N'{0}'", tenDangNhap);
            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return dt.Rows.Count > 0;
        }

        public static bool Them(TaiKhoan_DTO tk)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("INSERT INTO TaiKhoan (TenDangNhap, TenHienThi, LoaiTaiKhoan, MatKhau) VALUES (N'{0}', N'{1}', {2}, N'{3}')",
                tk.TenDangNhap, tk.TenHienThi, tk.LoaiTaiKhoan, tk.MatKhau);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool Sua(string tenDangNhapCu, TaiKhoan_DTO tkMoi)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE TaiKhoan SET TenDangNhap = N'{0}', TenHienThi = N'{1}', LoaiTaiKhoan = {2}, MatKhau = N'{3}' WHERE TenDangNhap = N'{4}'",
                tkMoi.TenDangNhap, tkMoi.TenHienThi, tkMoi.LoaiTaiKhoan, tkMoi.MatKhau, tenDangNhapCu);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool Xoa(string tenDangNhap)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("DELETE FROM TaiKhoan WHERE TenDangNhap = N'{0}'", tenDangNhap);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool DatLaiMatKhau(string tenDangNhap)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE TaiKhoan SET MatKhau = '1' WHERE TenDangNhap = N'{0}'", tenDangNhap);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
        public static string MaHoaMD5(string text)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(text);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
        public static TaiKhoan_DTO DangNhap(string ten, string mk)
        {
            TaiKhoan_DTO tk = null;
            SqlConnection kn = DataProvider.MoKetNoi();
            // Truy vấn lấy ra thông tin tài khoản nếu khớp cả tên và mật khẩu
            string sql = string.Format("SELECT * FROM TaiKhoan WHERE TenDangNhap = N'{0}' AND MatKhau = N'{1}'", ten, mk);
            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);

            if (dt.Rows.Count > 0)
            {
                tk = new TaiKhoan_DTO();
                tk.TenDangNhap = dt.Rows[0]["TenDangNhap"].ToString();
                tk.TenHienThi = dt.Rows[0]["TenHienThi"].ToString();
                tk.LoaiTaiKhoan = Convert.ToInt32(dt.Rows[0]["LoaiTaiKhoan"]);
                // Không cần lấy mật khẩu về làm gì cho bảo mật Huy nhé
            }
            return tk;
        }
        // Kiểm tra đăng nhập (để xác nhận mật khẩu cũ)
        public static bool KiemTraMatKhauCu(string tenDN, string matKhauCu)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            // matKhauCu truyền vào đây phải là chuỗi đã băm MD5
            string sql = string.Format("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = N'{0}' AND MatKhau = N'{1}'", tenDN, matKhauCu);
            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        // Cập nhật mật khẩu mới
        public static bool CapNhatMatKhau(string tenDN, string matKhauMoi)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            // matKhauMoi truyền vào đây phải là chuỗi đã băm MD5
            string sql = string.Format("UPDATE TaiKhoan SET MatKhau = N'{0}' WHERE TenDangNhap = N'{1}'", matKhauMoi, tenDN);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
    }
}