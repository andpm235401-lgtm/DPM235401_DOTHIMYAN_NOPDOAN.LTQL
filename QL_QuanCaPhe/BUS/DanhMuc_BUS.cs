using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAO;

namespace BUS
{
    public class DanhMuc_BUS
    {
        public static List<DanhMuc_DTO> LayDanhSach()
        {
            return DanhMuc_DAO.LayDanhSach();
        }

        public static bool Them(DanhMuc_DTO dm)
        {
            return DanhMuc_DAO.Them(dm);
        }

        public static bool Sua(DanhMuc_DTO dm)
        {
            return DanhMuc_DAO.Sua(dm);
        }

        public static bool Xoa(int maLoai)
        {
            return DanhMuc_DAO.Xoa(maLoai);
        }
    }
}