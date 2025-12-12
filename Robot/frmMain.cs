using Albatross_API_Convert;
using AmadeusLATAM.MBO.AutomatedDocuments.AuditLog;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using AmadeusLATAM.MBO.AutomatedDocuments.InternalSource.InternalSourceReader;
using AmadeusLATAM.MBO.AutomatedDocuments.KIU.KIUReader;
using AmadeusLATAM.MBO.AutomatedDocuments.Reader;
using AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities;
using iTextSharp.text.pdf.parser;
using Newtonsoft.Json;
using org.apache.pdfbox.pdmodel;
using org.apache.pdfbox.util;
using SabreUIR_IntegraReader;
using sun.misc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.IO;
//using ExplorerReader_Finances;
using System.IO.Compression;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;



namespace Robot
{
    public partial class frmMain : Form
    {
        public const string strTitulo = "Lector Amadeus / Fil";
        public RoutesFiles oRoutesFiles = new RoutesFiles();
        Utilities oUtilities;
        private string _XmlResult;
        private RecordManagement rm;
        private bool RegionalConfigChecked = false;
        bool isVenezuela;
        private int Invoiceid;
        public frmMain()
        {
            try
            {
                InitializeComponent();

            }
            catch (Exception ex)
            {

            }



        }

        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }

        private void btnConfigure_Click(object sender, EventArgs e)
        {
            try
            {
                //timer1.Enabled = false;
                timer1.Stop();
                frmConfig objFor = new frmConfig();
                objFor.ShowDialog();
                InitializeTimer();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Restore_Click(object sender, EventArgs e)
        {
            //Restaurar por si se minimizó
            // Este evento manejará tanto los eventos usados para Restaurar
            //El evento DoubleClick del NotifyIcon hay que asignarlo con Handles
            //Carga la pantalla para ver los botones y cambiar la configuración del sistema
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        private void changeRegionalSettings(string oldConfig, bool KiuChange)
        {
            if (KiuChange)
            {
                Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sDecimal", ".");
                Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sCurrency", "$");
                Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("iCountry", "57");
                Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sThousand", ",");
                Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonDecimalSep", ".");
                Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonThousandSep", ",");
                if (!string.IsNullOrEmpty(oldConfig))
                    rm.InsertModifyRegionalConfigLog(oldConfig + "/Dec:'.';Curr:'$';Cntry:'57';Mls:',';MonDec:'.';MonMls:',';LstSepa:';'");
            }
            else
            {
                if (!isVenezuela)
                {
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sDecimal", ".");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sCurrency", "$");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("iCountry", "57");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sThousand", ",");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonDecimalSep", ".");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonThousandSep", ",");
                    if (!string.IsNullOrEmpty(oldConfig))
                        rm.InsertModifyRegionalConfigLog(oldConfig + "/Dec:'.';Curr:'$';Cntry:'57';Mls:',';MonDec:'.';MonMls:',';LstSepa:';'");
                }
                else
                {
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sDecimal", ",");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sCurrency", "Bs. F.");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("iCountry", "58");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sThousand", ".");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonDecimalSep", ",");
                    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonThousandSep", ".");
                    if (!string.IsNullOrEmpty(oldConfig))
                        rm.InsertModifyRegionalConfigLog(oldConfig + "/Dec:',';Curr:'Bs. F.';Cntry:'58';Mls:'.';MonDec:',';MonMls:'.';LstSepa:';'");
                }
            }

            Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sList", ";");
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                //Configuracion Menu Contextual
                ContextMenu oMenu = new System.Windows.Forms.ContextMenu();
                oMenu.MenuItems.Add("&Estado Actual", new EventHandler(Restore_Click));
                oMenu.MenuItems[0].DefaultItem = true;
                oMenu.MenuItems.Add("-");
                // Añadimos la opción de salir
                oMenu.MenuItems.Add("&Salir", new EventHandler(btnClose_Click));

                // Asignar los valores para el NotifyIcon
                //this.notifyIcon1.Icon = this.Icon;
                this.notifyIcon1.ContextMenu = oMenu;
                this.notifyIcon1.Text = "Documentador Automatico";
                this.notifyIcon1.Visible = true;

                btnInit_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            try
            {
                timer1.Stop();
                this.Visible = false;
                oUtilities = new Utilities();
                oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);
                isVenezuela = oRoutesFiles.Country.StartsWith("Venezuela") ? true : false;
                //ProcessExplorer();

