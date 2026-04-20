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
        bool isThem = false; // Biến cờ đánh dấu Thêm hay Sửa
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

            // txtMaBan.Enabled = false; (Luôn khóa mã bàn vì ID tự tăng, không cho sửa)
            txtMaBan.Enabled = false;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        void LoadTableList()
        {
            // 1. Lấy danh sách từ BUS
            List<Ban_DTO> ds = Ban_BUS.LayDanhSachBan();
            bindingSource.DataSource = ds;

            // 2. Đổ vào GridView
            dgvDanhSachBan.DataSource = null; // Reset để tránh kẹt cache
            dgvDanhSachBan.DataSource = bindingSource;

            // 3. Xử lý DataBindings (Clear trước khi Add để tránh lỗi Duplicate)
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

            // Xóa tạm DataBindings để gõ chữ mới
            txtMaBan.DataBindings.Clear();
            txtTenBan.DataBindings.Clear();
            cboTrangThai.DataBindings.Clear();

            txtMaBan.Text = "";
            txtTenBan.Text = "";
            cboTrangThai.SelectedIndex = 0; // Mặc định chọn "Trống"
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
                // Dùng TryParse ở đây để diệt tận gốc lỗi FormatException
                if (int.TryParse(txtMaBan.Text, out int ma))
                {
                    banMoi.MaBan = ma;
                    thanhCong = Ban_BUS.SuaBan(banMoi);
                }
            }

            if (thanhCong)
            {
                MessageBox.Show("Thao tác thành công!");
                LoadTableList(); // Cập nhật lại GridView ngay lập tức
                BatTat(false);   // Quay về chế độ xem, khóa TextBox lại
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
                    // Catch này cực kỳ hữu ích nếu Bàn đang có hóa đơn (vướng khóa ngoại)
                    MessageBox.Show("Lỗi: " + ex.Message + "\n(Gợi ý: Bàn này đang có dữ liệu hóa đơn, không thể xóa trực tiếp)", "Lỗi Xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
