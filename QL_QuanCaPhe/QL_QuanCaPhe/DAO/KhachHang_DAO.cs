using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class KhachHang_DAO
    {
        public static DataTable TimKhachHangTheoSDT(string sdt)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = "SELECT * FROM KhachHang WHERE SoDienThoai = '" + sdt + "'";
            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return dt;
        }

        public static bool ThemKhachHangNhanh(string ten, string sdt)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("INSERT INTO KhachHang (TenKH, SoDienThoai, DiemTichLuy) VALUES (N'{0}', '{1}', 0)", ten, sdt);
            bool result = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return result;
        }
        public static KhachHang_DTO LayKhachHangTheoSDT(string sdt)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            // Dùng TRIM() trong SQL để loại bỏ dấu cách thừa ở cả 2 phía
            string sql = string.Format("SELECT * FROM KhachHang WHERE TRIM(SoDienThoai) = '{0}'", sdt);

            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                return new KhachHang_DTO()
                {
                    MaKH = (int)dr["MaKH"],
                    TenKH = dr["TenKH"].ToString(),
                    SoDienThoai = dr["SoDienThoai"].ToString().Trim(), // Trim luôn ở đây cho chắc
                    DiemTichLuy = (int)dr["DiemTichLuy"]
                };
            }
            return null;
        }
        public static bool CapNhatDiem(int maKH, int diemCong)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            // Câu lệnh quan trọng nhất: Cộng dồn điểm mới vào điểm đang có trong DB
            string sql = string.Format("UPDATE KhachHang SET DiemTichLuy = DiemTichLuy + {0} WHERE MaKH = {1}", diemCong, maKH);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        // Lấy toàn bộ danh sách khách hàng để hiện lên lưới
        public static List<KhachHang_DTO> LayTatCaKhachHang()
        {
            List<KhachHang_DTO> ds = new List<KhachHang_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM KhachHang", kn);
            DataProvider.DongKetNoi(kn);

            foreach (DataRow dr in dt.Rows)
            {
                ds.Add(new KhachHang_DTO()
                {
                    MaKH = (int)dr["MaKH"],
                    TenKH = dr["TenKH"].ToString(),
                    SoDienThoai = dr["SoDienThoai"].ToString(),
                    DiemTichLuy = (int)dr["DiemTichLuy"]
                });
            }
            return ds;
        }

        // Hàm sửa thông tin hoặc điều chỉnh điểm thủ công
        public static bool SuaKhachHang(KhachHang_DTO kh)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE KhachHang SET TenKH = N'{0}', SoDienThoai = '{1}', DiemTichLuy = {2} WHERE MaKH = {3}",
                                        kh.TenKH, kh.SoDienThoai, kh.DiemTichLuy, kh.MaKH);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        // Hàm xóa khách hàng (Lưu ý: Chỉ xóa được nếu khách chưa có hóa đơn nào)
        public static bool XoaKhachHang(int maKH)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = "DELETE FROM KhachHang WHERE MaKH = " + maKH;
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
    }
}
