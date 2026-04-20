using BUS;
using DAO;
using DTO; // Bắt buộc phải có để gọi các DTO
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq; // Bắt buộc phải có để dùng hàm Sum() tính tổng tiền
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // Thư viện để làm việc với thư mục và file

namespace GUI
{
    public partial class frmBanHang : Form
    {
        int idChiTietChon = -1;
        int? maKH_HienTai = null; 
        int giamGia_HienTai = 0;

        public frmBanHang()
        {
            InitializeComponent();
            LoadDanhMuc();
            LoadSoDoBan();
            dgvBill.AutoGenerateColumns = false;
        }

        void LoadSoDoBan()
        {
            flpTable.Controls.Clear();

            // 1. DÙNG LIST<BAN_DTO> THAY VÌ DATATABLE
            List<Ban_DTO> danhSachBan = BanHang_BUS.LoadSoDoBan();

            // 2. DUYỆT QUA TỪNG ĐỐI TƯỢNG TRONG LIST
            foreach (Ban_DTO ban in danhSachBan)
            {
                Button btn = new Button() { Width = 90, Height = 90 };

                // Trực tiếp gọi thuộc tính ban.TenBan thay vì row["TenBan"]
                btn.Text = ban.TenBan + "\n" + ban.TrangThai;
                btn.Tag = ban.MaBan;

                // Aqua là Trống, LightPink là Có người
                btn.BackColor = ban.TrangThai == "Trống" ? Color.Aqua : Color.LightPink;

                btn.Click += btnTable_Click;
                flpTable.Controls.Add(btn);
            }
        }

