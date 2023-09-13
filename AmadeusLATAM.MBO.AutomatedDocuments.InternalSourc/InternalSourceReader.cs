using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL;
using AmadeusLATAM.MBO.AutomatedDocuments.Common;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using System.Xml.Linq;
using System.Data;
using System.Xml;
using System.Globalization;
using System.Configuration;

using System.Text.RegularExpressions;

namespace AmadeusLATAM.MBO.AutomatedDocuments.InternalSource.InternalSourceReader
{
    public class InternalSourceReader
    {
        public Record eRecord = new Record();
        public int SubproductFee;
        public int SubproductFeeEX;
        public int SubproductMarkup;
        public int SubproductExtras;
        public int SubproductHotelN;
        public int SubproductHotelI;
        public int SubproductDiscount;
        RecordManagement DAL = new RecordManagement();
        RecordManagement rm = new RecordManagement();
        DirectoryInfo pDirectory;
        String pFileName;
        List<Ticket> lstTkt = new List<Ticket>();
        List<Hotel> lstHotel = new List<Hotel>();
        List<Extras> lstExtras = new List<Extras>();

        public string BeginReader(DirectoryInfo pDirectory1, String pFileName1)
        {
            string textXML;
            textXML = "";
            pDirectory = pDirectory1;
            pFileName = pFileName1;
            eRecord.FileName = pFileName;
            eRecord.isOnline = true;
            eRecord.isXmlAir = true;
            eRecord.CreateCustomer = true;
            eRecord.DateCreation = Convert.ToDateTime(DateTime.Now);
            eRecord.DateProcessFile = Convert.ToDateTime(DateTime.Now);
            eRecord.TimeCreation = Convert.ToDateTime(DateTime.Now);
            eRecord.NumFiles = 1;
            eRecord.NumTotalFile = 1;
            GetFileHeader();

            //AEREO
            eRecord.AirSegments = GetSegments();
            eRecord.Passengers = GetPassagerInfo();

            if (eRecord.Passengers.Count > 0)
            {
                AssignTicketsToPax();
            }
            else
            {
                eRecord.Passengers = GetPassagerInfoHotel();
            }

            //HOTEL

            eRecord.PassengersHotel = GetPassagerInfoHotel();

            if (eRecord.PassengersHotel.Count > 0)
            {
                AssignHotelToPax();
            }

            //EXTRAS

            eRecord.PassengersExtras = GetPassagerInfoExtras();


            if (eRecord.Passengers.Count <= 0 && eRecord.PassengersHotel.Count <= 0)
            {
                eRecord.Passengers = GetPassagerInfoExtras();
            }

            if (eRecord.PassengersExtras.Count > 0)
            {
                AssignExtrasToPax();
            }
            ////eRecord.AirSegments = GetSegments();
            ////eRecord.Passengers = GetPassagerInfo();
            ////AssignTicketsToPax();
            //////AssignMiscToPax();
            //eRecord.Seats = GetSeats(airText, eRecord.AirSegments);
            //eRecord.NumberAditionalDetailsIfConjunted = ValidateIsConjunted(airText);
            textXML = ObjectDeserialization.SerializeObjectToString(eRecord);
            return textXML;
        }
        private DataTable isOnlineOI(string OID, string firma)
        {
            return rm.isOnlineOID(OID, firma);
        }
        private List<AirSegment> GetSegments()
        {
            List<AirSegment> lstAirSegment = new List<AirSegment>();
            try
            {
                int controlFareBasis = 0;

                XmlDocument documento = new XmlDocument();
                using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
                XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
                XmlNodeList ReservationItemDefinition = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItemDefinition");
                foreach (XmlElement Data1 in ReservationItemDefinition)
                {
                    XmlNodeList ReservationItemDefinitionn = (Data1.GetElementsByTagName("ReservationItemDefinition"));

                    if (Data1.OuterXml.Contains("AirReservationItemTravelerDefinition"))
                    {
                        XmlNodeList Flights = Data1.GetElementsByTagName("Flights");
                        XmlNodeList ValidatingCarrier = Data1.GetElementsByTagName("ValidatingCarrier");
                        XmlNodeList FlightDefinition = ((XmlElement)Flights[0]).GetElementsByTagName("FlightDefinition");
                        int id = 1;
                        eRecord.CodeCarrier = (ValidatingCarrier[0] == null) ? "" : ValidatingCarrier[0].InnerText;
                        eRecord.AirlineID = DAL.LoadSupplierData(eRecord.CodeCarrier);
                        foreach (XmlElement Data in FlightDefinition)
                        {
                            XmlNodeList DepartureDate = Data.GetElementsByTagName("DepartureDateTime");
                            XmlNodeList FlightNumber = Data.GetElementsByTagName("FlightNumber");
                            XmlNodeList DepartureAirportIATACode = Data.GetElementsByTagName("DepartureAirport");
                            XmlNodeList ArrivalAirportIATACode = Data.GetElementsByTagName("ArrivalAirport");
                            XmlNodeList ArrivalDate = Data.GetElementsByTagName("ArrivalDateTime");
                            XmlNodeList AirClassId = Data.GetElementsByTagName("ClassesOfService");
                            XmlNodeList Code = Data.GetElementsByTagName("Code");

                            AirSegment eAirSegment = new AirSegment
                            {
                                AirlineCode = ArrivalAirportIATACode[0].InnerText,
                                ArrivalDate = Convert.ToDateTime(ArrivalDate[0].InnerText),
                                ArrivalTime = Convert.ToDateTime(ArrivalDate[0].InnerText),
                                ClassService = Code[0].InnerText,
                                DepartureDate = Convert.ToDateTime(ArrivalDate[0].InnerText),
                                DepartureTime = Convert.ToDateTime(ArrivalDate[0].InnerText),
                                DepartureYear = Convert.ToString(Convert.ToDateTime(ArrivalDate[0].InnerText).Year),
                                FlightNumber = FlightNumber[0].InnerText,
                                OriginAirportCode = DepartureAirportIATACode[0].InnerText,
                                OriginCityName = DepartureAirportIATACode[0].InnerText,
                                DestinationAirportCode = ArrivalAirportIATACode[0].InnerText,
                                DestinationCityName = ArrivalAirportIATACode[0].InnerText,
                                SortRow = 0
                            };
                            lstAirSegment.Add(eAirSegment);
                        }
                    }
                }
            }
            catch
            {

            }
            return lstAirSegment;

        }
        private List<Hotel> GetSegmentsHotel()
        {
            int controlFareBasis = 0;
            int Adultos = 0;
            int child = 0;
            List<Hotel> Hotel1 = new List<Hotel>();
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItemDefinition = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItemDefinition");
            int id = 1;
            foreach (XmlElement Data in ReservationItemDefinition)
            {
                Adultos = 0;
                child = 0;


                if (Data.OuterXml.Contains("HotelRoomBookingDefinition"))
                {

                   

                    XmlNodeList Id = Data.GetElementsByTagName("Id");
                    XmlNodeList HotelInformation = Data.GetElementsByTagName("HotelInformation");
                    XmlNodeList Supplier = Data.GetElementsByTagName("Supplier");

                    XmlNodeList DKNumber = ((XmlElement)Supplier[0]).GetElementsByTagName("DKNumber");
                    XmlNodeList Destination = ((XmlElement)HotelInformation[0]).GetElementsByTagName("Destination");
                    XmlNodeList CodeHotel = ((XmlElement)HotelInformation[0]).GetElementsByTagName("Code");
                    XmlNodeList CodeCitie = ((XmlElement)Destination[0]).GetElementsByTagName("Code");
                    XmlNodeList Rooms = Data.GetElementsByTagName("Rooms");
                    XmlNodeList PassengerCountDefinition = ((XmlElement)Rooms[0]).GetElementsByTagName("PassengerCountDefinition");

                    XmlNodeList RoomType = ((XmlElement)Rooms[0]).GetElementsByTagName("RoomType");
                    XmlNodeList Bedding = ((XmlElement)RoomType[0]).GetElementsByTagName("Bedding");

                    XmlNodeList Board = ((XmlElement)Rooms[0]).GetElementsByTagName("Board");
                    XmlNodeList Description = ((XmlElement)Board[0]).GetElementsByTagName("Description");

                    XmlNodeList HotelProvider = Data.GetElementsByTagName("HotelProvider");
                    XmlNodeList FileNumber = Data.GetElementsByTagName("FileNumber");
                    XmlNodeList DateFrom = Data.GetElementsByTagName("DateFrom");
                    XmlNodeList DateTo = Data.GetElementsByTagName("DateTo");

                    DateTime FechaInicial = DateTime.Now.Date;
                    DateTime FechaFinal = DateTime.Now.Date;

                    foreach (XmlElement Data4 in DateFrom)
                    {
                        if ((Convert.ToString(Data4.ParentNode.Name) == "ReservationItemDefinition"))
                        {
                            FechaInicial = Convert.ToDateTime((Data4 == null) ? "" : Data4.InnerText);
                        }

                    }

                    foreach (XmlElement Data4 in DateTo)
                    {
                        if ((Convert.ToString(Data4.ParentNode.Name) == "ReservationItemDefinition"))
                        {
                            FechaFinal = Convert.ToDateTime((Data4 == null) ? "" : Data4.InnerText);
                        }

                    }

                    TimeSpan ts = FechaFinal - FechaInicial;
                    int dias = ts.Days;

                    string Acomodacion = (Bedding[0] == null) ? "" : Bedding[0].InnerText;
                    string Alimentacion = (Description[0] == null) ? "" : Description[0].InnerText;

                    if (FileNumber[0] == null)
                    {
                        throw new ApplicationException("No se encuentra No Voucher");
                    }
                    if (FileNumber[0].InnerText.Length < 1)
                    {
                        throw new ApplicationException("No se encuentra No Voucher");
                    }
                    if (FileNumber[0].InnerText == "")
                    {
                        throw new ApplicationException("No se encuentra No Voucher");
                    }
                    if (FileNumber[0].InnerText == " ")
                    {
                        throw new ApplicationException("No se encuentra No Voucher");
                    }
                    string AmadeusValidationValue;
                    int tam_var = FileNumber[0].InnerText.Length;
                    if (FileNumber[0].InnerText.Length > 5)
                    {
                        AmadeusValidationValue = (FileNumber[0] == null) ? "000000" : FileNumber[0].InnerText.Substring((tam_var - 6), 6);
                    }
                    else
                    {
                        AmadeusValidationValue = (FileNumber[0] == null) ? "000000" : FileNumber[0].InnerText;

                    }

                    AmadeusValidationValue = "0000-" + AmadeusValidationValue;
                    foreach (XmlElement Data1 in PassengerCountDefinition)
                    {
                        XmlNodeList PassengerCount = Data1.GetElementsByTagName("PassengerCount");
                        XmlNodeList PassengerType = Data1.GetElementsByTagName("PassengerType");

                        if (PassengerType[0].InnerText.ToUpper() == "ADULT")
                        {
                            Adultos = Adultos + Convert.ToInt32(PassengerCount[0].InnerText);
                        }
                        else
                        {
                            if (PassengerType[0].InnerText.ToUpper() == "CHILD")
                            {
                                child = child + Convert.ToInt32(PassengerCount[0].InnerText);
                            }
                        }
                    }
                    string IsLocal = HotelProvider[0].InnerText;
                    int SubproductH;
                    if (IsLocal.ToUpper() == "LOCAL")
                    {
                        string HotelCode;
                        HotelCode = "NO APLICA";


                        foreach (XmlElement Data2 in CodeHotel)
                        {

                            if ((Convert.ToString(Data2.ParentNode.Name) == "HotelInformation"))
                            {
                                HotelCode = (Data2 == null) ? "NO APLICA" : Data2.InnerText;

                            }

                        }

                        SubproductH = DAL.LoadSubProduct(HotelCode);
                        if (SubproductH == 0)
                        {
                            throw new ApplicationException("Error: Hotel no existe en la base de datos.");
                        }
                    }
                    else
                    {
                        string Ciudad = CodeCitie[0].InnerText;
                        string Pais = DAL.LoadCountry(Ciudad.ToUpper());

                        if (Pais == "CO")
                        {
                            SubproductH = SubproductHotelN;
                        }
                        else
                        {
                            SubproductH = SubproductHotelI;
                        }
                    }

                    int Supp = 0;
                    Supp = DAL.LoadSupplierData((DKNumber[0] == null) ? "" : DKNumber[0].InnerText);

                    Hotel eHotel = new Hotel
                    {

                        Subproduct = SubproductH,
                        Product = DAL.LoadProduct(SubproductH),
                        AdultsNumber = Adultos,
                        ChildrenNumber = child,
                        Accomodation = Acomodacion,
                        Feeding = Alimentacion,
                        AmadeusValidationValue = AmadeusValidationValue,
                        Days = dias + 1,
                        Nights = dias,
                        InitialDate = Convert.ToString(FechaInicial),
                        FinalDate = Convert.ToString(FechaFinal),
                        Fare = GetFaresAndTaxesHotel(SubproductH, (Id[0] == null) ? 0 : Convert.ToInt32(Id[0].InnerText)),
                        Id = (Id[0] == null) ? 0 : Convert.ToInt32(Id[0].InnerText),
                        Supplier = Supp,
                        PaymentMethodId = 2,
                        SubproductMkp = SubproductMarkup,
                        ProductMkp = DAL.LoadProduct(SubproductMarkup),

                        ///= ArrivalAirportIATACode[0].InnerText,
                        //////ArrivalDate = Convert.ToDateTime(ArrivalDate[0].InnerText),
                        //////ArrivalTime = Convert.ToDateTime(ArrivalDate[0].InnerText),
                        //////ClassService = Code[0].InnerText,
                        //////DepartureDate = Convert.ToDateTime(ArrivalDate[0].InnerText),
                        //////DepartureTime = Convert.ToDateTime(ArrivalDate[0].InnerText),
                        //////DepartureYear = Convert.ToString(Convert.ToDateTime(ArrivalDate[0].InnerText).Year),
                        //////FlightNumber = FlightNumber[0].InnerText,
                        //////OriginAirportCode = DepartureAirportIATACode[0].InnerText,
                        //////OriginCityName = DepartureAirportIATACode[0].InnerText,
                        //////DestinationAirportCode = ArrivalAirportIATACode[0].InnerText,
                        //////DestinationCityName = ArrivalAirportIATACode[0].InnerText,
                        //////SortRow = 0
                    };
                    Hotel1.Add(eHotel);
                }

            }
        
            return Hotel1;
        }
        private List<Extras> GetSegmentsExtras()
        {
            int controlFareBasis = 0;
            int Adultos = 0;
            int child = 0;
            List<Extras> Extras1 = new List<Extras>();
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItemDefinition = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItemDefinition");
            int id = 1;
            foreach (XmlElement Data in ReservationItemDefinition)
            {
                Adultos = 0;
                child = 0;
                if (Data.OuterXml.Contains("TravelExtraReservationDefinition"))
                {
                    XmlNodeList Id = Data.GetElementsByTagName("Id");
                    XmlNodeList Supplier = Data.GetElementsByTagName("Supplier");
                    XmlNodeList DKNumber = ((XmlElement)Supplier[0]).GetElementsByTagName("DKNumber");
                    XmlNodeList FileNumber = Data.GetElementsByTagName("ConfirmationNumber");

                    if (FileNumber[0] == null)
                    {
                        throw new ApplicationException("No se encuentra No Voucher");
                    }
                    if (FileNumber[0].InnerText.Length < 1)
                    {
                        throw new ApplicationException("No se encuentra No Voucher");
                    }
                    if (FileNumber[0].InnerText == "")
                    {
                        throw new ApplicationException("No se encuentra No Voucher");
                    }
                    if (FileNumber[0].InnerText == " ")
                    {
                        throw new ApplicationException("No se encuentra No Voucher");
                    }
                    string AmadeusValidationValue;
                    int tam_var = FileNumber[0].InnerText.Length;
                    if (FileNumber[0].InnerText.Length > 5)
                    {
                        AmadeusValidationValue = (FileNumber[0] == null) ? "000000" : FileNumber[0].InnerText.Substring((tam_var - 6), 6);
                    }
                    else
                    {
                        AmadeusValidationValue = (FileNumber[0] == null) ? "000000" : FileNumber[0].InnerText;

                    }

                    AmadeusValidationValue = "0000-" + AmadeusValidationValue;
                    int SubproductE;
                    SubproductE = SubproductExtras;
                    int Supp = 0;
                    int IdE = (Id[0] == null) ? 0 : Convert.ToInt32(Id[0].InnerText);
                    Supp = DAL.LoadSupplierData((DKNumber[0] == null) ? "" : DKNumber[0].InnerText);

                    Extras eExtras = new Extras
                    {

                        Subproduct = SubproductE,
                        Product = DAL.LoadProduct(SubproductE),
                        AmadeusValidationValue = AmadeusValidationValue,
                        Fare = GetFaresAndTaxesExtras(SubproductE, IdE),
                        Id = (Id[0] == null) ? 0 : Convert.ToInt32(Id[0].InnerText),
                        Supplier = Supp,
                        PaymentMethodId = 2,
                        SubproductMkp = SubproductMarkup,
                        ProductMkp = DAL.LoadProduct(SubproductMarkup),
                    };
                    Extras1.Add(eExtras);
                }
            }
            return Extras1;
        }

