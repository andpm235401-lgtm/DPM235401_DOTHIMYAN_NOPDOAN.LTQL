using BUS;
using Microsoft.Reporting.WinForms;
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
    public partial class frmDoanhThu : Form
    {
        public frmDoanhThu()
        {
            InitializeComponent();
        }

        private void frmDoanhThu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLyQuanCaPheDataSet.HoaDon' table. You can move, or remove it, as needed.
            this.hoaDonTableAdapter.Fill(this.quanLyQuanCaPheDataSet.HoaDon);
            btnThongKe_Click(sender, e);
            this.reportViewer1.RefreshReport();
            this.reportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            this.reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            /// 1. Lấy dữ liệu từ BUS (dt có thể có dữ liệu hoặc trống)
            DataTable dt = HoaDon_BUS.LayDoanhThu(dtpTuNgay.Value, dtpDenNgay.Value);

            // 2. Luôn luôn cập nhật Report (không dùng 'if' ở đây nữa)
            this.reportViewer1.LocalReport.ReportPath = "rbDoanhThu.rdlc";
            ReportDataSource rds = new ReportDataSource("dsDoanhThu", dt);

            this.reportViewer1.LocalReport.DataSources.Clear();
            this.reportViewer1.LocalReport.DataSources.Add(rds);

            // 3. Refresh lại để máy xóa dữ liệu cũ và hiện bảng trống nếu dt không có dòng nào
            this.reportViewer1.RefreshReport();

            
        }
    }
}
