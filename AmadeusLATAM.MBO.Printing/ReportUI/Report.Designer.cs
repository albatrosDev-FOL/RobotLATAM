namespace AmadeusLATAM.MBO.Printing.ReportUI
{
    partial class Report
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.PrintViewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.pnReport = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // PrintViewer
            // 
            this.PrintViewer.ActiveViewIndex = -1;
            this.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default;
            this.PrintViewer.DisplayBackgroundEdge = false;
            this.PrintViewer.DisplayToolbar = false;
            this.PrintViewer.Location = new System.Drawing.Point(109, 10);
            this.PrintViewer.Name = "PrintViewer";
            this.PrintViewer.SelectionFormula = "";
            this.PrintViewer.ShowCloseButton = false;
            this.PrintViewer.ShowExportButton = false;
            this.PrintViewer.ShowGroupTreeButton = false;
            this.PrintViewer.ShowPrintButton = false;
            this.PrintViewer.ShowRefreshButton = false;
            this.PrintViewer.Size = new System.Drawing.Size(225, 36);
            this.PrintViewer.TabIndex = 1;
            // 
            // pnReport
            // 
            this.pnReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnReport.Location = new System.Drawing.Point(0, 0);
            this.pnReport.Name = "pnReport";
            this.pnReport.Size = new System.Drawing.Size(134, 30);
            this.pnReport.TabIndex = 0;
            // 
            // Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(134, 30);
            this.Controls.Add(this.pnReport);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Report";
            this.ShowIcon = false;
            this.Text = "Report";
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer PrintViewer;
        private System.Windows.Forms.Panel pnReport;
    }
}