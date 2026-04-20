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
    public partial class frmMonBanChay : Form
    {
        public frmMonBanChay()
        {
            InitializeComponent();
        }

        private void frmMonBanChay_Load(object sender, EventArgs e)
        {

            btnThongKe_Click(sender, e);
            this.reportViewer2.ZoomMode = ZoomMode.PageWidth;
            this.reportViewer2.SetDisplayMode(DisplayMode.PrintLayout);
            this.reportViewer2.RefreshReport();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DataTable dt = HoaDon_BUS.LayMonBanChay(dtpTuNgay.Value, dtpDenNgay.Value);
            this.reportViewer2.LocalReport.ReportPath = "rbMonBanChay.rdlc";
            ReportDataSource rds = new ReportDataSource("dtMonBanChay", dt);

            this.reportViewer2.LocalReport.DataSources.Clear();
            this.reportViewer2.LocalReport.DataSources.Add(rds);
            this.reportViewer2.RefreshReport();
        }
    }
    
}
