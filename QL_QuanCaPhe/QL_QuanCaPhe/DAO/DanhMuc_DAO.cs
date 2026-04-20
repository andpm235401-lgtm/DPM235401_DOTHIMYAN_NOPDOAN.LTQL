using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class DanhMuc_DAO
    {
        public static List<DanhMuc_DTO> LayDanhSach()
        {
            List<DanhMuc_DTO> ds = new List<DanhMuc_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM DanhMuc", kn);
            DataProvider.DongKetNoi(kn);

            foreach (DataRow row in dt.Rows)
            {
                DanhMuc_DTO dm = new DanhMuc_DTO();
                dm.MaLoai = Convert.ToInt32(row["MaLoai"]);
                dm.TenLoai = row["TenLoai"].ToString();
                ds.Add(dm);
            }
            return ds;
        }

        public static bool Them(DanhMuc_DTO dm)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("INSERT INTO DanhMuc (TenLoai) VALUES (N'{0}')", dm.TenLoai);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool Sua(DanhMuc_DTO dm)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE DanhMuc SET TenLoai = N'{0}' WHERE MaLoai = {1}", dm.TenLoai, dm.MaLoai);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool Xoa(int maLoai)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = "DELETE FROM DanhMuc WHERE MaLoai = " + maLoai;
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
    }
}