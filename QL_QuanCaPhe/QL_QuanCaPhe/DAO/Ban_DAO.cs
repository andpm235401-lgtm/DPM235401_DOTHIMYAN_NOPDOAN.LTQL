using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class Ban_DAO
    {
        public static List<Ban_DTO> LayDanhSachBan()
        {
            List<Ban_DTO> ds = new List<Ban_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM Ban", kn);
            DataProvider.DongKetNoi(kn);

            foreach (DataRow row in dt.Rows)
            {
                Ban_DTO ban = new Ban_DTO();
                ban.MaBan = Convert.ToInt32(row["MaBan"]);
                ban.TenBan = row["TenBan"].ToString();
                ban.TrangThai = row["TrangThai"].ToString();
                ds.Add(ban);
            }
            return ds;
        }

        public static bool ThemBan(Ban_DTO ban)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("INSERT INTO Ban (TenBan, TrangThai) VALUES (N'{0}', N'{1}')", ban.TenBan, ban.TrangThai);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool SuaBan(Ban_DTO ban)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE Ban SET TenBan = N'{0}', TrangThai = N'{1}' WHERE MaBan = {2}", ban.TenBan, ban.TrangThai, ban.MaBan);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool XoaBan(int maBan)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = "DELETE FROM Ban WHERE MaBan = " + maBan;
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
    }
}