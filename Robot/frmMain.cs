using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using System.IO;
using AmadeusLATAM.MBO.AutomatedDocuments.Reader;
using AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using AmadeusLATAM.MBO.AutomatedDocuments.InternalSource.InternalSourceReader;
using SabreUIR_IntegraReader;
using AmadeusLATAM.MBO.AutomatedDocuments.AuditLog;
using AmadeusLATAM.MBO.AutomatedDocuments.KIU.KIUReader;
using System.Xml.Linq;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities;
using System.Configuration;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using System.Security.Permissions;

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
                                        //if (!isVenezuela)
                                        //{
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sDecimal", ".");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sCurrency", "$");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("iCountry", "57");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sThousand", ",");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonDecimalSep", ".");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonThousandSep", ",");
                                        //    rm.InsertModifyRegionalConfigLog(oldConfig + "/Dec:'.';Curr:'$';Cntry:'57';Mls:',';MonDec:'.';MonMls:',';LstSepa:';'");
                                        //}
                                        //else { 
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sDecimal", ",");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sCurrency", "Bs. F.");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("iCountry", "58");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sThousand", ".");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonDecimalSep", ",");
                                        //    Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sMonThousandSep", ".");
                                        //    rm.InsertModifyRegionalConfigLog(oldConfig + "/Dec:',';Curr:'Bs. F.';Cntry:'58';Mls:'.';MonDec:',';MonMls:'.';LstSepa:';'");
                                        //}

                                        //Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true).SetValue("sList", ";");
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

                                    File.Copy(oFile.FullName, FileToCharge, true);
                                }
                                File.Delete(oFile.FullName);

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

                                    //Aca Iria lo de Ve 
                                    //GDSId = 2;
                                    //oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);
                                    //FileProcess = oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;
                                    //FileFail = oRoutesFiles.PathFailProcess[1] + "\\" + OriginalFile;
                                    //oUtilities.ERecord = ProcessSabreFiles(FileToCharge);
                                    //sXML = _XmlResult;

                                    //FileProcess = FileToCharge;//oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;
                                    //FileFail = oRoutesFiles.PathFailProcess[1] + "\\" + OriginalFile;


                                    //    ReadUIRVE = new UIR_ReaderVE();
                                    //    ReadUIRVE.oRoutesFiles = oRoutesFiles;
                                    //    ReadUIRVE.PathApp = Application.StartupPath;
                                    //    ReadUIRVE.DirFil = Path.Combine(dirAIRFile.FullName, "Tmp");
                                    //    if (!Directory.Exists(oRoutesFiles.PathOkProcess[1]))
                                    //        Directory.CreateDirectory(oRoutesFiles.PathOkProcess[1]);

                                    //    ReadUIRVE.DirCopy = FileProcess;//oRoutesFiles.PathOkProcess[1];
                                    //    FileCheck _oFile = oUtilities.ReadInitialVars(_XmlResult);
                                    //    ReadUIRVE.oUtilities = oUtilities;
                                    //    ReadUIRVE.LoadConfg(_oFile);
                                    //    ReadUIRVE.LoadSabreUIR();
                                    //    oUtilities = ReadUIRVE.oUtilities;
                                    //    FileProcess = oRoutesFiles.PathOkProcess[1] + "\\" + OriginalFile;
                                    //    ProcessOK = true;

                                    break;
                                case ".XML": //KIU [Venezuela]
                                    if (OriginalFile.Contains("KIU_BOX_Issue"))
                                    {
                                        GDSId = 6;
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
                                                    if (File.Exists(FileToCharge))
                                                    {
                                                        try
                                                        {
                                                            FileInfo file = new FileInfo(FileToCharge);
                                                            long valor = file.Length;
                                                            if (valor > 0)
                                                            {
                                                                System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                                                File.Copy(FileToCharge, FileProcess, true);
                                                            }
                                                            File.Delete(FileToCharge);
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
                                            {
                                                oUtilities.SaveValidationLog(OriginalFile, oUtilities.PNR, GDSId, sXML, oUtilities.DocState, oUtilities.IsIMR, oUtilities.Obsrv, oUtilities.FileID, oUtilities.GDSSign);

                                            }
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
                                    //InitializeTimer();
                                }

                                try
                                {
                                    if (File.Exists(FileToCharge))
                                    {
                                        try
                                        {
                                            FileInfo file = new FileInfo(FileToCharge);
                                            long valor = file.Length;
                                            if (valor > 0)
                                            {
                                                System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                                File.Copy(FileToCharge, FileProcess, true);
                                            }
                                            File.Delete(FileToCharge);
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
                            if (File.Exists(FileToCharge))
                            {
                                try
                                {
                                    FileInfo file = new FileInfo(FileToCharge);
                                    long valor = file.Length;
                                    if (valor > 0)
                                    {
                                        System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                        File.Copy(FileToCharge, FileProcess, true);
                                    }
                                    File.Delete(FileToCharge);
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
                                if (File.Exists(FileToCharge))
                                {
                                    try
                                    {
                                        FileInfo file = new FileInfo(FileToCharge);
                                        long valor = file.Length;
                                        if (valor > 0)
                                        {
                                            System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                            File.Copy(FileToCharge, FileProcess, true);
                                        }
                                        File.Delete(FileToCharge);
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
                        if (File.Exists(FileToCharge))
                        {
                            try
                            {
                                FileInfo file = new FileInfo(FileToCharge);
                                long valor = file.Length;
                                if (valor > 0)
                                {
                                    System.Security.Permissions.FileIOPermission f2 = new FileIOPermission(FileIOPermissionAccess.AllAccess, FileToCharge);
                                    File.Copy(FileToCharge, FileProcess, true);
                                }
                                File.Delete(FileToCharge);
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

        //private void cerrar()
        //{
        //    AmadeusLATAM.MBO.AutomatedDocuments.Email.SendEmail objSendMail = new SendEmail();
        //    objSendMail.Send(this.Invoiceid);
        //    objSendMail = null;

        //}
    }
}
