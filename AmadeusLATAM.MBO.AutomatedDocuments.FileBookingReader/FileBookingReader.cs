using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.IO;
using System.Data;
using AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader;
using AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader.Sources;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using AmadeusLATAM.MBO.AutomatedDocuments.Common;
using System.Linq;
using System.Text.RegularExpressions;
using System.Globalization;


namespace AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader
{
    /// <summary>
    /// Main Class (Facade) 
    /// </summary>
    public class Sabre_Reader
    {
        
        private string _XmlResult;

        public string XmlResult
        {
            get { return _XmlResult; }
            set { _XmlResult = value; }
        }

        enum fopType : int
        {
            CASH = 2,
            CC = 1,
            COMBINADO = 3
        }
        clsRemark[] RemarksXT;
        clsFareCommission[] FareCommXT;
        clsTourCode[] TourCodeXT;
        clsPaymentForm[] PaymentsList;
        bool isVoid = false;

        public Record eRecord = new Record();
        List<Ticket> lstTkt = new List<Ticket>();

        #region Constructor
        // Constructor
        public Sabre_Reader(enuFileBookingType pFileBookingType)
        {
            try
            {
                AbstractFileBookingReaderFactory facFileBookingReader;
                switch (pFileBookingType)
                {
                    case enuFileBookingType.AIRIMR206: facFileBookingReader = new AirImr206FileBookingReaderFactory();
                        break;
                    case enuFileBookingType.AIRIMR207: facFileBookingReader = new AirImr207FileBookingReaderFactory();
                        break;
                    case enuFileBookingType.SABREIUR17: facFileBookingReader = new Sabre17FileBookingReaderFactory();
                        break;
                    case enuFileBookingType.TEXT: facFileBookingReader = new TextFileBookingReaderFactory();
                        break;
                    default: throw new NotImplementedException("UnkownType");
                       
                }

                bookingData = facFileBookingReader.CreateBookingSource();

            }
            catch (Exception Ex)
            {
                GeneralFileBookingReaderException NewEx = new GeneralFileBookingReaderException(ErrorMessage.Err_Instance, Ex);
                     throw NewEx;
            }
        }
        #endregion

        #region FieldsAndProperties
        /// <summary>
        /// Property for Booking info 
        /// </summary>
        private AbstractBooking bookingData;
        public AbstractBooking BookingData
        {
            get
            {
                return bookingData;
            }
            set
            {
                bookingData = value;
            }
        }

        /// <summary>
        /// Property for Generic Tax
        /// </summary>
        public string GenericTax
        {
            get
            {
                return this.bookingData.GenericTax;
            }
            set
            {
                this.bookingData.GenericTax = value;
            }
        }

        /// <summary>
        /// Property for Local Tax List
        /// </summary>
        public string LocalTaxList
        {
            get
            {
                return this.bookingData.LocalTaxList;
            }
            set
            {
                this.bookingData.LocalTaxList = value;
            }
        }

        /// <summary>
        /// Property for FileName
        /// </summary>
        private string fileName;
        public string FileName
        {
            get
            {
                return this.fileName;
            }
            set
            {
                fileName = value;
            }
        }

        /// <summary>
        /// TestingRunCode
        /// </summary>
        private string testingRunCode = string.Empty;
        public string TestingRunCode
        {
            get
            {
                return this.testingRunCode;
            }
            set
            {
                testingRunCode = value;
            }
        }

        /// <summary>
        /// Property Load Original DataSet
        /// </summary>
        private Boolean loadTextReaderDataSet = false;
        public Boolean LoadTextReaderDataSet
        {
            get
            {
                return this.loadTextReaderDataSet;
            }
            set
            {               
                    loadTextReaderDataSet = value;
            }
        }

        /// <summary>
        /// Use test data
        /// </summary>
        private Boolean useTestData = false;
        public Boolean UseTestData
        {
            get
            {
                return this.useTestData;
            }
            set
            {
                useTestData = value;
            }
        }

        #endregion

        #region Enumerations

        /// <summary>
        /// Enumeration for File Type
        /// </summary>
        public enum enuFileBookingType
        {
            AIRIMR206,
            AIRIMR207,
            SABREIUR17,
            TEXT,
        };

        #endregion

