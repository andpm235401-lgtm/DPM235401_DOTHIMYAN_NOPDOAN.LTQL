using BUS;
using DAO;
using DTO; // Nhớ thêm using DTO để gọi TaiKhoan_DTO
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
    public partial class frmTaiKhoan : Form
    {
        BindingSource bindingSource = new BindingSource();
        string taiKhoanGoc = "";

        public frmTaiKhoan()
        {
            InitializeComponent();
            dgvTaiKhoan.AutoGenerateColumns = false;
        }

        private void frmNguoiDung_Load(object sender, EventArgs e)
        {
            LoadLoaiTaiKhoan();
            LoadDanhSachTaiKhoan();
            BatTat(false);
        }

        private void BatTat(bool giaTri)
        {
            txtTenDangNhap.Enabled = giaTri;
            txtTenHienThi.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboLoaiTaiKhoan.Enabled = giaTri;

            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnDatLaiMatKhau.Enabled = !giaTri;
        }

        void LoadLoaiTaiKhoan()
        {
            DataTable dtType = new DataTable();
            dtType.Columns.Add("Name", typeof(string));
            dtType.Columns.Add("Value", typeof(int));

            dtType.Rows.Add("Nhân viên (Staff)", 0);
            dtType.Rows.Add("Quản lý (Admin)", 1);

            cboLoaiTaiKhoan.DataSource = dtType;
            cboLoaiTaiKhoan.DisplayMember = "Name";
            cboLoaiTaiKhoan.ValueMember = "Value";
        }

        void LoadDanhSachTaiKhoan()
        {
            // 1. Dùng TaiKhoan_BUS trả về List<TaiKhoan_DTO>
            List<TaiKhoan_DTO> ds = TaiKhoan_BUS.LayDanhSach();

            bindingSource.DataSource = ds;
            dgvTaiKhoan.DataSource = bindingSource;

            txtTenDangNhap.DataBindings.Clear();
            txtTenHienThi.DataBindings.Clear();
            cboLoaiTaiKhoan.DataBindings.Clear();

            // 2. DataBindings lấy dữ liệu từ các thuộc tính (Property) của DTO
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap");
            txtTenHienThi.DataBindings.Add("Text", bindingSource, "TenHienThi");
            cboLoaiTaiKhoan.DataBindings.Add("SelectedValue", bindingSource, "LoaiTaiKhoan");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            taiKhoanGoc = "";
            BatTat(true);

            txtTenDangNhap.DataBindings.Clear();
            txtTenHienThi.DataBindings.Clear();
            txtMatKhau.DataBindings.Clear();
            cboLoaiTaiKhoan.DataBindings.Clear();

            txtTenDangNhap.Text = "";
            txtTenHienThi.Text = "";
            txtMatKhau.Text = "";
            cboLoaiTaiKhoan.SelectedIndex = 0;
            txtTenDangNhap.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text == "") return;
            taiKhoanGoc = txtTenDangNhap.Text;
            BatTat(true);
            txtTenDangNhap.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text.Trim() == "") { MessageBox.Show("Chưa nhập Tên đăng nhập!"); return; }
            if (txtTenHienThi.Text.Trim() == "") { MessageBox.Show("Chưa nhập Tên hiển thị!"); return; }

            // Logic kiểm tra trùng tên đăng nhập
            if (taiKhoanGoc == "" || (taiKhoanGoc != "" && txtTenDangNhap.Text != taiKhoanGoc))
            {
                if (TaiKhoan_BUS.KiemTraTonTai(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Tên đăng nhập này đã tồn tại! Vui lòng chọn tên khác.");
                    txtTenDangNhap.Focus();
                    return;
                }
            }

            // GOM DỮ LIỆU THÀNH ĐỐI TƯỢNG DTO
            TaiKhoan_DTO tkMoi = new TaiKhoan_DTO()
            {
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                TenHienThi = txtTenHienThi.Text.Trim(),
                LoaiTaiKhoan = (int)cboLoaiTaiKhoan.SelectedValue,
                MatKhau = TaiKhoan_DAO.MaHoaMD5("1")
            };
            

            if (taiKhoanGoc == "") // THÊM MỚI
            {
                if (tkMoi.MatKhau.Trim() == "") { MessageBox.Show("Chưa nhập Mật khẩu!"); return; }

                // TRUYỀN DTO XUỐNG BUS
                if (TaiKhoan_BUS.Them(tkMoi))
                {
                    MessageBox.Show("Thêm tài khoản thành công!");
                }
            }
            else // SỬA
            {
                // TRUYỀN DTO XUỐNG BUS KÈM TÊN TÀI KHOẢN CŨ
                if (TaiKhoan_BUS.Sua(taiKhoanGoc, tkMoi))
                {
                    MessageBox.Show("Cập nhật tài khoản thành công!");
                }
            }

            LoadDanhSachTaiKhoan();
            BatTat(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text;
            if (user == "") return;

            if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản [" + user + "]?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (TaiKhoan_BUS.Xoa(user))
                {
                    MessageBox.Show("Đã xóa tài khoản!");
                    LoadDanhSachTaiKhoan();
                }
            }
        }

        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text;
            if (user == "") return;

            if (MessageBox.Show("Đặt lại mật khẩu cho [" + user + "] về mặc định là '1'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (TaiKhoan_BUS.DatLaiMatKhau(user))
                {
                    MessageBox.Show("Đã Reset mật khẩu thành công!");
                    LoadDanhSachTaiKhoan();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTat(false);
            LoadDanhSachTaiKhoan();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTaiKhoan.Columns[e.ColumnIndex].DataPropertyName == "LoaiTaiKhoan")
            {
                if (e.Value != null)
                {
                    int type = Convert.ToInt32(e.Value);
                    e.Value = (type == 1) ? "Quản lý (Admin)" : "Nhân viên";
                    e.FormattingApplied = true;
                }
            }
        }
    }
}