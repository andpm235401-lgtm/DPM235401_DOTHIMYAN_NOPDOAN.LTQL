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

            // PHẢI THÊM ct.MaChiTiet VÀO ĐẦU CÂU SELECT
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
                    // Gán MaChiTiet vào DTO để GUI có cái mà xóa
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
            // Vì bạn gom vào 1 biến cthd nên ta lấy dữ liệu từ nó ra
            SqlConnection kn = DataProvider.MoKetNoi();

            // 1. Kiểm tra xem bàn có hóa đơn chưa thanh toán không (TrangThai = 0)
            DataTable dtHD = DataProvider.TruyVanLayDuLieu("SELECT MaHoaDon FROM HoaDon WHERE MaBan = " + cthd.MaBan + " AND TrangThai = 0", kn);
            int maHoaDon = 0;

            if (dtHD.Rows.Count == 0)
            {
                // Nếu chưa có, tạo hóa đơn mới
                DataProvider.TruyVanKhongLayDuLieu("INSERT INTO HoaDon (MaBan, NgayVao, TrangThai) VALUES (" + cthd.MaBan + ", GETDATE(), 0)", kn);
                // Lấy ID hóa đơn vừa tạo
                dtHD = DataProvider.TruyVanLayDuLieu("SELECT MAX(MaHoaDon) AS MaHoaDon FROM HoaDon", kn);
            }
            maHoaDon = Convert.ToInt32(dtHD.Rows[0]["MaHoaDon"]);

            // 2. Thêm món vào Chi tiết hóa đơn
            // Kiểm tra món đã có trong hóa đơn chưa
            DataTable dtChiTiet = DataProvider.TruyVanLayDuLieu(string.Format("SELECT * FROM ChiTietHoaDon WHERE MaHoaDon = {0} AND MaMon = {1}", maHoaDon, cthd.MaMon), kn);
            bool kq = false;

            if (dtChiTiet.Rows.Count > 0)
            {
                // Đã có -> Cộng dồn số lượng
                string sql = string.Format("UPDATE ChiTietHoaDon SET SoLuong = SoLuong + {0} WHERE MaHoaDon = {1} AND MaMon = {2}", cthd.SoLuong, maHoaDon, cthd.MaMon);
                kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            }
            else
            {
                // Chưa có -> Thêm dòng mới
                string sql = string.Format("INSERT INTO ChiTietHoaDon (MaHoaDon, MaMon, SoLuong) VALUES ({0}, {1}, {2})", maHoaDon, cthd.MaMon, cthd.SoLuong);
                kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            }

            // 3. Đổi trạng thái bàn thành "Có người"
            DataProvider.TruyVanKhongLayDuLieu("UPDATE Ban SET TrangThai = N'Có người' WHERE MaBan = " + cthd.MaBan, kn);

            DataProvider.DongKetNoi(kn);
            return kq;
        }

        public static bool ThanhToan(int maBan, string user, int? maKH, int giamGia)
        {
            SqlConnection kn = DataProvider.MoKetNoi();

            // Xử lý giá trị NULL cho MaKH nếu là khách vãng lai
            string strMaKH = (maKH == null) ? "NULL" : maKH.ToString();

            // SQL UPDATE: Lưu cả mã khách và % giảm giá vào hóa đơn
            string sql = string.Format(@"
                UPDATE HoaDon 
                SET TrangThai = 1, NgayRa = GETDATE(), NguoiBan = N'{0}', MaKH = {1}, GiamGia = {2} 
                WHERE MaBan = {3} AND TrangThai = 0",
                user, strMaKH, giamGia, maBan);

            DataProvider.TruyVanKhongLayDuLieu(sql, kn);

            // Cập nhật bàn về Trống
            bool kq = DataProvider.TruyVanKhongLayDuLieu("UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = " + maBan, kn);

            DataProvider.DongKetNoi(kn);
            return kq;
        }
        // Lấy mã hóa đơn chưa thanh toán của bàn
        public static int LayMaHoaDonChuaThanhToan(int maBan)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT MaHoaDon FROM HoaDon WHERE MaBan = " + maBan + " AND TrangThai = 0", kn);
            DataProvider.DongKetNoi(kn);
            if (dt.Rows.Count > 0) return Convert.ToInt32(dt.Rows[0]["MaHoaDon"]);
            return -1;
        }

        // Xóa một món khỏi chi tiết hóa đơn
        public static bool XoaChiTiet(int maChiTiet)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu("DELETE FROM ChiTietHoaDon WHERE MaChiTiet = " + maChiTiet, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }

        // Đếm số món còn lại trong hóa đơn
        public static int DemSoMonTrongHoaDon(int maHD)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            DataTable dt = DataProvider.TruyVanLayDuLieu("SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHoaDon = " + maHD, kn);
            DataProvider.DongKetNoi(kn);
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // Cập nhật trạng thái bàn về Trống
        public static void CapNhatBanTrong(int maBan)
        {
            SqlConnection kn = DataProvider.MoKetNoi();
            DataProvider.TruyVanKhongLayDuLieu("UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = " + maBan, kn);
            DataProvider.DongKetNoi(kn);
        }

        // Cập nhật số lượng và ghi chú món ăn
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
            // Cộng dồn điểm mới vào điểm cũ của khách hàng
            string sql = string.Format("UPDATE KhachHang SET DiemTichLuy = DiemTichLuy + {0} WHERE MaKH = {1}", diemCong, maKH);
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, kn);
            DataProvider.DongKetNoi(kn);
            return kq;
        }
    }
}