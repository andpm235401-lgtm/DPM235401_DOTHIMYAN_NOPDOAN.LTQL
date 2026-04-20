using DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class HoaDon_BUS
    {
        public static DataTable LayDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            return HoaDon_DAO.LayDoanhThuTheoNgay(tuNgay, denNgay);
        }
        public static DataTable LayMonBanChay(DateTime tuNgay, DateTime denNgay)
        {
            // Gọi xuống tầng DAO để lấy dữ liệu
            return HoaDon_DAO.LayMonBanChay(tuNgay, denNgay);
        }
    }
}
