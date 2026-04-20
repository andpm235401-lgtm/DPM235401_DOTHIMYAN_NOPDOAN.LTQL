using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class Mon_DAO
    {
        public static List<Mon_DTO> LayDanhSachMon()
        {
            List<Mon_DTO> ds = new List<Mon_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM Mon", kn);
            DataProvider.DongKetNoi(kn);

            foreach (DataRow row in dt.Rows)
            {
                Mon_DTO mon = new Mon_DTO();
                mon.MaMon = Convert.ToInt32(row["MaMon"]);
                mon.TenMon = row["TenMon"].ToString();
                mon.MaLoai = Convert.ToInt32(row["MaLoai"]);
                mon.DonGia = Convert.ToDecimal(row["DonGia"]);
                ds.Add(mon);
            }
            return ds;
        }

        public static bool ThemMon(Mon_DTO mon)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("INSERT INTO Mon (TenMon, MaLoai, DonGia) VALUES (N'{0}', {1}, {2})", mon.TenMon, mon.MaLoai, mon.DonGia);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool SuaMon(Mon_DTO mon)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE Mon SET TenMon = N'{0}', MaLoai = {1}, DonGia = {2} WHERE MaMon = {3}", mon.TenMon, mon.MaLoai, mon.DonGia, mon.MaMon);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool XoaMon(int maMon)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            DataProvider.TruyVanKhongLayDuLieu("DELETE FROM ChiTietHoaDon WHERE MaMon = " + maMon, kn);
            bool kq = DataProvider.TruyVanKhongLayDuLieu("DELETE FROM Mon WHERE MaMon = " + maMon, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
        
    }
}