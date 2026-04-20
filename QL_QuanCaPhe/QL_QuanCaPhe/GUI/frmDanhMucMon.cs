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
    public partial class frmDanhMucMon : Form
    {
        bool isThem = false;
        public frmDanhMucMon()
        {
            InitializeComponent();
            dgvDanhMuc.AutoGenerateColumns = false;
        }

        private void frmDanhMucMon_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        void LoadData()
        {
            dgvDanhMuc.DataSource = DanhMuc_BUS.LayDanhSach();
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = row.Cells["TenLoai"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isThem = true; // Đánh dấu đang ở chế độ Thêm

            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtTenLoai.Focus();

            // Đóng/mở các nút
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaLoai.Text))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa từ danh sách!");
                return;
            }

            isThem = false; // Đánh dấu đang ở chế độ Sửa
            txtTenLoai.Focus();

            // Đóng/mở các nút
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaLoai.Text)) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Hỏi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int maLoai = int.Parse(txtMaLoai.Text);
                // Lưu ý: Nếu loại này đang chứa các món ăn, SQL có thể báo lỗi khóa ngoại (Foreign Key constraint)
                if (DanhMuc_BUS.Xoa(maLoai))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    txtMaLoai.Clear();
                    txtTenLoai.Clear();
                }
                else MessageBox.Show("Không thể xóa! Có thể danh mục này đang chứa món ăn.");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                txtTenLoai.Focus();
                return;
            }

            // 2. Tạo đối tượng DTO
            DanhMuc_DTO dm = new DanhMuc_DTO { TenLoai = txtTenLoai.Text.Trim() };

            bool ketQua = false;

            // 3. Tách nhánh Thêm hoặc Sửa
            if (isThem)
            {
                // THÊM MỚI
                ketQua = DanhMuc_BUS.Them(dm);
                if (ketQua) MessageBox.Show("Thêm danh mục thành công!");
            }
            else
            {
                // CẬP NHẬT (SỬA)
                if (string.IsNullOrEmpty(txtMaLoai.Text)) return;
                dm.MaLoai = int.Parse(txtMaLoai.Text);
                ketQua = DanhMuc_BUS.Sua(dm);
                if (ketQua) MessageBox.Show("Cập nhật danh mục thành công!");
            }

            // 4. Xử lý sau khi lưu thành công
            if (ketQua)
            {
                LoadData(); // Cập nhật lại GridView ngay lập tức
                txtMaLoai.Clear();
                txtTenLoai.Clear();

                // Trả lại trạng thái các nút
                btnLuu.Enabled = false;
                btnThem.Enabled = true;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            else
            {
                MessageBox.Show("Lưu thất bại! Vui lòng kiểm tra lại.");
            }
        }
    }
}