        #region Methods
        /// <summary>
        /// Read a File and Load Object/DataSet
        /// </summary>
        public void ReadFile()
        {
            try
            {
                // Validate for instanced object
                if (bookingData == null)
                {
                    throw new GeneralFileBookingReaderException(FileBookingReader.ErrorMessage.Err_NoFile);
                }

                // Assign LoadDataSet
                bookingData.LoadTextReaderDataSet = this.loadTextReaderDataSet;

                // Assign File to Read
                bookingData.FileName = this.fileName; 

                // Assign Use test data
                bookingData.UseTestData = this.useTestData;

                // Execute FileRead
                bookingData.ReadFile();
                _XmlResult = CreateSabreXML();

            }
            catch (GeneralFileBookingReaderException)
            {
                throw;
            }
            catch (BuildSampleDataFileBookingReaderException)
            {
                throw;
            }
            catch (TemplateFileBookingReaderException)
            {
                throw;
            }
            catch (ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                // Wrap exception
                GeneralFileBookingReaderException NewEx = new GeneralFileBookingReaderException(ErrorMessage.Err_Unknown, Ex);
                throw NewEx;
            }
        }

        /// <summary>
        /// Get Only Schema from Template
        /// </summary>
        public DataSet GetTemplateSchema()
        {
            try
            {
                return bookingData.GetTemplateSchema();
            }
            catch (TemplateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new TemplateFileBookingReaderException(FileBookingReader.ErrorMessage.Err_Schema, Ex);
            }
        }

        #region Sabre XML
        /// <summary>
        /// Crea el xml con la estructura de datos requerida
        /// </summary>
        public string CreateSabreXML()
        {
            try
            {
                isVoid = bookingData.Voided;
                PaymentsList = bookingData.PaymentFormList;

                GetFileHeader();
                GetMUC1ALine();
                GetAirline();
                GetDates();

                foreach (clsTicket itemTicket in bookingData.TicketList)
                {
                    RemarksXT = itemTicket.RemarksList;
                    FareCommXT = itemTicket.FareCommissionList;
                    TourCodeXT = itemTicket.TourCodeList;

                    eRecord.Passengers = GetPassagerInfo(itemTicket);
                    eRecord.AirSegments = GetSegments(itemTicket.SegmentList);
                }

                AssignTicketsToPax();

                eRecord.Seats = GetSeats(eRecord.AirSegments);

                string textXML = ObjectDeserialization.SerializeObjectToString(eRecord);

                return textXML;
            }
            catch (Exception ex)
            {
                throw ex;
            }        
        }

        /// <summary>
        /// Metodo para obtener los datos de la linea AIR-BLK
        /// </summary>
        private void GetFileHeader()
        {
            eRecord.AirVersionNumber = bookingData.File.Version.ToString();
            eRecord.TransmissionNumber = "";
            eRecord.TypeAIR = "SA";
            eRecord.AirOptionNumber = "";
            eRecord.BookingTerminal = "";
            eRecord.GDS = "2";

            eRecord.CommandTTP = "VOID";
            eRecord.BookingAgentSine = "";
            eRecord.EmmisionAgentSine = "";
            eRecord.CodeClient = "";
            eRecord.CodeUInit = "";
            eRecord.FileName = fileName;
            eRecord.EmmisionAgentSine = "SabreUser";
        }

        private void GetMUC1ALine()
        {
            eRecord.OfficeIDBooking = bookingData.Officeid;
            eRecord.OfficeIDTicketing = bookingData.Officeid;
            eRecord.RecordLocator = bookingData.PNR;
            eRecord.IataNumberTicketing = bookingData.OfficeIATAI;  
        }

        /// <summary>
        /// Metodo para obtener la aerolinea
        /// </summary>
        private void GetAirline()
        {
            eRecord.CodeCarrier = "";
            eRecord.AirlineID = 0;
        }

        /// <summary>
        /// Metodo para obtener las fechas de creacion y modificacion
        /// </summary>
        private void GetDates()
        {
            eRecord.DateCreation = bookingData.DatePNR.Value;
            eRecord.PNRChangeDate = bookingData.DateChg.Value;
            eRecord.PNRCreationDate = bookingData.DatePNR.Value;
            eRecord.DateProcessFile = DateTime.Now;
            eRecord.TimeCreation = DateTime.Now;
        }

