using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class QuyDinh_DAO
    {
        public static int LayGiaTri(int maQD)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT GiaTri FROM QuyDinhDiem WHERE MaQD = " + maQD, kn);
            DataProvider.DongKetNoi(kn);
            return (dt.Rows.Count > 0) ? (int)dt.Rows[0]["GiaTri"] : 0;
        }

        public static bool CapNhat(int maQD, int giaTriMoi)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE QuyDinhDiem SET GiaTri = {0} WHERE MaQD = {1}", giaTriMoi, maQD);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
    }
}