        private List<Passenger> GetPassagerInfoHotel()
        {
            int id = 1;
            List<Passenger> lstPassanger = new List<Passenger>();
            int controlFareBasis = 0;
            int Adultos = 0;
            int child = 0;
            List<Hotel> Hotel1 = new List<Hotel>();
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItemDefinition = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItemDefinition");

            foreach (XmlElement Data in ReservationItemDefinition)
            {
                Adultos = 0;
                child = 0;
                if (Data.OuterXml.Contains("HotelRoomBookingDefinition"))
                {
                    XmlNodeList Id = Data.GetElementsByTagName("Id");

                    XmlNodeList Travelers = Data.GetElementsByTagName("Travelers");
                    XmlNodeList ReservationItemTravelerDefinition = ((XmlElement)Travelers[0]).GetElementsByTagName("ReservationItemTravelerDefinition");
                    XmlNodeList Traveler = ((XmlElement)ReservationItemTravelerDefinition[0]).GetElementsByTagName("Traveler");



                    XmlNodeList PaxFirstName = ((XmlElement)Traveler[0]).GetElementsByTagName("FirstName");
                    XmlNodeList PrefixName = ((XmlElement)Traveler[0]).GetElementsByTagName("PrefixName");
                    XmlNodeList PaxLastName = ((XmlElement)Traveler[0]).GetElementsByTagName("LastName");
                    XmlNodeList DocumentList = ((XmlElement)Traveler[0]).GetElementsByTagName("DocumentList");
                    XmlNodeList DocumentNumber = ((XmlElement)DocumentList[0]).GetElementsByTagName("DocumentNumber");

                    List<FSRs> lstFsr = new List<FSRs>();
                    List<Riz> lstRiz = new List<Riz>();
                    Passenger ePassanger = new Passenger
                    {
                        Id = (Id[0] == null) ? 0 : Convert.ToInt32(Id[0].InnerText),
                        PassengerName = PaxFirstName[0].InnerText + "/" + PaxLastName[0].InnerText,
                        PassengerType = (PrefixName[0] == null) ? "" : PrefixName[0].InnerText,
                        DocumentNumber = (DocumentNumber[0] == null) ? "" : DocumentNumber[0].InnerText,
                        //Endoso = GetRefound(input),
                        //Exchange = GetExchange(input),
                        //FareBasic = "",
                        //FareCommision = GetCommision(input),
                        //FrecuentFlyer = GetFrequentFlyer(input),
                        Payments = GetPayments(),
                        Remarks = GetRemarks(),
                        TourCode = ""

                        //Rizes = GetRiz(input, id + 1),
                        //  Fsr = GetFsrs(input, intPaxNumber),
                    };

                    id = id + 1;
                    lstPassanger.Add(ePassanger);

                }
            }

            return lstPassanger;
        }

        private List<Passenger> GetPassagerInfoExtras()
        {
            int id = 1;
            List<Passenger> lstPassanger = new List<Passenger>();
            List<Extras> Extras1 = new List<Extras>();
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItemDefinition = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItemDefinition");
            foreach (XmlElement Data in ReservationItemDefinition)
            {
                if (Data.OuterXml.Contains("TravelExtraReservationDefinition"))
                {

                    XmlNodeList Id = Data.GetElementsByTagName("Id");
                    XmlNodeList Travelers = Data.GetElementsByTagName("Travelers");
                    XmlNodeList ReservationItemTravelerDefinition = ((XmlElement)Travelers[0]).GetElementsByTagName("ReservationItemTravelerDefinition");
                    XmlNodeList Traveler = ((XmlElement)ReservationItemTravelerDefinition[0]).GetElementsByTagName("Traveler");
                    XmlNodeList PaxFirstName = ((XmlElement)Traveler[0]).GetElementsByTagName("FirstName");
                    XmlNodeList PrefixName = ((XmlElement)Traveler[0]).GetElementsByTagName("PrefixName");
                    XmlNodeList PaxLastName = ((XmlElement)Traveler[0]).GetElementsByTagName("LastName");
                    XmlNodeList DocumentList = ((XmlElement)Traveler[0]).GetElementsByTagName("DocumentList");
                    XmlNodeList DocumentNumber = ((XmlElement)DocumentList[0]).GetElementsByTagName("DocumentNumber");

                    List<FSRs> lstFsr = new List<FSRs>();
                    List<Riz> lstRiz = new List<Riz>();
                    Passenger ePassanger = new Passenger
                    {
                        Id = (Id[0] == null) ? 0 : Convert.ToInt32(Id[0].InnerText),
                        PassengerName = PaxFirstName[0].InnerText + "/" + PaxLastName[0].InnerText,
                        PassengerType = (PrefixName[0] == null) ? "" : PrefixName[0].InnerText,
                        DocumentNumber = (DocumentNumber[0] == null) ? "" : DocumentNumber[0].InnerText,
                        Payments = GetPayments(),
                        Remarks = GetRemarks(),
                        TourCode = ""
                    };

                    id = id + 1;
                    lstPassanger.Add(ePassanger);

                }
            }

            return lstPassanger;
        }
        private List<Passenger> GetPassagerInfo()
        {
            int id = 1;
            List<Passenger> lstPassanger = new List<Passenger>();
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItems = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItems");
            XmlNodeList ReservationItemDefinition = ((XmlElement)ReservationItems[0]).GetElementsByTagName("ReservationItemTravelerDefinition");
            foreach (XmlElement Data1 in ReservationItemDefinition)
            {
                XmlNodeList ReservationItemDefinitionn = (Data1.GetElementsByTagName("ReservationItemDefinition"));

                if (Data1.OuterXml.Contains("AirReservationItemTravelerDefinition"))
                {
                    XmlNodeList Traveler = (Data1.GetElementsByTagName("Traveler"));
                    XmlNodeList DocumentList = (Data1.GetElementsByTagName("DocumentList"));
                    XmlNodeList ProfileDocumentDefinition = (Data1.GetElementsByTagName("ProfileDocumentDefinition"));

                    foreach (XmlElement Data in Traveler)
                    {
                        XmlNodeList PaxFirstName = Data.GetElementsByTagName("FirstName");
                        XmlNodeList PaxLastName = Data.GetElementsByTagName("LastName");
                        XmlNodeList DocumentNumber = Data.GetElementsByTagName("DocumentNumber");
                        XmlNodeList PrefixName = Data.GetElementsByTagName("PrefixName");
                        XmlNodeList TourCode = Data.GetElementsByTagName("TourCode");

                        List<FSRs> lstFsr = new List<FSRs>();
                        List<Riz> lstRiz = new List<Riz>();
                        string Name = (PaxFirstName[0] == null) ? "" : PaxFirstName[0].InnerText;
                        string LastName = (PaxLastName[0] == null) ? "" : PaxLastName[0].InnerText;
                        Passenger ePassanger = new Passenger
                        {
                            Id = id,
                            PassengerName = Name + "/" + LastName,
                            PassengerType = (PrefixName[0] == null) ? "" : PrefixName[0].InnerText,
                            DocumentNumber = (DocumentNumber[0] == null) ? "" : DocumentNumber[0].InnerText,
                            //Endoso = GetRefound(input),
                            //Exchange = GetExchange(input),
                            //FareBasic = "",
                            //FareCommision = GetCommision(input),
                            //FrecuentFlyer = GetFrequentFlyer(input),
                            Payments = GetPayments(),
                            Remarks = GetRemarks(),
                            TourCode = (TourCode[0] == null) ? "" : TourCode[0].InnerText

                            //Rizes = GetRiz(input, id + 1),
                            //  Fsr = GetFsrs(input, intPaxNumber),
                        };

                        id = id + 1;
                        lstPassanger.Add(ePassanger);

                    }
                }
            }
            return lstPassanger;
        }

        private void GetFileHeader()
        {

            eRecord.GDS = "1";
            eRecord.TypeAIR = "SA";
            eRecord.AirOptionNumber = "7A";
        }