        /// <summary>
        /// Obtiene los segmentos de la reserva
        /// </summary>
        /// <param name="SegmentList">Lista de segmentos</param>
        /// <returns>Retorna lista de segmentos</returns>
        private List<AirSegment> GetSegments(clsSegment[] SegmentList)
        {          
            List<AirSegment> lstAirSegment = new List<AirSegment>();

            foreach (clsSegment itemSegment in SegmentList)
            {
                DateTime dtTempDeparture = itemSegment.DepartureDateTime.Value;
                DateTime dtTempArrival = itemSegment.ArrivalDateTime.Value;

                AirSegment eAirSegment = new AirSegment
                {
                    AirlineCode = !string.IsNullOrEmpty(itemSegment.Airline) ? itemSegment.Airline : "VOID",
                    ArrivalDate = dtTempArrival,
                    ArrivalTime = dtTempArrival,
                    CheckInTerminal = !string.IsNullOrEmpty(itemSegment.CheckinTerminal) ? itemSegment.CheckinTerminal : string.Empty,
                    ClassService = !string.IsNullOrEmpty(itemSegment.ClassService) ? itemSegment.ClassService : string.Empty,
                    DepartureDate = dtTempDeparture,
                    DepartureTime = dtTempDeparture,
                    DepartureYear = dtTempDeparture.Year.ToString(),
                    DestinationAirportCode = itemSegment.Destination,
                    DestinationCityName = itemSegment.DestinationName,
                    Equipment = !string.IsNullOrEmpty(itemSegment.Equiment) ? itemSegment.Equiment : string.Empty,
                    FlightDuration = !string.IsNullOrEmpty(itemSegment.FlightDuration) ? itemSegment.FlightDuration : string.Empty,
                    FlightNumber = !string.IsNullOrEmpty(itemSegment.Flight) ? itemSegment.Flight : "VOID",
                    NumberOfStop = !string.IsNullOrEmpty(itemSegment.Stops.ToString()) ? itemSegment.Stops.ToString() : string.Empty,
                    OriginAirportCode = itemSegment.Origin,
                    OriginCityName = itemSegment.OriginName,
                    SegmentNumber = itemSegment.TattooNumber,
                    StopOver = itemSegment.StepOver.Value.ToString(),
                    StopoverIndicator = string.Empty,
                    TicketedPointMileage = !string.IsNullOrEmpty(itemSegment.Mileage.ToString()) ? Decimal.Parse(itemSegment.Mileage.ToString()) : 0,

                    FareBasis = string.Empty,

                    Status = !string.IsNullOrEmpty(itemSegment.Status) ? itemSegment.Status : string.Empty,
                    RecordAirline =  string.Empty,
                    MealCode = !string.IsNullOrEmpty(itemSegment.MealCode) ? itemSegment.MealCode : string.Empty,
                    TicketDesignator = string.Empty,
                    SortRow = 0
                };
                lstAirSegment.Add(eAirSegment);
            }
            return lstAirSegment;
        }

        /// <summary>
        /// Obtiene pasajeros de la resrva
        /// </summary>
        /// <param name="PaxList">Lista de pasajeros</param>
        /// <returns>Retorna lista de pasajeros</returns>
        private List<Passenger> GetPassagerInfo(clsTicket itemTicket)
        {   
            clsPax[] PaxList = itemTicket.PaxList;
            int id = 0;
            List<Passenger> lstPassanger = new List<Passenger>();

            foreach (clsPax itemPax in PaxList)
            {
                Passenger ePassanger = new Passenger
                {
                    Id = id,
                    PassengerName = string.Format("{0}/{1}", itemPax.LastName ,itemPax.FirstName),
                    PassengerNumber = itemPax.Number,
                    PassengerType = itemPax.Infant ? "INF": itemPax.Type,
                    DocumentNumber = itemPax.GCNumber.ToString(),
                    //Endoso = itemPax.MiscellaneousInfoList,
                    Exchange = GetExchange(itemTicket.OriginalIssueList),
                    FareBasic = "",
                    FareCommision = GetCommision(),
                    FrecuentFlyer = string.Empty,
                    Payments = GetPayments(),
                    Remarks = GetRemarks(itemPax, "M8"),
                    TourCode = GetTourCode(),
                };

                id += 1;
                lstPassanger.Add(ePassanger);
            }           

            return lstPassanger;
        }

