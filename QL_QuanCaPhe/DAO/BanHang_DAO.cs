using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    public class BanHang_DAO
    {
        public static List<Ban_DTO> LayDanhSachBan()
        {
            List<Ban_DTO> ds = new List<Ban_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM Ban", kn);
            DataProvider.DongKetNoi(kn);
            foreach (DataRow row in dt.Rows)
            {
                ds.Add(new Ban_DTO { MaBan = Convert.ToInt32(row["MaBan"]), TenBan = row["TenBan"].ToString(), TrangThai = row["TrangThai"].ToString() });
            }
            return ds;
        }

        public static List<DanhMuc_DTO> LayTatCaDanhMuc()
        {
            List<DanhMuc_DTO> ds = new List<DanhMuc_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM DanhMuc", kn);
            DataProvider.DongKetNoi(kn);
            foreach (DataRow row in dt.Rows)
            {
                ds.Add(new DanhMuc_DTO { MaLoai = Convert.ToInt32(row["MaLoai"]), TenLoai = row["TenLoai"].ToString() });
            }
            return ds;
        }

        public static List<Mon_DTO> LayMonTheoLoai(int maLoai)
        {
            List<Mon_DTO> ds = new List<Mon_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT * FROM Mon WHERE MaLoai = " + maLoai, kn);
            DataProvider.DongKetNoi(kn);
            foreach (DataRow row in dt.Rows)
            {
                ds.Add(new Mon_DTO { MaMon = Convert.ToInt32(row["MaMon"]), TenMon = row["TenMon"].ToString(), DonGia = Convert.ToDecimal(row["DonGia"]) });
            }
            return ds;
        }

        public static List<ChiTietHoaDon_DTO> LayHoaDonTheoBan(int maBan)
        {
            List<ChiTietHoaDon_DTO> ds = new List<ChiTietHoaDon_DTO>();
            SqlConnection kn = DataProvider.MoKetNoi();

            string sql = @"SELECT ct.MaChiTiet, ct.MaMon, m.TenMon, ct.SoLuong, m.DonGia, (ct.SoLuong * m.DonGia) AS ThanhTien 
                   FROM ChiTietHoaDon ct 
                   JOIN HoaDon hd ON ct.MaHoaDon = hd.MaHoaDon 
                   JOIN Mon m ON ct.MaMon = m.MaMon 
                   WHERE hd.MaBan = " + maBan + " AND hd.TrangThai = 0";

            DataTable dt = DataProvider.TruyVanLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);

            foreach (DataRow row in dt.Rows)
            {
                ds.Add(new ChiTietHoaDon_DTO
                {
                    MaChiTiet = Convert.ToInt32(row["MaChiTiet"]),
                    MaMon = Convert.ToInt32(row["MaMon"]),
                    TenMon = row["TenMon"].ToString(),
                    SoLuong = Convert.ToInt32(row["SoLuong"]),
                    DonGia = Convert.ToDouble(row["DonGia"]),
                    ThanhTien = Convert.ToDouble(row["ThanhTien"])
                });
            }
            return ds;
        }

        public static bool ThucHienThemMon(ChiTietHoaDon_DTO cthd)
        {
            SqlConnection kn = DataProvider.MoKetNoi();

            DataTable dtHD = DataProvider.TruyVanLayDuLieu("SELECT MaHoaDon FROM HoaDon WHERE MaBan = " + cthd.MaBan + " AND TrangThai = 0", kn);
            int maHoaDon = 0;

            if (dtHD.Rows.Count == 0)
            {
                DataProvider.TruyVanKhongLayDuLieu("INSERT INTO HoaDon (MaBan, NgayVao, TrangThai) VALUES (" + cthd.MaBan + ", GETDATE(), 0)", kn);
                dtHD = DataProvider.TruyVanLayDuLieu("SELECT MAX(MaHoaDon) AS MaHoaDon FROM HoaDon", kn);
            }
            maHoaDon = Convert.ToInt32(dtHD.Rows[0]["MaHoaDon"]);

            DataTable dtChiTiet = DataProvider.TruyVanLayDuLieu(string.Format("SELECT * FROM ChiTietHoaDon WHERE MaHoaDon = {0} AND MaMon = {1}", maHoaDon, cthd.MaMon), kn);
            bool kq = false;

            if (dtChiTiet.Rows.Count > 0)
            {
                string sql = string.Format("UPDATE ChiTietHoaDon SET SoLuong = SoLuong + {0} WHERE MaHoaDon = {1} AND MaMon = {2}", cthd.SoLuong, maHoaDon, cthd.MaMon);
                kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            }
            else
            {
                string sql = string.Format("INSERT INTO ChiTietHoaDon (MaHoaDon, MaMon, SoLuong) VALUES ({0}, {1}, {2})", maHoaDon, cthd.MaMon, cthd.SoLuong);
                kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            }

            DataProvider.TruyVanKhongLayDuLieu("UPDATE Ban SET TrangThai = N'Có người' WHERE MaBan = " + cthd.MaBan, kn);

            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool ThanhToan(int maBan, string user, int? maKH, int giamGia)
        {
            SqlConnection kn = DataProvider.MoKetNoi();

            string strMaKH = (maKH == null) ? "NULL" : maKH.ToString();

            string sql = string.Format(@"
                UPDATE HoaDon 
                SET TrangThai = 1, NgayRa = GETDATE(), NguoiBan = N'{0}', MaKH = {1}, GiamGia = {2} 
                WHERE MaBan = {3} AND TrangThai = 0",
                user, strMaKH, giamGia, maBan);

            DataProvider.TruyVanKhongLayDuLieu(sql, kn);

            bool kq = DataProvider.TruyVanKhongLayDuLieu("UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = " + maBan, kn);

            DataProvider.DongKetNoi(kn);
            return kq;
        }
        public static int LayMaHoaDonChuaThanhToan(int maBan)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT MaHoaDon FROM HoaDon WHERE MaBan = " + maBan + " AND TrangThai = 0", kn);
            DataProvider.DongKetNoi(kn);
            if (dt.Rows.Count > 0) return Convert.ToInt32(dt.Rows[0]["MaHoaDon"]);
            return -1;
        }

        public static bool XoaChiTiet(int maChiTiet)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu("DELETE FROM ChiTietHoaDon WHERE MaChiTiet = " + maChiTiet, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static int DemSoMonTrongHoaDon(int maHD)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHoaDon = " + maHD, kn);
            DataProvider.DongKetNoi(kn);
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        public static void CapNhatBanTrong(int maBan)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            DataProvider.TruyVanKhongLayDuLieu("UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = " + maBan, kn);
            DataProvider.DongKetNoi(kn);
        }

        public static bool CapNhatChiTiet(int maCT, int soLuong, string ghiChu)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE ChiTietHoaDon SET SoLuong = {0}, GhiChu = N'{1}' WHERE MaChiTiet = {2}", soLuong, ghiChu, maCT);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
        public static bool CongDiemKhachHang(int maKH, int diemCong)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE KhachHang SET DiemTichLuy = DiemTichLuy + {0} WHERE MaKH = {1}", diemCong, maKH);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
        public static bool CapNhatDiem(int maKH, int diemCong)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            string sql = string.Format("UPDATE KhachHang SET DiemTichLuy = DiemTichLuy + {0} WHERE MaKH = {1}", diemCong, maKH);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
    }
}