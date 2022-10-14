using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FillSabreU;
using System.Data;
using System.IO;
using System.Configuration;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities;
using System.Text.RegularExpressions;
using System.Globalization;


namespace SabreUIR_IntegraReader
{
    public class UIR_Reader
    {
        dsTravelFile dsPNR = new dsTravelFile();
        RecordManagement RM_DAL;
        Utilities _oUtilities;
        FileCheck oSaveFile;
        int GenerateRef = 0;
        int CustomerType = 0;
        bool IsCCAct = false;
        bool IsIdEmpAct = false;
        bool IsTRAct = false;
        bool IsSOAct = false;
        int CustomerThirdpartyId = 0;
        decimal TKTVoidTRM = 0;
        decimal TodayTRM = 0;

        Dictionary<string, string> Remarks;


        #region Properties
        string _PathApp;
        string _Obsrv = string.Empty;
        bool _OKProcess = true;

        public bool OKProcess
        {
            get { return _OKProcess; }
            set { _OKProcess = value; }
        }

        public string Obsrv
        {
            get { return _Obsrv; }
            set { _Obsrv = value; }
        }

        public string PathApp
        {
            get { return _PathApp; }
            set { _PathApp = value; }
        }

        string _DirFil;

        public string DirFil
        {
            get { return _DirFil; }
            set { _DirFil = value; }
        }
        string _DirCopy;

        public string DirCopy
        {
            get { return _DirCopy; }
            set { _DirCopy = value; }
        }
        string _Extension;

        public string Extension
        {
            get { return _Extension; }
            set { _Extension = value; }
        }

        string _FileName;

        public string FileName
        {
            get { return _FileName; }
            set { _FileName = value; }
        }

        RoutesFiles _oRoutesFiles;

        public RoutesFiles oRoutesFiles
        {
            get { return _oRoutesFiles; }
            set { _oRoutesFiles = value; }
        }

        public Utilities oUtilities
        {
            get { return _oUtilities; }
            set { _oUtilities = value; }
        }


        #endregion

        clsFillSabre objSab;
        DataSet dsConfig;
        DataTable tblCompany;

        public UIR_Reader()
        {
            //LoadConfg();
        }


        public void LoadConfg(FileCheck InitInfo)
        {
            RM_DAL = new RecordManagement();

            dsConfig = new DataSet();
            objSab = new clsFillSabre();
            tblCompany = new DataTable("Sabreconfig");

            tblCompany.Columns.Add("DirFil", System.Type.GetType("System.String"));
            tblCompany.Columns.Add("DirCopy", System.Type.GetType("System.String"));
            tblCompany.Columns.Add("Extension", System.Type.GetType("System.String"));

            tblCompany.Rows.Add(_DirFil, _DirCopy, _Extension);

            dsConfig.Tables.Add(tblCompany);

            //dsConfig.ReadXml(Path.Combine(_PathApp, "Sabreconfig.xml"));

            objSab.DirFill = dsConfig.Tables[0].Rows[0]["DirFil"].ToString();
            objSab.DirCopyFill = dsConfig.Tables[0].Rows[0]["DirCopy"].ToString();

            if (string.IsNullOrEmpty(dsConfig.Tables[0].Rows[0]["Extension"].ToString()))
                objSab.Extension = "FIL";
            else
                objSab.Extension = dsConfig.Tables[0].Rows[0]["Extension"].ToString();

            //ReadRemarksFromFile(objSab.DirCopyFill);

            ReadHeader(objSab.DirCopyFill);

            oSaveFile = new FileCheck();

            objSab.TravelAgencyBranchID = InitInfo.AgencyBranchId;
            objSab.udlFile = "BackOffice.udl";
            objSab.User = InitInfo.UserCode;
            objSab.Client7 = true;
            objSab.ContinueNext = true;
            objSab.ThirID = InitInfo.CustomerId; //FIX
            objSab.Locator = InitInfo.PNR;
            objSab.dsReserva = dsPNR;
            objSab.DestinationID = InitInfo.DestinationId; //RMK
            objSab.CoinIataCode = InitInfo.CoinIATACode;
            objSab.TRM = InitInfo.TMR;
            objSab.Observations = InitInfo.Observation; //RMK
            objSab.SalesManID = System.Convert.ToInt32(InitInfo.EmpSalesmanId); //RMK

            objSab.SalesTypeId = InitInfo.SalesTypeId; //RMK
            objSab.ServiceOrder = string.Empty; //RMK
            oSaveFile.AgentName = _oUtilities.GDSSign = Remarks["UsrSine"];
            objSab.AgentID = 1; //RMK //FIX




            oSaveFile = InitInfo;
        }