        private string GetExchange(clsOriginalIssue[] OIS)
        {
            string exchange = string.Empty;
            Regex reg = new Regex("E-@(?<EXChaTKT>[0-9]*)");

            foreach (clsOriginalIssue itemIOS in OIS)
            {
                MatchCollection matches = reg.Matches(itemIOS.Text);
                if (matches.Count > 0)
                {
                    foreach (Match item in matches)
                    {
                        exchange = item.Groups["EXChaTKT"].Value;
                    }                
                }
                
            }

            return exchange;
        }

        /// <summary>
        /// Obtiene una lista de los pagos
        /// </summary>
        /// <returns>Lista de Pagos</returns>
        private List<Payment> GetPayments()
        {
            List<Payment> lstPayments = new List<Payment>();

            foreach (clsPaymentForm itemPayment in PaymentsList)
            {
                int PayType = 0;

                switch (itemPayment.PaymentForm)
                {
                    case enuPaymentForm.Cash:
                        PayType = 2;
                        break;
                    case enuPaymentForm.CreditCard:
                        PayType = 1;
                        break;
                    case enuPaymentForm.Check:
                        PayType = 3;
                        break;
                    case enuPaymentForm.Other:
                        PayType = 3;
                        break;
                    default:
                        break;
                }


                 string sApprovalNumber= string.Empty;
                 string sCardNumber = string.Empty;
                 string sExpirationDate= string.Empty;
                 string sFranchise= string.Empty;

                 if (itemPayment.CreditCard != null)
                 {
                     sApprovalNumber = itemPayment.CreditCard.Authorization;
                     sCardNumber = itemPayment.CreditCard.Number;
                     sExpirationDate = itemPayment.CreditCard.Expiration.ToShortTimeString();
                     sFranchise = itemPayment.CreditCard.Issuer;
                 }               

                Payment ePayment = new Payment
                {
                    ApprovalNumber = sApprovalNumber,
                    CardNumber = sCardNumber,
                    ExpirationDate = sExpirationDate,
                    Franchise = sFranchise,
                    Payments = itemPayment.Amount.Amount.ToString(),
                    PaymentTypeId = PayType
                };

                lstPayments.Add(ePayment);
            }

            return lstPayments;
        }

        /// <summary>
        /// Obyiene todos los remarks de la reserva
        /// </summary>
        /// <param name="itemPax">Pasajeros</param>
        /// <param name="RMType">Tipo de remark a procesar</param>
        /// <returns>Lista de Remarks</returns>
        private List<Remark> GetRemarks(clsPax itemPax, string RMType)
        {
            clsRemark[] RemarksList = RemarksXT;

            IEnumerable<string> Remarks = Split(itemPax.RelationWithRemarkBilling, 2);
            List<string> RemarsL = new List<string>();

            foreach (var itemRem in Remarks)
            {
                RemarsL.Add(itemRem);
            }

            List<Remark> lstRemarks = new List<Remark>();


            var listRM = from Rem in RemarksList
                         where Rem.Raw.StartsWith(RMType)
                         join re in RemarsL on Rem.Raw.Substring(2, 2) equals re
                         select new
                         {
                             Number = re,
                             Text = Rem.Text
                         };


            foreach (var itemRM in listRM)
            {
                Remark eRemark = new Remark();
                eRemark.RemarkText = itemRM.Text;
                eRemark.Id = int.Parse(itemRM.Number);
                lstRemarks.Add(eRemark);
            }

            //---------------M7-------------//

            RMType = "M7";

            Remarks = Split(itemPax.RelationWithRemarkItinerary, 2);
            RemarsL = new List<string>();

            foreach (var itemRem in Remarks)
            {
                RemarsL.Add(itemRem);
            }

            //lstRemarks = new List<Remark>();


            var listRM7 = from Rem in RemarksList
                          where Rem.Raw.StartsWith(RMType)
                          join re in RemarsL on Rem.Raw.Substring(2, 2) equals re
                          select new
                          {
                              Number = re,
                              Text = Rem.Text
                          };


            foreach (var itemRM in listRM7)
            {
                Remark eRemark = new Remark();
                eRemark.RemarkText = itemRM.Text;
                eRemark.Id = int.Parse( itemRM.Number);
                lstRemarks.Add(eRemark);
            }

            return lstRemarks;
        }

