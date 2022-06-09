using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.Printing
{
    public abstract class Print
    {
        public ReportUI.Report Viewer;
        public string MstrUdlFileName = "BackOffice.udl";
        public Collection ObjParameters;
        public abstract byte[] GeneratePrinting(int idDocument);

        #region Methods
        protected void AddParameter(string name, System.Data.DbType type, Object value, System.Data.ParameterDirection direction) {
            System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter();
            oParam.ParameterName = name;
            oParam.DbType = type;
            oParam.Value = value;
            oParam.Direction = direction;
            ObjParameters.Add(oParam);
        }
        protected void PrintDocument(CrystalDecisions.Windows.Forms.CrystalReportViewer ViewerReport,Integra_Report.Integra_report.ReportDocument rptReport)
        {
            try
            {
                ViewerReport.ReportSource = rptReport;
                ViewerReport.ParameterFieldInfo = rptReport.ParameterFields;
                ViewerReport.Refresh();
            }catch(Exception ex)
            {
                throw ex;
            }
        }
        protected byte[] GeneratePDF(string name, Integra_Report.Integra_report.ReportDocument rptReport)
        {
            try
            {

                byte[] bytes;
                string rutaTemp = ConfigurationManager.AppSettings["pdfpath"].ToString();
                string rutaFile = ConfigurationManager.AppSettings["pdfpath"].ToString() + @"\" + name + ".pdf";
                if (!Directory.Exists(rutaTemp)) {
                    Directory.CreateDirectory(rutaTemp);
                }
                rptReport.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, rutaFile);
                bytes = System.IO.File.ReadAllBytes(rutaFile);
                //try
                //{
                //    File.Delete(rutaFile);
                //}
                //catch { }
                return bytes;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