        private List<Remark> GetRemarks()
        {
            List<Remark> lstRemarks = new List<Remark>();
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList Owner = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("Owner");
            XmlNodeList DocumentList = ((XmlElement)Owner[0]).GetElementsByTagName("DocumentList");
            // XmlNodeList ProfileId = ((XmlElement)DocumentList[0]).GetElementsByTagName("ProfileId");


            XmlNodeList ItineraryPayments = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ItineraryPayments");

            XmlNodeList Branch = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("Branch");
            XmlNodeList Code = ((XmlElement)Branch[0]).GetElementsByTagName("Code");


            XmlNodeList ReservationPaymentDefinition = ((XmlElement)ItineraryPayments[0]).GetElementsByTagName("ReservationPaymentDefinition");
            XmlNodeList Address = ((XmlElement)ReservationPaymentDefinition[0]).GetElementsByTagName("Address");
            foreach (XmlElement Data in ReservationPaymentDefinition)
            {
                XmlNodeList EmailPrev = Data.GetElementsByTagName("EmailAddress");
                XmlNodeList IdentificationTypePrev;
                XmlNodeList IdentificationNumberPrev;
                XmlNodeList FirstNamePrev;
                XmlNodeList LastNamePrev;
                XmlNodeList PhonePrev;
                XmlNodeList PersonTypePrev;
                XmlNodeList Email;
                XmlNodeList IdentificationType;
                XmlNodeList IdentificationNumber;
                XmlNodeList FirstName;
                XmlNodeList _PersonType;
                XmlNodeList LastName;
                XmlNodeList Phone;
                XmlElement Emaill;
                Email = Data.GetElementsByTagName("EmailAddress");
                IdentificationType = Data.GetElementsByTagName("DocumentType");
                IdentificationNumber = Data.GetElementsByTagName("DocumentNumber");
                FirstName = Data.GetElementsByTagName("FirstName");
                LastName = Data.GetElementsByTagName("LastName");
                Phone = Data.GetElementsByTagName("Phone");
                string email;
                string PersonType;
                string identificationtype;
                string identificationnumber;
                string firstname;
                string lastname;
                string phone;
                int descuento;

                email = "";
                identificationtype = "";
                identificationnumber = "";
                Emaill = Data;
                firstname = "";
                lastname = "";
                phone = "";
                PersonType = "";
                descuento = 0;
                foreach (XmlElement Data2 in EmailPrev)
                {

                    if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                    {
                        email = Data2.InnerText.ToString();
                        Emaill = Data2;
                    }
                }
                IdentificationTypePrev = Data.GetElementsByTagName("DocumentType");
                foreach (XmlElement Data2 in IdentificationTypePrev)
                {
                    if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                    {
                        identificationtype = Data2.InnerText.ToString();
                        IdentificationType = IdentificationTypePrev;
                    }
                }

                IdentificationNumberPrev = Data.GetElementsByTagName("DocumentNumber");
                foreach (XmlElement Data2 in IdentificationNumberPrev)
                {
                    if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                    {
                        identificationnumber = Data2.InnerText.ToString();
                        IdentificationNumber = IdentificationNumberPrev;
                    }
                }




                PersonTypePrev = Data.GetElementsByTagName("PersonType");
                foreach (XmlElement Data2 in PersonTypePrev)
                {
                    if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                    {
                        PersonType  = Data2.InnerText.ToString();
                        _PersonType  = PersonTypePrev;
                    }
                }

                if (PersonType == "Person")
                {
                    PersonType = "1";
                    FirstNamePrev = Data.GetElementsByTagName("FirstName");
                    foreach (XmlElement Data2 in FirstNamePrev)
                    {
                        if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                        {
                            firstname = Data2.InnerText.ToString();
                            FirstName = FirstNamePrev;
                        }
                    }

                    LastNamePrev = Data.GetElementsByTagName("LastName");
                    foreach (XmlElement Data2 in LastNamePrev)
                    {
                        if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                        {
                            lastname = Data2.InnerText.ToString();
                            LastName = LastNamePrev;
                        }
                    }

                }
                else {
                    if (PersonType == "Company")
                    {
                        PersonType = "2";
                        FirstNamePrev = Data.GetElementsByTagName("CorporateName");
                        foreach (XmlElement Data2 in FirstNamePrev)
                        {
                            if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                            {
                                firstname = Data2.InnerText.ToString();
                                FirstName = FirstNamePrev;
                            }
                        }

                        LastNamePrev = Data.GetElementsByTagName("LegalName");
                        foreach (XmlElement Data2 in LastNamePrev)
                        {
                            if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                            {
                                lastname = Data2.InnerText.ToString();
                                LastName = LastNamePrev;
                            }
                        }

                    }
                }
               
                PhonePrev = Data.GetElementsByTagName("Phone");
                foreach (XmlElement Data2 in PhonePrev)
                {
                    if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationPaymentDefinition"))
                    {
                        phone = Data2.InnerText.ToString();
                        Phone = PhonePrev;
                    }
                }
                XmlNodeList os = Data.GetElementsByTagName("TravelItineraryId");
                XmlNodeList Observacion = Data.GetElementsByTagName("Observation");


                try
                {
                    if (identificationtype != "")
                    {
                        Remark eRemark = new Remark();
                        eRemark.RemarkText = "RM*TIPODOC/" + TipoDocumento(identificationtype);

                        if (IdentificationType[0].InnerText != "")
                        {
                            lstRemarks.Add(eRemark);
                        }
                    }
                }
                catch
                {
                }


                try
                {
                    if (identificationnumber != "")
                    {
                        Remark eRemark = new Remark();
                        eRemark.RemarkText = "RM*NUM/" + identificationnumber;
                        if (IdentificationNumber[0].InnerText != "")
                        {
                            lstRemarks.Add(eRemark);
                        }
                    }
                }
                catch
                {
                }
                try
                {
                    if (firstname != "")
                    {
                        Remark eRemark = new Remark();
                        eRemark.RemarkText = "RM*NOMBRES/" + firstname;
                        if (FirstName[0].InnerText != "")
                        {
                            lstRemarks.Add(eRemark);
                        }
                    }
                }
                catch
                {
                }
                try
                {
                    if (lastname != "")
                    {
                        Remark eRemark = new Remark();
                        eRemark.RemarkText = "RM*APELLIDOS/" + lastname;
                        if (LastName[0].InnerText != "")
                        {
                            lstRemarks.Add(eRemark);
                        }
                    }

                }
                catch
                {
                }
                try
                {
                    if (phone != "")
                    {
                        Remark eRemark = new Remark();
                        eRemark.RemarkText = "RM*TEL/" + phone;
                        if (Phone[0].InnerText != "")
                        {
                            lstRemarks.Add(eRemark);
                        }
                    }
                }
                catch
                {
                }

                try
                {
                    if (email != "")
                    {
                        Remark eRemark = new Remark();
                        eRemark.RemarkText = "RM*NATURALEZA/" + PersonType;

                        if (Email[0].InnerText != "")
                        {
                            lstRemarks.Add(eRemark);
                        }
                    }
                }
                catch
                {
                }

                try
                {
                    if (email != "")
                    {
                        Remark eRemark = new Remark();
                        eRemark.RemarkText = "RM*MAIL/" + email;

                        if (Email[0].InnerText != "")
                        {
                            lstRemarks.Add(eRemark);
                        }
                    }
                }
                catch
                {
                }


                try
                {
                    Remark eRemark = new Remark();
                    eRemark.RemarkText = "RM*OS/" + os[0].InnerText;
                    if (os[0].InnerText != "")
                    {
                        lstRemarks.Add(eRemark);
                    }
                }
                catch
                {
                }
                try
                {
                    Remark eRemark = new Remark();
                    eRemark.RemarkText = "RM*OB/" + Observacion[0].InnerText;
                    eRemark.RemarkText = "RM*OB/SSS";
                    if (Observacion[0].InnerText != "")
                    {
                        lstRemarks.Add(eRemark);
                    }
                }
                catch
                {
                }
                try
                {
                    Remark eRemark = new Remark();
                    int Branch_;
                    Branch_ = DAL.LoadBranchByCode(Code[0].InnerText);
                    eRemark.RemarkText = "RM*SUCURSAL/" + Branch_;
                    if (Code[0].InnerText != "")
                    {
                        lstRemarks.Add(eRemark);
                    }
                }
                catch
                {
                }
                try
                {
                    
                        Remark eRemark = new Remark();
                        int Branch_;
                        Branch_ = DAL.LoadBranchByCode(Code[0].InnerText);
                        eRemark.RemarkText = "RM*DESCUENTO/" + descuento;
                        if (Code[0].InnerText != "")
                        {
                            lstRemarks.Add(eRemark);
                        }
                    
                    
                }
                catch
                {
                }
                //}

            }

            foreach (XmlElement Data in Address)
            {

                XmlNodeList StreeAddress = Data.GetElementsByTagName("StreeAddress");
                XmlNodeList CityName = Data.GetElementsByTagName("CityCode");
                try
                {
                    Remark eRemark = new Remark();
                    eRemark.RemarkText = "RM*DIR/" + StreeAddress[0].InnerText;
                    if (StreeAddress[0].InnerText != "")
                    {
                        lstRemarks.Add(eRemark);
                    }
                }
                catch
                {
                }

                try
                {
                    Remark eRemark = new Remark();
                    eRemark.RemarkText = "RM*CIUDAD/" + CityName[0].InnerText;
                    if (CityName[0].InnerText != "")
                    {
                        lstRemarks.Add(eRemark);
                    }
                }
                catch
                {
                }

            }


            foreach (XmlElement Data in DocumentList)
            {

                XmlNodeList ProfileId = Data.GetElementsByTagName("DocumentNumber");
                try
                {
                    Remark eRemark = new Remark();
                    eRemark.RemarkText = "RM*VENDEDOR/" + ProfileId[0].InnerText;
                    if (ProfileId[0].InnerText != "")
                    {
                        lstRemarks.Add(eRemark);
                    }
                }
                catch
                {
                }
            }


            //foreach (XmlElement Data in Owner)
            //{

            //    XmlNodeList ProfileId = Data.GetElementsByTagName("UserName");
            //    try
            //    {
            //        Remark eRemark = new Remark();
            //        eRemark.RemarkText = "RM*VENDEDOR/" + ProfileId[0].InnerText;
            //        if (ProfileId[0].InnerText != "")
            //        {
            //            lstRemarks.Add(eRemark);
            //        }
            //    }
            //    catch
            //    {
            //    }
            //}

            try
            {
                rm = new RecordManagement();
                rm.BeginTrans();
                var first = 1;
                if (lstRemarks.Count > 0)
                {
                    foreach (var raw in lstRemarks)
                    {
                        rm.InsertLogRemarksDocumentador(raw.RemarkText, first == 1 ? "" : null);
                        first++;
                    }
                }
                else
                    rm.InsertLogRemarksDocumentador("SIN REMARKS", "");

                rm.CommitTrans();
            }
            catch (Exception)
            {
                throw new Exception("Error al insertar Log de Remarks!");
            }

            return lstRemarks;
        }
        private void AssignTicketsToPax()
        {
            lstTkt = GetTickets();
            foreach (Passenger item in eRecord.Passengers)
            {
                if (lstTkt.Count() > 0)
                {
                    item.Id = item.Id - 1;
                    Ticket objTicketTemp = new Ticket
                    {
                        ConjutiveTicketNumber = lstTkt[item.Id].ConjutiveTicketNumber,
                        Emmision = lstTkt[item.Id].Emmision,
                        Fares = lstTkt[item.Id].Fares,
                        Id = lstTkt[item.Id].Id,
                        NumericAirline = lstTkt[item.Id].NumericAirline,
                        TicketNumber = lstTkt[item.Id].TicketNumber,
                        TktType = lstTkt[item.Id].TktType,
                        Itinerarios = lstTkt[item.Id].Itinerarios,
                        PassengerType = lstTkt[item.Id].PassengerType,

                    };
                    item.Tickets = new List<Ticket>();
                    item.Tickets.Add(objTicketTemp);
                }
            }
        }
        private string TipoDocumento(string TipoDocAlkosto)
        {
            string TipoDocIntegra = "";
            switch (TipoDocAlkosto.ToUpper())
            {
                case "ID":
                    TipoDocIntegra = "CEDULA";
                    break;
                case "DN2":
                    TipoDocIntegra = "REGISTRO DE NACIMIENTO";
                    break;
                case "DN1":
                    TipoDocIntegra = "NIT";
                    break;
                case "PASSPORT":
                    TipoDocIntegra = "PASAPORTE";
                    break;
                case "DN3":
                    TipoDocIntegra = "TARJETA DE IDENTIDAD";
                    break;
                default:
                    TipoDocIntegra = "";
                    break;
            }
            return TipoDocIntegra;
        }
        private List<Ticket> GetTickets()
        {
            List<AmadeusLATAM.MBO.AutomatedDocuments.Entities.Ticket> lstTickets = new List<Ticket>();

            //string pTicket = @"\nT-(?<tkttype>[A|T|E|K|U|P|\s|H|C|V|O])(?<tkt>(?<numair>\d{3})-(?<tktnbr>(\d{10}))(-?(?<digit>\d{2}))?(?<free>\/\w+)?)";
            ///  List<Passenger> lstPassanger = new List<Passenger>();
            List<Itinerario> lstIniterario = new List<Itinerario>();
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItems = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItems");
            XmlNodeList ReservationItemDefinition = ((XmlElement)ReservationItems[0]).GetElementsByTagName("ReservationItemTravelerDefinition");
            int Internacional = 0;
            foreach (XmlElement Data1 in ReservationItems)
            {
                XmlNodeList Tickets = (Data1.GetElementsByTagName("Tickets"));
                XmlNodeList AirTicketDefinition = (Data1.GetElementsByTagName("AirTicketDefinition"));
                XmlNodeList Flights = (Data1.GetElementsByTagName("Flights"));
                XmlNodeList FlightDefinition = ((XmlElement)Flights[0]).GetElementsByTagName("FlightDefinition");

                int id = 1;

                if (ReservationItemDefinition.Count > 0)
                {
                    int i = eRecord.AirSegments.Count;
                    string clases = string.Empty;
                    string itinerario = string.Empty;
                    string ciudadOrigen = string.Empty;
                    string ciudadDestino = string.Empty;
                    string ciudadTemp = string.Empty;
                    string TempItinerario = string.Empty;
                    foreach (XmlElement Data2 in FlightDefinition)
                    {
                        XmlNodeList ArrivalAirport = Data2.GetElementsByTagName("ArrivalAirport");
                        XmlNodeList DepartureAirport = Data2.GetElementsByTagName("DepartureAirport");
                        TempItinerario = TempItinerario + ((ArrivalAirport[0] == null) ? "" : ArrivalAirport[0].InnerText) + " " + ((DepartureAirport[0] == null) ? "" : DepartureAirport[0].InnerText) + " ";
                    }
                    Itinerario eItinerario = new Itinerario();
                    foreach (XmlElement Data in FlightDefinition)
                    {

                        XmlNodeList ArrivalAirport = Data.GetElementsByTagName("ArrivalAirport");
                        XmlNodeList DepartureAirport = Data.GetElementsByTagName("DepartureAirport");
                        XmlNodeList ArrivalDateTime = Data.GetElementsByTagName("ArrivalDateTime");
                        XmlNodeList DepartureDateTime = Data.GetElementsByTagName("DepartureDateTime");
                        XmlNodeList Code = Data.GetElementsByTagName("Code");

                        eItinerario.Clases = (Code[0] == null) ? "" : Code[0].InnerText;
                        eItinerario.FechaPrimerVuelo = (ArrivalDateTime[0] == null) ? "" : Convert.ToString(Convert.ToDateTime(ArrivalDateTime[0].InnerText).Date);
                        eItinerario.HoraPrimerVuelo = (ArrivalDateTime[0] == null) ? "" : Convert.ToString(Convert.ToDateTime(ArrivalDateTime[0].InnerText).Hour);

                        ciudadOrigen = (DepartureAirport[0] == null) ? "" : DepartureAirport[0].InnerText;
                        ciudadDestino = (ArrivalAirport[0] == null) ? "" : ArrivalAirport[0].InnerText;

                        if (ciudadTemp != ciudadOrigen)
                            itinerario += ciudadOrigen + " " + ciudadDestino + " ";
                        else
                            itinerario += ciudadDestino + " ";

                        ciudadTemp = ciudadDestino;
                        string Ciudad = ciudadDestino;
                        string Pais = DAL.LoadCountry(Ciudad.ToUpper());

                        if (Pais != "CO")
                        {
                            Internacional = Internacional + 1;
                        }

                        eItinerario.Itinerary = itinerario;
                        eItinerario.FechaUltimoVuelo = (DepartureDateTime[0] == null) ? "" : Convert.ToString(Convert.ToDateTime(DepartureDateTime[0].InnerText).Date);
                        eItinerario.HoraUltimoVuelo = (DepartureDateTime[0] == null) ? "" : Convert.ToString(Convert.ToDateTime(DepartureDateTime[0].InnerText).Hour);
                    }


                    foreach (XmlElement Data in AirTicketDefinition)
                    {
                        XmlNodeList TicketNumber = Data.GetElementsByTagName("TicketNumber");
                        XmlNodeList ConjuntionTktNumber = Data.GetElementsByTagName("ConjuntionTktNumber");
                        XmlNodeList PaxType = Data.GetElementsByTagName("PaxType");
                        XmlNodeList AmadeusValidationValue = Data.GetElementsByTagName("AmadeusValidationValue");
                        XmlNodeList SubProductType = Data.GetElementsByTagName("SubProductType");
                        XmlNodeList PassengerId = Data.GetElementsByTagName("PassengerId");
                        XmlNodeList PassengerType = Data.GetElementsByTagName("PassengerType");

                        Ticket eTicket = new Ticket();
                        if (Internacional > 0)
                        {
                            eTicket.TktType = "I";
                        }
                        else
                        {
                            eTicket.TktType = "N";
                        }
                        eTicket.Emmision = !false;
                        eTicket.Itinerarios = new List<Itinerario>();
                        eTicket.Itinerarios.Add(eItinerario);
                        eTicket.PassengerType = (PassengerType[0] == null) ? "" : PassengerType[0].InnerText;
                        eTicket.Fares = GetFaresAndTaxes(PassengerId[0].InnerText, eTicket.PassengerType, eTicket.TktType, eTicket.Itinerarios[0].Itinerary.Substring(0, 3), eTicket.Itinerarios[0].Itinerary.Substring(eTicket.Itinerarios[0].Itinerary.Length - 4, 3));
                        eTicket.TicketNumber = (TicketNumber[0] == null) ? "" : TicketNumber[0].InnerText;


                        string[] words = eTicket.TicketNumber.Split('-');

                        if (eTicket.TicketNumber.Contains("-"))
                        {
                            eTicket.TicketNumber = words[1];
                        }
                        else
                        {
                            eTicket.TicketNumber = words[0];

                        }

                        int a = words.Count();
                        if (a > 2)
                        {
                            if (words[2] != null)
                            {
                                // eTicket.ConjutiveTicketNumber = true;
                                eTicket.ConjutiveTicketNumber = false;
                                //   eRecord.NumberAditionalDetailsIfConjunted = Convert.ToInt16(words[2]);
                                int Actual = Convert.ToInt16(eTicket.TicketNumber.Substring(8, 2));
                                int Conju = Convert.ToInt16(words[2]);
                                eRecord.NumberAditionalDetailsIfConjunted = Conju - Actual;
                            }
                            else
                            {
                                eTicket.ConjutiveTicketNumber = false;
                            }
                        }
                       
                        eTicket.NumericAirline = Convert.ToString(eRecord.AirlineID);
               
                        eTicket.Id = id;
                        id = id + 1;
                        lstTickets.Add(eTicket);


                    }

                }
            }
            return lstTickets;

        }
        private List<Fare> GetFaresAndTaxes(string Ticket, string PassengerType,string TicketType, string Departure, string Arrival)
        {
            List<Fare> lstFare = new List<Fare>();
            Fare eFare = new Fare();
            Fare eFareFee = new Fare();
            Fare eFareDiscount = new Fare();
            Fare eFareTA = new Fare();
            Fare eFareMkp = new Fare();

            Decimal Tarifa = 0;
            string Moneda = "";

            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItems = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItems");
            XmlNodeList ReservationItemDefinition = ((XmlElement)ReservationItems[0]).GetElementsByTagName("ReservationItemTravelerDefinition");
            XmlNodeList Pricings = ((XmlElement)ReservationItems[0]).GetElementsByTagName("Pricings");
            XmlNodeList AirPricingDefinition = ((XmlElement)Pricings[0]).GetElementsByTagName("AirPricingDefinition");
            XmlNodeList AirPricingDefinition1 = ((XmlElement)Pricings[0]).GetElementsByTagName("AirPricingDefinition");
            XmlNodeList AirPassengerFares = ((XmlElement)ReservationItems[0]).GetElementsByTagName("AirPassengerFares");
            XmlNodeList AirPassengerFareDefinition = ((XmlElement)AirPassengerFares[0]).GetElementsByTagName("AirPassengerFareDefinition");
            decimal taxSum = 0;
            decimal taxDifference = 0;
            foreach (XmlElement Data1 in AirPassengerFareDefinition)
            {
                XmlNodeList UnitCost = (Data1.GetElementsByTagName("UnitCost"));
                XmlNodeList BaseCost = (Data1.GetElementsByTagName("BaseCost"));

                foreach (XmlElement Data in BaseCost)
                {
                    XmlNodeList PassengerTypeTkt = (Data1.GetElementsByTagName("PassengerType"));
                    string TypeTkt = (PassengerTypeTkt[0] == null) ? "" : PassengerTypeTkt[0].InnerText;
                    if ((TypeTkt == PassengerType) && ((Convert.ToString(Data.ParentNode.Name) == "UnitCost")))
                    {
                        XmlNodeList BaseAmount = Data.GetElementsByTagName("EquivalentAmount");
                        XmlNodeList BaseCurrencyCode = Data.GetElementsByTagName("EquivalentCurrencyCode");
                        XmlNodeList EquivalentAmount = Data.GetElementsByTagName("BaseAmount");
                        XmlNodeList EquivalentCurrencyCode = Data.GetElementsByTagName("BaseCurrencyCode");
                        string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                        if (Currency != "COP")
                        {
                            eFare.BaseFare = decimal.Parse((EquivalentAmount[0] == null) ? "0" : EquivalentAmount[0].InnerText);
                            eFare.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                            eFare.EquivalenteFare = eFare.BaseFare;
                            eFare.CurrencyCodeEquiv = eFare.CurrencyCodeTotal;
                            eFare.FareCalculation = Convert.ToString(eFare.BaseFare);
                        }
                        else
                        {
                            eFare.BaseFare = decimal.Parse((BaseAmount[0] == null) ? "0" : BaseAmount[0].InnerText);
                            eFare.CurrencyCodeTotal = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                            eFare.CurrencyCodeEquiv = eFare.CurrencyCodeTotal;
                            eFare.EquivalenteFare = eFare.BaseFare;
                            eFare.FareCalculation = Convert.ToString(eFare.BaseFare);
                        }
                    }
                    Tarifa = eFare.BaseFare;
                    Moneda= eFare.CurrencyCodeTotal;
                }
            }
            foreach (XmlElement Data1 in AirPricingDefinition)
            {
                XmlNodeList AirReservationItemTravelerId = (Data1.GetElementsByTagName("AirReservationItemTravelerId"));
                if (AirReservationItemTravelerId[0].InnerText == Ticket)
                {
                    XmlNodeList Price = (Data1.GetElementsByTagName("Price"));
                    XmlNodeList Price1 = ((XmlElement)Price[0]).GetElementsByTagName("Price");
                    XmlNodeList Taxes = ((XmlElement)Price[0]).GetElementsByTagName("Taxes");
                    XmlNodeList ProductTaxDefinition = ((XmlElement)Taxes[0]).GetElementsByTagName("ProductTaxDefinition");
                    XmlNodeList ProductFeeDefinition = ((XmlElement)Price[0]).GetElementsByTagName("ProductFeeDefinition");
                    XmlNodeList Discounts = ((XmlElement)Price[0]).GetElementsByTagName("Discounts");
                    XmlNodeList DiscountsDefinition = ((XmlElement)Price[0]).GetElementsByTagName("DiscountDefinition");
                    foreach (XmlElement Data in Price1)
                    {
                        XmlNodeList BaseAmount = Data.GetElementsByTagName("EquivalentAmount");
                        XmlNodeList BaseCurrencyCode = Data.GetElementsByTagName("EquivalentCurrencyCode");
                        XmlNodeList EquivalentAmount = Data.GetElementsByTagName("BaseAmount");
                        XmlNodeList EquivalentCurrencyCode = Data.GetElementsByTagName("BaseCurrencyCode");
                        XmlNodeList SubProductType = Data.GetElementsByTagName("SubProductType");
                        XmlNodeList PassengerId = Data.GetElementsByTagName("PassengerId");

                        string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                        if (Currency != "COP")
                        {
                            eFareMkp.BaseFare = decimal.Parse((EquivalentAmount[0] == null) ? "0" : EquivalentAmount[0].InnerText);
                            eFareMkp.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                            eFareMkp.EquivalenteFare = eFareMkp.BaseFare;
                            eFareMkp.CurrencyCodeEquiv = eFareMkp.CurrencyCodeTotal;
                            eFareMkp.FareCalculation = Convert.ToString(eFareMkp.BaseFare);
                        }
                        else
                        {
                            eFareMkp.BaseFare = decimal.Parse((BaseAmount[0] == null) ? "0" : BaseAmount[0].InnerText);
                            eFareMkp.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;

                            eFareMkp.CurrencyCodeEquiv = eFareMkp.CurrencyCodeTotal;
                            eFareMkp.EquivalenteFare = eFareMkp.BaseFare;
                            eFareMkp.FareCalculation = Convert.ToString(eFareMkp.BaseFare);
                        }
                    }




                    foreach (XmlElement Data in DiscountsDefinition)
                    {

                 
                        XmlNodeList AmountDiscount = Data.GetElementsByTagName("Amount");
                        XmlNodeList ApplicationType = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("ApplicationType");


                        if (ApplicationType[0].InnerText.Equals("Percentage")) {

                            XmlNodeList CommissionOverTotalAmount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("CommissionOverTotalAmount");

                            if (CommissionOverTotalAmount[0].InnerText.Equals("true"))
                            {

                                XmlNodeList Percentage = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("Percentage");

                                eFareDiscount.BaseFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                eFareDiscount.CurrencyCodeTotal = Moneda;
                                eFareDiscount.EquivalenteFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                eFareDiscount.CurrencyCodeEquiv = Moneda;
                                eFareDiscount.FareCalculation = Convert.ToString(eFareDiscount.BaseFare);

                            }
                            else 
                            {

                                XmlNodeList Percentage = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("Percentage");

                                eFareDiscount.BaseFare = eFareDiscount.BaseFare + ((Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText)/100));
                                eFareDiscount.CurrencyCodeTotal = Moneda;
                                eFareDiscount.EquivalenteFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                eFareDiscount.CurrencyCodeEquiv = Moneda;
                                eFareDiscount.FareCalculation = Convert.ToString(eFareDiscount.BaseFare);

                            }
                        }
                        else
                        {

                            XmlNodeList BaseAmountDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("BaseAmount");
                            XmlNodeList BaseCurrencyCodeDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("BaseCurrencyCode");
                            XmlNodeList EquivalentAmountDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("EquivalentAmount");
                            XmlNodeList EquivalentCurrencyCodeDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("EquivalentCurrencyCode");


                            string Currency = (EquivalentCurrencyCodeDiscount[0] == null) ? "" : EquivalentCurrencyCodeDiscount[0].InnerText;
                            if (Currency == "COP")
                            {
                                eFareDiscount.BaseFare = eFareFee.BaseFare + decimal.Parse((EquivalentAmountDiscount[0] == null) ? "0" : EquivalentAmountDiscount[0].InnerText);
                                eFareDiscount.CurrencyCodeTotal = (EquivalentCurrencyCodeDiscount[0] == null) ? "" : EquivalentCurrencyCodeDiscount[0].InnerText;
                                eFareDiscount.EquivalenteFare = eFareFee.BaseFare;
                                eFareDiscount.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                eFareDiscount.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                            }
                            else
                            {
                                eFareDiscount.BaseFare = eFareFee.BaseFare + decimal.Parse((BaseAmountDiscount[0] == null) ? "0" : BaseAmountDiscount[0].InnerText);
                                eFareDiscount.CurrencyCodeTotal = (BaseCurrencyCodeDiscount[0] == null) ? "" : BaseCurrencyCodeDiscount[0].InnerText;
                                eFareDiscount.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                eFareDiscount.EquivalenteFare = eFareFee.BaseFare;
                                eFareDiscount.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                            }
                        }
                        

                        XmlNodeList Amount = Data.GetElementsByTagName("Amount");
                        XmlNodeList Amount1 = ((XmlElement)Amount[0]).GetElementsByTagName("Amount");
                        XmlNodeList BaseAmount = ((XmlElement)Amount[0]).GetElementsByTagName("BaseAmount");
                        XmlNodeList BaseCurrencyCode = ((XmlElement)Amount[0]).GetElementsByTagName("BaseCurrencyCode");
                        XmlNodeList EquivalentAmount = ((XmlElement)Amount[0]).GetElementsByTagName("EquivalentAmount");
                        XmlNodeList EquivalentCurrencyCode = ((XmlElement)Amount[0]).GetElementsByTagName("EquivalentCurrencyCode");
                        XmlNodeList FeeType = Data.GetElementsByTagName("FeeType");
                        string TypeFee;
                        TypeFee = (FeeType[0] == null) ? "" : FeeType[0].InnerText;
                        if (TypeFee.ToUpper() == "AGENCYFEE")
                        {
                            string Currency = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                            if (Currency == "COP")
                            {
                                eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((EquivalentAmount[0] == null) ? "0" : EquivalentAmount[0].InnerText);
                                eFareFee.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                                eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                            }
                            else
                            {
                                eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((BaseAmount[0] == null) ? "0" : BaseAmount[0].InnerText);
                                eFareFee.CurrencyCodeTotal = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                            }
                        }

                    }


                    foreach (XmlElement Data in ProductFeeDefinition)
                    {
                        XmlNodeList Amount = Data.GetElementsByTagName("Amount");
                        XmlNodeList Amount1 = ((XmlElement)Amount[0]).GetElementsByTagName("Amount");
                        XmlNodeList BaseAmount = ((XmlElement)Amount[0]).GetElementsByTagName("BaseAmount");
                        XmlNodeList BaseCurrencyCode = ((XmlElement)Amount[0]).GetElementsByTagName("BaseCurrencyCode");
                        XmlNodeList EquivalentAmount = ((XmlElement)Amount[0]).GetElementsByTagName("EquivalentAmount");
                        XmlNodeList EquivalentCurrencyCode = ((XmlElement)Amount[0]).GetElementsByTagName("EquivalentCurrencyCode");
                        XmlNodeList FeeType = Data.GetElementsByTagName("FeeType");
                        string TypeFee;
                        TypeFee = (FeeType[0] == null) ? "" : FeeType[0].InnerText;
                        if (TypeFee.ToUpper() == "AGENCYFEE")
                        {
                            string Currency = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                            if (Currency == "COP")
                            {
                                eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((EquivalentAmount[0] == null) ? "0" : EquivalentAmount[0].InnerText);
                                eFareFee.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                                eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                            }
                            else
                            {
                                eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((BaseAmount[0] == null) ? "0" : BaseAmount[0].InnerText);
                                eFareFee.CurrencyCodeTotal = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                            }
                        }

                        if (TypeFee.ToUpper() == "SERVICEFEE")
                        {
                            string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                            if (Currency != "COP")
                            {
                                eFareTA.BaseFare = eFareTA.BaseFare + decimal.Parse((EquivalentAmount[0] == null) ? "0" : EquivalentAmount[0].InnerText);
                                eFareTA.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                                eFareTA.EquivalenteFare = eFareTA.BaseFare;
                                eFareTA.CurrencyCodeEquiv = eFareTA.CurrencyCodeTotal;
                                eFareTA.FareCalculation = Convert.ToString(eFareTA.BaseFare);
                            }
                            else
                            {
                                eFareTA.BaseFare = eFareTA.BaseFare + decimal.Parse((BaseAmount[0] == null) ? "0" : BaseAmount[0].InnerText);
                                eFareTA.CurrencyCodeTotal = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                eFareTA.CurrencyCodeEquiv = eFareTA.CurrencyCodeTotal;
                                eFareTA.EquivalenteFare = eFareTA.BaseFare;
                                eFareTA.FareCalculation = Convert.ToString(eFareTA.BaseFare);
                            }
                        }
                    }
                }
            }

