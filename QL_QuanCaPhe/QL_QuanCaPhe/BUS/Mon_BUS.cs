using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAO;

namespace BUS
{
    public class Mon_BUS
    {
        // Lấy danh sách món ăn / đồ uống
        public static List<Mon_DTO> LayDanhSachMon()
        {
            return Mon_DAO.LayDanhSachMon();
        }

        // Thêm món mới
        public static bool ThemMon(Mon_DTO mon)
        {
            return Mon_DAO.ThemMon(mon);
        }

        // Sửa thông tin món
        public static bool SuaMon(Mon_DTO mon)
        {
            return Mon_DAO.SuaMon(mon);
        }

        // Xóa món
        public static bool XoaMon(int maMon)
        {
            return Mon_DAO.XoaMon(maMon);
        }
    }
}