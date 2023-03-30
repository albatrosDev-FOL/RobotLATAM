using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using System.IO;
using System.Xml.Linq;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using System.Data;
using System.Text.RegularExpressions;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities;

namespace AmadeusLATAM.MBO.AutomatedDocuments.KIU.KIUReader
{
    public class KIUReader
    {
        #region Internal Members

        bool fileSaved = false;
        bool flightRef = false;
        bool isVoid = false;
        bool isChecked = false;
        bool isConjunted = false;
        FileCheck oSaveFile;
        FileDetailsCheck FileDetails;
        Utilities.Utilities _oUtilities;
        Payments pay;
        RecordManagement RM_DAL;
        LogManagement LM_DAL;
        ItineraryKIU itineario;
        CheckedTicket _checkedTicket;
        List<FlightSegment> segments;
        decimal TodayTRM = 0;
        decimal TKTVoidTRM = 0;
        decimal TotalTaxesAmount = 0;
        Ticket TicketInfo;
        string GDSSign = "";
        string staticalCode = ""; // "D" para vuelo nacional - "I" vuelo internacional
        DateTime dateofIssue = DateTime.Now;
        public int GenerateRef = 0;
        int CustomerType = 0;
        bool IsCCAct = false;
        bool IsIdEmpAct = false;
        bool IsTRAct = false;
        bool IsSOAct = false;
        int CustomerThirdpartyId = 0;
        private string strErrorDescriptionRM = "";
        public string Obsrv;
        public int GDSFileState;
        public int GDSFileStateFaDocument = 1;

        #endregion

        #region Properties
        RoutesFiles _oRoutesFiles;
        private Record _eRecord;
        private XDocument _XML;
        Dictionary<string, string> Remarks;

        public XDocument XML
        {
            get { return _XML; }
            set { _XML = value; }
        }

        public Record ERecord
        {
            get { return _eRecord; }
            set { _eRecord = value; }
        }

        public RoutesFiles oRoutesFiles
        {
            get { return _oRoutesFiles; }
            set { _oRoutesFiles = value; }
        }

        public Utilities.Utilities oUtilities
        {
            get { return _oUtilities; }
            set { _oUtilities = value; }
        }
        #endregion

        /// <summary>
        /// Metodo para inciar la lectura de los archivos KIU
        /// </summary>
        /// <param name="pDirectory"></param>
        /// <param name="pFileName"></param>
        /// <returns></returns>
        public string BeginReader(string FileName)
        {
            oSaveFile = new FileCheck();
            RM_DAL = new RecordManagement();
            LM_DAL = new LogManagement();
            oUtilities = new Utilities.Utilities();
            try
            {
                RM_DAL.BeginTrans();

                _eRecord = new Record();
                _eRecord.FileName = FileName;
                foreach (XNode itemNode in _XML.DescendantNodes())
                {
                    if (itemNode.NodeType == System.Xml.XmlNodeType.Element)
                    {
                        string NodeName = (itemNode as XElement).Name.ToString();

                        switch (NodeName)
                        {
                            //Encabezado
                            case "KIU_BackOfficeFile":
                                fileSaved = false;
                                GetFileData(itemNode);
                                break;
                            case "KIU_TktDisplay":
                                if (TotalTaxesAmount != 0)
                                { //si hay mas de un Pasajero
                                    TotalTaxesAmount = 0;
                                }
                                ValidateCancelation(itemNode);
                                isChecked = false;
                                isConjunted = false;
                                break;
                            case "Source":
                                GetFileData_Source(itemNode);
                                break;
                            case "TicketItemInfo":
                                GetFileDetails_TicketItemInfo(itemNode);
                                break;
                            case "AgencyDescription":
                                break;
                            case "PassengerName":
                                GetFileDetails_PassengerName(itemNode);
                                break;
                            case "FareConstruction":
                                break;
                            case "Endorsement":
                                break;
                            case "FreeRemark":
                                ValidateRemaks(itemNode);
                                break;
                            case "BookingReferenceID":
                                break;
                            case "EquivFare":
                                flightRef = false;
                                TKTVoidTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, false)));
                                TodayTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, true)));
                                GetFileDetails_EquivFare(itemNode);
                                break;
                            case "BaseFare":
                                GetFileDetails_BaseFare(itemNode);
                                break;
                            case "TotalFare":
                                GetFileDetails_TotalFare(itemNode);
                                break;
                            case "Taxes":
                                GetTaxesData_Taxes(itemNode);
                                break;
                            case "Fees":
                                break;
                            case "Commission":
                                GetFileDEtails_Commision(itemNode);
                                break;
                            case "FormsOfPayment":
                                foreach (XNode item in (itemNode as XElement).DescendantNodes())
                                {
                                    if (item.NodeType == System.Xml.XmlNodeType.Element && (item as XElement).Attribute("NumberFOP") != null)
                                    {
                                        if (!item.ToString().StartsWith("<CreditCardInfo"))
                                            GetPayments(item);
                                    }
                                }