            List<Tax> lstTax = new List<Tax>();
            decimal taxesSum = 0;
            taxDifference = 0;
            foreach (XmlElement Data1 in AirPricingDefinition)
            {
                XmlNodeList AirReservationItemTravelerId = (Data1.GetElementsByTagName("AirReservationItemTravelerId"));
                if (AirReservationItemTravelerId[0].InnerText == Ticket)
                {
                    XmlNodeList Price = (Data1.GetElementsByTagName("Price"));
                    XmlNodeList Price1 = ((XmlElement)Price[0]).GetElementsByTagName("Price");
                    XmlNodeList Taxes = ((XmlElement)Price[0]).GetElementsByTagName("Taxes");
                    XmlNodeList ProductTaxDefinition = ((XmlElement)Taxes[0]).GetElementsByTagName("ProductTaxDefinition");

                    foreach (XmlElement Data in ProductTaxDefinition)
                    {
                        if (AirReservationItemTravelerId[0].InnerText == Ticket)
                        {
                            XmlNodeList code = Data.GetElementsByTagName("Code");
                            XmlNodeList BaseAmount = Data.GetElementsByTagName("EquivalentAmount");
                            XmlNodeList BaseCurrencyCode = Data.GetElementsByTagName("EquivalentCurrencyCode");
                            XmlNodeList EquivalentAmount = Data.GetElementsByTagName("BaseAmount");
                            XmlNodeList EquivalentCurrencyCode = Data.GetElementsByTagName("BaseCurrencyCode");


                            Tax eTax = new Tax();
                            decimal TotalTax;
                            TotalTax= decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture); 
                            if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("YN"))
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency == "COP")
                                {
                                    eFare.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                    eFare.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    eFare.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                    eFare.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);

                                }
                            }

