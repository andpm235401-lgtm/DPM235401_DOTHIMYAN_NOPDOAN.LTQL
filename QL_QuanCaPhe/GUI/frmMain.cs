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
    public partial class frmMain : Form
    {
        frmBanHang frmBH;
        frmDanhMucMon frmDMM;
        frmDoUong frmDU; 
        frmDSBan frmB;
        frmDangNhap frmDN;
        frmDoiMatKhau frmDMK;
        frmTaiKhoan frmTK;
        frmDoanhThu frmDT;
        frmMonBanChay frmMBC;
        frmKhachHang frmKH;
        frmDoiDiem frmDD;
        AboutBox fAboutBox;
        public static bool bDangNhap;
        public static TaiKhoan_DTO CurrentUser;
        public frmMain()
        {
            InitializeComponent();
            this.IsMdiContainer = true; 

            bDangNhap = false;
            CurrentUser = null;
            HienThiMenu();
        }


        private void BatTat(bool status)
        {
            mnuQuanly.Enabled = status;
            mnuBanHang.Enabled = status;
        }
        public void HienThiMenu()
        {
            mnuDangNhap.Enabled = !bDangNhap;
            mnuDangXuat.Enabled = bDangNhap;

            if (bDangNhap && CurrentUser != null)
            {
                mnuDoiMatKhau.Enabled = true;
                string vaiTro = (CurrentUser.LoaiTaiKhoan == 1) ? "Quản lý" : "Nhân viên";
                lblTrangThai.Text = string.Format("{0}: {1} | Đăng nhập lúc: {2}",
                vaiTro, CurrentUser.TenHienThi, DateTime.Now.ToString("HH:mm:ss"));
                int iQuyen = CurrentUser.LoaiTaiKhoan;

                switch (iQuyen)
                {
                    case 1: 
                        BatTat(true); 
                        mnuThongKe.Enabled = true;

                        break;

                    case 0: 
                        mnuBanHang.Enabled = true;
                        mnuDoUong.Enabled = false;
                        mnuBan.Enabled = false;
                        mnuThongKe.Enabled = false;
                        mnuQuanly.Enabled = false;
                        break;
                }
            }
            else
            {
                lblTrangThai.Text = "Trạng thái: Chưa đăng nhập";
                BatTat(false);
                mnuDoiMatKhau.Enabled = false;
                mnuThongKe.Enabled = false;

            }
        }
        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            if (frmDN == null || frmDN.IsDisposed)
            {
                frmDN = new frmDangNhap();
                frmDN.MdiParent = this; 
                frmDN.Show();
            }
            else
            {
                frmDN.Activate();
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren) f.Close();

            bDangNhap = false;
            CurrentUser = null;
            HienThiMenu();
            MessageBox.Show("Đã đăng xuất khỏi hệ thống!");
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Thông báo", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        

        private void mnuDoUong_Click(object sender, EventArgs e)
        {
            if (frmDU == null || frmDU.IsDisposed)
            {
                frmDU = new frmDoUong(); 
                frmDU.MdiParent = this;
                frmDU.Show();
            }
            else frmDU.Activate();
        }

      

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            if (frmDMK == null || frmDMK.IsDisposed)
            {
                frmDMK = new frmDoiMatKhau(CurrentUser);
                frmDMK.MdiParent = this;
                frmDMK.Show();
            }
            else frmDMK.Activate();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            HienThiMenu();
            mnuDangNhap_Click(sender, e);
        }

        private void mnuBanHang_Click(object sender, EventArgs e)
        {
            if (frmBH == null || frmBH.IsDisposed)
            {
                frmBH = new frmBanHang();
                frmBH.MdiParent = this;
                frmBH.Show();
            }
            else frmBH.Activate();
        }

        private void mnuBan_Click(object sender, EventArgs e)
        {
            if (frmB == null || frmB.IsDisposed)
            {
                frmB = new frmDSBan();
                frmB.MdiParent = this;
                frmB.Show();
            }
            else frmB.Activate();
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            if (frmTK == null || frmTK.IsDisposed)
            {
                frmTK = new frmTaiKhoan();
                frmTK.MdiParent = this;
                frmTK.Show();
            }
            else frmTK.Activate();
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            if (frmMBC == null || frmMBC.IsDisposed)
            {
                frmMBC = new frmMonBanChay();
                frmMBC.MdiParent = this;
                frmMBC.Show();
            }
            else frmMBC.Activate();
        }

        private void mnuDoanhThu_Click(object sender, EventArgs e)
        {
            if (frmDT == null || frmDT.IsDisposed)
            {
                frmDT = new frmDoanhThu();
                frmDT.MdiParent = this;
                frmDT.Show();
            }
            else frmDT.Activate();
        }

        private void mnuDMMon_Click(object sender, EventArgs e)
        {
            if (frmDMM == null || frmDMM.IsDisposed)
            {
                frmDMM = new frmDanhMucMon();
                frmDMM.MdiParent = this;
                frmDMM.Show();
            }
            else frmDMM.Activate();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            if (frmKH == null || frmKH.IsDisposed)
            {
                frmKH = new frmKhachHang();
                frmKH.MdiParent = this;
                frmKH.Show();
            }
            else frmKH.Activate();
        }

        private void mnuQuyDinhDiem_Click(object sender, EventArgs e)
        {
            if (frmDD == null || frmDD.IsDisposed)
            {
                frmDD = new frmDoiDiem();
                frmDD.MdiParent = this;
                frmDD.Show();
            }
            else frmDD.Activate();
        }

        private void mnuHDSD_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, "HDSD.chm");
        }

        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            if (fAboutBox == null || fAboutBox.IsDisposed)
            {
                fAboutBox = new AboutBox();
                fAboutBox.MdiParent = this;
                fAboutBox.Show();
            }
            else fAboutBox.Activate();
        }

        private void mnuSaoLuu_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog saoluuFolder = new FolderBrowserDialog();
            saoluuFolder.Description = "Chọn thư mục lưu trữ";
            if (saoluuFolder.ShowDialog() == DialogResult.OK)
            {
                string sDuongDan = saoluuFolder.SelectedPath;
                if (CSDL_BUS.SaoLuu(sDuongDan) == true)
                    MessageBox.Show("Đã sao lưu dữ liệu vào " + sDuongDan);
                else
                    MessageBox.Show("Thao tác không thành công");
            }
        }

        private void mnuPhucHoi_Click(object sender, EventArgs e)
        {
            OpenFileDialog phuchoiFile = new OpenFileDialog();
            phuchoiFile.Filter = "*.bak|*.bak";
            phuchoiFile.Title = "Chọn tập tin phục hồi (.bak)";
            if (phuchoiFile.ShowDialog() == DialogResult.OK && phuchoiFile.CheckFileExists == true)
            {
                string sDuongDan = phuchoiFile.FileName;
                if (CSDL_BUS.PhucHoi(sDuongDan) == true)
                    MessageBox.Show("Thành công");
                else
                    MessageBox.Show("Thất bại");
            }
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}