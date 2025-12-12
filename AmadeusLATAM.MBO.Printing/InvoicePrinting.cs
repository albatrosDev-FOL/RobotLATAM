using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Integra_Report.Integra_report;
using Microsoft.VisualBasic;
using QRCoder;

namespace AmadeusLATAM.MBO.Printing
{
    public class InvoicePrinting:Print
    {
        public override byte[] GeneratePrinting(int idDocument)
        {
            Viewer = new ReportUI.Report();
            Viewer.Show();
            try
            {
                string documentNumber;
                string numberInvoice;
                string prefix;
                string qrCode;
                int idTravelAgency;
                string pathReport;
                Boolean ado;
                string sp;
                string userDB= ConfigurationManager.AppSettings["UserBD"].ToString();
                string passwordDB = ConfigurationManager.AppSettings["PwdBD"].ToString();
                string serverDB = ConfigurationManager.AppSettings["DBServerName"].ToString();
                string nameDB = ConfigurationManager.AppSettings["DBName"].ToString();
                Random random = new Random();
                CrystalDecisions.Shared.TableLogOnInfo myLogin;               

                byte[] pdfFile = null;

                DataTable dtData = GetInvoiceData(idDocument);
                if (dtData != null)
                {
                    documentNumber = dtData.Rows[0]["invoiceNumber"].ToString();
                    prefix = dtData.Rows[0]["Prefix"].ToString();
                    idTravelAgency = Convert.ToInt32(dtData.Rows[0]["travelAgyBranchId"]);
                    qrCode = dtData.Rows[0]["QRCode"].ToString();
                    numberInvoice = documentNumber;
                    if (!string.IsNullOrEmpty(prefix))
                        numberInvoice = numberInvoice.Substring(prefix.Length);


                    DataTable dtFormats = GetFormats(idTravelAgency);
                    if (dtFormats != null)
                    {
                        pathReport = Directory.GetCurrentDirectory() + dtFormats.Rows[0]["ReportName"];
                        ado = Convert.ToBoolean(dtFormats.Rows[0]["IsADO"]);
                        sp = dtFormats.Rows[0]["sp"].ToString();

                        Integra_Base.Integra_Base.QRCode qrFile = new Integra_Base.Integra_Base.QRCode();
                        if(!Directory.Exists(Directory.GetCurrentDirectory().ToString() + @"\CodeQR\"))
                        {
                            Directory.CreateDirectory(Directory.GetCurrentDirectory().ToString() + @"\CodeQR\");
                        }
                        qrFile.GetImageCodeQR(qrCode,documentNumber, Directory.GetCurrentDirectory().ToString() + @"\CodeQR\");


                        Integra_Report.Integra_report.ReportDocument rptReport = new Integra_Report.Integra_report.ReportDocument();
                        if (!ado)
                        {
                            
                            rptReport.Load(pathReport);
                            rptReport.SetDatabaseLogon(userDB, passwordDB, serverDB, nameDB);
                            rptReport.SetParameterValue("@InitialInvoiceNumber", numberInvoice);
                            rptReport.SetParameterValue("@EndInvoiceNumber", numberInvoice);
                            rptReport.SetParameterValue("@travelagencybranchId", idTravelAgency.ToString());
                            rptReport.SetParameterValue("@Prefix", prefix.ToString());
                            rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() + @"\CodeQR\CodeQR");

                            appAgyBranchParameter.AppAgyBranchParameter objBranchParameter = new appAgyBranchParameter.AppAgyBranchParameter();
                            objBranchParameter.ParameterId = 10;
                            objBranchParameter.TravelAgencyBranchId = idTravelAgency;
                            objBranchParameter.UdlFileName = MstrUdlFileName;
                            objBranchParameter.GetParameterValue();
                            if (objBranchParameter.booleanValue) {
                                rptReport.SetParameterValue("@Original", true);
                                rptReport.SetParameterValue("@Manual", false);
                            }
                            foreach (CrystalDecisions.CrystalReports.Engine.Table MyTable in rptReport.Database.Tables)
                            {
                                myLogin = MyTable.LogOnInfo;
                                myLogin.ConnectionInfo.Password = passwordDB;
                                myLogin.ConnectionInfo.UserID = userDB;
                                MyTable.ApplyLogOnInfo(myLogin);
                            }

                            //PrintDocument(Viewer.GetReportViewer(), rptReport);                           
                            //pdfFile = GeneratePDF(idDocument.ToString() + "_" + random.Next(0, 1000000).ToString(), rptReport);
                        }
                        else
                        {
                            DataSet dsFactura = new DataSet();
                            dsFactura = GetInvoiceData(sp, numberInvoice, idTravelAgency, prefix);
                            string fact="";
                            string moneda="";
                            string monto="";
                            if (dsFactura != null)
                            {
                                foreach (DataRow row in dsFactura.Tables[0].Rows)
                                {
                                    if (row["InvoiceNumber"].ToString() != fact)
                                    {
                                        moneda = row["CoinIATACode"].ToString();
                                        fact = row["InvoiceNumber"].ToString();
                                        monto = BackOffice.Backoffice.General.ValorLetras(Convert.ToDecimal(row["totFactura"]), moneda);
                                    }
                                    row.BeginEdit();
                                    row["Monto"] = monto;
                                    row.EndEdit();
                                }
                                rptReport.Load(pathReport);
                                //rptReport.SetParameterValue("@Prefix", prefix.ToString());
                                rptReport.SetParameterValue("PicturePath", Directory.GetCurrentDirectory().ToString() + @"\CodeQR\CodeQR");
                                rptReport.SetParameterValue("@Prefix", prefix.ToString());

                                appAgyBranchParameter.AppAgyBranchParameter objBranchParameter = new appAgyBranchParameter.AppAgyBranchParameter();
                                objBranchParameter.ParameterId = 10;
                                objBranchParameter.TravelAgencyBranchId = idTravelAgency;
                                objBranchParameter.UdlFileName = MstrUdlFileName;
                                objBranchParameter.GetParameterValue();
                                if (objBranchParameter.booleanValue)
                                {
                                    rptReport.SetParameterValue("@Original", true);
                                    rptReport.SetParameterValue("@Manual", false);
                                }

                                rptReport.Database.Tables[0].SetDataSource(dsFactura.Tables[0]);
                                //PrintDocument(Viewer.GetReportViewer(), rptReport);
                                //pdfFile = GeneratePDF(idDocument.ToString() + "_" + random.Next(0, 1000000).ToString(), rptReport);
                            }
                            
                        }
                        if (rptReport != null)
                        {
                            PrintDocument(Viewer.GetReportViewer(), rptReport);
                            pdfFile = GeneratePDF(idDocument.ToString() + "_" + random.Next(0, 1000000).ToString(), rptReport);
                        }

                    }

                }
                
                return pdfFile;
            }catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                Viewer.Close();
                Viewer.Dispose();
            }

        }

        

        private DataTable GetInvoiceData(int idDocument)
        {
            try
            {
                DataSet dsData = new DataSet();
                DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                ObjParameters = new Collection();
                odb.SPName = "AD_LoadParameterINVOICE";
                AddParameter("@InvoiceID", DbType.Int32, idDocument.ToString(), ParameterDirection.Input);
                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsData = odb.Dataset;
                }
                return dsData.Tables[0];
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private DataSet GetInvoiceData(string sp,string documentNumber,int idTravelAngency,string prefix)
        {
            try
            {
                DataSet dsData = new DataSet();
                DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                ObjParameters = new Collection();
                odb.SPName = sp;
                AddParameter("@InvoiceIni", DbType.String, documentNumber.ToString(), ParameterDirection.Input);
                AddParameter("@InvoiceFin", DbType.String, documentNumber.ToString(), ParameterDirection.Input);
                AddParameter("@TravelAgyBranchId", DbType.Int32, idTravelAngency.ToString(), ParameterDirection.Input);
                AddParameter("@Prefix", DbType.String, prefix.ToString(), ParameterDirection.Input);
                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsData = odb.Dataset;
                }
                return dsData;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        private DataTable GetFormats(int idTravelAgency)
        {
            try
            {
                DataSet dsFormats = new DataSet();
                DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                ObjParameters = new Collection();
                odb.SPName = "sp_ListInvoiceFormats";
                AddParameter("@travelagencybranchId", DbType.Int32, idTravelAgency.ToString(), ParameterDirection.Input);
                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsFormats = odb.Dataset;
                }
                return dsFormats.Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
