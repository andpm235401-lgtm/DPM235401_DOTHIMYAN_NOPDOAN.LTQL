using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmDoUong : Form
    {
        BindingSource bindingSource = new BindingSource();
        bool isThem = false;

        public frmDoUong()
        {
            InitializeComponent();
        }

        private void frmDoUong_Load(object sender, EventArgs e)
        {
            dgvDrinks.AutoGenerateColumns = false;
            LayDanhSachLoaiNuoc();
            LayDanhSachDoUong();
            BatTat(false);
        }

        private void LayDanhSachDoUong()
        {        
            List<Mon_DTO> ds = Mon_BUS.LayDanhSachMon();
            bindingSource.DataSource = ds;
            dgvDrinks.DataSource = bindingSource;
            txtID.DataBindings.Clear();
            txtTenDoUong.DataBindings.Clear();
            numGia.DataBindings.Clear();
            cboLoaiNuoc.DataBindings.Clear();

            txtID.DataBindings.Add("Text", bindingSource, "MaMon", true, DataSourceUpdateMode.Never);
            txtTenDoUong.DataBindings.Add("Text", bindingSource, "TenMon", true, DataSourceUpdateMode.Never);
            numGia.DataBindings.Add("Value", bindingSource, "DonGia", true, DataSourceUpdateMode.Never);
            cboLoaiNuoc.DataBindings.Add("SelectedValue", bindingSource, "MaLoai", true, DataSourceUpdateMode.Never);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDoUong.Text))
            {
                MessageBox.Show("Tên món không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenDoUong.Focus();
                return;
            }
            Mon_DTO monMoi = new Mon_DTO()
            {
                TenMon = txtTenDoUong.Text.Trim(),
                MaLoai = (int)cboLoaiNuoc.SelectedValue,
                DonGia = numGia.Value
            };

            bool ketQua = false; 

            if (isThem)
            {
                ketQua = Mon_BUS.ThemMon(monMoi); 
            }
            else
            {
                monMoi.MaMon = int.Parse(txtID.Text);
                ketQua = Mon_BUS.SuaMon(monMoi); 
            }

            if (ketQua)
            {
                MessageBox.Show("Thao tác thành công!");
                LayDanhSachDoUong(); 
                BatTat(false);
            }
            else
            {
                MessageBox.Show("Thao tác thất bại! Vui lòng kiểm tra lại.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) return;

            if (MessageBox.Show("Xóa món này sẽ xóa lịch sử bán hàng liên quan.\nBạn có chắc không?",
                "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int maMon = int.Parse(txtID.Text);
                if (Mon_BUS.XoaMon(maMon))
                {
                    MessageBox.Show("Đã xóa thành công!");
                    LayDanhSachDoUong();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Món ăn này có thể đang nằm trong một hóa đơn chưa thanh toán.");
                }
            }
        }
        private void BatTat(bool giaTri)
        {
            txtTenDoUong.Enabled = giaTri;
            cboLoaiNuoc.Enabled = giaTri;
            numGia.Enabled = giaTri;
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void LayDanhSachLoaiNuoc()
        {
            cboLoaiNuoc.DataSource = DanhMuc_BUS.LayDanhSach();
            cboLoaiNuoc.DisplayMember = "TenLoai";
            cboLoaiNuoc.ValueMember = "MaLoai";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isThem = true;
            BatTat(true);
            txtID.DataBindings.Clear();
            txtTenDoUong.DataBindings.Clear();
            numGia.DataBindings.Clear();
            cboLoaiNuoc.DataBindings.Clear();
            txtID.Text = "";
            txtTenDoUong.Text = "";
            numGia.Value = 0;
            txtTenDoUong.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) return;
            isThem = false;
            BatTat(true);
            txtTenDoUong.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTat(false);
            LayDanhSachDoUong();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}