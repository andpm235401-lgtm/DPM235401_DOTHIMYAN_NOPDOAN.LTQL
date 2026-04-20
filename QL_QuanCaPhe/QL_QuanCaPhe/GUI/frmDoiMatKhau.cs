using System;
using System.Windows.Forms;
using DTO;
using BUS;

namespace GUI
{
    public partial class frmDoiMatKhau : Form
    {
        // Khai báo biến để lưu thông tin tài khoản đang đăng nhập
        TaiKhoan_DTO userHienTai;

        // Constructor mặc định (để Designer không lỗi)
        public frmDoiMatKhau(TaiKhoan_DTO tk)
        {
            InitializeComponent();
            this.userHienTai = tk;

            // Gán dữ liệu ngay tại đây để không phụ thuộc vào sự kiện Load
            if (this.userHienTai != null)
            {
                txtTenDangNhap.Text = userHienTai.TenDangNhap;
            }
        }

       

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            // Nếu có dữ liệu người dùng, tự động điền vào TextBox và khóa lại
            if (userHienTai != null)
            {
                txtTenDangNhap.Text = userHienTai.TenDangNhap;
                txtTenDangNhap.ReadOnly = true;
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string mkCu = txtMatKhauCu.Text;
            string mkMoi = txtMatKhauMoi.Text;
            string xacNhan = txtXacNhanMatKhau.Text;

            // Gọi hàm DoiMatKhau từ BUS mà Huy vừa gửi
            string ketQua = TaiKhoan_BUS.DoiMatKhau(tenDN, mkCu, mkMoi, xacNhan);

            if (ketQua == "Thành công")
            {
                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show(ketQua, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkHienThiMK_CheckedChanged(object sender, EventArgs e)
        {
            // Hiển thị hoặc ẩn mật khẩu dựa trên checkbox
            char passChar = chkHienThiMK.Checked ? '\0' : '*';
            txtMatKhauCu.PasswordChar = passChar;
            txtMatKhauMoi.PasswordChar = passChar;
            txtXacNhanMatKhau.PasswordChar = passChar;
        }
    }
}