        /// <summary>
        /// Obtiene la comisión
        /// </summary>
        /// <returns>Comision de la reserva</returns>
        private string GetCommision()
        {
            string commisionValue = "0";
            foreach (clsFareCommission itemComm in FareCommXT)
            {
                commisionValue = itemComm.Text;
            }

            return commisionValue;
        }

        /// <summary>
        /// Obtiene el Tourcode relacionado a la reserva [Si existe]
        /// </summary>
        /// <returns>Tourcode</returns>
        private string GetTourCode()
        {
            string tourCode = string.Empty;

            foreach (clsTourCode itemTC in TourCodeXT)
            {
                tourCode = itemTC.Text;
            }
            return tourCode;
        }

        /// <summary>
        /// Asigna los tiquetes a los pasajeros de la reserva
        /// </summary>
        private void AssignTicketsToPax()
        {

            lstTkt = GetTickets();

            foreach (Passenger item in eRecord.Passengers)
            {
                if (lstTkt.Count() > 0)
                {
                    Ticket objTicketTemp = new Ticket
                    {
                        ConjutiveTicketNumber = lstTkt[item.Id].ConjutiveTicketNumber,
                        Emmision = lstTkt[item.Id].Emmision,
                        Fares = lstTkt[item.Id].Fares,
                        Id = lstTkt[item.Id].Id,
                        NumericAirline = lstTkt[item.Id].NumericAirline,
                        TicketNumber = lstTkt[item.Id].TicketNumber,
                        TktType = lstTkt[item.Id].TktType,
                        Itinerarios = lstTkt[item.Id].Itinerarios
                    };

                    item.Tickets = new List<Ticket>();
                    item.Tickets.Add(objTicketTemp);
                }
            }
        }


        /// <summary>
        /// Obtiene los tiquetes de la reserva
        /// </summary>
        /// <returns>Lista de tiquetes</returns>
        private List<Ticket> GetTickets()
        {

            List<Ticket> lstTickets = new List<Ticket>();
            Itinerario eItinerario = new Itinerario();

            if (bookingData.TicketList.Length > 0)
            {
                int i = eRecord.AirSegments.Count;
                string clases = string.Empty;
                string itinerario = string.Empty;

                string ciudadOrigen = string.Empty;
                string ciudadDestino = string.Empty;
                string ciudadTemp = string.Empty;

                if (!isVoid)
                {
                    eRecord.AirSegments.ForEach(c =>
                    {
                        clases += !string.IsNullOrEmpty(c.ClassService.Trim()) ? c.ClassService + "," : "";

                        ciudadOrigen = c.OriginAirportCode;
                        ciudadDestino = c.DestinationAirportCode;

                        if (ciudadTemp != ciudadOrigen)
                        {
                            itinerario += ciudadOrigen + " " + ciudadDestino + " ";
                        }
                        else
                        {
                            itinerario += ciudadDestino + " ";
                        }

                        ciudadTemp = ciudadDestino;
                    });

                    eItinerario.Clases = clases;
                    if (eRecord.AirSegments.Count > 0)
                    {
                        eItinerario.FechaPrimerVuelo = eRecord.AirSegments[0].DepartureDate.ToShortDateString();
                        eItinerario.HoraPrimerVuelo = eRecord.AirSegments[0].DepartureTime.ToShortTimeString();
                        eItinerario.Itinerary = itinerario;

                        eItinerario.FechaUltimoVuelo = eRecord.AirSegments[i - 1].DepartureDate.ToShortDateString();
                        eItinerario.HoraUltimoVuelo = eRecord.AirSegments[i - 1].ArrivalTime.ToShortTimeString();
                    }
                }


                foreach (clsTicket itemTicket in bookingData.TicketList)
                {
                    Ticket eTicket = new Ticket();
                    eTicket.Emmision = !isVoid;
                    eTicket.Fares = GetFaresAndTaxes(itemTicket);//itemTicket.TaxList);
                    eTicket.TicketNumber = string.Concat(itemTicket.Serial, itemTicket.Number);
                    eTicket.ConjutiveTicketNumber = !string.IsNullOrEmpty(itemTicket.Conjuntion.Trim()) ? true : false;

                    if (itemTicket.Raw.Contains("/D/"))
                        eTicket.TktType = "N";
                    else
                        eTicket.TktType = "I";

                    //eTicket.TktType = itemTicket.Raw.Substring(116, 1) == "D" ? "N" : "I";
                    eTicket.NumericAirline = itemTicket.AirlineCode;
                    eTicket.Itinerarios = new List<Itinerario>();
                    eTicket.Itinerarios.Add(eItinerario);
                    lstTickets.Add(eTicket);
                }
            }

            return lstTickets;
        }

