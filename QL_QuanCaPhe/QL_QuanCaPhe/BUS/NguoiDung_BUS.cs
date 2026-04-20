using DAO;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class NguoiDung_BUS
    {
        public static List<NguoiDung_DTO> LayDSNguoiDung()
        {
            return NguoiDung_DAO.LayDSNguoiDung();
        }

        // Nhận tham số là đối tượng NguoiDung_DTO và đẩy xuống DAO
        public static bool ThemNguoiDung(NguoiDung_DTO nd)
        {
            return NguoiDung_DAO.ThemNguoiDung(nd);
        }
        public static bool SuaNguoiDung(NguoiDung_DTO nd)
        {
            return NguoiDung_DAO.SuaNguoiDung(nd);
        }

        public static bool XoaNguoiDung(string maND)
        {
            return NguoiDung_DAO.XoaNguoiDung(maND);
        }
    }
}
