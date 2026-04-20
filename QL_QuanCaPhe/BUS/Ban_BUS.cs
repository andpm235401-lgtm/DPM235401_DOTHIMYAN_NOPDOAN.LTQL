using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAO;

namespace BUS
{
    public class Ban_BUS
    {
        public static List<Ban_DTO> LayDanhSachBan()
        {
            return Ban_DAO.LayDanhSachBan();
        }
        public static bool ThemBan(Ban_DTO ban)
        {
            return Ban_DAO.ThemBan(ban);
        }

        public static bool SuaBan(Ban_DTO ban)
        {
            return Ban_DAO.SuaBan(ban);
        }

        public static bool XoaBan(int maBan)
        {
            return Ban_DAO.XoaBan(maBan);
        }
    }
}