        /// <summary>
        /// Obtiene Tasas y Tarifas de la reserva
        /// </summary>
        /// <param name="itemTicket">Tiquete</param>
        /// <returns>Lista de taifas y tasas</returns>
        private List<Fare> GetFaresAndTaxes(clsTicket itemTicket)
        {

            List<Fare> lstFare = new List<Fare>();
            Fare eFare = new Fare();

            eFare.BaseFare = itemTicket.Fare.FareAmount.Amount;
            eFare.BuyingRate1 = !String.IsNullOrEmpty(itemTicket.Fare.Rate1.ToString()) ?itemTicket.Fare.Rate1 : 0;
            eFare.BuyingRate2 = !String.IsNullOrEmpty(itemTicket.Fare.Rate2.ToString()) ? itemTicket.Fare.Rate2 : 0;
            eFare.CurrencyCodeEquiv = itemTicket.Fare.EquFareAmount.Currency;
            eFare.CurrencyCodeTotal = itemTicket.Fare.EquFareAmount.Currency;
            eFare.CurrencyTypeCode = itemTicket.Fare.EquFareAmount.Currency;
            eFare.EquivalenteFare = !string.IsNullOrEmpty(itemTicket.Fare.EquFareAmount.Amount.ToString()) ? itemTicket.Fare.EquFareAmount.Amount : 0;
            eFare.Total = itemTicket.Fare.FareAmount.Amount;
            eFare.FareCalculation = itemTicket.Fare.Raw;

            string pFare = @"((?<taxamount>\d{4,})(?<taxcode>[A-Z]{2}\s+))";
            Regex reg = new Regex(pFare, RegexOptions.Multiline);

            eFare.Tax1 = "YN";
            eFare.Tax3 = "YQ";
            eFare.Tax2 = "XT";
            eFare.Value1 = 0;
            eFare.Value2 = 0;
            eFare.Value3 = 0;

            Match matchKFTF = reg.Match(itemTicket.Fare.Raw);

            MatchCollection taxesMatch = reg.Matches(matchKFTF.Groups["taxamount"].Value);
            List<Tax> lstTax = new List<Tax>();
            foreach (Match item in reg.Matches(itemTicket.Fare.Raw))
            {
               string fsa = item.Groups["taxamount"].Value;
               string dbsaj =  item.Groups["taxcode"].Value;
                
                       decimal taxesSum = 0;
               
                            Tax eTax = new Tax();

                            if (item.Groups["taxcode"].Value.Trim().Contains("YN"))
                            {
                                eFare.Tax1 = item.Groups["taxcode"].Value.Trim();
                                eFare.Value1 = decimal.Parse(item.Groups["taxamount"].Value.Trim(), CultureInfo.InvariantCulture);
                            }
                            else if (item.Groups["taxcode"].Value.Trim().Contains("YQ"))
                            {
                                eFare.Tax3 = item.Groups["taxcode"].Value.Trim();
                                eFare.Value3 = decimal.Parse(item.Groups["taxamount"].Value.Trim(), CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                eFare.Tax1 = "YN";
                                eFare.Tax3 = "YQ";
                                taxesSum = taxesSum + decimal.Parse(item.Groups["taxamount"].Value.Trim(), CultureInfo.InvariantCulture);

                                eFare.Tax2 = "XT";
                                eFare.Value2 = taxesSum;
                            }

                            eTax.CurrencyCode = itemTicket.TotalTax.Currency;
                            eTax.TaxAmount = decimal.Parse(item.Groups["taxamount"].Value, CultureInfo.InvariantCulture);
                            eTax.TaxCode = item.Groups["taxcode"].Value.Trim();

                           lstTax.Add(eTax);
                           eFare.Taxes = lstTax;              
            }

            lstFare.Add(eFare);

            return lstFare;
        }

        /// <summary>
        /// Obtiene la lista de asientos [Si existen]
        /// </summary>       
        /// <param name="lstSegments">Lista de segmentos</param>
        /// <returns>Lista de asientos</returns>
        private List<Seat> GetSeats(List<AirSegment> lstSegments)
        {
            List<Seat> lstSeats = new List<Seat>();

            ////string pSeatAndPax = @"(?<seatline>^S-(?<psgnbr>\d{2})\/(?<seats>.*))";
            //string pSeatAndPax = Regx.PSeatAndPax;

            //Regex regSeatPax = new Regex(pSeatAndPax, RegexOptions.Multiline);

            //MatchCollection matchSeats = regSeatPax.Matches(input);
            //string[] arrSeats;


            //if (matchSeats.Count > 0)
            //{
            //    foreach (Match item in matchSeats)
            //    {
            //        arrSeats = item.Groups["seats"].Value.Split(';').ToArray();
            //        int control = 0;

            //        foreach (string arr in arrSeats)
            //        {
            //            if (lstSegments.Count < control)
            //            {
            //                Seat eSeat = new Seat
            //                {
            //                    PassengerId = int.Parse(item.Groups["psgnbr"].Value),
            //                    AirSegmentId = lstSegments[control].SegmentNumber,
            //                    SeatValue = arr.Replace('/', ' ').Trim()
            //                };

            //                lstSeats.Add(eSeat);
            //                control += 1;
            //                break;
            //            }
            //        }
            //    }
            //}

            return lstSeats;
        }

        /// <summary>
        /// función para dividir las asociaciones de Remarks, pagos e itinerarios
        /// </summary>
        /// <param name="str">cadena a dividir</param>
        /// <param name="chunkSize">caracteres a dividir</param>
        /// <returns>IEnumerable de strings</returns>
        static IEnumerable<string> Split(string str, int chunkSize)
        {
            return Enumerable.Range(0, str.Length / chunkSize)
                .Select(i => str.Substring(i * chunkSize, chunkSize));
        }
        #endregion

        #endregion

        #region FactoryClasses
        /// <summary>
        /// Abstract Factory
        /// </summary>
        public abstract class AbstractFileBookingReaderFactory
        {
            public abstract AbstractBooking CreateBookingSource();
        }

        /// <summary>
        /// Concrete Air/Imr 206 Reader Factory
        /// </summary>
        protected class AirImr206FileBookingReaderFactory : AbstractFileBookingReaderFactory
        {
            public override AbstractBooking CreateBookingSource()
            {
                AbstractBooking lNewBookingFile = new AirReader();
                string lTemplateFile = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + FileBookingReader.Settings.Default.TemplateDir + @"\" +FileBookingReader.Settings.Default.AirTemplate;
                lNewBookingFile.TemplateFile = lTemplateFile;

                return lNewBookingFile;
            }
        }

        /// <summary>
        /// Concrete Air/Imr 207 Reader Factory
        /// </summary>
        protected class AirImr207FileBookingReaderFactory : AbstractFileBookingReaderFactory
        {
            public override AbstractBooking CreateBookingSource()
            {
                AbstractBooking lNewBookingFile = new AirReader();
                string lTemplateFile = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + FileBookingReader.Settings.Default.TemplateDir + @"\" + FileBookingReader.Settings.Default.AirTemplate;
                lNewBookingFile.TemplateFile = lTemplateFile;

                return lNewBookingFile;
            }
        }

        /// <summary>
        /// Concrete Sabre 17 Reader Factory
        /// </summary>
        protected class Sabre17FileBookingReaderFactory : AbstractFileBookingReaderFactory
        {
          public override AbstractBooking CreateBookingSource()
          {
            AbstractBooking lNewBookingFile = new SabreReader();
            string lTemplateFile = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + FileBookingReader.Settings.Default.TemplateDir + @"\" + FileBookingReader.Settings.Default.SabreTemplate;
            lNewBookingFile.TemplateFile = lTemplateFile;

            return lNewBookingFile;
          }
        }

        /// <summary>
        /// Concrete Text Reader Factory
        /// </summary>
        protected class TextFileBookingReaderFactory : AbstractFileBookingReaderFactory
        {
            public override AbstractBooking CreateBookingSource()
            {
                throw new NotImplementedException("Text");
            }
        }
        #endregion
    }

}
