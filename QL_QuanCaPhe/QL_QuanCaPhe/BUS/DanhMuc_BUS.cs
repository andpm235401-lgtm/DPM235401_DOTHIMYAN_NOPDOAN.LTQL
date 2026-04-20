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
        // Lấy danh sách danh mục
        public static List<DanhMuc_DTO> LayDanhSach()
        {
            return DanhMuc_DAO.LayDanhSach();
        }

        // Thêm danh mục mới
        public static bool Them(DanhMuc_DTO dm)
        {
            return DanhMuc_DAO.Them(dm);
        }

        // Sửa danh mục
        public static bool Sua(DanhMuc_DTO dm)
        {
            return DanhMuc_DAO.Sua(dm);
        }

        // Xóa danh mục
        public static bool Xoa(int maLoai)
        {
            return DanhMuc_DAO.Xoa(maLoai);
        }
    }
}