                                break;
                            case "POS":
                                foreach (XNode item in (itemNode as XElement).DescendantNodes())
                                {
                                    if (item.NodeType == System.Xml.XmlNodeType.Element)
                                    {
                                        if (item.ToString().StartsWith("<Source"))
                                            GDSSign = (item as XElement).Attribute("AgentSine").Value.ToString();
                                    }
                                }
                                break;
                            case "FlightReference":
                                GetFlightReference(itemNode);
                                break;

                            default:
                                break;
                        }

                    }
                }

                InsertLogsAndOthers(); //Tables (Aud_TransactionLog, FADocumentTrace,File__FAIssueXDocument, GDSFile)
                
                RM_DAL.CommitTrans();
                return _XML.ToString();
                //return oSaveFile;
            }
            catch (Exception ex)
            {
                RM_DAL.RollbackTrans();
                oSaveFile.GDSStateID = 3;
                throw ex;
            }
        }

        private void InsertLogs()
        {
            throw new NotImplementedException();
        }

        private void GetSegments(XNode itemNode)
        {
            segments = new List<FlightSegment>();
            foreach (XElement segment in (itemNode as XElement).DescendantNodes())
            {
                if (segment.Name.ToString().StartsWith("FlightSegment"))
                {
                    FlightSegment seg = new FlightSegment();
                    seg.PointDeparture = RM_DAL.GetAirportNameByLocationcodeKIU(segment.Attribute("DepartureAirport").Value.ToString());
                    seg.HourDeparture = segment.Attribute("DepartureDateTime").Value.ToString().Split(' ')[1];
                    seg.PointArrival = RM_DAL.GetAirportNameByLocationcodeKIU(segment.Attribute("ArrivalAirport").Value.ToString());
                    seg.HourArrival = seg.HourDeparture;
                    segments.Add(seg);
                }
            }
        }

        private void GetFlightReference(XNode itemNode)
        {
            GetSegments(itemNode);
            if (!flightRef)
            {
                //Insert File Details
                //FileDetails.FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData_VE(FileDetails, oSaveFile));
                FileDetails.FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetails, oSaveFile));
                flightRef = true;

                //valida si es un tickete revisado
                if (XML.ToString().Contains("<KIU_Exchange "))
                {
                    _checkedTicket = new CheckedTicket();
                    isChecked = true;
                    foreach (XNode node in XML.DescendantNodes())
                    {
                        if (node.NodeType == System.Xml.XmlNodeType.Element)
                        {
                            var op = ((XElement)node).Name.ToString();
                            switch (op)
                            {
                                case "BaseFare":
                                    FileDetails.Fare = Convert.ToInt32(((XElement)node).Attribute("Amount").Value.ToString().Split('.')[0]);
                                    break;
                                case "AditionalCollect":
                                    if (((XElement)node).Attribute("Amount").Value == string.Empty || ((XElement)node).Attribute("Amount").Value.ToString().Trim() == "0")
                                    {
                                        _checkedTicket.TicketValue = FileDetails.Fare;
                                    }
                                    else
                                    {
                                        _checkedTicket.TicketValue = FileDetails.Fare - Convert.ToInt32(((XElement)node).Attribute("Amount").Value.ToString().Split('.')[0]);
                                    }
                                    break;
                                case "KIU_OriginalTicketInfo":
                                    _checkedTicket.fileDetail = FileDetails;
                                    _checkedTicket.TicketNumber = ((XElement)node).Attribute("KIU_OriginalTicketNumber").Value.ToString();
                                    break;
                                case "KIU_Exchange":
                                    _checkedTicket.CuponNumber = Convert.ToInt32(((XElement)node).Attribute("KIU_CouponNumber").Value.Trim());
                                    break;
                                default:
                                    break;
                            }
                            if (_checkedTicket.CuponNumber != 0)
                                RM_DAL.InsertCheckedTicket_VE(_checkedTicket);
                        }
                    }
                }
                //valida si es un tiquete conjunted (tiene mas de 4 segmentos)
                if (Regex.Matches(XML.ToString(), "</KIU_TktDisplay>").Count == 1 && Regex.Matches(XML.ToString(), "</FlightReference").Count > 4) //terminar de validar si son dos tickets
                    isConjunted = true;
                //inserta el ticket despues de haber cargado los demas datos
                RM_DAL.InsertTicketData_VEKIU(TicketInfo, FileDetails, isChecked, isConjunted, segments);
            }

            foreach (XNode item in (itemNode as XElement).DescendantNodes())
            {
                var desc = (itemNode as XElement).DescendantNodes().ToList(); //TO CHECK THE DESCENDANTS LIST
                if (item.NodeType == System.Xml.XmlNodeType.Element)
                {
                    if ((item as XElement).Name == "FlightSegment")
                    {
                        itineario = new ItineraryKIU();
                        itineario.AirClassId = GetAirClassId((item as XElement).Attribute("ResBookDesigCode").Value.ToString());
                        itineario.DepartureDate = Convert.ToDateTime((item as XElement).Attribute("DepartureDateTime").Value);
                        itineario.ArrivalDate = itineario.DepartureDate; //es la misma departureDate ya q no nos proveen la arrivalDate
                        itineario.FlightNumber = (item as XElement).Attribute("FlightNumber").Value.ToString();
                        itineario.FiledetailId = FileDetails;
                        itineario.DepartureAirportIATACode = (item as XElement).Attribute("DepartureAirport").Value.ToString();
                        itineario.ArrivalAirportIATACode = (item as XElement).Attribute("ArrivalAirport").Value.ToString();

                        RM_DAL.InsertaItineraryKIU(itineario);
                    }
                }
            }
        }

        private void ValidateCancelation(XNode Transact)
        {
            string voided = (Transact as XElement).Attribute("IATA_Transac").Value;

            if (voided == "TKTT")
                isVoid = false;
            else
                isVoid = true;
        }

        /// <summary>
        /// 
        /// </summary>
        private void GetFileHeader()
        {
            _eRecord.GDS = "1";
            _eRecord.AirVersionNumber = string.Empty;
            _eRecord.TransmissionNumber = string.Empty;
            _eRecord.TypeAIR = string.Empty;
            _eRecord.AirOptionNumber = string.Empty;
            _eRecord.BookingTerminal = string.Empty;
        }

        private int GetAirClassId(string name)
        {
            return RM_DAL.GetAirClassIdByName(name);
        }

        private void GetChekedTicket(XNode input)
        {
            var a = (input as XElement).Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        private void GetMUC1ALine(XNode input)
        {
            _eRecord.OfficeIDBooking = string.Empty;
            _eRecord.OfficeIDTicketing = string.Empty;
            _eRecord.RecordLocator = string.Empty;
            _eRecord.IataNumberTicketing = string.Empty;
        }

        private void GetAirline()
        {
            _eRecord.CodeCarrier = "";
            _eRecord.AirlineID = 0;
        }


        private void GetFileData(XNode input)
        {
            oSaveFile.CreationDate = System.Convert.ToDateTime((input as XElement).Attribute("PNR_DateOfCreationGMT").Value);
            oSaveFile.PNR = (input as XElement).Attribute("RecordLocator").Value;
            oSaveFile.CoinIATACode = "COP";//VEF
        }

        private void GetFileData_Source(XNode input)
        {
            FileDetails = new FileDetailsCheck();
            oSaveFile.OID = (input as XElement).Attribute("KIU_IssueCode") == null ? oRoutesFiles.BranchId.ToString() : (input as XElement).Attribute("KIU_IssueCode").Value;
            ValidateAgencyBranch();
            oSaveFile.EmpSalesmanId = "0";
            oSaveFile.DocStatus = 1;
            oSaveFile.DestinationId = 0;
            //oSaveFile.IATACode = (input as XElement).Attribute("KIU_IssueCode") == null ? oRoutesFiles.BranchId : Convert.ToInt32((input as XElement).Attribute("KIU_IssueCode").Value);
            oSaveFile.IATACode = (input as XElement).Attribute("KIU_IssueCode") == null ? oRoutesFiles.BranchId : ObtenerIATACode((input as XElement).Attribute("KIU_IssueCode").Value);

            //Insert File Data
            if (!fileSaved)
            {
                oSaveFile.FileId = System.Convert.ToInt32(RM_DAL.InsertFileData(oSaveFile).Tables[0].Rows[0][0]);
                fileSaved = true;
            }
        }

        private int ObtenerIATACode(string kiuIssueCode)
        {
            string numeros = "";
            for (int i = 0; i < kiuIssueCode.Length; i++)
            {
                if (IsNumeric(kiuIssueCode[i].ToString()))
                {
                    numeros += kiuIssueCode[i].ToString();
                }
            }

            return Convert.ToInt32(numeros);
        }

        public bool IsNumeric(string value)
        {
            return value.All(char.IsNumber);
        }
        private void ValidateAditionalCollect(XNode itemNode)
        {
            isChecked = true;
        }

        private void GetFileDetails_TicketItemInfo(XNode input)
        {
            TicketInfo = new Ticket();

            string Serial = (input as XElement).Attribute("TicketNumber").Value.Substring(3, 4);
            string TicketN = (input as XElement).Attribute("TicketNumber").Value.Substring(7, 6);
            string ProductType = staticalCode = (input as XElement).Attribute("StatisticalCode").Value;
            dateofIssue = Convert.ToDateTime((input as XElement).Attribute("DateOfIssue").Value);

            TicketInfo.TicketNumber = string.Format("{0}{1}", Serial, TicketN);

            if (ProductType.ToUpper() == "I")
            {
                FileDetails.SubProductId = 12;
                FileDetails.ProductId = 4;
            }
            else
            {
                FileDetails.SubProductId = 3;
                FileDetails.ProductId = 3;
            }
            FileDetails.AmadeusValidationValue = string.Format("{0}-{1}", Serial, TicketN);
            FileDetails.ProductStateId = 2;
            FileDetails.TourCode = (input as XElement).Attribute("TourCode").Value;
            FileDetails.SupplierId = Convert.ToInt32(ValidateSupplierData((input as XElement).Attribute("TicketNumber").Value.ToString().Substring(0, 3)));
        }

        private void GetFileDetails_TotalFare(XNode input)
        {
            pay = new Payments();
            pay.Value = System.Convert.ToDecimal((input as XElement).Attribute("Amount").Value);
        }

        private void UpdateFileDetails(FileDetailsCheck _FileDetails)
        {
            RM_DAL.UpdateFileDetailsTaxes(_FileDetails);
        }

        private void GetFileDetails_BaseFare(XNode input)
        {
            FileDetails.Fare = System.Convert.ToDecimal((input as XElement).Attribute("Amount").Value);
        }

        private void GetFileDetails_EquivFare(XNode input)
        {
            if (staticalCode == "I")
                oSaveFile.TMR = System.Convert.ToDecimal((input as XElement).Attribute("BSR").Value);
            else if (staticalCode == "D")
            {
                if (dateofIssue == Convert.ToDateTime(DateTime.Now.ToShortDateString()))
                    oSaveFile.TMR = TodayTRM;
                else
                    oSaveFile.TMR = TKTVoidTRM;
            }
            FileDetails.TMR = oSaveFile.TMR;
        }

        private void GetFileDetails_PassengerName(XNode input)
        {
            foreach (XNode item in (input as XElement).DescendantNodes())
            {
                if (item.NodeType == System.Xml.XmlNodeType.Element)
                {
                    switch ((item as XElement).Name.ToString())
                    {
                        case "Surname":
                            FileDetails.PaxLastName = (item as XElement).Value;
                            break;
                        case "GivenName":
                            FileDetails.PaxFirstName = (item as XElement).Value;
                            break;
                        case "KIU_FOID":
                            FileDetails.DocumentID = (item as XElement).Attribute("Data").Value.ToString().Substring(2);
                            break;
                    }
                }
            }

            FileDetails.PaxType = (input as XElement).Attribute("PassengerTypeCode").Value;

            switch (FileDetails.PaxType)
            {
                case "A":
                    FileDetails.PaxType = "ADT";
                    break;
                case "I":
                    FileDetails.PaxType = "INF";
                    break;
                case "C":
                    FileDetails.PaxType = "CHD";
                    break;
                default:
                    break;
            }
        }

        private void GetFileDEtails_Commision(XNode input)
        {
            FileDetails.AgyCommission = System.Convert.ToDecimal((input as XElement).Attribute("Percentage").Value);
            FileDetails.AgyCommissionVal = System.Convert.ToDecimal((input as XElement).Attribute("Amount").Value);
            oSaveFile.FileDetails = new List<FileDetailsCheck>();
            oSaveFile.FileDetails.Add(FileDetails);
        }

        private void GetTaxesData_Taxes(XNode input)
        {
            TotalTaxesAmount = 0;
            FileTaxes FTaxes = new FileTaxes();
            foreach (XNode item in (input as XElement).DescendantNodes())
            {
                if (item.NodeType == System.Xml.XmlNodeType.Element)
                {
                    if ((item as XElement).Attribute("Paid").Value.ToString() == "0")
                    {
                        FTaxes.FileDetailId = FileDetails.FileDetailId;
                        FTaxes.TaxCode = (item as XElement).Attribute("TaxCode").Value;
                        FTaxes.Value = Convert.ToDecimal((item as XElement).Attribute("Amount").Value).ToString();
                        FTaxes.Base = FileDetails.Fare;
                        RM_DAL.InsertFileTaxesData(FTaxes);
                        TotalTaxesAmount += Convert.ToDecimal((item as XElement).Attribute("Amount").Value);
                    }
                }
            }

            FileDetails.FareWithTaxes = pay.Value;
            FileDetails.Fare = pay.Value - TotalTaxesAmount;
            FileDetails.ForeignFare = FileDetails.Fare / FileDetails.TMR;

        }

        private void GetPayments(XNode input)
        {
            if ((input as XElement).Attributes("Code").Count() > 0)
                pay.PaymentTypeId = GetPaymentMethodId((input as XElement).Attribute("Code").Value.ToString());
            else
                pay.PaymentTypeId = GetPaymentMethodId((input as XElement).Attribute("KIU_Code").Value.ToString());

            pay.FileDetailId = FileDetails.FileDetailId;
            if (pay.PaymentTypeId == 2)
            {
                pay.CardId = 0;
                pay.CardNumber = "";
                pay.ApprovalNumber = "";
                pay.ExpirationDate = "";
            }
            else if (pay.PaymentTypeId == 1)
            {
                pay.CardId = Convert.ToInt32(RM_DAL.LoadPaymentCardId(
                                                RM_DAL.LoadCustomerIdFromFileId(oSaveFile.FileId),
                                              //(input.NextNode as XElement).Attribute("CardCode").Value.ToString(),
                                              //(input.NextNode as XElement).Attribute("CardNumber").Value.ToString(),
                                              (input as XElement).Element("CreditCardInfo").Attribute("CardCode").Value.ToString(),
                                              (input as XElement).Element("CreditCardInfo").Attribute("CardNumber").Value.ToString(),
                                                FileDetails.PaxFirstName + " " + FileDetails.PaxLastName)
                                            );
                pay.CardNumber = (input as XElement).Element("CreditCardInfo").Attribute("CardNumber").Value;
                pay.ApprovalNumber = (input as XElement).Element("CreditCardInfo").Attribute("ApprovalCode").Value;
                pay.ExpirationDate = "";
            }
            RM_DAL.InsertPaymentData_VE(pay);

            //Actualiza las operaciones de los taxes()
            UpdateFileDetails(FileDetails);
        }

        #region Private Functions
        private int ValidateSupplierData(string SupplierCode)
        {
            int IDSup = 0;
            DataTable tblRes = RM_DAL.ValidateSupplierData(SupplierCode).Tables[0];

            if (tblRes.Rows.Count > 0)
                IDSup = int.Parse(tblRes.Rows[0]["ID"].ToString());

            return IDSup;
        }

        private void ValidateAgencyBranch()
        {
            DataSet AgencyData;

            AgencyData = RM_DAL.ValidateAgencyData(oSaveFile.OID, oRoutesFiles.BranchId);
            if (AgencyData.Tables[0].Rows.Count > 0)
            {
                bool ABID = System.Convert.ToBoolean(AgencyData.Tables[0].Rows[0]["AgencyExist"]);
                if (ABID)
                {
                    oSaveFile.AgencyBranchId = System.Convert.ToInt32(oRoutesFiles.BranchId);
                    oSaveFile.BranchId = System.Convert.ToInt32(oRoutesFiles.BranchId);
                }
                else
                {
                    oSaveFile.AgencyBranchId = oRoutesFiles.BranchId;
                    oSaveFile.BranchId = oRoutesFiles.BranchId;
                }
            }
        }

        private int GetPaymentMethodId(string code)
        {
            if (code == "IN")
            {
                code = "CA";
            }
            return RM_DAL.GetPaymentMethodId(code);
        }

        private void InsertLogsAndOthers()
        {
            //Insert AuditLog
            AuditLog auditLog = new AuditLog();
            auditLog.DocumentValue = oSaveFile.FileId.ToString();
            auditLog.TransTypeCode = 239;
            auditLog.TransDate = DateTime.Now;
            auditLog.UserName = "ROBOT_USER";
            RM_DAL.SaveAuditLog(auditLog);

            //Insert FADocumentTrace
            // ESTO ES SOLO PARA LOS EXPEDIENTES VER TABLAS FADocumentType Y AutomaticDocumentStates!!!!!!!!!!!!!
            if (oSaveFile.GDSStateID == 1)
            {
                GDSFileStateFaDocument = 4;
            }
            else if (oSaveFile.GDSStateID == 2)
            {
                GDSFileStateFaDocument = 1;
            }
            RM_DAL.SaveFADocumentTrace(oSaveFile.FileId, GDSFileStateFaDocument);

            //Insert File__FAIssueXDocument
            List<int> IssueIds = new List<int>() { 1, 2, 4, 5, 6, 7, 11, 12, 13, 14, 15, 18, 21 }; //Listado de Issues definidos para Kiu
            
            foreach (int issueId in IssueIds)
            {
                //if (issueId == 1 && oSaveFile.RM_DocNum == null || oSaveFile.RM_DocNum == "")
                //{
                //    RM_DAL.SaveInsertFile__FAIssueXDocument(oSaveFile.FileId, issueId);
                //}
                //else if (issueId == 2 && oSaveFile.RM_DocType == null || oSaveFile.RM_DocType == "" || oSaveFile.RM_DocType == "0")
                //{
                //    RM_DAL.SaveInsertFile__FAIssueXDocument(oSaveFile.FileId, issueId);
                //}
                //else if (issueId == 4 && oSaveFile.rm == null || oSaveFile.RM_DocType == "" || oSaveFile.RM_DocType == "0")
                //{
                //    RM_DAL.SaveInsertFile__FAIssueXDocument(oSaveFile.FileId, issueId);
                //}

                RM_DAL.SaveInsertFile__FAIssueXDocument(oSaveFile.FileId, issueId);
            }

            if (pay.PaymentTypeId == 1) //si hace el pago con tajeta solo o combinado se guarda el Issue # 3
                RM_DAL.SaveInsertFile__FAIssueXDocument(oSaveFile.FileId, 3);

            //Insert GDSFile            
            GDSFile gdsfile = new GDSFile();
            gdsfile.Filename = _eRecord.FileName;
            gdsfile.PNR = oSaveFile.PNR;
            gdsfile.GDSID = 5;
            gdsfile.XmlData = XML.ToString();
            gdsfile.UploadDate = DateTime.Now;
            gdsfile.StateID = oSaveFile.GDSStateID;
            gdsfile.IsIMR = false;
            gdsfile.ErrorDescription = "";
            gdsfile.FileID = oSaveFile.FileId;
            gdsfile.GDSSign = GDSSign;

            RM_DAL.SaveInsertGDSFile(gdsfile);

        }

        private void ValidateRemaks(XNode input)
        {
            Remarks = new Dictionary<string, string>();
            // if (oSaveFile.DocIssues.Count != 0 || oSaveFile.DocIssuesOptional.Count != 0 || oSaveFile.DocIssuesSpecial.Count != 0)

            oSaveFile.DocIssues = new Dictionary<int, string>();
            oSaveFile.DocIssuesOptional = new Dictionary<int, string>();
            oSaveFile.DocIssuesSpecial = new Dictionary<int, string>();

            if (((XElement)input).Attribute("Info").Value != string.Empty)
            {
                var info = ((XElement)input).Attribute("Info").Value.ToString().Split('*', ',');

                for (int i = 0; i < info.Length; i++)
                {
                    if (info[i].Contains("NUM"))
                    {
                        oSaveFile.RM_DocNum = info[i].Split('/')[1];
                    }
                    else if (info[i].Contains("TIPODOC"))
                    {

                        oSaveFile.RM_DocType = info[i].Split('/')[1];

                    }


                }
            }

            if (oSaveFile.RM_DocType != null && oSaveFile.RM_DocNum != "0")
            {
                oSaveFile.customerExists = Util.CustomerExists(oSaveFile.RM_DocNum, oSaveFile.RM_DocType);
                if (!oSaveFile.customerExists)
                {
                    strErrorDescriptionRM += "El cliente no esta creado. ";

                    oSaveFile.CustomerId = 0;
                    oSaveFile.GDSStateID = 2;
                }
                else
                {
                    ValidateDocType();
                    UpdateFile();
                    oSaveFile.GDSStateID = 1;
                }

            }
            else {
                oSaveFile.CustomerId = 0;
                oSaveFile.GDSStateID = 2;
                strErrorDescriptionRM += "Falta identificación del cliente. ";
            }




            //    if (!Remarks.ContainsKey("NUM"))
            //    oSaveFile.DocIssues.Add(1, "");
            //else
            //    oSaveFile.RM_DocNum = Remarks["NUM"];

            //if (!Remarks.ContainsKey("TIPODOC"))
            //    oSaveFile.DocIssues.Add(2, "");
            //else
            //{
            //    oSaveFile.RM_DocType = Remarks["TIPODOC"];
            //    ValidateDocType();
            //}


            //if (Remarks.ContainsKey("DESCUENTO"))
            //{
            //    oSaveFile.RM_DESCUENTO = System.Convert.ToDecimal(Remarks["DESCUENTO"]);
            //}

            //if (Remarks.ContainsKey("FEE"))
            //{
            //    oSaveFile.RM_Fee = System.Convert.ToDecimal(Remarks["FEE"]);
            //}

            //if (Remarks.ContainsKey("IVAFEE"))
            //{
            //    oSaveFile.RM_IvaFee = System.Convert.ToDecimal(Remarks["IVAFEE"]);
            //}

            //if (!Remarks.ContainsKey("TV"))
            //    oSaveFile.DocIssuesOptional.Add(14, "Falta remark Codigo del Tipo de viaje");
            //else
            //    oSaveFile.SalesTypeId = System.Convert.ToInt32(Remarks["TV"]);

            //if (!Remarks.ContainsKey("DT"))
            //    oSaveFile.DocIssuesOptional.Add(15, "Falta remark Codigo del Destino");
            //else
            //    oSaveFile.DestinationId = System.Convert.ToInt32(Remarks["DT"]);

            //if (!Remarks.ContainsKey("VENDEDOR"))
            //    oSaveFile.DocIssuesOptional.Add(21, "");
            //else
            //    oSaveFile.EmpSalesmanId = Remarks["VENDEDOR"];


            //if (Remarks.ContainsKey("TIQUETEADOR"))
            //    oSaveFile.AgentId = Remarks["TIQUETEADOR"];

            //if (!Remarks.ContainsKey("SUCURSAL"))
            //    oSaveFile.DocIssuesOptional.Add(23, "");
            //else
            //    oSaveFile.RM_Branch = Remarks["SUCURSAL"];

            //if (!Remarks.ContainsKey("OB"))
            //    oSaveFile.DocIssuesOptional.Add(18, "");
            //else
            //    oSaveFile.Observation = Remarks["OB"];

            //if (!Remarks.ContainsKey("RV"))
            //    oSaveFile.DocIssuesSpecial.Add(7, "Falta remark Razón de Viaje");
            //else
            //    oSaveFile.TR = Remarks["RV"];

            //if (!Remarks.ContainsKey("ID"))
            //    oSaveFile.DocIssuesSpecial.Add(5, "Falta remark ID de empleados");
            //else
            //    oSaveFile.IdEmployees = Remarks["ID"];

            //if (!Remarks.ContainsKey("CC"))
            //    oSaveFile.DocIssuesSpecial.Add(4, "Falta remark Centro de Costo");
            //else
            //    oSaveFile.CostCenter = Remarks["CC"];
            //if (!Remarks.ContainsKey("OS"))
            //    oSaveFile.DocIssuesSpecial.Add(6, "Falta remark Orden de Servicio");
            //else
            //    oSaveFile.ServiceOrder = Remarks["OS"];

        }

        private void UpdateFile()
        {


            ValidateCustomerID();
            RM_DAL.UpdateFileCustomerIdKIU(oSaveFile);
        }

        private void ValidateCustomerID()
        {
            //CustomerData
            DataSet CustomerData;
            CustomerData = RM_DAL.ValidateCustomerData(oSaveFile.RM_DocNum, oSaveFile.DocTypeID);
            if (CustomerData.Tables[0].Rows.Count > 0)
            {
                oSaveFile.CustomerId = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerId"].ToString());
                oUtilities.GenerateRef = int.Parse(CustomerData.Tables[0].Rows[0]["DocumentToGenerate"].ToString());
                CustomerType = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerTypeId"].ToString());

                oUtilities.IsCCAct = IsCCAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HCostCenter"].ToString());
                oUtilities.IsIdEmpAct = IsIdEmpAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HEmployees"].ToString());
                oUtilities.IsTRAct = IsTRAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HReasonCode"].ToString());
                oUtilities.IsSOAct = IsSOAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HOrderonwatch"].ToString());

                CustomerThirdpartyId = int.Parse(CustomerData.Tables[0].Rows[0]["ThirdPartyId"].ToString());
                if (oSaveFile.EmpSalesmanId == "0")
                    oSaveFile.EmpSalesmanId = CustomerData.Tables[0].Rows[0]["SalesManID"].ToString();

                GenerateRef = oUtilities.GenerateRef;
            }
            else
            {
                oSaveFile.DocIssues.Add(24, "");
                oUtilities.DocState = 2;
            }

            if (CustomerType == 2)
                oSaveFile.DocIssuesSpecial.Clear();

            //if (oSaveFile.AgentId == "")
            //{
            //    ValidateAgentdata(CustomerData);
            //}
        }



        private void ValidateDocType()
        {
            switch (oSaveFile.RM_DocType)
            {
                case "CEDULA":
                    oSaveFile.DocTypeID = 1;
                    break;
                case "PASAPORTE":
                    oSaveFile.DocTypeID = 2;
                    break;
                case "CEDULA DE EXTRANJERIA":
                    oSaveFile.DocTypeID = 3;
                    break;
                case "NIT":
                    oSaveFile.DocTypeID = 4;
                    break;
                case "TARJETA DE IDENTIDAD":
                    oSaveFile.DocTypeID = 5;
                    break;
                case "TUTOR O REPRESENTANTE":
                    oSaveFile.DocTypeID = 6;
                    break;
                case "NUIP":
                    oSaveFile.DocTypeID = 7;
                    break;
                case "REGISTRO DE NACIMIENTO":
                    oSaveFile.DocTypeID = 8;
                    break;
                case "TARJETA DE EXTRANJERIA":
                    oSaveFile.DocTypeID = 9;
                    break;
                case "TIPO DE DOCUMENTO EXTRANJERO":
                    oSaveFile.DocTypeID = 10;
                    break;
            }

        }

        public bool KIUSave(FileCheck oSaveFile)
        {
            bool procesado = false;


            

                if (CustomerType != 3 && GenerateRef != 1)
                {
                    strErrorDescriptionRM += " Expediente Generado. ";
                    procesado = true;
                }
            

            Obsrv += strErrorDescriptionRM;
            return procesado;
        }

        #endregion


    }
}
