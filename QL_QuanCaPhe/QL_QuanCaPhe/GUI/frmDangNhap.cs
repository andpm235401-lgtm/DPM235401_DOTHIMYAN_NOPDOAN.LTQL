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
    public partial class frmDangNhap : Form
    {
        public static TaiKhoan_DTO tkDangNhap = null;
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string ten = txtTenDangNhap.Text.Trim();
            string mk = txtMatKhau.Text;

            var user = TaiKhoan_BUS.LayTaiKhoan(ten, mk);

            if (user != null)
            {
                // Gán dữ liệu cho hệ thống
                frmMain.bDangNhap = true;
                frmMain.CurrentUser = user;

                MessageBox.Show("Chào mừng " + user.TenHienThi + "!", "Thông báo");

                // Gọi hàm của Form mẹ để mở khóa Menu
                // Lúc này HienThiMenu đã là public nên sẽ không còn lỗi Protection Level
                if (this.MdiParent != null)
                {
                    ((frmMain)this.MdiParent).HienThiMenu();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                txtTenDangNhap.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
