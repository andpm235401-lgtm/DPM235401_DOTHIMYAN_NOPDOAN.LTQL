using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class HoaDon_DAO
    {
        public static DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
                    string sql = string.Format(@"
                SELECT 
                    h.MaHoaDon, 
                    h.NgayRa,
                    h.NguoiBan, 
                    SUM(ct.SoLuong * m.DonGia) AS TongTien
                FROM HoaDon h
                INNER JOIN ChiTietHoaDon ct ON h.MaHoaDon = ct.MaHoaDon
                INNER JOIN Mon m ON ct.MaMon = m.MaMon
                WHERE h.TrangThai = 1 
                  AND h.NgayRa BETWEEN '{0}' AND '{1}'
                GROUP BY h.MaHoaDon, h.NgayRa, h.NguoiBan", 
        
                tuNgay.ToString("yyyy-MM-dd 00:00:00"),
                denNgay.ToString("yyyy-MM-dd 23:59:59"));

            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return dt;
        }
        public static DataTable LayMonBanChay(DateTime tuNgay, DateTime denNgay)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format(@"
                SELECT 
                    m.MaMon, 
                    m.TenMon, 
                    dm.TenLoai, 
                    m.DonGia, 
                    SUM(ct.SoLuong) AS TongSoLuong
                FROM ChiTietHoaDon ct
                INNER JOIN Mon m ON ct.MaMon = m.MaMon
                INNER JOIN DanhMuc dm ON m.MaLoai = dm.MaLoai
                INNER JOIN HoaDon h ON ct.MaHoaDon = h.MaHoaDon
                WHERE h.TrangThai = 1 
                  AND h.NgayRa BETWEEN '{0}' AND '{1}'
                GROUP BY m.MaMon, m.TenMon, dm.TenLoai, m.DonGia -- Phải thêm vào đây
                ORDER BY TongSoLuong DESC",
                tuNgay.ToString("yyyy-MM-dd 00:00:00"),
                denNgay.ToString("yyyy-MM-dd 23:59:59"));

            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return dt;
        }
    }
}
