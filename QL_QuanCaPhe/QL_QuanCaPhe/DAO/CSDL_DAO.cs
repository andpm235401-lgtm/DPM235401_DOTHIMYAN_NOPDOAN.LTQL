using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class CSDL_DAO
    {
        static SqlConnection con;
        // Backup
        public static bool SaoLuuDuLieu(string sDuongDan)
        {
            string sTen = "\\QLQuanCaPhe(" + DateTime.Now.Day.ToString() + "_" +
            DateTime.Now.Month.ToString() + "_" +
            DateTime.Now.Year.ToString() + "_" +
            DateTime.Now.Hour.ToString() + "_" +
            DateTime.Now.Minute.ToString() + ").bak";
            string sql = "BACKUP DATABASE QLQuanCaPhe TO DISK = N'" + sDuongDan +
           sTen + "'";
            con = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, con);
            return kq;
        }
        public static bool PhucHoiDuLieu(string sDuongDan)
        {
            // 1. Dùng kết nối trực tiếp đến master, không thông qua DataProvider của dự án
            string connMaster = @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True";

            try
            {
                // 2. CỰC KỲ QUAN TRỌNG: Xóa sạch các kết nối ngầm đang treo trong bộ nhớ
                SqlConnection.ClearAllPools();

                using (SqlConnection kn = new SqlConnection(connMaster))
                {
                    kn.Open();
                    // 3. Đuổi tất cả kết nối đang dùng QLNV ra ngay lập tức (Rollback Immediate)
                    string sql = $@"
                ALTER DATABASE QLQuanCaPhe SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                RESTORE DATABASE QLQuanCaPhe FROM DISK = N'{sDuongDan}' WITH REPLACE;
                ALTER DATABASE QLQuanCaPhe SET MULTI_USER;";

                    SqlCommand cmd = new SqlCommand(sql, kn);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception)
            {
                // Huy hãy hiện lỗi này lên để xem SQL đang "mắng" gì mình nhé
                // MessageBox.Show("Lỗi phục hồi: " + ex.Message);
                return false;
            }
        }
    }
}
