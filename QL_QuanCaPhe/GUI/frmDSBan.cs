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
    public partial class frmDSBan : Form
    {
        BindingSource bindingSource = new BindingSource();
        bool isThem = false; 
        public frmDSBan()
        {
            InitializeComponent();
            dgvDanhSachBan.AutoGenerateColumns = false;

        }

        private void frmDSBan_Load(object sender, EventArgs e)
        {
            LoadTableList();
            BatTat(false);
        }
        private void BatTat(bool giaTri)
        {
            txtTenBan.Enabled = giaTri;
            cboTrangThai.Enabled = giaTri;

            btnLuu.Enabled = giaTri;
            txtMaBan.Enabled = false;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        void LoadTableList()
        {
            List<Ban_DTO> ds = Ban_BUS.LayDanhSachBan();
            bindingSource.DataSource = ds;

            dgvDanhSachBan.DataSource = null;
            dgvDanhSachBan.DataSource = bindingSource;
            txtMaBan.DataBindings.Clear();
            txtTenBan.DataBindings.Clear();
            cboTrangThai.DataBindings.Clear();

            txtMaBan.DataBindings.Add("Text", bindingSource, "MaBan", true, DataSourceUpdateMode.Never);
            txtTenBan.DataBindings.Add("Text", bindingSource, "TenBan", true, DataSourceUpdateMode.Never);
            cboTrangThai.DataBindings.Add("Text", bindingSource, "TrangThai", true, DataSourceUpdateMode.Never);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isThem = true;
            BatTat(true);
            txtMaBan.DataBindings.Clear();
            txtTenBan.DataBindings.Clear();
            cboTrangThai.DataBindings.Clear();

            txtMaBan.Text = "";
            txtTenBan.Text = "";
            cboTrangThai.SelectedIndex = 0;
            txtTenBan.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaBan.Text)) return;
            isThem = false;
            BatTat(true);
            txtTenBan.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtTenBan.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tên bàn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return;
            }

            Ban_DTO banMoi = new Ban_DTO()
            {
                TenBan = txtTenBan.Text.Trim(),
                TrangThai = cboTrangThai.Text
            };

            bool thanhCong = false;

            if (isThem)
            {
                thanhCong = Ban_BUS.ThemBan(banMoi);
            }
            else
            {
                if (int.TryParse(txtMaBan.Text, out int ma))
                {
                    banMoi.MaBan = ma;
                    thanhCong = Ban_BUS.SuaBan(banMoi);
                }
            }

            if (thanhCong)
            {
                MessageBox.Show("Thao tác thành công!");
                LoadTableList(); 
                BatTat(false);   
            }
            else
            {
                MessageBox.Show("Thao tác thất bại, vui lòng kiểm tra lại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaBan.Text)) return;

            if (MessageBox.Show("Xóa bàn này có thể ảnh hưởng đến hóa đơn cũ.\nBạn chắc chắn chứ?",
                "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int maBan = int.Parse(txtMaBan.Text);
                    if (Ban_BUS.XoaBan(maBan))
                    {
                        MessageBox.Show("Xóa bàn thành công!");
                        LoadTableList();
                    }
                    else MessageBox.Show("Xóa thất bại!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message + "\n(Gợi ý: Bàn này đang có dữ liệu hóa đơn, không thể xóa trực tiếp)", "Lỗi Xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