                ProcessRecords();
                //timer1.Start();
                InitializeTimer();
            }
            catch (Exception ex)
            {
                LogAudit Log = new LogAudit();
                Log.WriteErrorAppLog(string.Format("{0} || Inner Exception: {1}", ex.Message, ex.InnerException));
                ShowBallon("Se ha creado un archivo de Log para la aplicación...");
                //MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        /// <summary>
        /// Method to process Files
        /// </summary>
        private void ProcessRecords()
        
        {
            //Utilities oUtilities = new Utilities();
            string OriginalFile = string.Empty;
            int GDSId = 1;
            string sXML = string.Empty;
            string FileProcess;
            string FileFail = string.Empty; ;
            string FileToCharge = string.Empty;
            string ExplorerFileToCharge = string.Empty;
            bool ProcessOK = false;
            bool IsPNR = false;
            FileCheck oSave = null;

            try
            {
                string sWS = string.Empty;
                string sAIR = string.Empty;
                string sOKFile = string.Empty;
                string sFailFile = string.Empty;
                FileToCharge = string.Empty;
                ExplorerFileToCharge = string.Empty;
                FileProcess = string.Empty;
                FileFail = string.Empty;
                UIR_Reader ReadUIR = new UIR_Reader();
                UIR_ReaderVE ReadUIRVE = new UIR_ReaderVE();
                bool blnValidate;
                Reader oReader = new Reader();
                InternalSourceReader InternalReader = new InternalSourceReader();
                DirectoryInfo dirAIRFile = null;
                FileInfo[] SearchFile = null;


                foreach (string itemPathAir in oRoutesFiles.PathAir)
                {
                    //oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);
                    if (!string.IsNullOrEmpty(itemPathAir))
                    {
                        ShowBallon("La aplicación se encuentra Procesando...");
                        //this.notifyIcon1.BalloonTipTitle = strTitulo;
                        //this.notifyIcon1.ShowBalloonTip(1000);
                        this.Visible = false;
                        dirAIRFile = new DirectoryInfo(itemPathAir);
                        SearchFile = dirAIRFile.GetFiles();
                        DirectoryInfo TempDirectory = new DirectoryInfo(dirAIRFile.FullName + "\\Tmp");

                        if (!TempDirectory.Exists)
                            TempDirectory.Create();
                        //IMPORTANTE!!!!!!
                        //DETECTA SI HAY UN COMPRIMIDO .ZIP Y LO DESCOMPRIME ELIMINA EL COMPRIMIDO Y DEJA SOLO EL ARCHIVO EL CUAL EMPIEZA A PROCESAR
                        foreach (FileInfo oFile in SearchFile)
                        {
                            if (oFile.Extension.ToUpper() == ".ZIP" && oFile.Length > 0)
                            {
                                string zipFilePath = oFile.FullName;
                                string extractionPath = itemPathAir;
                                ZipFile.ExtractToDirectory(zipFilePath, extractionPath);
                                System.IO.File.Delete(zipFilePath);

                            }
                            else if (oFile.Extension.ToUpper() == ".ZIP" && oFile.Length == 0)
                            {
                                string zipFilePath = oFile.FullName;
                                System.IO.File.Delete(zipFilePath);
                                MessageBox.Show("Archivo Dañado. Se procede a su eliminación");

                            }

                        }

                        SearchFile = dirAIRFile.GetFiles();
                        foreach (FileInfo oFile in SearchFile)
                        {


                            if (!RegionalConfigChecked)
                            {
                                if (!CheckRegionalConfiguration())
                                {
                                    if (MessageBox.Show("La Configuración Regional del equipo no es la adecuada para la lectura de AIR's, Desea modificarla para poder utilizar el robot adecuadamante?"
                                        + Environment.NewLine + Environment.NewLine + "Nota: Recuerde que esta modificación puede afectar otras aplicaciones instaladas en la máquina!", "Advertencia!",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                                    {
                                        rm = new RecordManagement();
                                        var oldConfig = "Dec:'" + Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sDecimal").ToString() +
                                                        "';Curr:'" + Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sCurrency").ToString() +
                                                        "';Cntry:'" + Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("iCountry").ToString() +
                                                        "';Mls:'" + Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sThousand").ToString() +
                                                        "';MonDec:'" + Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sMonDecimalSep").ToString() +
                                                        "';MonMls:'" + Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sMonThousandSep").ToString() +
                                                        "';LstSepa:'" + Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sList").ToString() + "'";

                                        this.changeRegionalSettings(oldConfig, false);
                                    }
                                    else
                                    {
                                        MessageBox.Show("La aplicación se cerrará!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        Application.Exit();
                                    }

                                }
                                RegionalConfigChecked = true;
                            }
                            FileToCharge = string.Empty;
                            oUtilities = new Utilities();
                            FileToCharge = dirAIRFile.FullName + "\\Tmp\\" + oFile.ToString();
                            try
                            {
                                System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, oFile.FullName);
                                FileInfo file = new FileInfo(oFile.FullName);
                                long valor = file.Length;
                                if (valor > 0)
                                {

                                    System.IO.File.Copy(oFile.FullName, FileToCharge, true);
                                }
                                System.IO.File.Delete(oFile.FullName);

                            }
                            catch
                            {

                            }
                            OriginalFile = oFile.Name;
                            ShowBallon("Procesando el Archivo:" + OriginalFile);
                            oUtilities.PNR = string.Empty;

                            switch (oFile.Extension.ToUpper())
                            {
                                case ".FIL": //Sabre
                                    GDSId = 2;
                                    oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);
                                    FileProcess = oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;
                                    FileFail = oRoutesFiles.PathFailProcess[1] + "\\" + OriginalFile;
                                    sXML = oReader.BeginReader(TempDirectory, OriginalFile);
                                    FileProcess = FileToCharge;
                                    FileFail = oRoutesFiles.PathFailProcess[1] + "\\" + OriginalFile;

                                    if (!oRoutesFiles.Country.Contains("Venezuela"))
                                    {
                                        ReadUIR = new UIR_Reader();
                                        ReadUIR.oRoutesFiles = oRoutesFiles;
                                        ReadUIR.PathApp = Application.StartupPath;
                                        ReadUIR.DirFil = Path.Combine(dirAIRFile.FullName, "Tmp");
                                        if (!Directory.Exists(oRoutesFiles.PathOkProcess[1]))
                                            Directory.CreateDirectory(oRoutesFiles.PathOkProcess[1]);

                                        ReadUIR.DirCopy = FileProcess;
                                        ReadUIR.oUtilities = oUtilities;
                                        ReadUIR.LoadConfg();
                                        oSave = ReadUIR.LoadSabreUIR();
                                        oUtilities = ReadUIR.oUtilities;
                                        FileProcess = oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;

                                        ProcessOK = true;
                                        IsPNR = true;
                                    }
                                    else //Si es venecuela 
                                    {

                                        ReadUIRVE = new UIR_ReaderVE();
                                        ReadUIRVE.oRoutesFiles = oRoutesFiles;
                                        ReadUIRVE.PathApp = Application.StartupPath;
                                        ReadUIRVE.DirFil = Path.Combine(dirAIRFile.FullName, "Tmp");
                                        if (!Directory.Exists(oRoutesFiles.PathOkProcess[1]))
                                            Directory.CreateDirectory(oRoutesFiles.PathOkProcess[1]);

                                        ReadUIRVE.DirCopy = FileProcess;
                                        ReadUIRVE.oUtilities = oUtilities;
                                        ReadUIRVE.LoadConfg();
                                        ReadUIRVE.LoadSabreUIR();
                                        oUtilities = ReadUIRVE.oUtilities;
                                        FileProcess = oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;
                                        ProcessOK = true;
                                        IsPNR = true;
                                    }

                                    break;

                                case ".PNR": //Sabre 
                                    if (!oRoutesFiles.Country.Contains("Venezuela"))
                                    {
                                        GDSId = 2;
                                        oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);
                                        FileProcess = oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;
                                        FileFail = oRoutesFiles.PathFailProcess[1] + "\\" + OriginalFile;
                                        oUtilities.ERecord = ProcessSabreFiles(FileToCharge);
                                        sXML = _XmlResult;

                                        FileProcess = FileToCharge;//oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;
                                        FileFail = oRoutesFiles.PathFailProcess[1] + "\\" + OriginalFile;


                                        ReadUIR = new UIR_Reader();
                                        ReadUIR.oRoutesFiles = oRoutesFiles;
                                        ReadUIR.PathApp = Application.StartupPath;
                                        ReadUIR.DirFil = Path.Combine(dirAIRFile.FullName, "Tmp");
                                        if (!Directory.Exists(oRoutesFiles.PathOkProcess[1]))
                                            Directory.CreateDirectory(oRoutesFiles.PathOkProcess[1]);

                                        ReadUIR.DirCopy = FileProcess;//oRoutesFiles.PathOkProcess[1];
                                        FileCheck _oFile = oUtilities.ReadInitialVars(_XmlResult);
                                        ReadUIR.oUtilities = oUtilities;
                                        ReadUIR.LoadConfg(_oFile);
                                        ReadUIR.LoadSabreUIR();
                                        oUtilities = ReadUIR.oUtilities;
                                        FileProcess = oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;
                                        ProcessOK = true;


                                    }


                                    break;
                                case ".XML": //KIU [Venezuela]
                                    if (OriginalFile.Contains("KIU_BOX_Issue"))
                                    {
                                        GDSId = 5;
                                        this.changeRegionalSettings("", true);
                                        KIUReader KIU = new KIUReader();
                                        FileProcess = oRoutesFiles.PathOkProcess[2] + "\\" + OriginalFile;
                                        FileFail = oRoutesFiles.PathFailProcess[2] + "\\" + OriginalFile;
                                        KIU.XML = XDocument.Load(FileToCharge);
                                        KIU.oRoutesFiles = oRoutesFiles;
                                        if (KIU.XML.ToString().Contains("KIU_TktDisplay IATA_Transac=\"TKTT\"")) //Solo lee el KIU si es un tickete emitido
                                            sXML = KIU.BeginReader(OriginalFile);

                                        ProcessOK = true;
                                        //this.changeRegionalSettings("",false);
                                        break;
                                    }
                                    else
                                    {
                                        GDSId = 1;
                                        FileProcess = oRoutesFiles.PathOkProcess[0] + "\\" + OriginalFile;
                                        FileFail = oRoutesFiles.PathFailProcess[0] + "\\" + OriginalFile;
                                        oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);

                                        try
                                        {
                                            InternalReader.SubproductExtras = Convert.ToInt16(ConfigurationManager.AppSettings["extras"].ToString());
                                            InternalReader.SubproductFee = Convert.ToInt16(ConfigurationManager.AppSettings["fee"].ToString());
                                            InternalReader.SubproductFeeEX = Convert.ToInt16(ConfigurationManager.AppSettings["feeEx"].ToString());
                                            InternalReader.SubproductHotelI = Convert.ToInt16(ConfigurationManager.AppSettings["hotint"].ToString());
                                            InternalReader.SubproductHotelN = Convert.ToInt16(ConfigurationManager.AppSettings["hotnal"].ToString());
                                            InternalReader.SubproductMarkup = Convert.ToInt16(ConfigurationManager.AppSettings["markup"].ToString());
                                            InternalReader.SubproductDiscount = Convert.ToInt16(ConfigurationManager.AppSettings["descuentos"].ToString());
                                            oUtilities.SubproductExtras = Convert.ToInt16(ConfigurationManager.AppSettings["extras"].ToString());
                                            oUtilities.SubproductFee = Convert.ToInt16(ConfigurationManager.AppSettings["fee"].ToString());
                                            oUtilities.SubproductHotelI = Convert.ToInt16(ConfigurationManager.AppSettings["hotint"].ToString());
                                            oUtilities.SubproductHotelN = Convert.ToInt16(ConfigurationManager.AppSettings["hotnal"].ToString());
                                            oUtilities.SubproductMarkup = Convert.ToInt16(ConfigurationManager.AppSettings["markup"].ToString());
                                            oUtilities.SubproductDiscount = Convert.ToInt16(ConfigurationManager.AppSettings["descuentos"].ToString());
                                            oUtilities.SubproductFeeEx = Convert.ToInt16(ConfigurationManager.AppSettings["feeEx"].ToString());
                                        }
                                        catch
                                        {
                                            //InitializeTimer();
                                            if (!string.IsNullOrEmpty(FileFail) && !string.IsNullOrEmpty(FileToCharge))
                                            {
                                                if (!oUtilities.IsIMR)
                                                    oUtilities.SaveValidationLog(OriginalFile, string.IsNullOrEmpty(oUtilities.PNR) ? "N/A" : oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, "No se encuntra parametrizacion de Subproductos (FEE, Markup, Hoteles y/o Extras)", oUtilities.FileID, oUtilities.GDSSign);

                                                FileProcess = FileFail; //+ "\\" + OriginalFile;
                                                try
                                                {
                                                    if (System.IO.File.Exists(FileToCharge))
                                                    {
                                                        try
                                                        {
                                                            FileInfo file = new FileInfo(FileToCharge);
                                                            long valor = file.Length;
                                                            if (valor > 0)
                                                            {
                                                                System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                                                System.IO.File.Copy(FileToCharge, FileProcess, true);
                                                            }
                                                            System.IO.File.Delete(FileToCharge);
                                                        }
                                                        catch { }
                                                    }
                                                }
                                                catch
                                                {

                                                }
                                            }
                                            break;
                                        }
                                        sXML = InternalReader.BeginReader(TempDirectory, OriginalFile);
                                        oUtilities.ERecord = InternalReader.eRecord;
                                        ProcessOK = true;
                                        break;
                                    }

                                case ".PDF": //LATAM
                                    LoadPDF2(FileToCharge);
                                    break;
                                case ".xml"://XML-UBL
                                    LoadXML_UBL(FileToCharge);
                                    break;


                                default: //Amadeus [Lot of Extension Types]
                                    GDSId = 1;
                                    FileProcess = oRoutesFiles.PathOkProcess[0] + "\\" + OriginalFile;
                                    FileFail = oRoutesFiles.PathFailProcess[0] + "\\" + OriginalFile;
                                    oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);
                                    sXML = oReader.BeginReader(TempDirectory, OriginalFile);
                                    oUtilities.ERecord = oReader.eRecord;
                                    ProcessOK = true;
                                    break;
                            }

                            oUtilities.GDSId = GDSId;

                            if (sXML.Length > 600 || IsPNR)
                            {
                                if (oUtilities.GDSId == 6)
                                {
                                    if (!ProcessOK)
                                        FileProcess = FileFail;
                                }

                                if (oUtilities.GDSId == 2)
                                {
                                    if (ReadUIR.OKProcess)
                                    {
                                        string mensaje = null;

                                        if (oUtilities.FileSaveSabre(oSave, out mensaje))
                                        {
                                            if (!oUtilities.IsIMR)
                                                oUtilities.SaveValidationLog(OriginalFile, oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, oUtilities.Obsrv, oUtilities.FileID, oUtilities.GDSSign);
                                        }
                                        else
                                        {
                                            if (!oUtilities.IsIMR)
                                                oUtilities.SaveValidationLog(OriginalFile, oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, oUtilities.Obsrv, oUtilities.FileID, oUtilities.GDSSign);

                                            FileProcess = FileFail;
                                        }

                                        if (!string.IsNullOrEmpty(mensaje))
                                        {
                                            ShowBallon(mensaje);
                                        }
                                    }

                                    else
                                    {
                                        if (!oUtilities.IsIMR)
                                            oUtilities.SaveValidationLog(OriginalFile, oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, string.Empty, oUtilities.FileID, oUtilities.GDSSign);

                                        FileProcess = FileFail;
                                    }
                                }

                                if (oUtilities.GDSId == 1)
                                {
                                    if (oUtilities.FileSave(sXML))
                                    {
                                        if (!oUtilities.IsIMR)
                                            oUtilities.SaveValidationLog(OriginalFile, oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, oUtilities.Obsrv, oUtilities.FileID, oUtilities.GDSSign);
                                    }
                                    else
                                    {
                                        if (!oUtilities.IsIMR)
                                            oUtilities.SaveValidationLog(OriginalFile, oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, oUtilities.Obsrv, oUtilities.FileID, oUtilities.GDSSign);
                                        FileProcess = FileFail;
                                    }
                                }

                                try
                                {
                                    if (System.IO.File.Exists(FileToCharge))
                                    {
                                        try
                                        {
                                            FileInfo file = new FileInfo(FileToCharge);
                                            long valor = file.Length;
                                            if (valor > 0)
                                            {
                                                System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                                System.IO.File.Copy(FileToCharge, FileProcess, true);
                                            }
                                            System.IO.File.Delete(FileToCharge);
                                        }
                                        catch { }
                                    }
                                }
                                catch
                                {

                                }

                            }
                        }
                        ShowBallon("Preparado para procesar nuevamente.");
                        //this.notifyIcon1.BalloonTipTitle = strTitulo;
                        //this.notifyIcon1.ShowBalloonTip(5000);
                        //InitializeTimer();
                    }
                    else
                    {
                        //if (oRoutesFiles.PathAir.Count < 1)
                        MessageBox.Show("Antes de Iniciar el proceso, realize la configuracion de las rutas de lectura", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                //  InitializeTimer();
                try
                {
                    if (ProcessOK)
                    {
                        if (!oUtilities.IsIMR)
                            oUtilities.SaveValidationLog(OriginalFile, string.IsNullOrEmpty(oUtilities.PNR) ? "N/A" : oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, ex.Message, oUtilities.FileID, oUtilities.GDSSign);
                        FileProcess = FileFail; //+ "\\" + OriginalFile;
                        try
                        {
                            if (System.IO.File.Exists(FileToCharge))
                            {
                                try
                                {
                                    FileInfo file = new FileInfo(FileToCharge);
                                    long valor = file.Length;
                                    if (valor > 0)
                                    {
                                        System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                        System.IO.File.Copy(FileToCharge, FileProcess, true);
                                    }
                                    System.IO.File.Delete(FileToCharge);
                                }
                                catch { }
                            }
                        }
                        catch
                        {

                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(FileFail) && !string.IsNullOrEmpty(FileToCharge))
                        {
                            if (!oUtilities.IsIMR)
                                oUtilities.SaveValidationLog(OriginalFile, string.IsNullOrEmpty(oUtilities.PNR) ? "N/A" : oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, ex.Message, oUtilities.FileID, oUtilities.GDSSign);

                            FileProcess = FileFail; //+ "\\" + OriginalFile;
                            try
                            {
                                if (System.IO.File.Exists(FileToCharge))
                                {
                                    try
                                    {
                                        FileInfo file = new FileInfo(FileToCharge);
                                        long valor = file.Length;
                                        if (valor > 0)
                                        {
                                            System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                            System.IO.File.Copy(FileToCharge, FileProcess, true);
                                        }
                                        System.IO.File.Delete(FileToCharge);
                                    }
                                    catch { }
                                }
                            }
                            catch
                            {

                            }
                        }
                        else
                        {
                            MessageBox.Show(ex.Message);
                            //throw ;
                        }
                    }
                }
                catch
                {

                    FileProcess = FileFail; //+ "\\" + OriginalFile;
                    try
                    {
                        if (System.IO.File.Exists(FileToCharge))
                        {
                            try
                            {
                                FileInfo file = new FileInfo(FileToCharge);
                                long valor = file.Length;
                                if (valor > 0)
                                {
                                    System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                    System.IO.File.Copy(FileToCharge, FileProcess, true);
                                }
                                System.IO.File.Delete(FileToCharge);
                            }
                            catch { }
                        }
                    }
                    catch
                    {

                    }
                }
                //InitializeTimer();
            }
        }

        private bool CheckRegionalConfiguration()
        {
            var succes = true;

            if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sList").ToString() != ";")
                succes = false;

            if (!isVenezuela)
            {
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sDecimal").ToString() != ".")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sCurrency").ToString() != "$")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("iCountry").ToString() != "57")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sThousand").ToString() != ",")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sMonDecimalSep").ToString() != ".")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sMonThousandSep").ToString() != ",")
                    succes = false;
            }
            else
            {
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sDecimal").ToString() != ",")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sCurrency").ToString() != "Bs. F.")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("iCountry").ToString() != "58")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sThousand").ToString() != ".")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sMonDecimalSep").ToString() != ",")
                    succes = false;
                if (Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).GetValue("sMonThousandSep").ToString() != ".")
                    succes = false;
            }

            return succes;
        }

        private void InitializeTimer()
        {
            timer1.Interval = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["Timer"].ToString());
            //timer1.Enabled = true;
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            //timer1.Enabled = false;
            ProcessRecords();
            //timer1.Enabled = true;
            Loadnetactica();
            timer1.Start();
        }

        private Record ProcessSabreFiles(string FileName)
        {
            try
            {
                DataSet cBookingDS;
                Sabre_Reader lFileBookingReader = null;
                lFileBookingReader = new Sabre_Reader((Sabre_Reader.enuFileBookingType)Enum.Parse(typeof(Sabre_Reader.enuFileBookingType), "SABREIUR17")); //TODO: Dejar Configurable
                lFileBookingReader.FileName = FileName;
                lFileBookingReader.ReadFile();
                _XmlResult = lFileBookingReader.XmlResult;
                cBookingDS = lFileBookingReader.BookingData.DataSetFromTextReader;

                return lFileBookingReader.eRecord;
            }
            catch (Exception ex)
            {
                if (ex.InnerException == null)
                    throw ex;
                else
                    throw ex.InnerException;
            }
        }

        private void ShowBallon(string Message)
        {
            if (oRoutesFiles.ShowNotifications)
            {
                notifyIcon1.BalloonTipText = Message;
                this.notifyIcon1.BalloonTipTitle = strTitulo;
                this.notifyIcon1.ShowBalloonTip(1000);
            }
        }

        public void LoadXML_UBL(string nombreArchivo)
        {

            //Robot.File _file = new Robot.File();

            //Robot.FileDetail fileDetail;

            //Robot.Ticket tickets = new Robot.Ticket();

            //Robot.Itinerary itinerary;
            //Robot.Taxes tax;
            //List<Robot.Payment> payments = new List<Robot.Payment>();
            //Robot.Payment payment = new Robot.Payment();

            //List<Robot.Itinerary> itineraries = new List<Robot.Itinerary>(); ;
            //List<Robot.Taxes> taxes = new List<Robot.Taxes>();
            //List<Robot.FileDetail> fileDetails = new List<Robot.FileDetail>();

            //Robot.connect connect = new Robot.connect();
            //double trm = connect.GetSDailyTRM(System.Convert.ToInt32(oRoutesFiles.BranchId), "COP");
            //int SupplierID = 0;
            //string SerieNumber = String.Empty;
            //string TicketNumber = String.Empty;
            //bool isAncilliary = false;
            //string typeAncilliary = "N";
            //int lineaTotal = 0;
            //int LineaTax = 0;
            //int linea = 1;


            string responseString = "<?xml version=\"1.0\" encoding=\"utf-8\"?><AttachedDocument xmlns=\"urn:oasis:names:specification:ubl:schema:xsd:AttachedDocument-2\" xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\" xmlns:cac=\"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2\" xmlns:cbc=\"urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2\" xmlns:ccts=\"urn:un:unece:uncefact:data:specification:CoreComponentTypeSchemaModule:2\" xmlns:ext=\"urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2\" xmlns:xades=\"http://uri.etsi.org/01903/v1.3.2#\" xmlns:xades141=\"http://uri.etsi.org/01903/v1.4.1#\"><ext:UBLExtensions><ext:UBLExtension><ext:ExtensionContent><ds:Signature xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\" Id=\"Signature-c514b271-3390-46f5-b3aa-310e4476d5f0\"><ds:SignedInfo><ds:CanonicalizationMethod Algorithm=\"http://www.w3.org/TR/2001/REC-xml-c14n-20010315\" /><ds:SignatureMethod Algorithm=\"http://www.w3.org/2001/04/xmldsig-more#rsa-sha256\" /><ds:Reference Id=\"Reference-51d3e6af-eca3-4452-ad31-9939fd37557c\" URI=\"\"><ds:Transforms><ds:Transform Algorithm=\"http://www.w3.org/2000/09/xmldsig#enveloped-signature\" /></ds:Transforms><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>zv4UYhtqaFXYl7PookADFA/diP4yRRMzqjSKNNcPRj8=</ds:DigestValue></ds:Reference><ds:Reference Id=\"ReferenceKeyInfo\" URI=\"#KeyInfoId-Signature-c514b271-3390-46f5-b3aa-310e4476d5f0\"><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>h/15/J7zngaXVr10TRU1vAAvTMLsjvGnqQPwpZpsqn0=</ds:DigestValue></ds:Reference><ds:Reference Type=\"http://uri.etsi.org/01903#SignedProperties\" URI=\"#SignedProperties-Signature-c514b271-3390-46f5-b3aa-310e4476d5f0\"><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>enJPt8Hb9+8dHOXdtwBQlK931YrLoo3QI3ja67e0AaQ=</ds:DigestValue></ds:Reference></ds:SignedInfo><ds:SignatureValue Id=\"SignatureValue-c514b271-3390-46f5-b3aa-310e4476d5f0\">oRcnC3YlI7C9bZG/tylE1BKWyDjrh3hfyjyAeBjL+me/HF9bQa4ijbzp27mu0NryFxa9n1EJlZIkCsXCDNmjpQxlaK5Jsu18b+bQAd4jJogPjwmICadFZbrMsVx/2IJQS2M/mupWbnKFlv4zfB+KsJE4OZkY1230r+6FkfKd9L5HH1VU+UpcG3Jgl5gPRUNj36Q4FkyZtnI0mDDLqm8l4lyZZ5ROkCRbwB/fRfZ6MxzpT9gQxEj72aaMnj+zG2x/rCZz3wSERTAxT+yYmQS/YravOSZYwA5/VG/ymo1zc4rJVqvisP2zwWuE/rozmAKwuAksz44rl2ckRdrZ+bg8JA==</ds:SignatureValue><ds:KeyInfo Id=\"KeyInfoId-Signature-c514b271-3390-46f5-b3aa-310e4476d5f0\"><ds:X509Data><ds:X509Certificate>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</ds:X509Certificate></ds:X509Data><ds:KeyValue><ds:RSAKeyValue><ds:Modulus>qeJggPQbag3gY0cd3zs2hWPq8M+MlxtYHeudh09WopqQ7pK53elFc7SKha545MYqiD9cPZuVDVIMICMvygFz4rh1jw+KVwtg/fgHTRCdMmSk1waMiuDPCnEQVXrWK35mm5vH+xjjCyv0Q7ayZ5qKjCAjnwbK59m8ITIuTr3T/s7Crn70ADwE+67Th8eEz6UBACwwLrv6ZrzIGdLm9sd12Y9luVoQPCB9G4oDawEJ2EuA1yF8O7av6wHe4ApuUWSg3Xut6/b48pK2GramSgJ7NQJbv2r/CfOpq0bG3d+zn/rEbtR7LWYxx8s2qb0u+Y5OdikRcCA2QRgui4qminskkQ==</ds:Modulus><ds:Exponent>AQAB</ds:Exponent></ds:RSAKeyValue></ds:KeyValue></ds:KeyInfo><ds:Object Id=\"XadesObjectId-bd93d949-8418-4f54-8296-60e4bb7cdef9\"><xades:QualifyingProperties xmlns:xades=\"http://uri.etsi.org/01903/v1.3.2#\" Id=\"QualifyingProperties-259caeca-7170-4932-93a2-bff3cc7c217c\" Target=\"#Signature-c514b271-3390-46f5-b3aa-310e4476d5f0\"><xades:SignedProperties Id=\"SignedProperties-Signature-c514b271-3390-46f5-b3aa-310e4476d5f0\"><xades:SignedSignatureProperties><xades:SigningTime>2025-03-05T10:08:05+00:00</xades:SigningTime><xades:SigningCertificate><xades:Cert><xades:CertDigest><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>JkaUqGgO+SLMdA05iuOTDQ6tVjrxzWpDKV8gLdNlmN8=</ds:DigestValue></xades:CertDigest><xades:IssuerSerial><ds:X509IssuerName>C=CO, L=Bogota D.C., O=Andes SCD, OU=Division de certificacion entidad final, CN=CA ANDES SCD S.A. Clase II v3, E=info@andesscd.com.co</ds:X509IssuerName><ds:X509SerialNumber>7804663247001353032</ds:X509SerialNumber></xades:IssuerSerial></xades:Cert></xades:SigningCertificate><xades:SignaturePolicyIdentifier><xades:SignaturePolicyId><xades:SigPolicyId><xades:Identifier>https://facturaelectronica.dian.gov.co/politicadefirma/v2/politicadefirmav2.pdf</xades:Identifier><xades:Description /></xades:SigPolicyId><xades:SigPolicyHash><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>dMoMvtcG5aIzgYo0tIsSQeVJBDnUnfSOfBpxXrmor0Y=</ds:DigestValue></xades:SigPolicyHash></xades:SignaturePolicyId></xades:SignaturePolicyIdentifier><xades:SignerRole><xades:ClaimedRoles><xades:ClaimedRole>issuer</xades:ClaimedRole></xades:ClaimedRoles></xades:SignerRole></xades:SignedSignatureProperties><xades:SignedDataObjectProperties><xades:DataObjectFormat ObjectReference=\"#Reference-51d3e6af-eca3-4452-ad31-9939fd37557c\"><xades:MimeType>text/xml</xades:MimeType><xades:Encoding>UTF-8</xades:Encoding></xades:DataObjectFormat></xades:SignedDataObjectProperties></xades:SignedProperties></xades:QualifyingProperties></ds:Object></ds:Signature></ext:ExtensionContent></ext:UBLExtension></ext:UBLExtensions><cbc:UBLVersionID>UBL 2.1</cbc:UBLVersionID><cbc:CustomizationID>Documentos adjuntos</cbc:CustomizationID><cbc:ProfileID>Factura Electrónica de Venta</cbc:ProfileID><cbc:ProfileExecutionID>1</cbc:ProfileExecutionID><cbc:ID>638767840856413438</cbc:ID><cbc:IssueDate>2025-03-05</cbc:IssueDate><cbc:IssueTime>10:08:05-05:00</cbc:IssueTime><cbc:DocumentType>Contenedor de Factura Electrónica</cbc:DocumentType><cbc:ParentDocumentID>F355773</cbc:ParentDocumentID><cac:SenderParty><cac:PartyTaxScheme><cbc:RegistrationName>TRAVEL CLUB SAS</cbc:RegistrationName><cbc:CompanyID schemeAgencyID=\"195\" schemeID=\"4\" schemeName=\"31\">800078692</cbc:CompanyID><cbc:TaxLevelCode listName=\"48\">R-99-PN;R-99-PN</cbc:TaxLevelCode><cac:TaxScheme><cbc:ID>01</cbc:ID><cbc:Name>IVA</cbc:Name></cac:TaxScheme></cac:PartyTaxScheme></cac:SenderParty><cac:ReceiverParty><cac:PartyTaxScheme><cbc:RegistrationName>AM TURISMO S.A.S.</cbc:RegistrationName><cbc:CompanyID schemeAgencyID=\"195\" schemeID=\"8\" schemeName=\"31\">901825325</cbc:CompanyID><cbc:TaxLevelCode listName=\"48\">R-99-PN;R-99-PN</cbc:TaxLevelCode><cac:TaxScheme><cbc:ID>01</cbc:ID><cbc:Name>IVA</cbc:Name></cac:TaxScheme></cac:PartyTaxScheme></cac:ReceiverParty><cac:Attachment><cac:ExternalReference><cbc:MimeCode>text/xml</cbc:MimeCode><cbc:EncodingCode>UTF-8</cbc:EncodingCode><cbc:Description><![CDATA[<?xml version=\"1.0\" encoding=\"utf-8\"?><Invoice xmlns=\"urn:oasis:names:specification:ubl:schema:xsd:Invoice-2\" xmlns:cac=\"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2\" xmlns:cbc=\"urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2\" xmlns:ext=\"urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2\" xmlns:sts=\"dian:gov:co:facturaelectronica:Structures-2-1\" xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\" xmlns:xades=\"http://uri.etsi.org/01903/v1.3.2#\" xmlns:xades141=\"http://uri.etsi.org/01903/v1.4.1#\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">\r\n  <ext:UBLExtensions>\r\n    <ext:UBLExtension>\r\n      <ext:ExtensionContent>\r\n        <sts:DianExtensions>\r\n          <sts:InvoiceControl>\r\n            <sts:InvoiceAuthorization>18764075715455</sts:InvoiceAuthorization>\r\n            <sts:AuthorizationPeriod>\r\n              <cbc:StartDate>2024-07-24</cbc:StartDate>\r\n              <cbc:EndDate>2025-07-24</cbc:EndDate>\r\n            </sts:AuthorizationPeriod>\r\n            <sts:AuthorizedInvoices>\r\n              <sts:Prefix>F3</sts:Prefix>\r\n              <sts:From>42980</sts:From>\r\n              <sts:To>200000</sts:To>\r\n            </sts:AuthorizedInvoices>\r\n          </sts:InvoiceControl>\r\n          <sts:InvoiceSource>\r\n            <cbc:IdentificationCode listAgencyID=\"6\" listAgencyName=\"United Nations Economic Commission for Europe\" listSchemeURI=\"urn:oasis:names:specification:ubl:codelist:gc:CountryIdentificationCode-2.1\">CO</cbc:IdentificationCode>\r\n          </sts:InvoiceSource>\r\n          <sts:SoftwareProvider>\r\n            <sts:ProviderID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\" schemeName=\"31\" schemeID=\"2\">900738794</sts:ProviderID>\r\n            <sts:SoftwareID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\">052dae49-4e37-42b3-812d-d721577fd58e</sts:SoftwareID>\r\n          </sts:SoftwareProvider>\r\n          <sts:SoftwareSecurityCode schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\">e099a86e23c26b0638ec9e6907485e627804abb29e49262e7e1a396217e5b1e8de4d475efa62514de43acbc1c6a1a941</sts:SoftwareSecurityCode>\r\n          <sts:AuthorizationProvider>\r\n            <sts:AuthorizationProviderID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\" schemeID=\"4\" schemeName=\"31\">800197268</sts:AuthorizationProviderID>\r\n          </sts:AuthorizationProvider>\r\n          <sts:QRCode>https://catalogo-vpfe.dian.gov.co/document/searchqr?documentkey=227d50a4c49768eb16700f8b56b66da7c15305f6617bf01d91e97b3128ee8754c201ced1bcb2f9153ede85f916678939</sts:QRCode>\r\n        </sts:DianExtensions>\r\n      </ext:ExtensionContent>\r\n    </ext:UBLExtension>\r\n    <ext:UBLExtension>\r\n      <ext:ExtensionContent>\r\n        <cbc:Adicionales>\r\n          <cbc:CorreoAlterno>facturacion.amturismo@gmail.com</cbc:CorreoAlterno>\r\n        </cbc:Adicionales>\r\n      </ext:ExtensionContent>\r\n    </ext:UBLExtension>\r\n    <ext:UBLExtension>\r\n      <ext:ExtensionContent><ds:Signature xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\" Id=\"Signature-2bd03235-760a-465f-b417-d7d34fb67b22\"><ds:SignedInfo><ds:CanonicalizationMethod Algorithm=\"http://www.w3.org/TR/2001/REC-xml-c14n-20010315\" /><ds:SignatureMethod Algorithm=\"http://www.w3.org/2001/04/xmldsig-more#rsa-sha256\" /><ds:Reference Id=\"Reference-a272c8a6-414b-43a6-a1e5-d90c961bc2ce\" URI=\"\"><ds:Transforms><ds:Transform Algorithm=\"http://www.w3.org/2000/09/xmldsig#enveloped-signature\" /></ds:Transforms><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>jkJB2lOOl3e6JHGB781Z1Lh8RTKKFldYfZ0ZhR2N97o=</ds:DigestValue></ds:Reference><ds:Reference Id=\"ReferenceKeyInfo\" URI=\"#KeyInfoId-Signature-2bd03235-760a-465f-b417-d7d34fb67b22\"><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>P795jOFPV968wBTFeQBj+p+J6RZcPoY3u6J8hcEpfbo=</ds:DigestValue></ds:Reference><ds:Reference Type=\"http://uri.etsi.org/01903#SignedProperties\" URI=\"#SignedProperties-Signature-2bd03235-760a-465f-b417-d7d34fb67b22\"><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>XBtaU1YmdOfo6T6sbIWGMrSKHpQYIeyUXV58XVf/DyU=</ds:DigestValue></ds:Reference></ds:SignedInfo><ds:SignatureValue Id=\"SignatureValue-2bd03235-760a-465f-b417-d7d34fb67b22\">AR/KnhphZs1mDKXNfmA4Z7Vd7PjEyI2cnQ1UbASYwMTu9j/riL953WNzCW6bWL5ikuY3eSdOcQ0RNMUyZ1TThXb7YOMDdftf9fMgh9gm64QQ4hW1atOsMyTYKIcy4T2tP2Wg74IERjsf4grg6O2nPeYWrC/IXQHTcNfdMMrTkFrhEyJedA7v/IsU1mT6nzfaPsSo4K+GrLvDhnJcobHy30Bns0jE6hffG189/fwfRknT8q+RHHumBWzpqWWk+LiW2pJOUg++exc0whKGw9t/Sj9Ya6nDMAJduczaVpnik0JXORsba9C4xGQFrcSLP/No+G/Ades7TL2T3CeuuNYdVA==</ds:SignatureValue><ds:KeyInfo Id=\"KeyInfoId-Signature-2bd03235-760a-465f-b417-d7d34fb67b22\"><ds:X509Data><ds:X509Certificate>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</ds:X509Certificate></ds:X509Data><ds:KeyValue><ds:RSAKeyValue><ds:Modulus>qeJggPQbag3gY0cd3zs2hWPq8M+MlxtYHeudh09WopqQ7pK53elFc7SKha545MYqiD9cPZuVDVIMICMvygFz4rh1jw+KVwtg/fgHTRCdMmSk1waMiuDPCnEQVXrWK35mm5vH+xjjCyv0Q7ayZ5qKjCAjnwbK59m8ITIuTr3T/s7Crn70ADwE+67Th8eEz6UBACwwLrv6ZrzIGdLm9sd12Y9luVoQPCB9G4oDawEJ2EuA1yF8O7av6wHe4ApuUWSg3Xut6/b48pK2GramSgJ7NQJbv2r/CfOpq0bG3d+zn/rEbtR7LWYxx8s2qb0u+Y5OdikRcCA2QRgui4qminskkQ==</ds:Modulus><ds:Exponent>AQAB</ds:Exponent></ds:RSAKeyValue></ds:KeyValue></ds:KeyInfo><ds:Object Id=\"XadesObjectId-f2f97141-4a38-4942-a113-1dd254d135a3\"><xades:QualifyingProperties xmlns:xades=\"http://uri.etsi.org/01903/v1.3.2#\" Id=\"QualifyingProperties-0db5b221-3413-4721-b201-3537760d7273\" Target=\"#Signature-2bd03235-760a-465f-b417-d7d34fb67b22\"><xades:SignedProperties Id=\"SignedProperties-Signature-2bd03235-760a-465f-b417-d7d34fb67b22\"><xades:SignedSignatureProperties><xades:SigningTime>2025-03-05T00:37:54+00:00</xades:SigningTime><xades:SigningCertificate><xades:Cert><xades:CertDigest><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>JkaUqGgO+SLMdA05iuOTDQ6tVjrxzWpDKV8gLdNlmN8=</ds:DigestValue></xades:CertDigest><xades:IssuerSerial><ds:X509IssuerName>C=CO, L=Bogota D.C., O=Andes SCD, OU=Division de certificacion entidad final, CN=CA ANDES SCD S.A. Clase II v3, E=info@andesscd.com.co</ds:X509IssuerName><ds:X509SerialNumber>7804663247001353032</ds:X509SerialNumber></xades:IssuerSerial></xades:Cert></xades:SigningCertificate><xades:SignaturePolicyIdentifier><xades:SignaturePolicyId><xades:SigPolicyId><xades:Identifier>https://facturaelectronica.dian.gov.co/politicadefirma/v2/politicadefirmav2.pdf</xades:Identifier><xades:Description /></xades:SigPolicyId><xades:SigPolicyHash><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>dMoMvtcG5aIzgYo0tIsSQeVJBDnUnfSOfBpxXrmor0Y=</ds:DigestValue></xades:SigPolicyHash></xades:SignaturePolicyId></xades:SignaturePolicyIdentifier><xades:SignerRole><xades:ClaimedRoles><xades:ClaimedRole>issuer</xades:ClaimedRole></xades:ClaimedRoles></xades:SignerRole></xades:SignedSignatureProperties><xades:SignedDataObjectProperties><xades:DataObjectFormat ObjectReference=\"#Reference-a272c8a6-414b-43a6-a1e5-d90c961bc2ce\"><xades:MimeType>text/xml</xades:MimeType><xades:Encoding>UTF-8</xades:Encoding></xades:DataObjectFormat></xades:SignedDataObjectProperties></xades:SignedProperties></xades:QualifyingProperties></ds:Object></ds:Signature></ext:ExtensionContent>\r\n    </ext:UBLExtension>\r\n  </ext:UBLExtensions>\r\n  <cbc:UBLVersionID>UBL 2.1</cbc:UBLVersionID>\r\n  <cbc:CustomizationID>11</cbc:CustomizationID>\r\n  <cbc:ProfileID>DIAN 2.1: Factura Electrónica de Venta</cbc:ProfileID>\r\n  <cbc:ProfileExecutionID>1</cbc:ProfileExecutionID>\r\n  <cbc:ID>F355773</cbc:ID>\r\n  <cbc:UUID schemeID=\"1\" schemeName=\"CUFE-SHA384\">227d50a4c49768eb16700f8b56b66da7c15305f6617bf01d91e97b3128ee8754c201ced1bcb2f9153ede85f916678939</cbc:UUID>\r\n  <cbc:IssueDate>2025-03-05</cbc:IssueDate>\r\n  <cbc:IssueTime>00:33:43-05:00</cbc:IssueTime>\r\n  <cbc:DueDate>2025-03-07</cbc:DueDate>\r\n  <cbc:InvoiceTypeCode>01</cbc:InvoiceTypeCode>\r\n  <cbc:Note>S119////</cbc:Note>\r\n  <cbc:DocumentCurrencyCode>COP</cbc:DocumentCurrencyCode>\r\n  <cbc:LineCountNumeric>2</cbc:LineCountNumeric>\r\n  <cac:OrderReference>\r\n    <cbc:ID>0</cbc:ID>\r\n  </cac:OrderReference>\r\n  <cac:AccountingSupplierParty>\r\n    <cbc:AdditionalAccountID schemeAgencyID=\"195\">1</cbc:AdditionalAccountID>\r\n    <cac:Party>\r\n      <cbc:IndustryClassificationCode>7911</cbc:IndustryClassificationCode>\r\n      <cac:PartyName>\r\n        <cbc:Name>TRAVEL CLUB SAS</cbc:Name>\r\n      </cac:PartyName>\r\n      <cac:PhysicalLocation>\r\n        <cac:Address>\r\n          <cbc:ID>11001</cbc:ID>\r\n          <cbc:CityName>BOGOTA</cbc:CityName>\r\n          <cbc:PostalZone>110221</cbc:PostalZone>\r\n          <cbc:CountrySubentity>Bogotá, D.C.</cbc:CountrySubentity>\r\n          <cbc:CountrySubentityCode>11</cbc:CountrySubentityCode>\r\n          <cac:AddressLine>\r\n            <cbc:Line>CR 16  93  08</cbc:Line>\r\n          </cac:AddressLine>\r\n          <cac:Country>\r\n            <cbc:IdentificationCode>CO</cbc:IdentificationCode>\r\n            <cbc:Name languageID=\"es\">Colombia</cbc:Name>\r\n          </cac:Country>\r\n        </cac:Address>\r\n      </cac:PhysicalLocation>\r\n      <cac:PartyTaxScheme>\r\n        <cbc:RegistrationName>TRAVEL CLUB SAS</cbc:RegistrationName>\r\n        <cbc:CompanyID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\" schemeID=\"4\" schemeName=\"31\">800078692</cbc:CompanyID>\r\n        <cbc:TaxLevelCode listName=\"48\">R-99-PN;R-99-PN</cbc:TaxLevelCode>\r\n        <cac:RegistrationAddress>\r\n          <cbc:ID>11001</cbc:ID>\r\n          <cbc:CityName>BOGOTA</cbc:CityName>\r\n          <cbc:PostalZone>110221</cbc:PostalZone>\r\n          <cbc:CountrySubentity>Bogotá, D.C.</cbc:CountrySubentity>\r\n          <cbc:CountrySubentityCode>11</cbc:CountrySubentityCode>\r\n          <cac:AddressLine>\r\n            <cbc:Line>CR 16  93  08</cbc:Line>\r\n          </cac:AddressLine>\r\n          <cac:Country>\r\n            <cbc:IdentificationCode>CO</cbc:IdentificationCode>\r\n            <cbc:Name languageID=\"es\">Colombia</cbc:Name>\r\n          </cac:Country>\r\n        </cac:RegistrationAddress>\r\n        <cac:TaxScheme>\r\n          <cbc:ID>01</cbc:ID>\r\n          <cbc:Name>IVA</cbc:Name>\r\n        </cac:TaxScheme>\r\n      </cac:PartyTaxScheme>\r\n      <cac:PartyLegalEntity>\r\n        <cbc:RegistrationName>TRAVEL CLUB SAS</cbc:RegistrationName>\r\n        <cbc:CompanyID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\" schemeName=\"31\" schemeID=\"4\">800078692</cbc:CompanyID>\r\n        <cac:CorporateRegistrationScheme>\r\n          <cbc:ID>F3</cbc:ID>\r\n        </cac:CorporateRegistrationScheme>\r\n      </cac:PartyLegalEntity>\r\n      <cac:Contact>\r\n        <cbc:Telephone>6017956000</cbc:Telephone>\r\n        <cbc:ElectronicMail>notificaciones.radicacion@bcdtravel.com.co</cbc:ElectronicMail>\r\n      </cac:Contact>\r\n    </cac:Party>\r\n  </cac:AccountingSupplierParty>\r\n  <cac:AccountingCustomerParty>\r\n    <cbc:AdditionalAccountID schemeAgencyID=\"195\">1</cbc:AdditionalAccountID>\r\n    <cac:Party>\r\n      <cac:PartyIdentification>\r\n        <cbc:ID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\" schemeName=\"31\" schemeID=\"8\">901825325</cbc:ID>\r\n      </cac:PartyIdentification>\r\n      <cac:PartyName>\r\n        <cbc:Name>AM TURISMO S.A.S.</cbc:Name>\r\n      </cac:PartyName>\r\n      <cac:PhysicalLocation>\r\n        <cac:Address>\r\n          <cbc:ID>76001</cbc:ID>\r\n          <cbc:CityName>Cali</cbc:CityName>\r\n          <cbc:PostalZone>110221</cbc:PostalZone>\r\n          <cbc:CountrySubentity>Valle del Cauca</cbc:CountrySubentity>\r\n          <cbc:CountrySubentityCode>76</cbc:CountrySubentityCode>\r\n          <cac:AddressLine>\r\n            <cbc:Line>AV 5 B NORTE 22 33 P 2</cbc:Line>\r\n          </cac:AddressLine>\r\n          <cac:Country>\r\n            <cbc:IdentificationCode>CO</cbc:IdentificationCode>\r\n            <cbc:Name languageID=\"es\">Colombia</cbc:Name>\r\n          </cac:Country>\r\n        </cac:Address>\r\n      </cac:PhysicalLocation>\r\n      <cac:PartyTaxScheme>\r\n        <cbc:RegistrationName>AM TURISMO S.A.S.</cbc:RegistrationName>\r\n        <cbc:CompanyID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\" schemeName=\"31\" schemeID=\"8\">901825325</cbc:CompanyID>\r\n        <cbc:TaxLevelCode listName=\"48\">R-99-PN;R-99-PN</cbc:TaxLevelCode>\r\n        <cac:RegistrationAddress>\r\n          <cbc:ID>76001</cbc:ID>\r\n          <cbc:CityName>Cali</cbc:CityName>\r\n          <cbc:PostalZone>110221</cbc:PostalZone>\r\n          <cbc:CountrySubentity>Valle del Cauca</cbc:CountrySubentity>\r\n          <cbc:CountrySubentityCode>76</cbc:CountrySubentityCode>\r\n          <cac:AddressLine>\r\n            <cbc:Line>AV 5 B NORTE 22 33 P 2</cbc:Line>\r\n          </cac:AddressLine>\r\n          <cac:Country>\r\n            <cbc:IdentificationCode>CO</cbc:IdentificationCode>\r\n            <cbc:Name languageID=\"es\">Colombia</cbc:Name>\r\n          </cac:Country>\r\n        </cac:RegistrationAddress>\r\n        <cac:TaxScheme>\r\n          <cbc:ID>01</cbc:ID>\r\n          <cbc:Name>IVA</cbc:Name>\r\n        </cac:TaxScheme>\r\n      </cac:PartyTaxScheme>\r\n      <cac:PartyLegalEntity>\r\n        <cbc:RegistrationName>AM TURISMO S.A.S.</cbc:RegistrationName>\r\n        <cbc:CompanyID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\" schemeName=\"31\" schemeID=\"8\">901825325</cbc:CompanyID>\r\n      </cac:PartyLegalEntity>\r\n      <cac:Contact>\r\n        <cbc:Telephone>3164783971</cbc:Telephone>\r\n        <cbc:ElectronicMail>facturacion.amturismo@gmail.com;facturacion.amturismo@gmail.com</cbc:ElectronicMail>\r\n      </cac:Contact>\r\n    </cac:Party>\r\n  </cac:AccountingCustomerParty>\r\n  <cac:PaymentMeans>\r\n    <cbc:ID>2</cbc:ID>\r\n    <cbc:PaymentMeansCode>48</cbc:PaymentMeansCode>\r\n    <cbc:PaymentDueDate>2025-03-07</cbc:PaymentDueDate>\r\n    <cbc:PaymentChannelCode></cbc:PaymentChannelCode>\r\n  </cac:PaymentMeans>\r\n  <cac:PaymentTerms>\r\n    <cbc:ID>1</cbc:ID>\r\n    <cbc:PaymentMeansID>2</cbc:PaymentMeansID>\r\n    <cbc:Note></cbc:Note>\r\n    <cbc:Amount currencyID=\"COP\">0.00</cbc:Amount>\r\n    <cbc:PaymentDueDate>2025-03-07</cbc:PaymentDueDate>\r\n  </cac:PaymentTerms>\r\n  <cac:TaxTotal>\r\n    <cbc:TaxAmount currencyID=\"COP\">573900.00</cbc:TaxAmount>\r\n    <cbc:RoundingAmount currencyID=\"COP\">0.00</cbc:RoundingAmount>\r\n    <cac:TaxSubtotal>\r\n      <cbc:TaxableAmount currencyID=\"COP\">2498800.00</cbc:TaxableAmount>\r\n      <cbc:TaxAmount currencyID=\"COP\">573900.00</cbc:TaxAmount>\r\n      <cac:TaxCategory>\r\n        <cbc:Percent>22.967024171602368</cbc:Percent>\r\n        <cac:TaxScheme>\r\n          <cbc:ID>ZZ</cbc:ID>\r\n          <cbc:Name>Otros impuestos</cbc:Name>\r\n        </cac:TaxScheme>\r\n      </cac:TaxCategory>\r\n    </cac:TaxSubtotal>\r\n  </cac:TaxTotal>\r\n  <cac:TaxTotal>\r\n    <cbc:TaxAmount currencyID=\"COP\">35979.00</cbc:TaxAmount>\r\n    <cbc:RoundingAmount currencyID=\"COP\">0.00</cbc:RoundingAmount>\r\n    <cac:TaxSubtotal>\r\n      <cbc:TaxableAmount currencyID=\"COP\">189363.16</cbc:TaxableAmount>\r\n      <cbc:TaxAmount currencyID=\"COP\">35979.00</cbc:TaxAmount>\r\n      <cac:TaxCategory>\r\n        <cbc:Percent>19.00</cbc:Percent>\r\n        <cac:TaxScheme>\r\n          <cbc:ID>01</cbc:ID>\r\n          <cbc:Name>IVA</cbc:Name>\r\n        </cac:TaxScheme>\r\n      </cac:TaxCategory>\r\n    </cac:TaxSubtotal>\r\n  </cac:TaxTotal>\r\n  <cac:LegalMonetaryTotal>\r\n    <cbc:LineExtensionAmount currencyID=\"COP\">2688164.00</cbc:LineExtensionAmount>\r\n    <cbc:TaxExclusiveAmount currencyID=\"COP\">2688163.16</cbc:TaxExclusiveAmount>\r\n    <cbc:TaxInclusiveAmount currencyID=\"COP\">3298043.00</cbc:TaxInclusiveAmount>\r\n    <cbc:AllowanceTotalAmount currencyID=\"COP\">0.00</cbc:AllowanceTotalAmount>\r\n    <cbc:ChargeTotalAmount currencyID=\"COP\">0.00</cbc:ChargeTotalAmount>\r\n    <cbc:PayableAmount currencyID=\"COP\">3298043.00</cbc:PayableAmount>\r\n  </cac:LegalMonetaryTotal>\r\n  <cac:InvoiceLine>\r\n    <cbc:ID schemeID=\"1\">1</cbc:ID>\r\n    <cbc:UUID></cbc:UUID>\r\n    <cbc:InvoicedQuantity unitCode=\"NIU\">1</cbc:InvoicedQuantity>\r\n    <cbc:LineExtensionAmount currencyID=\"COP\">2498800.00</cbc:LineExtensionAmount>\r\n    <cbc:FreeOfChargeIndicator>false</cbc:FreeOfChargeIndicator>\r\n    <cac:TaxTotal>\r\n      <cbc:TaxAmount currencyID=\"COP\">573900.00</cbc:TaxAmount>\r\n      <cbc:RoundingAmount currencyID=\"COP\">0.00</cbc:RoundingAmount>\r\n      <cac:TaxSubtotal>\r\n        <cbc:TaxableAmount currencyID=\"COP\">2498800.00</cbc:TaxableAmount>\r\n        <cbc:TaxAmount currencyID=\"COP\">573900.00</cbc:TaxAmount>\r\n        <cac:TaxCategory>\r\n          <cbc:Percent>22.967024171602368</cbc:Percent>\r\n          <cac:TaxScheme>\r\n            <cbc:ID>ZZ</cbc:ID>\r\n            <cbc:Name>Otros impuestos</cbc:Name>\r\n          </cac:TaxScheme>\r\n        </cac:TaxCategory>\r\n      </cac:TaxSubtotal>\r\n    </cac:TaxTotal>\r\n    <cac:Item>\r\n      <cbc:Description>FA001-TIQUETE INTERNACIONAL</cbc:Description>\r\n      <cac:BuyersItemIdentification>\r\n        <cbc:ID schemeAgencyID=\"\"></cbc:ID>\r\n      </cac:BuyersItemIdentification>\r\n      <cac:SellersItemIdentification>\r\n        <cbc:ID>147</cbc:ID>\r\n      </cac:SellersItemIdentification>\r\n      <cac:InformationContentProviderParty>\r\n        <cac:PowerOfAttorney>\r\n          <cac:AgentParty>\r\n            <cac:PartyIdentification>\r\n              <cbc:ID schemeAgencyID=\"195\" schemeID=\"6\" schemeName=\"31\">890100577</cbc:ID>\r\n            </cac:PartyIdentification>\r\n          </cac:AgentParty>\r\n        </cac:PowerOfAttorney>\r\n      </cac:InformationContentProviderParty>\r\n    </cac:Item>\r\n    <cac:Price>\r\n      <cbc:PriceAmount currencyID=\"COP\">2498800.00</cbc:PriceAmount>\r\n      <cbc:BaseQuantity unitCode=\"NIU\">1.000000</cbc:BaseQuantity>\r\n    </cac:Price>\r\n  </cac:InvoiceLine>\r\n  <cac:InvoiceLine>\r\n    <cbc:ID schemeID=\"0\">2</cbc:ID>\r\n    <cbc:UUID></cbc:UUID>\r\n    <cbc:InvoicedQuantity unitCode=\"NIU\">1</cbc:InvoicedQuantity>\r\n    <cbc:LineExtensionAmount currencyID=\"COP\">189364.00</cbc:LineExtensionAmount>\r\n    <cbc:FreeOfChargeIndicator>false</cbc:FreeOfChargeIndicator>\r\n    <cac:TaxTotal>\r\n      <cbc:TaxAmount currencyID=\"COP\">35979.00</cbc:TaxAmount>\r\n      <cbc:RoundingAmount currencyID=\"COP\">0.00</cbc:RoundingAmount>\r\n      <cac:TaxSubtotal>\r\n        <cbc:TaxableAmount currencyID=\"COP\">189363.16</cbc:TaxableAmount>\r\n        <cbc:TaxAmount currencyID=\"COP\">35979.00</cbc:TaxAmount>\r\n        <cac:TaxCategory>\r\n          <cbc:Percent>19.00</cbc:Percent>\r\n          <cac:TaxScheme>\r\n            <cbc:ID>01</cbc:ID>\r\n            <cbc:Name>IVA</cbc:Name>\r\n          </cac:TaxScheme>\r\n        </cac:TaxCategory>\r\n      </cac:TaxSubtotal>\r\n    </cac:TaxTotal>\r\n    <cac:Item>\r\n      <cbc:Description>FA019-TARIFA ADMINISTRATIVA</cbc:Description>\r\n      <cac:BuyersItemIdentification>\r\n        <cbc:ID schemeAgencyID=\"\"></cbc:ID>\r\n      </cac:BuyersItemIdentification>\r\n      <cac:SellersItemIdentification>\r\n        <cbc:ID>162</cbc:ID>\r\n      </cac:SellersItemIdentification>\r\n    </cac:Item>\r\n    <cac:Price>\r\n      <cbc:PriceAmount currencyID=\"COP\">189364.00</cbc:PriceAmount>\r\n      <cbc:BaseQuantity unitCode=\"NIU\">1.000000</cbc:BaseQuantity>\r\n    </cac:Price>\r\n  </cac:InvoiceLine>\r\n</Invoice>]]></cbc:Description></cac:ExternalReference></cac:Attachment><cac:ParentDocumentLineReference><cbc:LineID>1</cbc:LineID><cac:DocumentReference><cbc:ID>F355773</cbc:ID><cbc:UUID schemeName=\"CUFE-SHA384\">227d50a4c49768eb16700f8b56b66da7c15305f6617bf01d91e97b3128ee8754c201ced1bcb2f9153ede85f916678939</cbc:UUID><cbc:IssueDate>2025-03-05</cbc:IssueDate><cbc:DocumentType>ApplicationResponse</cbc:DocumentType><cac:Attachment><cac:ExternalReference><cbc:MimeCode>text/xml</cbc:MimeCode><cbc:EncodingCode>UTF-8</cbc:EncodingCode><cbc:Description><![CDATA[<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"no\"?><ApplicationResponse xmlns:cac=\"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2\" xmlns:cbc=\"urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2\" xmlns:ext=\"urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2\" xmlns:sts=\"dian:gov:co:facturaelectronica:Structures-2-1\" xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\" xmlns=\"urn:oasis:names:specification:ubl:schema:xsd:ApplicationResponse-2\">\r\n  <ext:UBLExtensions>\r\n    <ext:UBLExtension>\r\n      <ext:ExtensionContent>\r\n        <sts:DianExtensions>\r\n          <sts:InvoiceSource>\r\n            <cbc:IdentificationCode listAgencyID=\"6\" listAgencyName=\"United Nations Economic Commission for Europe\" listSchemeURI=\"urn:oasis:names:specification:ubl:codelist:gc:CountryIdentificationCode-2.1\">CO</cbc:IdentificationCode>\r\n          </sts:InvoiceSource>\r\n          <sts:SoftwareProvider>\r\n            <sts:ProviderID schemeID=\"4\" schemeName=\"31\" schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\">800197268</sts:ProviderID>\r\n            <sts:SoftwareID schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\">...</sts:SoftwareID>\r\n          </sts:SoftwareProvider>\r\n          <sts:SoftwareSecurityCode schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\">...</sts:SoftwareSecurityCode>\r\n          <sts:AuthorizationProvider>\r\n            <sts:AuthorizationProviderID schemeID=\"4\" schemeName=\"31\" schemeAgencyID=\"195\" schemeAgencyName=\"CO, DIAN (Dirección de Impuestos y Aduanas Nacionales)\">800197268</sts:AuthorizationProviderID>\r\n          </sts:AuthorizationProvider>\r\n        </sts:DianExtensions>\r\n      </ext:ExtensionContent>\r\n    </ext:UBLExtension>\r\n    <ext:UBLExtension>\r\n      <ext:ExtensionContent><ds:Signature xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\" Id=\"Signature-0ed1dc23-9db3-4b09-b591-9fd692e711d4\"><ds:SignedInfo><ds:CanonicalizationMethod Algorithm=\"http://www.w3.org/TR/2001/REC-xml-c14n-20010315\" /><ds:SignatureMethod Algorithm=\"http://www.w3.org/2001/04/xmldsig-more#rsa-sha256\" /><ds:Reference Id=\"Reference-5d31f4bf-647f-4202-ae7f-92267360d804\" URI=\"\"><ds:Transforms><ds:Transform Algorithm=\"http://www.w3.org/2000/09/xmldsig#enveloped-signature\" /></ds:Transforms><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>ZAm9EbhvSl9XynOmZVHw4g18eNptgA8hVC7O+xYvDNY=</ds:DigestValue></ds:Reference><ds:Reference Id=\"ReferenceKeyInfo\" URI=\"#Signature-0ed1dc23-9db3-4b09-b591-9fd692e711d4-KeyInfo\"><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>7fez+NyaqcU/3sJzUtTFHJJgt7+3sLVKsFyfS1aI/Wg=</ds:DigestValue></ds:Reference><ds:Reference Type=\"http://uri.etsi.org/01903#SignedProperties\" URI=\"#xmldsig-Signature-0ed1dc23-9db3-4b09-b591-9fd692e711d4-signedprops\"><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>A6T/6eBzv/1fSSKgQezqOs21kMKw3sCFMU8LfZJ4Xq0=</ds:DigestValue></ds:Reference></ds:SignedInfo><ds:SignatureValue Id=\"SignatureValue-0ed1dc23-9db3-4b09-b591-9fd692e711d4\">aSMdPL7PcT/cyhgdv5MRielkYjpUTmp/xpFd+5zlypnVps+u9AjSEGqhoeYj2RHQjotZbjUWqgyRqzwmSqokW/xxEI9oslTV2OH/5YGcqVE3mmZDMAdc1LK3+jfV1DpYM1Rpfn0zGJNQqq4Kermz39raYwyDp0QRtH7V9FsC2gs7y6PqS81NymC/ALzaUlcPLuNLWFtkIGhYlQJkDW2y98mgbo9m3YMjljAbEN2gXuJXyVAVxGDOxy436zk5U2tmplQfy6VsS0oYNRUrj3N5UC/dYzEG2xHejLLPWALbAOeZ9LQY9x3LWtzOQ3mRKuTbPDiY3mNdKTUcbDqpHJLXxA==</ds:SignatureValue><ds:KeyInfo Id=\"Signature-0ed1dc23-9db3-4b09-b591-9fd692e711d4-KeyInfo\"><ds:X509Data><ds:X509Certificate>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</ds:X509Certificate></ds:X509Data><ds:KeyValue><ds:RSAKeyValue><ds:Modulus>tWs5fz5itJqoQso9/1bjGCG5QmXB+fap4mQmdIE5NDUV+swjUcz7Na0gcTIAOxejr9XPybN1dbyZlI871J2sB67VUSJ9Mt+kF0n6w25sr1gGqEp36RCHCprqmpJPwWitLLrflpp+xNnu2BPOpO365RjjaPqnX7uu3uOEFxzJZqyLu7bGuB9Ob/pQww1KlHbQ8ThHMzRQ/aHIR1DU0NRo9D3Z7u/IyTvbpBrRXy6UWqrlHyS/uDzct2RZvUH6hwt1TlZWRJp6oa0IwcewJ1cRRvuzBwXO/FtQTvkv10x1sjhi906JMqUZivilIpo72H/7i4uhjF0Jwo8iwLSTYH1/Bw==</ds:Modulus><ds:Exponent>AQAB</ds:Exponent></ds:RSAKeyValue></ds:KeyValue></ds:KeyInfo><ds:Object Id=\"XadesObjectId-dd2b080d-83f4-4a0a-8829-05fbe9aeaa06\"><xades:QualifyingProperties xmlns:xades=\"http://uri.etsi.org/01903/v1.3.2#\" Id=\"QualifyingProperties-8aebd501-f41d-42e3-8d30-4b8b7303b8c2\" Target=\"#Signature-0ed1dc23-9db3-4b09-b591-9fd692e711d4\"><xades:SignedProperties Id=\"xmldsig-Signature-0ed1dc23-9db3-4b09-b591-9fd692e711d4-signedprops\"><xades:SignedSignatureProperties><xades:SigningTime>2025-03-05T00:37:55+00:00</xades:SigningTime><xades:SigningCertificate><xades:Cert><xades:CertDigest><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>BJbBGalZ6U+wEJrRUD69hteZS82kztgHYNSMJsw4P5I=</ds:DigestValue></xades:CertDigest><xades:IssuerSerial><ds:X509IssuerName>C=CO, L=Bogota D.C., O=GSE, OU=PKI, CN=Autoridad Subordinada 01 GSE, E=info@gse.com.co</ds:X509IssuerName><ds:X509SerialNumber>198088280759436681347400</ds:X509SerialNumber></xades:IssuerSerial></xades:Cert></xades:SigningCertificate><xades:SignaturePolicyIdentifier><xades:SignaturePolicyId><xades:SigPolicyId><xades:Identifier>https://facturaelectronica.dian.gov.co/politicadefirma/v2/politicadefirmav2.pdf</xades:Identifier><xades:Description /></xades:SigPolicyId><xades:SigPolicyHash><ds:DigestMethod Algorithm=\"http://www.w3.org/2001/04/xmlenc#sha256\" /><ds:DigestValue>dMoMvtcG5aIzgYo0tIsSQeVJBDnUnfSOfBpxXrmor0Y=</ds:DigestValue></xades:SigPolicyHash></xades:SignaturePolicyId></xades:SignaturePolicyIdentifier><xades:SignerRole><xades:ClaimedRoles><xades:ClaimedRole>supplier</xades:ClaimedRole></xades:ClaimedRoles></xades:SignerRole></xades:SignedSignatureProperties><xades:SignedDataObjectProperties><xades:DataObjectFormat ObjectReference=\"#Reference-5d31f4bf-647f-4202-ae7f-92267360d804\"><xades:MimeType>text/xml</xades:MimeType><xades:Encoding>UTF-8</xades:Encoding></xades:DataObjectFormat></xades:SignedDataObjectProperties></xades:SignedProperties></xades:QualifyingProperties></ds:Object></ds:Signature></ext:ExtensionContent>\r\n    </ext:UBLExtension>\r\n  </ext:UBLExtensions>\r\n  <cbc:UBLVersionID>UBL 2.1</cbc:UBLVersionID>\r\n  <cbc:CustomizationID>1</cbc:CustomizationID>\r\n  <cbc:ProfileID>DIAN 2.1</cbc:ProfileID>\r\n  <cbc:ProfileExecutionID>1</cbc:ProfileExecutionID>\r\n  <cbc:ID>98001295</cbc:ID>\r\n  <cbc:UUID schemeName=\"CUDE-SHA384\">d88178fc665ee3ec688fee35b7c7fb586a13c71a98e66ca4f31491faec4c242538d8b0eeec1362a8663a22ea88433b8c</cbc:UUID>\r\n  <cbc:IssueDate>2025-03-05</cbc:IssueDate>\r\n  <cbc:IssueTime>00:37:55-05:00</cbc:IssueTime>\r\n  <cac:SenderParty>\r\n    <cac:PartyTaxScheme>\r\n      <cbc:RegistrationName>Unidad Especial Dirección de Impuestos y Aduanas Nacionales</cbc:RegistrationName>\r\n      <cbc:CompanyID schemeID=\"4\" schemeName=\"31\">800197268</cbc:CompanyID>\r\n      <cac:TaxScheme>\r\n        <cbc:ID>01</cbc:ID>\r\n        <cbc:Name>IVA</cbc:Name>\r\n      </cac:TaxScheme>\r\n    </cac:PartyTaxScheme>\r\n  </cac:SenderParty>\r\n  <cac:ReceiverParty>\r\n    <cac:PartyTaxScheme>\r\n      <cbc:RegistrationName>TRAVEL CLUB SAS</cbc:RegistrationName>\r\n      <cbc:CompanyID schemeID=\"4\" schemeName=\"31\">800078692</cbc:CompanyID>\r\n      <cac:TaxScheme>\r\n        <cbc:ID>01</cbc:ID>\r\n        <cbc:Name>IVA</cbc:Name>\r\n      </cac:TaxScheme>\r\n    </cac:PartyTaxScheme>\r\n  </cac:ReceiverParty>\r\n  <cac:DocumentResponse>\r\n    <cac:Response>\r\n      <cbc:ResponseCode>02</cbc:ResponseCode>\r\n      <cbc:Description>Documento validado por la DIAN</cbc:Description>\r\n    </cac:Response>\r\n    <cac:DocumentReference>\r\n      <cbc:ID>F355773</cbc:ID>\r\n      <cbc:UUID schemeName=\"CUFE-SHA384\">227d50a4c49768eb16700f8b56b66da7c15305f6617bf01d91e97b3128ee8754c201ced1bcb2f9153ede85f916678939</cbc:UUID>\r\n    </cac:DocumentReference>\r\n    <cac:LineResponse>\r\n      <cac:LineReference>\r\n        <cbc:LineID>1</cbc:LineID>\r\n      </cac:LineReference>\r\n      <cac:Response>\r\n        <cbc:ResponseCode>0000</cbc:ResponseCode>\r\n        <cbc:Description>0</cbc:Description>\r\n      </cac:Response>\r\n    </cac:LineResponse>\r\n    <cac:LineResponse>\r\n      <cac:LineReference>\r\n        <cbc:LineID>2</cbc:LineID>\r\n      </cac:LineReference>\r\n      <cac:Response>\r\n        <cbc:ResponseCode>FAS14</cbc:ResponseCode>\r\n        <cbc:Description>No corresponde a un valor valido de la lista</cbc:Description>\r\n      </cac:Response>\r\n    </cac:LineResponse>\r\n    <cac:LineResponse>\r\n      <cac:LineReference>\r\n        <cbc:LineID>3</cbc:LineID>\r\n      </cac:LineReference>\r\n      <cac:Response>\r\n        <cbc:ResponseCode>FAZ09</cbc:ResponseCode>\r\n        <cbc:Description>Debe existir el grupo de información de identificación del bien o servicio</cbc:Description>\r\n      </cac:Response>\r\n    </cac:LineResponse>\r\n    <cac:LineResponse>\r\n      <cac:LineReference>\r\n        <cbc:LineID>4</cbc:LineID>\r\n      </cac:LineReference>\r\n      <cac:Response>\r\n        <cbc:ResponseCode>RUT01</cbc:ResponseCode>\r\n        <cbc:Description>La validación del estado del RUT próximamente estará disponible.</cbc:Description>\r\n      </cac:Response>\r\n    </cac:LineResponse>\r\n    <cac:LineResponse>\r\n      <cac:LineReference>\r\n        <cbc:LineID>5</cbc:LineID>\r\n      </cac:LineReference>\r\n      <cac:Response>\r\n        <cbc:ResponseCode>RUT01</cbc:ResponseCode>\r\n        <cbc:Description>La validación del estado del RUT próximamente estará disponible.</cbc:Description>\r\n      </cac:Response>\r\n    </cac:LineResponse>\r\n  </cac:DocumentResponse>\r\n</ApplicationResponse>]]></cbc:Description></cac:ExternalReference></cac:Attachment><cac:ResultOfVerification><cbc:ValidatorID>Unidad Especial Dirección de Impuestos y Aduanas Nacionales</cbc:ValidatorID><cbc:ValidationResultCode>02</cbc:ValidationResultCode><cbc:ValidationDate>2025-03-05</cbc:ValidationDate><cbc:ValidationTime>00:37:55-05:00</cbc:ValidationTime></cac:ResultOfVerification></cac:DocumentReference></cac:ParentDocumentLineReference></AttachedDocument>";

            //XDocument xmlDoc = XDocument.Parse(responseString);
            //XElement node1Element = xmlDoc.Descendants("{{urn:oasis:names:specification:ubl:schema:xsd:AttachedDocument-2}AttachedDocument}").FirstOrDefault();

            XDocument xdoc = XDocument.Parse(responseString);

            XNamespace cac = @"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";

            XNamespace cbc = @"urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
            var list2 =
                 (from el in xdoc.Descendants(cac + "Attachment")
                  select el).FirstOrDefault();

            var list3 =
                (from el in xdoc.Descendants(cbc + "Description")
                 select el).FirstOrDefault();

            var queryCDATAXML = (from eel in list3.DescendantNodes()
                                 select eel.Parent.Value.Trim()).FirstOrDefault();




        }
        //Leer Netactica
        public void Loadnetactica()
        {
            Albatross_API_Convert.Itinerary vdResponse = new Albatross_API_Convert.Itinerary();
            Albatross_API_Convert.Itinerary vdResponseAir = new Albatross_API_Convert.Itinerary();
            Albatross_API_Convert.Itinerary vdResponseHotel = new Albatross_API_Convert.Itinerary();
            Albatross_API_Convert.Itinerary vdResponseVehicle = new Albatross_API_Convert.Itinerary();
            Albatross_API_Convert.Itinerary vdResponseAirExtra = new Albatross_API_Convert.Itinerary();

            try
            {


                Config config = new Config();
               Albatross_API_Convert.Netactica netactica = new Netactica();
                TokenRequest tokenRequest = new TokenRequest();
                tokenRequest.UserName = config.urlNetacticaUser;
                tokenRequest.UserService = config.urlNetacticaService;
                tokenRequest.Password = config.urlNetacticaPwd;

                string token = netactica.GetToken(JsonConvert.SerializeObject(tokenRequest));

                List<Albatross_API_Convert.Itinerario> itinerarios = new List<Albatross_API_Convert.Itinerario>();
                string fechaDesde = "07/01/2025";
                string fechaHasta =DateTime.Now.Month + "/" + DateTime.Now.Day + "/" + DateTime.Now.Year;

                itinerarios = netactica.GetItineraries(token, fechaDesde, fechaHasta);
                
                foreach (Albatross_API_Convert.Itinerario itinerario in itinerarios)
                {
                    if (itinerario.ReservationStatus == "Confirm")
                    {
                        vdResponseAir = netactica.GetItinerary(token, itinerario.TravelItineraryId.ToString());
                        if (vdResponseAir != null)
                        {
                            if (vdResponseAir.Reservations.Count >= 1)
                            {
                                if (vdResponseAir.Reservations[0].ReservationType == "AIR")
                                {
                                    Albatross.BD.File _file = new Albatross.BD.File();
                                    _file.ServiceOrder = String.Empty;
                                    _file.OID = String.Empty;
                                    _file.Observation = String.Empty;
                                    _file.PNR = Right(vdResponseAir.Reservations[0].ReferenceCode, 6);
                                    _file.DocStatus = 1;
                                    _file.AgencyBranchId = Convert.ToInt32(config.sucursal);
                                    _file.CoinIATACode = vdResponseAir.Reservations[0].Price.CurrencyCode;
                                    _file.UserCode = "ROBOT_USER";
                                    _file.SalesTypeId = 1;
                                    _file.CustomerId = 0;
                                    _file.DestinationId = 0;
                                    _file.EmpAgentId = 0;
                                    _file.EmpSalesmanId = 0;
                                    _file.FileStateId = 1;

                                    Albatross.BD.connect connect = new Albatross.BD.connect();
                                    connect.File = _file;
                                    int fileID = connect.AD_InsertFile(itinerario.TravelItineraryId);
                                    if (fileID > 0)
                                    {
                                        double trm = connect.GetSDailyTRM(Convert.ToInt32(config.sucursal), vdResponseAir.Reservations[0].Price.CurrencyCode);
                                        Albatross.BD.FileDetail fileDetail;
                                        Albatross.BD.Ticket tickets;
                                        Albatross.BD.Itinerary itinerary;
                                        foreach (Reservations reservation in vdResponseAir.Reservations)
                                        {
                                            int iPax = 0;
                                            if (reservation.Tickets != null)
                                            {
                                                foreach (Albatross_API_Convert.Ticket ticket in reservation.Tickets)
                                                {

                                                    fileDetail = new Albatross.BD.FileDetail();
                                                    fileDetail.CEmyId = 0;

                                                    int SupplierID = connect.AD_LoadSupplierIataCode(ticket.TicketNumber.Substring(0, 3), reservation.ValidatingCarrier.ToString());
                                                    fileDetail.SupplierId = SupplierID;
                                                    fileDetail.TMR = trm;
                                                    //fileDetail.FareWithOutTaxes = reservation.Price.Amount / reservation.Tickets.Count;
                                                    fileDetail.FareWithOutTaxes = vdResponseAir.TotalCost.Amount / reservation.Tickets.Count;

                                                    string[] ticketNumberS = ticket.TicketNumber.Split('-');
                                                    fileDetail.AmadeusValidationValue = ticketNumberS[1].Substring(0, 4) + "-" + ticketNumberS[1].Substring(4, 6);
                                                    fileDetail.ReferenceValue = 0;
                                                    fileDetail.CCostCenterId = 0;
                                                    fileDetail.CEmyId = 0;
                                                    fileDetail.CReasonCodeId = 0;
                                                    fileDetail.DestinationID = 0;
                                                    fileDetail.FareWithTaxes = vdResponseAir.TotalCost.Total / reservation.Tickets.Count;
                                                    fileDetail.FileId = fileID;
                                                    fileDetail.ForeignFare = trm == 0 ? 0 : fileDetail.FareWithTaxes / trm;
                                                    fileDetail.PaxFirstName = reservation.Passengers[iPax].FirstName;
                                                    fileDetail.PaxLastName = reservation.Passengers[iPax].LastName;
                                                    fileDetail.PaxType = reservation.Passengers[iPax].PaxType;
                                                    fileDetail.PaymentModified = 0;
                                                    fileDetail.PriceRefID = 1;
                                                    fileDetail.ProductId = 3;
                                                    fileDetail.ProductStateId = 2;
                                                    fileDetail.ReferenceFareDIAN = 0;
                                                    fileDetail.ReferenceValue = 0;
                                                    fileDetail.TourCode = String.Empty;
                                                    connect.FileDetail = fileDetail;
                                                    int filedetailid = connect.SP_INS_FILEDETAIL();


                                                    //Ticket
                                                    tickets = new Albatross.BD.Ticket();
                                                    tickets.FileDetailId = filedetailid;
                                                    tickets.SupplierId = SupplierID;
                                                    tickets.IsChecked = 0;
                                                    tickets.IsConjunted = 0;
                                                    tickets.IsElectronic = 1;
                                                    tickets.SerieNumber = ticketNumberS[1].Substring(0, 4);
                                                    tickets.TicketNumber = ticketNumberS[1].Substring(4, 6);
                                                    tickets.SpecialStock = -1;
                                                    connect.Ticket = tickets;
                                                    connect.SP_INS_TICKET();

                                                    //Itinerary


                                                    foreach (Sector sector in reservation.Sectors)
                                                    {
                                                        itinerary = new Albatross.BD.Itinerary();
                                                        itinerary.ArrivalDate = sector.Flights[0].ArrivalDate;
                                                        itinerary.AirClass = sector.Flights[0].ClassOfService;
                                                        itinerary.AirClassiD = 0;
                                                        itinerary.ArrivalAirportIataCode = sector.Flights[0].ArrivalAirport;
                                                        itinerary.DepartureAirportIataCode = sector.Flights[0].DepartureAirport;
                                                        itinerary.DepartureDate = sector.Flights[0].DepartureDate;
                                                        itinerary.DetailFileId = filedetailid;
                                                        itinerary.FlightNumber = sector.Flights[0].Number;
                                                        itinerary.Refund = 0;
                                                        connect.Itinerary = itinerary;
                                                        connect.SP_INS_FILE_ITINERARY();
                                                    }


                                                    Albatross.BD.Taxes taxes;
                                                    double totalTaxesZZ = 0;
                                                    int countTaxes = 0;
                                                    foreach (TaxesA taxesA in vdResponseAir.TotalCost.Taxes)
                                                    {
                                                        taxes = new Albatross.BD.Taxes();

                                                        if (connect.SP_LOADTAXCODE(taxesA.Code) == "ZZ")
                                                        {
                                                            totalTaxesZZ += Convert.ToDouble(taxesA.Amount / reservation.Tickets.Count);
                                                        }
                                                        else
                                                        {

                                                            taxes.TAXCODE = taxesA.Code;
                                                            taxes.FileDetailId = filedetailid;
                                                            taxes.VALUE = Convert.ToDouble(taxesA.Amount / reservation.Tickets.Count);
                                                            taxes.Base = vdResponseAir.TotalCost.Amount / reservation.Tickets.Count;
                                                            connect.Ttaxes = taxes;
                                                            connect.AD_InsetFIle_Taxes();
                                                        }
                                                        //if (totalTaxesZZ > 0 && countTaxes == vdResponseAir.TotalCost.Taxes.Count)
                                                        //{
                                                        //    taxes.TAXCODE = "ZZ";
                                                        //    taxes.FileDetailId = filedetailid;
                                                        //    taxes.VALUE = totalTaxesZZ;
                                                        //    taxes.Base = vdResponseAir.TotalCost.Amount / reservation.Tickets.Count;
                                                        //    connect.Ttaxes = taxes;
                                                        //    connect.AD_InsetFIle_Taxes();
                                                        //}
                                                        //countTaxes++;

                                                    }
                                                    if (totalTaxesZZ > 0)
                                                    {
                                                        taxes = new Albatross.BD.Taxes();
                                                        taxes.TAXCODE = "ZZ";
                                                        taxes.FileDetailId = filedetailid;
                                                        taxes.VALUE = totalTaxesZZ;
                                                        taxes.Base = vdResponseAir.TotalCost.Amount / reservation.Tickets.Count;
                                                        connect.Ttaxes = taxes;
                                                        connect.AD_InsetFIle_Taxes();
                                                    }
                                                    Albatross.BD.Payment payment;
                                                    if (vdResponseAir.Payments != null)
                                                    {
                                                        foreach (Albatross_API_Convert.Payment pay in vdResponseAir.Payments)
                                                        {
                                                            payment = new Albatross.BD.Payment();
                                                            if (pay.Method == "Cash" || pay.Method == "DebitCard")
                                                            {
                                                                payment.Authorization = String.Empty;
                                                                payment.PaymentCardId = 0;
                                                                payment.PaymentMethodId = 2;
                                                                payment.VoucherNumber = String.Empty;
                                                            }
                                                            else if (pay.Method == "CreditCard")
                                                            {
                                                                payment.Authorization = pay.ReferenceNumber;
                                                                payment.PaymentCardId = 0;
                                                                payment.PaymentMethodId = 1;
                                                                payment.VoucherNumber = String.Empty;
                                                            }
                                                            payment.FileDetailId = filedetailid;
                                                            payment.Value = vdResponseAir.TotalCost.Total / reservation.Tickets.Count;
                                                            connect.Payment = payment;
                                                            connect.SP_INS_PAYMENT();
                                                        }
                                                    }


                                                    iPax++;
                                                }

                                            }

                                        }

                                        Albatross.BD.FAIssues fAIssues;
                                        fAIssues = new Albatross.BD.FAIssues();
                                        fAIssues.FileID = fileID;
                                        fAIssues.FAIssueXDocumentID = 1;
                                        connect.FAIssues = fAIssues;
                                        connect.Sp_InsertIssuesxDocument();

                                        fAIssues = new Albatross.BD.FAIssues();
                                        fAIssues.FileID = fileID;
                                        fAIssues.FAIssueXDocumentID = 2;
                                        connect.FAIssues = fAIssues;
                                        connect.Sp_InsertIssuesxDocument();

                                        if (trm == 0)
                                        {
                                            fAIssues = new Albatross.BD.FAIssues();
                                            fAIssues.FileID = fileID;
                                            fAIssues.FAIssueXDocumentID = 19;
                                            connect.FAIssues = fAIssues;
                                            connect.Sp_InsertIssuesxDocument();
                                        }

                                        connect.AD_InsertDocumentTrace(fileID);

                                        Albatross.BD.Log log = new Albatross.BD.Log();
                                        log.IsIMR = 0;
                                        log.StateID = 2;
                                        log.ErrorDescription = "Expediente generado";
                                        log.Filename = "Itinerario: " + itinerario.TravelItineraryId.ToString();
                                        log.File_ID = fileID;
                                        log.GDSID = "7";
                                        log.GDSSign = String.Empty;
                                        log.PNR = Right(vdResponseAir.Reservations[0].ReferenceCode, 6);
                                        log.UploadDate = DateTime.Now;

                                        connect.LogFA = log;
                                        connect.SP_SAVE_AUTOMATIC_DOCUMENT_LOG();
                                    }
                                    
                                }
                            }


                        }


                    }





                }
            }
            catch (Exception ex)
            {
            
            }
        }

        public string Right(string cadena, int numeroCaracteres)
        {
            string cade = string.Empty;
            int tam_cadena = cadena.Length;
            if (tam_cadena >= numeroCaracteres)
            {
                cade = cadena.Substring((tam_cadena - numeroCaracteres), numeroCaracteres);
            }
            return cade;
        }

        public void LoadPDF2(string nombreArchivo)
        {
            try
            {
                int linaero = 0;
                int posicion = 0;
                string aerolinea = "";
                string cadena = "";

                Robot.File _file = new Robot.File();

                Robot.FileDetail fileDetail;

                Robot.Ticket tickets = new Robot.Ticket();

                Robot.Itinerary itinerary;
                Robot.Taxes tax;
                List<Robot.Payment> payments = new List<Robot.Payment>();
                Robot.Payment payment = new Robot.Payment();

                List<Robot.Itinerary> itineraries = new List<Robot.Itinerary>(); ;
                List<Robot.Taxes> taxes = new List<Robot.Taxes>();
                List<Robot.FileDetail> fileDetails = new List<Robot.FileDetail>();

                Robot.connect connect = new Robot.connect();
                double trm = connect.GetSDailyTRM(System.Convert.ToInt32(oRoutesFiles.BranchId), "COP");
                int SupplierID = 0;
                string SerieNumber = String.Empty;
                string TicketNumber = String.Empty;
                bool isAncilliary = false;
                string typeAncilliary = "N";
                int lineaTotal = 0;
                int LineaTax = 0;
                int linea = 1;

                PDDocument doc = null;
                doc = PDDocument.load(nombreArchivo);
                PDFTextStripper stripper = new PDFTextStripper();
                stripper.setSortByPosition(true);
                bool isConjunted = false;
                for (int i = 1; i <= doc.getNumberOfPages(); i++)
                {
                    fileDetail = new Robot.FileDetail();
                    itineraries = new List<Robot.Itinerary>();
                    stripper.setStartPage(i);
                    stripper.setEndPage(i);
                    String pag = stripper.getText(doc);
                    string[] lines = System.Text.RegularExpressions.Regex.Split(pag, "\r\n");
                    linea = 1;
                    payment = new Robot.Payment();


                    foreach (string line in lines)
                    {
                        try
                        {
                            if (line.Length > 2)
                            {

                                if (line.StartsWith("BOOKING REFERENCE"))
                                {
                                    string[] LinePNR = line.Split(':');
                                    String PNR = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                    _file.ServiceOrder = String.Empty;
                                    _file.OID = String.Empty;
                                    _file.Observation = String.Empty;
                                    _file.PNR = PNR;
                                    _file.DocStatus = 1;
                                    _file.AgencyBranchId = System.Convert.ToInt32(oRoutesFiles.BranchId);
                                    _file.CoinIATACode = "COP";
                                    _file.UserCode = "ROBOT_USER";
                                    _file.SalesTypeId = 1;
                                    _file.CustomerId = 0;
                                    _file.DestinationId = 0;
                                    _file.EmpAgentId = 0;
                                    _file.EmpSalesmanId = 0;
                                    _file.FileStateId = 1;
                                }

                                string acronimoAerolinea = string.Empty;

                                if (line.StartsWith("ORDER"))
                                {
                                    string[] LinePNR = line.Split(':');
                                    String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                    acronimoAerolinea = TKTLine.Substring(0, 2);
                                }

                                if (line.StartsWith("TICKETING NUMBER"))
                                {
                                    string[] LinePNR = line.Split(':');
                                    String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                    string Aerolinea = TKTLine.Substring(0, 3);
                                    SerieNumber = TKTLine.Substring(3, 4);
                                    TicketNumber = TKTLine.Substring(7, 6);

                                    SupplierID = connect.AD_LoadSupplierIataCode(Aerolinea, acronimoAerolinea);
                                    fileDetail.SupplierId = SupplierID;
                                    fileDetail.TMR = trm;
                                    fileDetail.AmadeusValidationValue = SerieNumber + "-" + TicketNumber;
                                    fileDetail.ReferenceValue = 0;
                                    fileDetail.CCostCenterId = 0;
                                    fileDetail.CEmyId = i;
                                    fileDetail.CReasonCodeId = 0;
                                    fileDetail.DestinationID = 0;
                                    fileDetail.PaymentModified = 0;
                                    fileDetail.PriceRefID = 1;
                                    fileDetail.ProductId = 0;
                                    fileDetail.ProductStateId = 2;
                                    fileDetail.ReferenceFareDIAN = 0;
                                    fileDetail.ReferenceValue = 0;
                                    fileDetail.TourCode = String.Empty;


                                }
                            }

                            if (line.StartsWith("PASSENGER NAME"))
                            {
                                string[] LinePNR = line.Split(':');
                                String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');

                                string separador = "MR";
                                if (line.Contains("MS")) separador = "MS";
                                if (line.Contains("MRS")) separador = "MRS";
                                if (line.Contains("INF")) separador = "INF";
                                if (line.Contains("ADT")) separador = "ADT";
                                if (line.Contains("CHD")) separador = "CHD";
                                if (line.Contains("MISS")) separador = "MISS";

                                string[] separatingStrings = { separador };

                                string[] PaxLine = TKTLine.Split(separatingStrings, System.StringSplitOptions.RemoveEmptyEntries);

                                if (PaxLine.Length > 0)
                                    fileDetail.PaxFirstName = PaxLine[0];
                                if (PaxLine.Length > 1)
                                    fileDetail.PaxLastName = PaxLine[1];
                                fileDetail.PaxType = separador;
                            }
                            if (line.StartsWith("TOTAL:"))
                            {
                                string[] LinePNR = line.Split(':');
                                String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                fileDetail.FareWithTaxes = Convert.ToDouble(TKTLine.Split(' ')[1]);
                                lineaTotal = linea;
                            }
                            if (line.StartsWith("EXCHANGE FARE:") || line.StartsWith("FARE:"))
                            {
                                string[] LinePNR = line.Split(':');
                                String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                fileDetail.FareWithOutTaxes = Convert.ToDouble(TKTLine.Split(' ')[1]);
                            }
                            fileDetail.ForeignFare = trm == 0 ? 0 : fileDetail.FareWithTaxes / trm;

                            //Ancilliares
                            if (line.StartsWith("SERVICE DETAIL"))
                            {
                                isAncilliary = true;
                            }


                            if (line.StartsWith("SERVICE DETAIL"))
                            {
                                isAncilliary = true;
                            }

                            int indiceDocAncilliary = 0;
                            if (line.StartsWith("Flight number Origin Destination Concept Associated document"))
                            {
                                indiceDocAncilliary = line.IndexOf("Associated");
                            }





                            //Itineraries
                            if (line.StartsWith("LA"))
                            {
                                string[] LinePNR = line.Split(' ');
                                if (!isAncilliary)
                                {


                                    itinerary = new Robot.Itinerary();
                                    if (LinePNR.Length == 9)
                                    {
                                        itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[4]);
                                        itinerary.AirClass = "A";
                                        itinerary.AirClassiD = 0;
                                        itinerary.ArrivalAirportIataCode = LinePNR[2];
                                        itinerary.DepartureAirportIataCode = LinePNR[1];
                                        itinerary.DepartureDate = Convert.ToDateTime(LinePNR[3]);

                                        itinerary.FlightNumber = LinePNR[0];
                                        itinerary.Refund = 0;
                                        itinerary.DetailFileId = i;
                                    }
                                    else if (LinePNR.Length == 10)
                                    {
                                        itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[5] + ' ' + LinePNR[6]);
                                        itinerary.AirClass = "A";
                                        itinerary.AirClassiD = 0;
                                        itinerary.ArrivalAirportIataCode = LinePNR[2];
                                        itinerary.DepartureAirportIataCode = LinePNR[1];
                                        itinerary.DepartureDate = Convert.ToDateTime(LinePNR[3] + ' ' + LinePNR[4]);

                                        itinerary.FlightNumber = LinePNR[0];
                                        itinerary.Refund = 0;
                                        itinerary.DetailFileId = i;
                                    }
                                    else if (LinePNR.Length == 12)
                                    {
                                        if (LinePNR[7].Contains("/"))
                                        {
                                            itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[7] + ' ' + LinePNR[8]);
                                        }
                                        else if (LinePNR[5].Contains("/"))
                                        {
                                            itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[5] + ' ' + LinePNR[6]);
                                        }
                                        else if (LinePNR[6].Contains("/"))
                                        {
                                            itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[6] + ' ' + LinePNR[7]);
                                        }

                                        itinerary.AirClass = "A";
                                        itinerary.AirClassiD = 0;
                                        itinerary.ArrivalAirportIataCode = LinePNR[2];
                                        itinerary.DepartureAirportIataCode = LinePNR[1];
                                        itinerary.DepartureDate = Convert.ToDateTime(LinePNR[3] + ' ' + LinePNR[4]);

                                        itinerary.FlightNumber = LinePNR[0];
                                        itinerary.Refund = 0;
                                        itinerary.DetailFileId = i;
                                    }
                                    itineraries.Add(itinerary);
                                    if (isConjunted)
                                    {
                                        fileDetail.EsElcomjugado = true;
                                    }
                                    if (fileDetail.ProductId != 4)
                                    {
                                        string Country = connect.SP_LOAD_AIRPORTS_FROM_LATAM(itinerary.DepartureAirportIataCode);
                                        if (Country != "CO")
                                            fileDetail.ProductId = 4;
                                        else
                                            fileDetail.ProductId = 3;

                                        Country = connect.SP_LOAD_AIRPORTS_FROM_LATAM(itinerary.ArrivalAirportIataCode);
                                        if (Country != "CO")
                                            fileDetail.ProductId = 4;
                                        else
                                            fileDetail.ProductId = 3;
                                    }
                                }
                                else
                                {

                                    itinerary = new Robot.Itinerary();

                                    itinerary.AirClass = LinePNR[LinePNR.Length - 1].Substring(3, 4) + "-" + LinePNR[LinePNR.Length - 1].Substring(7, 6);
                                    itinerary.AirClassiD = 0;
                                    itinerary.ArrivalAirportIataCode = LinePNR[2];
                                    itinerary.DepartureAirportIataCode = LinePNR[1];
                                    itinerary.FlightNumber = LinePNR[0];
                                    itinerary.ArrivalDate = DateTime.Now;
                                    itinerary.DepartureDate = DateTime.Now;
                                    itinerary.Refund = 0;
                                    itinerary.DetailFileId = i;
                                    itineraries.Add(itinerary);


                                    string Country = connect.SP_LOAD_AIRPORTS_FROM_LATAM(LinePNR[1]);
                                    if (Country != "CO")
                                        fileDetail.ProductId = 9990;
                                    else
                                        fileDetail.ProductId = 9991;
                                    Country = connect.SP_LOAD_AIRPORTS_FROM_LATAM(LinePNR[2]);
                                    if (Country != "CO")
                                        fileDetail.ProductId = 9990;
                                    else
                                        fileDetail.ProductId = 9991;
                                }

                            }


                            //Payments
                            if (line.StartsWith("PAYMENT METHOD:"))
                            {
                                string[] LinePNR = line.Split(':');
                                String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');

                                if (TKTLine == "CASH")
                                {
                                    payment.Authorization = String.Empty;
                                    payment.PaymentCardId = 0;
                                    payment.PaymentMethodId = 2;
                                    payment.VoucherNumber = String.Empty;
                                }
                                else if (TKTLine == "CREDIT_CARD" || TKTLine == "CREDIT CARD")
                                {
                                    payment.Authorization = "";
                                    payment.PaymentCardId = 0;
                                    payment.PaymentMethodId = 1;
                                    payment.VoucherNumber = String.Empty;
                                }
                                payment.Value = 0;
                                payment.FileDetailId = i;
                                payments.Add(payment);


                            }
                            linea++;
                        }

                        catch (Exception ex)
                        {
                            string a = line;
                        }
                    }

                    fileDetails.Add(fileDetail);

                    linea = 0;
                    foreach (string line in lines)
                    {
                        if (line.StartsWith("TOTAL:"))
                        {
                            lineaTotal = linea;
                        }
                        if (line.StartsWith("TAX:"))
                        {
                            LineaTax = linea;
                        }
                        linea++;
                    }
                    int indice = 0;
                    double totalTaxesZZ = 0;
                    int countTaxesT = lineaTotal - LineaTax - 1;
                    int countTaxes = 1;
                    //Taxes
                    for (indice = LineaTax + 1; indice <= lineaTotal - 1; indice++)
                    {
                        tax = new Robot.Taxes();
                        string taxCode = lines[indice].Split(' ')[0].Split(':')[0];
                        double taxvalue = Convert.ToDouble(lines[indice].Split(' ')[2]);
                        if (connect.SP_LOADTAXCODE(taxCode) == "ZZ")
                        {
                            totalTaxesZZ += Convert.ToDouble(taxvalue);
                        }
                        else
                        {
                            tax.TAXCODE = taxCode;
                            tax.VALUE = taxvalue;
                            tax.Base = 0;
                            tax.FileDetailId = i;
                            taxes.Add(tax);
                        }
                        if (totalTaxesZZ > 0 && countTaxes == countTaxesT)
                        {
                            tax.TAXCODE = "ZZ";
                            tax.VALUE = totalTaxesZZ;
                            tax.Base = 0;
                            tax.FileDetailId = i;
                            taxes.Add(tax);
                        }

                        countTaxes++;

                    }

                    if (itineraries.Count > 4 && !fileDetail.EsElcomjugado)
                    {
                        isConjunted = true;
                        fileDetail.EstaEnConjuncion = true;
                        itineraries.RemoveRange(4, itineraries.Count - 4);
                    }
                    else
                    {
                        isConjunted = false;
                    }
                    if (fileDetail.EsElcomjugado)
                    {
                        itineraries.RemoveRange(0, 4);
                    }

                    fileDetail.Itinerary = itineraries;
                }

                connect.File = _file;
                int fileID = connect.AD_InsertFile();

                foreach (Robot.FileDetail fDetail in fileDetails)
                {
                    fDetail.FileId = fileID;
                    if (fDetail.EsElcomjugado)
                    {
                        fDetail.FareWithOutTaxes = 0;
                        fDetail.FareWithTaxes = 0;
                    }


                    connect.FileDetail = fDetail;
                    int filedetailid = connect.SP_INS_FILEDETAIL();

                    tickets.SupplierId = fDetail.SupplierId;
                    tickets.IsChecked = 0;
                    //Ticket
                    if (!fDetail.EsElcomjugado)
                    {
                        tickets.IsConjunted = 0;
                    }
                    else
                    {
                        tickets.IsConjunted = 1;
                    }


                    tickets.IsElectronic = 1;
                    tickets.SerieNumber = fDetail.AmadeusValidationValue.Split('-')[0];
                    tickets.TicketNumber = fDetail.AmadeusValidationValue.Split('-')[1];
                    tickets.SpecialStock = -1;
                    tickets.FileDetailId = filedetailid;
                    connect.Ticket = tickets;
                    connect.SP_INS_TICKET();

                    if (fDetail.EsElcomjugado)
                    {
                        int ticketNumber = Convert.ToInt32(fDetail.AmadeusValidationValue.Split('-')[1]) - 1;
                        string ticketCon = fDetail.AmadeusValidationValue.Split('-')[0].ToString() + ticketNumber.ToString();
                        connect.AD_InsertCheckedTicket(filedetailid, ticketCon);
                    }
                    foreach (Robot.Itinerary itinerario in fDetail.Itinerary)
                    {
                        if (itinerario.DetailFileId == fDetail.CEmyId)
                        {
                            itinerario.DetailFileId = filedetailid;
                            connect.Itinerary = itinerario;
                            connect.SP_INS_FILE_ITINERARY();
                        }
                    }


                    List<Robot.Taxes> taxas = new List<Robot.Taxes>();
                    if (!fDetail.EsElcomjugado)
                    {
                        foreach (Robot.Taxes taxa in taxes)
                        {
                            if (taxa.FileDetailId == fDetail.CEmyId)
                            {
                                taxa.Base = fDetail.FareWithOutTaxes;
                                taxa.FileDetailId = filedetailid;
                                connect.Ttaxes = taxa;
                                connect.AD_InsetFIle_Taxes();
                            }
                        }
                    }

                    if (!fDetail.EsElcomjugado)
                    {
                        foreach (Robot.Payment paymentA in payments)
                        {
                            if (paymentA.FileDetailId == fDetail.CEmyId)
                            {
                                paymentA.FileDetailId = filedetailid;
                                paymentA.Value = fDetail.FareWithTaxes;
                                connect.Payment = paymentA;
                                connect.SP_INS_PAYMENT();
                            }
                        }
                    }
                }



                Robot.FAIssues fAIssues;
                fAIssues = new Robot.FAIssues();
                fAIssues.FileID = fileID;
                fAIssues.FAIssueXDocumentID = 1;
                connect.FAIssues = fAIssues;
                connect.Sp_InsertIssuesxDocument();

                fAIssues = new Robot.FAIssues();
                fAIssues.FileID = fileID;
                fAIssues.FAIssueXDocumentID = 2;
                connect.FAIssues = fAIssues;
                connect.Sp_InsertIssuesxDocument();

                if (trm == 0)
                {
                    fAIssues = new Robot.FAIssues();
                    fAIssues.FileID = fileID;
                    fAIssues.FAIssueXDocumentID = 19;
                    connect.FAIssues = fAIssues;
                    connect.Sp_InsertIssuesxDocument();
                }

                connect.AD_InsertDocumentTrace(fileID);

                Robot.Log log = new Robot.Log();
                log.IsIMR = 0;
                log.StateID = 2;
                log.ErrorDescription = "Expediente generado";
                log.Filename = nombreArchivo;
                log.File_ID = fileID;
                log.GDSID = "6";
                log.GDSSign = String.Empty;
                log.PNR = _file.PNR;
                log.UploadDate = DateTime.Now;

                connect.LogFA = log;
                connect.SP_SAVE_AUTOMATIC_DOCUMENT_LOG();

            }
            catch (Exception e)
            {

                throw e;
            }
        }
      
     
        public void LoadPDF1(string nombreArchivo)
        {
            try
            {
                int linaero = 0;
                int posicion = 0;
                string aerolinea = "";
                string cadena = "";

                Robot.File _file = new Robot.File();

                Robot.FileDetail fileDetail;

                Robot.Ticket tickets = new Robot.Ticket();

                Robot.Itinerary itinerary;
                Robot.Taxes tax;
                List<Robot.Payment> payments = new List<Robot.Payment>();
                Robot.Payment payment = new Robot.Payment();

                List<Robot.Itinerary> itineraries = new List<Robot.Itinerary>(); ;
                List<Robot.Taxes> taxes = new List<Robot.Taxes>();
                List<Robot.FileDetail> fileDetails = new List<Robot.FileDetail>();

                Robot.connect connect = new Robot.connect();
                double trm = connect.GetSDailyTRM(System.Convert.ToInt32(oRoutesFiles.BranchId), "COP");
                int SupplierID = 0;
                string SerieNumber = String.Empty;
                string TicketNumber = String.Empty;
                bool isAncilliary = false;
                string typeAncilliary = "N";
                int lineaTotal = 0;
                int LineaTax = 0;
                int linea = 1;

                PDDocument doc = null;
                doc = PDDocument.load(nombreArchivo);
                PDFTextStripper stripper = new PDFTextStripper();
                stripper.setSortByPosition(true);
                bool isConjunted = false;
                for (int i = 1; i <= doc.getNumberOfPages(); i++)
                {
                    fileDetail = new Robot.FileDetail();
                    itineraries = new List<Robot.Itinerary>();
                    stripper.setStartPage(i);
                    stripper.setEndPage(i);
                    String pag = stripper.getText(doc);
                    string[] lines = System.Text.RegularExpressions.Regex.Split(pag, "\r\n");
                    linea = 1;
                    payment = new Robot.Payment();


                    foreach (string line in lines)
                    {
                        try
                        {
                            if (line.Length > 2)
                            {

                                if (line.StartsWith("BOOKING REFERENCE"))
                                {
                                    string[] LinePNR = line.Split(':');
                                    String PNR = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                    _file.ServiceOrder = String.Empty;
                                    _file.OID = String.Empty;
                                    _file.Observation = String.Empty;
                                    _file.PNR = PNR;
                                    _file.DocStatus = 1;
                                    _file.AgencyBranchId = System.Convert.ToInt32(oRoutesFiles.BranchId);
                                    _file.CoinIATACode = "COP";
                                    _file.UserCode = "ROBOT_USER";
                                    _file.SalesTypeId = 1;
                                    _file.CustomerId = 0;
                                    _file.DestinationId = 0;
                                    _file.EmpAgentId = 0;
                                    _file.EmpSalesmanId = 0;
                                    _file.FileStateId = 1;
                                }

                                string acronimoAerolinea = string.Empty;

                                if (line.StartsWith("ORDER"))
                                {
                                    string[] LinePNR = line.Split(':');
                                    String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                    acronimoAerolinea = TKTLine.Substring(0, 2);
                                }

                                if (line.StartsWith("TICKETING NUMBER"))
                                {
                                    string[] LinePNR = line.Split(':');
                                    String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                    string Aerolinea = TKTLine.Substring(0, 3);
                                    SerieNumber = TKTLine.Substring(3, 4);
                                    TicketNumber = TKTLine.Substring(7, 6);

                                    SupplierID = connect.AD_LoadSupplierIataCode(Aerolinea, acronimoAerolinea);
                                    fileDetail.SupplierId = SupplierID;
                                    fileDetail.TMR = trm;
                                    fileDetail.AmadeusValidationValue = SerieNumber + "-" + TicketNumber;
                                    fileDetail.ReferenceValue = 0;
                                    fileDetail.CCostCenterId = 0;
                                    fileDetail.CEmyId = i;
                                    fileDetail.CReasonCodeId = 0;
                                    fileDetail.DestinationID = 0;
                                    fileDetail.PaymentModified = 0;
                                    fileDetail.PriceRefID = 1;
                                    fileDetail.ProductId = 0;
                                    fileDetail.ProductStateId = 2;
                                    fileDetail.ReferenceFareDIAN = 0;
                                    fileDetail.ReferenceValue = 0;
                                    fileDetail.TourCode = String.Empty;


                                }
                            }

                            if (line.StartsWith("PASSENGER NAME"))
                            {
                                string[] LinePNR = line.Split(':');
                                String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');

                                string separador = "MR";
                                if (line.Contains("MS")) separador = "MS";
                                if (line.Contains("MRS")) separador = "MRS";
                                if (line.Contains("INF")) separador = "INF";
                                if (line.Contains("ADT")) separador = "ADT";
                                if (line.Contains("CHD")) separador = "CHD";
                                if (line.Contains("MISS")) separador = "MISS";

                                string[] separatingStrings = { separador };

                                string[] PaxLine = TKTLine.Split(separatingStrings, System.StringSplitOptions.RemoveEmptyEntries);

                                if (PaxLine.Length > 0)
                                    fileDetail.PaxFirstName = PaxLine[0];
                                if (PaxLine.Length > 1)
                                    fileDetail.PaxLastName = PaxLine[1];
                                fileDetail.PaxType = separador;
                            }
                            if (line.StartsWith("TOTAL:"))
                            {
                                string[] LinePNR = line.Split(':');
                                String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                fileDetail.FareWithTaxes = Convert.ToDouble(TKTLine.Split(' ')[1]);
                                lineaTotal = linea;
                            }
                            if (line.StartsWith("EXCHANGE FARE:") || line.StartsWith("FARE:"))
                            {
                                string[] LinePNR = line.Split(':');
                                String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');
                                fileDetail.FareWithOutTaxes = Convert.ToDouble(TKTLine.Split(' ')[1]);
                            }
                            fileDetail.ForeignFare = trm == 0 ? 0 : fileDetail.FareWithTaxes / trm;

                            //Ancilliares
                            if (line.StartsWith("SERVICE DETAIL"))
                            {
                                isAncilliary = true;
                            }


                            if (line.StartsWith("SERVICE DETAIL"))
                            {
                                isAncilliary = true;
                            }

                            int indiceDocAncilliary = 0;
                            if (line.StartsWith("Flight number Origin Destination Concept Associated document"))
                            {
                                indiceDocAncilliary = line.IndexOf("Associated");
                            }





                            //Itineraries
                            if (line.StartsWith("LA"))
                            {
                                string[] LinePNR = line.Split(' ');
                                if (!isAncilliary)
                                {
                                    itinerary = new Robot.Itinerary();
                                    if (LinePNR.Length == 10)
                                    {
                                        itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[5] + ' ' + LinePNR[6]);
                                        itinerary.AirClass = "A";
                                        itinerary.AirClassiD = 0;
                                        itinerary.ArrivalAirportIataCode = LinePNR[2];
                                        itinerary.DepartureAirportIataCode = LinePNR[1];
                                        itinerary.DepartureDate = Convert.ToDateTime(LinePNR[3] + ' ' + LinePNR[4]);

                                        itinerary.FlightNumber = LinePNR[0];
                                        itinerary.Refund = 0;
                                        itinerary.DetailFileId = i;
                                    }
                                    else if (LinePNR.Length == 12)
                                    {
                                        if (LinePNR[7].Contains("/"))
                                        {
                                            itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[7] + ' ' + LinePNR[8]);
                                        }
                                        else if (LinePNR[5].Contains("/"))
                                        {
                                            itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[5] + ' ' + LinePNR[6]);
                                        }
                                        else if (LinePNR[6].Contains("/"))
                                        {
                                            itinerary.ArrivalDate = Convert.ToDateTime(LinePNR[6] + ' ' + LinePNR[7]);
                                        }

                                        itinerary.AirClass = "A";
                                        itinerary.AirClassiD = 0;
                                        itinerary.ArrivalAirportIataCode = LinePNR[2];
                                        itinerary.DepartureAirportIataCode = LinePNR[1];
                                        itinerary.DepartureDate = Convert.ToDateTime(LinePNR[3] + ' ' + LinePNR[4]);

                                        itinerary.FlightNumber = LinePNR[0];
                                        itinerary.Refund = 0;
                                        itinerary.DetailFileId = i;
                                    }
                                    itineraries.Add(itinerary);
                                    if (isConjunted)
                                    {
                                        fileDetail.EsElcomjugado = true;
                                    }
                                    if (fileDetail.ProductId != 4)
                                    {
                                        string Country = connect.SP_LOAD_AIRPORTS_FROM_LATAM(itinerary.DepartureAirportIataCode);
                                        if (Country != "CO")
                                            fileDetail.ProductId = 4;
                                        else
                                            fileDetail.ProductId = 3;

                                        Country = connect.SP_LOAD_AIRPORTS_FROM_LATAM(itinerary.ArrivalAirportIataCode);
                                        if (Country != "CO")
                                            fileDetail.ProductId = 4;
                                        else
                                            fileDetail.ProductId = 3;
                                    }
                                }
                                else
                                {

                                    itinerary = new Robot.Itinerary();

                                    itinerary.AirClass = LinePNR[LinePNR.Length - 1].Substring(3, 4) + "-" + LinePNR[LinePNR.Length - 1].Substring(7, 6);
                                    itinerary.AirClassiD = 0;
                                    itinerary.ArrivalAirportIataCode = LinePNR[2];
                                    itinerary.DepartureAirportIataCode = LinePNR[1];
                                    itinerary.FlightNumber = LinePNR[0];
                                    itinerary.ArrivalDate = DateTime.Now;
                                    itinerary.DepartureDate = DateTime.Now;
                                    itinerary.Refund = 0;
                                    itinerary.DetailFileId = i;
                                    itineraries.Add(itinerary);


                                    string Country = connect.SP_LOAD_AIRPORTS_FROM_LATAM(LinePNR[1]);
                                    if (Country != "CO")
                                        fileDetail.ProductId = 9990;
                                    else
                                        fileDetail.ProductId = 9991;
                                    Country = connect.SP_LOAD_AIRPORTS_FROM_LATAM(LinePNR[2]);
                                    if (Country != "CO")
                                        fileDetail.ProductId = 9990;
                                    else
                                        fileDetail.ProductId = 9991;
                                }

                            }


                            //Payments
                            if (line.StartsWith("PAYMENT METHOD:"))
                            {
                                string[] LinePNR = line.Split(':');
                                String TKTLine = LinePNR[1].TrimStart(' ').TrimEnd(' ');

                                if (TKTLine == "CASH")
                                {
                                    payment.Authorization = String.Empty;
                                    payment.PaymentCardId = 0;
                                    payment.PaymentMethodId = 2;
                                    payment.VoucherNumber = String.Empty;
                                }
                                else if (TKTLine == "CREDIT_CARD")
                                {
                                    payment.Authorization = "";
                                    payment.PaymentCardId = 0;
                                    payment.PaymentMethodId = 1;
                                    payment.VoucherNumber = String.Empty;
                                }
                                payment.Value = 0;
                                payment.FileDetailId = i;
                                payments.Add(payment);


                            }
                            linea++;
                        }

                        catch (Exception ex)
                        {
                            string a = line;
                        }
                    }

                    fileDetails.Add(fileDetail);

                    linea = 0;
                    foreach (string line in lines)
                    {
                        if (line.StartsWith("TOTAL:"))
                        {
                            lineaTotal = linea;
                        }
                        if (line.StartsWith("TAX:"))
                        {
                            LineaTax = linea;
                        }
                        linea++;
                    }
                    int indice = 0;
                    double totalTaxesZZ = 0;
                    int countTaxesT = lineaTotal - LineaTax - 1;
                    int countTaxes = 1;
                    //Taxes
                    for (indice = LineaTax + 1; indice <= lineaTotal - 1; indice++)
                    {
                        tax = new Robot.Taxes();
                        string taxCode = lines[indice].Split(' ')[0].Split(':')[0];
                        double taxvalue = Convert.ToDouble(lines[indice].Split(' ')[2]);
                        if (connect.SP_LOADTAXCODE(taxCode) == "ZZ")
                        {
                            totalTaxesZZ += Convert.ToDouble(taxvalue);
                        }
                        else
                        {
                            tax.TAXCODE = taxCode;
                            tax.VALUE = taxvalue;
                            tax.Base = 0;
                            tax.FileDetailId = i;
                            taxes.Add(tax);
                        }
                        if (totalTaxesZZ > 0 && countTaxes == countTaxesT)
                        {
                            tax.TAXCODE = "ZZ";
                            tax.VALUE = totalTaxesZZ;
                            tax.Base = 0;
                            tax.FileDetailId = i;
                            taxes.Add(tax);
                        }

                        countTaxes++;

                    }

                    if (itineraries.Count > 4 && !fileDetail.EsElcomjugado)
                    {
                        isConjunted = true;
                        fileDetail.EstaEnConjuncion = true;
                        itineraries.RemoveRange(4, itineraries.Count - 4);
                    }
                    else
                    {
                        isConjunted = false;
                    }
                    if (fileDetail.EsElcomjugado)
                    {
                        itineraries.RemoveRange(0, 4);
                    }

                    fileDetail.Itinerary = itineraries;
                }

                connect.File = _file;
                int fileID = connect.AD_InsertFile();

                foreach (Robot.FileDetail fDetail in fileDetails)
                {
                    fDetail.FileId = fileID;
                    if (fDetail.EsElcomjugado)
                    {
                        fDetail.FareWithOutTaxes = 0;
                        fDetail.FareWithTaxes = 0;
                    }


                    connect.FileDetail = fDetail;
                    int filedetailid = connect.SP_INS_FILEDETAIL();

                    tickets.SupplierId = fDetail.SupplierId;
                    tickets.IsChecked = 0;
                    //Ticket
                    if (!fDetail.EsElcomjugado)
                    {
                        tickets.IsConjunted = 0;
                    }
                    else
                    {
                        tickets.IsConjunted = 1;
                    }


                    tickets.IsElectronic = 1;
                    tickets.SerieNumber = fDetail.AmadeusValidationValue.Split('-')[0];
                    tickets.TicketNumber = fDetail.AmadeusValidationValue.Split('-')[1];
                    tickets.SpecialStock = -1;
                    tickets.FileDetailId = filedetailid;
                    connect.Ticket = tickets;
                    connect.SP_INS_TICKET();

                    if (fDetail.EsElcomjugado)
                    {
                        int ticketNumber = Convert.ToInt32(fDetail.AmadeusValidationValue.Split('-')[1]) - 1;
                        string ticketCon = fDetail.AmadeusValidationValue.Split('-')[0].ToString() + ticketNumber.ToString();
                        connect.AD_InsertCheckedTicket(filedetailid, ticketCon);
                    }
                    foreach (Robot.Itinerary itinerario in fDetail.Itinerary)
                    {
                        if (itinerario.DetailFileId == fDetail.CEmyId)
                        {
                            itinerario.DetailFileId = filedetailid;
                            connect.Itinerary = itinerario;
                            connect.SP_INS_FILE_ITINERARY();
                        }
                    }


                    List<Robot.Taxes> taxas = new List<Robot.Taxes>();
                    if (!fDetail.EsElcomjugado)
                    {
                        foreach (Robot.Taxes taxa in taxes)
                        {
                            if (taxa.FileDetailId == fDetail.CEmyId)
                            {
                                taxa.Base = fDetail.FareWithOutTaxes;
                                taxa.FileDetailId = filedetailid;
                                connect.Ttaxes = taxa;
                                connect.AD_InsetFIle_Taxes();
                            }
                        }
                    }

                    if (!fDetail.EsElcomjugado)
                    {
                        foreach (Robot.Payment paymentA in payments)
                        {
                            if (paymentA.FileDetailId == fDetail.CEmyId)
                            {
                                paymentA.FileDetailId = filedetailid;
                                paymentA.Value = fDetail.FareWithTaxes;
                                connect.Payment = paymentA;
                                connect.SP_INS_PAYMENT();
                            }
                        }
                    }
                }



                Robot.FAIssues fAIssues;
                fAIssues = new Robot.FAIssues();
                fAIssues.FileID = fileID;
                fAIssues.FAIssueXDocumentID = 1;
                connect.FAIssues = fAIssues;
                connect.Sp_InsertIssuesxDocument();

                fAIssues = new Robot.FAIssues();
                fAIssues.FileID = fileID;
                fAIssues.FAIssueXDocumentID = 2;
                connect.FAIssues = fAIssues;
                connect.Sp_InsertIssuesxDocument();

                if (trm == 0)
                {
                    fAIssues = new Robot.FAIssues();
                    fAIssues.FileID = fileID;
                    fAIssues.FAIssueXDocumentID = 19;
                    connect.FAIssues = fAIssues;
                    connect.Sp_InsertIssuesxDocument();
                }

                connect.AD_InsertDocumentTrace(fileID);

                Robot.Log log = new Robot.Log();
                log.IsIMR = 0;
                log.StateID = 2;
                log.ErrorDescription = "Expediente generado";
                log.Filename = nombreArchivo;
                log.File_ID = fileID;
                log.GDSID = "6";
                log.GDSSign = String.Empty;
                log.PNR = _file.PNR;
                log.UploadDate = DateTime.Now;

                connect.LogFA = log;
                connect.SP_SAVE_AUTOMATIC_DOCUMENT_LOG();

            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
