using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AmadeusLATAM.MBO.Printing.ReportUI
{
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();
            PrintViewer.Dock = DockStyle.Fill;
            pnReport.Controls.Add(PrintViewer);
            this.ControlBox = false;
        }

        public CrystalDecisions.Windows.Forms.CrystalReportViewer GetReportViewer()
        {
            return PrintViewer;
        }
    }
}
