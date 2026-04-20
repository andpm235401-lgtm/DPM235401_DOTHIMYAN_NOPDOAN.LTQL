using DAO;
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
    public partial class frmDoiDiem : Form
    {
        public frmDoiDiem()
        {
            InitializeComponent();
        }

        private void frmDoiDiem_Load(object sender, EventArgs e)
        {
            numMuc5.Value = QuyDinh_DAO.LayGiaTri(1);
            numMuc10.Value = QuyDinh_DAO.LayGiaTri(2);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int giaTri5 = (int)numMuc5.Value;
            int giaTri10 = (int)numMuc10.Value;

            // Gọi DAO cập nhật xuống Database
            if (QuyDinh_DAO.CapNhat(1, giaTri5) && QuyDinh_DAO.CapNhat(2, giaTri10))
            {
                MessageBox.Show("Thay đổi quy định điểm thành công!");
                this.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