        public void LoadConfg()
        {
            RM_DAL = new RecordManagement();
            dsConfig = new DataSet();
            objSab = new clsFillSabre();
            tblCompany = new DataTable("Sabreconfig");

            tblCompany.Columns.Add("DirFil", System.Type.GetType("System.String"));
            tblCompany.Columns.Add("DirCopy", System.Type.GetType("System.String"));
            tblCompany.Columns.Add("Extension", System.Type.GetType("System.String"));

            tblCompany.Rows.Add(_DirFil, _DirCopy, _Extension);

            dsConfig.Tables.Add(tblCompany);

            //dsConfig.ReadXml(Path.Combine(_PathApp, "Sabreconfig.xml"));

            objSab.DirFill = dsConfig.Tables[0].Rows[0]["DirFil"].ToString();
            objSab.DirCopyFill = dsConfig.Tables[0].Rows[0]["DirCopy"].ToString();

            if (string.IsNullOrEmpty(dsConfig.Tables[0].Rows[0]["Extension"].ToString()))
                objSab.Extension = "FIL"; //objSab.Extension = "PNR";
            else
                objSab.Extension = dsConfig.Tables[0].Rows[0]["Extension"].ToString();

            oSaveFile = new FileCheck();
            oSaveFile.AgentId = "";
            ReadRemarksFromFile(objSab.DirCopyFill);

            oSaveFile.OID = Remarks["OfficeID"];
            //oSaveFile.RM_Branch = Remarks.ContainsKey("SUCURSAL") ? Remarks["SUCURSAL"] : string.Empty;
            oSaveFile.PNR = Remarks.ContainsKey("PNR") ? Remarks["PNR"] : string.Empty;
            //oSaveFile.DestinationId = System.Convert.ToInt32(Remarks["DT"]);
            oSaveFile.CoinIATACode = oRoutesFiles.Country.StartsWith("Venezuela") ? "VEF" : "COP";
            //oSaveFile.Observation = Remarks.ContainsKey("OB") ? Remarks["OB"] : String.Empty;
            //oSaveFile.SalesTypeId = Remarks.ContainsKey("TV") ? System.Convert.ToInt32(Remarks["TV"]) : 0;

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
                oSaveFile.AgentName = Remarks["UsrSine"];

            }

            oSaveFile.CreationDate = ValidateTRMDate(Remarks["TRMDate"]);



            ValidateBranch();
            ValidateCustomerID();
            ValidateEmpSalesMan();

            TKTVoidTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, false)));
            TodayTRM = System.Convert.ToDecimal((RM_DAL.GetTRM(oSaveFile, true)));

            if (TKTVoidTRM == 0)
                TKTVoidTRM = TodayTRM;

            objSab.TravelAgencyBranchID = oSaveFile.AgencyBranchId;
            objSab.udlFile = "BackOffice.udl";
            objSab.User = oSaveFile.UserCode;
            objSab.Client7 = true;
            objSab.ContinueNext = true;
            objSab.ThirID = oSaveFile.CustomerId; //FIX
            objSab.Locator = oSaveFile.PNR;
            objSab.dsReserva = dsPNR;
            objSab.DestinationID = oSaveFile.DestinationId; //RMK
            objSab.CoinIataCode = oSaveFile.CoinIATACode;
            objSab.TRM = TKTVoidTRM;//InitInfo.TMR;
            objSab.Observations = oSaveFile.Observation; //RMK
            objSab.SalesManID = System.Convert.ToInt32(oSaveFile.EmpSalesmanId); //RMK
            objSab.AgentID = 1; //RMK //FIX
            objSab.SalesTypeId = oSaveFile.SalesTypeId; //RMK
            objSab.ServiceOrder = oSaveFile.ServiceOrder; //RMK

            //oSaveFile = InitInfo;
        }

        public FileCheck LoadSabreUIR()
        {
            FileCheck oSaveFile;
            try
            {
                objSab.LoadFill();

                oSaveFile = InsertFIle();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oSaveFile;
        }

        private FileCheck InsertFIle()
         {
            try
            {
                RM_DAL = new RecordManagement();
                int ReferenceID = 0;
                int EmployeeID = 0;
                int CCostCenterId = 0;
                int CReasoncodeId = 0;
                int TicketCount = 0;
                oSaveFile.FileDetails = new List<FileDetailsCheck>();

                FileDetailsCheck FileDetailsData;

                if (!_oUtilities.IsIMR)
                {

                    RM_DAL.BeginTrans();

                    #region File


                    oSaveFile.TMR = objSab.TRM;
                    oSaveFile.CustomerId = objSab.ThirID;
                    oSaveFile.PNR = objSab.Locator;
                    oSaveFile.AgencyBranchId = objSab.TravelAgencyBranchID;
                    oSaveFile.UserCode = objSab.User;
                    //oSaveFile.FileStateId = FROM XML VALIDATIONS
                    oSaveFile.CoinIATACode = objSab.CoinIataCode;
                    oSaveFile.DestinationId = objSab.DestinationID;
                    //oSaveFile.EmpAgentId = objSab.AgentID;
                    //oSaveFile.EmpSalesmanId = FROM XML VALIDATIONS
                    oSaveFile.Observation = objSab.Observations;
                    oSaveFile.SalesTypeId = objSab.SalesTypeId;
                    //oSaveFile.DocStatus = FROM XML VALIDATIONS
                    oSaveFile.ServiceOrder = oUtilities.IsSOAct ? objSab.ServiceOrder : string.Empty;

                    if (oSaveFile.DocIssues.Count == 0)
                    {
                        oSaveFile.DocStatus = 4;
                        _oUtilities.DocState = 1;
                        _oUtilities.Aud_TransacType = 238;
                    }
                    else
                    {
                        oSaveFile.DocStatus = 1;
                        _oUtilities.DocState = 2;
                        _oUtilities.Aud_TransacType = 239;
                    }

                    oSaveFile.FileId = _oUtilities.FileID = System.Convert.ToInt32(RM_DAL.InsertFileData(oSaveFile).Tables[0].Rows[0][0]);

                    #endregion

                    #region FIle Details

                    EmployeeID = _oUtilities.ValidateEmployeeID(oSaveFile);
                    CCostCenterId = _oUtilities.ValidateCCostCenter(oSaveFile);
                    CReasoncodeId = _oUtilities.ValidateCReasoncodeId(oSaveFile);

                    if (EmployeeID == -1)
                    {
                        oSaveFile.DocIssuesSpecial.Add(9, "");
                        EmployeeID = 0;
                    }


                    if (CCostCenterId == -1)
                    {
                        oSaveFile.DocIssuesSpecial.Add(8, "");
                        CCostCenterId = 0;
                    }

                    if (CReasoncodeId == -1)
                    {
                        oSaveFile.DocIssuesSpecial.Add(10, "");
                        CReasoncodeId = 0;
                    }



                    foreach (DataRow itemFileDetail in objSab.dsReserva.Tables["FileDetails"].Rows)
                    {
                        //File Details

                        FileDetailsData = new FileDetailsCheck();

                        int FDId = Convert.ToInt32(itemFileDetail["ID"]);

                        FileDetailsData.ProductId = Convert.ToInt32(itemFileDetail["ProductId"]);
                        FileDetailsData.FareWithTaxes = Convert.ToDecimal(itemFileDetail["FareWithTaxes"]);
                        FileDetailsData.Fare = Convert.ToDecimal(itemFileDetail["Fare"]);
                        FileDetailsData.AmadeusValidationValue = itemFileDetail["AmadeusValidationValue"].ToString();
                        FileDetailsData.PaxFirstName = itemFileDetail["PaxFirstName"].ToString();
                        FileDetailsData.PaxLastName = itemFileDetail["PaxLastName"].ToString();
                        FileDetailsData.PaxType = itemFileDetail["PaxType"].ToString();
                        FileDetailsData.CEmyId = EmployeeID;
                        FileDetailsData.CReasoncodeId = CReasoncodeId;
                        FileDetailsData.CCostCenterId = CCostCenterId;
                        FileDetailsData.ProductStateId = 2;
                        FileDetailsData.SupplierId = Convert.ToInt32(itemFileDetail["SupplierId"]);

                        FileDetailsData.ForeignFare = Convert.ToDecimal(itemFileDetail["ForeignFare"]);
                        FileDetailsData.TourCode = itemFileDetail["TourCode"].ToString();
                        FileDetailsData.ReferenceValue = oSaveFile.RM_ReferenceValue;

                        FileDetailsData.FileDetailId = System.Convert.ToInt32(RM_DAL.InsertFileDetailData(FileDetailsData, oSaveFile));

                        //TODO: Exchenges TKT


                        // Ticket Data

                        DataRow[] TktXFileDetail = objSab.dsReserva.Tables["Ticket"].Select(string.Format("FileDetailId = {0}", FDId));



                        bool IsChecked = false;
                        bool IsConjucted = false;

                        DataRow[] TktXReIssue = objSab.dsReserva.Tables["SecondTicket"].Select(string.Format("FileDetailId = {0}", FDId));

                        List<string> ExchTKT = new List<string>();

                        foreach (DataRow itemRIssue in TktXReIssue)
                        {
                            //IsChecked = System.Convert.ToBoolean(itemRIssue["IsChecked"]);
                            //IsConjucted = System.Convert.ToBoolean(itemRIssue["IsConjucted"]);
                            ExchTKT.Add(itemRIssue["TicketNumber"].ToString());
                        }



                        foreach (DataRow itemTkt in TktXFileDetail)
                        {
                            Ticket itemTicket = new Ticket();

                            IsChecked = System.Convert.ToBoolean(itemTkt["IsChecked"]);
                            itemTicket.ConjutiveTicketNumber = System.Convert.ToBoolean(itemTkt["IsConjunted"]);

                            itemTicket.TicketNumber = string.Format("{0}{1}", itemTkt["SerieNumber"], itemTkt["TicketNumber"]);
                            Fare f = new Fare();
                            RM_DAL.InsertTicketData(itemTicket, FileDetailsData, IsChecked, ExchTKT, f);
                            TicketCount += 1;
                        }


                        //File Taxes Data

                        DataRow[] TktXFileTaxesData = objSab.dsReserva.Tables["FileTaxes"].Select(string.Format("FileDetailsId = {0}", FDId));

                        foreach (DataRow itemTax in TktXFileTaxesData)
                        {
                            FileTaxes FTaxes = new FileTaxes();
                            FTaxes.FileDetailId = FileDetailsData.FileDetailId;
                            FTaxes.TaxCode = itemTax["TaxCode"].ToString();
                            FTaxes.Value = itemTax["Value"].ToString();
                            FTaxes.Base = FileDetailsData.Fare;//Convert.ToDecimal(itemTax["Base"] == DBNull.Value ? 0 : itemTax["Base"]);

                            RM_DAL.InsertFileTaxesData(FTaxes);
                        }


                        //Payments Data

                        DataRow[] TktXPaymentsData = objSab.dsReserva.Tables["Payments"].Select(string.Format("FileDetailId = {0}", FDId));

                        oSaveFile.LstPayments = new List<Payments>();

                        foreach (DataRow itemPay in TktXPaymentsData)
                        {

                            //TODO: VAlidate Payment Card Exist

                            Payments Pay = new Payments();
                            Pay.FileDetailId = FileDetailsData.FileDetailId;
                            Pay.PaymentTypeId = Convert.ToInt32(itemPay["PaymentMethodId"]);
                            Pay.Value = Convert.ToDecimal(itemPay["Value"]);
                            Pay.CardId = Convert.ToInt32(itemPay["CardId"]);
                            Pay.ApprovalNumber = itemPay["Authorization"].ToString();

                            RM_DAL.InsertPaymentData(Pay);

                            oSaveFile.LstPayments.Add(Pay);


                        }

                        //Itinerary Data

                        DataRow[] ItineraryData = objSab.dsReserva.Tables["Itinerary"].Select(string.Format("FileDetailId = {0}", FDId));

                        foreach (DataRow itemAirSegment in ItineraryData)
                        {
                            AirSegment Itinerary = new AirSegment();

                            Itinerary.DepartureDate = Convert.ToDateTime(itemAirSegment["DepartureDate"]);
                            Itinerary.ArrivalDate = Convert.ToDateTime(itemAirSegment["ArrivalDate"]);
                            Itinerary.FlightNumber = itemAirSegment["FlightNumber"].ToString();
                            Itinerary.OriginAirportCode = itemAirSegment["DepartureAirportIATACode"].ToString();
                            Itinerary.DestinationAirportCode = itemAirSegment["ArrivalAirportIATACode"].ToString();
                            Itinerary.ClassService = itemAirSegment["AirClassDesc"].ToString();

                            RM_DAL.InsertItineraryData(Itinerary, FileDetailsData.FileDetailId);
                        }

                        oSaveFile.FileDetails.Add(FileDetailsData);
                    }
                    #endregion

                    #region Reference

                    if (!_oUtilities.IsSOAct)
                        oSaveFile.DocIssuesSpecial.Remove(6);

                    if (_oUtilities.GenerateRef == 1)
                    {
                        bool IsDomesticTRM = true;
                        bool IsOKGFG = true;
                        bool IsTAFeeOK = true;

                        //Validate Customer Configuration
                        if (_oUtilities.IsCCAct)
                        {
                            if (oSaveFile.DocIssuesSpecial.ContainsKey(4) || oSaveFile.DocIssuesSpecial.ContainsKey(8))
                                IsOKGFG = false;
                        }

                        if (_oUtilities.IsIdEmpAct)
                        {
                            if (oSaveFile.DocIssuesSpecial.ContainsKey(5) || oSaveFile.DocIssuesSpecial.ContainsKey(9))
                                IsOKGFG = false;
                        }

                        if (_oUtilities.IsTRAct)
                        {
                            if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(10))
                                IsOKGFG = false;
                        }

                        if (_oUtilities.IsSOAct)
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


                                if (_oUtilities.Validate_TV(oSaveFile))
                                {
                                    if (_oUtilities.Validate_DT(oSaveFile))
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
                                                if (TicketCount > 0)
                                                {
                                                    foreach (FileDetailsCheck itemTkt in oSaveFile.FileDetails)
                                                    {
                                                        if (itemTkt.ProductId == 3 && oSaveFile.TMR == 0)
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
                                                                    IsTAFeeOK = false;
                                                                    break;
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
                                                                    IsTAFeeOK = false;
                                                                    break;
                                                                }
                                                                else if (TAFee.IDFee != 0)
                                                                {
                                                                    FD = new FileDetailsCheck();
                                                                    FD.FileDetailId = TAFee.IDFee;
                                                                    FDL.Add(FD);
                                                                }


                                                            }


                                                            //insertar descuento a la remisión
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

                                                            foreach (FileDetailsCheck itemFD in FDL)
                                                            {
                                                                oSaveFile.FileDetails.Add(itemFD);
                                                            }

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
                                                                _oUtilities.Aud_TransacType = 240;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            //Observación: No se puede crear la remisión Tiquete Facturtado.      
                                                            Obsrv = "Observación: No se puede crear la remisión Tiquete Facturado.";
                                                        }
                                                    }
                                                    else
                                                        oSaveFile.DocIssuesOptional.Add(19, "");

                                                }
                                            }
                                            else
                                            {
                                                //Observación: No se puede crear la remisión porque existe un cierre de factura.                            
                                                Obsrv = "Observación: No se puede crear la remisión porque existe un cierre de factura.";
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
                                    Obsrv += string.Format("{0} - ", itemRMSpecial.Value);
                                }
                            }

                            Obsrv = "Observación: Remisión creada.";
                        }
                        else
                            Obsrv = "Observación: No se puede crear la remisión, falta información.";
                    }

                    #endregion

                    #region End Of Transaction

                    if (oSaveFile.DocIssues.Count != 0 || oSaveFile.DocIssuesOptional.Count != 0 || oSaveFile.DocIssuesSpecial.Count != 0)
                    {
                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssues)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, oSaveFile.FileId);
                            _oUtilities.DocState = 2;
                        }

                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssuesOptional)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, oSaveFile.FileId);
                            //_oUtilities.DocState = 2;
                        }

                        foreach (KeyValuePair<int, string> itemKey in oSaveFile.DocIssuesSpecial)
                        {
                            RM_DAL.InsertIssueXDoc(itemKey.Key, oSaveFile.FileId);
                            if (_oUtilities.CustomerType == 3)
                            //if (CustomerType == 3)
                            {
                                if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(4))
                                {
                                    _oUtilities.DocState = 2;
                                    //oSaveFile.DocStatus = 1;
                                }
                            }

                            if (_oUtilities.CustomerType == 3)
                            //if (CustomerType == 3)
                            {
                                if (oSaveFile.DocIssuesSpecial.ContainsKey(7) || oSaveFile.DocIssuesSpecial.ContainsKey(4))
                                {
                                    _oUtilities.DocState = 2;
                                    //oSaveFile.DocStatus = 1;
                                }
                            }
                        }
                    }
                    else
                        _oUtilities.DocState = 1;

                    //Insert FADocumentTrace
                    RM_DAL.InsertFADocumentTrace(oSaveFile.FileId, oSaveFile.DocStatus, _oUtilities.Aud_TransacType, ReferenceID);

                    _oUtilities.PNR = oSaveFile.PNR;
                    _oUtilities.Obsrv = Obsrv;

                    //if (Remarks.Count > 0)
                    //{
                    //    foreach (var raw in Remarks)
                    //    {
                    //                  RM_DAL.InsertLogRemarksDocumentador(raw.Key +":"+ raw.Value, null,oSaveFile.FileId);
                    //    }
                    //}
                    //else
                    //  RM_DAL.InsertLogRemarksDocumentador("SIN REMARKS", null,oSaveFile.FileId);
                    //    RM_DAL.CommitTrans();
                    //    _OKProcess = true;

                    #endregion
                    RM_DAL.CommitTrans();
                }
                else
                {
                    _oUtilities.PNR = oSaveFile.PNR;
                    _OKProcess = false;
                }

                objSab = new clsFillSabre();

            }
            catch (Exception ex)
            {
                RM_DAL.RollbackTrans();
                _oUtilities.DocState = 3;
                throw ex;
            }

            return oSaveFile;
        }


        private void ReadRemarksFromFile(string Path)
        {
            try
            {
                oSaveFile.GDS = 2;
                string OfficeID = string.Empty;
                string PNR = string.Empty;
                string[] Lines = File.ReadAllLines(Path);
                string UsrSine = string.Empty;
                string TRMDate = string.Empty;
                Remarks = new Dictionary<string, string>();


                if (Lines.Length > 0)
                {
                    if (Lines[0].StartsWith("AA") && Lines[0].Length > 100 && !string.IsNullOrEmpty(Lines[0]))
                    {
                        OfficeID = Lines[0].Substring(43, 10).Trim();
                        PNR = Lines[0].Substring(53, 8).Trim();
                        UsrSine = Lines[0].Substring(88, 10).Trim();
                        TRMDate = Lines[0].Substring(2, 5).Trim();
                    }
                    else if (Lines[1].StartsWith("M0") && Lines[0].Length > 100 && !string.IsNullOrEmpty(Lines[1]))
                    {
                        OfficeID = Lines[0].Substring(43, 10).Trim();
                        PNR = Lines[0].Substring(53, 8).Trim();
                        UsrSine = Lines[0].Substring(88, 10).Trim();
                    }
                }

                Remarks.Add("OfficeID", OfficeID.Replace(" ", string.Empty));
                Remarks.Add("PNR", PNR);
                Remarks.Add("UsrSine", UsrSine);
                Remarks.Add("TRMDate", TRMDate);


                //string strRegEx = @"^M8\d{2}\s?(?<rmName>\w+)\/(?<rmValue>\w.*)";
                string strRegEx = @"M8\d{2}\s?(?<rmName>\w+)\/(?<rmValue>(\w*[ ._,-w]*\w*)*)";

                Regex reg = new Regex(strRegEx, RegexOptions.Multiline);

                foreach (string itemLine in Lines)
                {
                    MatchCollection match = reg.Matches(itemLine);
                    if (match.Count > 0)
                    {
                        foreach (Match item in match)
                        {
                            if (!Remarks.ContainsKey(item.Groups["rmName"].Value.Trim()))
                                Remarks.Add(item.Groups["rmName"].Value.Trim(), item.Groups["rmValue"].Value.Trim());

                        }
                    }
                }

                ValidateRemaks();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void ValidateBranch()
        {
            //Sucursal
            DataSet AgencyData;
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
        }

        private void ValidateCustomerID()
        {
            //CustomerData
            DataSet CustomerData;
            CustomerData = RM_DAL.ValidateCustomerData(oSaveFile.RM_DocNum, oSaveFile.DocTypeID);
            if (CustomerData.Tables[0].Rows.Count > 0)
            {
                oSaveFile.CustomerId = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerId"].ToString());
                _oUtilities.GenerateRef = int.Parse(CustomerData.Tables[0].Rows[0]["DocumentToGenerate"].ToString());
                CustomerType = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerTypeId"].ToString());

                _oUtilities.IsCCAct = IsCCAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HCostCenter"].ToString());
                _oUtilities.IsIdEmpAct = IsIdEmpAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HEmployees"].ToString());
                _oUtilities.IsTRAct = IsTRAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HReasonCode"].ToString());
                _oUtilities.IsSOAct = IsSOAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HOrderonwatch"].ToString());

                CustomerThirdpartyId = int.Parse(CustomerData.Tables[0].Rows[0]["ThirdPartyId"].ToString());
                if (oSaveFile.EmpSalesmanId == "0")
                    oSaveFile.EmpSalesmanId = CustomerData.Tables[0].Rows[0]["SalesManID"].ToString();
            }
            else
            {
                oSaveFile.DocIssues.Add(24, "");
                _oUtilities.DocState = 2;
            }

            if (CustomerType == 2)
                oSaveFile.DocIssuesSpecial.Clear();

            if (oSaveFile.AgentId == "")
            {
                ValidateAgentdata(CustomerData);
            }
        }

        private void ValidateEmpSalesMan()
        {
            //Sales Man Data
            if (oSaveFile.EmpSalesmanId != "0")
            {
                DataTable SalesManData = RM_DAL.ValidateSalesManData(oSaveFile);
                if (SalesManData.Rows.Count > 0)
                    oSaveFile.EmpSalesmanId = SalesManData.Rows[0]["IDEmployee"].ToString();
                else
                    oSaveFile.EmpSalesmanId = "0";

            }
        }

        private void ValidateAgentdata(DataSet CustomerData)
        {
            DataSet EmpData = RM_DAL.ValidateEmpAgentData(oSaveFile.AgentName, oSaveFile.GDS);
            oSaveFile.EmpAgentId = 0;

            oUtilities.GDSSign = oSaveFile.AgentName;

            if (EmpData.Tables[0].Rows.Count > 0)
            {
                oSaveFile.EmpAgentId = Convert.ToInt32(EmpData.Tables[0].Rows[0]["EmpAgentId"]);
                oUtilities.GDSSign = EmpData.Tables[0].Rows[0]["AgentName"].ToString();
            }
            else
                if (oSaveFile.CustomerId != 0)
                oSaveFile.EmpAgentId = int.Parse(CustomerData.Tables[0].Rows[0]["AgentID"].ToString());
        }

        private void ValidateRemaks()
        {
            // if (oSaveFile.DocIssues.Count != 0 || oSaveFile.DocIssuesOptional.Count != 0 || oSaveFile.DocIssuesSpecial.Count != 0)

            oSaveFile.DocIssues = new Dictionary<int, string>();
            oSaveFile.DocIssuesOptional = new Dictionary<int, string>();
            oSaveFile.DocIssuesSpecial = new Dictionary<int, string>();

            if (!Remarks.ContainsKey("NUM"))
                oSaveFile.DocIssues.Add(1, "");
            else
                oSaveFile.RM_DocNum = Remarks["NUM"];

            if (!Remarks.ContainsKey("TIPODOC"))
                oSaveFile.DocIssues.Add(2, "");
            else
            {
                oSaveFile.RM_DocType = Remarks["TIPODOC"];
                ValidateDocType();
            }


            if (Remarks.ContainsKey("DESCUENTO"))
            {
                oSaveFile.RM_DESCUENTO = System.Convert.ToDecimal(Remarks["DESCUENTO"]);
            }

            if (Remarks.ContainsKey("FEE"))
            {
                oSaveFile.RM_Fee = System.Convert.ToDecimal(Remarks["FEE"]);
            }

            if (Remarks.ContainsKey("IVAFEE"))
            {
                oSaveFile.RM_IvaFee = System.Convert.ToDecimal(Remarks["IVAFEE"]);
            }

            if (!Remarks.ContainsKey("TV"))
                oSaveFile.DocIssuesOptional.Add(14, "Falta remark Codigo del Tipo de viaje");
            else
                oSaveFile.SalesTypeId = System.Convert.ToInt32(Remarks["TV"]);

            if (!Remarks.ContainsKey("DT"))
                oSaveFile.DocIssuesOptional.Add(15, "Falta remark Codigo del Destino");
            else
                oSaveFile.DestinationId = System.Convert.ToInt32(Remarks["DT"]);

            if (!Remarks.ContainsKey("VENDEDOR"))
                oSaveFile.DocIssuesOptional.Add(21, "");
            else
                oSaveFile.EmpSalesmanId = Remarks["VENDEDOR"];


            if (Remarks.ContainsKey("TIQUETEADOR"))
                oSaveFile.AgentId = Remarks["TIQUETEADOR"];

            if (!Remarks.ContainsKey("SUCURSAL"))
                oSaveFile.DocIssuesOptional.Add(23, "");
            else
                oSaveFile.RM_Branch = Remarks["SUCURSAL"];

            if (!Remarks.ContainsKey("OB"))
                oSaveFile.DocIssuesOptional.Add(18, "");
            else
                oSaveFile.Observation = Remarks["OB"];

            if (!Remarks.ContainsKey("RV"))
                oSaveFile.DocIssuesSpecial.Add(7, "Falta remark Razón de Viaje");
            else
                oSaveFile.TR = Remarks["RV"];

            if (!Remarks.ContainsKey("ID"))
                oSaveFile.DocIssuesSpecial.Add(5, "Falta remark ID de empleados");
            else
                oSaveFile.IdEmployees = Remarks["ID"];

            if (!Remarks.ContainsKey("CC"))
                oSaveFile.DocIssuesSpecial.Add(4, "Falta remark Centro de Costo");
            else
                oSaveFile.CostCenter = Remarks["CC"];
            if (!Remarks.ContainsKey("OS"))
                oSaveFile.DocIssuesSpecial.Add(6, "Falta remark Orden de Servicio");
            else
                oSaveFile.ServiceOrder = Remarks["OS"];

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

        private void ReadHeader(string Path)
        {
            string OfficeID = string.Empty;
            string PNR = string.Empty;
            string[] Lines = File.ReadAllLines(Path);
            string UsrSine = string.Empty;
            Remarks = new Dictionary<string, string>();


            if (Lines.Length > 0)
            {
                if (Lines[0].StartsWith("AA") && Lines[0].Length > 100 && !string.IsNullOrEmpty(Lines[0]))
                {
                    OfficeID = Lines[0].Substring(43, 10).Trim();
                    PNR = Lines[0].Substring(53, 8).Trim();
                    UsrSine = Lines[0].Substring(88, 10).Trim();
                }
                else if (Lines[1].StartsWith("M0") && Lines[0].Length > 100 && !string.IsNullOrEmpty(Lines[1]))
                {
                    OfficeID = Lines[0].Substring(43, 10).Trim();
                    PNR = Lines[0].Substring(53, 8).Trim();
                    UsrSine = Lines[0].Substring(88, 10).Trim();
                }
            }

            Remarks.Add("OfficeID", OfficeID.Replace(" ", string.Empty));
            Remarks.Add("PNR", PNR.Trim());
            Remarks.Add("UsrSine", UsrSine.Trim());
        }

        private DateTime ValidateTRMDate(string TRMDate)
        {

            return DateTime.Parse(string.Format("{0}{1}", TRMDate, DateTime.Now.Year), new CultureInfo("en-US", false));

        }

    }
}