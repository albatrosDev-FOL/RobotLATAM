using AmadeusLATAM.MBO.AutomatedDocuments.Common;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using AmadeusLATAM.MBO.AutomatedDocuments.Invoice;
using AmadeusLATAM.MBO.Model;
using AmadeusLATAM.MBO.Printing;
using DB_Component_V2.DataBaseCompV2;
using IntegraUtil;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Utilities
{
    public class Utilities
    {
        #region variables
        private int _DocState = 3;
        private int price = 0;
        private int _FileID = 0;
        private string _Obsrv = string.Empty;
        private Decimal TodayTRM = new Decimal();
        private Decimal TKTVoidTRM = new Decimal();
        private string _GDSSign = string.Empty;
        private bool rizesComplete = true;
        private int _GenerateRef = 0;
        private int _VrsAlk = 0;
        private bool microservicio = true;
        private Decimal cashvalue = new Decimal();
        private string strErrorDescription = "";
        private string strErrorDescriptionRM = "";
        private XmlDocument xmlDoc = new XmlDocument();
        private int _CustomerType = 0;
        private int _CustomerThirdpartyId = 0;
        private bool _IsCCAct = false;
        private bool _IsIdEmpAct = false;
        private bool _isTRAct = false;
        private bool _IsSOAct = false;
        private RecordManagement RM_DAL = new RecordManagement();
        private RoutesFiles oRoutesFiles;
        private Record _eRecord;
        private string _PNR;
        private bool _IsIMR;
        private int _GDSId;
        private int _Aud_TransacType;
        private string FormatoRM;
        private DataSet CompanyData;
        private DataSet ClosingDate;
        private DataSet InvoiceClosingDate;
        public int SubproductFee;
        public int SubproductMarkup;
        public int SubproductFeeEx;
        public int SubproductDiscount;
        public int SubproductExtras;
        public int SubproductHotelN;
        public int SubproductHotelI;
        public int SubproductTA;
        private Decimal FeeFare;
        private Decimal FeeFareWithTaxex;
        private string FeePassenger;
        private string FeeTypePassenger;
        private string FeeAVC;

        private Decimal DiscountFare;
        private Decimal DiscountFareWithTaxex;
        private string DiscountPassenger;
        private string DiscountTypePassenger;
        private string DiscountAVC;


        private Decimal MkpFare;
        private Decimal MkpFareWithTaxex;
        private string MkpPassenger;
        private string MkpTypePassenger;
        private string MkpAVC;
        private Decimal Price;
        private byte[] PDFFile;
        private byte[] PDFFileNote;
        private string IdPritingInvoice;
        private bool _H_TC_Owner;
        private bool rc { get; set; }

        private int PaymentRc { get; set; }

        private bool hasTA { get; set; }

        private bool hasFEE { get; set; }

        private bool hasIvaTA { get; set; }

        private bool hasIvaFEE { get; set; }


        private bool hasFSC { get; set; }

        private bool hasIvaFSC { get; set; }




        private bool invoice { get; set; }

        public Collection ObjParameters;

        #endregion

        #region Propiedades
        public int Aud_TransacType
        {
            get
            {
                return this._Aud_TransacType;
            }
            set
            {
                this._Aud_TransacType = value;
            }
        }

        public int VrsAlk
        {
            get
            {
                return this._VrsAlk;
            }
            set
            {
                this._VrsAlk = value;
            }
        }

        public int GenerateRef
        {
            get
            {
                return this._GenerateRef;
            }
            set
            {
                this._GenerateRef = value;
            }
        }

        public int CustomerType
        {
            get
            {
                return this._CustomerType;
            }
            set
            {
                this._CustomerType = value;
            }
        }

        public int CustomerThirdpartyId
        {
            get
            {
                return this._CustomerThirdpartyId;
            }
            set
            {
                this._CustomerThirdpartyId = value;
            }
        }

        public bool IsCCAct
        {
            get
            {
                return this._IsCCAct;
            }
            set
            {
                this._IsCCAct = value;
            }
        }

        public bool IsIdEmpAct
        {
            get
            {
                return this._IsIdEmpAct;
            }
            set
            {
                this._IsIdEmpAct = value;
            }
        }

        public bool IsTRAct
        {
            get
            {
                return this._isTRAct;
            }
            set
            {
                this._isTRAct = value;
            }
        }

        public bool IsSOAct
        {
            get
            {
                return this._IsSOAct;
            }
            set
            {
                this._IsSOAct = value;
            }
        }

        public string GDSSign
        {
            get
            {
                return this._GDSSign;
            }
            set
            {
                this._GDSSign = value;
            }
        }

        public string Obsrv
        {
            get
            {
                return this._Obsrv;
            }
            set
            {
                this._Obsrv = value;
            }
        }

        public int FileID
        {
            get
            {
                return this._FileID;
            }
            set
            {
                this._FileID = value;
            }
        }

        public int GDSId
        {
            get
            {
                return this._GDSId;
            }
            set
            {
                this._GDSId = value;
            }
        }

        public bool IsIMR
        {
            get
            {
                return this._IsIMR;
            }
            set
            {
                this._IsIMR = value;
            }
        }

        public int DocState
        {
            get
            {
                return this._DocState;
            }
            set
            {
                this._DocState = value;
            }
        }

        public string PNR
        {
            get
            {
                return this._PNR;
            }
            set
            {
                this._PNR = value;
            }
        }

        public Record ERecord
        {
            get
            {
                return this._eRecord;
            }
            set
            {
                this._eRecord = value;
            }
        }

        #endregion
        public bool H_TC_Owner { get => _H_TC_Owner; set => _H_TC_Owner = value; }

        public bool saveConfiguration(string serverName, string user, string pwd, string sAir, string sOK, string SFail, string sPath, string Branch, bool Notifications, string sUIR, string sUIROK, string SUIRFail, string sKIU, string sKIUOK, string SKIUFail, bool IsSabre, string Country, string sXML, string sXMLOK, string SXMLFail)
        {
            XmlTextWriter xmlTextWriter = (XmlTextWriter)null;
            bool flag = true;
            try
            {
                string text = "Data Source=" + serverName + ";Initial Catalog=BackOffice;User ID=" + user + ";PWD=" + pwd + ";";
                xmlTextWriter = new XmlTextWriter(sPath + "\\ConfXmlFile.xml", (Encoding)null);
                xmlTextWriter.WriteStartDocument();
                xmlTextWriter.WriteComment("This is a configuration file for read AIR & IMR Application, please don't remove or add any items");
                xmlTextWriter.WriteComment("ConfXmlFile.xml in root dir");
                xmlTextWriter.WriteStartElement("ReadAIR");
                xmlTextWriter.WriteStartElement("ConnStringInfo", "");
                xmlTextWriter.WriteStartAttribute("connString", "");
                xmlTextWriter.WriteString(text);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathAIRInfo", "");
                xmlTextWriter.WriteStartAttribute("PathAIRFile", "");
                xmlTextWriter.WriteString(sAir);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathAIROkInfo", "");
                xmlTextWriter.WriteStartAttribute("PathAIROkFile", "");
                xmlTextWriter.WriteString(sOK);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathAIRNoInfo", "");
                xmlTextWriter.WriteStartAttribute("PathAIRNoFile", "");
                xmlTextWriter.WriteString(SFail);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathUIRInfo", "");
                xmlTextWriter.WriteStartAttribute("PathUIRFile", "");
                xmlTextWriter.WriteString(sUIR);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathUIROkInfo", "");
                xmlTextWriter.WriteStartAttribute("PathUIROkFile", "");
                xmlTextWriter.WriteString(sUIROK);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathUIRNoInfo", "");
                xmlTextWriter.WriteStartAttribute("PathUIRNoFile", "");
                xmlTextWriter.WriteString(SUIRFail);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathKIUInfo", "");
                xmlTextWriter.WriteStartAttribute("PathKIUFile", "");
                xmlTextWriter.WriteString(sKIU);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathKIUOkInfo", "");
                xmlTextWriter.WriteStartAttribute("PathKIUOkFile", "");
                xmlTextWriter.WriteString(sKIUOK);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathKIUNoInfo", "");
                xmlTextWriter.WriteStartAttribute("PathKIUNoFile", "");
                xmlTextWriter.WriteString(sKIUOK);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathXMLInfo", "");
                xmlTextWriter.WriteStartAttribute("PathXMLFile", "");
                xmlTextWriter.WriteString(sXML);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathXMLOkInfo", "");
                xmlTextWriter.WriteStartAttribute("PathXMLOkFile", "");
                xmlTextWriter.WriteString(sXMLOK);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("PathXMLNoInfo", "");
                xmlTextWriter.WriteStartAttribute("PathXMLNoFile", "");
                xmlTextWriter.WriteString(sXMLOK);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("IsSabreProcess", "");
                xmlTextWriter.WriteStartAttribute("value", "");
                xmlTextWriter.WriteString(IsSabre ? "true" : "false");
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("BranchInfo", "");
                xmlTextWriter.WriteStartAttribute("BranchId", "");
                xmlTextWriter.WriteString(Branch);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("ShowNotifications", "");
                xmlTextWriter.WriteStartAttribute("value", "");
                xmlTextWriter.WriteString(Notifications ? "true" : "false");
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement(nameof(Country), "");
                xmlTextWriter.WriteStartAttribute(nameof(Country), "");
                xmlTextWriter.WriteString(Country);
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteStartElement("VrsAlk", "");
                xmlTextWriter.WriteStartAttribute("VrsAlk", "");
                xmlTextWriter.WriteString("1");
                xmlTextWriter.WriteEndAttribute();
                xmlTextWriter.WriteEndElement();
                xmlTextWriter.WriteEndDocument();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (xmlTextWriter != null)
                    xmlTextWriter.Close();
            }
            return flag;
        }

        public RoutesFiles LoadXML(string sPath)
        {
            string empty = string.Empty;
            this.oRoutesFiles = new RoutesFiles();
            this.oRoutesFiles.PathAir = new List<string>();
            this.oRoutesFiles.PathOkProcess = new List<string>();
            this.oRoutesFiles.PathFailProcess = new List<string>();
            try
            {
                string str = sPath + "\\ConfXmlFile.xml";
                if (File.Exists(str))
                {
                    XmlTextReader xmlTextReader = new XmlTextReader(str);
                    xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
                    while (xmlTextReader.Read())
                    {
                        if (xmlTextReader.NodeType == XmlNodeType.Element)
                        {
                            switch (xmlTextReader.LocalName)
                            {
                                case "BranchInfo":
                                    this.oRoutesFiles.BranchId = xmlTextReader.MoveToAttribute("BranchId") ? Convert.ToInt32(xmlTextReader.Value) : 0;
                                    break;
                                case "ConnStringInfo":
                                    this.oRoutesFiles.connString = xmlTextReader.MoveToAttribute("connString") ? xmlTextReader.Value : "";
                                    this.oRoutesFiles.SQLserver = this.oRoutesFiles.connString.Substring(12, this.oRoutesFiles.connString.IndexOf("Initial Catalog") - 13);
                                    this.oRoutesFiles.SQLuser = this.oRoutesFiles.connString.Substring(this.oRoutesFiles.connString.IndexOf("ID=") + 3, this.oRoutesFiles.connString.IndexOf("PWD") - (this.oRoutesFiles.connString.IndexOf("ID=") + 4));
                                    this.oRoutesFiles.SQLPassword = this.oRoutesFiles.connString.Substring(this.oRoutesFiles.connString.IndexOf("PWD=") + 4, this.oRoutesFiles.connString.LastIndexOf(";") - (this.oRoutesFiles.connString.IndexOf("PWD=") + 4));
                                    break;
                                case "Country":
                                    this.oRoutesFiles.Country = xmlTextReader.MoveToAttribute("Country") ? xmlTextReader.Value : string.Empty;
                                    break;
                                case "IsSabreProcess":
                                    this.oRoutesFiles.IsSabreProc = !xmlTextReader.MoveToAttribute("value") || Convert.ToBoolean(xmlTextReader.Value);
                                    break;
                                case "PathAIRInfo":
                                    this.oRoutesFiles.PathAir.Add(xmlTextReader.MoveToAttribute("PathAIRFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathAIRNoInfo":
                                    this.oRoutesFiles.PathFailProcess.Add(xmlTextReader.MoveToAttribute("PathAIRNoFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathAIROkInfo":
                                    this.oRoutesFiles.PathOkProcess.Add(xmlTextReader.MoveToAttribute("PathAIROkFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathKIUInfo":
                                    this.oRoutesFiles.PathAir.Add(xmlTextReader.MoveToAttribute("PathKIUFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathKIUNoInfo":
                                    this.oRoutesFiles.PathFailProcess.Add(xmlTextReader.MoveToAttribute("PathKIUNoFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathKIUOkInfo":
                                    this.oRoutesFiles.PathOkProcess.Add(xmlTextReader.MoveToAttribute("PathKIUOkFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathUIRInfo":
                                    this.oRoutesFiles.PathAir.Add(xmlTextReader.MoveToAttribute("PathUIRFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathUIRNoInfo":
                                    this.oRoutesFiles.PathFailProcess.Add(xmlTextReader.MoveToAttribute("PathUIRNoFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathUIROkInfo":
                                    this.oRoutesFiles.PathOkProcess.Add(xmlTextReader.MoveToAttribute("PathUIROkFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathXMLInfo":
                                    this.oRoutesFiles.PathAir.Add(xmlTextReader.MoveToAttribute("PathXMLFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathXMLNoInfo":
                                    this.oRoutesFiles.PathFailProcess.Add(xmlTextReader.MoveToAttribute("PathXMLNoFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathXMLOkInfo":
                                    this.oRoutesFiles.PathOkProcess.Add(xmlTextReader.MoveToAttribute("PathXMLOkFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathLATAMInfo":
                                    this.oRoutesFiles.PathAir.Add(xmlTextReader.MoveToAttribute("PathLATAMFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathLATAMOkInfo":
                                    this.oRoutesFiles.PathOkProcess.Add(xmlTextReader.MoveToAttribute("PathLATAMOkFile") ? xmlTextReader.Value : "");
                                    break;
                                case "PathLATAMNoInfo":
                                    this.oRoutesFiles.PathFailProcess.Add(xmlTextReader.MoveToAttribute("PathLATAMNoFile") ? xmlTextReader.Value : "");
                                    break;

                                case "ShowNotifications":
                                    this.oRoutesFiles.ShowNotifications = !xmlTextReader.MoveToAttribute("value") || Convert.ToBoolean(xmlTextReader.Value);
                                    break;
                                case "VrsAlk":
                                    this.oRoutesFiles.VrsAlk = xmlTextReader.MoveToAttribute("VrsAlk") ? Convert.ToInt32(xmlTextReader.Value) : 0;
                                    break;
                            }
                        }
                    }
                    xmlTextReader.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return this.oRoutesFiles;
        }

        public bool SaveFile(string sXML, string connString)
        {
            RecordManagement recordManagement = new RecordManagement();
            LogManagement logManagement = new LogManagement();
            try
            {
                Record record1 = new Record();
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(sXML);
                Record record2 = (Record)ObjectDeserialization.DeserializeStringToObject(xmlDocument, record1.GetType());
                try
                {
                    return recordManagement.SaveAllBooking(record2);
                }
                catch (Exception ex)
                {
                    logManagement.SaveLog(record2, ex.ToString(), 1);
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region SABRE

        //DEICY: METODO PARA CREAR LA FACTURA DE SABRE SE TRAEN LOS DATOS DESDE LA CLASE UIR_Reader DEL MÉTODO InsertFIle
        public bool FileSaveSabre(FileCheck oSaveFile, out string mensaje)
        {
            bool facturado = false;
            mensaje = null;

            if (oSaveFile == null)
            {
                mensaje = "No es posible generar factura por falta de datos. ";
                return facturado;
            }

            if (oSaveFile.FileId <= 0 || string.IsNullOrEmpty(oSaveFile.RM_DocNum) || string.IsNullOrEmpty(oSaveFile.RM_DocType))
            {
                mensaje = "No es posible generar factura, faltan Id o DocNum o DocType. ";
                return facturado;
            }

            #region Descuento y TA

            //CREAR REGISTRO TA PARA SABRE EN LA FACTURA SE CREA ANTES DE QUE VAYA A CREAR LA FACTURA Y ANTES VALIDE SI NO ESTA FACTURADO
            if (GenerateRef == 0 || GenerateRef == 3)
            {
                decimal fee = oSaveFile.RM_Fee;
                decimal ivaFee = oSaveFile.RM_IvaFee;

                List<FileDetailsCheck> FDL = new List<FileDetailsCheck>();
                TaFeeCalc.ClsTAFee TAFee = new TaFeeCalc.ClsTAFee();
                TAFee.RM_DAL_P = RM_DAL;
                TAFee.IsDA = true;

                if (fee == 0 && ivaFee == 0)
                {
                    foreach (FileDetailsCheck itemFileDetail in oSaveFile.FileDetails)
                    {
                        if (!itemFileDetail.IsAir)
                        {
                            FileDetailsCheck FD;
                            TAFee.FileDetailID = itemFileDetail.FileDetailId;
                            TAFee.UdlFileName = "BackOffice.udl";
                            TAFee.Process();

                            //Validates TA
                            if (TAFee.Ta && TAFee.IDTa == 0)
                            {
                                _Obsrv += "TA ó Fee no configurados correctamente.";
                                //IsTAFeeOK = false;
                                //break;
                            }
                            else if (TAFee.IDTa != 0)
                            {
                                FD = new FileDetailsCheck();
                                FD.FileDetailId = TAFee.IDTa;
                                FDL.Add(FD);
                            }

                            //Validates Fee
                            if (TAFee.Fee && TAFee.IDFee == 0)
                            {
                                _Obsrv += "TA ó Fee no configurados correctamente.";
                                //IsTAFeeOK = false;
                                //break;
                            }
                            else if (TAFee.IDFee != 0)
                            {
                                FD = new FileDetailsCheck();
                                FD.FileDetailId = TAFee.IDFee;
                                FDL.Add(FD);
                            }
                        }

                        else
                        {
                            int intSubProductType = Convert.ToInt32(RM_DAL.LoadProductType(itemFileDetail.SubProductId));
                            if (intSubProductType == 1 || intSubProductType == 7)//Ticket
                            {
                                FileDetailsCheck FD;
                                TAFee.FileDetailID = itemFileDetail.FileDetailId;
                                TAFee.UdlFileName = "BackOffice.udl";
                                TAFee.Process();

                                //Validates TA
                                if (TAFee.Ta && TAFee.IDTa == 0)
                                {
                                    _Obsrv = "TA ó Fee no configurados correctamente.";
                                    //IsTAFeeOK = false;
                                    //break;
                                }
                                else if (TAFee.IDTa != 0)
                                {
                                    FD = new FileDetailsCheck();
                                    FD.FileDetailId = TAFee.IDTa;
                                    FDL.Add(FD);
                                }

                                //Validates Fee
                                if (TAFee.Fee && TAFee.IDFee == 0)
                                {
                                    _Obsrv = "TA ó Fee no configurados correctamente.";
                                    //IsTAFeeOK = false;
                                    //break;
                                }
                                else if (TAFee.IDFee != 0)
                                {
                                    FD = new FileDetailsCheck();
                                    FD.FileDetailId = TAFee.IDFee;
                                    FDL.Add(FD);
                                }
                            }
                        }

                    }
                }

                GenerarDescuento(ref oSaveFile, out mensaje);
            }

            #endregion

            if (GenerateRef == 3)
            {
                if (documentoTipoFactura(oSaveFile, out mensaje))
                {
                    facturado = true;
                }
            }

            return facturado;
        }

        public void GuardarFEEANDIVAFEE(FileCheck oSaveFile)
        {

            bool FEE_;

            FEE_ = false;
            List<FileDetailsCheck> FDL = new List<FileDetailsCheck>();

            List<Remark> rmSabre = new List<Remark>();

            if (oSaveFile.RM_Ta > 0)
            {
                rmSabre.Add(new Remark { Id = 1, RemarkText = "RM*TA/" + oSaveFile.RM_Ta.ToString() });
                //GuardarFEEANDIVAFEE(oSaveFile);
            }

            if (oSaveFile.RM_IvaTa > 0)
            {
                rmSabre.Add(new Remark { Id = 1, RemarkText = "RM*IVATA/" + oSaveFile.RM_IvaTa.ToString() });
                //GuardarFEEANDIVAFEE(oSaveFile);
            }

            if (oSaveFile.RM_Fee > 0)
            {
                rmSabre.Add(new Remark { Id = 1, RemarkText = "RM*FEE/" + oSaveFile.RM_Fee.ToString() });
                //GuardarFEEANDIVAFEE(oSaveFile);
            }

            if (oSaveFile.RM_IvaFee > 0)
            {
                rmSabre.Add(new Remark { Id = 1, RemarkText = "RM*IVAFEE/" + oSaveFile.RM_IvaFee.ToString() });
                //GuardarFEEANDIVAFEE(oSaveFile);
            }

            if (OnlineAgency_TA_FEE(2, rmSabre)) /*&& hasFEE*//*) && (rmSabre.Count <= 1))*/
            // if (oSaveFile.isWebAir && OnlineAgency_TA_FEE(2, ERecord.Passengers[0].Remarks) && hasFEE)
            {
                FEE_ = true;
                FileDetailsCheck FileDetailsFEE = new FileDetailsCheck();
                FileDetailsFEE.AmadeusValidationValue = "FEE.";

                DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                if (CC.Rows.Count > 0)
                    FileDetailsFEE.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                else
                    FileDetailsFEE.CCostCenterId = 0;

                //FileDetailsFEE.CEmyId = EmploID;

                DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                if (RC.Rows.Count > 0)
                    FileDetailsFEE.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                else
                    FileDetailsFEE.CReasoncodeId = 0;

                if (FileDetailsFEE.PriceRefID == null)
                    FileDetailsFEE.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");


                FileDetailsFEE.Fare = (oSaveFile.RM_Fee == null ? 0 : oSaveFile.RM_Fee);
                FileDetailsFEE.FareWithTaxes = (oSaveFile.RM_Fee == null ? 0 : oSaveFile.RM_Fee) + (hasIvaFEE ? (oSaveFile.RM_IvaFee == null ? 0 : oSaveFile.RM_IvaFee) : 0);
                FileDetailsFEE.ForeignFare = 0;
                FileDetailsFEE.isVenezuela = false;
                FileDetailsFEE.PaxFirstName = (oSaveFile.FileDetails[0].PaxFirstName);
                FileDetailsFEE.PaxLastName = (oSaveFile.FileDetails[0].PaxFirstName);
                FileDetailsFEE.PaxType = (oSaveFile.FileDetails[0].PaxType);
                FileDetailsFEE.PaymentModified = false;
                FileDetailsFEE.ProductId = GetProductID_TA_FEE_Online(2);
                FileDetailsFEE.ProductStateId = 2;
                FileDetailsFEE.ReferenceValue = oSaveFile.RM_ReferenceValue;
                FileDetailsFEE.SupplierId = GetAgencyAsSupplierID();
                FileDetailsFEE.TourCode = "";


                FileDetailsFEE.FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetailsFEE, oSaveFile));

                //_INSERTAR UN FileDetailId POR Ta
                //    iNSERTAR FileTaxes
                if (hasIvaFEE)
                {
                    FileTaxes ft = new FileTaxes();
                    ft.Base = oSaveFile.RM_Fee;
                    ft.FileDetailId = FileDetailsFEE.FileDetailId;
                    ft.TaxCode = GetTaxCodeTAorFEEOnline(2);
                    ft.Value = oSaveFile.RM_IvaFee.ToString();

                    RM_DAL.InsertFileTaxesData(ft);
                }

                // INSERTAR Payments
                Payments Pay = new Payments();
                int fp = 0;

                fp = oSaveFile.LstPayments[0].PaymentTypeId;

                if (fp != 1)
                {
                    fp = 2;
                }


                if (fp == 2 || fp == 3 || fp == 4)
                {
                    Pay.FileDetailId = FileDetailsFEE.FileDetailId;
                    Pay.Value = FileDetailsFEE.FareWithTaxes;
                    Pay.PaymentTypeId = fp;
                    Pay.CardId = 0;
                }
                else
                {
                    var objTarjeta = GetTarjeta(oSaveFile.CustomerId, oSaveFile.FileId).Tables[0];

                    Pay.CardId = objTarjeta.Rows[0].Field<Int32>("ID");
                    Pay.CardNumber = objTarjeta.Rows[0].Field<string>("Number");
                    Pay.ExpirationDate = objTarjeta.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                    Pay.Value = FileDetailsFEE.FareWithTaxes;
                    Pay.FileDetailId = FileDetailsFEE.FileDetailId;
                    Pay.PaymentTypeId = 1
                        ;
                    Pay.ApprovalNumber = string.Empty;
                }

                RM_DAL.InsertPaymentData(Pay);
                //FileDetailsCheck FD;
                //FD = new FileDetailsCheck();
                //FD = FileDetailsFEE;
                //FDL.Add(FD);
            }
        }

        public void GenerarDescuento(ref FileCheck oSaveFile, out string mensaje)
        {
            //METODO PARA CREAR EL REGISTRO DE DESCUENTO AUTOMATICAMENTE SI TIENE EL ARCHIVO fil NO NECESITA DE LA DLL SOLO CON EL SP [sp_FileDetailFeeDiscount]
            //crea objeto de la clase recordmanagement para llamar el metodo de descuento
            RecordManagement descuentoFIL = new RecordManagement();

            bool isdescuento = false;
            mensaje = null;

            try
            {
                if (oSaveFile.RM_DESCUENTO != null && oSaveFile.RM_DESCUENTO > 0)
                {
                    decimal descuento = oSaveFile.RM_DESCUENTO;
                    int fildeDetailId = oSaveFile.FileDetails[0].FileDetailId;
                    DataSet ds = descuentoFIL.InsertFeeDiscount(fildeDetailId, descuento);
                    if (ds != null)
                    {
                        if (ds.Tables.Count <= 0)
                        {
                            mensaje = "No es posible guardar Descuento. ";
                            Obsrv = mensaje;
                        }
                        else
                        {
                            oSaveFile.RM_IDTA_DESCUENTO = Convert.ToInt32(ds.Tables[0].Rows[0].ItemArray[1]);
                            if (oSaveFile.RM_IDTA_DESCUENTO > 0)
                            {
                                isdescuento = true;
                            }

                        }

                    }
                    else
                    {
                        mensaje = "No es posible guardar Descuento. ";
                        Obsrv = mensaje;
                    }

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        #region Facturar tickete tipo factura
        public bool documentoTipoFactura(FileCheck oSaveFile, out string mensaje)
        {
            bool facturado = false;

            mensaje = null;

            //ClosingDate = RM_DAL.ValidateDateOfClosing();
            //InvoiceClosingDate = RM_DAL.ValidateInvoiceDateOfClosing(oSaveFile.BranchId);
            bool OnlineAgencyConfig;
            bool MultiplesAIRConfig;


            List<Remark> rmSabre = new List<Remark>();

            if (oSaveFile.RM_Ta > 0)
            {
                rmSabre.Add(new Remark { Id = 1, RemarkText = "RM*TA/" + oSaveFile.RM_Ta.ToString() });

            }

            if (oSaveFile.RM_IvaTa > 0)
            {
                rmSabre.Add(new Remark { Id = 1, RemarkText = "RM*IVATA/" + oSaveFile.RM_IvaTa.ToString() });

            }

            if (oSaveFile.RM_Fee > 0)
            {
                rmSabre.Add(new Remark { Id = 1, RemarkText = "RM*FEE/" + oSaveFile.RM_Fee.ToString() });

            }

            if (oSaveFile.RM_IvaFee > 0)
            {
                rmSabre.Add(new Remark { Id = 1, RemarkText = "RM*IVAFEE/" + oSaveFile.RM_IvaFee.ToString() });

            }

            if (rmSabre != null)
            {
                if (rmSabre.Count > 0)
                {
                    GuardarFEEANDIVAFEE(oSaveFile);
                }

            }

            OnlineAgencyConfig = OnlineAgencyConfigOK(rmSabre, oSaveFile);

            if (OnlineAgencyConfig && !isTktFacturado(oSaveFile))
            {
                string response = string.Empty;
                AmadeusLATAM.MBO.AutomatedDocuments.Entities.Invoice oinvoice = new AmadeusLATAM.MBO.AutomatedDocuments.Entities.Invoice();
                oinvoice.PcName = Environment.MachineName;
                oinvoice.FileId = oSaveFile.FileId;
                oinvoice.hasStock = true; //Validar si maneja Stock ?????????????????????????????????????????


                if (oinvoice.hasStock)
                {
                    oinvoice.stock.SerieNumber = oSaveFile.FileDetails[0].AmadeusValidationValue.Substring(0, 4);
                    oinvoice.stock.TicketNumber = oSaveFile.FileDetails[0].AmadeusValidationValue.Substring(5, oSaveFile.FileDetails[0].AmadeusValidationValue.Length - 5);
                    oinvoice.stock.UseSupplierId = oSaveFile.FileDetails[0].SupplierId;
                    oinvoice.stock.ProductStateId = 1;
                    if (oSaveFile.FileDetails[0].SubProductId == 3)
                    {
                        oinvoice.stock.StockTypeId = 1;
                    }
                    else
                    {
                        if (oSaveFile.FileDetails[0].SubProductId == 96)
                        {
                            oinvoice.stock.StockTypeId = 2;
                        }
                        else
                        {
                            oinvoice.stock.StockTypeId = 4;
                        }
                    }

                }

                oinvoice.TipoDoc = oSaveFile.RM_DocType;
                oinvoice.NumDoc = oSaveFile.RM_DocNum;
                oinvoice.OS = oSaveFile.ServiceOrder;
                oinvoice.balance.BalanceValue = RM_DAL.GetDecimalValue(oSaveFile.RM_Ta.ToString()) + RM_DAL.GetDecimalValue(oSaveFile.RM_IvaTa.ToString()) +
                                        RM_DAL.GetDecimalValue(oSaveFile.RM_Fee.ToString()) + RM_DAL.GetDecimalValue(oSaveFile.RM_IvaFee.ToString());
                oinvoice.rmTv = oSaveFile.SalesTypeId;
                oinvoice.rmDt = oSaveFile.DestinationId;


                string mstrUdlFileName = "BackOffice.udl";
                Boolean transactionFinished = false;
                Boolean transactionCommited = false;
                DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + mstrUdlFileName;

                oSaveFile.customerExists = Util.CustomerExists(oinvoice.NumDoc, oinvoice.TipoDoc);

                if (odb.OpenCx_Tx())
                {
                    odb.BeginTrans();
                    try
                    {
                        if (!oSaveFile.customerExists)
                        {
                            strErrorDescriptionRM += "El cliente no esta creado. ";
                            mensaje = "El cliente no esta creado. ";
                            facturado = false;
                        }
                        else
                        {
                            if (this.microservicio != false)
                            {
                                //if (!MultiplesAIRConfig)
                                //{

                                //response = RM_DAL.GeneraFacturaOnline(oinvoice);
                                response = GeneraFacturaOnline(oinvoice, odb);

                                //}
                                //else
                                //{
                                //    oinvoice.NumArchivos = ERecord.NumTotalFile;
                                //    //response = RM_DAL.GeneraFacturaOnlinePNR(oinvoice);
                                //    response = GeneraFacturaOnlinePNR(oinvoice, odb);
                                //}
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        facturado = false;
                        odb.RollBackTrans();
                        transactionFinished = true;
                        strErrorDescriptionRM += "_Error generando factura." + ex.Message;
                    }
                    int contingencia;
                    string strErrorDescriptionRMTemp = "";
                    if (response.StartsWith("OKELECTRONICA"))
                    {
                        facturado = true;
                        contingencia = 0;
                        strErrorDescriptionRMTemp = "_Factura No. " + response.Split('_')[2] + " generada exitosamente!. ";

                        //Genera Recibo de Caja      

                        IntegraRCOnline.clsRCOnline rco = new IntegraRCOnline.clsRCOnline();
                        rco.UdlFileName = "BackOffice.udl";
                        rco.TravelAgencyBranchID = oSaveFile.AgencyBranchId;

                        rco.CompanyID = RM_DAL.GetCompanyID();


                        try
                        {
                            DataSet dtEnabledEB = RM_DAL.ValidateEnabledElectronicBilling();
                            Boolean enabledEB = false;
                            if (dtEnabledEB != null)
                            {
                                if (dtEnabledEB.Tables.Count > 0)
                                {
                                    if (dtEnabledEB.Tables[0].Rows.Count > 0)
                                    {
                                        enabledEB = Convert.ToBoolean(dtEnabledEB.Tables[0].Rows[0]["HandleEB"]);
                                    }
                                }
                            }

                            if (enabledEB)
                            {

                                clsInvoice objBilling = new clsInvoice();
                                objBilling.Id = Convert.ToInt32(response.Split('_')[1]);
                                objBilling.Number = response.Split('_')[2];
                                Boolean alkosto = false;
                                string cufe = "";
                                if (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto"))
                                {
                                    if (ConfigurationManager.AppSettings["alkosto"].ToString().Equals("1"))
                                    {
                                        alkosto = true;
                                    }
                                }

                                if (!objBilling.GenerateCUFEV2(odb, alkosto, ref cufe, contingencia))
                                {
                                    odb.RollBackTrans();
                                    transactionFinished = true;
                                    strErrorDescriptionRM += "_Error generando CUFE.";
                                }
                                else
                                {
                                    objBilling.Cufe = cufe;
                                    odb.CommmitTrans();
                                    transactionFinished = true;
                                    transactionCommited = true;
                                    try
                                    {


                                        //CJAramillo 11/06/2019 - Se identifica si se genera o no el CUFE
                                        if (objBilling.Cufe != null && objBilling.Cufe != "")
                                        {

                                            Print print = new InvoicePrinting();
                                            objBilling.generateQrImage(objBilling.Id, objBilling.Cufe);
                                            //GenerarPDF pdf = new Print.GenerarPDF();
                                            //Byte[] pdfFile = pdf.crearPDF(Convert.ToInt32(response.Split('_')[1]));
                                            Byte[] pdfFile = print.GeneratePrinting(Convert.ToInt32(response.Split('_')[1]));
                                            int DocumentID;
                                            string Error;
                                            Error = "";
                                            if (contingencia == 1)
                                                DocumentID = 82;
                                            else
                                                DocumentID = 1;
                                            if (alkosto)
                                            {

                                                ModelInvoice modelInv = new ModelInvoice();
                                                modelInv.Invoiceid = objBilling.Id.ToString();
                                                modelInv.InvoiceNumber = objBilling.Number;
                                                modelInv.setModel(Util.ValidatePhase2() ? 2 : 1, contingencia);
                                                modelInv.updateProcessWS();
                                                Error = modelInv.callWsEBRobot(Util.ValidatePhase2() ? 2 : 1, DocumentID, objBilling.Number, oSaveFile.CreationDate.ToString());
                                                strErrorDescriptionRM += Error;
                                            }

                                            if (String.IsNullOrEmpty(Error))
                                                objBilling.generateGraphicRepresentation(8, pdfFile, alkosto, objBilling.Id);
                                            strErrorDescriptionRM += strErrorDescriptionRMTemp;
                                        }
                                        else
                                        {
                                            strErrorDescriptionRM += "_Error consumiendo servicio de generacion de CUFE.";
                                        }

                                    }
                                    catch (Exception ex)

                                    {
                                        strErrorDescriptionRM += "_Error generando representacion grafica." + ex.Message;
                                    }
                                }
                            }
                            else
                            {
                                strErrorDescriptionRM += strErrorDescriptionRMTemp;
                                odb.CommmitTrans();
                                transactionFinished = true;
                                transactionCommited = true;
                            }

                        }
                        catch (Exception ex)
                        {
                            facturado = false;
                            odb.RollBackTrans();
                            transactionFinished = true;
                            strErrorDescriptionRM += "_Error generando CUFE." + ex.Message;
                        }
                    }
                }
            }
            else
            {
                if (!oSaveFile.isWebAir && invoice)
                    strErrorDescriptionRM += " Air No Online. ";

                if (_CustomerType == 3 && _GenerateRef == 1)
                    strErrorDescriptionRM += " Cliente corporativo con configuración de Remisión. ";

                if (oSaveFile.isWebAir)
                    strErrorDescriptionRM += " Factura Automática no Generada. ";
                else
                {
                    if (_CustomerType != 3 && _GenerateRef != 1)
                        strErrorDescriptionRM += " Expediente Generado. ";
                }
            }

            Obsrv += strErrorDescriptionRM;


            return facturado;
        }

        #endregion

        #region KIU

        #endregion
        #endregion

        public bool FileSave(string XML)//archivos amadeus y nt
        {
            try
            {
                Boolean generateInvoice = true;
                #region Corporate Configuration
                IsCCAct = false;
                IsIdEmpAct = false;
                IsTRAct = false;
                IsSOAct = false;
                CompanyData = RM_DAL.GetCompanyData();
                #endregion

                List<Ticket> Tickets = new List<Ticket>();
                List<Miscelaneo> Misces = new List<Miscelaneo>();
                List<Hotel> Hotels = new List<Hotel>();
                List<Extras> Extras = new List<Extras>();
                int ReferenceID = 0;
                GenerateRef = 0;
                CustomerType = 0;
                RM_DAL = new RecordManagement();
                _IsIMR = false;
                CustomerThirdpartyId = 0;
                int FileId = 0;
                int FileDetailId = 0;
                int FileDetailIdAIRWithIMR = 0;
                DataSet AgencyData;
                DataSet CustomerData;
                DataSet EmpData;
                bool isVenezuela = oRoutesFiles.Country.StartsWith("Venezuela") ? true : false;
                bool FeeInserted = false;
                FormatoRM = "Remark";

                if (_eRecord != null)
                {
                    if (_eRecord.AirOptionNumber == "IM" && _eRecord.TypeAIR == "IM")
                    {
                        _DocState = 4;
                        _IsIMR = true;
                    }

                    if (_eRecord.AirOptionNumber != "IM" && (_eRecord.AirOptionNumber != "7A" && _eRecord.AirOptionNumber != "7D") && _eRecord.AirOptionNumber != "NT" && _eRecord.TypeAIR != "IM" && _eRecord.TypeAIR != "SA")
                    {
                        throw new Exception("Error: Archivo no soportado");
                    }
                }

                FileCheck oSaveFile = new FileCheck();
                oSaveFile.BranchId = oRoutesFiles.BranchId;

                XDocument XMLFile = XDocument.Parse(XML);
                oSaveFile.XMLFile = XMLFile;
                oSaveFile.GDS = _GDSId;
                #region File

                if (!_IsIMR)
                {
                    strErrorDescriptionRM = oSaveFile.AssignFileVars(isVenezuela, CompanyData, ref generateInvoice);
                    this._H_TC_Owner = oSaveFile.HTC_Owner;

                    if (oSaveFile.isWebAir && oSaveFile.DestinationId == 0)
                    {
                        oSaveFile.DestinationId = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("Destination");
                    }

                    if (oSaveFile.isWebAir && oSaveFile.SalesTypeId == 0)
                    {
                        oSaveFile.SalesTypeId = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("SalesType");
                    }

                    int CustomerValidateResult = 0;
                    _PNR = oSaveFile.PNR;

                    if (Convert.ToBoolean(XMLFile.Root.Descendants("isOnline").ToList()[0].Value) && oSaveFile.isOnlineCustInfoComplete)
                    {
                        if (!oSaveFile.customerExists)
                        {
                            CustomerValidateResult = RM_DAL.CreateCustomerOnline(oSaveFile.cust);
                            if (CustomerValidateResult == 0)
                                strErrorDescriptionRM += "Error al crear el Cliente Online. ";
                            else if (CustomerValidateResult == 1)
                            {
                                strErrorDescriptionRM += "Cliente Online creado. ";

                                if (RM_DAL.CreatePSState == 2)
                                {
                                    WebServiceSupplierEB.ClientWS ClientWS = new WebServiceSupplierEB.ClientWS();
                                    String nameSpaceUrlZipCode = "";
                                    String nameSpaceRootAlkosto = "";
                                    int timeOut;
                                    DataSet ds_xml = new DataSet();
                                    ElectronicBillingXMLAlkosto objIntegraXML = new ElectronicBillingXMLAlkosto();
                                    XmlDocument xml_ZipCode;
                                    if (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceUrlAlkosto"))
                                    {
                                        nameSpaceUrlZipCode = "http://xmlns.oracle.com/Enterprise/Tools/schemas/CK_CUSTCREAREQ_WS.VERSION_1";
                                    }
                                    if (ConfigurationManager.AppSettings.AllKeys.Contains("NameSpaceRootAlkosto"))
                                    {
                                        nameSpaceRootAlkosto = Convert.ToInt32(ConfigurationManager.AppSettings["NameSpaceRootAlkosto"]).ToString();
                                    }

                                    if (ConfigurationManager.AppSettings.AllKeys.Contains("TimeOutAlkosto"))
                                    {
                                        timeOut = Convert.ToInt32(ConfigurationManager.AppSettings["TimeOutAlkosto"]);
                                    }
                                    else
                                    {
                                        timeOut = 5;
                                    }

                                    ds_xml = Util.GenerateDs(oSaveFile.cust.NumDoc, oSaveFile.cust.TipoDoc);
                                    xml_ZipCode = objIntegraXML.ObtenerXML("CK_CUSTCREAREQ_WS", "ck", nameSpaceUrlZipCode, ds_xml, true);
                                    ClientWS.CreateClientPs(xml_ZipCode, 50, oSaveFile.cust.NumDoc);
                                }
                            }

                            else if (CustomerValidateResult == 2)
                            {
                                strErrorDescriptionRM += "Cliente Online previamente creado. ";

                            }
                            else if (CustomerValidateResult == 3)
                                strErrorDescriptionRM += "No tiene habilitada la creación de Cliente Online y éste no existe en la Base de Datos! ";
                            else if (CustomerValidateResult == 4)
                                strErrorDescriptionRM += "Tipo de documento no válido! ";
                            else if (CustomerValidateResult == 5)
                                strErrorDescriptionRM += "No tiene habilitada la creación de Cliente Online pero este Cliente ya existe! ";
                        }
                        else
                        {
                            CustomerValidateResult = 2;
                            strErrorDescriptionRM += "Cliente Online previamente creado. ";
                        }

                    }
                    RM_DAL.BeginTrans();
                    //Sucursal
                    if (string.IsNullOrEmpty(oSaveFile.RM_Branch))
                    {
                        AgencyData = RM_DAL.ValidateAgencyData(oSaveFile.OID, 0);
                        if (int.Parse(AgencyData.Tables[0].Rows[0][2].ToString()) > 1)
                        {
                            oSaveFile.AgencyBranchId = Convert.ToInt32(AgencyData.Tables[0].Rows[0][1]);
                            oSaveFile.BranchId = oSaveFile.AgencyBranchId;
                        }
                        else
                        {
                            oSaveFile.AgencyBranchId = Convert.ToInt32(AgencyData.Tables[0].Rows[0][0]);
                            oSaveFile.BranchId = oSaveFile.AgencyBranchId;
                        }
                    }
                    else
                    {
                        AgencyData = RM_DAL.ValidateAgencyData(oSaveFile.OID, System.Convert.ToInt32(oSaveFile.RM_Branch));
                        if (AgencyData.Tables[0].Rows.Count > 0)
                        {
                            bool ABID = System.Convert.ToBoolean(AgencyData.Tables[0].Rows[0]["AgencyExist"]);
                            if (ABID)
                            {
                                oSaveFile.AgencyBranchId = System.Convert.ToInt32(oSaveFile.RM_Branch);
                                oSaveFile.BranchId = System.Convert.ToInt32(oSaveFile.RM_Branch);
                            }
                            else
                            {
                                oSaveFile.AgencyBranchId = oRoutesFiles.BranchId;
                                oSaveFile.BranchId = oRoutesFiles.BranchId;
                                if (!oSaveFile.DocIssuesOptional.ContainsKey(23))
                                    oSaveFile.DocIssuesOptional.Add(23, "");
                            }
                        }
                    }

                    //Sales Man Data
                    if (oSaveFile.EmpSalesmanId != "0")
                    {
                        DataTable SalesManData = RM_DAL.ValidateSalesManData(oSaveFile);
                        if (SalesManData.Rows.Count > 0)
                            oSaveFile.EmpSalesmanId = SalesManData.Rows[0]["IDEmployee"].ToString();
                        else
                            oSaveFile.EmpSalesmanId = "0";
                    }

                    //CustomerData
                    CustomerData = RM_DAL.ValidateCustomerData(oSaveFile.RM_DocNum, oSaveFile.DocTypeID);
                    if (CustomerData.Tables[0].Rows.Count > 0)
                    {
                        oSaveFile.CustomerId = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerId"].ToString());
                        GenerateRef = int.Parse(CustomerData.Tables[0].Rows[0]["DocumentToGenerate"].ToString());
                        CustomerType = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerTypeId"].ToString());

                        IsCCAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HCostCenter"].ToString());
                        IsIdEmpAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HEmployees"].ToString());
                        IsTRAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HReasonCode"].ToString());
                        if (CustomerData.Tables[0].Rows[0]["HOrderonwatch"].ToString() != "")
                        {
                            IsSOAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HOrderonwatch"].ToString());

                        }
                        else
                        {
                            IsSOAct = false;
                        }

                        CustomerThirdpartyId = int.Parse(CustomerData.Tables[0].Rows[0]["ThirdPartyId"].ToString());
                        if (oSaveFile.EmpSalesmanId == "0")
                            oSaveFile.EmpSalesmanId = CustomerData.Tables[0].Rows[0]["SalesManID"].ToString();
                    }
                    else
                    {
                        //if (!oSaveFile.DocIssues.ContainsKey(1))
                        //    oSaveFile.DocIssues.Add(1, "");

                        //if (!oSaveFile.DocIssues.ContainsKey(2))
                        //    oSaveFile.DocIssues.Add(2, "");
                        oSaveFile.DocIssues.Add(24, "");
                        _DocState = 2;
                    }

                    //Validate Service Order

                    if (!IsSOAct || (oSaveFile.isWebAir && !oSaveFile.isxMLAir)) //Si es Cliente Online permite facturar sin OS
                        oSaveFile.DocIssuesSpecial.Remove(6);


                    if (isVenezuela)
                    {
                        if (CustomerType == 1)
                            oSaveFile.DocIssuesSpecial.Clear();
                    }
                    else
                    {
                        if (CustomerType == 2)
                            oSaveFile.DocIssuesSpecial.Clear();
                    }


                    /////////////VALIDACION ACA

                    if (oSaveFile.AgentId != "0")
                    {
                        DataTable SalesManData = RM_DAL.ValidateAgentData(oSaveFile);
                        if (SalesManData.Rows.Count > 0)
                            oSaveFile.EmpAgentId = Convert.ToInt32(SalesManData.Rows[0]["IDEmployee"].ToString());
                        else
                            oSaveFile.EmpAgentId = 0;
                    }


                    //Agent Data
                    if (oSaveFile.EmpAgentId == 0)
                    {
                        EmpData = RM_DAL.ValidateEmpAgentData(oSaveFile.AgentName, oSaveFile.GDS);
                        oSaveFile.EmpAgentId = 0;

                        _GDSSign = oSaveFile.AgentName;

                        if (EmpData.Tables[0].Rows.Count > 0)
                        {
                            oSaveFile.EmpAgentId = Convert.ToInt32(EmpData.Tables[0].Rows[0]["EmpAgentId"]);
                            GDSSign = EmpData.Tables[0].Rows[0]["AgentName"].ToString();
                        }
                        else
                            if (oSaveFile.CustomerId != 0)
                            oSaveFile.EmpAgentId = int.Parse(CustomerData.Tables[0].Rows[0]["AgentID"].ToString());

                    }
                    // Document Status Validation
                    if (oSaveFile.DocIssues.Count == 0 && oSaveFile.DocIssuesSpecial.Count == 0)
                    {
                        oSaveFile.DocStatus = 4;
                        _DocState = 1;
                        Aud_TransacType = 238;
                    }
                    else
                    {
                        oSaveFile.DocStatus = 1;
                        _DocState = 2;
                        Aud_TransacType = 239;
                    }

                    //Insert File
                    if (oSaveFile.CoinIATACode == null)
                        oSaveFile.CoinIATACode = isVenezuela ? "VEF" : "COP";

                    if (!oSaveFile.isWebAir)
                        oSaveFile.OID = null;

                    oSaveFile.FileId = FileId = System.Convert.ToInt32(RM_DAL.InsertFileData(oSaveFile).Tables[0].Rows[0][0]);


                    _FileID = FileId;

                    foreach (RemarksFileSave rm in oSaveFile.RemarksFileSaves)
                    {
                        RM_DAL.InsertRemarksFile(rm.Remarkid, _FileID, rm.RemarkText);
                    }
                    #endregion

                    TKTVoidTRM = (RM_DAL.GetTRM(oSaveFile, true));
                    #region FileDetails

                    //Retrieve TRM
                    TodayTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, true)));

                    //Validate Emplyee ID
                    int EmploID = 0;
                    if (IsIdEmpAct)
                    {
                        DataTable EmpIDData = RM_DAL.ValidateCustomerEmployee(oSaveFile);
                        if (EmpIDData.Rows.Count > 0)
                            EmploID = System.Convert.ToInt32(EmpIDData.Rows[0]["ID"]);
                        else
                            if (!oSaveFile.DocIssuesSpecial.ContainsKey(9))
                            oSaveFile.DocIssuesSpecial.Add(9, "");
                    }
                    else
                        oSaveFile.DocIssuesSpecial.Remove(5);

                    oSaveFile.FileDetails = new List<FileDetailsCheck>();
                    int intIA = 1;
                    foreach (Passenger itemPassenger in _eRecord.Passengers)
                    {
                        strErrorDescription = "";
                        decimal FWT = 0; //Fare With Taxes
                        decimal FWTIMRAIR = 0;
                        FileDetailId = 0;                     



                        #region ancillaries

                        if (itemPassenger.Ancillaries != null)
                        {
                            foreach (Ticket ancillary in itemPassenger.Ancillaries)
                            {
                                FileDetailsCheck FileDetails = new FileDetailsCheck();
                                FileDetails.CEmyId = EmploID;
                                FileDetails.ReferenceValue = oSaveFile.RM_ReferenceValue;
                                string Name = string.Empty;
                                string LastName = string.Empty;

                                if (itemPassenger.PassengerName.Contains("/"))
                                {
                                    Name = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[1];
                                    LastName = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[0];
                                }

                                else
                                {
                                    Name = itemPassenger.PassengerName;
                                }


                                foreach (var item in itemPassenger.Remarks)
                                {
                                    if (item.RemarkText.Contains("RM*CCPAX/"))
                                    {
                                        string n = item.RemarkText.Split('/')[1].ToString();
                                        if (!string.IsNullOrEmpty(n))
                                            FileDetails.IdentiPax = n;
                                        else FileDetails.IdentiPax = String.Empty;
                                    }
                                }

                                foreach (var item in itemPassenger.Remarks)
                                {
                                    if (item.RemarkText.Contains("RM*TIDENPAX/"))
                                    {
                                        string n = item.RemarkText.Split('/')[1].ToString();
                                        if (!string.IsNullOrEmpty(n))
                                            FileDetails.TipoIdentiPax = n;
                                        else FileDetails.TipoIdentiPax = String.Empty;
                                    }
                                }


                                FileDetails.PaxFirstName = Name;
                                FileDetails.PaxLastName = LastName;
                                FileDetails.IsAir = false;
                                FileDetails.PriceRefID = null;
                                FileDetails.PaxType = itemPassenger.PassengerType;
                                FileDetails.ProductStateId = 2;
                                FileDetails.Fare = ancillary.Fares[0].BaseFare;
                                FileDetails.FareWithTaxes = ancillary.Fares[0].Total;
                                FileDetails.AmadeusValidationValue = string.Format("{0}-{1}", ancillary.TicketNumber.Substring(0, 4), ancillary.TicketNumber.Substring(4, 6));
                                FileDetails.TourCode = itemPassenger.TourCode;
                                FileDetails.ProductId = 3;
                                FileDetails.SupplierId = ValidateSupplierData(ancillary.NumericAirline, _eRecord.CodeCarrier);

                                if (ancillary.TktType == "I")
                                {
                                    FileDetails.SubProductId = 21;
                                    FileDetails.ProductId = 9990;
                                }
                                else
                                {
                                    FileDetails.SubProductId = 20;
                                    FileDetails.ProductId = 9991;
                                }

                                FileDetails.FileDetailId = FileDetailId = FileDetailIdAIRWithIMR = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));

                                oSaveFile.FileDetails.Add(FileDetails);

                                RM_DAL.InsertTicketData(ancillary, FileDetails, false, new List<string>(), ancillary.Fares[0]);

                                var destinationAirPört = string.IsNullOrEmpty(ancillary.Itinerarios[0].Itinerary) ? "" : ancillary.Itinerarios[0].Itinerary.Substring(4);
                                var OriginAirportCode = string.IsNullOrEmpty(ancillary.Itinerarios[0].Itinerary) ? "" : ancillary.Itinerarios[0].Itinerary.Substring(0, 3);
                                var ClassService = string.IsNullOrEmpty(ancillary.Itinerarios[0].Clases) ? "" : ancillary.Itinerarios[0].Clases.Substring(0, 1);
                                var DepartureDate = string.IsNullOrEmpty(ancillary.Itinerarios[0].FechaPrimerVuelo) ? "01/01/1900" : ancillary.Itinerarios[0].FechaPrimerVuelo;
                                var ArrivalDate = string.IsNullOrEmpty(ancillary.Itinerarios[0].FechaPrimerVuelo) ? "01/01/1900" : ancillary.Itinerarios[0].FechaPrimerVuelo;
                                var FlightNumber = ancillary.Itinerarios[0].FlightNumbers == null ? "" : ancillary.Itinerarios[0].FlightNumbers[0];
                                var itemAirSegment = new AirSegment
                                {
                                    DepartureDate = DateTime.Parse(DepartureDate),
                                    ArrivalDate = DateTime.Parse(ArrivalDate),
                                    FlightNumber = FlightNumber,
                                    OriginAirportCode = OriginAirportCode,
                                    DestinationAirportCode = destinationAirPört,
                                    ClassService = ClassService,
                                };

                                RM_DAL.InsertItineraryData(itemAirSegment, FileDetailIdAIRWithIMR);

                                if (ancillary.Fares.Count > 0)
                                {
                                    if (ancillary.Fares[0].Taxes != null)
                                    {
                                        foreach (Tax itemTax in ancillary.Fares[0].Taxes)
                                        {
                                            FileTaxes FTaxes = new FileTaxes();
                                            FTaxes.FileDetailId = FileDetails.FileDetailId;
                                            FTaxes.TaxCode = itemTax.TaxCode;
                                            FTaxes.Difference = itemTax.Difference;
                                            if (FTaxes.TaxCode != "FEE" && FTaxes.TaxCode != "FTA" && FTaxes.TaxCode != "MKP")
                                            {
                                                FTaxes.Value = itemTax.TaxAmount.ToString();
                                                FTaxes.Base = FileDetails.Fare;
                                                RM_DAL.InsertFileTaxesData(FTaxes);
                                            }
                                        }
                                    }
                                }

                                ancillary.Payment.FileDetailId = FileDetailIdAIRWithIMR;

                                if (ancillary.Payment.PaymentTypeId == 1)
                                {
                                    int CardId = 0;
                                    int FPTACardId = 0;

                                    CardId = RM_DAL.ValidateCardData(ancillary.Payment.CardNumber, ancillary.Payment.Franchise, oSaveFile.CustomerId, oSaveFile.HTC_Owner);

                                    if (!oSaveFile.HTC_Owner)
                                    {
                                        if (oSaveFile.FpTaM == 2)
                                        {
                                            FPTACardId = RM_DAL.ValidateCardData(oSaveFile.FPTCnumber, oSaveFile.FPFranchise, oSaveFile.CustomerId, oSaveFile.HTC_Owner);
                                        }

                                        if (CardId == 0)
                                        {
                                            ancillary.Payment.CardId = RM_DAL.InsertPaymentCardData(ancillary.Payment, oSaveFile.CustomerId);
                                        }
                                        else
                                        {
                                            ancillary.Payment.CardId = CardId;
                                        }
                                    }

                                    else
                                    {
                                        if (CardId == 0)
                                        {
                                            _Obsrv += "La agencia no tiene creada la TC No. " + ancillary.Payment.CardNumber + " con la franquicia " + ancillary.Payment.Franchise;
                                            RM_DAL.RollbackTrans();
                                            return false;
                                        }
                                        else
                                        {
                                            ancillary.Payment.CardId = CardId;
                                        }
                                    }
                                }

                                if (ancillary.Payment.FileDetailId != 0)
                                {
                                    RM_DAL.InsertPaymentData(ancillary.Payment);
                                }
                            }
                        }
                        #endregion

                        #region tkts
                       
                        if (itemPassenger.Tickets != null)
                        {
                           
                            foreach (Ticket itemTicket in itemPassenger.Tickets)
                            {
                                Tickets.Add(itemTicket);

                                FileDetailsCheck FileDetails = new FileDetailsCheck();
                                FileDetails.CEmyId = EmploID;
                                FileDetails.ReferenceValue = oSaveFile.RM_ReferenceValue;
                                string Name = string.Empty;
                                string LastName = string.Empty;
                                if (itemPassenger.PassengerName.Contains("/"))
                                {
                                    Name = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[1];
                                    LastName = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[0];
                                }
                                else
                                    Name = itemPassenger.PassengerName;



                                foreach (var item in itemPassenger.Remarks)
                                {
                                    if (item.RemarkText.Contains("RM*CCPAX/"))
                                    {
                                        string n = item.RemarkText.Split('/')[1].ToString();
                                        int numPAx = 0;
                                        if (item.RemarkText.Split('/').Length > 2)
                                            numPAx = Convert.ToInt32(item.RemarkText.Split('/')[2].ToString().Substring(1, 2));
                                        else
                                            numPAx = 1;

                                        if (numPAx == intIA)
                                        {
                                            if (!string.IsNullOrEmpty(n))
                                            {
                                                FileDetails.IdentiPax = n;
                                                break;
                                            }
                                            else
                                            {
                                                FileDetails.IdentiPax = String.Empty;
                                            }
                                        }
                                    }
                                }
                                foreach (var item in itemPassenger.Remarks)
                                {
                                    if (item.RemarkText.Contains("RM*TIDENPAX/"))
                                    {
                                        string n = item.RemarkText.Split('/')[1].ToString();
                                        int numPAx = 0;
                                        if (item.RemarkText.Split('/').Length > 2)
                                            numPAx = Convert.ToInt32(item.RemarkText.Split('/')[2].ToString().Substring(1, 2));
                                        else
                                            numPAx = 1;

                                        if (numPAx == intIA)
                                        {
                                            if (!string.IsNullOrEmpty(n))
                                            {
                                                FileDetails.TipoIdentiPax = n;
                                                break;
                                            }
                                            else
                                            {
                                                FileDetails.TipoIdentiPax = String.Empty;
                                            }
                                        }
                                    }
                                }




                                FileDetails.PaxFirstName = Name;
                                FileDetails.PaxLastName = LastName;
                                FileDetails.IsAir = true;
                                FileDetails.PriceRefID = null;

                                foreach (var item in itemPassenger.Remarks)
                                {
                                    if (item.RemarkText.Contains("RM*TIPOVALOR/"))
                                    {
                                        int n = 0;
                                        if (int.TryParse(item.RemarkText.Split('/')[1], out n))
                                            FileDetails.PriceRefID = Convert.ToInt32(n);
                                        else FileDetails.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");
                                    }
                                }

                                if (isVenezuela)
                                {
                                    foreach (var item in itemPassenger.Remarks)
                                    {
                                        if (item.RemarkText.Contains("RM*TM/"))
                                        {
                                            int n = 0;
                                            if (int.TryParse(item.RemarkText.Split('/')[1], out n))
                                                FileDetails.LowFare = Convert.ToDecimal(n);
                                            else
                                                oSaveFile.DocIssuesOptional.Add(12, "");
                                        }

                                        if (item.RemarkText.Contains("RM*TX/"))
                                        {
                                            int n = 0;
                                            if (int.TryParse(item.RemarkText.Split('/')[1], out n))
                                                FileDetails.FullFare = Convert.ToDecimal(n);
                                            else
                                                oSaveFile.DocIssuesOptional.Add(13, "");
                                        }
                                    }
                                }

                                if (FileDetails.FullFare == null)
                                    if (!oSaveFile.DocIssuesOptional.ContainsKey(13))
                                        oSaveFile.DocIssuesOptional.Add(13, "");

                                if (FileDetails.LowFare == null)
                                    if (!oSaveFile.DocIssuesOptional.ContainsKey(12))
                                        oSaveFile.DocIssuesOptional.Add(12, "");

                                FileDetails.PaxType = itemPassenger.PassengerType;
                                FileDetails.AmadeusValidationValue = string.Format("{0}-{1}", itemTicket.TicketNumber.Substring(0, 4), itemTicket.TicketNumber.Substring(4, 6));
                                string Direccion = String.Empty;
                                int PassengerNumber = itemPassenger.PassengerNumber;

                                if (!oSaveFile.isxMLAir)
                                {
                                    if (itemPassenger.Fsr.Count > 0)
                                    {
                                        foreach (FSRs fsr in itemPassenger.Fsr)
                                        {
                                            if (fsr.FsrText.Contains("VCI") || fsr.FsrText.Contains("ECI"))
                                                FileDetails.DocumentID = fsr.FsrText;
                                            else if (fsr.FsrText.Contains("VP") || fsr.FsrText.Contains("EP"))
                                                FileDetails.Pasaporte = fsr.FsrText;
                                        }
                                    }
                                    foreach (Riz itemRIZ in itemPassenger.Rizes)
                                    {
                                        if (itemRIZ.RizText.StartsWith("RIZDIRECCION 1:"))
                                        {
                                            if (itemRIZ.RizText.Split(';').Length > 1)
                                            {
                                                if (PassengerNumber == Convert.ToInt32(itemRIZ.RizText.Split(';')[1].Substring(1, 1)))
                                                    Direccion += itemRIZ.RizText.Split(':')[1].Split(';')[0] + " ";
                                            }
                                            else
                                                Direccion += itemRIZ.RizText.Split(':')[1] + " ";
                                        }

                                        if (itemRIZ.RizText.StartsWith("RIZDIRECCION 2:"))
                                        {
                                            if (itemRIZ.RizText.Split(';').Length > 1)
                                            {
                                                if (PassengerNumber == Convert.ToInt32(itemRIZ.RizText.Split(';')[1].Substring(1, 1)))
                                                    Direccion += itemRIZ.RizText.Split(':')[1].Split(';')[0] + " ";
                                            }
                                            else
                                            {
                                                Direccion += itemRIZ.RizText.Split(':')[1] + " ";
                                            }
                                        }
                                        if (itemRIZ.RizText.StartsWith("RIZDIRECCION 3:"))
                                        {
                                            if (itemRIZ.RizText.Split(';').Length > 1)
                                            {
                                                if (PassengerNumber == Convert.ToInt32(itemRIZ.RizText.Split(';')[1].Substring(1, 1)))
                                                    Direccion += itemRIZ.RizText.Split(':')[1].Split(';')[0] + " ";
                                            }
                                            else
                                            {
                                                Direccion += itemRIZ.RizText.Split(':')[1] + " ";
                                            }
                                        }
                                        if (itemRIZ.RizText.StartsWith("RIZTELEFONO DE CONTACTO:"))
                                        {
                                            if (itemRIZ.RizText.Split(';').Length > 1)
                                            {
                                                if (PassengerNumber == Convert.ToInt32(itemRIZ.RizText.Split(';')[1].Substring(1, 1)))
                                                    FileDetails.Telefono = itemRIZ.RizText.Split(':')[1].Split(';')[0];
                                            }
                                            else
                                            {
                                                FileDetails.Telefono = itemRIZ.RizText.Split(':')[1];
                                            }
                                        }
                                    }
                                    FileDetails.Direccion = Direccion;
                                }
                                //validacion para vuelos nacionales
                                if (FileDetails.Telefono == null || FileDetails.Direccion == null)
                                {
                                    rizesComplete = false;
                                }

                                if (_GDSId == 1)
                                    FileDetails.SupplierId = ValidateSupplierData(itemTicket.NumericAirline, _eRecord.CodeCarrier);
                                else
                                    FileDetails.SupplierId = ValidateSupplierData(string.Empty, itemTicket.NumericAirline);

                                if (FileDetails.SupplierId == 0)
                                {
                                    DocState = 3;
                                    throw new ApplicationException("Error: Proveedor no existe en la base de datos.");
                                }
                                //Omar Rojas BUnits Tarifas IT
                                //Sor Mercado
                                //Agosto 2019

                                if (FileDetails.PriceRefID == null)

                                    FileDetails.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");

                                if (FileDetails.PriceRefID < 1 || FileDetails.PriceRefID > 3)
                                {
                                    FileDetails.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");
                                }

                                FileDetails.TourCode = itemPassenger.TourCode;
                                //Fin
                                // FileDetails.ForeignFare = itemTicket.Fares[0].EquivalenteFare;
                                FileDetails.ProductStateId = 2;
                                FileDetails.TktType = itemTicket.TktType;

                                switch (itemTicket.TktType)
                                {
                                    case "I":

                                        FileDetails.SubProductId = 12;
                                        FileDetails.ProductId = 4;
                                        if (oSaveFile.isxMLAir)
                                        {
                                            oSaveFile.TMR = TKTVoidTRM;
                                        }
                                        if (!string.IsNullOrEmpty(itemPassenger.Exchange))
                                        {
                                            if (itemTicket.Fares.Count > 0)
                                            {
                                                FileDetails.FareWithTaxes = FWT = FWTIMRAIR = itemTicket.Fares[0].Total;
                                                FileDetails.Fare = itemTicket.Fares[0].Total - (itemTicket.Fares[0].Value1 + itemTicket.Fares[0].Value2 + itemTicket.Fares[0].Value3); ;
                                                if (TKTVoidTRM != 0)
                                                {
                                                    FileDetails.ForeignFare = itemTicket.Fares[0].BaseFare / TKTVoidTRM;
                                                }
                                                else
                                                {
                                                    FileDetails.ForeignFare = itemTicket.Fares[0].BaseFare;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (itemTicket.Fares.Count > 0)
                                            {
                                                FileDetails.FareWithTaxes = FWT = FWTIMRAIR = itemTicket.Fares[0].Total;
                                                FileDetails.Fare = itemTicket.Fares[0].EquivalenteFare;
                                                if (TKTVoidTRM != 0)
                                                {
                                                    FileDetails.ForeignFare = itemTicket.Fares[0].BaseFare / TKTVoidTRM;
                                                }
                                                else
                                                {
                                                    FileDetails.ForeignFare = itemTicket.Fares[0].BaseFare;
                                                }
                                            }
                                        }

                                        if (_GDSId == 2)
                                            oSaveFile.TMR = TKTVoidTRM;
                                        break;

                                    case "N":

                                        oSaveFile.TMR = TKTVoidTRM;
                                        // oSaveFile.TMR = TodayTRM;
                                        if (!string.IsNullOrEmpty(itemPassenger.Exchange))
                                        {
                                            if (itemTicket.Fares.Count > 0)
                                            {
                                                FileDetails.FareWithTaxes = FWT = FWTIMRAIR = itemTicket.Fares[0].Total;
                                                FileDetails.Fare = itemTicket.Fares[0].Total - (itemTicket.Fares[0].Value1 + itemTicket.Fares[0].Value2 + itemTicket.Fares[0].Value3);
                                            }
                                        }
                                        else
                                        {
                                            if (itemTicket.Fares.Count > 0)
                                            {
                                                FileDetails.FareWithTaxes = FWT = FWTIMRAIR = itemTicket.Fares[0].Total;
                                                FileDetails.Fare = itemTicket.Fares[0].BaseFare;
                                            }
                                        }

                                        FileDetails.SubProductId = 3;
                                        FileDetails.ProductId = 3;
                                        break;
                                }

                                #region ValidateSpecialRemarks
                                // CCostCenterId
                                if (IsCCAct)
                                {
                                    DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                                    if (CC.Rows.Count > 0)
                                        FileDetails.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                                    else
                                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(8))
                                        oSaveFile.DocIssuesSpecial.Add(8, "");
                                }
                                else
                                    oSaveFile.DocIssuesSpecial.Remove(4);

                                //CReasonCodeId
                                if (IsTRAct)
                                {
                                    DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                                    if (RC.Rows.Count > 0)
                                        FileDetails.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                                    else
                                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(10))
                                        oSaveFile.DocIssuesSpecial.Add(10, "");
                                }
                                else
                                    oSaveFile.DocIssuesSpecial.Remove(7);
                                #endregion

                                if (itemTicket.TktType != "I")
                                {
                                    //Si es TKT Internacional debe cargar la TMR del AIR  *************
                                    //if (oSaveFile.isxMLAir)
                                    //{
                                    if (TodayTRM == 0)
                                    {
                                        //    oSaveFile.DocIssuesOptional.Add(19, "");
                                        _Obsrv += " TRM no creada en el backoffice. ";
                                    }
                                    //}
                                    //else
                                    //{
                                    oSaveFile.TMR = oSaveFile.CreationDate.ToShortDateString() == DateTime.Now.ToShortDateString() ? TodayTRM : TKTVoidTRM;
                                    //}
                                }


                                if (isTktFacturado(oSaveFile))
                                {
                                    DocState = 3;
                                    _Obsrv += strErrorDescriptionRM;
                                }

                                if (isVenezuela)
                                {
                                    FileDetails.FileDetailId = FileDetailId = FileDetailIdAIRWithIMR = System.Convert.ToInt32(RM_DAL.InsertFileDetailData_VE(FileDetails, oSaveFile));

                                    //Inicio insercion FEE filedetails
                                    if (!FeeInserted)
                                    {
                                        DataTable dt = new DataTable();
                                        dt = RM_DAL.ValidateFeeByCustomer(oSaveFile.BranchId, oSaveFile.CustomerId, itemTicket.TktType == "N" ? false : true).Tables[0];
                                        if (Convert.ToInt32(dt.Rows[0]["TaxId"]) != -1 && Convert.ToInt32(dt.Rows[0]["TaxId"]) != -2)
                                        {
                                            FileDetailsCheck fd = new FileDetailsCheck();
                                            fd.ProductId = Convert.ToInt32(dt.Rows[0]["ProdId"]);
                                            fd.SubProductId = Convert.ToInt32(dt.Rows[0]["SubProdId"]);
                                            fd.FareWithTaxes = Convert.ToDecimal(dt.Rows[0]["SubProdValue"]) + Convert.ToDecimal(dt.Rows[0]["TaxNeto"]);
                                            fd.Fare = Convert.ToInt32(dt.Rows[0]["SubProdValue"]);
                                            fd.AmadeusValidationValue = "FEE";
                                            fd.TMR = FileDetails.TMR;
                                            fd.PaxFirstName = FileDetails.PaxFirstName;
                                            fd.PaxLastName = FileDetails.PaxLastName;
                                            fd.PaxType = FileDetails.PaxType;
                                            fd.CEmyId = FileDetails.CEmyId;
                                            fd.CReasoncodeId = FileDetails.CReasoncodeId;
                                            fd.CCostCenterId = FileDetails.CCostCenterId;
                                            fd.ProductStateId = FileDetails.ProductStateId;
                                            fd.SupplierId = Convert.ToInt32(dt.Rows[0]["SupplierId"]);
                                            fd.ReferenceValue = 0;
                                            fd.PaymentModified = FileDetails.PaymentModified;
                                            fd.ForeignFare = 0;
                                            fd.TourCode = FileDetails.TourCode;
                                            fd.FullFare = 0;
                                            fd.LowFare = 0;
                                            fd.DocumentID = FileDetails.DocumentID;
                                            fd.Pasaporte = FileDetails.Pasaporte;
                                            fd.Telefono = FileDetails.Telefono;
                                            fd.Direccion = FileDetails.Direccion;
                                            fd.FileDetailId = Convert.ToInt32(RM_DAL.InsertFileDetailData_VE(fd, oSaveFile));

                                            FileTaxes ft = new FileTaxes();
                                            ft.TaxCode = dt.Rows[0]["TaxId"].ToString();
                                            ft.FileDetailId = fd.FileDetailId;
                                            ft.Value = dt.Rows[0]["TaxNeto"].ToString();
                                            ft.Base = Convert.ToDecimal(dt.Rows[0]["TaxBase"]);
                                            ft.Porcentaje = Convert.ToDecimal(dt.Rows[0]["TaxPer"]);

                                            RM_DAL.InsertFileTaxesFee(ft);

                                            RM_DAL.InsertPaymentsFee(fd.FileDetailId, Convert.ToDecimal(ft.Value) + Convert.ToDecimal(dt.Rows[0]["SubProdValue"]));
                                        }
                                        else
                                        {
                                            if (Convert.ToInt32(dt.Rows[0]["TaxId"]) == -1) //Fee sin valor asociado
                                            {
                                                _Obsrv += "Valores de Fee no configurados en BOS";
                                            }
                                        }
                                        FeeInserted = true;
                                    }
                                    //Fin insercion FEE filedetails
                                }
                                else
                                {
                                    if (FileDetails.Fare == 0)
                                    {
                                        if (FileDetails.FareWithTaxes != 0)
                                        {

                                            if (oSaveFile.RM_ReferenceFareDIAN <= 0)
                                            {
                                                oSaveFile.DocIssuesSpecial.Add(40, "El RM*REFERENCIA viene sin información!");
                                                _Obsrv += "El RM*REFERENCIA esta vacío o en ceros o con valor negativo y es requerido, debido a que la Tarifa es cero(0) y tiene impuestos asociados!";
                                            }
                                            else
                                            {
                                                FileDetails.FileDetailId = FileDetailId = FileDetailIdAIRWithIMR = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));
                                            }
                                        }
                                        else
                                        {
                                            FileDetails.FileDetailId = FileDetailId = FileDetailIdAIRWithIMR = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));
                                        }
                                    }
                                    else
                                    {
                                        if (oSaveFile.TMR == 0)
                                        {
                                            _Obsrv += " TRM no creada en el backoffice. !";
                                        }
                                        FileDetails.FileDetailId = FileDetailId = FileDetailIdAIRWithIMR = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));

                                    }
                                }

                                if (FileDetails.FileDetailId == 0)
                                {
                                    throw new ApplicationException(_Obsrv);
                                }
                                oSaveFile.FileDetails.Add(FileDetails);
                                //if (!oSaveFile.isxMLAir)
                                //{
                                //    try
                                //    {
                                //        string TarifaAd;
                                //        object a = TA_Backoffice(FileDetails.FileDetailId, oSaveFile, FPTACardId);
                                //    }
                                //    catch

                                //    {

                                //    }
                                //}
                                bool IsChecked = false;

                                if (isVenezuela)
                                {
                                    List<string> ExchTKT = new List<string>();
                                    if (!string.IsNullOrEmpty(itemPassenger.Exchange))
                                    {
                                        IsChecked = true;
                                        ExchTKT = ValidateExchengeTKT(itemPassenger.Exchange);
                                    }

                                    List<FlightSegment> segments;
                                    segments = new List<FlightSegment>();
                                    if (itemTicket.Itinerarios.Count > 0)
                                    {
                                        FlightSegment seg = new FlightSegment();
                                        seg.PointDeparture = RM_DAL.GetAirportNameByCitycode(itemTicket.Itinerarios[0].Itinerary.Split(' ')[0]);
                                        seg.HourDeparture = itemTicket.Itinerarios[0].HoraPrimerVuelo;
                                        seg.PointArrival = RM_DAL.GetAirportNameByCitycode(itemTicket.Itinerarios[itemTicket.Itinerarios.Count - 1].Itinerary.Split(' ')[1]);
                                        seg.HourArrival = itemTicket.Itinerarios[itemTicket.Itinerarios.Count - 1].HoraUltimoVuelo;

                                        segments.Add(seg);
                                    }
                                    itemTicket.ConjutiveTicketNumber = false;
                                    if (RM_DAL.InsertTicketData_VE(itemTicket, FileDetails, IsChecked, ExchTKT, itemTicket.Fares[0], segments) == -1)
                                    {
                                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(25))
                                            oSaveFile.DocIssuesSpecial.Add(25, "Valor de Tickete Revisado no encontrado");
                                    }
                                    //Inserta Detalles Adicionales si el tiquete esta en conjuncion
                                    //if (_eRecord.NumberAditionalDetailsIfConjunted > 0)
                                    //InsertAditionalConjuntedDetails(FileDetails, oSaveFile, _eRecord.AirSegments, itemPassenger, isVenezuela, !string.IsNullOrEmpty(itemPassenger.Exchange));//, itemTicket);
                                }
                                else
                                {
                                    List<string> ExchTKT = new List<string>();
                                    if (!string.IsNullOrEmpty(itemPassenger.Exchange))
                                    {
                                        IsChecked = true;
                                        ExchTKT = ValidateExchengeTKT(itemPassenger.Exchange);
                                    }
                                    if (!oSaveFile.isxMLAir)
                                    {
                                        itemTicket.ConjutiveTicketNumber = false;
                                    }
                                    if (RM_DAL.InsertTicketData(itemTicket, FileDetails, IsChecked, ExchTKT, itemTicket.Fares[0]) == -1)
                                    {
                                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(25))
                                            oSaveFile.DocIssuesSpecial.Add(25, "");
                                    }
                                }

                                int intindice = 0;
                                foreach (AirSegment itemAirSegment in _eRecord.AirSegments)
                                {
                                    if (intindice < 4)
                                    {
                                        RM_DAL.InsertItineraryData(itemAirSegment, FileDetailIdAIRWithIMR);
                                        intindice++;
                                    }
                                    else if (intindice == 4)
                                    {
                                        InsertAditionalConjuntedDetails(FileDetails, oSaveFile, _eRecord.AirSegments, itemPassenger, isVenezuela, !string.IsNullOrEmpty(itemPassenger.Exchange));
                                        intindice++;
                                    }
                                }

                                //if (!oSaveFile.isxMLAir)
                                //{
                                //    try
                                //    {
                                //        string TarifaAd;
                                //        Boolean objTA = TA_Backoffice(FileDetails.FileDetailId, oSaveFile);
                                //        if (!objTA)
                                //        {
                                //            _Obsrv += "La agencia no tiene creada la TC No. ";
                                //            RM_DAL.RollbackTrans();
                                //            return false;
                                //        }
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        throw new ApplicationException(ex.Message);
                                //    }
                                //}

                                if (itemTicket.Fares.Count > 0)
                                {
                                    if (itemTicket.Fares[0].Taxes != null)
                                    {
                                        foreach (Tax itemTax in itemTicket.Fares[0].Taxes)
                                        {
                                            FileTaxes FTaxes = new FileTaxes();
                                            FTaxes.FileDetailId = FileDetails.FileDetailId;
                                            FTaxes.TaxCode = itemTax.TaxCode;
                                            FTaxes.Difference = itemTax.Difference;
                                            if (FTaxes.TaxCode != "FEE" && FTaxes.TaxCode != "FTA" && FTaxes.TaxCode != "MKP")
                                            {
                                                if (!isVenezuela)
                                                    FTaxes.Value = itemTax.TaxAmount.ToString();
                                                else
                                                    FTaxes.ValueVE = itemTax.TaxAmount;
                                                FTaxes.Base = FileDetails.Fare;
                                                if (!isVenezuela)
                                                    RM_DAL.InsertFileTaxesData(FTaxes);
                                                else
                                                    RM_DAL.InsertFileTaxesData_VE(FTaxes);

                                                if (FTaxes.Difference != 0)
                                                    RM_DAL.InsertFileDifferences(FTaxes);
                                            }
                                        }
                                    }
                                    SubproductTA = RM_DAL.LoadTA();
                                    if (itemTicket.Fares[0].TA != 0)
                                    {
                                        bool TA = true;
                                        TA = TA_(oSaveFile, (itemTicket.Fares[0].TA - itemTicket.Fares[0].IVATA), (itemTicket.Fares[0].TA), itemPassenger.PassengerName, itemPassenger.PassengerName, itemPassenger.PassengerType, RM_DAL.LoadProduct(SubproductTA), SubproductTA, Convert.ToString(itemTicket.Fares[0].IVATA), itemTicket.TicketNumber);
                                    }
                                    ////////////else { 
                                    ////////////    string TarifaAd;
                                    ////////////    TarifaAd = DAL1.FileDetailTA(FileDetails.FileDetailId);
                                    ////////////  }
                                    if (itemTicket.Fares[0].FEE != 0)
                                    {
                                        FeePartial((itemTicket.Fares[0].FEE - itemTicket.Fares[0].IVAFEE), itemTicket.Fares[0].FEE, itemPassenger.PassengerName, itemPassenger.PassengerType, itemTicket.TicketNumber);
                                    }
                                    if (itemTicket.Fares[0].Discount != 0)
                                    {
                                        DiscountPartial((itemTicket.Fares[0].Discount), itemTicket.Fares[0].Discount, itemPassenger.PassengerName, itemPassenger.PassengerType, itemTicket.TicketNumber);
                                    }

                                    if (itemTicket.Fares[0].BaseFare != 0)
                                    {
                                        PricePartial(itemTicket.Fares[0].BaseFare);
                                    }

                                    if (itemTicket.Fares[0].MKP > 1)
                                    {
                                        decimal Fare;
                                        Fare = (itemTicket.Fares[0].MKP - itemTicket.Fares[0].IVAMKP);


                                        MkpPartial(Fare, itemTicket.Fares[0].MKP, itemPassenger.PassengerName, itemPassenger.PassengerType, itemTicket.TicketNumber);
                                    }
                                }
                            }
                        }
                        #endregion tkts
                        #region Miscelaneos
                        if (itemPassenger.Miscelaneos != null) //Solo inserta si el Air tiene miscelaneos
                        {
                            //Inserta los pasajeros adicionales en ThirdPartyPlans
                            // SaveAditionalPaxsThirdPP(ERecord.Passengers);
                            foreach (Miscelaneo itemMisc in itemPassenger.Miscelaneos)
                            {
                                Misces.Add(itemMisc);

                                FileDetailsCheck FileDetails = new FileDetailsCheck();
                                FileDetails.CEmyId = EmploID;
                                FileDetails.ReferenceValue = oSaveFile.RM_ReferenceValue;
                                string Name = string.Empty;
                                string LastName = string.Empty;
                                if (itemPassenger.PassengerName.Contains("/"))
                                {
                                    Name = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[1];
                                    LastName = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[0];
                                }
                                else
                                    Name = itemPassenger.PassengerName;

                                FileDetails.PaxFirstName = Name;
                                FileDetails.PaxLastName = LastName;
                                FileDetails.IsAir = false;
                                FileDetails.PaxType = itemPassenger.PassengerType;
                                //FileDetails.FareWithTaxes = FWT = itemTicket.Fares[0].Total;
                                //FileDetails.Fare = itemTicket.Fares[0].EquivalenteFare ;
                                //FileDetails.ForeignFare = itemTicket.Fares[0].BaseFare;
                                FileDetails.AmadeusValidationValue = itemMisc.NroVoucher;

                                if (_GDSId == 1)
                                    FileDetails.SupplierId = itemMisc.id_Proveedor;//ValidateSupplierData(itemTicket.NumericAirline, string.Empty);
                                else
                                    FileDetails.SupplierId = itemMisc.id_Proveedor;//ValidateSupplierData(string.Empty, itemTicket.NumericAirline);

                                if (FileDetails.SupplierId == 0)
                                {
                                    DocState = 3;
                                    throw new ApplicationException("Error: Proveedor no existe en la base de datos.");
                                }


                                FileDetails.TourCode = itemPassenger.TourCode;
                                // FileDetails.ForeignFare = itemTicket.Fares[0].EquivalenteFare;
                                FileDetails.ProductStateId = 2;
                                FileDetails.TktType = string.Empty;
                                FileDetails.SubProductId = itemMisc.id_SubProducto;
                                FileDetails.ProductId = itemMisc.id_Producto;
                                FileDetails.FareWithTaxes = FWT = itemMisc.tarifa + itemMisc.impuesto1 + itemMisc.impuesto2 + itemMisc.impuesto3;
                                FileDetails.Fare = itemMisc.tarifa;
                                FileDetails.ForeignFare = itemMisc.tarifa;
                                #region ValidateSpecialRemarks

                                if (FileDetails.PriceRefID == null)
                                    FileDetails.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");


                                // CCostCenterId
                                if (IsCCAct)
                                {
                                    DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                                    if (CC.Rows.Count > 0)
                                        FileDetails.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                                    else
                                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(8))
                                        oSaveFile.DocIssuesSpecial.Add(8, "");
                                }
                                else
                                    oSaveFile.DocIssuesSpecial.Remove(4);

                                // CReasonCodeId
                                if (IsTRAct)
                                {
                                    DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                                    if (RC.Rows.Count > 0)
                                        FileDetails.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                                    else
                                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(10))
                                        oSaveFile.DocIssuesSpecial.Add(10, "");
                                }
                                else
                                    oSaveFile.DocIssuesSpecial.Remove(7);
                                #endregion

                                FileDetails.FileDetailId = FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));
                                oSaveFile.FileDetails.Add(FileDetails);

                                if (FileDetails.FileDetailId == 0)
                                {


                                }

                                ////////if (isTktFacturado(oSaveFile))
                                ////////{
                                ////////    DocState = 3;
                                ////////    throw new ApplicationException(strErrorDescriptionRM);

                                ////////}
                                //********** PAYMENTS **************************************
                                Payments Pay = new Payments();
                                var fp = itemMisc.forma_pago;
                                if (fp == 2 || fp == 3 || fp == 4)
                                {
                                    Pay.FileDetailId = FileDetailId;
                                    Pay.Value = FWT;
                                    Pay.PaymentTypeId = fp;
                                    Pay.CardId = 0;
                                }
                                else
                                {
                                    var objTarjeta = GetTarjeta(oSaveFile.CustomerId).Tables[0];
                                    Pay.CardId = objTarjeta.Rows[0].Field<Int32>("ID");
                                    Pay.CardNumber = objTarjeta.Rows[0].Field<string>("Number");
                                    Pay.ExpirationDate = objTarjeta.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                                    Pay.Value = FWT;
                                    Pay.FileDetailId = FileDetailId;
                                    Pay.PaymentTypeId = fp;
                                    Pay.ApprovalNumber = string.Empty;
                                }

                                RM_DAL.InsertPaymentData(Pay);

                                //**** TAXES **********************************************
                                if (itemMisc.impuesto1 != Convert.ToDecimal(0.00))//IVA
                                {
                                    FileTaxes ft = new FileTaxes();
                                    ft.TaxCode = "YS";
                                    ft.Value = itemMisc.impuesto1.ToString();
                                    ft.FileDetailId = FileDetailId;
                                    ft.Base = itemMisc.tarifa;
                                    InsertTaxes(ft);
                                }
                                //if (itemMisc.impuesto2 != Convert.ToDecimal(0.00)) //Combustible
                                //{
                                //    FileTaxes ft = new FileTaxes();
                                //    ft.TaxCode = "CO";
                                //    ft.Value = itemMisc.impuesto2.ToString();
                                //    ft.FileDetailId = FileDetailId;
                                //    ft.Base = itemMisc.tarifa;
                                //    InsertTaxes(ft);

                                //}
                                //if (itemMisc.impuesto3 != Convert.ToDecimal(0.00)) //OTROS
                                //{
                                //    FileTaxes ft = new FileTaxes();
                                //    ft.TaxCode = "ZZ";
                                //    ft.Value = itemMisc.impuesto3.ToString();
                                //    ft.FileDetailId = FileDetailId;
                                //    ft.Base = itemMisc.tarifa;
                                //    InsertTaxes(ft);
                                //}
                                RM_DAL.InsertTicketData(FileDetails);
                                int intSubProductType = Convert.ToInt32(RM_DAL.LoadProductType(itemMisc.id_SubProducto));
                                //Valida si el subproduct es 3 o 12  Vuelos Nal o Inter
                                //if (itemMisc.id_SubProducto == 3 || itemMisc.id_SubProducto == 12)//Ticket
                                if (intSubProductType == 1 || intSubProductType == 7)//Ticket
                                {
                                    //Itinerario 
                                    var segmentos = itemMisc.ruta.Split('-').ToList();

                                    for (int i = 0; i < segmentos.Count - 1; i++)
                                    {
                                        var from = segmentos.ElementAt(i).Trim();
                                        var to = segmentos.ElementAt(i + 1).Trim();
                                        RM_DAL.InsertItineraryData(FileDetailId, from, to);
                                    }
                                }
                                else
                                {
                                    //Thirdpartyplanss
                                    RM_DAL.InsertThirdpartyPlans(FileDetailId, itemMisc.Observaciones, PNR, itemMisc.id_Proveedor, itemMisc.PaxAdd);
                                }
                            }
                        }

                        #endregion

                        //Validate Card 

                        foreach (Payment itemPay in itemPassenger.Payments)
                        {
                            int CardId = 0;
                            int FPTACardId = 0;
                            Payments Pay = new Payments();
                            switch (itemPay.Franchise)
                            {
                                case "CA":
                                    Pay.FranchiseId = 1;
                                    break;
                                case "VI":
                                    Pay.FranchiseId = 2;
                                    break;
                                case "AX":
                                    Pay.FranchiseId = 3;
                                    break;
                                case "DC":
                                    Pay.FranchiseId = 5;
                                    break;
                                case "BI":
                                    Pay.FranchiseId = 6;
                                    break;
                                case "TP":
                                    Pay.FranchiseId = 8;
                                    break;
                            }

                            Pay.CardNumber = itemPay.CardNumber;
                            Pay.ExpirationDate = itemPay.ExpirationDate.Length > 4 ? itemPay.ExpirationDate : DateTime.Now.ToShortDateString();

                            Pay.FileDetailId = FileDetailIdAIRWithIMR;
                            Pay.PaymentTypeId = itemPay.PaymentTypeId == 0 ? 2 : itemPay.PaymentTypeId;
                            if (Pay.PaymentTypeId == 1)
                            {
                                if (!String.IsNullOrEmpty(itemPay.Payments))
                                    try
                                    {
                                        decimal decimalValue;
                                        if (Decimal.TryParse(itemPay.Payments, out decimalValue))
                                            Pay.Value = cashvalue = Convert.ToDecimal(itemPay.Payments);
                                        else
                                            Pay.Value = cashvalue = itemPassenger.Tickets[0].Fares[0].Total;
                                    }
                                    catch (Exception)
                                    {
                                        Pay.Value = FWTIMRAIR;
                                    }
                                else
                                    Pay.Value = FWTIMRAIR;


                                CardId = RM_DAL.ValidateCardData(itemPay.CardNumber, itemPay.Franchise, oSaveFile.CustomerId, oSaveFile.HTC_Owner);

                                if (!oSaveFile.HTC_Owner)
                                {
                                    if (oSaveFile.FpTaM == 2)
                                    {
                                        FPTACardId = RM_DAL.ValidateCardData(oSaveFile.FPTCnumber, oSaveFile.FPFranchise, oSaveFile.CustomerId, oSaveFile.HTC_Owner);
                                    }
                                }


                                if (!oSaveFile.HTC_Owner)
                                {
                                    if (CardId == 0) //Insert Payment Card   
                                    {
                                        if (isVenezuela)
                                            Pay.CardId = RM_DAL.InsertPaymentCardData_VE(Pay);
                                        else
                                            Pay.CardId = RM_DAL.InsertPaymentCardData(Pay, oSaveFile.CustomerId);
                                    }
                                    else
                                        Pay.CardId = CardId;
                                }
                                else
                                {
                                    if (CardId == 0)
                                    {
                                        _Obsrv += "La agencia no tiene creada la TC No. " + itemPay.CardNumber + " con la franquicia " + itemPay.Franchise;
                                        RM_DAL.RollbackTrans();
                                        return false;
                                    }
                                    else
                                        Pay.CardId = CardId;
                                }
                            }
                            else
                                Pay.Value = FWTIMRAIR - cashvalue;

                            Pay.ApprovalNumber = itemPay.ApprovalNumber;
                            if (Pay.FileDetailId != 0)
                            {
                                if (isVenezuela)
                                    RM_DAL.InsertPaymentData_VE(Pay);
                                else
                                    RM_DAL.InsertPaymentData(Pay);
                            }
                            if (!oSaveFile.isxMLAir)
                            {
                                try
                                {
                                    //string TarifaAd;
                                    //Boolean objTA = TA_Backoffice(Pay.FileDetailId, oSaveFile, Pay,FPTACardId );
                                    //if (!objTA)
                                    //{
                                    //    _Obsrv += "La agencia no tiene creada la TC No. ";
                                    //    RM_DAL.RollbackTrans();
                                    //    return false;
                                    //}
                                }
                                catch (Exception ex)
                                {
                                    throw new ApplicationException(ex.Message);
                                }
                            }
                        }
                        intIA++;
                    }
                    
                    ////////////////////////
                    if (oSaveFile.isxMLAir)
                    {
                        foreach (Passenger itemPassenger in _eRecord.PassengersHotel)
                        {

                            oSaveFile.TMR = TKTVoidTRM;
                            //  oSaveFile.TMR = TodayTRM;

                            strErrorDescription = "";
                            decimal FWT = 0; //Fare With Taxes
                            decimal FWTIMRAIR = 0;
                            FileDetailId = 0;
                            #region Hoteles

                            ///HOTELES 
                            if (itemPassenger.Hotel != null) //Solo inserta si existen Hoteles
                            {
                                foreach (Hotel itemHotel in itemPassenger.Hotel)
                                {
                                    FileDetailsCheck FileDetails = new FileDetailsCheck();
                                    Hotels.Add(itemHotel);
                                    FileDetailsCheck FileDetailss = new FileDetailsCheck();
                                    FileDetails.CEmyId = EmploID;
                                    FileDetails.ReferenceValue = oSaveFile.RM_ReferenceValue;
                                    string Name = string.Empty;
                                    string LastName = string.Empty;
                                    if (itemPassenger.PassengerName.Contains("/"))
                                    {
                                        Name = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[1];
                                        LastName = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[0];
                                    }
                                    else
                                        Name = itemPassenger.PassengerName;

                                    FileDetails.PaxFirstName = Name;
                                    FileDetails.PaxLastName = LastName;
                                    FileDetails.IsAir = false;
                                    FileDetails.PaxType = itemPassenger.PassengerType;
                                    FileDetails.AmadeusValidationValue = itemHotel.AmadeusValidationValue;

                                    if (_GDSId == 1)
                                        FileDetails.SupplierId = itemHotel.Supplier;
                                    else
                                        FileDetails.SupplierId = itemHotel.Supplier;

                                    if (FileDetails.SupplierId == 0)
                                    {
                                        DocState = 3;
                                        throw new ApplicationException("Error: Proveedor no existe en la base de datos.");
                                    }
                                    FileDetails.TourCode = itemPassenger.TourCode;
                                    // FileDetails.ForeignFare = itemTicket.Fares[0].EquivalenteFare;
                                    FileDetails.ProductStateId = 2;
                                    FileDetails.TktType = string.Empty;
                                    FileDetails.SubProductId = itemHotel.Subproduct;
                                    FileDetails.ProductId = itemHotel.Product;
                                    FileDetails.FareWithTaxes = FWT = itemHotel.Fare[0].Total;
                                    FileDetails.Fare = itemHotel.Fare[0].BaseFare;
                                    //FileDetails.ForeignFare = itemHotel.Fare[0].BaseFare;
                                    if (FileDetails.FareWithTaxes != FileDetails.Fare)
                                    {
                                        //       if (Convert.ToString(itemHotel.Fare[0].Tax1) != "NO VALIDA")
                                        //        {
                                        if (RM_DAL.ValidateSubproductTaxes(Convert.ToString(itemHotel.Fare[0].Tax1), FileDetails.SubProductId) == 0)
                                        {
                                            DocState = 3;
                                            throw new ApplicationException("Error: El subproducto no tiene asociado el impuesto necesario para crear la linea correspondiente");
                                        }
                                    }
                                    //  }
                                    #region ValidateSpecialRemarks

                                    // CCostCenterId
                                    if (IsCCAct)
                                    {
                                        DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                                        if (CC.Rows.Count > 0)
                                            FileDetails.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                                        else
                                            if (!oSaveFile.DocIssuesSpecial.ContainsKey(8))
                                            oSaveFile.DocIssuesSpecial.Add(8, "");
                                    }
                                    else
                                        oSaveFile.DocIssuesSpecial.Remove(4);

                                    // CReasonCodeId
                                    if (IsTRAct)
                                    {
                                        DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                                        if (RC.Rows.Count > 0)
                                            FileDetails.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                                        else
                                            if (!oSaveFile.DocIssuesSpecial.ContainsKey(10))
                                            oSaveFile.DocIssuesSpecial.Add(10, "");
                                    }
                                    else
                                        oSaveFile.DocIssuesSpecial.Remove(7);
                                    #endregion
                                    FileDetails.Telefono = "";
                                    FileDetails.Direccion = "";
                                    FileDetails.Pasaporte = "";
                                    FileDetails.DocumentID = "";

                                    FileDetails.FileDetailId = FileDetailId = FileDetailIdAIRWithIMR = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));
                                    if (FileDetails.FileDetailId == 0)
                                    {
                                        throw new ApplicationException("Error - 2");

                                    }
                                    //          oSaveFile.FileDetails = new List<FileDetailsCheck>();
                                    oSaveFile.FileDetails.Add(FileDetails);
                                    //mkp(oSaveFile, itemHotel.FareMkp, itemHotel.FareWithTaxesMkp, itemPassenger.PassengerName, itemPassenger.PassengerName, itemPassenger.PassengerType, itemHotel.ProductMkp, itemHotel.SubproductMkp, itemHotel.IvaMkp);
                                    if (itemHotel.Fare[0].BaseFare != 0)
                                    {
                                        PricePartial(itemHotel.Fare[0].BaseFare);
                                    }


                                    if (itemHotel.Fare[0].FEE != 0)
                                    {
                                        FeePartial((itemHotel.Fare[0].FEE - itemHotel.Fare[0].IVAFEE), itemHotel.Fare[0].FEE, itemPassenger.PassengerName, itemPassenger.PassengerType, itemHotel.AmadeusValidationValue);
                                    }
                                    if (itemHotel.Fare[0].Discount != 0)
                                    {
                                        DiscountPartial((itemHotel.Fare[0].Discount), itemHotel.Fare[0].Discount, itemPassenger.PassengerName, itemPassenger.PassengerType, itemHotel.AmadeusValidationValue);
                                    }
                                    if (itemHotel.Fare[0].MKP > 1)
                                    {
                                        MkpPartial((itemHotel.Fare[0].MKP - itemHotel.Fare[0].IVAMKP), itemHotel.Fare[0].MKP, itemPassenger.PassengerName, itemPassenger.PassengerType, itemHotel.AmadeusValidationValue);
                                    }

                                    ///GENERA BLOQUEO
                                    //////if (isTktFacturado(oSaveFile))
                                    //////{
                                    //////    DocState = 3;
                                    //////    throw new ApplicationException(strErrorDescriptionRM);

                                    //////}
                                    //********** PAYMENTS **************************************
                                    Payments Pay = new Payments();
                                    var fp = itemHotel.PaymentMethodId;
                                    if (fp == 2 || fp == 3 || fp == 4)
                                    {
                                        Pay.FileDetailId = FileDetailId;
                                        Pay.Value = FWT;
                                        Pay.PaymentTypeId = fp;
                                        Pay.CardId = 0;
                                    }
                                    else
                                    {
                                        var objTarjeta = GetTarjeta(oSaveFile.CustomerId).Tables[0];
                                        Pay.CardId = objTarjeta.Rows[0].Field<Int32>("ID");
                                        Pay.CardNumber = objTarjeta.Rows[0].Field<string>("Number");
                                        Pay.ExpirationDate = objTarjeta.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                                        Pay.Value = FWT;
                                        Pay.FileDetailId = FileDetailId;
                                        Pay.PaymentTypeId = fp;
                                        Pay.ApprovalNumber = string.Empty;
                                    }

                                    RM_DAL.InsertPaymentData(Pay);

                                    //**** TAXES **********************************************
                                    if (itemHotel.Fare[0].Value1 != Convert.ToDecimal(0.00))//IVA
                                    {
                                        if (Convert.ToString(itemHotel.Fare[0].Tax1) != "NO VALIDA")
                                        {
                                            FileTaxes ft = new FileTaxes();
                                            ft.TaxCode = Convert.ToString(itemHotel.Fare[0].Tax1);
                                            ft.Value = Convert.ToString(itemHotel.Fare[0].Value1);
                                            ft.FileDetailId = FileDetailId;
                                            ft.Base = itemHotel.Fare[0].BaseFare;
                                            InsertTaxes(ft);
                                        }
                                    }

                                    RM_DAL.InsertTicketData(FileDetails);
                                    int intSubProductType = Convert.ToInt32(RM_DAL.LoadProductType(itemHotel.Supplier));
                                    RM_DAL.InsertThirdpartyPlansHotel(FileDetailId, itemHotel.Supplier, itemHotel.AdultsNumber, itemHotel.ChildrenNumber, itemHotel.Accomodation, itemHotel.Feeding, itemHotel.Nights, itemHotel.Days, Convert.ToDateTime(itemHotel.InitialDate), Convert.ToDateTime(itemHotel.FinalDate), oSaveFile.ServiceOrder);
                                }
                            }
                            //HOTELES
                            #endregion
                        }

                        ////////////////////////

                        foreach (Passenger itemPassenger in _eRecord.PassengersExtras)
                        {

                            oSaveFile.TMR = TKTVoidTRM;
                            // oSaveFile.TMR = TodayTRM;

                            strErrorDescription = "";
                            decimal FWT = 0; //Fare With Taxes
                            decimal FWTIMRAIR = 0;
                            FileDetailId = 0;
                            #region Extras

                            ///EXTRAS 
                            if (itemPassenger.Extras != null) //Solo inserta si existen Hoteles
                            {
                                foreach (Extras itemExtras in itemPassenger.Extras)
                                {
                                    FileDetailsCheck FileDetails = new FileDetailsCheck();
                                    Extras.Add(itemExtras);
                                    FileDetailsCheck FileDetailss = new FileDetailsCheck();
                                    FileDetails.CEmyId = EmploID;
                                    FileDetails.ReferenceValue = oSaveFile.RM_ReferenceValue;
                                    string Name = string.Empty;
                                    string LastName = string.Empty;
                                    if (itemPassenger.PassengerName.Contains("/"))
                                    {
                                        Name = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[1];
                                        LastName = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[0];
                                    }
                                    else
                                        Name = itemPassenger.PassengerName;

                                    FileDetails.PaxFirstName = Name;
                                    FileDetails.PaxLastName = LastName;
                                    FileDetails.IsAir = false;
                                    FileDetails.PaxType = itemPassenger.PassengerType;
                                    FileDetails.AmadeusValidationValue = itemExtras.AmadeusValidationValue;

                                    if (_GDSId == 1)
                                        FileDetails.SupplierId = itemExtras.Supplier;
                                    else
                                        FileDetails.SupplierId = itemExtras.Supplier;

                                    if (FileDetails.SupplierId == 0)
                                    {
                                        DocState = 3;
                                        throw new ApplicationException("Error: Proveedor no existe en la base de datos.");
                                    }


                                    FileDetails.TourCode = itemPassenger.TourCode;
                                    // FileDetails.ForeignFare = itemTicket.Fares[0].EquivalenteFare;
                                    FileDetails.ProductStateId = 2;
                                    FileDetails.TktType = string.Empty;
                                    FileDetails.SubProductId = itemExtras.Subproduct;
                                    FileDetails.ProductId = itemExtras.Product;
                                    FileDetails.FareWithTaxes = FWT = itemExtras.Fare[0].Total;
                                    FileDetails.Fare = itemExtras.Fare[0].BaseFare;
                                    //FileDetails.ForeignFare = itemExtras.Fare[0].BaseFare;
                                    #region ValidateSpecialRemarks

                                    // CCostCenterId
                                    if (IsCCAct)
                                    {
                                        DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                                        if (CC.Rows.Count > 0)
                                            FileDetails.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                                        else
                                            if (!oSaveFile.DocIssuesSpecial.ContainsKey(8))
                                            oSaveFile.DocIssuesSpecial.Add(8, "");
                                    }
                                    else
                                        oSaveFile.DocIssuesSpecial.Remove(4);

                                    // CReasonCodeId
                                    if (IsTRAct)
                                    {
                                        DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                                        if (RC.Rows.Count > 0)
                                            FileDetails.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                                        else
                                            if (!oSaveFile.DocIssuesSpecial.ContainsKey(10))
                                            oSaveFile.DocIssuesSpecial.Add(10, "");
                                    }
                                    else
                                        oSaveFile.DocIssuesSpecial.Remove(7);
                                    #endregion
                                    FileDetails.Telefono = "";
                                    FileDetails.Direccion = "";
                                    FileDetails.Pasaporte = "";
                                    FileDetails.DocumentID = "";

                                    FileDetails.FileDetailId = FileDetailId = FileDetailIdAIRWithIMR = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));
                                    if (FileDetails.FileDetailId == 0)
                                    {
                                        throw new ApplicationException("error 1");

                                    }
                                    //    oSaveFile.FileDetails = new List<FileDetailsCheck>();
                                    oSaveFile.FileDetails.Add(FileDetails);

                                    //                     mkp(oSaveFile, itemHotel.FareMkp, itemHotel.FareWithTaxesMkp, itemPassenger.PassengerName, itemPassenger.PassengerName, itemPassenger.PassengerType, itemHotel.ProductMkp, itemHotel.SubproductMkp, itemHotel.IvaMkp);


                                    if (itemExtras.Fare[0].BaseFare != 0)
                                    {
                                        PricePartial(itemExtras.Fare[0].BaseFare);
                                    }

                                    if (itemExtras.Fare[0].FEE != 0)
                                    {
                                        bool Fee = FEEExtra(oSaveFile, (itemExtras.Fare[0].FEE - itemExtras.Fare[0].IVAFEE), itemExtras.Fare[0].FEE, itemPassenger.PassengerName, itemPassenger.PassengerName, itemPassenger.PassengerType, RM_DAL.LoadProduct(SubproductFeeEx), SubproductFeeEx, Convert.ToString((itemExtras.Fare[0].IVAFEE)), itemExtras.AmadeusValidationValue, itemExtras.Supplier);

                                    }

                                    if (itemExtras.Fare[0].MKP > 1)
                                    {
                                        MkpPartial((itemExtras.Fare[0].MKP - itemExtras.Fare[0].IVAMKP), itemExtras.Fare[0].MKP, itemPassenger.PassengerName, itemPassenger.PassengerType, itemExtras.AmadeusValidationValue);
                                    }
                                    if (itemExtras.Fare[0].Discount != 0)
                                    {
                                        DiscountPartial((itemExtras.Fare[0].Discount), itemExtras.Fare[0].Discount, itemPassenger.PassengerName, itemPassenger.PassengerType, itemExtras.AmadeusValidationValue);
                                    }

                                    ///GENERO ERROR
                                    //if (isTktFacturado(oSaveFile))
                                    //{
                                    //    DocState = 3;
                                    //    throw new ApplicationException(strErrorDescriptionRM);

                                    //}
                                    //********** PAYMENTS **************************************
                                    Payments Pay = new Payments();
                                    var fp = itemExtras.PaymentMethodId;
                                    if (fp == 2 || fp == 3 || fp == 4)
                                    {
                                        Pay.FileDetailId = FileDetailId;
                                        Pay.Value = FWT;
                                        Pay.PaymentTypeId = fp;
                                        Pay.CardId = 0;
                                    }
                                    else
                                    {
                                        var objTarjeta = GetTarjeta(oSaveFile.CustomerId).Tables[0];
                                        Pay.CardId = objTarjeta.Rows[0].Field<Int32>("ID");
                                        Pay.CardNumber = objTarjeta.Rows[0].Field<string>("Number");
                                        Pay.ExpirationDate = objTarjeta.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                                        Pay.Value = FWT;
                                        Pay.FileDetailId = FileDetailId;
                                        Pay.PaymentTypeId = fp;
                                        Pay.ApprovalNumber = string.Empty;
                                    }

                                    RM_DAL.InsertPaymentData(Pay);

                                    //**** TAXES **********************************************
                                    if (itemExtras.Fare[0].Value1 != Convert.ToDecimal(0.00))//IVA
                                    {
                                        if (Convert.ToString(itemExtras.Fare[0].Tax1) != "NO VALIDA")
                                        {
                                            FileTaxes ft = new FileTaxes();
                                            ft.TaxCode = Convert.ToString(itemExtras.Fare[0].Tax1);
                                            ft.Value = Convert.ToString(itemExtras.Fare[0].Value1);
                                            ft.FileDetailId = FileDetailId;
                                            ft.Base = itemExtras.Fare[0].BaseFare;
                                            InsertTaxes(ft);
                                        }
                                    }

                                    RM_DAL.InsertTicketData(FileDetails);
                                    int intSubProductType = Convert.ToInt32(RM_DAL.LoadProductType(itemExtras.Supplier));
                                    RM_DAL.InsertThirdpartyPlansExtras(FileDetailId, itemExtras.Supplier, oSaveFile.ServiceOrder);
                                }
                            }
                            //EXTRAS
                            #endregion
                            #endregion

                        }
                    }

                    if (FeeFare != 0)
                    {
                        bool Fee = FEE(oSaveFile, (FeeFare), FeeFareWithTaxex, FeePassenger, FeePassenger, FeeTypePassenger, RM_DAL.LoadProduct(SubproductFee), SubproductFee, Convert.ToString(FeeFareWithTaxex - FeeFare), FeeAVC);
                    }
                    if (oSaveFile.isxMLAir == true)
                    {
                        if (DiscountFare != 0)
                        {
                            bool Fee = Discount(oSaveFile, (DiscountFare), DiscountFareWithTaxex, DiscountPassenger, DiscountPassenger, DiscountTypePassenger, RM_DAL.LoadProduct(SubproductDiscount), SubproductFee, Convert.ToString(DiscountFareWithTaxex - DiscountFare), DiscountAVC);
                        }
                    }
                    if (oSaveFile.isxMLAir == true)
                    {
                        try
                        {
                            if (((MkpFareWithTaxex - Price) > 1 && _eRecord.PassengersHotel.Count > 0) || ((MkpFareWithTaxex - Price) != 0 && _eRecord.PassengersExtras.Count > 0))
                            {

                                bool Mkp = MKP(oSaveFile, (MkpFare), MkpFareWithTaxex, MkpPassenger, MkpPassenger, MkpTypePassenger, RM_DAL.LoadProduct(SubproductMarkup), SubproductMarkup, Convert.ToString(MkpFareWithTaxex - MkpFare), MkpAVC);
                            }
                        }
                        catch
                        {

                        }
                    }

                    //CJaramillo 22/02/2019 Merge Camila
                    #region TA_AgenciasOnline
                    bool _TA;
                    bool FEE_;
                    bool _FSC;
                    _TA = false;
                    FEE_ = false;
                    List<FileDetailsCheck> FDL = new List<FileDetailsCheck>();
                    if ((oSaveFile.isxMLAir != true) && (ERecord.NumFiles <= 1))
                    //if (oSaveFile.isxMLAir != true) 
                    {
                        if (oSaveFile.isWebAir && OnlineAgency_TA_FEE(1, ERecord.Passengers[0].Remarks) && hasTA)
                        {
                            _TA = true;
                            FileDetailsCheck FileDetailsTA = new FileDetailsCheck();
                            FileDetailsTA.AmadeusValidationValue = GetNameTAorFEEOnline(1);

                            DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                            if (CC.Rows.Count > 0)
                                FileDetailsTA.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                            else
                                FileDetailsTA.CCostCenterId = 0;

                            FileDetailsTA.CEmyId = EmploID;

                            DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                            if (RC.Rows.Count > 0)
                                FileDetailsTA.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                            else
                                FileDetailsTA.CReasoncodeId = 0;
                            decimal baseDiv = (100 + GetTaxValueOnline()) / 100;
                            FileDetailsTA.Fare = (oSaveFile.RM_Ta == null ? 0 : oSaveFile.RM_Ta) / baseDiv;
                            FileDetailsTA.FareWithTaxes = (oSaveFile.RM_Ta == null ? 0 : oSaveFile.RM_Ta); //+ (hasIvaTA ? (oSaveFile.RM_IvaTa == null ? 0 : oSaveFile.RM_IvaTa) : 0);
                            FileDetailsTA.ForeignFare = 0;
                            FileDetailsTA.isVenezuela = false;
                            FileDetailsTA.PaxFirstName = ERecord.Passengers[0].PassengerName.Contains('/') ? ERecord.Passengers[0].PassengerName.Split('/')[1] : ERecord.Passengers[0].PassengerName;
                            FileDetailsTA.PaxLastName = ERecord.Passengers[0].PassengerName.Contains('/') ? ERecord.Passengers[0].PassengerName.Split('/')[0] : ERecord.Passengers[0].PassengerName;
                            FileDetailsTA.PaxType = ERecord.Passengers[0].PassengerType;
                            FileDetailsTA.PaymentModified = false;
                            FileDetailsTA.ProductId = GetProductID_TA_FEE_Online(1);
                            FileDetailsTA.ProductStateId = 2;
                            FileDetailsTA.ReferenceValue = oSaveFile.RM_ReferenceValue;
                            FileDetailsTA.SupplierId = GetAgencyAsSupplierID();
                            FileDetailsTA.TourCode = "";

                            if (FileDetailsTA.PriceRefID == null)
                                FileDetailsTA.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");


                            FileDetailsTA.FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetailsTA, oSaveFile));

                            //_INSERTAR UN FileDetailId POR Ta
                            //    iNSERTAR FileTaxes
                            if (hasIvaTA)
                            {
                                FileTaxes ft = new FileTaxes();

                                ft.Base = oSaveFile.RM_Ta / baseDiv;
                                ft.FileDetailId = FileDetailsTA.FileDetailId;
                                ft.TaxCode = GetTaxCodeTAorFEEOnline(1);
                                ft.Value = (oSaveFile.RM_Ta - ft.Base).ToString();
                                //oSaveFile.RM_IvaTa.ToString();

                                RM_DAL.InsertFileTaxesData(ft);
                            }

                            // INSERTAR Payments
                            Payments Pay = new Payments();
                            int fp = 0;
                            foreach (Passenger pax in _eRecord.Passengers)
                            {
                                foreach (Payment pay in pax.Payments)
                                {
                                    if (pay.PaymentTypeId != 1)
                                        fp = 2;
                                }
                            }

                            if (fp == 2 || fp == 3 || fp == 4)
                            {
                                Pay.FileDetailId = FileDetailsTA.FileDetailId;
                                Pay.Value = FileDetailsTA.FareWithTaxes;
                                Pay.PaymentTypeId = fp;
                                Pay.CardId = 0;
                            }
                            else
                            {
                                var objTarjeta = GetTarjeta(oSaveFile.CustomerId, oSaveFile.FileId).Tables[0];

                                Pay.CardId = objTarjeta.Rows[0].Field<Int32>("ID");
                                Pay.CardNumber = objTarjeta.Rows[0].Field<string>("Number");
                                Pay.ExpirationDate = objTarjeta.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                                Pay.Value = FileDetailsTA.FareWithTaxes;
                                Pay.FileDetailId = FileDetailsTA.FileDetailId;
                                Pay.PaymentTypeId = 1;
                                Pay.ApprovalNumber = string.Empty;
                            }

                            RM_DAL.InsertPaymentData(Pay);
                            FileDetailsCheck FD;
                            FD = new FileDetailsCheck();
                            FD = FileDetailsTA;
                            FDL.Add(FD);
                        }

                        #endregion

                        #region FSCEspecial
                        if (oSaveFile.isWebAir && OnlineAgency_TA_FEE(3, ERecord.Passengers[0].Remarks) && hasFSC)
                        {
                            _FSC = true;
                            FileDetailsCheck FileDetailsTA = new FileDetailsCheck();
                            FileDetailsTA.AmadeusValidationValue = GetNameTAorFEEOnline(3);

                            DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                            if (CC.Rows.Count > 0)
                                FileDetailsTA.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                            else
                                FileDetailsTA.CCostCenterId = 0;

                            FileDetailsTA.CEmyId = EmploID;

                            DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                            if (RC.Rows.Count > 0)
                                FileDetailsTA.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                            else
                                FileDetailsTA.CReasoncodeId = 0;

                            decimal baseDiv = (100 + GetTaxValueOnline()) / 100;

                            FileDetailsTA.Fare = (oSaveFile.RM_FSC == null ? 0 : oSaveFile.RM_FSC) / baseDiv; ;
                            FileDetailsTA.FareWithTaxes = (oSaveFile.RM_FSC == null ? 0 : oSaveFile.RM_FSC);// + (hasIvaFSC ? (oSaveFile.RM_IvaFSC == null ? 0 : oSaveFile.RM_IvaFSC) : 0);
                            FileDetailsTA.ForeignFare = 0;
                            FileDetailsTA.isVenezuela = false;
                            FileDetailsTA.PaxFirstName = ERecord.Passengers[0].PassengerName.Contains('/') ? ERecord.Passengers[0].PassengerName.Split('/')[1] : ERecord.Passengers[0].PassengerName;
                            FileDetailsTA.PaxLastName = ERecord.Passengers[0].PassengerName.Contains('/') ? ERecord.Passengers[0].PassengerName.Split('/')[0] : ERecord.Passengers[0].PassengerName;
                            FileDetailsTA.PaxType = ERecord.Passengers[0].PassengerType;
                            FileDetailsTA.PaymentModified = false;
                            FileDetailsTA.ProductId = GetProductID_TA_FEE_Online(3);
                            FileDetailsTA.ProductStateId = 2;
                            FileDetailsTA.ReferenceValue = oSaveFile.RM_ReferenceValue;
                            FileDetailsTA.SupplierId = GetAgencyAsSupplierID();
                            FileDetailsTA.TourCode = "";

                            if (FileDetailsTA.PriceRefID == null)
                                FileDetailsTA.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");


                            FileDetailsTA.FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetailsTA, oSaveFile));

                            //_INSERTAR UN FileDetailId POR Ta
                            //    iNSERTAR FileTaxes
                            if (hasIvaFSC)
                            {
                                FileTaxes ft = new FileTaxes();
                                ft.Base = oSaveFile.RM_FSC / baseDiv;
                                ft.FileDetailId = FileDetailsTA.FileDetailId;
                                ft.TaxCode = GetTaxCodeTAorFEEOnline(3);
                                ft.Value = (oSaveFile.RM_FSC - ft.Base).ToString();
                                //oSaveFile.RM_IvaFSC.ToString();
                                RM_DAL.InsertFileTaxesData(ft);
                            }

                            // INSERTAR Payments
                            Payments Pay = new Payments();
                            int fp = 0;
                            foreach (Passenger pax in _eRecord.Passengers)
                            {
                                foreach (Payment pay in pax.Payments)
                                {
                                    if (pay.PaymentTypeId != 1)
                                        fp = 2;
                                }
                            }

                            if (fp == 2 || fp == 3 || fp == 4)
                            {
                                Pay.FileDetailId = FileDetailsTA.FileDetailId;
                                Pay.Value = FileDetailsTA.FareWithTaxes;
                                Pay.PaymentTypeId = fp;
                                Pay.CardId = 0;
                            }
                            else
                            {
                                var objTarjeta = GetTarjeta(oSaveFile.CustomerId, oSaveFile.FileId).Tables[0];

                                Pay.CardId = objTarjeta.Rows[0].Field<Int32>("ID");
                                Pay.CardNumber = objTarjeta.Rows[0].Field<string>("Number");
                                Pay.ExpirationDate = objTarjeta.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                                Pay.Value = FileDetailsTA.FareWithTaxes;
                                Pay.FileDetailId = FileDetailsTA.FileDetailId;
                                Pay.PaymentTypeId = 1;
                                Pay.ApprovalNumber = string.Empty;
                            }

                            RM_DAL.InsertPaymentData(Pay);
                            FileDetailsCheck FD;
                            FD = new FileDetailsCheck();
                            FD = FileDetailsTA;
                            FDL.Add(FD);
                        }
                        #endregion



                        #region fee_agenciasonline
                        if ((oSaveFile.isWebAir && OnlineAgency_TA_FEE(2, ERecord.Passengers[0].Remarks) && hasFEE) && (ERecord.NumFiles <= 1))
                        // if (oSaveFile.isWebAir && OnlineAgency_TA_FEE(2, ERecord.Passengers[0].Remarks) && hasFEE)
                        {
                            FEE_ = true;
                            FileDetailsCheck FileDetailsFEE = new FileDetailsCheck();
                            FileDetailsFEE.AmadeusValidationValue = GetNameTAorFEEOnline(2);

                            DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                            if (CC.Rows.Count > 0)
                                FileDetailsFEE.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                            else
                                FileDetailsFEE.CCostCenterId = 0;

                            FileDetailsFEE.CEmyId = EmploID;

                            DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                            if (RC.Rows.Count > 0)
                                FileDetailsFEE.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                            else
                                FileDetailsFEE.CReasoncodeId = 0;

                            if (FileDetailsFEE.PriceRefID == null)
                                FileDetailsFEE.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");

                            decimal baseDiv = (100 + GetTaxValueOnline()) / 100;
                            FileDetailsFEE.Fare = (oSaveFile.RM_Fee == null ? 0 : oSaveFile.RM_Fee) / baseDiv;
                            FileDetailsFEE.FareWithTaxes = (oSaveFile.RM_Fee == null ? 0 : oSaveFile.RM_Fee) + (hasIvaFEE ? (oSaveFile.RM_IvaFee == null ? 0 : oSaveFile.RM_IvaFee) : 0);
                            FileDetailsFEE.ForeignFare = 0;
                            FileDetailsFEE.isVenezuela = false;
                            FileDetailsFEE.PaxFirstName = ERecord.Passengers[0].PassengerName.Contains('/') ? ERecord.Passengers[0].PassengerName.Split('/')[1] : ERecord.Passengers[0].PassengerName;
                            FileDetailsFEE.PaxLastName = ERecord.Passengers[0].PassengerName.Contains('/') ? ERecord.Passengers[0].PassengerName.Split('/')[0] : ERecord.Passengers[0].PassengerName;
                            FileDetailsFEE.PaxType = ERecord.Passengers[0].PassengerType;
                            FileDetailsFEE.PaymentModified = false;
                            FileDetailsFEE.ProductId = GetProductID_TA_FEE_Online(2);
                            FileDetailsFEE.ProductStateId = 2;
                            FileDetailsFEE.ReferenceValue = oSaveFile.RM_ReferenceValue;
                            FileDetailsFEE.SupplierId = GetAgencyAsSupplierID();
                            FileDetailsFEE.TourCode = "";


                            FileDetailsFEE.FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetailsFEE, oSaveFile));

                            //_INSERTAR UN FileDetailId POR Ta
                            //    iNSERTAR FileTaxes
                            if (hasIvaFEE)
                            {
                                FileTaxes ft = new FileTaxes();
                                ft.Base = oSaveFile.RM_Fee / baseDiv;
                                ft.FileDetailId = FileDetailsFEE.FileDetailId;
                                ft.TaxCode = GetTaxCodeTAorFEEOnline(2);
                                ft.Value = (oSaveFile.RM_Fee - ft.Base).ToString();
                                //oSaveFile.RM_IvaFee.ToString();

                                RM_DAL.InsertFileTaxesData(ft);
                            }

                            // INSERTAR Payments
                            Payments Pay = new Payments();
                            int fp = 0;
                            foreach (Passenger pax in _eRecord.Passengers)
                            {
                                foreach (Payment pay in pax.Payments)
                                {
                                    if (pay.PaymentTypeId != 1)
                                        fp = 2;
                                }
                            }

                            if (fp == 2 || fp == 3 || fp == 4)
                            {
                                Pay.FileDetailId = FileDetailsFEE.FileDetailId;
                                Pay.Value = FileDetailsFEE.FareWithTaxes;
                                Pay.PaymentTypeId = fp;
                                Pay.CardId = 0;
                            }
                            else
                            {
                                var objTarjeta = GetTarjeta(oSaveFile.CustomerId, oSaveFile.FileId).Tables[0];

                                Pay.CardId = objTarjeta.Rows[0].Field<Int32>("ID");
                                Pay.CardNumber = objTarjeta.Rows[0].Field<string>("Number");
                                Pay.ExpirationDate = objTarjeta.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                                Pay.Value = FileDetailsFEE.FareWithTaxes;
                                Pay.FileDetailId = FileDetailsFEE.FileDetailId;
                                Pay.PaymentTypeId = 1
                                    ;
                                Pay.ApprovalNumber = string.Empty;
                            }

                            RM_DAL.InsertPaymentData(Pay);
                            FileDetailsCheck FD;
                            FD = new FileDetailsCheck();
                            FD = FileDetailsFEE;
                            FDL.Add(FD);
                        }


                        bool IsTAFeeOK;

                        #region TARIFA ADMINISTRATIVA TA ARCHIVOS AIR
                        decimal fee = oSaveFile.RM_Fee;
                        decimal ivaFee = oSaveFile.RM_IvaFee;

                        if (fee == 0 && ivaFee == 0)
                        {
                            TaFeeCalc.ClsTAFee TAFee = new TaFeeCalc.ClsTAFee();
                            TAFee.RM_DAL_P = RM_DAL;
                            TAFee.IsDA = true;

                            foreach (FileDetailsCheck itemFileDetail in oSaveFile.FileDetails)
                            {
                                if (!isVenezuela && itemFileDetail.SubProductId != 20 && itemFileDetail.SubProductId != 21)
                                {
                                    if (itemFileDetail.IsAir)
                                    {
                                        FileDetailsCheck FD;
                                        TAFee.FileDetailID = itemFileDetail.FileDetailId;
                                        TAFee.UdlFileName = "BackOffice.udl";
                                        TAFee.Process();

                                        //Validates TA
                                        if (TAFee.Ta && TAFee.IDTa == 0)
                                        {
                                            _Obsrv += "TA ó Fee no configurados correctamente.";
                                            //IsTAFeeOK = false;
                                            //break;
                                        }
                                        else if (TAFee.IDTa != 0)
                                        {
                                            FD = new FileDetailsCheck();
                                            FD.FileDetailId = TAFee.IDTa;
                                            FDL.Add(FD);
                                        }

                                        //Validates Fee
                                        if (TAFee.Fee && TAFee.IDFee == 0)
                                        {
                                            _Obsrv += "TA ó Fee no configurados correctamente.";
                                            //IsTAFeeOK = false;
                                            //break;
                                        }
                                        else if (TAFee.IDFee != 0)
                                        {
                                            FD = new FileDetailsCheck();
                                            FD.FileDetailId = TAFee.IDFee;
                                            FDL.Add(FD);
                                        }

                                    }
                                    else
                                    {
                                        int intSubProductType = Convert.ToInt32(RM_DAL.LoadProductType(itemFileDetail.SubProductId));
                                        if (intSubProductType == 1 || intSubProductType == 7)//Ticket
                                        {
                                            FileDetailsCheck FD;
                                            TAFee.FileDetailID = itemFileDetail.FileDetailId;
                                            TAFee.UdlFileName = "BackOffice.udl";
                                            TAFee.Process();

                                            //Validates TA
                                            if (TAFee.Ta && TAFee.IDTa == 0)
                                            {
                                                _Obsrv = "TA ó Fee no configurados correctamente.";
                                                //IsTAFeeOK = false;
                                                //break;
                                            }
                                            else if (TAFee.IDTa != 0)
                                            {
                                                FD = new FileDetailsCheck();
                                                FD.FileDetailId = TAFee.IDTa;
                                                FDL.Add(FD);
                                            }

                                            //Validates Fee
                                            if (TAFee.Fee && TAFee.IDFee == 0)
                                            {
                                                _Obsrv = "TA ó Fee no configurados correctamente.";
                                                //IsTAFeeOK = false;
                                                //break;
                                            }
                                            else if (TAFee.IDFee != 0)
                                            {
                                                FD = new FileDetailsCheck();
                                                FD.FileDetailId = TAFee.IDFee;
                                                FDL.Add(FD);
                                            }
                                        }
                                    }
                                }
                            }

                        }
                        #endregion

                        //AGREGAR DESCUENTOS A ARCHIVOS AIR AMADEUS EN CASO DE QUE VENGA EL REMAKE RM*DESCUENTO/VALOR EN EL ARCHIVO

                        RecordManagement descuentoAIR = new RecordManagement();
                        decimal descuento = oSaveFile.RM_DESCUENTO;
                        int fildeDetailId = oSaveFile.FileDetails[0].FileDetailId;

                        //oSaveFile.RM_DESCUENTO

                        if (oSaveFile.RM_DESCUENTO != null && oSaveFile.RM_DESCUENTO > 0)
                        {
                            FileDetailsCheck FD;
                            FD = new FileDetailsCheck();
                            FD.FileDetailId = Convert.ToInt32(RM_DAL.InsertFeeDiscountReference(oSaveFile.FileDetails[0].FileDetailId, oSaveFile.RM_DESCUENTO));

                            if (FD.FileDetailId > 0)
                            {
                                FDL.Add(FD);
                            }

                        }

                    }
                    #endregion

                    #region References
                    if (GenerateRef == 1)  //ACA REFERENCE
                    {
                        if (_CustomerType == 2 && oSaveFile.isWebAir) //si es WebAir & el cliente es personal(2) no hace remisión, hace factura Automatica.
                        {
                            _Obsrv += "- Cliente individual con Remisión - Genera Facturación Automática! ";
                        }
                        else
                        {
                            if (strErrorDescription != "Forma de Pago TC -  se debe modificar")
                            {
                                bool IsDomesticTRM = true;
                                bool IsOKGFG = true;
                                bool IsTAFeeOK = true;
                                if (oSaveFile.DocIssuesOptional.ContainsKey(14) || oSaveFile.DocIssuesOptional.ContainsKey(15))
                                {
                                    IsOKGFG = false;
                                    if (_Obsrv.Length > 0)
                                        _Obsrv += "- Falta Tipo de Viaje o Destino! ";
                                    else
                                        _Obsrv += "Falta Tipo de Viaje o Destino!";
                                }

                                //Validate Customer Configuration
                                if (IsCCAct)
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(4) || oSaveFile.DocIssuesSpecial.ContainsKey(8))
                                    {
                                        IsOKGFG = false;
                                        if (_Obsrv.Length > 0)
                                            _Obsrv += "- Falta Centro de Costo! ";
                                        else
                                            _Obsrv += "Falta Centro de Costo!";
                                    }
                                }

                                if (IsIdEmpAct)
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(5) || oSaveFile.DocIssuesSpecial.ContainsKey(9))
                                    {
                                        IsOKGFG = false;
                                        if (_Obsrv.Length > 0)
                                            _Obsrv += "- Falta ID de Empleado! ";
                                        else
                                            _Obsrv += "Falta ID de Empleado!";
                                    }
                                }

                                if (IsTRAct)
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(10))
                                    {
                                        IsOKGFG = false;
                                        if (_Obsrv.Length > 0)
                                            _Obsrv += "- Falta Razon de Viaje! ";
                                        else
                                            _Obsrv += "Falta Razon de Viaje!";
                                    }
                                }

                                if (IsSOAct)
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(6))
                                    {
                                        IsOKGFG = false;
                                        if (_Obsrv.Length > 0)
                                            _Obsrv += "- Falta Orden de Servicio! ";
                                        else
                                            _Obsrv += "Falta Orden de Servicio!";
                                    }
                                }

                                //Valida que los rizs esten completos para generar remision solo Venezuela
                                if (isVenezuela)
                                {
                                    if (!rizesComplete)
                                    {
                                        IsOKGFG = false;
                                        if (_Obsrv.Length > 0)
                                            _Obsrv += "- RIZ Incompletos ";
                                        else
                                            _Obsrv += "RIZ Incompletos ";
                                    }
                                }

                                if (_Obsrv.Contains("Fee no configurado"))
                                    IsOKGFG = false;

                                if (IsOKGFG)
                                {

                                    if (!oSaveFile.DocIssuesSpecial.ContainsKey(14) && !oSaveFile.DocIssuesSpecial.ContainsKey(15) && !oSaveFile.DocIssuesSpecial.ContainsKey(25))
                                    {
                                        bool ContRef = false;
                                        DateTime InvoiceCD = DateTime.Today.AddDays(-1);
                                        int Day = 0;
                                        int Month = 0;
                                        int Year = 0;

                                        if (Validate_TV(oSaveFile))
                                        {
                                            if (Validate_DT(oSaveFile))
                                            {
                                                ClosingDate = RM_DAL.ValidateDateOfClosing();
                                                InvoiceClosingDate = RM_DAL.ValidateInvoiceDateOfClosing(oSaveFile.BranchId);
                                                if (InvoiceClosingDate.Tables[0].Rows.Count > 0)
                                                {
                                                    InvoiceCD = Convert.ToDateTime(InvoiceClosingDate.Tables[0].Rows[0]["ClosingDate"].ToString());
                                                    Day = Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Day"].ToString());
                                                    Month = Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Month"].ToString());
                                                    Year = Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Year"].ToString());
                                                }
                                                else
                                                {
                                                    Day = InvoiceCD.Day;
                                                    Month = InvoiceCD.Month;
                                                    Year = InvoiceCD.Year;
                                                }

                                                if (new DateTime(Year, Month, Day) < DateTime.Today)
                                                {
                                                    if (InvoiceCD < DateTime.Today)
                                                    {
                                                        if (Tickets.Count > 0)
                                                        {
                                                            foreach (FileDetailsCheck itemTkt in oSaveFile.FileDetails)
                                                            {
                                                                if (itemTkt.TktType == "N" && oSaveFile.TMR == 0)
                                                                {
                                                                    IsDomesticTRM = false;
                                                                    break;
                                                                }
                                                                bool Exist = false;
                                                                bool ExistRef = false;
                                                                if (itemTkt.IsAir)
                                                                {
                                                                    Exist = Convert.ToBoolean(RM_DAL.ValidateStock(itemTkt).Rows[0]["Result"]);
                                                                    ExistRef = Convert.ToBoolean(RM_DAL.ValidateStockFromReference(itemTkt, oSaveFile));
                                                                }
                                                                else
                                                                    Exist = Convert.ToBoolean(RM_DAL.ValidateStock(itemTkt).Rows[0]["Result"]);

                                                                if (Exist || ExistRef)
                                                                {
                                                                    ContRef = true;
                                                                    break;
                                                                }
                                                            }


                                                            if (IsDomesticTRM)
                                                            {
                                                                if (!ContRef)
                                                                {

                                                                    if (!isVenezuela)
                                                                    {
                                                                        foreach (FileDetailsCheck itemFD in FDL)
                                                                        {
                                                                            oSaveFile.FileDetails.Add(itemFD);
                                                                        }
                                                                    }

                                                                    if (!isVenezuela)
                                                                    {
                                                                        if (IsTAFeeOK)
                                                                        {
                                                                            ReferenceID = Convert.ToInt32(RM_DAL.InsertReferenceData(oSaveFile, CustomerThirdpartyId));

                                                                            //RM_DAL.InsertReferenceDetailData(ReferenceID, FileDetailId);
                                                                            foreach (FileDetailsCheck itemTkt in oSaveFile.FileDetails)
                                                                            {
                                                                                RM_DAL.InsertReferenceDetailData(ReferenceID, itemTkt.FileDetailId);
                                                                            }
                                                                            RM_DAL.UpdateStockReference(ReferenceID);
                                                                            RM_DAL.InsertCommision(ReferenceID);
                                                                            oSaveFile.DocStatus = 2;
                                                                            Aud_TransacType = 240;
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        ReferenceID = Convert.ToInt32(RM_DAL.InsertReferenceData_VE(oSaveFile, CustomerThirdpartyId));

                                                                        //RM_DAL.InsertReferenceDetailData(ReferenceID, FileDetailId);
                                                                        //obtener los ids de los Filedetails del fileid
                                                                        DataSet dsdatos = new DataSet();
                                                                        dsdatos = RM_DAL.LoadFiledetailsfromData(oSaveFile.FileId);
                                                                        foreach (DataRow itemTkt in dsdatos.Tables[0].Rows)
                                                                        {
                                                                            RM_DAL.InsertReferenceDetailData(ReferenceID, Convert.ToInt32(itemTkt["ID"]));
                                                                        }
                                                                        RM_DAL.UpdateStockReference(ReferenceID);
                                                                        RM_DAL.InsertCommision(ReferenceID);
                                                                        oSaveFile.DocStatus = 2;
                                                                        Aud_TransacType = 240;

                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    //Observación: No se puede crear la remisión Tiquete Facturtado.      
                                                                    _Obsrv += " No se puede crear la remisión Tiquete Facturado. ";
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (!oSaveFile.DocIssuesOptional.ContainsKey(19))
                                                                {
                                                                    oSaveFile.DocIssuesOptional.Add(19, "");
                                                                    _Obsrv += " TRM no creada en el backoffice. ";
                                                                }
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        //Observación: No se puede crear la remisión porque existe un cierre de factura.                            
                                                        _Obsrv += " No se puede crear la remisión porque existe un cierre de factura.";
                                                    }
                                                }
                                            }
                                            else
                                                oSaveFile.DocIssuesOptional.Add(17, "");
                                        }
                                        else
                                            oSaveFile.DocIssuesOptional.Add(16, "");
                                    }
                                    else
                                    {
                                        foreach (var itemRMSpecial in oSaveFile.DocIssuesSpecial)
                                        {
                                            _Obsrv += string.Format("{0} - ", itemRMSpecial.Value);
                                        }
                                    }
                                }
                                else
                                    _Obsrv += " No se puede crear la remisión, falta información.";
                            }
                        }
                    }

                    #endregion


                    if (oSaveFile.DocIssues.Count != 0 || oSaveFile.DocIssuesOptional.Count != 0 || oSaveFile.DocIssuesSpecial.Count != 0)
                    {
                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssues)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, FileId);
                            _DocState = 2;
                        }

                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssuesOptional)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, FileId);
                            //_DocState = 2;
                        }

                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssuesSpecial)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, FileId);
                            if (isVenezuela)
                            {
                                if (CustomerType == 2)
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(4))
                                        _DocState = 2;
                                }
                            }
                            else
                            {

                                if (CustomerType == 3)
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(4) || oSaveFile.DocIssuesSpecial.ContainsKey(40))
                                        _DocState = 2;
                                }
                                else
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(40))
                                    {
                                        _DocState = 2;

                                        oSaveFile.DocStatus = 2;
                                    }
                                }
                            }
                        }
                    }
                    else
                        _DocState = 1;

                    if (oSaveFile.DocIssuesSpecial.Count == 0)
                    {
                        if (oSaveFile.DocIssues.Count == 0)
                            if (GenerateRef == 1 && ReferenceID != 0)
                                oSaveFile.DocStatus = 2;
                            else
                                oSaveFile.DocStatus = 4;

                    }

                    //Insert FADocumentTrace
                    RM_DAL.InsertFADocumentTrace(FileId, oSaveFile.DocStatus, Aud_TransacType, ReferenceID);
                    RM_DAL.CommitTrans();
                    //GENERA FACTURACION ONLINE
                    ClosingDate = RM_DAL.ValidateDateOfClosing();
                    InvoiceClosingDate = RM_DAL.ValidateInvoiceDateOfClosing(oSaveFile.BranchId);
                    bool OnlineAgencyConfig;
                    bool MultiplesAIRConfig;

                    if (oSaveFile.isxMLAir)
                    {

                        TKTVoidTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, false)));
                        TodayTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, true)));
                        OnlineAgencyConfig = OnlineAgencyConfigXMLOK(oSaveFile);
                        MultiplesAIRConfig = false;
                    }
                    else
                    {
                        OnlineAgencyConfig = OnlineAgencyConfigOK(ERecord.Passengers[0].Remarks, oSaveFile);
                        MultiplesAIRConfig = MultiplesAIRConfigOK(ERecord.Passengers[0].Remarks, oSaveFile);
                    }

                    if (OnlineAgencyConfig && oSaveFile.DocStatus == 4 && oSaveFile.isWebAir && (CustomerValidateResult == 1 || CustomerValidateResult == 2 || CustomerValidateResult == 5) && ClosingDateOK(ClosingDate, InvoiceClosingDate) && !isTktFacturado(oSaveFile) && !(_CustomerType == 3 && _GenerateRef == 1) == true)
                    {
                        string response = string.Empty;
                        AmadeusLATAM.MBO.AutomatedDocuments.Entities.Invoice oinvoice = new AmadeusLATAM.MBO.AutomatedDocuments.Entities.Invoice();
                        oinvoice.PcName = Environment.MachineName;
                        oinvoice.FileId = FileId;
                        oinvoice.hasStock = true; //Validar si maneja Stock ?????????????????????????????????????????
                        if (oinvoice.hasStock)
                        {
                            oinvoice.stock.SerieNumber = oSaveFile.FileDetails[0].AmadeusValidationValue.Substring(0, 4);
                            oinvoice.stock.TicketNumber = oSaveFile.FileDetails[0].AmadeusValidationValue.Substring(5, oSaveFile.FileDetails[0].AmadeusValidationValue.Length - 5);
                            oinvoice.stock.UseSupplierId = oSaveFile.FileDetails[0].SupplierId;
                            oinvoice.stock.ProductStateId = 1;
                            if (oSaveFile.FileDetails[0].SubProductId == 3)
                            {
                                oinvoice.stock.StockTypeId = 1;
                            }
                            else
                            {
                                if (oSaveFile.FileDetails[0].SubProductId == 96)
                                {
                                    oinvoice.stock.StockTypeId = 2;
                                }
                                else
                                {
                                    oinvoice.stock.StockTypeId = 4;
                                }
                            }

                        }

                        oinvoice.TipoDoc = oSaveFile.cust.TipoDoc;
                        oinvoice.NumDoc = oSaveFile.cust.NumDoc;
                        oinvoice.OS = oSaveFile.ServiceOrder;
                        oinvoice.balance.BalanceValue = RM_DAL.GetDecimalValue(oSaveFile.RM_Ta.ToString()) + RM_DAL.GetDecimalValue(oSaveFile.RM_IvaTa.ToString()) +
                                                RM_DAL.GetDecimalValue(oSaveFile.RM_Fee.ToString()) + RM_DAL.GetDecimalValue(oSaveFile.RM_IvaFee.ToString());
                        oinvoice.rmTv = oSaveFile.SalesTypeId;
                        oinvoice.rmDt = oSaveFile.DestinationId;

                        //ClientWS clientWs = new ClientWS();
                        //try
                        //{
                        //    clientWs.TestCUFEWS();
                        //}
                        //catch (Exception ex)
                        //{
                        //    if (ex.Message.Contains("Unable to connect to the remote server"))
                        //    {
                        //        strErrorDescriptionRM = "ERROR: No se cuenta con acceso al microservicio para la generacion del CUFE";
                        //        this.microservicio = false;
                        //    }
                        //}

                        //CJaramillo [EB] 18/01/2019 - Se genera transaccion con DB Component
                        string mstrUdlFileName = "BackOffice.udl";
                        Boolean transactionFinished = false;
                        Boolean transactionCommited = false;
                        DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                        odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + mstrUdlFileName;

                        if (odb.OpenCx_Tx() && generateInvoice)
                        {
                            odb.BeginTrans();
                            try
                            {
                                if (this.microservicio != false)
                                {
                                    if (!MultiplesAIRConfig)
                                    {

                                        //response = RM_DAL.GeneraFacturaOnline(oinvoice);
                                        response = GeneraFacturaOnline(oinvoice, odb);
                                    }
                                    else
                                    {
                                        oinvoice.NumArchivos = ERecord.NumTotalFile;
                                        //response = RM_DAL.GeneraFacturaOnlinePNR(oinvoice);
                                        response = GeneraFacturaOnlinePNR(oinvoice, odb);
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                odb.RollBackTrans();
                                transactionFinished = true;
                                strErrorDescriptionRM += "_Error generando factura." + ex.Message;
                            }
                            int contingencia;
                            string strErrorDescriptionRMTemp = "";
                            if (response.StartsWith("OKELECTRONICA"))
                            {
                                contingencia = 0;
                                strErrorDescriptionRMTemp = "_Factura No. " + response.Split('_')[2] + " generada exitosamente!. ";

                                //Genera Recibo de Caja      

                                IntegraRCOnline.clsRCOnline rco = new IntegraRCOnline.clsRCOnline();
                                rco.UdlFileName = "BackOffice.udl";
                                rco.TravelAgencyBranchID = oSaveFile.AgencyBranchId;

                                rco.CompanyID = RM_DAL.GetCompanyID();


                                try
                                {
                                    DataSet dtEnabledEB = RM_DAL.ValidateEnabledElectronicBilling();
                                    Boolean enabledEB = false;
                                    if (dtEnabledEB != null)
                                    {
                                        if (dtEnabledEB.Tables.Count > 0)
                                        {
                                            if (dtEnabledEB.Tables[0].Rows.Count > 0)
                                            {
                                                enabledEB = Convert.ToBoolean(dtEnabledEB.Tables[0].Rows[0]["HandleEB"]);
                                            }
                                        }
                                    }

                                    if (enabledEB)
                                    {

                                        clsInvoice objBilling = new clsInvoice();
                                        objBilling.Id = Convert.ToInt32(response.Split('_')[1]);
                                        objBilling.Number = response.Split('_')[2];
                                        Boolean alkosto = false;
                                        string cufe = "";
                                        if (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto"))
                                        {
                                            if (ConfigurationManager.AppSettings["alkosto"].ToString().Equals("1"))
                                            {
                                                alkosto = true;
                                            }
                                        }

                                        if (!objBilling.GenerateCUFEV2(odb, alkosto, ref cufe, contingencia))
                                        {
                                            odb.RollBackTrans();
                                            transactionFinished = true;
                                            strErrorDescriptionRM += "_Error generando CUFE.";
                                        }
                                        else
                                        {
                                            objBilling.Cufe = cufe;
                                            odb.CommmitTrans();
                                            transactionFinished = true;
                                            transactionCommited = true;
                                            try
                                            {


                                                //CJAramillo 11/06/2019 - Se identifica si se genera o no el CUFE
                                                if (objBilling.Cufe != null && objBilling.Cufe != "")
                                                {

                                                    Print print = new InvoicePrinting();
                                                    objBilling.generateQrImage(objBilling.Id, objBilling.Cufe);
                                                    //GenerarPDF pdf = new Print.GenerarPDF();
                                                    //Byte[] pdfFile = pdf.crearPDF(Convert.ToInt32(response.Split('_')[1]));
                                                    Byte[] pdfFile = print.GeneratePrinting(Convert.ToInt32(response.Split('_')[1]));
                                                    int DocumentID;
                                                    string Error;
                                                    Error = "";
                                                    if (contingencia == 1)
                                                        DocumentID = 82;
                                                    else
                                                        DocumentID = 1;
                                                    if (alkosto)
                                                    {

                                                        ModelInvoice modelInv = new ModelInvoice();
                                                        modelInv.Invoiceid = objBilling.Id.ToString();
                                                        modelInv.InvoiceNumber = objBilling.Number;
                                                        modelInv.setModel(Util.ValidatePhase2() ? 2 : 1, contingencia);
                                                        modelInv.updateProcessWS();
                                                        Error = modelInv.callWsEBRobot(Util.ValidatePhase2() ? 2 : 1, DocumentID, objBilling.Number, oSaveFile.CreationDate.ToString());
                                                        strErrorDescriptionRM += Error;
                                                    }

                                                    if (String.IsNullOrEmpty(Error))
                                                        objBilling.generateGraphicRepresentation(8, pdfFile, alkosto, objBilling.Id);
                                                    strErrorDescriptionRM += strErrorDescriptionRMTemp;
                                                }
                                                else
                                                {
                                                    strErrorDescriptionRM += "_Error consumiendo servicio de generacion de CUFE.";
                                                }

                                            }
                                            catch (Exception ex)

                                            {
                                                strErrorDescriptionRM += "_Error generando representacion grafica." + ex.Message;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        strErrorDescriptionRM += strErrorDescriptionRMTemp;
                                        odb.CommmitTrans();
                                        transactionFinished = true;
                                        transactionCommited = true;
                                    }

                                }
                                catch (Exception ex)
                                {
                                    odb.RollBackTrans();
                                    transactionFinished = true;
                                    strErrorDescriptionRM += "_Error generando CUFE." + ex.Message;
                                }


                                /*CJaramillo [EB] se utilizan las DLL de integra
                                clsInvoice billing_ = new clsInvoice();
                                //billing_.mstrUdlFileName = "Backoffice.udl";
                                billing_.Id = Convert.ToInt32(response.Split('_')[1]);
                                billing_.Number = response.Split('_')[2];

                                try
                                {
                                    billing_.GenerateCUFE();
                                    GenerarPDF pdf = new Print.GenerarPDF();
                                    //string pdf_;
                                    Byte[] pdfFile=pdf.crearPDF(Convert.ToInt32(response.Split('_')[1]));
                                    //billing_.generateGraphicRepresentation(8, GetPDFFile());
                                    billing_.
                                    (8, pdfFile);



                                }
                                catch (Exception ex)
                                {
                                    strErrorDescriptionRM += ex.Message;
                                }
                                */
                                if (transactionCommited)
                                {
                                    if (ERecord.Passengers[0].Payments.Count == 1)
                                    {
                                        if (rc)
                                        {
                                            if ((ERecord.Passengers[0].Payments[0].PaymentTypeId == PaymentRc) || (PaymentRc == 3))
                                            {

                                                if (!rco.Save(Convert.ToInt32(response.Split('_')[1])))
                                                    strErrorDescriptionRM += rco.ErrorDes;
                                                else
                                                {
                                                    strErrorDescriptionRM += " Recibo de caja numero: " + rco.DocumentNumber + ". ";
                                                    RM_DAL.SaveAuditLogWT(new AmadeusLATAM.MBO.AutomatedDocuments.Entities.AuditLog() { DocumentValue = rco.DocumentNumber, TransTypeCode = 156, TransDate = DateTime.Now, UserName = "ROBOT_USER" });
                                                }
                                            }

                                            else
                                                strErrorDescriptionRM += " Recibo de caja no creado, forma de pago diferente a la configurada en agencia Online.";
                                        }
                                        else
                                            strErrorDescriptionRM += " Configuracion de agencia Online no permite generar recibo de caja.";
                                    }
                                    else
                                    {
                                        strErrorDescriptionRM += "No se pudo Crear Recibo de caja porque la factura tiene mas una Forma de Pago";
                                        RM_DAL.SaveAuditLogWT(new AmadeusLATAM.MBO.AutomatedDocuments.Entities.AuditLog() { DocumentValue = rco.DocumentNumber, TransTypeCode = 156, TransDate = DateTime.Now, UserName = "ROBOT_USER" });
                                    }
                                }
                            }
                            else
                            {

                                if (response.StartsWith("OKCONTINGENGIA"))
                                {
                                    contingencia = 2;
                                    strErrorDescriptionRM += "_Factura No. " + response.Split('_')[2] + " en contingencia generada exitosamente!. ";

                                    //Genera Recibo de Caja      
                                    IntegraRCOnline.clsRCOnline rco = new IntegraRCOnline.clsRCOnline();
                                    rco.UdlFileName = "BackOffice.udl";
                                    rco.TravelAgencyBranchID = oSaveFile.AgencyBranchId;

                                    rco.CompanyID = RM_DAL.GetCompanyID();


                                    try
                                    {
                                        DataSet dtEnabledEB = RM_DAL.ValidateEnabledElectronicBilling();
                                        Boolean enabledEB = false;
                                        if (dtEnabledEB != null)
                                        {
                                            if (dtEnabledEB.Tables.Count > 0)
                                            {
                                                if (dtEnabledEB.Tables[0].Rows.Count > 0)
                                                {
                                                    enabledEB = Convert.ToBoolean(dtEnabledEB.Tables[0].Rows[0]["HandleEB"]);
                                                }
                                            }
                                        }



                                        odb.CommmitTrans();
                                        transactionFinished = true;
                                        transactionCommited = true;


                                    }
                                    catch (Exception ex)
                                    {
                                        odb.RollBackTrans();
                                        transactionFinished = true;
                                        strErrorDescriptionRM += "_Error generando CUFE." + ex.Message;
                                    }



                                    if (transactionCommited)
                                    {
                                        if (ERecord.Passengers[0].Payments.Count == 1)
                                        {
                                            if (rc)
                                            {
                                                if ((ERecord.Passengers[0].Payments[0].PaymentTypeId == PaymentRc) || (PaymentRc == 3))
                                                {

                                                    if (!rco.Save(Convert.ToInt32(response.Split('_')[1])))
                                                        strErrorDescriptionRM += rco.ErrorDes;
                                                    else
                                                    {
                                                        strErrorDescriptionRM += " Recibo de caja numero: " + rco.DocumentNumber + ". ";
                                                        RM_DAL.SaveAuditLogWT(new AmadeusLATAM.MBO.AutomatedDocuments.Entities.AuditLog() { DocumentValue = rco.DocumentNumber, TransTypeCode = 156, TransDate = DateTime.Now, UserName = "ROBOT_USER" });
                                                    }
                                                }

                                                else
                                                    strErrorDescriptionRM += " Recibo de caja no creado, forma de pago diferente a la configurada en agencia Online.";
                                            }
                                            else
                                                strErrorDescriptionRM += " Configuracion de agencia Online no permite generar recibo de caja.";
                                        }
                                        else
                                        {
                                            strErrorDescriptionRM += "No se pudo Crear Recibo de caja porque la factura tiene mas una Forma de Pago";
                                            RM_DAL.SaveAuditLogWT(new AmadeusLATAM.MBO.AutomatedDocuments.Entities.AuditLog() { DocumentValue = rco.DocumentNumber, TransTypeCode = 156, TransDate = DateTime.Now, UserName = "ROBOT_USER" });
                                        }
                                    }
                                }
                                else
                                {
                                    if (response.StartsWith("OKCONTINGENCIADIAN"))
                                    {
                                        contingencia = 1;
                                        strErrorDescriptionRM += "_Factura No. " + response.Split('_')[2] + "en Contingencia DIAN generada exitosamente!. ";

                                        //Genera Recibo de Caja      
                                        IntegraRCOnline.clsRCOnline rco = new IntegraRCOnline.clsRCOnline();
                                        rco.UdlFileName = "BackOffice.udl";
                                        rco.TravelAgencyBranchID = oSaveFile.AgencyBranchId;

                                        rco.CompanyID = RM_DAL.GetCompanyID();


                                        try
                                        {
                                            DataSet dtEnabledEB = RM_DAL.ValidateEnabledElectronicBilling();
                                            Boolean enabledEB = false;
                                            if (dtEnabledEB != null)
                                            {
                                                if (dtEnabledEB.Tables.Count > 0)
                                                {
                                                    if (dtEnabledEB.Tables[0].Rows.Count > 0)
                                                    {
                                                        enabledEB = Convert.ToBoolean(dtEnabledEB.Tables[0].Rows[0]["HandleEB"]);
                                                    }
                                                }
                                            }

                                            if (enabledEB)
                                            {

                                                clsInvoice objBilling = new clsInvoice();
                                                objBilling.Id = Convert.ToInt32(response.Split('_')[1]);
                                                objBilling.Number = response.Split('_')[2];
                                                Boolean alkosto = false;
                                                string cufe = "";
                                                if (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto"))
                                                {
                                                    if (ConfigurationManager.AppSettings["alkosto"].ToString().Equals("1"))
                                                    {
                                                        alkosto = true;
                                                    }
                                                }

                                                if (!objBilling.GenerateCUFEV2(odb, alkosto, ref cufe, contingencia))
                                                {
                                                    odb.RollBackTrans();
                                                    transactionFinished = true;
                                                    strErrorDescriptionRM += "_Error generando CUFE.";
                                                }
                                                else
                                                {
                                                    objBilling.Cufe = cufe;
                                                    odb.CommmitTrans();
                                                    transactionFinished = true;
                                                    transactionCommited = true;
                                                    try
                                                    {


                                                        //CJAramillo 11/06/2019 - Se identifica si se genera o no el CUFE
                                                        if (objBilling.Cufe != null && objBilling.Cufe != "")
                                                        {

                                                            Print print = new InvoicePrinting();
                                                            objBilling.generateQrImage(objBilling.Id, objBilling.Cufe);
                                                            //GenerarPDF pdf = new Print.GenerarPDF();
                                                            //Byte[] pdfFile = pdf.crearPDF(Convert.ToInt32(response.Split('_')[1]));
                                                            Byte[] pdfFile = print.GeneratePrinting(Convert.ToInt32(response.Split('_')[1]));
                                                            int DocumentID;
                                                            string Error;
                                                            Error = "";
                                                            if (contingencia == 1)
                                                                DocumentID = 82;
                                                            else
                                                                DocumentID = 1;
                                                            if (alkosto)
                                                            {

                                                                ModelInvoice modelInv = new ModelInvoice();
                                                                modelInv.Invoiceid = objBilling.Id.ToString();
                                                                modelInv.InvoiceNumber = objBilling.Number;
                                                                modelInv.setModel(Util.ValidatePhase2() ? 2 : 1, contingencia);
                                                                modelInv.updateProcessWS();
                                                                Error = modelInv.callWsEBRobot(Util.ValidatePhase2() ? 2 : 1, DocumentID, objBilling.Number, oSaveFile.CreationDate.ToString());
                                                                strErrorDescriptionRM += Error;
                                                            }

                                                            if (String.IsNullOrEmpty(Error))
                                                                objBilling.generateGraphicRepresentation(8, pdfFile, alkosto, objBilling.Id);
                                                        }
                                                        else
                                                        {
                                                            strErrorDescriptionRM += "_Error consumiendo servicio de generacion de CUFE.";
                                                        }

                                                    }
                                                    catch (Exception ex)

                                                    {
                                                        strErrorDescriptionRM += "_Error generando representacion grafica." + ex.Message;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                odb.CommmitTrans();
                                                transactionFinished = true;
                                                transactionCommited = true;
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            odb.RollBackTrans();
                                            transactionFinished = true;
                                            strErrorDescriptionRM += "_Error generando CUFE." + ex.Message;
                                        }


                                        /*CJaramillo [EB] se utilizan las DLL de integra
                                        clsInvoice billing_ = new clsInvoice();
                                        //billing_.mstrUdlFileName = "Backoffice.udl";
                                        billing_.Id = Convert.ToInt32(response.Split('_')[1]);
                                        billing_.Number = response.Split('_')[2];

                                        try
                                        {
                                            billing_.GenerateCUFE();
                                            GenerarPDF pdf = new Print.GenerarPDF();
                                            //string pdf_;
                                            Byte[] pdfFile=pdf.crearPDF(Convert.ToInt32(response.Split('_')[1]));
                                            //billing_.generateGraphicRepresentation(8, GetPDFFile());
                                            billing_.
                                            (8, pdfFile);



                                        }
                                        catch (Exception ex)
                                        {
                                            strErrorDescriptionRM += ex.Message;
                                        }
                                        */
                                        if (transactionCommited)
                                        {
                                            if (ERecord.Passengers[0].Payments.Count == 1)
                                            {
                                                if (rc)
                                                {
                                                    if ((ERecord.Passengers[0].Payments[0].PaymentTypeId == PaymentRc) || (PaymentRc == 3))
                                                    {

                                                        if (!rco.Save(Convert.ToInt32(response.Split('_')[1])))
                                                            strErrorDescriptionRM += rco.ErrorDes;
                                                        else
                                                        {
                                                            strErrorDescriptionRM += " Recibo de caja numero: " + rco.DocumentNumber + ". ";
                                                            RM_DAL.SaveAuditLogWT(new AmadeusLATAM.MBO.AutomatedDocuments.Entities.AuditLog() { DocumentValue = rco.DocumentNumber, TransTypeCode = 156, TransDate = DateTime.Now, UserName = "ROBOT_USER" });
                                                        }
                                                    }

                                                    else
                                                        strErrorDescriptionRM += " Recibo de caja no creado, forma de pago diferente a la configurada en agencia Online.";
                                                }
                                                else
                                                    strErrorDescriptionRM += " Configuracion de agencia Online no permite generar recibo de caja.";
                                            }
                                            else
                                            {
                                                strErrorDescriptionRM += "No se pudo Crear Recibo de caja porque la factura tiene mas una Forma de Pago";
                                                RM_DAL.SaveAuditLogWT(new AmadeusLATAM.MBO.AutomatedDocuments.Entities.AuditLog() { DocumentValue = rco.DocumentNumber, TransTypeCode = 156, TransDate = DateTime.Now, UserName = "ROBOT_USER" });
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!transactionFinished)
                                        {
                                            odb.RollBackTrans();
                                            transactionFinished = true;
                                        }

                                        if (response == "FM")
                                            strErrorDescriptionRM += "_No se pudo generar la factura ya que la configuración de facturación esta en modo 'Manual'.";
                                        else if (response == "FNC")
                                            strErrorDescriptionRM += "_Factura de cliente no creada, verifique el número del consecutivo.";
                                        else if (response == "NAD")
                                            strErrorDescriptionRM += "El número de expedientes creado para este PNR es diferente al numero de expedientes(Numero de AIR) esperado";
                                        else if (response.StartsWith("ERROR:"))
                                            strErrorDescriptionRM += "_Error en BD al generar factura automática: " + response + ".";
                                    }
                                }
                            }


                        }
                        else
                        {
                            if (!generateInvoice)
                                strErrorDescriptionRM += "";
                            else
                                strErrorDescriptionRM += "_No se logro abrir la conexion para generar la factura.";
                        }

                    }
                    else
                    {
                        if (!oSaveFile.isWebAir && invoice)
                            strErrorDescriptionRM += " Air No Online. ";

                        if (_CustomerType == 3 && _GenerateRef == 1)
                            strErrorDescriptionRM += " Cliente corporativo con configuración de Remisión. ";

                        if (oSaveFile.isWebAir)
                            strErrorDescriptionRM += " Factura Automática no Generada. ";
                        else
                        {
                            if (_CustomerType != 3 && _GenerateRef != 1)
                                strErrorDescriptionRM += " Expediente Generado. ";
                        }
                    }

                    Obsrv += strErrorDescriptionRM;
                    return true;
                }
                else
                {
                    //INICIO ************** Logica para insercion de IMRs **************************************
                    #region File
                    strErrorDescriptionRM = oSaveFile.AssignFileVars(isVenezuela, CompanyData, ref generateInvoice);
                    this.H_TC_Owner = oSaveFile.HTC_Owner;
                    _PNR = oSaveFile.PNR;
                    RM_DAL.BeginTrans();

                    //Sucursal
                    if (string.IsNullOrEmpty(oSaveFile.RM_Branch))
                    {
                        AgencyData = RM_DAL.ValidateAgencyData(oSaveFile.OID, 0);
                        if (int.Parse(AgencyData.Tables[0].Rows[0][2].ToString()) > 1)
                        {
                            oSaveFile.AgencyBranchId = Convert.ToInt32(AgencyData.Tables[0].Rows[0][1]);
                            oSaveFile.BranchId = oSaveFile.AgencyBranchId;
                        }
                        else
                        {
                            oSaveFile.AgencyBranchId = Convert.ToInt32(AgencyData.Tables[0].Rows[0][0]);
                            oSaveFile.BranchId = oSaveFile.AgencyBranchId;
                        }
                    }
                    else
                    {
                        AgencyData = RM_DAL.ValidateAgencyData(oSaveFile.OID, System.Convert.ToInt32(oSaveFile.RM_Branch));
                        if (AgencyData.Tables[0].Rows.Count > 0)
                        {
                            bool ABID = System.Convert.ToBoolean(AgencyData.Tables[0].Rows[0]["AgencyExist"]);
                            if (ABID)
                            {
                                oSaveFile.AgencyBranchId = System.Convert.ToInt32(oSaveFile.RM_Branch);
                                oSaveFile.BranchId = System.Convert.ToInt32(oSaveFile.RM_Branch);
                            }
                            else
                            {
                                oSaveFile.AgencyBranchId = oRoutesFiles.BranchId;
                                oSaveFile.BranchId = oRoutesFiles.BranchId;
                                oSaveFile.DocIssuesOptional.Add(23, "");
                            }
                        }
                    }

                    //Sales Man Data
                    if (oSaveFile.EmpSalesmanId != "0")
                    {
                        DataTable SalesManData = RM_DAL.ValidateSalesManData(oSaveFile);
                        if (SalesManData.Rows.Count > 0)
                            oSaveFile.EmpSalesmanId = SalesManData.Rows[0]["IDEmployee"].ToString();
                        else
                            oSaveFile.EmpSalesmanId = "0";
                    }

                    //CustomerData
                    CustomerData = RM_DAL.ValidateCustomerData(oSaveFile.RM_DocNum, oSaveFile.DocTypeID);
                    if (CustomerData.Tables[0].Rows.Count > 0)
                    {
                        oSaveFile.CustomerId = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerId"].ToString());
                        GenerateRef = int.Parse(CustomerData.Tables[0].Rows[0]["DocumentToGenerate"].ToString());
                        CustomerType = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerTypeId"].ToString());

                        IsCCAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HCostCenter"].ToString());
                        IsIdEmpAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HEmployees"].ToString());
                        IsTRAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HReasonCode"].ToString());
                        if (CustomerData.Tables[0].Rows[0]["HOrderonwatch"].ToString() != "")
                        {
                            IsSOAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HOrderonwatch"].ToString());

                        }
                        else
                        {
                            IsSOAct = false;
                        }
                        CustomerThirdpartyId = int.Parse(CustomerData.Tables[0].Rows[0]["ThirdPartyId"].ToString());
                        if (oSaveFile.EmpSalesmanId == "0")
                            oSaveFile.EmpSalesmanId = CustomerData.Tables[0].Rows[0]["SalesManID"].ToString();
                    }
                    else
                    {
                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(1))
                            oSaveFile.DocIssuesSpecial.Add(1, "");

                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(2))
                            oSaveFile.DocIssuesSpecial.Add(2, "");

                        oSaveFile.DocIssues.Add(24, "");
                        _DocState = 2;
                    }

                    if (oSaveFile.isxMLAir)
                    {
                        IsSOAct = true;
                    }
                    //Validate Service Order

                    if (!IsSOAct)
                        oSaveFile.DocIssuesSpecial.Remove(6);

                    if (isVenezuela)
                    {
                        if (CustomerType == 1)
                            oSaveFile.DocIssuesSpecial.Clear();
                    }
                    else
                    {
                        if (CustomerType == 2)
                            oSaveFile.DocIssuesSpecial.Clear();
                    }



                    //Agent Data

                    EmpData = RM_DAL.ValidateEmpAgentData(oSaveFile.AgentName, oSaveFile.GDS);
                    oSaveFile.EmpAgentId = 0;

                    _GDSSign = oSaveFile.AgentName;

                    if (EmpData.Tables[0].Rows.Count > 0)
                    {
                        oSaveFile.EmpAgentId = Convert.ToInt32(EmpData.Tables[0].Rows[0]["EmpAgentId"]);
                        GDSSign = EmpData.Tables[0].Rows[0]["AgentName"].ToString();
                    }
                    else
                        if (oSaveFile.CustomerId != 0)
                        oSaveFile.EmpAgentId = int.Parse(CustomerData.Tables[0].Rows[0]["AgentID"].ToString());

                    // Document Status Validation

                    if (oSaveFile.DocIssues.Count == 0 && oSaveFile.DocIssuesSpecial.Count == 0)
                    {
                        oSaveFile.DocStatus = 4;
                        _DocState = 1;
                        Aud_TransacType = 238;
                    }
                    else
                    {
                        oSaveFile.DocStatus = 1;
                        _DocState = 2;
                        Aud_TransacType = 239;
                    }

                    oSaveFile.CoinIATACode = isVenezuela ? "VEF" : "COP";

                    //Insert File
                    oSaveFile.FileId = FileId = System.Convert.ToInt32(RM_DAL.InsertFileData(oSaveFile).Tables[0].Rows[0][0]);
                    _FileID = FileId;

                    oSaveFile.SaveRemarks(_FileID);

                    #endregion

                    #region FileDetails

                    //Retrieve TRM
                    TKTVoidTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, false)));
                    TodayTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, true)));

                    //Validate Emplyee ID
                    int EmploID = 0;
                    if (IsIdEmpAct)
                    {
                        DataTable EmpIDData = RM_DAL.ValidateCustomerEmployee(oSaveFile);
                        if (EmpIDData.Rows.Count > 0)
                            EmploID = System.Convert.ToInt32(EmpIDData.Rows[0]["ID"]);
                        else
                            if (!oSaveFile.DocIssuesSpecial.ContainsKey(9))
                            oSaveFile.DocIssuesSpecial.Add(9, "");
                    }
                    else
                        oSaveFile.DocIssuesSpecial.Remove(5);

                    foreach (Passenger itemPassenger in _eRecord.Passengers)
                    {
                        decimal FWT = 0; //Fare With Taxes
                        decimal FWTIMRAIR = 0;
                        FileDetailId = 0;

                        oSaveFile.FileDetails = new List<FileDetailsCheck>();

                        #region Miscelaneos WDG

                        if (itemPassenger.Miscelaneos != null) //Solo inserta Filedetail si tiene miscelaneos
                        {

                            foreach (Miscelaneo itemMisc in itemPassenger.Miscelaneos)
                            {
                                Misces.Add(itemMisc);
                                //var a = 0;
                                //if (itemPassenger.PassengerNumber == 5)
                                //    a = 1;

                                FileDetailsCheck FileDetails = new FileDetailsCheck();
                                FileDetails.CEmyId = EmploID;
                                FileDetails.ReferenceValue = oSaveFile.RM_ReferenceValue;
                                string Name = string.Empty;
                                string LastName = string.Empty;
                                if (itemPassenger.PassengerName.Contains("/"))
                                {
                                    Name = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[1];
                                    LastName = itemPassenger.PassengerName.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries)[0];
                                }
                                else
                                    Name = itemPassenger.PassengerName;


                                FileDetails.PaxFirstName = Name;
                                FileDetails.PaxLastName = LastName;
                                FileDetails.PaxType = itemPassenger.PassengerType;
                                //FileDetails.FareWithTaxes = FWT = itemTicket.Fares[0].Total;
                                //FileDetails.Fare = itemTicket.Fares[0].EquivalenteFare ;
                                //FileDetails.ForeignFare = itemTicket.Fares[0].BaseFare;
                                FileDetails.AmadeusValidationValue = itemMisc.NroVoucher;

                                if (_GDSId == 1)
                                    FileDetails.SupplierId = itemMisc.id_Proveedor;//ValidateSupplierData(itemTicket.NumericAirline, string.Empty);
                                else
                                    FileDetails.SupplierId = itemMisc.id_Proveedor;//ValidateSupplierData(string.Empty, itemTicket.NumericAirline);

                                if (FileDetails.SupplierId == 0)
                                {
                                    DocState = 3;
                                    throw new ApplicationException("Error: Proveedor no existe en la base de datos.");
                                }


                                FileDetails.TourCode = itemPassenger.TourCode;
                                // FileDetails.ForeignFare = itemTicket.Fares[0].EquivalenteFare;
                                FileDetails.ProductStateId = 2;

                                FileDetails.TktType = string.Empty;

                                FileDetails.SubProductId = itemMisc.id_SubProducto;
                                FileDetails.ProductId = itemMisc.id_Producto;

                                FileDetails.FareWithTaxes = FWT = FWTIMRAIR = itemMisc.tarifa + itemMisc.impuesto1 + itemMisc.impuesto2 + itemMisc.impuesto3;
                                FileDetails.Fare = itemMisc.tarifa;
                                FileDetails.ForeignFare = itemMisc.tarifa;

                                #region ValidateSpecialRemarks

                                // CCostCenterId
                                if (IsCCAct)
                                {
                                    DataTable CC = RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                                    if (CC.Rows.Count > 0)
                                        FileDetails.CCostCenterId = Convert.ToInt32(CC.Rows[0]["ID"]);
                                    else
                                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(8))
                                        oSaveFile.DocIssuesSpecial.Add(8, "");

                                }
                                else
                                    oSaveFile.DocIssuesSpecial.Remove(4);

                                // CReasonCodeId
                                if (IsTRAct)
                                {
                                    DataTable RC = RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                                    if (RC.Rows.Count > 0)
                                        FileDetails.CReasoncodeId = Convert.ToInt32(RC.Rows[0]["ID"]);
                                    else
                                        if (!oSaveFile.DocIssuesSpecial.ContainsKey(10))
                                        oSaveFile.DocIssuesSpecial.Add(10, "");
                                }
                                else
                                    oSaveFile.DocIssuesSpecial.Remove(7);

                                #endregion
                                oSaveFile.TMR = oSaveFile.CreationDate.ToShortDateString() == DateTime.Now.ToShortDateString() ? TodayTRM : TKTVoidTRM;
                                FileDetails.FileDetailId = FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));
                                oSaveFile.FileDetails.Add(FileDetails);


                                //********** PAYMENTS **************************************
                                Payments Pay = new Payments();
                                var fp = itemMisc.forma_pago;
                                if (fp == 2 || fp == 3 || fp == 4)
                                {
                                    Pay.FileDetailId = FileDetailId;
                                    Pay.Value = FWT;
                                    Pay.PaymentTypeId = fp;
                                    Pay.CardId = 0;
                                }
                                else
                                {
                                    var objTarjeta = GetTarjeta(oSaveFile.CustomerId).Tables[0];
                                    if (!oSaveFile.DocIssuesOptional.ContainsKey(3))
                                        oSaveFile.DocIssuesOptional.Add(3, "");
                                    oSaveFile.DocStatus = 4;
                                    strErrorDescription = "Forma de Pago TC -  se debe modificar";

                                    Pay.CardId = objTarjeta.Rows[0].Field<Int32>("ID");
                                    Pay.CardNumber = objTarjeta.Rows[0].Field<string>("Number");
                                    Pay.ExpirationDate = objTarjeta.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                                    Pay.Value = FWT;
                                    Pay.FileDetailId = FileDetailId;
                                    Pay.PaymentTypeId = fp;
                                    Pay.ApprovalNumber = string.Empty;
                                }

                                RM_DAL.InsertPaymentData(Pay);

                                //**** TAXES **********************************************
                                if (itemMisc.impuesto1 != Convert.ToDecimal(0.00))//IVA
                                {
                                    FileTaxes ft = new FileTaxes();
                                    ft.TaxCode = "YS";
                                    ft.Value = itemMisc.impuesto1.ToString();
                                    ft.FileDetailId = FileDetailId;
                                    ft.Base = itemMisc.tarifa;
                                    InsertTaxes(ft);

                                }
                                //if (itemMisc.impuesto2 != Convert.ToDecimal(0.00)) //Combustible
                                //{
                                //    FileTaxes ft = new FileTaxes();
                                //    ft.TaxCode = "CO";
                                //    ft.Value = itemMisc.impuesto2.ToString();
                                //    ft.FileDetailId = FileDetailId;
                                //    ft.Base = itemMisc.tarifa;
                                //    InsertTaxes(ft);

                                //}
                                //if (itemMisc.impuesto3 != Convert.ToDecimal(0.00)) //OTROS
                                //{
                                //    FileTaxes ft = new FileTaxes();
                                //    ft.TaxCode = "ZZ";
                                //    ft.Value = itemMisc.impuesto3.ToString();
                                //    ft.FileDetailId = FileDetailId;
                                //    ft.Base = itemMisc.tarifa;
                                //    InsertTaxes(ft);
                                //}


                                RM_DAL.InsertTicketData(FileDetails);

                                int intSubProductType = Convert.ToInt32(RM_DAL.LoadProductType(itemMisc.id_SubProducto));
                                //Valida si el subproduct es 3 o 12  Vuelos Nal o Inter
                                //if (itemMisc.id_SubProducto == 3 || itemMisc.id_SubProducto == 12)//Ticket
                                if (intSubProductType == 1 || intSubProductType == 7)//Ticket
                                {
                                    //Itinerario 
                                    var segmentos = itemMisc.ruta.Split('-').ToList();

                                    for (int i = 0; i < segmentos.Count - 1; i++)
                                    {
                                        var from = segmentos.ElementAt(i).Trim();
                                        var to = segmentos.ElementAt(i + 1).Trim();
                                        RM_DAL.InsertItineraryData(FileDetailId, from, to);
                                    }
                                }
                                else
                                {
                                    //Thirdpartyplanss
                                    RM_DAL.InsertThirdpartyPlans(FileDetailId, itemMisc.Observaciones, PNR, itemMisc.id_Proveedor, itemMisc.PaxAdd);
                                }

                            }
                        }
                        else
                        {
                            Obsrv = "No existe linea de Miscelaneos o no cumple con el formato valido";
                            //     RM_DAL.RollbackTrans();
                            break;
                        }

                        #endregion

                        //Validate Card         
                        if (itemPassenger.Tickets != null)
                            if (itemPassenger.Tickets.Count > 0)
                            {
                                foreach (Payment itemPay in itemPassenger.Payments)
                                {
                                    int CardId = 0;
                                    Payments Pay = new Payments();
                                    switch (itemPay.Franchise)
                                    {
                                        case "CA":
                                            Pay.FranchiseId = 1;
                                            break;
                                        case "VI":
                                            Pay.FranchiseId = 2;
                                            break;
                                        case "AX":
                                            Pay.FranchiseId = 3;
                                            break;
                                        case "DC":
                                            Pay.FranchiseId = 5;
                                            break;
                                        case "BI":
                                            Pay.FranchiseId = 6;
                                            break;
                                    }

                                    Pay.CardNumber = itemPay.CardNumber;
                                    Pay.ExpirationDate = itemPay.ExpirationDate.Length > 4 ? itemPay.ExpirationDate : DateTime.Now.ToShortDateString();
                                    Pay.Value = FWT;
                                    Pay.FileDetailId = FileDetailId;
                                    Pay.PaymentTypeId = itemPay.PaymentTypeId == 0 ? 2 : itemPay.PaymentTypeId;
                                    if (Pay.PaymentTypeId == 1)
                                    {
                                        if (!oSaveFile.DocIssuesOptional.ContainsKey(3))
                                            oSaveFile.DocIssuesOptional.Add(3, "");
                                        oSaveFile.DocStatus = 1;
                                        CardId = RM_DAL.ValidateCardData(itemPay.CardNumber, itemPay.Franchise, oSaveFile.CustomerId, oSaveFile.HTC_Owner);
                                        if (CardId == 0) //Insert Payment Card                     
                                            Pay.CardId = RM_DAL.InsertPaymentCardData(Pay, oSaveFile.CustomerId);
                                        else
                                            Pay.CardId = CardId;
                                    }

                                    Pay.ApprovalNumber = itemPay.ApprovalNumber;


                                    RM_DAL.InsertPaymentData(Pay);
                                }
                            }

                    }

                    #endregion

                    //********** LOGS *************************************

                    if (oSaveFile.DocIssuesSpecial.Count == 0)
                        oSaveFile.DocStatus = 4;
                    else
                        oSaveFile.DocStatus = 1;

                    RM_DAL.InsertFADocumentTrace(FileId, oSaveFile.DocStatus, Aud_TransacType, ReferenceID);

                    //Issues
                    if (oSaveFile.DocIssues.Count != 0 || oSaveFile.DocIssuesOptional.Count != 0 || oSaveFile.DocIssuesSpecial.Count != 0)
                    {
                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssues)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, FileId);
                            _DocState = 2;
                        }

                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssuesOptional)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, FileId);
                            //_DocState = 2;
                        }

                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssuesSpecial)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, FileId);
                            if (isVenezuela)
                            {
                                if (CustomerType == 2)
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(4))
                                        _DocState = 2;
                                }
                            }
                            else
                            {
                                if (CustomerType == 3)
                                {
                                    if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(4))
                                        _DocState = 2;
                                }
                            }

                        }
                    }


                    if (GenerateRef == 1)
                    {
                        if (strErrorDescription != "Forma de Pago TC -  se debe modificar")
                        {
                            bool IsDomesticTRM = true;
                            bool IsOKGFG = true;
                            bool IsTAFeeOK = true;
                            if (oSaveFile.DocIssuesOptional.ContainsKey(14) || oSaveFile.DocIssuesOptional.ContainsKey(15))
                            {
                                IsOKGFG = false;
                            }

                            //Validate Customer Configuration
                            if (IsCCAct)
                            {
                                if (oSaveFile.DocIssuesSpecial.ContainsKey(4) || oSaveFile.DocIssuesSpecial.ContainsKey(8))
                                    IsOKGFG = false;
                            }

                            if (IsIdEmpAct)
                            {
                                if (oSaveFile.DocIssuesSpecial.ContainsKey(5) || oSaveFile.DocIssuesSpecial.ContainsKey(9))
                                    IsOKGFG = false;
                            }

                            if (IsTRAct)
                            {
                                if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(10))
                                    IsOKGFG = false;
                            }

                            if (IsSOAct)
                            {
                                if (oSaveFile.DocIssuesSpecial.ContainsKey(6))
                                    IsOKGFG = false;
                            }

                            if (IsOKGFG)
                            {

                                if (!oSaveFile.DocIssuesSpecial.ContainsKey(14) && !oSaveFile.DocIssuesSpecial.ContainsKey(15))
                                {
                                    bool ContRef = false;
                                    DateTime InvoiceCD = DateTime.Today.AddDays(-1);
                                    int Day = 0;
                                    int Month = 0;
                                    int Year = 0;

                                    if (Validate_TV(oSaveFile))
                                    {
                                        if (Validate_DT(oSaveFile))
                                        {
                                            DataSet ClosingDate = RM_DAL.ValidateDateOfClosing();
                                            DataSet InvoiceClosingDate = RM_DAL.ValidateInvoiceDateOfClosing(oSaveFile.BranchId);
                                            if (InvoiceClosingDate.Tables[0].Rows.Count > 0)
                                            {
                                                InvoiceCD = Convert.ToDateTime(InvoiceClosingDate.Tables[0].Rows[0]["ClosingDate"].ToString());
                                                Day = Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Day"].ToString());
                                                Month = Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Month"].ToString());
                                                Year = Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Year"].ToString());
                                            }
                                            else
                                            {
                                                Day = InvoiceCD.Day;
                                                Month = InvoiceCD.Month;
                                                Year = InvoiceCD.Year;
                                            }

                                            if (new DateTime(Year, Month, Day) < DateTime.Today)
                                            {
                                                if (InvoiceCD < DateTime.Today)
                                                {
                                                    if (Tickets.Count > 0)
                                                    {
                                                        foreach (FileDetailsCheck itemTkt in oSaveFile.FileDetails)
                                                        {
                                                            if (itemTkt.TktType == "N" && oSaveFile.TMR == 0)
                                                            {
                                                                IsDomesticTRM = false;
                                                                break;
                                                            }

                                                            bool Exist = Convert.ToBoolean(RM_DAL.ValidateStock(itemTkt).Rows[0]["Result"]);
                                                            bool ExistRef = Convert.ToBoolean(RM_DAL.ValidateStockFromReference(itemTkt, oSaveFile));
                                                            if (Exist || ExistRef)
                                                            {
                                                                ContRef = true;
                                                                break;
                                                            }
                                                        }

                                                        if (IsDomesticTRM)
                                                        {
                                                            if (!ContRef)
                                                            {
                                                                List<FileDetailsCheck> FDL = new List<FileDetailsCheck>();
                                                                TaFeeCalc.ClsTAFee TAFee = new TaFeeCalc.ClsTAFee();
                                                                TAFee.RM_DAL_P = RM_DAL;
                                                                TAFee.IsDA = true;
                                                                foreach (FileDetailsCheck itemFileDetail in oSaveFile.FileDetails)
                                                                {
                                                                    FileDetailsCheck FD;
                                                                    TAFee.FileDetailID = itemFileDetail.FileDetailId;
                                                                    TAFee.UdlFileName = "BackOffice.udl";
                                                                    TAFee.Process();

                                                                    //Validates TA
                                                                    if (TAFee.Ta && TAFee.IDTa == 0)
                                                                    {
                                                                        _Obsrv = "TA ó Fee no configurados correctamente.";
                                                                        //IsTAFeeOK = false;
                                                                        //break;
                                                                    }
                                                                    else if (TAFee.IDTa != 0)
                                                                    {
                                                                        FD = new FileDetailsCheck();
                                                                        FD.FileDetailId = TAFee.IDTa;
                                                                        FDL.Add(FD);
                                                                    }

                                                                    //Validates Fee
                                                                    if (TAFee.Fee && TAFee.IDFee == 0)
                                                                    {
                                                                        _Obsrv = "TA ó Fee no configurados correctamente.";
                                                                        //IsTAFeeOK = false;
                                                                        //break;
                                                                    }
                                                                    else if (TAFee.IDFee != 0)
                                                                    {
                                                                        FD = new FileDetailsCheck();
                                                                        FD.FileDetailId = TAFee.IDFee;
                                                                        FDL.Add(FD);
                                                                    }
                                                                }

                                                                foreach (FileDetailsCheck itemFD in FDL)
                                                                {
                                                                    oSaveFile.FileDetails.Add(itemFD);
                                                                }

                                                                if (IsTAFeeOK)
                                                                {
                                                                    ReferenceID = Convert.ToInt32(RM_DAL.InsertReferenceData(oSaveFile, CustomerThirdpartyId));

                                                                    RM_DAL.InsertReferenceDetailData(ReferenceID, oSaveFile.FileId);
                                                                    //foreach (FileDetailsCheck itemTkt in oSaveFile.FileDetails)
                                                                    //{
                                                                    //    RM_DAL.InsertReferenceDetailData(ReferenceID, itemTkt.FileDetailId);
                                                                    //}
                                                                    RM_DAL.UpdateStockReference(ReferenceID);
                                                                    RM_DAL.InsertCommision(ReferenceID);
                                                                    oSaveFile.DocStatus = 2;
                                                                    Aud_TransacType = 240;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                //Observación: No se puede crear la remisión Tiquete Facturtado.      
                                                                _Obsrv = "Observación: No se puede crear la remisión Tiquete Facturado.";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            oSaveFile.DocIssuesOptional.Add(19, "");
                                                            _Obsrv = "Observación: TRM no creada en el backoffice";
                                                        }
                                                    }

                                                    //Aca van los misc
                                                    if (Misces.Count > 0)
                                                    {
                                                        foreach (FileDetailsCheck itemTkt in oSaveFile.FileDetails)
                                                        {
                                                            if (itemTkt.TktType == "N" && oSaveFile.TMR == 0)
                                                            {
                                                                IsDomesticTRM = false;
                                                                break;
                                                            }

                                                            bool Exist = Convert.ToBoolean(RM_DAL.ValidateStock(itemTkt).Rows[0]["Result"]);
                                                            bool ExistRef = Convert.ToBoolean(RM_DAL.ValidateStockFromReference(itemTkt, oSaveFile));
                                                            if (Exist || ExistRef)
                                                            {
                                                                ContRef = true;
                                                                break;
                                                            }
                                                        }

                                                        if (IsDomesticTRM)
                                                        {
                                                            if (!ContRef)
                                                            {
                                                                List<FileDetailsCheck> FDL = new List<FileDetailsCheck>();
                                                                TaFeeCalc.ClsTAFee TAFee = new TaFeeCalc.ClsTAFee();
                                                                TAFee.RM_DAL_P = RM_DAL;
                                                                TAFee.IsDA = true;
                                                                foreach (FileDetailsCheck itemFileDetail in oSaveFile.FileDetails)
                                                                {
                                                                    FileDetailsCheck FD;
                                                                    TAFee.FileDetailID = itemFileDetail.FileDetailId;
                                                                    TAFee.UdlFileName = "BackOffice.udl";
                                                                    TAFee.Process();

                                                                    //Validates TA
                                                                    if (TAFee.Ta && TAFee.IDTa == 0)
                                                                    {
                                                                        _Obsrv = "TA ó Fee no configurados correctamente.";
                                                                        //IsTAFeeOK = false;
                                                                        //break;
                                                                    }
                                                                    else if (TAFee.IDTa != 0)
                                                                    {
                                                                        FD = new FileDetailsCheck();
                                                                        FD.FileDetailId = TAFee.IDTa;
                                                                        FDL.Add(FD);
                                                                    }

                                                                    //Validates Fee
                                                                    if (TAFee.Fee && TAFee.IDFee == 0)
                                                                    {
                                                                        _Obsrv = "TA ó Fee no configurados correctamente.";
                                                                        //IsTAFeeOK = false;
                                                                        //break;
                                                                    }
                                                                    else if (TAFee.IDFee != 0)
                                                                    {
                                                                        FD = new FileDetailsCheck();
                                                                        FD.FileDetailId = TAFee.IDFee;
                                                                        FDL.Add(FD);
                                                                    }
                                                                }

                                                                foreach (FileDetailsCheck itemFD in FDL)
                                                                {
                                                                    oSaveFile.FileDetails.Add(itemFD);
                                                                }

                                                                if (IsTAFeeOK)
                                                                {
                                                                    ReferenceID = Convert.ToInt32(RM_DAL.InsertReferenceData(oSaveFile, CustomerThirdpartyId));

                                                                    RM_DAL.InsertReferenceDetailData(ReferenceID, oSaveFile.FileId);
                                                                    //foreach (FileDetailsCheck itemTkt in oSaveFile.FileDetails)
                                                                    //{
                                                                    //    RM_DAL.InsertReferenceDetailData(ReferenceID, itemTkt.FileDetailId);
                                                                    //}
                                                                    RM_DAL.UpdateStockReference(ReferenceID);
                                                                    RM_DAL.InsertCommision(ReferenceID);
                                                                    oSaveFile.DocStatus = 2;
                                                                    Aud_TransacType = 240;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                //Observación: No se puede crear la remisión Tiquete Facturtado.      
                                                                _Obsrv = "Observación: No se puede crear la remisión Tiquete Facturado.";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            oSaveFile.DocIssuesOptional.Add(19, "");
                                                            _Obsrv = "Observación: TRM no creada en el backoffice";
                                                        }
                                                    }

                                                    RM_DAL.InsertFADocumentTrace(FileId, oSaveFile.DocStatus, Aud_TransacType, ReferenceID);
                                                    //fin de los misc

                                                }
                                                else
                                                {
                                                    //Observación: No se puede crear la remisión porque existe un cierre de factura.                            
                                                    _Obsrv = "Observación: No se puede crear la remisión porque existe un cierre de factura.";
                                                }
                                            }
                                        }
                                        else
                                            oSaveFile.DocIssuesOptional.Add(17, "");
                                    }
                                    else
                                        oSaveFile.DocIssuesOptional.Add(16, "");
                                }
                                else
                                {
                                    foreach (var itemRMSpecial in oSaveFile.DocIssuesSpecial)
                                    {
                                        _Obsrv += string.Format("{0} - ", itemRMSpecial.Value);
                                    }
                                }
                            }
                            else

                                _Obsrv = "Observación: No se puede crear la remisión, falta información.";
                        }
                    }

                    //FIN Issues
                    Obsrv += strErrorDescriptionRM.Length > 0 ? "_Error en RMs: " + strErrorDescriptionRM : "";
                    RM_DAL.SaveValidationLog(oSaveFile.FileName, oSaveFile.PNR, _GDSId, oSaveFile.XMLFile.ToString(), oSaveFile.FileStateId, _IsIMR, strErrorDescription + Obsrv, oSaveFile.FileId, oSaveFile.AgentName);

                    RM_DAL.CommitTrans();
                    return true;
                    //FIN ************** Logica para insercion de IMRs **************************************
                }
            }


            catch (NullReferenceException ex)
            {
                RM_DAL.RollbackTrans();
                _DocState = 3;

                throw ex;
            }



        }

        #region CJaramillo [EB] - Generacion de las facturas automaticas
        private string GeneraFacturaOnlinePNR(Entities.Invoice model, clsDbOperation odb)
        {
            try
            {
                odb.SPName = "GeneraFacturaOnline_PNRV2";
                ObjParameters = new Collection();
                odb.ResultType = clsDbOperation.enResultType.rtNonQuery;
                AddParameter("@MachineName", DbType.String, model.PcName, ParameterDirection.Input);
                AddParameter("@FileId", DbType.Int32, model.FileId.ToString(), ParameterDirection.Input);
                AddParameter("@insStock", DbType.Boolean, model.hasStock.ToString(), ParameterDirection.Input);
                AddParameter("@TipoDoc", DbType.String, model.TipoDoc.ToString(), ParameterDirection.Input);
                AddParameter("@NumDoc", DbType.String, model.NumDoc, ParameterDirection.Input);
                AddParameter("@BalanceValue", DbType.Decimal, model.balance.BalanceValue.ToString(), ParameterDirection.Input);
                AddParameter("@rmTv", DbType.Int32, model.rmTv.ToString(), ParameterDirection.Input);
                AddParameter("@NumArchivos", DbType.Int32, model.NumArchivos.ToString(), ParameterDirection.Input);
                if (model.hasStock)
                {
                    AddParameter("@SerieNumber", DbType.String, model.stock.SerieNumber, ParameterDirection.Input);
                    AddParameter("@TicketNumber", DbType.String, model.stock.TicketNumber, ParameterDirection.Input);
                    AddParameter("@UseSupplierId", DbType.Int32, model.stock.UseSupplierId.ToString(), ParameterDirection.Input);
                    AddParameter("@ProductStateId", DbType.Int32, model.stock.ProductStateId.ToString(), ParameterDirection.Input);
                    AddParameter("@StockTypeId", DbType.Int32, model.stock.StockTypeId.ToString(), ParameterDirection.Input);
                }
                AddParameter("@OS", DbType.String, model.OS, ParameterDirection.Input);
                AddParameter("@RESPONSE", DbType.String, string.Empty, ParameterDirection.Output, 1000);
                odb.ExecuteSP_Tx_Result(ref ObjParameters, false);
                return odb.getParameter_Tx("@RESPONSE").ToString();

                //connection.CreateCommand("GeneraFacturaOnline_PNR", 100000, CommandType.StoredProcedure);
                //connection.AssingParameter("@MachineName", model.PcName, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@FileId", model.FileId, DbType.Int32, ParameterDirection.Input);
                //connection.AssingParameter("@insStock", model.hasStock, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@TipoDoc", model.TipoDoc, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@NumDoc", model.NumDoc, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@BalanceValue", model.balance.BalanceValue, DbType.Decimal, ParameterDirection.Input);
                //connection.AssingParameter("@rmTv", model.rmTv, DbType.Int32, ParameterDirection.Input);
                //connection.AssingParameter("@NumArchivos", model.NumArchivos, DbType.Int32, ParameterDirection.Input);
                //if (model.hasStock)
                //{
                //    connection.AssingParameter("@SerieNumber", model.stock.SerieNumber, DbType.String, ParameterDirection.Input);
                //    connection.AssingParameter("@TicketNumber", model.stock.TicketNumber, DbType.String, ParameterDirection.Input);
                //    connection.AssingParameter("@UseSupplierId", model.stock.UseSupplierId, DbType.Int32, ParameterDirection.Input);
                //    connection.AssingParameter("@ProductStateId", model.stock.ProductStateId, DbType.Int32, ParameterDirection.Input);
                //    connection.AssingParameter("@StockTypeId", model.stock.StockTypeId, DbType.Int32, ParameterDirection.Input);
                //}
                //connection.AssingParameter("@OS", model.OS, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@RESPONSE", string.Empty, DbType.String, ParameterDirection.Output, 1000);
                //connection.ExecuteCommand();
                //return connection.GetParameter("@RESPONSE").ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string GeneraFacturaOnline(Entities.Invoice model, clsDbOperation odb)
        {
            try
            {

                odb.SPName = "GeneraFacturaOnlineV2";
                ObjParameters = new Collection();

                odb.ResultType = clsDbOperation.enResultType.rtNonQuery;
                AddParameter("@MachineName", DbType.String, model.PcName, ParameterDirection.Input);
                AddParameter("@FileId", DbType.Int32, model.FileId.ToString(), ParameterDirection.Input);
                AddParameter("@insStock", DbType.Boolean, model.hasStock.ToString(), ParameterDirection.Input);
                AddParameter("@TipoDoc", DbType.String, model.TipoDoc.ToString(), ParameterDirection.Input);
                AddParameter("@NumDoc", DbType.String, model.NumDoc, ParameterDirection.Input);
                AddParameter("@BalanceValue", DbType.Decimal, model.balance.BalanceValue.ToString(), ParameterDirection.Input);
                AddParameter("@rmTv", DbType.Int32, model.rmTv.ToString(), ParameterDirection.Input);
                if (model.hasStock)
                {
                    AddParameter("@SerieNumber", DbType.String, model.stock.SerieNumber, ParameterDirection.Input);
                    AddParameter("@TicketNumber", DbType.String, model.stock.TicketNumber, ParameterDirection.Input);
                    AddParameter("@UseSupplierId", DbType.Int32, model.stock.UseSupplierId.ToString(), ParameterDirection.Input);
                    AddParameter("@ProductStateId", DbType.Int32, model.stock.ProductStateId.ToString(), ParameterDirection.Input);
                    AddParameter("@StockTypeId", DbType.Int32, model.stock.StockTypeId.ToString(), ParameterDirection.Input);
                }
                AddParameter("@OS", DbType.String, model.OS, ParameterDirection.Input);
                AddParameter("@RESPONSE", DbType.String, string.Empty, ParameterDirection.Output, 1000);
                odb.ExecuteSP_Tx_Result(ref ObjParameters, false);
                return odb.getParameter_Tx("@RESPONSE").ToString();


                //connection.CreateCommand("GeneraFacturaOnline", 100000, CommandType.StoredProcedure);
                //connection.AssingParameter("@MachineName", model.PcName, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@FileId", model.FileId, DbType.Int32, ParameterDirection.Input);
                //connection.AssingParameter("@insStock", model.hasStock, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@TipoDoc", model.TipoDoc, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@NumDoc", model.NumDoc, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@BalanceValue", model.balance.BalanceValue, DbType.Decimal, ParameterDirection.Input);
                //connection.AssingParameter("@rmTv", model.rmTv, DbType.Int32, ParameterDirection.Input);
                //if (model.hasStock)
                //{
                //    connection.AssingParameter("@SerieNumber", model.stock.SerieNumber, DbType.String, ParameterDirection.Input);
                //    connection.AssingParameter("@TicketNumber", model.stock.TicketNumber, DbType.String, ParameterDirection.Input);
                //    connection.AssingParameter("@UseSupplierId", model.stock.UseSupplierId, DbType.Int32, ParameterDirection.Input);
                //    connection.AssingParameter("@ProductStateId", model.stock.ProductStateId, DbType.Int32, ParameterDirection.Input);
                //    connection.AssingParameter("@StockTypeId", model.stock.StockTypeId, DbType.Int32, ParameterDirection.Input);
                //}
                //connection.AssingParameter("@OS", model.OS, DbType.String, ParameterDirection.Input);
                //connection.AssingParameter("@RESPONSE", string.Empty, DbType.String, ParameterDirection.Output, 1000);
                //connection.ExecuteCommand();
                //return connection.GetParameter("@RESPONSE").ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void AddParameter(String Name, DbType Type, String Value, System.Data.ParameterDirection Direction)
        {
            //System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter 
            //{
            //    ParameterName = Name,
            //    DbType = Type,
            //    Value = Value,
            //    Direction = Direction
            //};
            System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter
            {
                ParameterName = Name,
                DbType = Type,
                Value = Value,
                Direction = Direction
            };
            ObjParameters.Add(oParam);

        }
        public void AddParameter(String Name, DbType Type, String Value, System.Data.ParameterDirection Direction, int size)
        {
            //System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter 
            //{
            //    ParameterName = Name,
            //    DbType = Type,
            //    Value = Value,
            //    Direction = Direction
            //};
            System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter
            {
                ParameterName = Name,
                DbType = Type,
                Value = Value,
                Direction = Direction,
                Size = size
            };
            ObjParameters.Add(oParam);

        }
        #endregion

        private int GetAgencyAsSupplierID()
        {
            return this.RM_DAL.GetAgencyAsSupplier_ID();
        }

        private string GetTaxCodeTAorFEEOnline(int TAorFEE)
        {
            int num = 0;
            DataRow row = this.RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0];
            switch (TAorFEE)
            {
                case 1:
                    num = row.Field<int>("SubproductTA");
                    break;
                case 2:
                    num = row.Field<int>("SubProductFEE");
                    break;
                case 3:
                    num = row.Field<int>("SubProductFSC");
                    break;
            }
            return this.RM_DAL.GetTaxCodeBySubproductID(num).Tables[0].Rows[0].Field<string>("AmadeusCode");
        }

        private string GetNameTAorFEEOnline(int TAorFEE)
        {
            string nombre = String.Empty;
            DataRow row = this.RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0];
            switch (TAorFEE)
            {
                case 1:
                    nombre = row.Field<string>("NOMBRE_TA");
                    break;
                case 2:
                    nombre = row.Field<string>("NOMBRE_FEE");
                    break;
                case 3:
                    nombre = row.Field<string>("NOMBRE_FSC");
                    break;
            }
            return nombre;
        }

        private decimal GetTaxValueOnline()
        {
            decimal num = 0;
            DataRow row = this.RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0];
            num = row.Field<decimal>("IVA_FSC_FEE_TA");
            return num;
        }

        private int GetProductID_TA_FEE_Online(int TAorFEE)
        {
            int num = 0;
            DataRow row = this.RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0];
            switch (TAorFEE)
            {
                case 1:
                    num = row.Field<int>("ProductTA");
                    break;
                case 2:
                    num = row.Field<int>("ProductFEE");
                    break;
                    break;
                case 3:
                    num = row.Field<int>("ProductFSC");
                    break;
            }
            return num;
        }

        private bool OnlineAgency_TA_FEE(int TAorFee, List<Remark> rms)
        {
            bool flag1 = true;
            DataRow row = this.RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0];
            bool flag2 = row.Field<bool>("H_TA");
            bool flag3 = row.Field<bool>("H_IVA_TA");
            bool flag4 = row.Field<bool>("H_FEE");
            bool flag5 = row.Field<bool>("H_IVA_FEE");
            bool flag6 = row.Field<bool>("H_FSC");
            bool flag7 = row.Field<bool>("H_IVA_FSC");



            switch (TAorFee)
            {
                case 1:
                    if (flag2 && rms.Find((Predicate<Remark>)(x => x.RemarkText.StartsWith("RM*TA/"))) == null)
                        flag1 = false;
                    //if (flag3 && rms.Find((Predicate<Remark>)(x => x.RemarkText.StartsWith("RM*IVATA/"))) == null)
                    //{
                    //    flag1 = false;
                    //    break;
                    //}
                    break;
                case 2:
                    if (flag4 && rms.Find((Predicate<Remark>)(x => x.RemarkText.StartsWith("RM*FEE/"))) == null)
                        flag1 = false;
                    //if (flag5 && rms.Find((Predicate<Remark>)(x => x.RemarkText.StartsWith("RM*IVAFEE/"))) == null)
                    //    flag1 = false;
                    break;
                case 3:
                    if (flag5 && rms.Find((Predicate<Remark>)(x => x.RemarkText.StartsWith("RM*FSC/"))) == null)
                        flag1 = false;
                    //if (flag7 && rms.Find((Predicate<Remark>)(x => x.RemarkText.StartsWith("RM*IVAFSC/"))) == null)
                    //    flag1 = false;
                    break;
            }
            this.hasIvaTA = flag3;
            this.hasIvaFEE = flag5;
            this.hasTA = flag2;
            this.hasFEE = flag4;
            this.hasFSC = flag6;
            this.hasIvaFSC = flag7;

            return flag1;
        }

        private bool isTktFacturado(FileCheck oSaveFile)
        {
            bool flag = false;
            DataTable dataTable = new DataTable();
            foreach (FileDetailsCheck fileDetail in oSaveFile.FileDetails)
            {
                if (Convert.ToBoolean(this.RM_DAL.ValidateStock(fileDetail).Rows[0]["Result"]) || Convert.ToBoolean(this.RM_DAL.ValidateTktBill(fileDetail).Rows[0]["Result"]))
                {
                    flag = true;
                    DataTable supplierName = this.RM_DAL.GetSupplierName(fileDetail.SupplierId);
                    this.DocState = 3;
                    this.strErrorDescriptionRM = this.strErrorDescriptionRM + "_No se puede generar Factura, Tiquete/Voucher: '" + fileDetail.AmadeusValidationValue + "' Facturado con el Proveedor: '" + supplierName.Rows[0].Field<string>("FirstName") + " " + supplierName.Rows[0].Field<string>("LastName") + "'.";
                    break;
                }
            }
            return flag;
        }

        private bool ClosingDateOK(DataSet ClosingDate, DataSet InvoiceClosingDate)
        {
            DateTime ClsDt;
            DateTime InvoiceCD;
            bool response = true;
            if (InvoiceClosingDate.Tables[0].Rows.Count > 0)
            {
                InvoiceCD = Convert.ToDateTime(InvoiceClosingDate.Tables[0].Rows[0]["ClosingDate"].ToString());
                if (InvoiceCD.AddHours(23.9999) >= DateTime.Now)
                {
                    strErrorDescriptionRM += "Se encontró Cierre de Facturación, Fecha: " + InvoiceCD.ToShortDateString() + " ";
                    response = false;
                }
            }
            if (ClosingDate.Tables[0].Rows.Count > 0)
            {
                ClsDt = new DateTime(Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Year"].ToString()),
                                     Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Month"].ToString()),
                                     Convert.ToInt32(ClosingDate.Tables[0].Rows[0]["Day"].ToString()));
                var date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
                if (ClsDt >= date)
                {
                    strErrorDescriptionRM += "Se encontró Cierre Contable, Fecha: " + ClsDt.ToShortDateString() + " ";
                    response = false;
                }
            }

            return response;
        }


        private bool OnlineAgencyConfigOK(List<Remark> rms, FileCheck obj)
        {
            bool response = true;
            DataRow dr;
            dr = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0];
            if (dr.Field<int>("ID") != -1)
            {
                invoice = dr.Field<bool>("H_Invoice");
                bool TA = dr.Field<bool>("H_TA");
                bool IvaTA = dr.Field<bool>("H_IVA_TA");
                bool FEE = dr.Field<bool>("H_FEE");
                bool ivaFEE = dr.Field<bool>("H_IVA_FEE");
                rc = dr.Field<bool>("H_RC");
                PaymentRc = dr.Field<int>("PaymentRC");
                if (obj.DocIssuesOptional.ContainsKey(19))
                {
                    strErrorDescriptionRM += String.Empty;
                    response = false;
                }
                if (!invoice)
                {
                    strErrorDescriptionRM += " Configuracion de agencia Online no permite generar factura.";
                    response = false;
                }

                if (TA && (rms.Find(x => x.RemarkText.StartsWith("RM*TA/")) == null))
                {
                    strErrorDescriptionRM += "No se encontró RM*TA o está en cero(0) y es requerido.";
                    response = false;
                }
                //if (IvaTA && rms.Find(x => x.RemarkText.StartsWith("RM*IVATA/")) == null)
                //{
                //    strErrorDescriptionRM += "No se encontró RM*IVATA y es requerido.";
                //    response = false;

                //}

                if ((rms.Find(x => x.RemarkText.StartsWith("RM*NOFACTURAR")) != null))
                {
                    strErrorDescriptionRM += "se encontro el remark RM*NOFACTURAR";
                    response = false;
                }

                if ((rms.Find(x => x.RemarkText.StartsWith("RM*NO FACTURAR")) != null))
                {
                    strErrorDescriptionRM += "se encontro el remark RM*NOFACTURAR";
                    response = false;
                }

                if (FEE && (rms.Find(x => x.RemarkText.StartsWith("RM*FEE/")) == null))
                {
                    strErrorDescriptionRM += "No se encontró RM*FEE o está en cero(0) y es requerido.";
                    response = false;
                }

                //if (ivaFEE && rms.Find(x => x.RemarkText.StartsWith("RM*IVAFEE/")) == null)
                //{
                //    strErrorDescriptionRM += "No se encontró RM*IVAFEE y es requerido.";
                //    response = false;
                //}

                if (ERecord != null)
                {
                    if ((ERecord.NumFiles < ERecord.NumTotalFile) && (ERecord.NumTotalFile > 1))
                    {
                        strErrorDescriptionRM += "El archivo hace parte de un record que contiene varios archivos ";
                        response = false;
                    }
                }


                //if ((ERecord.NumFiles == ERecord.NumTotalFile) && (ERecord.NumTotalFile > 1))
                //{
                //    strErrorDescriptionRM += "Factura multiples AIR "; //Hace parte de un AIR con mismo record pero varios Archivos
                //    response = false;
                //}
            }
            else
                response = false;

            return response;
        }


        private bool MultiplesAIRConfigOK(List<Remark> rms, FileCheck obj)
        {
            return this.ERecord.NumFiles == this.ERecord.NumTotalFile && this.ERecord.NumTotalFile > 1;
        }

        private bool OnlineAgencyConfigXMLOK(FileCheck obj)
        {
            bool flag = true;
            DataRow row = this.RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0];
            if (row.Field<int>("ID") != -1)
            {
                this.invoice = row.Field<bool>("H_Invoice");
                this.rc = row.Field<bool>("H_RC");
                this.PaymentRc = row.Field<int>("PaymentRC");
                if (obj.DocIssuesOptional.ContainsKey(19))
                {
                    this.strErrorDescriptionRM += string.Empty;
                    flag = false;
                }
                if (!this.invoice)
                {
                    this.strErrorDescriptionRM += " Configuracion de agencia Online no permite generar factura.";
                    flag = false;
                }
                if (this.IsSOAct && (obj.ServiceOrder == "" || obj.ServiceOrder == "0" || obj.ServiceOrder == null))
                {
                    if (this._Obsrv.Length > 0)
                    {
                        this.strErrorDescriptionRM += "- Falta Orden de Servicio! ";
                        flag = false;
                    }
                    else
                    {
                        this.strErrorDescriptionRM += "Falta Orden de Servicio!";
                        flag = false;
                    }
                }
            }
            else
                flag = false;
            if (this.TodayTRM == Decimal.Zero)
            {
                this.strErrorDescriptionRM += "TRM no creada en el backoffice.";
                flag = false;
            }
            if (!this.invoice)
            {
                this.strErrorDescriptionRM += " Configuracion de agencia Online no permite generar factura.";
                flag = false;
            }
            return flag;
        }

        private void InsertAditionalConjuntedDetails(FileDetailsCheck FileDetails, FileCheck file, List<AirSegment> segments, Passenger pax, bool isve, bool isChecked)
        {
            for (int index = 1; index <= this._eRecord.NumberAditionalDetailsIfConjunted; ++index)
            {
                FileDetailsCheck fileDetailsCheck = new FileDetailsCheck();
                fileDetailsCheck.ProductId = FileDetails.ProductId;
                fileDetailsCheck.SubProductId = FileDetails.SubProductId;
                fileDetailsCheck.FareWithTaxes = Decimal.Zero;
                fileDetailsCheck.Fare = Decimal.Zero;
                string str1 = FileDetails.AmadeusValidationValue.Split('-')[0];
                string str2 = (Convert.ToInt32(FileDetails.AmadeusValidationValue.Split('-')[1]) + index).ToString();
                int length = str2.Length;
                string str3 = str2.PadLeft(6, '0');
                fileDetailsCheck.AmadeusValidationValue = str1 + "-" + str3;
                fileDetailsCheck.TMR = FileDetails.TMR;
                fileDetailsCheck.PaxFirstName = FileDetails.PaxFirstName;
                fileDetailsCheck.PaxLastName = FileDetails.PaxLastName;
                fileDetailsCheck.PaxType = FileDetails.PaxType;
                fileDetailsCheck.CEmyId = FileDetails.CEmyId;
                fileDetailsCheck.CReasoncodeId = FileDetails.CReasoncodeId;
                fileDetailsCheck.CCostCenterId = FileDetails.CCostCenterId;
                fileDetailsCheck.ProductStateId = FileDetails.ProductStateId;
                fileDetailsCheck.SupplierId = FileDetails.SupplierId;
                fileDetailsCheck.PaymentModified = FileDetails.PaymentModified;
                fileDetailsCheck.ForeignFare = Decimal.Zero;
                fileDetailsCheck.TourCode = FileDetails.TourCode;
                fileDetailsCheck.DocumentID = FileDetails.DocumentID;
                fileDetailsCheck.Pasaporte = FileDetails.Pasaporte;
                fileDetailsCheck.Telefono = FileDetails.Telefono;
                fileDetailsCheck.Direccion = FileDetails.Direccion;
                fileDetailsCheck.FileDetailId = !isve ? Convert.ToInt32(this.RM_DAL.InsertFileDetailData(fileDetailsCheck, file)) : Convert.ToInt32(this.RM_DAL.InsertFileDetailData_VE(fileDetailsCheck, file));
                Payments payments = new Payments();
                payments.FranchiseId = 1;
                payments.CardNumber = (string)null;
                payments.ExpirationDate = (string)null;
                payments.Value = Decimal.Zero;
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.PaymentTypeId = 2;
                payments.CardId = new int?();
                payments.ApprovalNumber = (string)null;
                if (isve)
                    this.RM_DAL.InsertPaymentData_VE(payments);
                else
                    this.RM_DAL.InsertPaymentData(payments);
                List<FlightSegment> flightSegmentList = new List<FlightSegment>();
                foreach (AirSegment segment in segments)
                {
                    FlightSegment flightSegment1 = new FlightSegment();
                    FlightSegment flightSegment2 = flightSegment1;
                    DateTime dateTime = segment.ArrivalTime;
                    string shortTimeString1 = dateTime.ToShortTimeString();
                    flightSegment2.HourArrival = shortTimeString1;
                    FlightSegment flightSegment3 = flightSegment1;
                    dateTime = segment.DepartureTime;
                    string shortTimeString2 = dateTime.ToShortTimeString();
                    flightSegment3.HourDeparture = shortTimeString2;
                    flightSegment1.PointArrival = segment.DestinationAirportCode;
                    flightSegment1.PointDeparture = segment.OriginAirportCode;
                    flightSegmentList.Add(flightSegment1);
                }
                Ticket ticket = new Ticket();
                ticket.TicketNumber = fileDetailsCheck.AmadeusValidationValue;
                ticket.ConjutiveTicketNumber = true;
                new Fare().Taxes = (List<Tax>)null;
                if (isve)
                {
                    this.RM_DAL.InsertTicketData_VE(ticket, fileDetailsCheck, flightSegmentList, fileDetailsCheck, isChecked, ticket.ConjutiveTicketNumber);
                }
                else
                {
                    this.RM_DAL.InsertTicketDataConjunted(fileDetailsCheck);
                    this.RM_DAL.InsertCheckedTicket(fileDetailsCheck, FileDetails.AmadeusValidationValue, Decimal.Zero);
                }
                int num = 0;
                foreach (AirSegment airSegment in this._eRecord.AirSegments)
                {
                    switch (index)
                    {
                        case 1:
                            if (num > 3 && num < 8)
                            {
                                this.RM_DAL.InsertItineraryData(airSegment, fileDetailsCheck.FileDetailId);
                                break;
                            }
                            break;
                        case 2:
                            if (num > 7 && num < 12)
                            {
                                this.RM_DAL.InsertItineraryData(airSegment, fileDetailsCheck.FileDetailId);
                                break;
                            }
                            break;
                        case 3:
                            if (num > 11 && num < 16)
                            {
                                this.RM_DAL.InsertItineraryData(airSegment, fileDetailsCheck.FileDetailId);
                                break;
                            }
                            break;
                    }
                    ++num;
                }
            }
        }

        private void InsertTaxes(FileTaxes model)
        {
            this.RM_DAL.InserFIle_Taxes_byMisc(model);
        }

        private DataSet GetTarjeta(int customerId, int? fileId = null)
        {
            return this.RM_DAL.GetTarjetaByCustomerId(customerId, fileId, H_TC_Owner);

        }

        private List<string> ValidateExchengeTKT(string Line)
        {
            List<string> source = new List<string>();
            foreach (string str in ((IEnumerable<string>)Line.Split(new string[1]
            {
        "/"
            }, StringSplitOptions.RemoveEmptyEntries)).Where<string>((Func<string, bool>)(d =>
            {
                if (d.Length > 10)
                    return d.Contains("-");
                return false;
            })).Distinct<string>())
                source.Add(str.Substring(0, 14));
            return source.Distinct<string>().ToList<string>();
        }

        public bool Validate_TV(FileCheck RM_Vars)
        {
            bool flag = false;
            if (Convert.ToBoolean(this.RM_DAL.ValidateSalesType(RM_Vars.SalesTypeId)))
                flag = true;
            return flag;
        }

        public bool Validate_DT(FileCheck RM_Vars)
        {
            bool flag = false;
            if (Convert.ToBoolean(this.RM_DAL.ValidateDestination(RM_Vars.DestinationId)))
                flag = true;
            return flag;
        }

        public int ValidateSupplierData(string SupplierCode, string Acronym)
        {
            int num = 0;
            DataTable table = this.RM_DAL.ValidateSupplierData(SupplierCode, Acronym).Tables[0];
            if (table.Rows.Count > 0)
                num = int.Parse(table.Rows[0]["ID"].ToString());
            return num;
        }

        public void SaveValidationLog(string Filename, string PNR, int GDSID, string XML, int StateID, bool IsIMR, string ErrorDescription, int FileID, string GDSSign)
        {
            try
            {
                this.RM_DAL = new RecordManagement();
                this.RM_DAL.SaveValidationLog(Filename, PNR, GDSID, XML, StateID, IsIMR, ErrorDescription, FileID, GDSSign);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public FileCheck ReadInitialVars(string XML)
        {
            Boolean generateInvoice = true;
            this.RM_DAL = new RecordManagement();
            FileCheck fileCheck = new FileCheck();
            fileCheck.BranchId = this.oRoutesFiles.BranchId;
            XDocument xdocument = XDocument.Parse(XML);
            fileCheck.XMLFile = xdocument;
            bool isVen = this.oRoutesFiles.Country.StartsWith("Venezuela");
            this.strErrorDescription = fileCheck.AssignFileVars(isVen, this.CompanyData, ref generateInvoice);
            if (string.IsNullOrEmpty(fileCheck.RM_Branch))
            {
                DataSet dataSet = this.RM_DAL.ValidateAgencyData(fileCheck.OID, 0);
                if (int.Parse(dataSet.Tables[0].Rows[0][2].ToString()) > 1)
                {
                    fileCheck.AgencyBranchId = Convert.ToInt32(dataSet.Tables[0].Rows[0][1]);
                    fileCheck.BranchId = fileCheck.AgencyBranchId;
                }
                else
                {
                    fileCheck.AgencyBranchId = Convert.ToInt32(dataSet.Tables[0].Rows[0][0]);
                    fileCheck.BranchId = fileCheck.AgencyBranchId;
                }
            }
            else
            {
                DataSet dataSet = this.RM_DAL.ValidateAgencyData(fileCheck.OID, Convert.ToInt32(fileCheck.RM_Branch));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToBoolean(dataSet.Tables[0].Rows[0]["AgencyExist"]))
                    {
                        fileCheck.AgencyBranchId = Convert.ToInt32(fileCheck.RM_Branch);
                        fileCheck.BranchId = Convert.ToInt32(fileCheck.RM_Branch);
                    }
                    else
                    {
                        fileCheck.AgencyBranchId = this.oRoutesFiles.BranchId;
                        fileCheck.BranchId = this.oRoutesFiles.BranchId;
                        fileCheck.DocIssuesOptional.Add(23, "");
                    }
                }
            }
            if (fileCheck.EmpSalesmanId != "0")
            {
                DataTable dataTable = this.RM_DAL.ValidateSalesManData(fileCheck);
                fileCheck.EmpSalesmanId = dataTable.Rows.Count <= 0 ? "0" : dataTable.Rows[0]["IDEmployee"].ToString();
            }
            DataSet dataSet1 = this.RM_DAL.ValidateCustomerData(fileCheck.RM_DocNum, fileCheck.DocTypeID);
            if (dataSet1.Tables[0].Rows.Count > 0)
            {
                fileCheck.CustomerId = int.Parse(dataSet1.Tables[0].Rows[0]["CustomerId"].ToString());
                this.GenerateRef = int.Parse(dataSet1.Tables[0].Rows[0]["DocumentToGenerate"].ToString());
                this.CustomerType = int.Parse(dataSet1.Tables[0].Rows[0]["CustomerTypeId"].ToString());
                this.IsCCAct = Convert.ToBoolean(dataSet1.Tables[0].Rows[0]["HCostCenter"].ToString());
                this.IsIdEmpAct = Convert.ToBoolean(dataSet1.Tables[0].Rows[0]["HEmployees"].ToString());
                this.IsTRAct = Convert.ToBoolean(dataSet1.Tables[0].Rows[0]["HReasonCode"].ToString());
                this.IsSOAct = dataSet1.Tables[0].Rows[0]["HOrderonwatch"].ToString() != "" && Convert.ToBoolean(dataSet1.Tables[0].Rows[0]["HOrderonwatch"].ToString());
                this.CustomerThirdpartyId = int.Parse(dataSet1.Tables[0].Rows[0]["ThirdPartyId"].ToString());
                if (fileCheck.EmpSalesmanId == "0")
                    fileCheck.EmpSalesmanId = dataSet1.Tables[0].Rows[0]["AgentID"].ToString();
            }
            else
            {
                fileCheck.DocIssues.Add(24, "");
                this._DocState = 2;
            }
            if (isVen)
            {
                if (this.CustomerType != 2)
                    fileCheck.DocIssuesSpecial.Clear();
            }
            else if (this.CustomerType != 3)
                fileCheck.DocIssuesSpecial.Clear();
            if ((uint)fileCheck.EmpAgentId > 0U)
            {
                DataTable dataTable = this.RM_DAL.ValidateAgentData(fileCheck);
                fileCheck.EmpAgentId = dataTable.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable.Rows[0]["IDEmployee"].ToString());
            }
            if (fileCheck.EmpAgentId == 0)
            {
                DataSet dataSet2 = this.RM_DAL.ValidateEmpAgentData(fileCheck.AgentName, fileCheck.GDS);
                fileCheck.EmpAgentId = 0;
                this._GDSSign = fileCheck.AgentName;
                if (dataSet2.Tables[0].Rows.Count > 0)
                {
                    fileCheck.EmpAgentId = Convert.ToInt32(dataSet2.Tables[0].Rows[0]["EmpAgentId"]);
                    this.GDSSign = dataSet2.Tables[0].Rows[0]["AgentName"].ToString();
                }
                else if ((uint)fileCheck.CustomerId > 0U)
                    fileCheck.EmpAgentId = int.Parse(dataSet1.Tables[0].Rows[0]["AgentID"].ToString());
            }
            if (fileCheck.DocIssues.Count == 0)
            {
                fileCheck.DocStatus = 4;
                this._DocState = 1;
                this._Aud_TransacType = 238;
            }
            else
            {
                fileCheck.DocStatus = 1;
                this._DocState = 2;
                this._Aud_TransacType = 239;
            }
            fileCheck.TMR = Convert.ToDecimal(this.RM_DAL.GetTRM(fileCheck, false));
            return fileCheck;
        }

        public int ValidateEmployeeID(FileCheck oSaveFile)
        {
            int num = 0;
            if (this.IsIdEmpAct)
            {
                DataTable dataTable = this.RM_DAL.ValidateCustomerEmployee(oSaveFile);
                num = dataTable.Rows.Count <= 0 ? -1 : Convert.ToInt32(dataTable.Rows[0]["ID"]);
            }
            else
                oSaveFile.DocIssuesSpecial.Remove(5);
            return num;
        }

        public int ValidateCCostCenter(FileCheck oSaveFile)
        {
            int num = 0;
            if (this.IsCCAct)
            {
                DataTable dataTable = this.RM_DAL.ValidateCustomerCostCenter(oSaveFile);
                num = dataTable.Rows.Count <= 0 ? -1 : Convert.ToInt32(dataTable.Rows[0]["ID"]);
            }
            return num;
        }

        public int ValidateCReasoncodeId(FileCheck oSaveFile)
        {
            int num = 0;
            if (this.IsTRAct)
            {
                DataTable dataTable = this.RM_DAL.ValidateCustomerReasonCode(oSaveFile);
                num = dataTable.Rows.Count <= 0 ? -1 : Convert.ToInt32(dataTable.Rows[0]["ID"]);
            }
            return num;
        }

        public void UpdateKey(string strKey, string newValue)
        {
            string filename = Application.StartupPath + "\\Robot.exe.config";
            this.xmlDoc.Load(filename);
            if (!this.KeyExists(strKey))
                throw new ArgumentNullException("Key", "<" + strKey + "> does not exist in the configuration. Update failed.");
            foreach (XmlNode xmlNode in this.xmlDoc.SelectSingleNode("configuration/appSettings"))
            {
                if (xmlNode.Attributes["key"].Value == strKey)
                    xmlNode.Attributes["value"].Value = newValue;
            }
            this.xmlDoc.Save(filename);
        }

        public bool IsEmptyKey(string key)
        {
            return string.IsNullOrEmpty(ConfigurationManager.AppSettings[key].ToString());
        }

        public bool mkp(FileCheck oSaveFile, Decimal Fare, Decimal FareWithTaxes, string FirstName, string LastName, string PaxType, int Product, int SubProduct, string iva)
        {
            FileDetailsCheck fileDetailsCheck = new FileDetailsCheck();
            fileDetailsCheck.AmadeusValidationValue = "TA.";
            DataTable dataTable1 = this.RM_DAL.ValidateCustomerCostCenter(oSaveFile);
            fileDetailsCheck.CCostCenterId = dataTable1.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable1.Rows[0]["ID"]);
            fileDetailsCheck.CEmyId = 0;
            DataTable dataTable2 = this.RM_DAL.ValidateCustomerReasonCode(oSaveFile);
            fileDetailsCheck.CReasoncodeId = dataTable2.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable2.Rows[0]["ID"]);
            fileDetailsCheck.Fare = Fare;
            fileDetailsCheck.FareWithTaxes = FareWithTaxes;
            fileDetailsCheck.PaxFirstName = FirstName;
            fileDetailsCheck.PaxLastName = LastName;
            fileDetailsCheck.PaxType = PaxType;
            fileDetailsCheck.ReferenceValue = Decimal.Zero;
            fileDetailsCheck.SubProductId = SubProduct;
            fileDetailsCheck.ProductId = Product;
            fileDetailsCheck.ForeignFare = Decimal.Zero;
            fileDetailsCheck.isVenezuela = false;
            fileDetailsCheck.PaymentModified = false;
            fileDetailsCheck.ProductStateId = 2;
            fileDetailsCheck.SupplierId = this.GetAgencyAsSupplierID();
            fileDetailsCheck.TourCode = "";
            fileDetailsCheck.FileDetailId = Convert.ToInt32(this.RM_DAL.InsertFileDetailData(fileDetailsCheck, oSaveFile));
            if (this.hasIvaTA)
                this.RM_DAL.InsertFileTaxesData(new FileTaxes()
                {
                    Base = Fare,
                    FileDetailId = fileDetailsCheck.FileDetailId,
                    TaxCode = this.RM_DAL.GetTaxCodeBySubproductIDMkpFee(SubProduct),
                    Value = iva
                });
            Payments payments = new Payments();
            int num = 0;
            foreach (Passenger passenger in this._eRecord.Passengers)
            {
                foreach (Payment payment in passenger.Payments)
                {
                    if (payment.PaymentTypeId != 1)
                        num = 2;
                }
            }
            if (num == 2 || num == 3 || num == 4)
            {
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.PaymentTypeId = num;
                payments.CardId = new int?(0);
            }
            else
            {
                DataTable table = this.GetTarjeta(oSaveFile.CustomerId, new int?(oSaveFile.FileId)).Tables[0];
                payments.CardId = new int?(table.Rows[0].Field<int>("ID"));
                payments.CardNumber = table.Rows[0].Field<string>("Number");
                payments.ExpirationDate = table.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.PaymentTypeId = 1;
                payments.ApprovalNumber = string.Empty;
            }
            this.RM_DAL.InsertPaymentData(payments);
            return true;
        }

        public byte[] GetPDFFile()
        {
            return PDFFile;
        }

        public bool FEE(FileCheck oSaveFile, Decimal Fare, Decimal FareWithTaxes, string FirstName, string LastName, string PaxType, int Product, int SubProduct, string iva, string AmadeusValidation)
        {
            FileDetailsCheck fileDetailsCheck = new FileDetailsCheck();
            AmadeusValidation = AmadeusValidation.Replace("-", "");
            fileDetailsCheck.AmadeusValidationValue = string.Format("{0}/{1}", (object)AmadeusValidation.Substring(0, 4), (object)AmadeusValidation.Substring(4, AmadeusValidation.Length - 4));
            DataTable dataTable1 = this.RM_DAL.ValidateCustomerCostCenter(oSaveFile);
            fileDetailsCheck.CCostCenterId = dataTable1.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable1.Rows[0]["ID"]);
            fileDetailsCheck.CEmyId = 0;
            DataTable dataTable2 = this.RM_DAL.ValidateCustomerReasonCode(oSaveFile);
            fileDetailsCheck.CReasoncodeId = dataTable2.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable2.Rows[0]["ID"]);
            fileDetailsCheck.Fare = Fare;
            fileDetailsCheck.FareWithTaxes = FareWithTaxes;
            fileDetailsCheck.PaxFirstName = FirstName;
            fileDetailsCheck.PaxLastName = LastName;
            fileDetailsCheck.PaxType = PaxType;
            fileDetailsCheck.ReferenceValue = Decimal.Zero;
            fileDetailsCheck.SubProductId = SubProduct;
            fileDetailsCheck.ProductId = Product;
            fileDetailsCheck.ForeignFare = Decimal.Zero;
            fileDetailsCheck.isVenezuela = false;
            fileDetailsCheck.PaymentModified = false;
            fileDetailsCheck.ProductStateId = 2;
            fileDetailsCheck.SupplierId = this.GetAgencyAsSupplierID();
            fileDetailsCheck.TourCode = "";
            fileDetailsCheck.FileDetailId = Convert.ToInt32(this.RM_DAL.InsertFileDetailData(fileDetailsCheck, oSaveFile));
            if (Convert.ToDecimal(iva) > Decimal.Zero)
                this.RM_DAL.InsertFileTaxesData(new FileTaxes()
                {
                    Base = Fare,
                    FileDetailId = fileDetailsCheck.FileDetailId,
                    TaxCode = this.RM_DAL.LoadTax(SubProduct),
                    Value = iva
                });
            Payments payments = new Payments();
            int num = 0;
            if (this._eRecord.Passengers.Count > 0)
            {
                foreach (Passenger passenger in this._eRecord.Passengers)
                {
                    foreach (Payment payment in passenger.Payments)
                    {
                        if (payment.PaymentTypeId != 1)
                            num = 2;
                    }
                }
            }
            else if (this._eRecord.PassengersHotel.Count > 0)
            {
                foreach (Passenger passenger in this._eRecord.PassengersHotel)
                {
                    foreach (Payment payment in passenger.Payments)
                    {
                        if (payment.PaymentTypeId != 1)
                            num = 2;
                    }
                }
            }
            if (num == 2 || num == 3 || num == 4)
            {
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.PaymentTypeId = num;
                payments.CardId = new int?(0);
            }
            else
            {
                DataTable table = this.GetTarjeta(oSaveFile.CustomerId, new int?(oSaveFile.FileId)).Tables[0];
                payments.CardId = new int?(table.Rows[0].Field<int>("ID"));
                payments.CardNumber = table.Rows[0].Field<string>("Number");
                payments.ExpirationDate = table.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.PaymentTypeId = 1;
                payments.ApprovalNumber = string.Empty;
            }
            this.RM_DAL.InsertPaymentData(payments);
            return true;
        }

        public bool FEEExtra(FileCheck oSaveFile, Decimal Fare, Decimal FareWithTaxes, string FirstName, string LastName, string PaxType, int Product, int SubProduct, string iva, string AmadeusValidation, int supplier)
        {
            FileDetailsCheck fileDetailsCheck = new FileDetailsCheck();
            AmadeusValidation = AmadeusValidation.Replace("-", "");
            fileDetailsCheck.AmadeusValidationValue = string.Format("{0}/{1}", (object)AmadeusValidation.Substring(0, 4), (object)AmadeusValidation.Substring(4, AmadeusValidation.Length - 4));
            DataTable dataTable1 = this.RM_DAL.ValidateCustomerCostCenter(oSaveFile);
            fileDetailsCheck.CCostCenterId = dataTable1.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable1.Rows[0]["ID"]);
            fileDetailsCheck.CEmyId = 0;
            DataTable dataTable2 = this.RM_DAL.ValidateCustomerReasonCode(oSaveFile);
            fileDetailsCheck.CReasoncodeId = dataTable2.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable2.Rows[0]["ID"]);
            fileDetailsCheck.Fare = Fare;
            fileDetailsCheck.FareWithTaxes = FareWithTaxes;
            fileDetailsCheck.PaxFirstName = FirstName;
            fileDetailsCheck.PaxLastName = LastName;
            fileDetailsCheck.PaxType = PaxType;
            fileDetailsCheck.ReferenceValue = Decimal.Zero;
            fileDetailsCheck.SubProductId = SubProduct;
            fileDetailsCheck.ProductId = Product;
            fileDetailsCheck.ForeignFare = Decimal.Zero;
            fileDetailsCheck.isVenezuela = false;
            fileDetailsCheck.PaymentModified = false;
            fileDetailsCheck.ProductStateId = 2;

            fileDetailsCheck.SupplierId = supplier;
            fileDetailsCheck.TourCode = "";
            fileDetailsCheck.FileDetailId = Convert.ToInt32(this.RM_DAL.InsertFileDetailData(fileDetailsCheck, oSaveFile));
            if (Convert.ToDecimal(iva) > Decimal.Zero)
                this.RM_DAL.InsertFileTaxesData(new FileTaxes()
                {
                    Base = Fare,
                    FileDetailId = fileDetailsCheck.FileDetailId,
                    TaxCode = this.RM_DAL.LoadTax(SubProduct),
                    Value = iva
                });
            Payments payments = new Payments();
            int num = 0;
            if (this._eRecord.Passengers.Count > 0)
            {
                foreach (Passenger passenger in this._eRecord.Passengers)
                {
                    foreach (Payment payment in passenger.Payments)
                    {
                        if (payment.PaymentTypeId != 1)
                            num = 2;
                    }
                }
            }
            else if (this._eRecord.PassengersHotel.Count > 0)
            {
                foreach (Passenger passenger in this._eRecord.PassengersHotel)
                {
                    foreach (Payment payment in passenger.Payments)
                    {
                        if (payment.PaymentTypeId != 1)
                            num = 2;
                    }
                }
            }
            if (num == 2 || num == 3 || num == 4)
            {
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.PaymentTypeId = num;
                payments.CardId = new int?(0);
            }
            else
            {
                DataTable table = this.GetTarjeta(oSaveFile.CustomerId, new int?(oSaveFile.FileId)).Tables[0];
                payments.CardId = new int?(table.Rows[0].Field<int>("ID"));
                payments.CardNumber = table.Rows[0].Field<string>("Number");
                payments.ExpirationDate = table.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.PaymentTypeId = 1;
                payments.ApprovalNumber = string.Empty;
            }

            this.RM_DAL.InsertPaymentData(payments);
            return true;
        }

        public bool MKP(FileCheck oSaveFile, Decimal Fare, Decimal FareWithTaxes, string FirstName, string LastName, string PaxType, int Product, int SubProduct, string iva, string AmadeusValidation)
        {
            FileDetailsCheck fileDetailsCheck = new FileDetailsCheck();
            fileDetailsCheck.AmadeusValidationValue = oSaveFile.ServiceOrder;
            DataTable dataTable1 = this.RM_DAL.ValidateCustomerCostCenter(oSaveFile);
            fileDetailsCheck.CCostCenterId = dataTable1.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable1.Rows[0]["ID"]);
            fileDetailsCheck.CEmyId = 0;
            DataTable dataTable2 = this.RM_DAL.ValidateCustomerReasonCode(oSaveFile);
            fileDetailsCheck.CReasoncodeId = dataTable2.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable2.Rows[0]["ID"]);
            fileDetailsCheck.Fare = Fare - this.Price;
            fileDetailsCheck.FareWithTaxes = FareWithTaxes - this.Price;
            fileDetailsCheck.PaxFirstName = FirstName;
            fileDetailsCheck.PaxLastName = LastName;
            fileDetailsCheck.PaxType = PaxType;
            fileDetailsCheck.ReferenceValue = Decimal.Zero;
            fileDetailsCheck.SubProductId = SubProduct;
            fileDetailsCheck.ProductId = Product;
            fileDetailsCheck.ForeignFare = Decimal.Zero;
            fileDetailsCheck.isVenezuela = false;
            fileDetailsCheck.PaymentModified = false;
            fileDetailsCheck.ProductStateId = 2;
            fileDetailsCheck.SupplierId = this.GetAgencyAsSupplierID();
            fileDetailsCheck.TourCode = "";
            fileDetailsCheck.FileDetailId = Convert.ToInt32(this.RM_DAL.InsertFileDetailData(fileDetailsCheck, oSaveFile));
            if (Convert.ToDecimal(iva) > Decimal.Zero)
                this.RM_DAL.InsertFileTaxesData(new FileTaxes()
                {
                    Base = Fare,
                    FileDetailId = fileDetailsCheck.FileDetailId,
                    TaxCode = this.RM_DAL.LoadTax(SubProduct),
                    Value = iva
                });
            Payments payments = new Payments();
            int num = 0;
            if (this._eRecord.Passengers.Count > 0)
            {
                foreach (Passenger passenger in this._eRecord.Passengers)
                {
                    foreach (Payment payment in passenger.Payments)
                    {
                        if (payment.PaymentTypeId != 1)
                            num = 2;
                    }
                }
            }
            else if (this._eRecord.PassengersHotel.Count > 0)
            {
                foreach (Passenger passenger in this._eRecord.PassengersHotel)
                {
                    foreach (Payment payment in passenger.Payments)
                    {
                        if (payment.PaymentTypeId != 1)
                            num = 2;
                    }
                }
            }
            if (num == 2 || num == 3 || num == 4)
            {
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.PaymentTypeId = num;
                payments.CardId = new int?(0);
            }
            else
            {
                DataTable table = this.GetTarjeta(oSaveFile.CustomerId, new int?(oSaveFile.FileId)).Tables[0];
                payments.CardId = new int?(table.Rows[0].Field<int>("ID"));
                payments.CardNumber = table.Rows[0].Field<string>("Number");
                payments.ExpirationDate = table.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.PaymentTypeId = 1;
                payments.ApprovalNumber = string.Empty;
            }
            this.RM_DAL.InsertPaymentData(payments);
            return true;
        }


        public bool Discount(FileCheck oSaveFile, Decimal Fare, Decimal FareWithTaxes, string FirstName, string LastName, string PaxType, int Product, int SubProduct, string iva, string AmadeusValidation)
        {
            FileDetailsCheck fileDetailsCheck = new FileDetailsCheck();
            fileDetailsCheck.AmadeusValidationValue = oSaveFile.ServiceOrder;
            DataTable dataTable1 = this.RM_DAL.ValidateCustomerCostCenter(oSaveFile);
            fileDetailsCheck.CCostCenterId = dataTable1.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable1.Rows[0]["ID"]);
            fileDetailsCheck.CEmyId = 0;
            DataTable dataTable2 = this.RM_DAL.ValidateCustomerReasonCode(oSaveFile);
            fileDetailsCheck.CReasoncodeId = dataTable2.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable2.Rows[0]["ID"]);
            fileDetailsCheck.Fare = (Fare * -1);
            fileDetailsCheck.FareWithTaxes = (Fare * -1);
            fileDetailsCheck.PaxFirstName = FirstName;
            fileDetailsCheck.PaxLastName = LastName;
            fileDetailsCheck.PaxType = PaxType;
            fileDetailsCheck.ReferenceValue = Decimal.Zero;
            fileDetailsCheck.SubProductId = SubProduct;
            fileDetailsCheck.ProductId = Product;
            fileDetailsCheck.ForeignFare = Decimal.Zero;
            fileDetailsCheck.isVenezuela = false;
            fileDetailsCheck.PaymentModified = false;
            fileDetailsCheck.ProductStateId = 2;
            fileDetailsCheck.SupplierId = this.GetAgencyAsSupplierID();
            fileDetailsCheck.TourCode = "";
            fileDetailsCheck.FileDetailId = Convert.ToInt32(this.RM_DAL.InsertFileDetailData(fileDetailsCheck, oSaveFile));
            if (Convert.ToDecimal(iva) > Decimal.Zero)
                this.RM_DAL.InsertFileTaxesData(new FileTaxes()
                {
                    Base = Fare,
                    FileDetailId = fileDetailsCheck.FileDetailId,
                    TaxCode = this.RM_DAL.LoadTax(SubProduct),
                    Value = iva
                });
            Payments payments = new Payments();
            int num = 0;
            if (this._eRecord.Passengers.Count > 0)
            {
                foreach (Passenger passenger in this._eRecord.Passengers)
                {
                    foreach (Payment payment in passenger.Payments)
                    {
                        if (payment.PaymentTypeId != 1)
                            num = 2;
                    }
                }
            }
            else if (this._eRecord.PassengersHotel.Count > 0)
            {
                foreach (Passenger passenger in this._eRecord.PassengersHotel)
                {
                    foreach (Payment payment in passenger.Payments)
                    {
                        if (payment.PaymentTypeId != 1)
                            num = 2;
                    }
                }
            }
            if (num == 2 || num == 3 || num == 4)
            {
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.PaymentTypeId = num;
                payments.CardId = new int?(0);
            }
            else
            {
                DataTable table = this.GetTarjeta(oSaveFile.CustomerId, new int?(oSaveFile.FileId)).Tables[0];
                payments.CardId = new int?(table.Rows[0].Field<int>("ID"));
                payments.CardNumber = table.Rows[0].Field<string>("Number");
                payments.ExpirationDate = table.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.PaymentTypeId = 1;
                payments.ApprovalNumber = string.Empty;
            }
            this.RM_DAL.InsertPaymentData(payments);
            return true;
        }

        public bool TA_(FileCheck oSaveFile, Decimal Fare, Decimal FareWithTaxes, string FirstName, string LastName, string PaxType, int Product, int SubProduct, string iva, string AmadeusValidation)
        {
            FileDetailsCheck fileDetailsCheck = new FileDetailsCheck();
            fileDetailsCheck.AmadeusValidationValue = string.Format("{0}*{1}", (object)AmadeusValidation.Substring(0, 4), (object)AmadeusValidation.Substring(4, AmadeusValidation.Length - 4));
            DataTable dataTable1 = this.RM_DAL.ValidateCustomerCostCenter(oSaveFile);
            fileDetailsCheck.CCostCenterId = dataTable1.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable1.Rows[0]["ID"]);
            fileDetailsCheck.CEmyId = 0;
            DataTable dataTable2 = this.RM_DAL.ValidateCustomerReasonCode(oSaveFile);
            fileDetailsCheck.CReasoncodeId = dataTable2.Rows.Count <= 0 ? 0 : Convert.ToInt32(dataTable2.Rows[0]["ID"]);
            fileDetailsCheck.Fare = Fare;
            fileDetailsCheck.FareWithTaxes = FareWithTaxes;
            fileDetailsCheck.PaxFirstName = FirstName;
            fileDetailsCheck.PaxLastName = LastName;
            fileDetailsCheck.PaxType = PaxType;
            fileDetailsCheck.ReferenceValue = Decimal.Zero;
            fileDetailsCheck.SubProductId = SubProduct;
            fileDetailsCheck.ProductId = Product;
            fileDetailsCheck.ForeignFare = Decimal.Zero;
            fileDetailsCheck.isVenezuela = false;
            fileDetailsCheck.PaymentModified = false;
            fileDetailsCheck.ProductStateId = 2;
            fileDetailsCheck.SupplierId = this.GetAgencyAsSupplierID();
            fileDetailsCheck.TourCode = "";
            fileDetailsCheck.FileDetailId = Convert.ToInt32(this.RM_DAL.InsertFileDetailData(fileDetailsCheck, oSaveFile));
            if (Convert.ToDecimal(iva) > Decimal.Zero)
                this.RM_DAL.InsertFileTaxesData(new FileTaxes()
                {
                    Base = Fare,
                    FileDetailId = fileDetailsCheck.FileDetailId,
                    TaxCode = this.RM_DAL.LoadTax(SubProduct),
                    Value = iva
                });
            Payments payments = new Payments();
            int num = 0;
            foreach (Passenger passenger in this._eRecord.Passengers)
            {
                foreach (Payment payment in passenger.Payments)
                {
                    if (payment.PaymentTypeId != 1)
                        num = 2;
                }
            }
            if (num == 2 || num == 3 || num == 4)
            {
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.PaymentTypeId = num;
                payments.CardId = new int?(0);
            }
            else
            {
                DataTable table = this.GetTarjeta(oSaveFile.CustomerId, new int?(oSaveFile.FileId)).Tables[0];
                payments.CardId = new int?(table.Rows[0].Field<int>("ID"));
                payments.CardNumber = table.Rows[0].Field<string>("Number");
                payments.ExpirationDate = table.Rows[0].Field<DateTime>("ExpirationDate").ToString();
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.PaymentTypeId = 1;
                payments.ApprovalNumber = string.Empty;
            }
            this.RM_DAL.InsertPaymentData(payments);
            return true;
        }

        public bool TA_Backoffice(int FileDetail, FileCheck oSaveFile, Payments oPay, int FPTACardId)
        {
            DataSet dataSet1 = new DataSet();
            DataSet dataSet2 = this.RM_DAL.LoadFileDetailTA(FileDetail);
            FileDetailsCheck fileDetailsCheck = new FileDetailsCheck();
            fileDetailsCheck.AmadeusValidationValue = dataSet2.Tables[0].Rows[0]["AmadeusValidationValue"].ToString();
            fileDetailsCheck.CCostCenterId = dataSet2.Tables[0].Rows[0]["CCostCenterId"] == null || dataSet2.Tables[0].Rows[0]["CCostCenterId"].ToString() == "" ? 0 : (int)Convert.ToInt16(dataSet2.Tables[0].Rows[0]["CCostCenterId"].ToString());
            fileDetailsCheck.CEmyId = dataSet2.Tables[0].Rows[0]["CCostCenterId"] == null || dataSet2.Tables[0].Rows[0]["CEmyId"].ToString() == "" ? 0 : (int)Convert.ToInt16(dataSet2.Tables[0].Rows[0]["CEmyId"].ToString());
            fileDetailsCheck.CReasoncodeId = dataSet2.Tables[0].Rows[0]["CReasonCodeId"] == null || dataSet2.Tables[0].Rows[0]["CReasonCodeId"].ToString() == "" ? 0 : (int)Convert.ToInt16(dataSet2.Tables[0].Rows[0]["CReasonCodeId"].ToString());
            fileDetailsCheck.Fare = Convert.ToDecimal(dataSet2.Tables[0].Rows[0]["Fare"].ToString());
            fileDetailsCheck.FareWithTaxes = Convert.ToDecimal(dataSet2.Tables[0].Rows[0]["FareWithTaxes"].ToString());
            fileDetailsCheck.PaxFirstName = dataSet2.Tables[0].Rows[0]["PaxFirstName"].ToString();
            fileDetailsCheck.PaxLastName = dataSet2.Tables[0].Rows[0]["PaxLastName"].ToString();
            fileDetailsCheck.PaxType = dataSet2.Tables[0].Rows[0]["PaxType"].ToString();
            fileDetailsCheck.SubProductId = (int)Convert.ToInt16(dataSet2.Tables[0].Rows[0]["SubProductIdTA"].ToString());
            fileDetailsCheck.ProductId = this.RM_DAL.LoadProduct(fileDetailsCheck.SubProductId);
            fileDetailsCheck.ForeignFare = Decimal.Zero;
            fileDetailsCheck.isVenezuela = false;
            fileDetailsCheck.PaymentModified = Convert.ToBoolean(dataSet2.Tables[0].Rows[0]["PAYMENTMODIFIED"].ToString());
            fileDetailsCheck.ProductStateId = (int)Convert.ToInt16(dataSet2.Tables[0].Rows[0]["ProductStateId"].ToString());
            fileDetailsCheck.SupplierId = (int)Convert.ToInt16(dataSet2.Tables[0].Rows[0]["Supplier"].ToString());
            fileDetailsCheck.TourCode = dataSet2.Tables[0].Rows[0]["TourCode"].ToString();

            if (fileDetailsCheck.PriceRefID == null)
                fileDetailsCheck.PriceRefID = RM_DAL.OnlineAngencyConfig().Tables[0].Rows[0].Field<Int32>("priceref");

            fileDetailsCheck.FileDetailId = Convert.ToInt32(this.RM_DAL.InsertFileDetailData(fileDetailsCheck, oSaveFile));
            this.RM_DAL.InsertFileTaxesData(new FileTaxes()
            {
                Base = Convert.ToDecimal(dataSet2.Tables[0].Rows[0]["LIQUIDADO"].ToString()),
                FileDetailId = fileDetailsCheck.FileDetailId,
                TaxCode = dataSet2.Tables[0].Rows[0]["TaxIdTA"].ToString(),
                Value = dataSet2.Tables[0].Rows[0]["VALIVA"].ToString()
            });
            Payments payments = new Payments();
            //int num = 0;
            //foreach (Passenger passenger in this._eRecord.Passengers)
            //{
            //    foreach (Payment payment in passenger.Payments)
            //    {
            //        if (payment.PaymentTypeId != 1)
            //            num = 2;
            //    }
            //}
            //if (num == 2 || num == 3 || num == 4)
            //{
            //    payments.FileDetailId = fileDetailsCheck.FileDetailId;
            //    payments.Value = fileDetailsCheck.FareWithTaxes;
            //    payments.PaymentTypeId = num;
            //    payments.CardId = new int?(0);
            //}
            //else
            //{
            //    DataTable table = this.GetTarjeta(oSaveFile.CustomerId, new int?(oSaveFile.FileId)).Tables[0];
            //    if (table.Rows.Count > 0)
            //    {
            if (oSaveFile.HTC_Owner)
            {
                payments.CardId = oPay.CardId;
                payments.CardNumber = oPay.CardNumber;
                payments.ExpirationDate = oPay.ExpirationDate;
                payments.Value = fileDetailsCheck.FareWithTaxes;
                payments.FileDetailId = fileDetailsCheck.FileDetailId;
                payments.PaymentTypeId = 1;
                payments.ApprovalNumber = string.Empty;
            }
            else
            {
                switch (oSaveFile.FpTaM)
                {
                    case 0:
                        payments.CardId = oPay.CardId;
                        payments.CardNumber = oPay.CardNumber;
                        payments.ExpirationDate = oPay.ExpirationDate;
                        payments.Value = fileDetailsCheck.FareWithTaxes;
                        payments.FileDetailId = fileDetailsCheck.FileDetailId;
                        payments.PaymentTypeId = 1;
                        payments.ApprovalNumber = string.Empty;
                        break;
                    case 1:
                        payments.FileDetailId = fileDetailsCheck.FileDetailId;
                        payments.Value = fileDetailsCheck.FareWithTaxes;
                        payments.PaymentTypeId = 2;
                        payments.CardId = new int?(0);
                        break;
                    case 2:
                        if (FPTACardId == 0)
                        {
                            Payments Pay = new Payments();
                            Pay.FileDetailId = fileDetailsCheck.FileDetailId;
                            Pay.ApprovalNumber = string.Empty;
                            Pay.CardNumber = oSaveFile.FPTCnumber;
                            switch (oSaveFile.FPFranchise)
                            {
                                case "CA":
                                    Pay.FranchiseId = 1;
                                    break;
                                case "VI":
                                    Pay.FranchiseId = 2;
                                    break;
                                case "AX":
                                    Pay.FranchiseId = 3;
                                    break;
                                case "DC":
                                    Pay.FranchiseId = 5;
                                    break;
                                case "BI":
                                    Pay.FranchiseId = 6;
                                    break;
                                case "TP":
                                    Pay.FranchiseId = 8;
                                    break;
                            }
                            Pay.ExpirationDate = DateTime.Now.ToShortDateString();
                            FPTACardId = RM_DAL.InsertPaymentCardData(Pay, oSaveFile.CustomerId);
                        }

                        payments.CardId = FPTACardId;
                        payments.CardNumber = oSaveFile.FPTCnumber;
                        payments.ExpirationDate = DateTime.Now.ToShortDateString();
                        payments.Value = fileDetailsCheck.FareWithTaxes;
                        payments.FileDetailId = fileDetailsCheck.FileDetailId;
                        payments.PaymentTypeId = 1;
                        payments.ApprovalNumber = oSaveFile.FPAuth;
                        break;
                    default:
                        break;
                }
                //payments.CardId = o.CardId;
                //payments.CardNumber = oPay.CardNumber;
                //payments.ExpirationDate = oPay.ExpirationDate;
                //payments.Value = fileDetailsCheck.FareWithTaxes;
                //payments.FileDetailId = fileDetailsCheck.FileDetailId;
                //payments.PaymentTypeId = 1;
                //payments.ApprovalNumber = string.Empty;
            }
            //    }
            //    else
            //    {
            //        return false;
            //    }

            //}
            this.RM_DAL.InsertPaymentData(payments);
            return true;
        }

        public bool KeyExists(string strKey)
        {
            foreach (XmlNode xmlNode in this.xmlDoc.SelectSingleNode("configuration/appSettings"))
            {
                if (xmlNode.Attributes["key"].Value == strKey)
                    return true;
            }
            return false;
        }

        public DataSet GetFee()
        {
            return this.RM_DAL.GetFeeData();
        }

        public DataSet GetHotels()
        {
            return this.RM_DAL.GetHotNalInt();
        }

        public DataSet getExtras()
        {
            return this.RM_DAL.GetExtras();
        }
        public DataSet getDescuentos()
        {
            return this.RM_DAL.GetDescuentos();
        }

        public DataSet getInvoiceParameters(int invoiceID)
        {
            return new RecordManagement().GetParameters(invoiceID);
        }

        public int GetTravelAgyID(int invoice_ID)
        {
            return this.RM_DAL.GetParameters(invoice_ID).Tables[0].Rows[0].Field<int>("travelAgyBranchId");
        }

        public string GetMailFactura(int invoiceid)
        {
            return this.RM_DAL.GetDatosFactura(invoiceid).Tables[0].Rows[0].Field<string>("Email");
        }

        public string GetInvoiceNumber(int invoiceid)
        {
            return this.RM_DAL.GetDatosFactura(invoiceid).Tables[0].Rows[0].Field<string>("InvoiceNumber");
        }

        public void FeePartial(Decimal Fare, Decimal FareWithTaxes, string passenger, string type, string ticket)
        {
            this.FeeFare += Fare;
            this.FeeFareWithTaxex += FareWithTaxes;
            this.FeePassenger = passenger;
            this.FeeTypePassenger = type;
            this.FeeAVC = ticket;
        }

        public void DiscountPartial(Decimal Fare, Decimal FareWithTaxes, string passenger, string type, string ticket)
        {
            this.DiscountFare += Fare;
            this.DiscountFareWithTaxex += Fare;
            this.DiscountPassenger = passenger;
            this.DiscountTypePassenger = type;
            this.DiscountAVC = ticket;
        }

        public void PricePartial(Decimal Fare)
        {
            this.Price += Fare;
        }

        public void MkpPartial(Decimal Fare, Decimal FareWithTaxes, string passenger, string type, string ticket)
        {
            this.MkpFare += Fare;
            this.MkpFareWithTaxex += FareWithTaxes;
            this.MkpPassenger = passenger;
            this.MkpTypePassenger = type;
            this.MkpAVC = ticket;
        }

        public void SaveEmailTrace(int invoiceID, int estado, string description)
        {
            int num = this.RM_DAL.GetDatosFactura(invoiceID).Tables[0].Rows[0].Field<int>("id");
            this.RM_DAL.SaveEmailTrace(invoiceID, num, estado, description);
        }

        public DataSet GetReportFormats(int travelagencybranchId)
        {
            return this.RM_DAL.getReports(travelagencybranchId);
        }

        public DataSet getFacturar(string invoiceIni, string invoiceFin, string travelAgencyBranchId, string sP, string prefix)
        {
            return new RecordManagement().GetSPFacturar(invoiceIni, invoiceFin, travelAgencyBranchId, sP, prefix);
        }

        public DataSet getInvoice(int minvoiceID)
        {
            return this.RM_DAL.getInvoice(minvoiceID);
        }

        public string CreatePDF(int invoiceid)
        {
            this.RM_DAL.SaveInvoiceIDToPDF(invoiceid);
            return "PDF pendiente de generar. ".ToString();
        }

        public DataSet getSucursales()
        {
            return this.RM_DAL.getlistSucursales();
        }

        public DataSet getSucursalesExt(string branchid)
        {
            return this.RM_DAL.getlistSucursalesExt(branchid);
        }

        public bool isAssigned(string code)
        {
            DataSet relation = this.RM_DAL.getRelation(code);
            bool flag = true;
            if (relation.Tables[0].Rows.Count == 0)
                flag = false;
            return flag;
        }

        public void SaveExternalBranch(string cod, string descrp, int branchid)
        {
            this.RM_DAL.saveExternalBranch(cod, descrp, branchid);
        }

        public static string Encriptar(string texto)
        {
            string s = "appconfig";
            byte[] bytes = Encoding.UTF8.GetBytes(texto);
            MD5CryptoServiceProvider cryptoServiceProvider1 = new MD5CryptoServiceProvider();
            byte[] hash = cryptoServiceProvider1.ComputeHash(Encoding.UTF8.GetBytes(s));
            cryptoServiceProvider1.Clear();
            TripleDESCryptoServiceProvider cryptoServiceProvider2 = new TripleDESCryptoServiceProvider();
            cryptoServiceProvider2.Key = hash;
            cryptoServiceProvider2.Mode = CipherMode.ECB;
            cryptoServiceProvider2.Padding = PaddingMode.PKCS7;
            byte[] inArray = cryptoServiceProvider2.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
            cryptoServiceProvider2.Clear();
            texto = Convert.ToBase64String(inArray, 0, inArray.Length);
            return texto;
        }

        public static string Desencriptar(string textoEncriptado)
        {
            try
            {
                string s = "appconfig";
                byte[] inputBuffer = Convert.FromBase64String(textoEncriptado);
                MD5CryptoServiceProvider cryptoServiceProvider1 = new MD5CryptoServiceProvider();
                byte[] hash = cryptoServiceProvider1.ComputeHash(Encoding.UTF8.GetBytes(s));
                cryptoServiceProvider1.Clear();
                TripleDESCryptoServiceProvider cryptoServiceProvider2 = new TripleDESCryptoServiceProvider();
                cryptoServiceProvider2.Key = hash;
                cryptoServiceProvider2.Mode = CipherMode.ECB;
                cryptoServiceProvider2.Padding = PaddingMode.PKCS7;
                byte[] bytes = cryptoServiceProvider2.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);
                cryptoServiceProvider2.Clear();
                textoEncriptado = Encoding.UTF8.GetString(bytes);
            }
            catch (Exception ex)
            {
            }
            return textoEncriptado;
        }
        //private void PrintDocument(Integra_Report.Integra_report.ReportDocument Report, bool PDF = false)
        //{
        //    PrintDocument PaperDefault = new PrintDocument();
        //    string NamePaper;


        //    // ''''
        //    try
        //    {

        //        // CJaramillo [EB] revisamos si dse debe o no generar el PDF
        //        if (PDF)
        //        {
        //            Random random = new Random();
        //            GeneratePDF(IdPritingInvoice + "_" + random.Next(0, 1000000).ToString(), Report);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        private void GeneratePDF(string nombreArchivo, Integra_Report.Integra_report.ReportDocument report)
        {

        }


        //private string GetPrint()
        //{
        //    PrintDocument pd = new PrintDocument();
        //    return pd.PrinterSettings.PrinterName;
        //}
    }
}
