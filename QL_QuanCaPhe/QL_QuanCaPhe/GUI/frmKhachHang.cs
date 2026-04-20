using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmKhachHang : Form
    {
        bool isThem = false;
        public frmKhachHang()
        {
            InitializeComponent();
            dgvKhachHang.AutoGenerateColumns = false;

        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var kh = dgvKhachHang.Rows[e.RowIndex].DataBoundItem as KhachHang_DTO;
                if (kh != null)
                {
                    txtMaKH.Text = kh.MaKH.ToString();
                    txtTenKH.Text = kh.TenKH;
                    txtSDT.Text = kh.SoDienThoai;
                    txtDiem.Text = kh.DiemTichLuy.ToString(); // Cho phép sửa điểm ở đây
                }
            }
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
            TrangThaiNut(true);
        }
        void LoadData()
        {
            dgvKhachHang.DataSource = KhachHang_BUS.LayDanhSach();
        }

        // Hàm điều khiển trạng thái các nút bấm
        void TrangThaiNut(bool b)
        {
            btnThem.Enabled = b;
            btnSua.Enabled = b;
            btnXoa.Enabled = b;
            btnLuu.Enabled = !b;
            btnHuy.Enabled = !b;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isThem = true;
            TrangThaiNut(false);

            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiem.Text = "0"; // Mặc định khách mới có 0 điểm
            txtTenKH.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }
            isThem = false;
            TrangThaiNut(false);
            txtTenKH.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text)) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int maKH = int.Parse(txtMaKH.Text);
                if (KhachHang_BUS.Xoa(maKH))
                {
                    MessageBox.Show("Xóa khách hàng thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không thể xóa khách hàng đã có lịch sử hóa đơn!");
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txtTenKH.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Tên và Số điện thoại không được để trống!");
                return;
            }

            // 2. Tạo đối tượng DTO để truyền dữ liệu
            KhachHang_DTO kh = new KhachHang_DTO
            {
                TenKH = txtTenKH.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                DiemTichLuy = int.Parse(txtDiem.Text)
            };

            bool kq = false;

            // 3. Thực hiện Thêm hoặc Sửa
            if (isThem)
            {
                kq = KhachHang_BUS.ThemKhachHangNhanh(kh.TenKH, kh.SoDienThoai);
            }
            else
            {
                kh.MaKH = int.Parse(txtMaKH.Text);
                kq = KhachHang_BUS.Sua(kh);
            }

            // 4. Thông báo và tải lại dữ liệu
            if (kq)
            {
                MessageBox.Show("Lưu thông tin thành công!");
                LoadData();
                TrangThaiNut(true);
            }
            else
            {
                MessageBox.Show("Thao tác thất bại! Kiểm tra lại SĐT có bị trùng không.");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            TrangThaiNut(true);
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiem.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim().ToLower();

            // 1. Lấy toàn bộ danh sách khách hàng từ BUS
            List<KhachHang_DTO> dsGoc = KhachHang_BUS.LayDanhSach();

            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu ô tìm kiếm trống, hiện lại toàn bộ danh sách
                dgvKhachHang.DataSource = dsGoc;
            }
            else
            {
                // 2. Dùng LINQ để lọc theo Tên hoặc Số điện thoại
                var dsLoc = dsGoc.Where(kh => kh.TenKH.ToLower().Contains(keyword) ||
                                             kh.SoDienThoai.Contains(keyword))
                                 .ToList();

                // 3. Cập nhật lại lưới hiển thị
                dgvKhachHang.DataSource = null;
                dgvKhachHang.DataSource = dsLoc;
            }
        }
    }
}