                            else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("YQ"))
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency == "COP")
                                {
                                    eFare.Tax3 = (code[0] == null) ? "" : code[0].InnerText;
                                    eFare.Value3 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    eFare.Tax3 = (code[0] == null) ? "" : code[0].InnerText;
                                    eFare.Value3 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);

                                }
                            }
                            else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("FEE"))
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency != "COP")
                                {
                                    eFareFee.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                    eFareFee.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    eFareFee.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                    eFareFee.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);

                                }
                            }
                            else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("MKP"))
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency != "COP")
                                {
                                    eFareMkp.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                    eFareMkp.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    eFareMkp.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                    eFareMkp.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                }
                            }
                            else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("FTA"))
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency != "COP")
                                {
                                    eFareTA.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                    eFareTA.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    eFareTA.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                    eFareTA.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                }
                            }
                            else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("YS"))
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;

                                if (Currency != "COP")
                                {
                                    
                                        if (decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture) != (((eFare.EquivalenteFare / 2) * 19) / 100))
                                        {
                                            TotalTax = (((eFare.EquivalenteFare / 2) * 19) / 100);
                                        //    eFare.Total = eFare.Total - ((decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture)) - (((eFare.EquivalenteFare / 2) * 19) / 100));
                                            eTax.Difference = decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture) - (((eFare.EquivalenteFare / 2) * 19) / 100);

                                        }
                                        else
                                        {
                                            TotalTax = decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                        }
                                    }
                                
                                else
                                {

                                    if (TicketType == "N")
                                    {
                                        if ((decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText)) != ((eFare.BaseFare * 19) / 100)))
                                        {
                                            TotalTax = ((eFare.BaseFare * 19) / 100);
                                         //   eFare.Total = eFare.Total - (decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture) - ((eFare.BaseFare * 19) / 100));
                                            eTax.Difference = decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture) - ((eFare.BaseFare * 19) / 100);

                                        }
                                        else
                                        {
                                            TotalTax = decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                        }
                                    }
                                    else
                                    {
                                        if (decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture) != (((eFare.BaseFare / 2) * 19) / 100))
                                        {
                                            TotalTax = (((eFare.BaseFare / 2) * 19) / 100);
                                          //  eFare.Total = decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture) - ((decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture) - (((eFare.BaseFare / 2) * 19) / 100)));
                                            eTax.Difference = decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture) - (((eFare.BaseFare / 2) * 19) / 100);

                                        }
                                        else
                                        {
                                            TotalTax = decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency == "COP")
                                {
                                    eFare.Tax1 = "YN";
                                    eFare.Tax3 = "YQ";
                                    taxesSum = taxesSum + decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    eFare.Tax2 = "XT";
                                    eFare.Value2 = taxesSum;
                                }
                                else
                                {
                                    eFare.Tax1 = "YN";
                                    eFare.Tax3 = "YQ";
                                    taxesSum = taxesSum + decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    eFare.Tax2 = "XT";
                                    eFare.Value2 = taxesSum;
                                }
                            }

                            if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("FTA") || ((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("MKP") || ((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("FEE"))
                            {
                            }
                            else
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency == "COP")
                                {
                                    eTax.CurrencyCode = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                    eTax.TaxAmount = TotalTax;
                                    eTax.TaxCode = (code[0] == null) ? "" : code[0].InnerText;
                                    taxSum = taxSum + eTax.TaxAmount;
                                    lstTax.Add(eTax);
                                }
                                else
                                {
                                    eTax.CurrencyCode = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                    eTax.TaxAmount = TotalTax;
                                    eTax.TaxCode = (code[0] == null) ? "" : code[0].InnerText;
                                    taxSum = taxSum + eTax.TaxAmount;
                                    taxDifference = taxDifference + eTax.Difference;
                                    lstTax.Add(eTax);
                                }
                            }
                        }

                    }

                    eFare.Taxes = lstTax;
                    eFare.Total = eFare.BaseFare + taxSum - taxDifference;
                    lstFare.Add(eFare);


                    if (lstFare.Count == 0)
                    {
                        eFare.BaseFare = 0;
                        eFare.BaseFare1 = 0;
                        eFare.BuyingRate1 = 0;
                        eFare.BuyingRate2 = 0;
                        eFare.CurrencyCodeEquiv = String.Empty;
                        eFare.CurrencyCodeTotal = String.Empty;
                        eFare.CurrencyTypeCode = String.Empty;
                        eFare.EquivalenteFare = 0;
                        eFare.FareCalculation = String.Empty;
                        eFare.Id = 0;
                        eFare.Tax1 = "YN";
                        eFare.Tax3 = "YQ";
                        eFare.Tax2 = "XT";
                        eFare.Value1 = 0;
                        eFare.Value2 = 0;
                        eFare.Value3 = 0;
                        eFare.Total = 0;
                        lstFare.Add(eFare);
                    }

                }
            }
            if (eFareFee.BaseFare != 0)
            {
                eFare.FEE = eFareFee.BaseFare;
                eFare.IVAFEE = eFareFee.Value1;

            }
            if (eFareTA.BaseFare != 0)
            {
                eFare.TA = eFareTA.BaseFare;
                eFare.IVATA = eFareTA.Value1;
            }

            if (eFareMkp.BaseFare != 0)
            {
                eFare.IVAMKP = eFareMkp.Value1;
                eFare.MKP = eFareMkp.BaseFare;
            }

            if (eFareDiscount.BaseFare != 0)
            {
                   eFare.Discount = eFareDiscount.BaseFare;
            }
            return lstFare;
        }
        private void AssignHotelToPax()
        {
            lstHotel = GetSegmentsHotel();

            foreach (Passenger pax in eRecord.PassengersHotel)
            {
                if (lstHotel.Count() > 0)
                {
                    pax.Hotel = new List<Hotel>();
                    foreach (Hotel Hotel in lstHotel.Where(x => x.Id == pax.Id).ToList())
                    {
                        pax.Hotel.Add(Hotel);
                    }
                }
                var a = pax.Hotel;
            }
        }

        private void AssignExtrasToPax()
        {
            lstExtras = GetSegmentsExtras();

            foreach (Passenger pax in eRecord.PassengersExtras)
            {
                if (lstExtras.Count() > 0)
                {
                    pax.Extras = new List<Extras>();
                    foreach (Extras Extras in lstExtras.Where(x => x.Id == pax.Id).ToList())
                    {
                        pax.Extras.Add(Extras);
                    }
                }
                var a = pax.Extras;
            }
        }
        private List<Fare> GetFaresAndTaxesHotel(int SubProduct, int IdHotel)
        {
            List<Fare> lstFare = new List<Fare>();
            Fare eFareHotel = new Fare();
            Fare eFareFee = new Fare();
            Fare eFareMkp = new Fare();
            Fare eFareDiscount = new Fare();
            List<Tax> lstTax = new List<Tax>();
            decimal Tarifa = 0;
            string Moneda = "";
            decimal taxSumHotel = 0;
            Tax eTaxHotel = new Tax();
            decimal taxesSum = 0;
            int Room;
            Room = 0;
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItemDefinition = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItemDefinition");
            int id = 1;
            foreach (XmlElement Data in ReservationItemDefinition)
            {
                if (Data.OuterXml.Contains("HotelRoomBookingDefinition"))
                {
                    XmlNodeList Id = Data.GetElementsByTagName("Id");
                    int HotelId;
                    HotelId = (Id[0] == null) ? 0 : Convert.ToInt32(Id[0].InnerText);
                    if (HotelId == IdHotel)
                    {

                    
                    XmlNodeList PricingType = Data.GetElementsByTagName("PricingType");
                    string Costo = "";
                    Costo = (PricingType[0] == null) ? "0" : PricingType[0].InnerText;
                    if (Costo.Equals("PerRoom"))
                    {
                        Room = 1;
                        XmlNodeList Rooms = Data.GetElementsByTagName("Rooms");
                        XmlNodeList RoomOptionDefinition = ((XmlElement)Rooms[0]).GetElementsByTagName("RoomOptionDefinition");

                        foreach (XmlElement Data1 in RoomOptionDefinition)
                        {

                            XmlNodeList Cost = Data1.GetElementsByTagName("Cost");

                                foreach (XmlElement Data2 in Cost)
                                {
                                    //XmlNodeList CancellationPolicies= ((XmlElement)Cost[0]).ParentNode("CancellationPolicies"))
                                    if ((Convert.ToString(Data2.ParentNode.Name) == "RoomOptionDefinition"))
                                    {
                                        XmlNodeList BaseCost = Data2.GetElementsByTagName("BaseCost");
                                        XmlNodeList BaseAmount = ((XmlElement)BaseCost[0]).GetElementsByTagName("BaseAmount");
                                        XmlNodeList BaseCurrencyCode = ((XmlElement)BaseCost[0]).GetElementsByTagName("BaseCurrencyCode");
                                        XmlNodeList EquivalentAmount = ((XmlElement)BaseCost[0]).GetElementsByTagName("EquivalentAmount");
                                        XmlNodeList EquivalentCurrencyCode = ((XmlElement)BaseCost[0]).GetElementsByTagName("EquivalentCurrencyCode");



                                        XmlNodeList Taxes = Data2.GetElementsByTagName("Taxes");
                                        XmlNodeList ProductTaxDefinition = ((XmlElement)Taxes[0]).GetElementsByTagName("ProductTaxDefinition");

                                        foreach (XmlElement Data3 in ProductTaxDefinition)
                                        {

                                            XmlNodeList Amount_ = Data2.GetElementsByTagName("Amount");
                                            XmlNodeList Amount1_ = ((XmlElement)Amount_[0]).GetElementsByTagName("Amount");

                                            XmlNodeList BaseAmount_ = ((XmlElement)Amount1_[0]).GetElementsByTagName("BaseAmount");
                                            XmlNodeList BaseCurrencyCode_ = ((XmlElement)Amount1_[0]).GetElementsByTagName("BaseCurrencyCode");
                                            XmlNodeList EquivalentAmount_ = ((XmlElement)Amount1_[0]).GetElementsByTagName("EquivalentAmount");
                                            XmlNodeList EquivalentCurrencyCode_ = ((XmlElement)Amount1_[0]).GetElementsByTagName("EquivalentCurrencyCode");
                                            XmlNodeList code = Data2.GetElementsByTagName("Code");
                                            string codigo = "";
                                            codigo = (code[0] == null) ? "" : code[0].InnerText;
                                            string Currency1;
                                            if ((codigo != "MKP") && (codigo != "FEE"))
                                            {

                                                if (EquivalentCurrencyCode_ == null)
                                                {
                                                    Currency1 = "";

                                                }
                                                else
                                                {
                                                    Currency1 = (EquivalentCurrencyCode_[0] == null) ? "" : EquivalentCurrencyCode_[0].InnerText;

                                                }

                                                if (Currency1 != "COP" && Currency1 != "")
                                                {
                                                    eFareHotel.Tax1 = DAL.LoadTax(SubProduct);
                                                    eFareHotel.Value1 = eFareHotel.Value1 + decimal.Parse(((BaseAmount_[0] == null) ? "" : BaseAmount_[0].InnerText), CultureInfo.InvariantCulture);
                                                    eTaxHotel.CurrencyCode = (BaseAmount_[0] == null) ? "" : BaseAmount_[0].InnerText;
                                                    eTaxHotel.TaxAmount = eTaxHotel.TaxAmount + decimal.Parse(((BaseAmount_[0] == null) ? "" : BaseAmount_[0].InnerText), CultureInfo.InvariantCulture);
                                                    eTaxHotel.TaxCode = (code[0] == null) ? "" : code[0].InnerText;
                                                    taxSumHotel = eTaxHotel.TaxAmount;
                                                    lstTax.Add(eTaxHotel);
                                                    eFareHotel.Taxes = lstTax;
                                                    eFareHotel.Total = eFareHotel.BaseFare + taxSumHotel;
                                                    lstFare.Add(eFareHotel);
                                                }
                                                else
                                                {

                                                    eFareHotel.Tax1 = DAL.LoadTax(SubProduct);
                                                    eFareHotel.Value1 = eFareHotel.Value1 + decimal.Parse(((EquivalentAmount_[0] == null) ? "" : EquivalentAmount_[0].InnerText), CultureInfo.InvariantCulture);
                                                    eTaxHotel.CurrencyCode = (EquivalentAmount_[0] == null) ? "" : EquivalentAmount_[0].InnerText;
                                                    eTaxHotel.TaxAmount = eTaxHotel.TaxAmount + decimal.Parse(((EquivalentAmount_[0] == null) ? "" : EquivalentAmount_[0].InnerText), CultureInfo.InvariantCulture);
                                                    eTaxHotel.TaxCode = (code[0] == null) ? "" : code[0].InnerText;
                                                    taxSumHotel = eTaxHotel.TaxAmount;
                                                    lstTax.Add(eTaxHotel);
                                                    eFareHotel.Taxes = lstTax;
                                                    eFareHotel.Total = eFareHotel.BaseFare + taxSumHotel;
                                                    lstFare.Add(eFareHotel);
                                                }
                                            }

                                        }


                                        XmlNodeList ProductPrice = Data1.GetElementsByTagName("ProductPrice");
                                        XmlNodeList Fees = null;
                                        XmlNodeList ProductFeeDefinition = null;
                                        XmlNodeList Amount = null;
                                        XmlNodeList Amount1 = null;
                                        XmlNodeList BaseAmount1 = null;
                                        XmlNodeList BaseCurrencyCode1 = null;
                                        XmlNodeList EquivalentAmount1 = null;
                                        XmlNodeList EquivalentCurrencyCode1 = null;

                                        string Currency;
                                        if (EquivalentCurrencyCode == null)
                                        {
                                            Currency = "";

                                        }
                                        else
                                        {
                                            Currency = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;

                                        }

                                        if (Currency != "COP" && Currency != "")
                                        {
                                            eFareHotel.BaseFare = eFareHotel.BaseFare + decimal.Parse((BaseAmount[0] == null) ? "0" : BaseAmount[0].InnerText);
                                            eFareHotel.CurrencyCodeTotal = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;

                                            eFareHotel.CurrencyCodeEquiv = eFareHotel.CurrencyCodeTotal;
                                            eFareHotel.EquivalenteFare = eFareHotel.BaseFare;
                                            eFareHotel.FareCalculation = Convert.ToString(eFareHotel.BaseFare);

                                        }
                                        else
                                        {
                                            if (Currency != "")
                                            {
                                                eFareHotel.BaseFare = eFareHotel.BaseFare + decimal.Parse((EquivalentAmount[0] == null) ? "0" : EquivalentAmount[0].InnerText);
                                                eFareHotel.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                                                eFareHotel.CurrencyCodeEquiv = eFareHotel.CurrencyCodeTotal;
                                                eFareHotel.EquivalenteFare = eFareHotel.BaseFare;
                                                eFareHotel.FareCalculation = Convert.ToString(eFareHotel.BaseFare);

                                            }
                                        }

                                        Tarifa = eFareHotel.BaseFare;
                                        Moneda = eFareHotel.CurrencyCodeTotal;
                                        Fees = ((XmlElement)ProductPrice[0]).GetElementsByTagName("Fees");
                                        ProductFeeDefinition = ((XmlElement)Fees[0]).GetElementsByTagName("ProductFeeDefinition");
                                        XmlNodeList Discounts = ((XmlElement)ProductPrice[0]).GetElementsByTagName("Discounts");
                                        XmlNodeList ProductPrice1 = Data1.GetElementsByTagName("ProductPrice");
                                        XmlNodeList Price = ((XmlElement)ProductPrice1[0]).GetElementsByTagName("Price");

                                        XmlNodeList BaseAmount2 = ((XmlElement)Price[0]).GetElementsByTagName("BaseAmount");
                                        XmlNodeList BaseCurrencyCode2 = ((XmlElement)Price[0]).GetElementsByTagName("BaseCurrencyCode");
                                        XmlNodeList EquivalentAmount2 = ((XmlElement)Price[0]).GetElementsByTagName("EquivalentAmount");
                                        XmlNodeList EquivalentCurrencyCode2 = ((XmlElement)Price[0]).GetElementsByTagName("EquivalentCurrencyCode");
                                        XmlNodeList DiscountDefinition = ((XmlElement)Discounts[0]).GetElementsByTagName("DiscountDefinition");

                                        foreach (XmlElement DataPrice in Price)
                                        {
                                            if ((Convert.ToString(Data2.ParentNode.Name) == "RoomOptionDefinition"))
                                            {
                                                //XmlNodeList BaseAmount2 = ((XmlElement)DataPrice).GetElementsByTagName("BaseAmount");
                                                //XmlNodeList BaseCurrencyCode2 = ((XmlElement)DataPrice).GetElementsByTagName("BaseCurrencyCode");
                                                //XmlNodeList EquivalentAmount2 = ((XmlElement)DataPrice).GetElementsByTagName("EquivalentAmount");
                                                //XmlNodeList EquivalentCurrencyCode2 = ((XmlElement)DataPrice).GetElementsByTagName("EquivalentCurrencyCode");
                                                

                                                foreach (XmlElement DataDiscount in DiscountDefinition)
                                                {


                                                    XmlNodeList AmountDiscount = ((XmlElement)DataDiscount).GetElementsByTagName("Amount");
                                                    XmlNodeList ApplicationType = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("ApplicationType");


                                                    if (ApplicationType[0].InnerText.Equals("Percentage"))
                                                    {

                                                        XmlNodeList CommissionOverTotalAmount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("CommissionOverTotalAmount");

                                                        if (CommissionOverTotalAmount[0].InnerText.Equals("true"))
                                                        {

                                                            XmlNodeList Percentage = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("Percentage");

                                                            eFareDiscount.BaseFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                                            eFareDiscount.CurrencyCodeTotal = Moneda;
                                                            eFareDiscount.EquivalenteFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                                            eFareDiscount.CurrencyCodeEquiv = Moneda;
                                                            eFareDiscount.FareCalculation = Convert.ToString(eFareDiscount.BaseFare);

                                                        }
                                                        else
                                                        {

                                                            XmlNodeList Percentage = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("Percentage");

                                                            eFareDiscount.BaseFare = eFareDiscount.BaseFare + ((Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText) / 100));
                                                            eFareDiscount.CurrencyCodeTotal = Moneda;
                                                            eFareDiscount.EquivalenteFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                                            eFareDiscount.CurrencyCodeEquiv = Moneda;
                                                            eFareDiscount.FareCalculation = Convert.ToString(eFareDiscount.BaseFare);

                                                        }
                                                    }
                                                    else
                                                    {

                                                        XmlNodeList BaseAmountDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("BaseAmount");
                                                        XmlNodeList BaseCurrencyCodeDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("BaseCurrencyCode");
                                                        XmlNodeList EquivalentAmountDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("EquivalentAmount");
                                                        XmlNodeList EquivalentCurrencyCodeDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("EquivalentCurrencyCode");


                                                        Currency = (EquivalentCurrencyCodeDiscount[0] == null) ? "" : EquivalentCurrencyCodeDiscount[0].InnerText;
                                                        if (Currency == "COP")
                                                        {
                                                            eFareDiscount.BaseFare = eFareFee.BaseFare + decimal.Parse((EquivalentAmountDiscount[0] == null) ? "0" : EquivalentAmountDiscount[0].InnerText);
                                                            eFareDiscount.CurrencyCodeTotal = (EquivalentCurrencyCodeDiscount[0] == null) ? "" : EquivalentCurrencyCodeDiscount[0].InnerText;
                                                            eFareDiscount.EquivalenteFare = eFareFee.BaseFare;
                                                            eFareDiscount.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                                            eFareDiscount.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                                                        }
                                                        else
                                                        {
                                                            eFareDiscount.BaseFare = eFareFee.BaseFare + decimal.Parse((BaseAmountDiscount[0] == null) ? "0" : BaseAmountDiscount[0].InnerText);
                                                            eFareDiscount.CurrencyCodeTotal = (BaseCurrencyCodeDiscount[0] == null) ? "" : BaseCurrencyCodeDiscount[0].InnerText;
                                                            eFareDiscount.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                                            eFareDiscount.EquivalenteFare = eFareFee.BaseFare;
                                                            eFareDiscount.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                                                        }
                                                    }
                                                }

                                                foreach (XmlElement Data5 in ProductFeeDefinition)
                                                {
                                                    try
                                                    {
                                                        Amount = ((XmlElement)Data5).GetElementsByTagName("Amount");
                                                        Amount1 = ((XmlElement)Amount[0]).GetElementsByTagName("Amount");
                                                        EquivalentAmount1 = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentAmount");
                                                        EquivalentCurrencyCode1 = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentCurrencyCode");
                                                        BaseAmount1 = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseAmount");
                                                        BaseCurrencyCode1 = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseCurrencyCode");
                                                    }
                                                    catch
                                                    {
                                                        Fees = null;
                                                        ProductFeeDefinition = null;
                                                        Amount = null;
                                                        Amount1 = null;
                                                        BaseAmount1 = null;
                                                        BaseCurrencyCode1 = null;
                                                        EquivalentAmount1 = null;
                                                        EquivalentCurrencyCode1 = null;

                                                    }
                                                    if (EquivalentCurrencyCode1 == null)
                                                    {
                                                        Currency = "";

                                                    }
                                                    else
                                                    {
                                                        Currency = (EquivalentCurrencyCode1[0] == null) ? "" : EquivalentCurrencyCode1[0].InnerText;

                                                    }
                                                    if (Currency != "COP" && Currency != "")
                                                    {
                                                        eFareFee.CurrencyCodeTotal = (BaseCurrencyCode1[0] == null) ? "" : BaseCurrencyCode1[0].InnerText;
                                                        eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((BaseAmount1[0] == null) ? "0" : BaseAmount1[0].InnerText);

                                                        eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                                        eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                                        eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                                                    }
                                                    else
                                                    {
                                                        if (Currency != "")
                                                        {
                                                            eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((EquivalentAmount1[0] == null) ? "0" : EquivalentAmount1[0].InnerText);
                                                            eFareFee.CurrencyCodeTotal = (EquivalentCurrencyCode1[0] == null) ? "" : EquivalentCurrencyCode1[0].InnerText;

                                                            eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                                            eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                                            eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                                                        }
                                                    }
                                                }
                                                string Currencymkp;
                                                if (EquivalentCurrencyCode2 == null)
                                                {
                                                    Currencymkp = "";

                                                }
                                                else
                                                {
                                                    Currencymkp = (EquivalentCurrencyCode2[0] == null) ? "" : EquivalentCurrencyCode2[0].InnerText;
                                                }

                                                if (Currency != "COP" && Currency != "")
                                                {
                                                    eFareMkp.BaseFare = eFareMkp.BaseFare + decimal.Parse((BaseAmount2[0] == null) ? "0" : BaseAmount2[0].InnerText);
                                                    eFareMkp.CurrencyCodeTotal = (BaseCurrencyCode2[0] == null) ? "" : BaseCurrencyCode2[0].InnerText;

                                                    eFareMkp.EquivalenteFare = eFareMkp.BaseFare;
                                                    eFareMkp.CurrencyCodeEquiv = eFareMkp.CurrencyCodeTotal;
                                                    eFareMkp.FareCalculation = Convert.ToString(eFareMkp.BaseFare);
                                                }
                                                else
                                                {
                                                    eFareMkp.BaseFare = eFareMkp.BaseFare + decimal.Parse((EquivalentAmount2[0] == null) ? "0" : EquivalentAmount2[0].InnerText);
                                                    eFareMkp.CurrencyCodeTotal = (EquivalentCurrencyCode2[0] == null) ? "" : EquivalentCurrencyCode2[0].InnerText;

                                                    eFareMkp.EquivalenteFare = eFareMkp.BaseFare;
                                                    eFareMkp.CurrencyCodeEquiv = eFareMkp.CurrencyCodeTotal;
                                                    eFareMkp.FareCalculation = Convert.ToString(eFareMkp.BaseFare);
                                                }
                                            }
                                        }
                                    }
                                }
                        }
                    }
                    if (Costo.Equals("Bundled"))
                    {
                        Room = 2;


                        XmlNodeList Cost = Data.GetElementsByTagName("Cost");
                        if ((Convert.ToString(Data.ParentNode.Name) == "ReservationItems"))
                        {
                            foreach (XmlElement Data2 in Cost)
                             {
                                //XmlNodeList CancellationPolicies= ((XmlElement)Cost[0]).ParentNode("CancellationPolicies"))
                                if ((Convert.ToString(Data2.ParentNode.Name) == "ReservationItemDefinition"))
                                {
                                    XmlNodeList BaseCost = Data2.GetElementsByTagName("BaseCost");
                                    XmlNodeList BaseAmount = ((XmlElement)BaseCost[0]).GetElementsByTagName("BaseAmount");
                                    XmlNodeList BaseCurrencyCode = ((XmlElement)BaseCost[0]).GetElementsByTagName("BaseCurrencyCode");
                                    XmlNodeList EquivalentAmount = ((XmlElement)BaseCost[0]).GetElementsByTagName("EquivalentAmount");
                                    XmlNodeList EquivalentCurrencyCode = ((XmlElement)BaseCost[0]).GetElementsByTagName("EquivalentCurrencyCode");

                                    XmlNodeList ProductPrice = Data.GetElementsByTagName("ProductPrice");
                                    XmlNodeList Fees = null;
                                    XmlNodeList ProductFeeDefinition = null;
                                    XmlNodeList Amount = null;
                                    XmlNodeList Amount1 = null;
                                    XmlNodeList BaseAmount1 = null;
                                    XmlNodeList BaseCurrencyCode1 = null;
                                    XmlNodeList EquivalentAmount1 = null;
                                    XmlNodeList EquivalentCurrencyCode1 = null;
                                    XmlNodeList ProductPrice1 = Data.GetElementsByTagName("ProductPrice");

                                        Fees = ((XmlElement)ProductPrice[0]).GetElementsByTagName("Fees");
                                    ProductFeeDefinition = ((XmlElement)Fees[0]).GetElementsByTagName("ProductFeeDefinition");

                                        foreach (XmlElement Data3 in ProductPrice1)
                                        {
                                            if ((Convert.ToString(Data3.ParentNode.Name) == "ReservationItemDefinition"))
                                            {
                                                Fees = Data3.GetElementsByTagName("Fees");
                                                ProductFeeDefinition = ((XmlElement)Fees[0]).GetElementsByTagName("ProductFeeDefinition");
                                            }
                                        }




                                        XmlNodeList BaseAmount2 =null;
                                        XmlNodeList Price2 = null;
                                        XmlNodeList BaseCurrencyCode2 = null;
                                        XmlNodeList EquivalentAmount2 = null;
                                        XmlNodeList EquivalentCurrencyCode2 = null;
                                        foreach (XmlElement Data3 in ProductPrice1)
                                        {
                                            if ((Convert.ToString(Data3.ParentNode.Name) == "ReservationItemDefinition"))
                                            {
                                                
                                                        Price2 = Data3.GetElementsByTagName("Price");
                                                        BaseAmount2 = ((XmlElement)Price2[0]).GetElementsByTagName("BaseAmount");
                                                        BaseCurrencyCode2 = ((XmlElement)Price2[0]).GetElementsByTagName("BaseCurrencyCode");
                                                        EquivalentAmount2 = ((XmlElement)Price2[0]).GetElementsByTagName("EquivalentAmount");
                                                        EquivalentCurrencyCode2 = ((XmlElement)Price2[0]).GetElementsByTagName("EquivalentCurrencyCode");
                                                 
                                            }
                                        }
                                        
                                        string Currency;
                                    if (EquivalentCurrencyCode == null)
                                    {
                                        Currency = "";

                                    }
                                    else
                                    {
                                        Currency = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;

                                    }

                                    if (Currency != "COP" && Currency != "")
                                    {
                                        eFareHotel.BaseFare = decimal.Parse((BaseAmount[0] == null) ? "0" : BaseAmount[0].InnerText);
                                        eFareHotel.CurrencyCodeTotal = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;

                                        eFareHotel.CurrencyCodeEquiv = eFareHotel.CurrencyCodeTotal;
                                        eFareHotel.EquivalenteFare = eFareHotel.BaseFare;
                                        eFareHotel.FareCalculation = Convert.ToString(eFareHotel.BaseFare);

                                    }
                                    else
                                    {
                                        if (Currency != "")
                                        {
                                            eFareHotel.BaseFare = decimal.Parse((EquivalentAmount[0] == null) ? "0" : EquivalentAmount[0].InnerText);
                                            eFareHotel.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;

                                            eFareHotel.CurrencyCodeEquiv = eFareHotel.CurrencyCodeTotal;
                                            eFareHotel.EquivalenteFare = eFareHotel.BaseFare;
                                            eFareHotel.FareCalculation = Convert.ToString(eFareHotel.BaseFare);
                                        }
                                    }


                                    foreach (XmlElement Data5 in ProductFeeDefinition)
                                    {
                                        try
                                        {
                                            Amount = ((XmlElement)Data5).GetElementsByTagName("Amount");
                                            Amount1 = ((XmlElement)Amount[0]).GetElementsByTagName("Amount");
                                            EquivalentAmount1 = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentAmount");
                                            EquivalentCurrencyCode1 = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentCurrencyCode");
                                            BaseAmount1 = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseAmount");
                                            BaseCurrencyCode1 = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseCurrencyCode");
                                        }
                                        catch
                                        {
                                            Fees = null;
                                            ProductFeeDefinition = null;
                                            Amount = null;
                                            Amount1 = null;
                                            BaseAmount1 = null;
                                            BaseCurrencyCode1 = null;
                                            EquivalentAmount1 = null;
                                            EquivalentCurrencyCode1 = null;

                                        }
                                        if (EquivalentCurrencyCode1 == null)
                                        {
                                            Currency = "";

                                        }
                                        else
                                        {
                                            Currency = (EquivalentCurrencyCode1[0] == null) ? "" : EquivalentCurrencyCode1[0].InnerText;

                                        }
                                        if (Currency != "COP" && Currency != "")
                                        {
                                            eFareFee.CurrencyCodeTotal = (BaseCurrencyCode1[0] == null) ? "" : BaseCurrencyCode1[0].InnerText;
                                            eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((BaseAmount1[0] == null) ? "0" : BaseAmount1[0].InnerText);

                                            eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                            eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                            eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                                        }
                                        else
                                        {
                                            if (Currency != "")
                                            {
                                                eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((EquivalentAmount1[0] == null) ? "0" : EquivalentAmount1[0].InnerText);
                                                eFareFee.CurrencyCodeTotal = (EquivalentCurrencyCode1[0] == null) ? "" : EquivalentCurrencyCode1[0].InnerText;

                                                eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                                eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                                eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                                            }
                                        }
                                    }
                                    string Currencymkp;
                                    if (BaseCurrencyCode2 == null)
                                    {
                                        Currencymkp = "";

                                    }
                                    else
                                    {
                                        Currencymkp = (BaseCurrencyCode2[0] == null) ? "" : BaseCurrencyCode2[0].InnerText;

                                    }

                                    if (Currencymkp != "COP" && Currencymkp != "")
                                    {
                                        eFareMkp.BaseFare = decimal.Parse((EquivalentAmount2[0] == null) ? "0" : EquivalentAmount2[0].InnerText);
                                        eFareMkp.CurrencyCodeTotal = (BaseCurrencyCode2[0] == null) ? "" : BaseCurrencyCode2[0].InnerText;

                                        eFareMkp.EquivalenteFare = eFareMkp.BaseFare;
                                        eFareMkp.CurrencyCodeEquiv = eFareMkp.CurrencyCodeTotal;
                                        eFareMkp.FareCalculation = Convert.ToString(eFareMkp.BaseFare);
                                    }
                                    else
                                    {
                                        eFareMkp.BaseFare = decimal.Parse((BaseAmount2[0] == null) ? "0" : BaseAmount2[0].InnerText);
                                        eFareMkp.CurrencyCodeTotal = (EquivalentCurrencyCode2[0] == null) ? "" : EquivalentCurrencyCode2[0].InnerText;
                                        eFareMkp.CurrencyCodeEquiv = (BaseCurrencyCode2[0] == null) ? "" : BaseCurrencyCode2[0].InnerText;
                                        eFareMkp.EquivalenteFare = decimal.Parse((EquivalentAmount2[0] == null) ? "0" : EquivalentAmount2[0].InnerText);

                                        eFareMkp.CurrencyCodeEquiv = (BaseCurrencyCode2[0] == null) ? "" : BaseCurrencyCode2[0].InnerText;
                                        eFareMkp.FareCalculation = (BaseAmount2[0] == null) ? "0" : BaseAmount2[0].InnerText;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            }

            foreach (XmlElement Data in ReservationItemDefinition)
            {
                if (Data.OuterXml.Contains("HotelRoomBookingDefinition"))
                {
                    XmlNodeList Id = Data.GetElementsByTagName("Id");
                    int HotelId;
                    HotelId = (Id[0] == null) ? 0 : Convert.ToInt32(Id[0].InnerText);
                    if (HotelId == IdHotel)
                    {

                        if (Room == 1)
                    {
                        XmlNodeList Rooms = Data.GetElementsByTagName("Rooms");
                        XmlNodeList RoomOptionDefinition = ((XmlElement)Rooms[0]).GetElementsByTagName("RoomOptionDefinition");

                        foreach (XmlElement Data1 in RoomOptionDefinition)
                        {

                            XmlNodeList ProductPrice = Data1.GetElementsByTagName("ProductPrice");
                            XmlNodeList Taxes = ((XmlElement)ProductPrice[0]).GetElementsByTagName("Taxes");
                            XmlNodeList ProductTaxDefinition = ((XmlElement)ProductPrice[0]).GetElementsByTagName("ProductTaxDefinition");

                            foreach (XmlElement Data2 in ProductTaxDefinition)
                            {

                                XmlNodeList Amount = Data2.GetElementsByTagName("Amount");
                                XmlNodeList Amount1 = ((XmlElement)Amount[0]).GetElementsByTagName("Amount");

                                XmlNodeList BaseAmount = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseAmount");
                                XmlNodeList BaseCurrencyCode = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseCurrencyCode");
                                XmlNodeList EquivalentAmount = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentAmount");
                                XmlNodeList EquivalentCurrencyCode = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentCurrencyCode");
                                XmlNodeList code = Data2.GetElementsByTagName("Code");
                                string codigo = "";
                                codigo = (code[0] == null) ? "" : code[0].InnerText;

                                if ((codigo != "MKP") && (codigo != "FEE"))
                                {
                                    ////eFareHotel.Tax1 = DAL.LoadTax(SubProduct);
                                    ////eFareHotel.Value1 = eFareHotel.Value1 + decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    ////eTaxHotel.CurrencyCode = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                    ////eTaxHotel.TaxAmount = eTaxHotel.TaxAmount + decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    ////eTaxHotel.TaxCode = (code[0] == null) ? "" : code[0].InnerText;
                                    ////taxSumHotel = eTaxHotel.TaxAmount;
                                }
                                else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("FEE"))
                                {
                                    string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                    if (Currency != "COP")
                                    {
                                        eFareFee.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                        eFareFee.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    }
                                    else
                                    {
                                        eFareFee.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                        eFareFee.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);

                                    }
                                }
                                else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("MKP"))
                                {
                                    string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                    if (Currency != "COP")
                                    {
                                        eFareMkp.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                        eFareMkp.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    }
                                    else
                                    {
                                        eFareMkp.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                        eFareMkp.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    }
                                }
                            }
                            lstTax.Add(eTaxHotel);
                            eFareHotel.Taxes = lstTax;
                            eFareHotel.Total = eFareHotel.BaseFare + taxSumHotel;
                            lstFare.Add(eFareHotel);
                        }
                        if (lstFare.Count == 0)
                        {
                            eFareHotel.BaseFare = 0;
                            eFareHotel.BaseFare1 = 0;
                            eFareHotel.BuyingRate1 = 0;
                            eFareHotel.BuyingRate2 = 0;
                            eFareHotel.CurrencyCodeEquiv = String.Empty;
                            eFareHotel.CurrencyCodeTotal = String.Empty;
                            eFareHotel.CurrencyTypeCode = String.Empty;
                            eFareHotel.EquivalenteFare = 0;
                            eFareHotel.FareCalculation = String.Empty;
                            eFareHotel.Id = 0;
                            eFareHotel.Tax1 = "YN";
                            eFareHotel.Tax3 = "YQ";
                            eFareHotel.Tax2 = "XT";
                            eFareHotel.Value1 = 0;
                            eFareHotel.Value2 = 0;
                            eFareHotel.Value3 = 0;
                            eFareHotel.Total = 0;
                            lstFare.Add(eFareHotel);
                        }



                        if (eFareFee.BaseFare != 0)
                        {
                            eFareHotel.FEE = eFareHotel.FEE + eFareFee.BaseFare;
                            eFareHotel.IVAFEE = eFareHotel.IVAFEE + eFareFee.Value1;
                        }
                        if (eFareMkp.BaseFare != 0)
                        {
                            eFareHotel.MKP = eFareHotel.MKP + eFareMkp.BaseFare;
                            eFareHotel.IVAMKP = eFareHotel.IVAMKP + eFareMkp.Value1;
                        }

                            if (eFareDiscount.BaseFare != 0)
                            {
                                eFareHotel.Discount = eFareHotel.Discount + eFareDiscount.BaseFare;
                
                            }

                        }

                }

                   
                    if (Room == 2)
                    {
                        
                        if ((Convert.ToString(Data.ParentNode.Name) == "ReservationItems"))
                        {
                            XmlNodeList ProductPrice = Data.GetElementsByTagName("ProductPrice");
                            foreach (XmlElement Data5 in ProductPrice)
                            {
                                //XmlNodeList CancellationPolicies= ((XmlElement)Cost[0]).ParentNode("CancellationPolicies"))
                                if ((Convert.ToString(Data5.ParentNode.Name) == "ReservationItemDefinition"))
                                {
                                    XmlNodeList Taxes = Data5.GetElementsByTagName("Taxes");
                                    XmlNodeList ProductTaxDefinition = ((XmlElement)Taxes[0]).GetElementsByTagName("ProductTaxDefinition");

                                    foreach (XmlElement Data2 in ProductTaxDefinition)
                                    {

                                        XmlNodeList Amount = Data2.GetElementsByTagName("Amount");
                                        XmlNodeList Amount1 = ((XmlElement)Amount[0]).GetElementsByTagName("Amount");

                                        XmlNodeList BaseAmount = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseAmount");
                                        XmlNodeList BaseCurrencyCode = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseCurrencyCode");
                                        XmlNodeList EquivalentAmount = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentAmount");
                                        XmlNodeList EquivalentCurrencyCode = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentCurrencyCode");
                                        XmlNodeList code = Data2.GetElementsByTagName("Code");
                                        string codigo = "";
                                        codigo = (code[0] == null) ? "" : code[0].InnerText;

                                        if ((codigo != "MKP") && (codigo != "FEE"))
                                        {
                                            string Currency = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                                            if (Currency != "COP")
                                            {
                                                eFareHotel.Tax1 = DAL.LoadTax(SubProduct);
                                                eFareHotel.Value1 = eFareHotel.Value1 + decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                                eTaxHotel.CurrencyCode = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                                eTaxHotel.TaxAmount = eTaxHotel.TaxAmount + decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                                eTaxHotel.TaxCode = (code[0] == null) ? "" : code[0].InnerText;
                                                taxSumHotel = eTaxHotel.TaxAmount;
                                            }
                                            else
                                            {
                                                eFareHotel.Tax1 = DAL.LoadTax(SubProduct);
                                                eFareHotel.Value1 = eFareHotel.Value1 + decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                                eTaxHotel.CurrencyCode = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                                eTaxHotel.TaxAmount = eTaxHotel.TaxAmount + decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                                eTaxHotel.TaxCode = (code[0] == null) ? "" : code[0].InnerText;
                                                taxSumHotel = eTaxHotel.TaxAmount;
                                            }
                                        }
                                        else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("FEE"))
                                        {
                                            string Currency = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                                            if (Currency == "COP")
                                            {
                                                eFareFee.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                                eFareFee.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                            }
                                            else
                                            {
                                                eFareFee.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                                eFareFee.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);

                                            }
                                        }
                                        else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("MKP"))
                                        {
                                            string Currency = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                                            if (Currency == "COP")
                                            {
                                                eFareMkp.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                                eFareMkp.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                            }
                                            else
                                            {
                                                eFareMkp.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                                eFareMkp.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                            }
                                        }
                                    }
                                    lstTax.Add(eTaxHotel);
                                    eFareHotel.Taxes = lstTax;
                                    eFareHotel.Total = eFareHotel.BaseFare + taxSumHotel;
                                    lstFare.Add(eFareHotel);

                                    if (lstFare.Count == 0)
                                    {
                                        eFareHotel.BaseFare = 0;
                                        eFareHotel.BaseFare1 = 0;
                                        eFareHotel.BuyingRate1 = 0;
                                        eFareHotel.BuyingRate2 = 0;
                                        eFareHotel.CurrencyCodeEquiv = String.Empty;
                                        eFareHotel.CurrencyCodeTotal = String.Empty;
                                        eFareHotel.CurrencyTypeCode = String.Empty;
                                        eFareHotel.EquivalenteFare = 0;
                                        eFareHotel.FareCalculation = String.Empty;
                                        eFareHotel.Id = 0;
                                        eFareHotel.Tax1 = "YN";
                                        eFareHotel.Tax3 = "YQ";
                                        eFareHotel.Tax2 = "XT";
                                        eFareHotel.Value1 = 0;
                                        eFareHotel.Value2 = 0;
                                        eFareHotel.Value3 = 0;
                                        eFareHotel.Total = 0;
                                        lstFare.Add(eFareHotel);
                                    }


                                    if (eFareFee.BaseFare != 0)
                                    {
                                        eFareHotel.FEE = eFareHotel.FEE + eFareFee.BaseFare;
                                        eFareHotel.IVAFEE = eFareHotel.IVAFEE + eFareFee.Value1;
                                    }
                                    if (eFareMkp.BaseFare != 0)
                                    {
                                        eFareHotel.MKP = eFareHotel.MKP + eFareMkp.BaseFare;
                                        eFareHotel.IVAMKP = eFareHotel.IVAMKP + eFareMkp.Value1;
                                    }
                                    if (eFareDiscount.BaseFare != 0)
                                    {
                                        eFareHotel.Discount = eFareHotel.MKP + eFareDiscount.BaseFare;
                                       
                                    }
                                }
                            }
                        }
                    }
                }

            }
            return lstFare;
        }
        private List<Fare> GetFaresAndTaxesExtras(int SubProduct, int Id)
        {
            int IdActual;
            int QuantityExtra;
            List<Fare> lstFare = new List<Fare>();
            Fare eFareExtra = new Fare();
            Fare eFareFee = new Fare();
            Fare eFareMkp = new Fare();
            Fare eFareDiscount = new Fare();
            decimal Tarifa = 0;
            string Moneda = "";
            XmlDocument documento = new XmlDocument();
            using (StreamReader sr = new StreamReader(pDirectory.ToString() + "\\" + pFileName, true))
                documento.Load(sr);
            XmlNodeList TravelItineraryDefinition = documento.GetElementsByTagName("TravelItineraryDefinition");
            XmlNodeList ReservationItemDefinition = ((XmlElement)TravelItineraryDefinition[0]).GetElementsByTagName("ReservationItemDefinition");
            int id = 1;
            foreach (XmlElement Data in ReservationItemDefinition)
            {
                if (Data.OuterXml.Contains("TravelExtraReservationDefinition"))
                {
                    XmlNodeList Quantity = (Data.GetElementsByTagName("Quantity"));
                    QuantityExtra = (Quantity[0] == null) ? 1 : Convert.ToInt16(Quantity[0].InnerText);

                    XmlNodeList ID = Data.GetElementsByTagName("Id");
                    IdActual = (ID[0] == null) ? 0 : Convert.ToInt32(ID[0].InnerText);

                    if (Id == IdActual)
                    {
                        XmlNodeList Cost = Data.GetElementsByTagName("Cost");
                        XmlNodeList BaseCost = ((XmlElement)Cost[0]).GetElementsByTagName("EquivalentAmount");

                        XmlNodeList BaseAmount = ((XmlElement)Cost[0]).GetElementsByTagName("EquivalentAmount");
                        XmlNodeList BaseCurrencyCode = ((XmlElement)Cost[0]).GetElementsByTagName("EquivalentCurrencyCode");
                        XmlNodeList EquivalentAmount = ((XmlElement)Cost[0]).GetElementsByTagName("BaseAmount");
                        XmlNodeList EquivalentCurrencyCode = ((XmlElement)Cost[0]).GetElementsByTagName("BaseCurrencyCode");


                        XmlNodeList Fees = null;
                        XmlNodeList ProductFeeDefinition = null;
                        XmlNodeList Amount = null;
                        XmlNodeList Amount1 = null;
                        XmlNodeList BaseAmount1 = null;
                        XmlNodeList BaseCurrencyCode1 = null;
                        XmlNodeList EquivalentAmount1 = null;
                        XmlNodeList EquivalentCurrencyCode1 = null;

                        XmlNodeList Price = Data.GetElementsByTagName("Price");
                        XmlNodeList Price1 = ((XmlElement)Price[0]).GetElementsByTagName("Price");

                        XmlNodeList BaseAmountMKP = ((XmlElement)Price1[0]).GetElementsByTagName("EquivalentAmount");
                        XmlNodeList BaseCurrencyCodeMKP = ((XmlElement)Price1[0]).GetElementsByTagName("EquivalentCurrencyCode");
                        XmlNodeList EquivalentAmountMKP = ((XmlElement)Price1[0]).GetElementsByTagName("BaseAmount");
                        XmlNodeList EquivalentCurrencyCodeMKP = ((XmlElement)Price1[0]).GetElementsByTagName("BaseCurrencyCode");
                        Fees = ((XmlElement)Price[0]).GetElementsByTagName("Fees");
                        ProductFeeDefinition = ((XmlElement)Fees[0]).GetElementsByTagName("ProductFeeDefinition");

                        string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                        if (Currency != "COP")
                        {
                            eFareExtra.BaseFare = eFareExtra.BaseFare + decimal.Parse((EquivalentAmount[0] == null) ? "0" : EquivalentAmount[0].InnerText);
                            eFareExtra.CurrencyCodeTotal = (EquivalentCurrencyCode[0] == null) ? "" : EquivalentCurrencyCode[0].InnerText;
                            eFareExtra.CurrencyCodeEquiv = eFareExtra.CurrencyCodeTotal;
                            eFareExtra.EquivalenteFare = eFareExtra.BaseFare;
                            eFareExtra.FareCalculation = Convert.ToString(eFareExtra.BaseFare);
                        }
                        else
                        {
                            eFareExtra.BaseFare = eFareExtra.BaseFare + decimal.Parse((BaseAmount[0] == null) ? "0" : BaseAmount[0].InnerText);
                            eFareExtra.CurrencyCodeTotal = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                            eFareExtra.CurrencyCodeEquiv = eFareExtra.CurrencyCodeTotal;
                            eFareExtra.EquivalenteFare = eFareExtra.BaseFare;
                            eFareExtra.FareCalculation = Convert.ToString(eFareExtra.BaseFare);
                        }

                        Tarifa = eFareExtra.BaseFare;
                        Moneda = eFareExtra.CurrencyCodeTotal;
                        string Currency1 = (BaseCurrencyCodeMKP[0] == null) ? "" : BaseCurrencyCodeMKP[0].InnerText;
                        if (Currency1 != "COP")
                        {
                            eFareMkp.BaseFare = eFareMkp.BaseFare + decimal.Parse((EquivalentAmountMKP[0] == null) ? "0" : EquivalentAmountMKP[0].InnerText);
                            eFareMkp.CurrencyCodeTotal = (EquivalentCurrencyCodeMKP[0] == null) ? "" : EquivalentCurrencyCodeMKP[0].InnerText;
                            eFareMkp.CurrencyCodeEquiv = eFareExtra.CurrencyCodeTotal;
                            eFareMkp.EquivalenteFare = eFareExtra.BaseFare;
                            eFareMkp.FareCalculation = Convert.ToString(eFareExtra.BaseFare);
                        }
                        else
                        {
                            eFareMkp.BaseFare = eFareMkp.BaseFare + decimal.Parse((BaseAmountMKP[0] == null) ? "0" : BaseAmountMKP[0].InnerText);
                            eFareMkp.CurrencyCodeTotal = (BaseCurrencyCodeMKP[0] == null) ? "" : BaseCurrencyCodeMKP[0].InnerText;
                            eFareMkp.CurrencyCodeEquiv = eFareExtra.CurrencyCodeTotal;
                            eFareMkp.EquivalenteFare = eFareExtra.BaseFare;
                            eFareMkp.FareCalculation = Convert.ToString(eFareExtra.BaseFare);
                        }

                        foreach (XmlElement Data5 in ProductFeeDefinition)
                        {
                            try
                            {
                                Amount = ((XmlElement)Data5).GetElementsByTagName("Amount");
                                Amount1 = ((XmlElement)Amount[0]).GetElementsByTagName("Amount");
                                EquivalentAmount1 = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentAmount");
                                EquivalentCurrencyCode1 = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentCurrencyCode");
                                BaseAmount1 = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseAmount");
                                BaseCurrencyCode1 = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseCurrencyCode");
                            }
                            catch
                            {
                                Fees = null;
                                ProductFeeDefinition = null;
                                Amount = null;
                                Amount1 = null;
                                BaseAmount1 = null;
                                BaseCurrencyCode1 = null;
                                EquivalentAmount1 = null;
                                EquivalentCurrencyCode1 = null;

                            }
                            if (EquivalentCurrencyCode1 == null)
                            {
                                Currency = "";

                            }
                            else
                            {
                                Currency = (EquivalentCurrencyCode1[0] == null) ? "" : EquivalentCurrencyCode1[0].InnerText;

                            }
                            if (Currency != "COP" && Currency != "")
                            {
                                eFareFee.CurrencyCodeTotal = (BaseCurrencyCode1[0] == null) ? "" : BaseCurrencyCode1[0].InnerText;
                                eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((BaseAmount1[0] == null) ? "0" : BaseAmount1[0].InnerText);

                                eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                            }
                            else
                            {
                                if (Currency != "")
                                {
                                    eFareFee.BaseFare = eFareFee.BaseFare + decimal.Parse((EquivalentAmount1[0] == null) ? "0" : EquivalentAmount1[0].InnerText);
                                    eFareFee.CurrencyCodeTotal = (EquivalentCurrencyCode1[0] == null) ? "" : EquivalentCurrencyCode1[0].InnerText;

                                    eFareFee.EquivalenteFare = eFareFee.BaseFare;
                                    eFareFee.CurrencyCodeEquiv = eFareFee.CurrencyCodeTotal;
                                    eFareFee.FareCalculation = Convert.ToString(eFareFee.BaseFare);
                                }
                            }
                        }
                        eFareExtra.BaseFare = eFareExtra.BaseFare * QuantityExtra;
                        eFareExtra.EquivalenteFare = eFareExtra.EquivalenteFare * QuantityExtra;
                        eFareExtra.FareCalculation = Convert.ToString(Convert.ToDecimal(eFareExtra.FareCalculation) * QuantityExtra);



                        eFareMkp.BaseFare = eFareMkp.BaseFare * QuantityExtra;
                        eFareMkp.EquivalenteFare = eFareMkp.EquivalenteFare * QuantityExtra;
                        eFareMkp.FareCalculation = Convert.ToString(Convert.ToDecimal(eFareMkp.FareCalculation) * QuantityExtra);

                        eFareFee.BaseFare = eFareFee.BaseFare * QuantityExtra;
                        eFareFee.EquivalenteFare = eFareFee.EquivalenteFare * QuantityExtra;
                        eFareFee.FareCalculation = Convert.ToString(Convert.ToDecimal(eFareFee.FareCalculation) * QuantityExtra);

                    }
                }
            }
            List<Tax> lstTax = new List<Tax>();
            decimal taxesSum = 0;
            foreach (XmlElement Data in ReservationItemDefinition)
            {
                if (Data.OuterXml.Contains("TravelExtraReservationDefinition"))
                {
                    XmlNodeList Quantity = Data.GetElementsByTagName("Quantity");
                    QuantityExtra = (Quantity[0] == null) ? 1 : Convert.ToInt16(Quantity[0].InnerText);

                    XmlNodeList ID = Data.GetElementsByTagName("Id");
                    IdActual = (ID[0] == null) ? 0 : Convert.ToInt32(ID[0].InnerText);

                    if (Id == IdActual)
                    {

                        decimal taxSumExtra = 0;
                        Tax eTaxExtra = new Tax();
                        XmlNodeList ProductPrice = Data.GetElementsByTagName("Price");
                        XmlNodeList DiscountsDefinition = Data.GetElementsByTagName("DiscountDefinition");
                        XmlNodeList Taxes = ((XmlElement)ProductPrice[0]).GetElementsByTagName("Taxes");
                        XmlNodeList ProductTaxDefinition = ((XmlElement)ProductPrice[0]).GetElementsByTagName("ProductTaxDefinition");


                        foreach (XmlElement Data_ in DiscountsDefinition)
                        {

                            XmlNodeList DiscountDefinition = Data_.GetElementsByTagName("DiscountDefinition");
                            XmlNodeList AmountDiscount = ((XmlElement)DiscountDefinition[0]).GetElementsByTagName("Amount");
                            XmlNodeList ApplicationType = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("ApplicationType");


                            if (ApplicationType[0].InnerText.Equals("Percentage"))
                            {

                                XmlNodeList CommissionOverTotalAmount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("CommissionOverTotalAmount");

                                if (CommissionOverTotalAmount[0].InnerText.Equals("true"))
                                {

                                    XmlNodeList Percentage = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("Percentage");

                                    eFareDiscount.BaseFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                    eFareDiscount.CurrencyCodeTotal = Moneda;
                                    eFareDiscount.EquivalenteFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                    eFareDiscount.CurrencyCodeEquiv = Moneda;
                                    eFareDiscount.FareCalculation = Convert.ToString(eFareDiscount.BaseFare);

                                }
                                else
                                {

                                    XmlNodeList Percentage = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("Percentage");

                                    eFareDiscount.BaseFare = eFareDiscount.BaseFare + ((Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText) / 100));
                                    eFareDiscount.CurrencyCodeTotal = Moneda;
                                    eFareDiscount.EquivalenteFare = eFareDiscount.BaseFare + (Tarifa * decimal.Parse((Percentage[0] == null) ? "0" : Percentage[0].InnerText));
                                    eFareDiscount.CurrencyCodeEquiv = Moneda;
                                    eFareDiscount.FareCalculation = Convert.ToString(eFareDiscount.BaseFare);

                                }
                            }
                            else
                            {

                                XmlNodeList BaseAmountDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("BaseAmount");
                                XmlNodeList BaseCurrencyCodeDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("BaseCurrencyCode");
                                XmlNodeList EquivalentAmountDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("EquivalentAmount");
                                XmlNodeList EquivalentCurrencyCodeDiscount = ((XmlElement)AmountDiscount[0]).GetElementsByTagName("EquivalentCurrencyCode");


                                string Currency = (EquivalentCurrencyCodeDiscount[0] == null) ? "" : EquivalentCurrencyCodeDiscount[0].InnerText;
                                if (Currency == "COP")
                                {
                                    eFareDiscount.BaseFare = eFareDiscount.BaseFare + decimal.Parse((EquivalentAmountDiscount[0] == null) ? "0" : EquivalentAmountDiscount[0].InnerText);
                                    eFareDiscount.CurrencyCodeTotal = (EquivalentCurrencyCodeDiscount[0] == null) ? "" : EquivalentCurrencyCodeDiscount[0].InnerText;
                                    eFareDiscount.EquivalenteFare = eFareDiscount.BaseFare;
                                    eFareDiscount.CurrencyCodeEquiv = eFareDiscount.CurrencyCodeTotal;
                                    eFareDiscount.FareCalculation = Convert.ToString(eFareDiscount.BaseFare);
                                }
                                else
                                {
                                    eFareDiscount.BaseFare = eFareDiscount.BaseFare + decimal.Parse((BaseAmountDiscount[0] == null) ? "0" : BaseAmountDiscount[0].InnerText);
                                    eFareDiscount.CurrencyCodeTotal = (BaseCurrencyCodeDiscount[0] == null) ? "" : BaseCurrencyCodeDiscount[0].InnerText;
                                    eFareDiscount.CurrencyCodeEquiv = eFareDiscount.CurrencyCodeTotal;
                                    eFareDiscount.EquivalenteFare = eFareDiscount.BaseFare;
                                    eFareDiscount.FareCalculation = Convert.ToString(eFareDiscount.BaseFare);
                                }
                            }
                        }
                            foreach (XmlElement Data2 in ProductTaxDefinition)
                        {

                            XmlNodeList Amount = Data2.GetElementsByTagName("Amount");
                            XmlNodeList Amount1 = ((XmlElement)Amount[0]).GetElementsByTagName("Amount");

                            XmlNodeList BaseAmount = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseAmount");
                            XmlNodeList BaseCurrencyCode = ((XmlElement)Amount1[0]).GetElementsByTagName("BaseCurrencyCode");
                            XmlNodeList EquivalentAmount = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentAmount");
                            XmlNodeList EquivalentCurrencyCode = ((XmlElement)Amount1[0]).GetElementsByTagName("EquivalentCurrencyCode");
                            XmlNodeList code = Data2.GetElementsByTagName("Code");
                            string codigo = "";
                            codigo = (code[0] == null) ? "" : code[0].InnerText;

                            if ((codigo != "MKP") && (codigo != "FEE"))
                            {
                                eFareExtra.Tax1 = DAL.LoadTax(SubProduct);
                                eFareExtra.Value1 = eFareExtra.Value1 + decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                eTaxExtra.CurrencyCode = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                eTaxExtra.TaxAmount = eTaxExtra.TaxAmount + decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                eTaxExtra.TaxCode = (code[0] == null) ? "" : code[0].InnerText;
                                taxSumExtra = eTaxExtra.TaxAmount;


                                eFareExtra.Value1 = eFareExtra.Value1 * QuantityExtra;
                                eTaxExtra.TaxAmount = eTaxExtra.TaxAmount * QuantityExtra;
                                taxSumExtra = taxSumExtra * QuantityExtra;

                            }
                            else if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("FEE"))
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency != "COP")
                                {
                                    eFareFee.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                    eFareFee.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    eFareFee.Value1 = eFareFee.Value1 * QuantityExtra;
                                }
                                else
                                {
                                    eFareFee.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                    eFareFee.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    eFareFee.Value1 = eFareFee.Value1 * QuantityExtra;
                                }
                            }
                            else
                            if (((code[0] == null) ? "" : code[0].InnerText).ToUpper().Contains("MKP"))
                            {
                                string Currency = (BaseCurrencyCode[0] == null) ? "" : BaseCurrencyCode[0].InnerText;
                                if (Currency != "COP")
                                {
                                    eFareMkp.Tax1 = (EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText;
                                    eFareMkp.Value1 += decimal.Parse(((EquivalentAmount[0] == null) ? "" : EquivalentAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    eFareMkp.Value1 = eFareMkp.Value1 * QuantityExtra;
                                }
                                else
                                {
                                    eFareMkp.Tax1 = (BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText;
                                    eFareMkp.Value1 += decimal.Parse(((BaseAmount[0] == null) ? "" : BaseAmount[0].InnerText), CultureInfo.InvariantCulture);
                                    eFareMkp.Value1 = eFareMkp.Value1 * QuantityExtra;
                                }
                            }

                        }
                        lstTax.Add(eTaxExtra);
                        eFareExtra.Taxes = lstTax;
                        eFareExtra.Total = eFareExtra.BaseFare + taxSumExtra;
                        lstFare.Add(eFareExtra);

                        if (lstFare.Count == 0)
                        {
                            eFareExtra.BaseFare = 0;
                            eFareExtra.BaseFare1 = 0;
                            eFareExtra.BuyingRate1 = 0;
                            eFareExtra.BuyingRate2 = 0;
                            eFareExtra.CurrencyCodeEquiv = String.Empty;
                            eFareExtra.CurrencyCodeTotal = String.Empty;
                            eFareExtra.CurrencyTypeCode = String.Empty;
                            eFareExtra.EquivalenteFare = 0;
                            eFareExtra.FareCalculation = String.Empty;
                            eFareExtra.Id = 0;
                            eFareExtra.Tax1 = "YN";
                            eFareExtra.Tax3 = "YQ";
                            eFareExtra.Tax2 = "XT";
                            eFareExtra.Value1 = 0;
                            eFareExtra.Value2 = 0;
                            eFareExtra.Value3 = 0;
                            eFareExtra.Total = 0;
                            lstFare.Add(eFareExtra);
                        }

                    }

                }
                if (eFareFee.BaseFare != 0)
                {
                    eFareExtra.FEE = eFareFee.BaseFare;
                    eFareExtra.IVAFEE = eFareFee.Value1;
                }
                if (eFareMkp.BaseFare != 0)
                {
                    eFareExtra.MKP = eFareMkp.BaseFare;
                    eFareExtra.IVAMKP = eFareMkp.Value1;
                }

                if (eFareDiscount.BaseFare != 0)
                {
                    eFareExtra.Discount = eFareDiscount.BaseFare;
       
                }


            }
            return lstFare;
        }
        private List<Payment> GetPayments()
        {
            List<Payment> lstPayments = new List<Payment>();
            Payment ePayment = new Payment
            {
                ApprovalNumber = "",
                CardNumber = "",
                ExpirationDate = "",
                Franchise = "",
                Payments = "0",
                PaymentTypeId = 2
            };
            lstPayments.Add(ePayment);
            return lstPayments;
        }
    }
}