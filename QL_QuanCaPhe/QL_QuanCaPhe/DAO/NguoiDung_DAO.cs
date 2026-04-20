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
    public class NguoiDung_DAO
    {
        public static List<NguoiDung_DTO> LayDSNguoiDung()
        {
            List<NguoiDung_DTO> dsNguoiDung = new List<NguoiDung_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM NguoiDung", kn);
            DataProvider.DongKetNoi(kn);

            // Đổ dữ liệu từ DataTable sang DTO
            foreach (DataRow row in dt.Rows)
            {
                NguoiDung_DTO nd = new NguoiDung_DTO();
                nd.MaND = row["MaND"].ToString();
                nd.HoND = row["HoND"].ToString();
                nd.TenND = row["TenND"].ToString();
                nd.MaChucVu = row["MaChucVu"].ToString();

                dsNguoiDung.Add(nd);
            }
            return dsNguoiDung;
        }

        // Các hàm Thêm, Sửa, Xóa cũng sẽ nhận DTO làm tham số
        public static bool ThemNguoiDung(NguoiDung_DTO nd)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("INSERT INTO NguoiDung (MaND, HoND, TenND, MaChucVu) VALUES ('{0}', N'{1}', N'{2}', '{3}')",
                nd.MaND, nd.HoND, nd.TenND, nd.MaChucVu);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
        public static bool SuaNguoiDung(NguoiDung_DTO nd)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE NguoiDung SET HoND = N'{0}', TenND = N'{1}', MaChucVu = '{2}' WHERE MaND = '{3}'",
                nd.HoND, nd.TenND, nd.MaChucVu, nd.MaND);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        // Xóa người dùng (Chỉ cần truyền Mã người dùng là đủ)
        public static bool XoaNguoiDung(string maND)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("DELETE FROM NguoiDung WHERE MaND = '{0}'", maND);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
    }
}