        private void btnTable_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag != null)
            {
                int maBan = (int)btn.Tag;
                HienThiHoaDon(maBan);
            }
        }

        void LoadDanhMuc()
        {
            cbCategory.DataSource = BanHang_BUS.LayDanhMuc();
            cbCategory.DisplayMember = "TenLoai";
            cbCategory.ValueMember = "MaLoai";
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCategory.SelectedValue == null || !(cbCategory.SelectedValue is int))
                return;

            int maLoai = (int)cbCategory.SelectedValue;

            // 3. DÙNG LIST<MON_DTO> THAY VÌ DATATABLE
            List<Mon_DTO> listMon = BanHang_BUS.LayMonTheoLoai(maLoai);

            // Kiểm tra Count của List thay vì Rows.Count
            if (listMon == null || listMon.Count == 0)
            {
                cbDrink.DataSource = null;
                cbDrink.Items.Clear();
                cbDrink.Text = "";

                btnThemMon.Enabled = false;
            }
            else
            {
                cbDrink.DataSource = listMon;
                cbDrink.DisplayMember = "TenMon";
                cbDrink.ValueMember = "MaMon";
                cbDrink.SelectedIndex = -1;
                btnThemMon.Enabled = true;
            }
            KiemTraHienNutThem();
        }

        private void frmBanHang_Load(object sender, EventArgs e)
        {
            btnThemMon.Visible = false;
        }

        void HienThiHoaDon(int maBan)
        {
            dgvBill.Tag = maBan;

            // 1. Ngắt DataSource cũ để xóa bộ nhớ đệm của lưới
            dgvBill.DataSource = null;

            // 2. Lấy danh sách mới
            List<ChiTietHoaDon_DTO> listBill = BanHang_BUS.LayHoaDonTheoBan(maBan);

            // 3. Nạp lại dữ liệu và tính tiền
            dgvBill.DataSource = listBill;
            txtTotalPrice.Text = TinhTongTien(listBill);

            // 4. Reset ID chọn về -1 để tránh lỗi thao tác nhầm dòng đã xóa
            idChiTietChon = -1;
        }
        private void KiemTraHienNutThem()
        {
            // Phải kiểm tra đúng tên cbCategory và cbDrink
            if (cbCategory.SelectedIndex != -1 && cbDrink.SelectedIndex != -1)
            {
                btnThemMon.Visible = true;
            }
            else
            {
                btnThemMon.Visible = false;
            }
        }
        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (dgvBill.Tag == null) return;

            int maBan = (int)dgvBill.Tag;
            int maMon = (int)cbDrink.SelectedValue;
            int sl = (int)numCount.Value;

            // 5. ĐÓNG GÓI THÀNH DTO TRƯỚC KHI TRUYỀN XUỐNG BUS
            ChiTietHoaDon_DTO cthd = new ChiTietHoaDon_DTO()
            {
                MaBan = maBan,
                MaMon = maMon,
                SoLuong = sl,
                GhiChu = txtNote.Text
            };

            BanHang_BUS.ThemMon(cthd);

            HienThiHoaDon(maBan);
            LoadSoDoBan();
            cbDrink.SelectedIndex = -1;
            KiemTraHienNutThem();
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (idChiTietChon == -1 || dgvBill.Tag == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!");
                return;
            }

            int maBan = (int)dgvBill.Tag;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa món này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // 1. Lấy mã hóa đơn hiện tại trước khi xóa
                int maHD = BanHang_DAO.LayMaHoaDonChuaThanhToan(maBan);

                // 2. Thực hiện xóa món
                if (BanHang_DAO.XoaChiTiet(idChiTietChon))
                {
                    // 3. KIỂM TRA: Nếu không còn món nào trong hóa đơn thì dọn dẹp bàn
                    if (BanHang_DAO.DemSoMonTrongHoaDon(maHD) == 0)
                    {
                        // Cập nhật bàn về Trống (Xanh Aqua)
                        BanHang_DAO.CapNhatBanTrong(maBan);

                        // Xóa luôn cái hóa đơn "rỗng" này trong CSDL để tránh rác dữ liệu
                        SqlConnection kn = DataProvider.MoKetNoi();
                        DataProvider.TruyVanKhongLayDuLieu("DELETE FROM HoaDon WHERE MaHoaDon = " + maHD, kn);
                        DataProvider.DongKetNoi(kn);

                        MessageBox.Show("Đã xóa món cuối cùng. Bàn đã được chuyển về trạng thái Trống!");
                    }
                    else
                    {
                        MessageBox.Show("Đã xóa món thành công!");
                    }

                    // 4. QUAN TRỌNG: Load lại toàn bộ để giao diện cập nhật màu sắc mới
                    HienThiHoaDon(maBan);
                    LoadSoDoBan();
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idChiTietChon == -1) return;

            foreach (DataGridViewRow row in dgvBill.Rows)
            {
                if (Convert.ToInt32(row.Cells["MaChiTiet"].Value) == idChiTietChon)
                {
                    // Lưu ý: dgvBill DataSource đang là List nên row.DataBoundItem sẽ chính là đối tượng DTO
                    // Cách tốt nhất là ép kiểu nó ra để lấy dữ liệu
                    ChiTietHoaDon_DTO chiTiet = row.DataBoundItem as ChiTietHoaDon_DTO;

                    if (chiTiet != null)
                    {
                        // Truy cập thẳng vào properties của đối tượng
                        cbDrink.Text = chiTiet.TenMon;
                        numCount.Value = Convert.ToDecimal(chiTiet.SoLuong);
                        txtNote.Text = chiTiet.GhiChu;

                        btnLuu.Enabled = true;
                        btnThemMon.Enabled = false;
                        break;
                    }
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (idChiTietChon == -1) return;

            int soLuongMoi = (int)numCount.Value;
            string ghiChuMoi = txtNote.Text;
            int maBan = (int)dgvBill.Tag;

            if (soLuongMoi <= 0)
            {
                MessageBox.Show("Số lượng bằng 0 nên hệ thống sẽ tiến hành xóa món này!");
                btnXoaMon_Click(null, null);
                btnLuu.Enabled = false;
                btnThemMon.Enabled = true;
                btnSua.Enabled = true;
                txtNote.Clear();
                numCount.Value = 1;
                return;
            }

            // Gọi DAO cập nhật
            if (BanHang_DAO.CapNhatChiTiet(idChiTietChon, soLuongMoi, ghiChuMoi))
            {
                MessageBox.Show("Cập nhật món thành công!");

                // Cập nhật lại list và view
                List<ChiTietHoaDon_DTO> listBill = BanHang_BUS.LayHoaDonTheoBan(maBan);
                dgvBill.DataSource = listBill;
                txtTotalPrice.Text = TinhTongTien(listBill);

                btnLuu.Enabled = false;
                btnThemMon.Enabled = true;
                btnSua.Enabled = true;
                idChiTietChon = -1;
                txtNote.Clear();
                numCount.Value = 1;
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi cập nhật!");
            }
        }
        private void InHoaDon(int maBan, List<ChiTietHoaDon_DTO> dsMon, int giamGia)
        {
            try
            {
                // 1. Tạo thư mục HoaDon nếu chưa tồn tại
                string folderPath = Path.Combine(Application.StartupPath, "HoaDon");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // 2. Tạo tên file theo thời gian thực để không bị trùng (Ví dụ: HD_Ban5_20260329_1930.txt)
                string fileName = string.Format("HD_MaBan{0}_{1}.txt", maBan, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                string filePath = Path.Combine(folderPath, fileName);

                // 3. Xây dựng nội dung hóa đơn bằng StringBuilder
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("==========================================");
                sb.AppendLine("           HOÁ ĐƠN THANH TOÁN             ");
                sb.AppendLine("==========================================");
                sb.AppendLine("Mã bàn: " + maBan);
                sb.AppendLine("Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                sb.AppendLine("Nhân viên: " + (frmMain.CurrentUser?.TenHienThi ?? "Admin"));
                sb.AppendLine("------------------------------------------");
                sb.AppendLine(string.Format("{0,-20} {1,-5} {2,10}", "Tên món", "SL", "Thành tiền"));

                double tongTienGoc = 0;
                foreach (var item in dsMon)
                {
                    sb.AppendLine(string.Format("{0,-20} {1,-5} {2,10:N0}", item.TenMon, item.SoLuong, item.ThanhTien));
                    tongTienGoc += item.ThanhTien;
                }

                // TÍNH TOÁN GIẢM GIÁ TRÊN HÓA ĐƠN IN RA
                double tienGiam = tongTienGoc * giamGia / 100.0;
                double tongThanhToan = tongTienGoc - tienGiam;

                sb.AppendLine("------------------------------------------");
                sb.AppendLine(string.Format("Giảm giá ({0}%): -{1:N0} VNĐ", giamGia, tienGiam));
                sb.AppendLine("TỔNG CỘNG: " + tongThanhToan.ToString("N0") + " VNĐ"); 
                sb.AppendLine("==========================================");
                sb.AppendLine("     CẢM ƠN QUÝ KHÁCH - HẸN GẶP LẠI       ");

                // 4. Ghi file với mã hóa UTF8 (có tiếng Việt)
                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);

                // Mở file ngay lập tức để Huy xem (không bắt buộc)
                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in hóa đơn: " + ex.Message);
            }
        }
        private void btnCheckOut_Click(object sender, EventArgs e) //Thanh toán
        {
            if (dgvBill.Tag == null) return;
            int maBan = (int)dgvBill.Tag;

            List<ChiTietHoaDon_DTO> dsMonIn = BanHang_BUS.LayHoaDonTheoBan(maBan);
            if (dsMonIn.Count <= 0)
            {
                MessageBox.Show("Bàn này chưa có món nào để thanh toán!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn thanh toán?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // 1. TÍNH TOÁN TIỀN VÀ ĐIỂM THƯỞNG
                double tongTienGoc = dsMonIn.Sum(p => p.ThanhTien);
                double thanhTienSauGiam = tongTienGoc - (tongTienGoc * giamGia_HienTai / 100.0);

                // Đổi tên thành 'diemThuong' để tránh lỗi trùng tên 'diemMoi'
                int diemThuong = (int)(thanhTienSauGiam / 10000);

                // --- IN HOÁ ĐƠN RA FILE .TXT ---
                InHoaDon(maBan, dsMonIn, giamGia_HienTai);
                // 2. CẬP NHẬT DATABASE (Truyền đủ 4 tham số: maBan, user, maKH, giamGia)
                string user = frmMain.CurrentUser?.TenDangNhap ?? "Admin";

                // ĐÂY LÀ DÒNG SỬA LỖI 'no argument given'
                if (BanHang_BUS.ThanhToan(maBan, user, maKH_HienTai, giamGia_HienTai))
                {
                    // 3. CỘNG ĐIỂM (Chỉ thực hiện nếu có khách hàng thành viên)
                    if (maKH_HienTai != null && diemThuong > 0)
                    {
                        KhachHang_BUS.CongDiem(maKH_HienTai.Value, diemThuong);
                        MessageBox.Show(string.Format("Thanh toán thành công! Khách được tích thêm {0} điểm.", diemThuong));
                    }
                    else
                    {
                        MessageBox.Show("Thanh toán thành công!");
                    }

                    // 4. RESET GIAO DIỆN
                    LoadSoDoBan();
                    dgvBill.DataSource = null;
                    txtTotalPrice.Text = "0 ₫";
                    dgvBill.Tag = null;
                    ThietLapKhachVangLai();
                }
            }
        }

        private void dgvBill_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var chiTiet = dgvBill.Rows[e.RowIndex].DataBoundItem as ChiTietHoaDon_DTO;
            if (chiTiet != null)
            {
                idChiTietChon = chiTiet.MaChiTiet;
            }
        }

        // 6. VIẾT LẠI HÀM TÍNH TỔNG TIỀN BẰNG LINQ CỰC KỲ NGẮN GỌN
        private string TinhTongTien(List<ChiTietHoaDon_DTO> listBill)
        {
            if (listBill == null || listBill.Count == 0) return "0 ₫";

            // 1. Tính tổng tiền gốc của các món
            double tongTienGoc = listBill.Sum(item => item.ThanhTien);

            // 2. Tính số tiền sau khi giảm giá
            // Sử dụng biến giamGia_HienTai mà Huy đã lấy được từ khách hàng
            double thanhTienSauGiam = tongTienGoc - (tongTienGoc * giamGia_HienTai / 100.0);

            // 3. Trả về định dạng tiền tệ vi-VN
            return thanhTienSauGiam.ToString("c", new System.Globalization.CultureInfo("vi-VN"));
        }
        private void ThietLapKhachVangLai()
        {
            txtSDT.Clear();
            txtTenKH.Text = "Khách vãng lai"; // Nhớ đổi từ Label sang TextBox như mình đã bàn
            txtTenKH.ReadOnly = true;
            txtTenKH.BackColor = Color.LightGray;
            lblDiem.Text = "Điểm: 0";
            lblGiamGia.Text = "Giảm giá: 0%";

            // Reset luôn 2 biến tạm dùng để thanh toán
            maKH_HienTai = null;
            giamGia_HienTai = 0;
        }
        private void txtSDT_Leave(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.Trim();

            // Reset dữ liệu tạm thời trước khi tìm kiếm mới
            maKH_HienTai = null;
            giamGia_HienTai = 0;
            lblGiamGia.Text = "Giảm giá: 0%";

            if (string.IsNullOrEmpty(sdt))
            {
                ThietLapKhachVangLai();
                return;
            }

            KhachHang_DTO kh = KhachHang_BUS.LayKhachHang(sdt);

            if (kh != null) // TÌM THẤY KHÁCH
            {
                maKH_HienTai = kh.MaKH;
                txtTenKH.Text = kh.TenKH;
                txtTenKH.ReadOnly = true;
                txtTenKH.BackColor = Color.LightGray;
                lblDiem.Text = "Điểm: " + kh.DiemTichLuy;
                btnThemNhanh.Visible = false; // Ẩn nút thêm nhanh

                // Đọc mốc điểm từ Database để tính giảm giá
                int moc5 = QuyDinh_DAO.LayGiaTri(1);
                int moc10 = QuyDinh_DAO.LayGiaTri(2);

                if (kh.DiemTichLuy >= moc10) giamGia_HienTai = 10;
                else if (kh.DiemTichLuy >= moc5) giamGia_HienTai = 5;
                else giamGia_HienTai = 0;

                lblGiamGia.Text = "Giảm giá: " + giamGia_HienTai + "%";
                if (dgvBill.Tag != null)
                {
                    int maBan = (int)dgvBill.Tag;
                    HienThiHoaDon(maBan);
                }
            }
            else // KHÔNG TÌM THẤY (Hoặc khách mới)
            {
                txtTenKH.Text = "";
                txtTenKH.ReadOnly = false;
                txtTenKH.BackColor = Color.White;
                lblDiem.Text = "Điểm: 0";
                btnThemNhanh.Visible = true; // Hiện nút thêm nhanh
            }
        }

        private void btnThemNhanh_Click(object sender, EventArgs e)
        {
            string ten = txtTenKH.Text.Trim();
            string sdt = txtSDT.Text.Trim();

            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên và Số điện thoại khách hàng!");
                txtTenKH.Focus();
                return;
            }

            // 2. Gọi tầng BUS để lưu vào CSDL
            // (Huy nhớ bổ sung hàm ThemKhachHangNhanh vào KhachHang_BUS nhé)
            if (KhachHang_BUS.ThemKhachHangNhanh(ten, sdt))
            {
                MessageBox.Show("Thêm khách hàng mới thành công!");

                // 3. Cập nhật lại giao diện
                btnThemNhanh.Visible = false;
                txtTenKH.ReadOnly = true;
                txtTenKH.BackColor = Color.LightGray;

                // 4. Quan trọng: Gọi lại hàm txtSDT_Leave để hệ thống tự truy vấn lại, 
                // lấy MaKH vừa tạo và tính toán điểm/giảm giá như khách quen.
                txtSDT_Leave(sender, e);
            }
            else
            {
                MessageBox.Show("Không thể thêm khách hàng. Vui lòng kiểm tra lại số điện thoại!");
            }
        }

        private void txtSDT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Ngăn tiếng "Bíp" khó chịu của Windows khi ấn Enter trong TextBox
                e.SuppressKeyPress = true;

                // Gọi lại hàm xử lý tìm kiếm mà Huy đã viết
                txtSDT_Leave(sender, e);

                // Nếu là khách quen (nút Thêm nhanh đang ẩn), tự động nhảy xuống ô nhập món luôn cho nhanh
                if (btnThemNhanh.Visible == false)
                {
                    cbCategory.Focus();
                }
            }
        }

        private void cbDrink_SelectedIndexChanged(object sender, EventArgs e)
        {
            KiemTraHienNutThem();
        }
    }
}