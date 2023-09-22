using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Data;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using System.Text.RegularExpressions;
using AmadeusLATAM.MBO.AutomatedDocuments.Common;
using AmadeusLATAM.MBO.AutomatedDocuments.Reader.Utils;
using System.Collections;
using System.Globalization;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL;
using AmadeusLATAM.CDS.TurismoMASO_Reader.TRMServicio;
using mshtml;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Reader
{
    public class Reader
    {
        RecordManagement rm = new RecordManagement();
        enum fopType : int
        {
            CASH = 2,
            CC = 1,
            COMBINADO = 3
        }
        RegExpressions Regx;
        StreamReader txtFile;
        string airText = string.Empty;
        public Record eRecord = new Record();
        private string pAssociations = @"(\;S([^\sA-Z\/]*))?(\;P([^\sA-Z\/]*))";
        List<Ticket> lstTkt = new List<Ticket>();
        List<Miscelaneo> lstMics = new List<Miscelaneo>();
        bool isVoid = false;
        string CurrencyTypeCode = string.Empty;

        public Reader()
        {
            try
            {
                Regx = new RegExpressions();
                Regx.LoadAirConfig();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Metodo para inciar la lectura de los AIR
        /// </summary>
        /// <param name="pDirectory"></param>
        /// <param name="pFileName"></param>
        /// <returns></returns>
        public string BeginReader(DirectoryInfo pDirectory, String pFileName)
        {
            LoadFile(pDirectory, pFileName);
            eRecord.FileName = pFileName;

            ValidateCancelation(airText);
            GetFileHeader(airText);
            GetMUC1ALine(airText);
            GetAirline(airText);
            GetIssueCommand(airText);
            GetSignIn(airText);
            GetPricingCode(airText);
            GetDates(airText);
            GetUnitAndClientCode(airText);
            eRecord.AirSegments = GetSegments(airText);
            eRecord.NumFiles = ValidateNumFiles(airText);
            eRecord.NumTotalFile = ValidateNumTotalFiles(airText);
            eRecord.Passengers = GetPassagerInfo(airText);
            AssignAncillariesToPax();
            AssignTicketsToPax();
            AssignMiscToPax();
            eRecord.Seats = GetSeats(airText, eRecord.AirSegments);
            eRecord.NumberAditionalDetailsIfConjunted = ValidateIsConjunted(airText);

            string textXML = ObjectDeserialization.SerializeObjectToString(eRecord);

            return textXML;
        }
        /// <summary>
        /// Valida si es Conjunted y devuelve el numero de detalles que se deben ingresar dependiendo de la cantidad de segmentos que hallan en el AIR
        /// </summary>
        /// <param name="airText">Texto plano</param>
        /// <returns>Devulve la cantidad de filedetails adicionales para insertar (1 por cada 4 segmentos)</returns>
        private int ValidateIsConjunted(string airText)
        {
            int num = Regex.Matches(airText, @"H-\d{3};\d{3}\w+;", RegexOptions.Multiline).Count;
            if (num > 0 && num <= 4)
                return 0;
            else if (num > 4 && num <= 8)
                return 1;
            else if (num > 8 && num <= 12)
                return 2;
            else if (num > 12 && num <= 16)
                return 3;
            else
                return -1;
        }

        private void ValidateCancelation(string input)
        {
            //@"(\nAMD\s?\d+;\d{1}\/\d{1};(?<voidInfo>(?<void>VOID)(?<voidDate>\d{2}[A-Z]{3}));\w+)"
            string pVoid = Regx.PVoid;
            Regex reg = new Regex(pVoid, RegexOptions.Multiline);
            Match match = reg.Match(input);
            if (match.Success)
                isVoid = true;
            else
                isVoid = false;
        }

        private int ValidateNumFiles(string input)
        {
            string Num;
            //@"(AMD\s?\d+;(?<Num>\d{1})?/(?<De>\d{1});)"
            string pVoid1 = Regx.pAMD;
            Regex reg1 = new Regex(pVoid1, RegexOptions.Multiline);
            Match match1 = reg1.Match(input);

            if (match1.Success)
            {
                Num = match1.Groups["Num"].Value;

            }
            else
                Num = "0";
            return Convert.ToInt32(Num);
        }

        private int ValidateNumTotalFiles(string input)
        {
            string De;
            //@"(AMD\s?\d+;(?<Num>\d{1})?/(?<De>\d{1});)"
            string pVoid1 = Regx.pAMD;
            Regex reg1 = new Regex(pVoid1, RegexOptions.Multiline);
            Match match1 = reg1.Match(input);

            if (match1.Success)
            {
                De = match1.Groups["De"].Value;

            }
            else
                De = "0";
            return Convert.ToInt32(De);
        }

        private void AssignAncillariesToPax()
        {
            var ancillaries = this.GetAncillaries(airText);

            if (ancillaries.Count > 0)
            {
                foreach (Passenger passenger in eRecord.Passengers)
                {
                    passenger.Ancillaries = ancillaries.Where(a => a.PassengerId == passenger.PassengerOriginNumber).ToList();                     
                }
            }
        }

        private void AssignTicketsToPax()
        {
            lstTkt = GetTickets(airText);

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

        private void AssignMiscToPax()
        {
            lstMics = GetMiscelaneos(airText);

            foreach (Passenger pax in eRecord.Passengers)
            {
                if (lstMics.Count() > 0)
                {
                    pax.Miscelaneos = new List<Miscelaneo>();
                    foreach (Miscelaneo misc in lstMics.Where(x => x.PaxNumber == pax.PassengerNumber).ToList())
                    {
                        pax.Miscelaneos.Add(misc);
                    }
                }
                var a = pax.Miscelaneos;
            }
        }

        private void GetUnitAndClientCode(string input)
        {
            //string pCodUniCli = @"\nRM\*(CODUND\:(?<codund>\w+))\/(CODCLI\:(?<codcli>\w+))";
            string pCodUniCli = Regx.PCodUniCli;
            Regex reg = new Regex(pCodUniCli, RegexOptions.Multiline);
            string codUnit = string.Empty;
            string codClient = string.Empty;

            Match match = reg.Match(input);

            if (match.Success)
            {
                codUnit = match.Groups["codund"].Value;
                codClient = match.Groups["codcli"].Value;
            }

            eRecord.CodeClient = codClient;
            eRecord.CodeUInit = codUnit;
        }

        /// <summary>
        /// Metodo para cargar el Archivo a leer
        /// </summary>
        /// <param name="pDirectory"></param>
        /// <param name="pFileName"></param>
        private void LoadFile(DirectoryInfo pDirectory, String pFileName)
        {
            try
            {
                txtFile = File.OpenText(pDirectory.ToString() + "\\" + pFileName);
                airText = txtFile.ReadToEnd();
                txtFile.Close();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Metodo para obtener los datos de la linea AIR-BLK
        /// </summary>
        private void GetFileHeader(string input)
        {
            //string input = "AIR-BLK206;7A;;236;0300026383;1S15480825;001001";
            //string pVersionType = @"(?<airblk>^AIR-BLK(?<airver>\d{3});(?<airopt>(\w{2}));(?<airtrn>T)?;(?<hdrsiz>\d{3})?;(?<trannum>\d{10});(?<netid>\w{2}(?<addr>\d+));(?<blknum>\d{3})(?<totblk>\d{3}))";
            string pVersionType = Regx.PVersionType;
            eRecord.GDS = "1";

            Regex reg = new Regex(pVersionType, RegexOptions.Multiline);
            Match match = reg.Match(input);
            if (match.Success)
            {
                eRecord.AirVersionNumber = match.Groups["airver"].Value;
                eRecord.TransmissionNumber = match.Groups["trannum"].Value;
                eRecord.TypeAIR = match.Groups["airopt"].Value;
                eRecord.AirOptionNumber = match.Groups["airopt"].Value;
                eRecord.BookingTerminal = match.Groups["netid"].Value;
            }
        }

        /// <summary>
        /// Metodo para obtener los datos de la linea MUC1A
        /// </summary>
        private void GetMUC1ALine(string input)
        {
            /*//Patron Usado para obtener los numeros de PNR de otras aerolineas
            string pRlocCias = @"(?<rlocAndCia>(?<cia>\w{2}\s)(?<rloc>\w+))";*/

            //string pRloc = @"\n(?<muc>MUC1A\s?(?<rloc>(\w{6}))(?<pnrenv>(\s{3}|\w{3}));((?<totpsg>\d{2})(?<airpsg>\d{2})(?<nhpnr>N)?;)(?<idbkg>\w{9});(?<bkgagcy>\w{8,9})?;(?<idfirst>\w{9})?(?<ownagy>\w+)?;(?<identco>\w+)?;(?<curagcy>\w+)?(?<identt>\w{9})?;(?<tktagcy>\w{8})?;(?<offid>\w{9})?;(?<idenoffid>\w+)?;{20};(\w{2}\s\w+)?;?([A-Z]{2}\s\w+)?)";
            //string pRloc = @"(?<muc>MUC1A\s(?<rloc>(\w{6}))(?<pnrenv>(\s{3}|\w{3}));((?<totpsg>\d{2})(?<airpsg>\d{2}))(?<nhpnr>N)?;(?<idbkg>\w{9});(?<bkgagcy>\w{8,9});(?<idfirst>\w{9});(?<ownagy>\w+);(?<identco>\w+);(?<curagcy>\w+);(?<identt>\w{9});(?<tktagcy>\w{8});{20};(?<rloc1>\w{2}\s\w+)?;?(?<rloc2>\w{2}\s\w+)?)";
            //string pRloc = @"(?<muc>MUC1A\s(?<rloc>(\w{6}))(?<pnrenv>(\s{3}|\w{3}));((?<totpsg>\d{2})(?<airpsg>\d{2}))(?<nhpnr>N)?;(?<idbkg>\w{9});(?<bkgagcy>\w{8,9})?;(?<idfirst>\w{9})?;(?<ownagy>\w+)?;(?<identco>\w+)?;(?<curagcy>\w+)?;(?<identt>\w{9})?;(?<tktagcy>\w{8})?;{20};(?<rloc1>\w{2}\s\w+)?;?(?<rloc2>\w{2}\s\w+)?)";
            //string pRloc = @"(?<muc>MUC1A\s(?<rloc>(\w{6}))(?<pnrenv>(\s{3}|\w{3}));((?<totpsg>\d{2})(?<airpsg>\d{2}))(?<nhpnr>N)?;(?<idbkg>\w{9});(?<bkgagcy>\w{8,9})?;(?<idfirst>\w{9})?;(?<ownagy>\w+)?;(?<identco>\w+)?;(?<curagcy>\w+)?;(?<identt>\w{9})?;(?<tktagcy>\w{8})?(;+)?(\d+)?;(?<rloc1>\w{2}\s\w+)?;?(?<rloc2>\w{2}\s\w+)?)";
            string pRloc = Regx.PRloc;

            Regex reg = new Regex(pRloc, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
            {
                //eRecord.OfficeIDBooking = match.Groups["idbkg"].Value;
                eRecord.OfficeIDBooking = match.Groups["identt"].Value; // cambia segun CR No
                eRecord.OfficeIDTicketing = match.Groups["identt"].Value;

                eRecord.RecordLocator = match.Groups["rloc"].Value;
                eRecord.IataNumberTicketing = match.Groups["tktagcy"].Value;
            }
        }

        private DataTable isOnlineOI(string OID, string firma)
        {
            return rm.isOnlineOID(OID, firma);
        }

        /// <summary>
        /// Metodo para obtener la aerolinea
        /// </summary>
        private void GetAirline(string input)
        {
            //string pAirlineCodeName = @"\nA-(?<airlineName>([a-zA-Z].*));(?<airlineCode>\w+\s+)(?<numcde>\d{4})";
            string pAirlineCodeName = Regx.PAirlineCodeName;

            Regex reg = new Regex(pAirlineCodeName, RegexOptions.Multiline);
            string sCodeCarrier = string.Empty;
            int sAirlineID = 0;
            Match match = reg.Match(input);

            if (match.Success)
            {
                sCodeCarrier = match.Groups["airlineCode"].Value;
                sAirlineID = int.Parse(match.Groups["numcde"].Value);
            }
            else
            {
                if (isVoid)
                    sCodeCarrier = getAirlineMuc(input);
            }
            eRecord.CodeCarrier = sCodeCarrier;
            eRecord.AirlineID = sAirlineID;
        }

        /// <summary>
        /// Metodo para obtener el comando que genera el AIR
        /// </summary>
        private void GetIssueCommand(string input)
        {
            //string pCommand = @"\nB-(?<command>([a-zA-Z].*))";
            string pCommand = Regx.PCommand;
            Regex reg = new Regex(pCommand, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
                eRecord.CommandTTP = match.Groups["command"].Value;
            else
            {
                if (isVoid)
                    eRecord.CommandTTP = "VOID";
            }
        }

        /// <summary>
        /// Metodo para extraer las firmas de creacion y modificacion
        /// </summary>
        private void GetSignIn(string input)
        {
            //string pSignIn = @"\nC-(?<number>(\d+\/\s))(?<signC>(?<signInC>(\d{4}[A-Z]{2}))(?<signInCDut>([A-Z]{2})))\-?(?<signM>(?<signInM>(\d{4}[A-Z]{2}))(?<signInMDut>([A-Z]{2})))(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?";
            //string pSignIn = @"\nC-(?<number>(\d+\/\s))(?<signC>(?<signInC>(\w{6}))(?<signInCDut>([A-Z]{2})))\-?(?<signM>(?<signInM>(\w{6}))(?<signInMDut>([A-Z]{2})))(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?";
            string pSignIn = Regx.PSignIn;
            Regex reg = new Regex(pSignIn, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
            {
                //  eRecord.BookingAgentSine = match.Groups["signInC"].Value;
                eRecord.BookingAgentSine = match.Groups["signInM"].Value;
                eRecord.EmmisionAgentSine = match.Groups["signInM"].Value;

                //DataTable dt = isOnlineOI("abc123", "firma1"); //MODO DEBUG **** COMENTAR PARA PRODUCCION ***************
                DataTable dt = isOnlineOI(eRecord.OfficeIDBooking, eRecord.EmmisionAgentSine); //DESCOMENTAR PARA PRODUCCION ***************
                if (dt.Rows.Count > 0)
                {
                    eRecord.isOnline = Convert.ToBoolean(dt.Rows[0].ItemArray[0]); // Verifica si es un AIR generado con una OI Online
                    eRecord.CreateCustomer = Convert.ToBoolean(dt.Rows[0].ItemArray[1]); // Verifica si esta activa la opción de Crear Cliente
                }
                else
                {
                    eRecord.isOnline = false;
                    eRecord.CreateCustomer = false;
                }
            }
            else
            {
                if (isVoid)
                {
                    eRecord.BookingAgentSine = "";
                    eRecord.EmmisionAgentSine = "";
                }
            }
        }

        /// <summary>
        /// Metodo para obtener las fechas de creacion y modificacion
        /// </summary>
        /// 
        private void GetPricingCode(string input)
        {
            //string pSignIn = @"\nC-(?<number>(\d+\/\s))(?<signC>(?<signInC>(\d{4}[A-Z]{2}))(?<signInCDut>([A-Z]{2})))\-?(?<signM>(?<signInM>(\d{4}[A-Z]{2}))(?<signInMDut>([A-Z]{2})))(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?";
            //string pSignIn = @"\nC-(?<number>(\d+\/\s))(?<signC>(?<signInC>(\w{6}))(?<signInCDut>([A-Z]{2})))\-?(?<signM>(?<signInM>(\w{6}))(?<signInMDut>([A-Z]{2})))(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?(\-?(\d|[A-Z]){1})?";
            string pSignIn = Regx.PSignIn;
            Regex reg = new Regex(pSignIn, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
            {
                //  eRecord.BookingAgentSine = match.Groups["signInC"].Value;
                eRecord.PricingCode = match.Groups["PRCDE"].Value;
            }
        }
        private void GetDates(string input)
        {
            //string pDates = @"\nD-(?<creationDate>(\d+));(?<updateDate>(\d+));(?<issueDate>(\d+))";
            string pDates = Regx.PDates;
            Regex reg = new Regex(pDates, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
            {
                eRecord.DateCreation = DateUtils.GetDateFromDateYYMMDD(match.Groups["creationDate"].Value);
                eRecord.PNRChangeDate = DateUtils.GetDateFromDateYYMMDD(match.Groups["issueDate"].Value);
                eRecord.PNRCreationDate = DateUtils.GetDateFromDateYYMMDD(match.Groups["creationDate"].Value);
                eRecord.DateProcessFile = System.DateTime.Now;
                eRecord.TimeCreation = DateUtils.GetDateFromDateYYMMDD(match.Groups["creationDate"].Value);
            }
            else
            {

                eRecord.DateCreation = DateTime.Now;
                eRecord.PNRChangeDate = DateTime.Now;
                eRecord.PNRCreationDate = DateTime.Now;
                eRecord.DateProcessFile = DateTime.Now;
                eRecord.TimeCreation = DateTime.Now;

            }
        }

        private List<AirSegment> GetSegments(string input)
        {
            int controlFareBasis = 0;
            List<AirSegment> lstAirSegment = new List<AirSegment>();
            //string pSegments = @"(?<segInfo>\nH-(?<ttombr>\d{3});(?<segnbr>\d{3})(?<stop>[O|X])(?<origair>[A-Z]{3});(?<origcty>[A-Z ]*);(?<destair>[A-Z]{3});(?<destcty>[A-Z ]*);(VOID|(?<aircde>\w{2})\s+(?<fltnbr>\d{4})\s(?<clssvc>[A-Z]{1})\s(?<clsbkg>[A-Z]{1})\s(?<depdte>\d{2}[A-Z]{3})(?<deptim>\d{4}(?<deptimind>[A|P|N|M|\s]))?(?<arrtim>\d{4}(?<arrtimind>[A|P|N|M|\s]))(?<arrdte>\d{2}[A-Z]{3});(?<status>[A-Z]{2}\d{2});(?<pnrstat>[A-Z]{2}\d{2});(?<meal>(\w+\s+?));(?<nbrstop>\d{1})?;(?<equip>\w+);(?<enter>\w{1})?;(?<shrcomm>(\w{1,50}|\s)?);(?<bagall>\w{3});(?<ckintrm>\d+\s+?)?;(?<ckintim>\d{4}(?<cktimind>[A|M|P|N|\s])?)?;(?<tktt>ET)?;(?<fltdur>\d+\s+?)?;(?<nonsmok>[\s|N]);(?<mltpm>\w{2,5});(?<cpnnr>\d{1,2})?))";
            //string pSegments = @"(?<segInfo>\n(H|U)-(?<ttombr>\d{3});(?<segnbr>\d{3})(?<stop>[O|X])(?<origair>[A-Z]{3});(?<origcty>[A-Z .]*);(?<destair>[A-Z]{3});(?<destcty>[A-Z .]*);(VOID|(?<aircde>\w{2})(\s+(?<fltnbr>\d{4})\s(?<clssvc>[A-Z]{1})\s(?<clsbkg>[A-Z]{1})\s(?<depdte>\d{2}[A-Z]{3})(?<deptim>\d{4}(?<deptimind>[A|P|N|M|\s]))(?<arrtim>\d{4}(?<arrtimind>[A|P|N|M|\s]))(?<arrdte>\d{2}[A-Z]{3});(?<status>[A-Z]{2}\d{2});(?<pnrstat>[A-Z]{2}\d{2});(?<meal>(\w*|\w+\s))?;(?<nbrstop>\d{1})?;(?<equip>\w+)?;(?<enter>\w{1})?;(?<shrcomm>[0-9A-Z ]+)?;(?<bagall>\w{3});(?<ckintrm>[0-9A-Z ]+)?;(?<ckintim>\d{4}(?<cktimind>[A|M|P|N|\s]))?;(?<tktt>ET)?;(?<fltdur>\d+\s+?);(?<nonsmok>[\s|N])?;(?<mltpm>\w{2,5})?;(?<cpnnr>\d{1,2})?))?)";
            //string pSegments = @"(?<segInfo>\n(H|U)-(?<ttombr>\d{3})(\w{1})?;(?<segnbr>\d{3})(?<stop>[O|X])(?<origair>[A-Z]{3});(?<origcty>[A-Z .]*);(?<destair>[A-Z]{3});(?<destcty>[A-Z .]*);(VOID|(?<aircde>\w{2})(\s+(?<fltnbr>\d{4})\s(?<clssvc>[A-Z]{1})\s(?<clsbkg>[A-Z]{1})\s(?<depdte>\d{2}[A-Z]{3})(?<deptim>\d{4}(?<deptimind>[A|P|N|M|\s]))(?<arrtim>\d{4}(?<arrtimind>[A|P|N|M|\s]))(?<arrdte>\d{2}[A-Z]{3});(?<status>[A-Z]{2}\d{2});(?<pnrstat>[A-Z]{2}\d{2});(?<meal>([A-Z ]+));(?<nbrstop>\d{1})?;(?<equip>\w+)?;(?<enter>\w{1})?;(?<shrcomm>[0-9A-Z ]+)?;(?<bagall>\w{3})?;(?<ckintrm>[0-9A-Z ]+)?;(?<ckintim>\d{4}(?<cktimind>[A|M|P|N|\s]))?;(?<tktt>ET)?;(?<fltdur>\d+\s+)?;(?<nonsmok>[\s|N])?;(?<mltpm>\w{2,5})?;(?<cpnnr>\d+)?)))";
            //string pSegments = @"(?<segInfo>\n(H|U)-(?<ttombr>\d{3})(\w{1})?;(?<segnbr>\d{3})(?<stop>[O|X])(?<origair>[A-Z]{3});(?<origcty>[A-Z .]*);(?<destair>[A-Z]{3});(?<destcty>[A-Z .]*);(VOID|(?<aircde>\w{2})(\s+(?<fltnbr>\d{4})\s+(?<clssvc>[A-Z]{1})\s(?<clsbkg>[A-Z]{1})\s(?<depdte>\d{2}[A-Z]{3})(?<deptim>\d{4}(?<deptimind>[A|P|N|M|\s]))(?<arrtim>\d{4}(?<arrtimind>[A|P|N|M|\s]))(?<arrdte>\d{2}[A-Z]{3});(?<status>[A-Z]{2}\d{2});(?<pnrstat>[A-Z]{2}\d{2});(?<meal>([A-Z ]+))?;(?<nbrstop>\d{1})?;(?<equip>\w+)?;(?<enter>\w{1})?;(?<shrcomm>[0-9A-Z ]+)?;(?<bagall>\w{3})?;(?<ckintrm>[0-9A-Z ]+)?;(?<ckintim>\d{4}(?<cktimind>[A|M|P|N|\s]))?;(?<tktt>ET)?;(?<fltdur>\d+\s+)?;(?<nonsmok>[\s|N])?;(?<mltpm>\w{2,5})?;(?<cpnnr>\d+)?)))";
            //string pSegments = @"(?<segInfo>\n(H|U)-(?<ttombr>\d{3})(\w{1})?;(?<segnbr>\d{3})(?<stop>[O|X])(?<origair>[A-Z]{3});(?<origcty>[A-Z .-]*);(?<destair>[A-Z]{3});(?<destcty>[A-Z .-]*);(VOID|(?<aircde>\w{2})(\s+(?<fltnbr>\d{4})\s+(?<clssvc>[A-Z]{1})\s(?<clsbkg>[A-Z]{1})\s(?<depdte>\d{2}[A-Z]{3})(?<deptim>\d{4}(?<deptimind>[A|P|N|M|\s]))(?<arrtim>\d{4}(?<arrtimind>[A|P|N|M|\s]))(?<arrdte>\d{2}[A-Z]{3});(?<status>[A-Z]{2}\d{2});(?<pnrstat>[A-Z]{2}\d{2});(?<meal>([A-Z ]+))?;(?<nbrstop>\d{1})?;(?<equip>\w+)?;(?<enter>\w{1})?;(?<shrcomm>[0-9A-Z \/\-\.]+)?;(?<bagall>\w{1,3}\s?)?;(?<ckintrm>[0-9A-Z ]+)?;(?<ckintim>\d{4}(?<cktimind>[A|M|P|N|\s]))?;(?<tktt>ET)?;(?<fltdur>\d+\s+)?;(?<nonsmok>[\s|N])?;(?<mltpm>\w{2,5})?;(?<cpnnr>\d+)?)))";
            string pSegments = Regx.PSegments;
            Regex reg = new Regex(pSegments, RegexOptions.Multiline);
            MatchCollection match = reg.Matches(input);

            if (match.Count > 0)
            {
                foreach (Match item in match)
                {
                    DateTime dtTempDeparture;
                    DateTime dtTempArrival;
                    dtTempDeparture = !string.IsNullOrEmpty(item.Groups["depdte"].Value.Trim()) ? DateUtils.GetDateFromCentralSystemDateDDMMMandTimeHHmm(item.Groups["depdte"].Value, item.Groups["deptim"].Value, eRecord.DateCreation, 0) : new DateTime(1900, 1, 1);
                    dtTempArrival = !string.IsNullOrEmpty(item.Groups["arrdte"].Value.Trim()) ? DateUtils.GetDateFromCentralSystemDateDDMMMandTimeHHmm(item.Groups["arrdte"].Value, item.Groups["arrtim"].Value, eRecord.DateCreation, 0) : new DateTime(1900, 1, 1);

                    AirSegment eAirSegment = new AirSegment
                    {
                        AirlineCode = !string.IsNullOrEmpty(item.Groups["aircde"].Value.Trim()) ? item.Groups["aircde"].Value : "VOID",
                        ArrivalDate = dtTempArrival,
                        ArrivalTime = dtTempArrival,
                        CheckInTerminal = !string.IsNullOrEmpty(item.Groups["ckintrm"].Value.Trim()) ? item.Groups["ckintrm"].Value : string.Empty,
                        ClassService = !string.IsNullOrEmpty(item.Groups["clssvc"].Value.Trim()) ? item.Groups["clssvc"].Value : string.Empty,
                        DepartureDate = dtTempDeparture,
                        DepartureTime = dtTempDeparture,
                        DepartureYear = dtTempDeparture.Year.ToString(),
                        DestinationAirportCode = item.Groups["destair"].Value,
                        DestinationCityName = item.Groups["destcty"].Value,
                        Equipment = !string.IsNullOrEmpty(item.Groups["equip"].Value.Trim()) ? item.Groups["equip"].Value : string.Empty,
                        FlightDuration = !string.IsNullOrEmpty(item.Groups["fltdur"].Value.Trim()) ? item.Groups["fltdur"].Value : string.Empty,
                        FlightNumber = !string.IsNullOrEmpty(item.Groups["fltnbr"].Value.Trim()) ? item.Groups["fltnbr"].Value : "VOID",
                        NumberOfStop = !string.IsNullOrEmpty(item.Groups["nbrstop"].Value.Trim()) ? item.Groups["nbrstop"].Value : string.Empty,
                        OriginAirportCode = item.Groups["origair"].Value,
                        OriginCityName = item.Groups["origcty"].Value,
                        SegmentNumber = int.Parse(item.Groups["segnbr"].Value),
                        StopOver = !string.IsNullOrEmpty(item.Groups["stop"].Value.Trim()) ? item.Groups["stop"].Value : string.Empty,
                        StopoverIndicator = !string.IsNullOrEmpty(item.Groups["stop"].Value.Trim()) ? item.Groups["stop"].Value : string.Empty,
                        TicketedPointMileage = !string.IsNullOrEmpty(item.Groups["mltpm"].Value.Trim()) ? Decimal.Parse(item.Groups["mltpm"].Value) : 0,
                        FareBasis = int.Parse(item.Groups["segnbr"].Value) != 0 ? GetFareBasis(input, controlFareBasis) : string.Empty,
                        Status = !string.IsNullOrEmpty(item.Groups["status"].Value.Trim()) ? item.Groups["status"].Value : string.Empty,
                        RecordAirline = !string.IsNullOrEmpty(item.Groups["aircde"].Value.Trim()) ? GetRlocCia(item.Groups["aircde"].Value, input) : string.Empty,
                        MealCode = !string.IsNullOrEmpty(item.Groups["meal"].Value.Trim()) ? item.Groups["meal"].Value : string.Empty,
                        TicketDesignator = string.Empty,
                        SortRow = 0
                    };

                    if (!string.IsNullOrEmpty(eAirSegment.FareBasis.Trim()))
                        controlFareBasis += 1;

                    lstAirSegment.Add(eAirSegment);
                }
            }
            return lstAirSegment;
        }

        private string getAirlineMuc(string input)
        {
            string sCia = string.Empty;
            //string pRlocCias = @"(?<rlocAndCia>(?<cia>\w{2}\s)(?<rloc>\w+))";
            //string pRloc = @"^(?<muc>MUC1A\s?(?<rloc>(\w{6}))(?<pnrenv>(\s{3}|\w{3}));((?<totpsg>\d{2})(?<airpsg>\d{2})(?<nhpnr>N)?;)(?<idbkg>\w{9});(?<bkgagcy>\w{8})?;(?<idfirst>\w{9})?(?<ownagy>\w+)?;(?<identco>\w+)?;(?<curagcy>\w+)?(?<identt>\w{9})?;(?<tktagcy>\w{8})?;(?<offid>\w{9})?;(?<idenoffid>\w+)?;{20};(\w{2}\s\w+)?;?([A-Z]{2}\s\w+)?)";

            string pRlocCias = Regx.PRlocCias;
            string pRloc = Regx.PRlocAirLine;
            Regex reg = new Regex(pRloc, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
            {
                Regex regRlocCia = new Regex(pRlocCias);
                MatchCollection matchRloc = regRlocCia.Matches(match.Groups["muc"].Value);

                foreach (Match item in matchRloc)
                {
                    sCia = item.Groups["cia"].Value;
                }
            }
            return sCia;
        }

        private string GetRlocCia(string cia, string input)
        {
            //Patron Usado para obtener los numeros de PNR de otras aerolineas
            //string pRlocCias = @"(?<rlocAndCia>(?<cia>\w{2}\s)(?<rloc>\w+))";
            //string pRloc = @"^(?<muc>MUC1A\s?(?<rloc>(\w{6}))(?<pnrenv>(\s{3}|\w{3}));((?<totpsg>\d{2})(?<airpsg>\d{2})(?<nhpnr>N)?;)(?<idbkg>\w{9});(?<bkgagcy>\w{8})?;(?<idfirst>\w{9})?(?<ownagy>\w+)?;(?<identco>\w+)?;(?<curagcy>\w+)?(?<identt>\w{9})?;(?<tktagcy>\w{8})?;(?<offid>\w{9})?;(?<idenoffid>\w+)?;{20};(\w{2}\s\w+)?;?([A-Z]{2}\s\w+)?)";
            string rloc = string.Empty;
            string pRlocCias = Regx.PRlocCias;
            string pRloc = Regx.PRlocCia;
            Regex reg = new Regex(pRloc, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
            {
                Regex regRlocCia = new Regex(pRlocCias);
                MatchCollection matchRloc = regRlocCia.Matches(match.Groups["muc"].Value);

                if (matchRloc.Count > 0)
                {
                    foreach (Match item in matchRloc)
                    {
                        if (item.Groups["cia"].Value.Contains(cia))
                        {
                            rloc = item.Groups["rloc"].Value;
                            break;
                        }
                    }
                }
            }
            return rloc;
        }

        private List<Fare> GetFaresAndTaxes(string input)
        {
            List<Fare> lstFare = new List<Fare>();

            //string pFare = @"^K-(?<issue>[A-Z]{1})(?<currTyp>[A-Z]{3})(?<base>(\d+(\.\d{1,2})?\s*?));(?<eqv>(?<curCode>[A-Z]{3}))(?<eqvamt>\d+(\.\d{1,2})?\s*);{10};(?<currcde>([A-Z]{3})?)(?<totmt>\d+(\.\d{1,2})?\s*?);(?<sellbuy1>\d+[.,]?\d+\s*?)?;(?<sellbuy2>\d+[.,]?\d+\s*?)?;";
            //string pFare = @"(?<fare>\nK-(?<issue>[A-Z]{1})(?<currTyp>[A-Z]{3})(?<base>(\d+(\.\d{1,2})?\s*?));(?<eqv>(?<curCode>[A-Z]{3})(?<eqvamt>\d+(\.\d{1,2})?\s*)?)?;{10};(?<currcde>([A-Z]{3})?)(?<totmt>\d+(\.\d{1,2})?\s*?);(?<sellbuy1>\d+[.,]?\d+\s*?)?;(?<sellbuy2>\d+[.,]?\d+\s*?)?;?)";
            //string pFare = @"(?<fare>\nK-(?<issue>[A-Z]{1})(?<currTyp>[A-Z]{3})(?<base>(\d+(\.\d{1,2})?\s*));(?<eqv>(?<curCode>[A-Z]{3})(?<eqvamt>\d+(\.\d{1,2})?\s*)?)?(\w{6}\s*)?;{1,10};(?<currcde>([A-Z]{3})?)(?<totmt>\d+(\.\d{1,2})?\s*?);(?<sellbuy1>\d+[.,]?\d+\s*?)?;(?<sellbuy2>\d+[.,]?\d+\s*?)?;?)";
            //string pFare = @"(?<fare>\nK-(?<issue>[A-Z]{1})(?<currTyp>[A-Z]{3})(?<base>(\d+(\.\d{1,2})?\s*));(?<eqv>(?<curCode>[A-Z]{3})((?<eqvamt>\d+(\.\d{1,2})?)?(\s+))?|(\w{1,6}\s+)?);{1,10};(?<currcde>([A-Z]{3})?)(?<totmt>\d+(\.\d{1,2})?\s*?);(?<sellbuy1>\d+[.,]?\d+\s*?)?;(?<sellbuy2>\d+[.,]?\d+\s*?)?;?)";

            switch (eRecord.PricingCode)
            {
                case "G":
                    lstFare = GetFaresAndTaxesKS(input);
                    break;
                case "F":
                    lstFare = GetFaresAndTaxesKS(input);
                    break;
                case "B":
                    lstFare = GetFaresAndTaxesKS(input);
                    break;
                case "M":
                    lstFare = GetFaresAndTaxesKN(input);
                    break;
                case "N":
                    lstFare = GetFaresAndTaxesKN(input);
                    break;
                default:
                    lstFare = GetFaresAndTaxesK(input);
                    break;

            }
            return lstFare;

        }

        private List<Fare> GetFaresAndTaxesKS(string input)
        {
            List<Fare> lstFare = new List<Fare>();
            Fare eFare = new Fare();
            string pFare = Regx.PFare;
            Regex reg = new Regex(pFare.Replace("K-(", "KS-("), RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
            {
                eFare.BaseFare = decimal.Parse(match.Groups["base"].Value.Trim(), CultureInfo.InvariantCulture);
                eFare.BuyingRate1 = !String.IsNullOrEmpty(match.Groups["sellbuy1"].Value.Trim()) ? decimal.Parse(match.Groups["sellbuy1"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                eFare.BuyingRate2 = !String.IsNullOrEmpty(match.Groups["sellbuy2"].Value.Trim()) ? decimal.Parse(match.Groups["sellbuy2"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                eFare.CurrencyCodeEquiv = match.Groups["curCode"].Value;
                eFare.CurrencyCodeTotal = match.Groups["currcde"].Value;
                eFare.CurrencyTypeCode = CurrencyTypeCode = match.Groups["currTyp"].Value;
                eFare.EquivalenteFare = !string.IsNullOrEmpty(match.Groups["eqvamt"].Value.Trim()) ? decimal.Parse(match.Groups["eqvamt"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                eFare.Total = decimal.Parse(match.Groups["totmt"].Value.Trim(), CultureInfo.InvariantCulture);
                eFare.FareCalculation = FareCalculation(input);

            }
            else
            {
                lstFare = GetFaresAndTaxesK(input);
                return lstFare;
            }

            ///////////////////////////impuestos
            //string pTaxesKFT = @"\nKFT[F|R];(?<issue>.*)";
            string pTaxesKFT = Regx.PTaxesKFT;
            Regex regTaxesKFT = new Regex(pTaxesKFT.Replace("KFT[", "KST["), RegexOptions.Multiline);
            Match matchKFTF = regTaxesKFT.Match(input);

            if (matchKFTF.Success)
            {
                //string pTaxes = @"(?<taxfld>\s(?<tcurr>[A-Z]{3})(?<taxa>\d+(\.\d+)?\s+?)(?<taxc>\w{2}))";
                string pTaxes = Regx.PTaxes;
                Regex regTaxes = new Regex(pTaxes, RegexOptions.Multiline);
                MatchCollection taxesMatch = regTaxes.Matches(matchKFTF.Groups["issue"].Value);
                List<Tax> lstTax = new List<Tax>();

                if (taxesMatch.Count > 0)
                {
                    decimal taxesSum = 0;

                    foreach (Match item in taxesMatch)
                    {
                        Tax eTax = new Tax();


                        if (item.Groups["taxc"].Value.ToUpper().Contains("YN"))
                        {
                            eFare.Tax1 = item.Groups["taxc"].Value;
                            eFare.Value1 += decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                        }

                        else if (item.Groups["taxc"].Value.ToUpper().Contains("YQ"))
                        {
                            eFare.Tax3 = item.Groups["taxc"].Value;
                            eFare.Value3 += decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            eFare.Tax1 = "YN";
                            eFare.Tax3 = "YQ";
                            taxesSum = taxesSum + decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                            eFare.Tax2 = "XT";
                            eFare.Value2 = taxesSum;
                        }

                        eTax.CurrencyCode = item.Groups["tcurr"].Value;

                        eTax.TaxAmount = decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                        eTax.TaxCode = item.Groups["taxc"].Value;

                        lstTax.Add(eTax);
                    }

                    eFare.Taxes = lstTax;
                }
                else
                {

                    eFare.Tax1 = "YN";
                    eFare.Tax3 = "YQ";
                    eFare.Tax2 = "XT";
                    eFare.Value1 = 0;
                    eFare.Value2 = 0;
                    eFare.Value3 = 0;
                }
                lstFare.Add(eFare);
            }
            if (lstFare.Count == 0)
            {
                eFare.BaseFare = 0;
                eFare.BaseFare1 = 0;//
                eFare.BuyingRate1 = 0;//
                eFare.BuyingRate2 = 0;//
                eFare.CurrencyCodeEquiv = String.Empty;
                eFare.CurrencyCodeTotal = String.Empty;//
                eFare.CurrencyTypeCode = String.Empty;//
                eFare.EquivalenteFare = 0;//EquivalentAmount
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


            return lstFare;
        }

        private List<Fare> GetFaresAndTaxesK(string input)
        {
            List<Fare> lstFare = new List<Fare>();
            Fare eFare = new Fare();
            string pFare = Regx.PFare;
            Regex reg = new Regex(pFare, RegexOptions.Multiline);
            Match match = reg.Match(input);
            decimal trmDay = 0;
            decimal trm = 0;
            string tktType = "";

            FileCheck fileCheck = new FileCheck();
            fileCheck.AgencyBranchId = 1;
            fileCheck.CreationDate = DateTime.Now;

            tktType = GetTicketType(input);


            if (match.Success)
            {
                if (eRecord.AirOptionNumber == "NT")
                {
                    if (tktType == "I")
                    {
                        try
                        {
                            using (CDS.TurismoMASO_Reader.TRMServicio.TCRMServicesWebService trmsf = new CDS.TurismoMASO_Reader.TRMServicio.TCRMServicesWebService())
                            {

                                var respuesta = trmsf.queryTCRM(null);
                                var x = respuesta;
                                trmDay = Convert.ToDecimal(x.value);
                            }
                        }
                        catch (Exception ex)
                        {
                            trm = rm.GetTRM(fileCheck, true);
                        }

                        trm = rm.GetTRM(fileCheck, true);

                        if (trm > 0)
                        {
                            var baseF = decimal.Parse(match.Groups["base"].Value.Trim(), CultureInfo.InvariantCulture);
                            eFare.BaseFare = baseF / trm;
                            eFare.BuyingRate1 = trm;
                            eFare.BuyingRate2 = 0;
                            eFare.CurrencyCodeEquiv = "COP";
                            eFare.CurrencyCodeTotal = match.Groups["currcde"].Value;
                            eFare.CurrencyTypeCode = "USD";
                            eFare.EquivalenteFare = decimal.Parse(match.Groups["base"].Value.Trim(), CultureInfo.InvariantCulture);
                            eFare.Total = decimal.Parse(match.Groups["totmt"].Value.Trim(), CultureInfo.InvariantCulture);
                            eFare.FareCalculation = FareCalculation(input);
                        }
                        else
                        {
                            if (trmDay > 0)
                            {
                                trm = trmDay;
                                var baseF = decimal.Parse(match.Groups["base"].Value.Trim(), CultureInfo.InvariantCulture);
                                eFare.BaseFare = baseF / trm;
                                eFare.BuyingRate1 = trm;
                                eFare.BuyingRate2 = 0;
                                eFare.CurrencyCodeEquiv = match.Groups["curCode"].Value;
                                eFare.CurrencyCodeTotal = match.Groups["currcde"].Value;
                                eFare.CurrencyTypeCode = "USD";
                                eFare.EquivalenteFare = decimal.Parse(match.Groups["base"].Value.Trim(), CultureInfo.InvariantCulture);
                                eFare.Total = decimal.Parse(match.Groups["totmt"].Value.Trim(), CultureInfo.InvariantCulture);
                                eFare.FareCalculation = FareCalculation(input);
                            }
                        }

                    }
                    else
                    {
                        eFare.BaseFare = decimal.Parse(match.Groups["base"].Value.Trim(), CultureInfo.InvariantCulture);
                        eFare.BuyingRate1 = !String.IsNullOrEmpty(match.Groups["sellbuy1"].Value.Trim()) ? decimal.Parse(match.Groups["sellbuy1"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                        eFare.BuyingRate2 = !String.IsNullOrEmpty(match.Groups["sellbuy2"].Value.Trim()) ? decimal.Parse(match.Groups["sellbuy2"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                        eFare.CurrencyCodeEquiv = match.Groups["curCode"].Value;
                        eFare.CurrencyCodeTotal = match.Groups["currcde"].Value;
                        eFare.CurrencyTypeCode = CurrencyTypeCode = match.Groups["currTyp"].Value;
                        eFare.EquivalenteFare = !string.IsNullOrEmpty(match.Groups["eqvamt"].Value.Trim()) ? decimal.Parse(match.Groups["eqvamt"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                        eFare.Total = decimal.Parse(match.Groups["totmt"].Value.Trim(), CultureInfo.InvariantCulture);
                        eFare.FareCalculation = FareCalculation(input);
                    }

                }
                else
                {
                    eFare.BaseFare = decimal.Parse(match.Groups["base"].Value.Trim(), CultureInfo.InvariantCulture);
                    eFare.BuyingRate1 = !String.IsNullOrEmpty(match.Groups["sellbuy1"].Value.Trim()) ? decimal.Parse(match.Groups["sellbuy1"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                    eFare.BuyingRate2 = !String.IsNullOrEmpty(match.Groups["sellbuy2"].Value.Trim()) ? decimal.Parse(match.Groups["sellbuy2"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                    eFare.CurrencyCodeEquiv = match.Groups["curCode"].Value;
                    eFare.CurrencyCodeTotal = match.Groups["currcde"].Value;
                    eFare.CurrencyTypeCode = CurrencyTypeCode = match.Groups["currTyp"].Value;
                    eFare.EquivalenteFare = !string.IsNullOrEmpty(match.Groups["eqvamt"].Value.Trim()) ? decimal.Parse(match.Groups["eqvamt"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                    eFare.Total = decimal.Parse(match.Groups["totmt"].Value.Trim(), CultureInfo.InvariantCulture);
                    eFare.FareCalculation = FareCalculation(input);
                }


            }

            ///////////////////////////impuestos
            //string pTaxesKFT = @"\nKFT[F|R];(?<issue>.*)";
            string pTaxesKFT = Regx.PTaxesKFT;
            Regex regTaxesKFT = new Regex(pTaxesKFT, RegexOptions.Multiline);
            Match matchKFTF = regTaxesKFT.Match(input);


            if (matchKFTF.Success)
            {
                //string pTaxes = @"(?<taxfld>\s(?<tcurr>[A-Z]{3})(?<taxa>\d+(\.\d+)?\s+?)(?<taxc>\w{2}))";
                string pTaxes = Regx.PTaxes;
                string pTaxesNT = Regx.PTaxesNT;
                Regex regTaxes;
                //string pTaxes = @"(?< taxfld >\s(?< tcurr >[COP-USD- EUR]{ 3})(?< taxa >\d + (\.\d +)?\s +?)(?< taxc >\w{ 2}))";
                if (eRecord.AirOptionNumber == "NT")
                {
                    regTaxes = new Regex(pTaxesNT, RegexOptions.Multiline);
                }
                else
                {
                    regTaxes = new Regex(pTaxes, RegexOptions.Multiline);
                }

                MatchCollection taxesMatch = regTaxes.Matches(matchKFTF.Groups["issue"].Value);
                List<Tax> lstTax = new List<Tax>();
                string impuesto = "";
                int lengthImpuesto = 0;

                if (taxesMatch.Count > 0)
                {

                    decimal taxesSum = 0;

                    foreach (Match item in taxesMatch)
                    {

                        Tax eTax = new Tax();

                        if (item.Value.Contains("COP") || item.Value.Contains("USD") || item.Value.Contains("EUR"))
                        {
                            if (eRecord.AirOptionNumber == "NT" && !IsNumeric(item.Groups["taxa"].Value))
                            {
                                lengthImpuesto = item.Groups["taxa"].Value.Substring(0, item.Groups["taxa"].Value.Length - 3).Length;
                            }

                            if (lengthImpuesto >= 9)
                            {
                                impuesto = item.Groups["taxa"].Value.Substring(item.Groups["taxa"].Value.Length - 3, 2);
                            }
                            else
                            {
                                impuesto = item.Groups["taxc"].Value;
                            }

                            if (impuesto.ToUpper().Contains("YN"))
                            {
                                if (eRecord.AirOptionNumber == "NT" && !IsNumeric(item.Groups["taxa"].Value))
                                {
                                    eFare.Tax1 = impuesto;
                                    eFare.Value1 += decimal.Parse(item.Groups["taxa"].Value.Substring(0, item.Groups["taxa"].Value.Length - 3), CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    eFare.Tax1 = impuesto;
                                    eFare.Value1 += decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                                }

                            }

                            else if (impuesto.ToUpper().Contains("YQ"))
                            {
                                if (eRecord.AirOptionNumber == "NT" && !IsNumeric(item.Groups["taxa"].Value))
                                {
                                    eFare.Tax3 = impuesto;
                                    eFare.Value3 += decimal.Parse(item.Groups["taxa"].Value.Substring(0, item.Groups["taxa"].Value.Length - 3), CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    eFare.Tax3 = impuesto;
                                    eFare.Value3 += decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                                }

                            }

                            else
                            {


                                eFare.Tax1 = "YN";
                                eFare.Tax3 = "YQ";

                                if (eRecord.AirOptionNumber == "NT" && !IsNumeric(item.Groups["taxa"].Value))
                                {
                                    taxesSum = taxesSum + decimal.Parse(item.Groups["taxa"].Value.Substring(0, item.Groups["taxa"].Value.Length - 3), CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    taxesSum = taxesSum + decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                                }

                                eFare.Tax2 = "XT";
                                eFare.Value2 = taxesSum;
                            }

                            eTax.CurrencyCode = item.Groups["tcurr"].Value;

                            if (eRecord.AirOptionNumber == "NT" && !IsNumeric(item.Groups["taxa"].Value))
                            {
                                eTax.TaxAmount = decimal.Parse(item.Groups["taxa"].Value.Substring(0, item.Groups["taxa"].Value.Length - 3), CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                eTax.TaxAmount = decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                            }
                            eTax.TaxCode = impuesto;

                            lstTax.Add(eTax);
                        }

                        eFare.Taxes = lstTax;
                    }


                }
                else
                {

                    eFare.Tax1 = "YN";
                    eFare.Tax3 = "YQ";
                    eFare.Tax2 = "XT";
                    eFare.Value1 = 0;
                    eFare.Value2 = 0;
                    eFare.Value3 = 0;
                }
                lstFare.Add(eFare);
            }
            if (lstFare.Count == 0)
            {
                eFare.BaseFare = 0;
                eFare.BaseFare1 = 0;//
                eFare.BuyingRate1 = 0;//
                eFare.BuyingRate2 = 0;//
                eFare.CurrencyCodeEquiv = String.Empty;
                eFare.CurrencyCodeTotal = String.Empty;//
                eFare.CurrencyTypeCode = String.Empty;//
                eFare.EquivalenteFare = 0;//EquivalentAmount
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


            return lstFare;
        }

        public bool IsNumeric(string value)
        {
            return value.All(char.IsNumber);
        }
        private List<Fare> GetFaresAndTaxesKN(string input)
        {
            List<Fare> lstFare = new List<Fare>();
            Fare eFare = new Fare();
            string pFare = Regx.PFare;
            Regex reg = new Regex(pFare.Replace("K-(", "KN-("), RegexOptions.Multiline);
            Match match = reg.Match(input);


            if (match.Success)
            {
                eFare.BaseFare = decimal.Parse(match.Groups["base"].Value.Trim(), CultureInfo.InvariantCulture);
                eFare.BuyingRate1 = !String.IsNullOrEmpty(match.Groups["sellbuy1"].Value.Trim()) ? decimal.Parse(match.Groups["sellbuy1"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                eFare.BuyingRate2 = !String.IsNullOrEmpty(match.Groups["sellbuy2"].Value.Trim()) ? decimal.Parse(match.Groups["sellbuy2"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                eFare.CurrencyCodeEquiv = match.Groups["curCode"].Value;
                eFare.CurrencyCodeTotal = match.Groups["currcde"].Value;
                eFare.CurrencyTypeCode = CurrencyTypeCode = match.Groups["currTyp"].Value;
                eFare.EquivalenteFare = !string.IsNullOrEmpty(match.Groups["eqvamt"].Value.Trim()) ? decimal.Parse(match.Groups["eqvamt"].Value.Trim(), CultureInfo.InvariantCulture) : 0;
                eFare.Total = decimal.Parse(match.Groups["totmt"].Value.Trim(), CultureInfo.InvariantCulture);
                eFare.FareCalculation = FareCalculation(input);

            }
            else
            {
                lstFare = GetFaresAndTaxesK(input);
                return lstFare;
            }

            ///////////////////////////impuestos
            //string pTaxesKFT = @"\nKFT[F|R];(?<issue>.*)";
            string pTaxesKFT = Regx.PTaxesKFT;
            Regex regTaxesKFT = new Regex(pTaxesKFT.Replace("KFT[", "KNT["), RegexOptions.Multiline);
            Match matchKFTF = regTaxesKFT.Match(input);

            if (matchKFTF.Success)
            {
                //string pTaxes = @"(?<taxfld>\s(?<tcurr>[A-Z]{3})(?<taxa>\d+(\.\d+)?\s+?)(?<taxc>\w{2}))";
                string pTaxes = Regx.PTaxes;
                Regex regTaxes = new Regex(pTaxesKFT, RegexOptions.Multiline);
                MatchCollection taxesMatch = regTaxes.Matches(matchKFTF.Groups["issue"].Value);
                List<Tax> lstTax = new List<Tax>();

                if (taxesMatch.Count > 0)
                {
                    decimal taxesSum = 0;

                    foreach (Match item in taxesMatch)
                    {
                        Tax eTax = new Tax();

                        if (item.Groups["taxc"].Value.ToUpper().Contains("YN"))
                        {
                            eFare.Tax1 = item.Groups["taxc"].Value;
                            eFare.Value1 += decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                        }

                        else if (item.Groups["taxc"].Value.ToUpper().Contains("YQ"))
                        {
                            eFare.Tax3 = item.Groups["taxc"].Value;
                            eFare.Value3 += decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                        }





































































                        else
                        {
                            eFare.Tax1 = "YN";
                            eFare.Tax3 = "YQ";
                            taxesSum = taxesSum + decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                            eFare.Tax2 = "XT";
                            eFare.Value2 = taxesSum;
                        }

                        eTax.CurrencyCode = item.Groups["tcurr"].Value;
                        eTax.TaxAmount = decimal.Parse(item.Groups["taxa"].Value, CultureInfo.InvariantCulture);
                        eTax.TaxCode = item.Groups["taxc"].Value;

                        lstTax.Add(eTax);
                    }

                    eFare.Taxes = lstTax;
                }
                else
                {

                    eFare.Tax1 = "YN";
                    eFare.Tax3 = "YQ";
                    eFare.Tax2 = "XT";
                    eFare.Value1 = 0;
                    eFare.Value2 = 0;
                    eFare.Value3 = 0;
                }
                lstFare.Add(eFare);
            }
            if (lstFare.Count == 0)
            {
                eFare.BaseFare = 0;
                eFare.BaseFare1 = 0;//
                eFare.BuyingRate1 = 0;//
                eFare.BuyingRate2 = 0;//
                eFare.CurrencyCodeEquiv = String.Empty;
                eFare.CurrencyCodeTotal = String.Empty;//
                eFare.CurrencyTypeCode = String.Empty;//
                eFare.EquivalenteFare = 0;//EquivalentAmount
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


            return lstFare;
        }

        private string GetFareBasis(string input, int controlFareBasis)
        {
            //string pFareBasisFlag = @"(\nM-(?<fbasis>\w.*))";
            //string pFareBasis = @"(?<farelem>(?<primcde>\w{3})(?<fareb>\w{1,6})?(?<tktdsg>\w{1,6)?)";
            string pFareBasisFlag = Regx.PFareBasisFlag;
            string pFareBasis = Regx.PFareBasis;
            string fareBasisComplete = string.Empty;
            Regex regMLine = new Regex(pFareBasisFlag, RegexOptions.Multiline);
            Match match = regMLine.Match(input);
            if (match.Success)
            {
                string[] arrFB;
                arrFB = match.Groups["fbasis"].Value.Split(';').ToArray();
                if (arrFB.Length > controlFareBasis)
                    fareBasisComplete = arrFB[controlFareBasis].Trim();
                else
                    fareBasisComplete = string.Empty;
            }
            return fareBasisComplete;
        }

        private string FareCalculation(string input)
        {
            //string pFareCalculation = @"\nQ-(?<fare>\w.*);?(?<prcentry>\w.*)?";
            string pFareCalculation = Regx.PFareCalculation;
            string fareC = string.Empty;
            Regex reg = new Regex(pFareCalculation, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
                fareC = match.Groups["fare"].Value;

            return fareC;
        }


        private List<Passenger> GetPassagerInfo(string input)
        {
            List<Passenger> lstPassanger = new List<Passenger>();
            //string pPassangerInfo = @"I-(?<psgrInfo>((?<gcpsgr>\d{3});(?<psgrnbr>\d{2}))(?<lastName>\w+(\s\w+)*)\/(?<firtsName>\w+(\s\w+)*)(\([^,]*\))?;(?<crrmk>CR\w.*)?;(?<apinfo>AP\w.*)?;?(?<trarl>\w{6})?;?(?<comrl>\w{6})?)";
            //string pPassangerInfo = @"I-(?<psgrInfo>((?<gcpsgr>\d{3});(?<psgrnbr>\d{2}))(?<lastName>\w+(\s\w+)*)\/(?<firtsName>\w+(\s\w+)*)(\(\w+\))*(\(\w+\))?;(?<cr
            string pPassangerInfo = @"I-(?<psgrInfo>(?<gcpsgr>\d{3});(?<psgrnbr>\d{2})(?<lastName>\w+(\s\w+)*)\/(?<firtsName>\w+(\s\w+)*)(\(\w+\))*(\(\w+(\s\w+)*\))?;+(?<apinfo>AP\w.*)?;?(?<trarl>\w{6})?;?(?<comrl>\w{6})?)";
            //string pPassangerInfo = Regx.PPassangerInfo;
            Regex reg = new Regex(pPassangerInfo, RegexOptions.Multiline);
            MatchCollection paxMatches = reg.Matches(input);


            if (paxMatches.Count > 0)
            {
                string[] pasajeros = null;

                if (paxMatches.Count == 1)
                {

                    pasajeros = paxMatches[0].Value.Split(new string[] { "TKOK" }, StringSplitOptions.None);//.Where(x => !x.Contains("VENDEDOR")).ToArray();

                }

                int id = 0;
                int intPaxNumber = 0;

                if (pasajeros == null)
                {
                    foreach (Match pax in paxMatches)
                    {
                        intPaxNumber = int.Parse(pax.Groups["psgrnbr"].Value);
                        if (ValidatePaxType(pax.Groups["psgrInfo"].Value) == "CHD")
                            intPaxNumber = 1;
                        else
                            intPaxNumber = int.Parse(pax.Groups["psgrnbr"].Value);
                        Passenger ePassanger = new Passenger
                        {
                            Id = id,
                            PassengerName = pax.Groups["lastName"].Value + "/" + pax.Groups["firtsName"].Value,
                            PassengerNumber = intPaxNumber,
                            PassengerType = ValidatePaxType(pax.Groups["psgrInfo"].Value),
                            DocumentNumber = GetIdentificationNumber(input, intPaxNumber),
                            Endoso = GetRefound(input),
                            Exchange = GetExchange(input),
                            FareBasic = "",
                            FareCommision = GetCommision(input),
                            FrecuentFlyer = GetFrequentFlyer(input),
                            Payments = GetPayments(input),
                            Remarks = GetRemarks(input),
                            Rizes = GetRiz(input, id + 1),
                            TourCode = GetTourCode(input),
                            Fsr = GetFsrs(input, intPaxNumber),
                            PassengerOriginNumber = int.Parse(pax.Groups["psgrnbr"].Value)
                        };

                        id += 1;
                        lstPassanger.Add(ePassanger);
                    }
                }
                else
                {

                    for (int i = 0; i < pasajeros.Length; i++)
                    {
                        if (pasajeros[i] == "ENDX")
                        {
                            break;
                        }
                        paxMatches = reg.Matches(pasajeros[i]);

                        foreach (Match pax in paxMatches)
                        {
                            intPaxNumber = int.Parse(pax.Groups["psgrnbr"].Value);
                            if (ValidatePaxType(pax.Groups["psgrInfo"].Value) == "CHD")
                                intPaxNumber = 1;
                            else
                                intPaxNumber = int.Parse(pax.Groups["psgrnbr"].Value);
                            Passenger ePassanger = new Passenger
                            {
                                Id = id,
                                PassengerName = pax.Groups["lastName"].Value + "/" + pax.Groups["firtsName"].Value,
                                PassengerNumber = intPaxNumber,
                                PassengerType = ValidatePaxType(pax.Groups["psgrInfo"].Value),
                                DocumentNumber = GetIdentificationNumber(input, intPaxNumber),
                                Endoso = GetRefound(input),
                                Exchange = GetExchange(input),
                                FareBasic = "",
                                FareCommision = GetCommision(input),
                                FrecuentFlyer = GetFrequentFlyer(input),
                                Payments = GetPayments(input),
                                Remarks = GetRemarks(input),
                                Rizes = GetRiz(input, id + 1),
                                TourCode = GetTourCode(input),
                                Fsr = GetFsrs(input, intPaxNumber),
                                PassengerOriginNumber = int.Parse(pax.Groups["psgrnbr"].Value)
                            };

                            id += 1;
                            lstPassanger.Add(ePassanger);
                        }
                    }

                }
            }
            return lstPassanger;
        }

        private List<FSRs> GetFsrs(string input, int paxNum)
        {
            List<FSRs> lstFsr = new List<FSRs>();
            string pIdFSR = @"FSR/(?<docInfo>\w+)(;P(?<PsgrNmbr>\d{1}))*";
            Regex reg = new Regex(pIdFSR, RegexOptions.Multiline);
            MatchCollection match = reg.Matches(input);

            if (match.Count > 0)
            {
                var i = 1;
                foreach (Match fsr in match)
                {
                    if (!String.IsNullOrEmpty(fsr.Groups["PsgrNmbr"].Value))
                    {
                        if (Convert.ToInt32(fsr.Groups["PsgrNmbr"].Value) == paxNum)
                        {
                            FSRs tempFsr = new FSRs()
                            {
                                Id = i,
                                FsrText = fsr.Groups["docInfo"].Value.ToString()
                            };
                            lstFsr.Add(tempFsr);
                            i++;
                        }
                    }
                }
            }
            return lstFsr;
        }

        private List<Miscelaneo> GetMiscelaneos(string input)
        {
            List<Miscelaneo> lstMisc = new List<Miscelaneo>();
            string pMiscInfo = Regx.PMiscInfo;
            //pMiscInfo = @"U-(\w)+X;\w+MIS\s\w+\s\w+;HK(?<Paxs>\d+)\s(?<Date>\w+)\s*;(?<CitiCode>\w+\s*);(?<CityName>\w+\s*);I/(?<ProdId>\d+)/(?<SubProdId>\d+)/(?<ProvID>\d+)/(?<Desc>\w+\-*\w+)/(?<Tarifa>\d+\.*\d*)/(?<Imp1>\d+\.*\d*)/(?<Imp2>\d+\.*\d*)/(?<Imp3>\d+\.*\d*)/(?<FPagoId>\d+)/((?<ruta>\w{3}-\w{3}(-\w{3})*)*)*/((?<Obs>\w+[,.:_-]*(\s*\w+[,.:_-]*)*))*\/*;+(?<PaxPs>\w+)*";
            pMiscInfo = @"U-(\w)+X;\w+MIS\s\w+\s\w+;HK(?<Paxs>\d+)\s(?<Date>\w+)\s*;(?<CitiCode>\w+\s*);(?<CityName>\w+\s*);I/(?<ProdId>\d+)/(?<SubProdId>\d+)/(?<ProvID>\d+)/(?<Desc>\w*[ %,.:_-]*(\s*\w+[ %,.:_-]*)*)/(?<Tarifa>\d+\.*\d*)/(?<Imp1>\d+\.*\d*)/(?<Imp2>\d+\.*\d*)/(?<Imp3>\d+\.*\d*)/(?<FPagoId>\d+)/((?<ruta>\w{3}-\w{3}(-\w{3})*)*)*/((?<Obs>\w+[,.:_-]*(\s*\w+[,.:_-]*)*))*\/*;+(?<PaxPs>\w+)*";
            Regex reg = new Regex(pMiscInfo, RegexOptions.Multiline);
            MatchCollection paxMatches = reg.Matches(input);
            RecordManagement RM = new RecordManagement();

            if (paxMatches.Count > 0)
            {
                int id = 0;

                foreach (Match pax in paxMatches)
                {
                    var paxNum = -1; //Miscelaneo para todos los pasajeos "TODOS"
                    if (pax.Groups["PaxPs"].Value != string.Empty) //Guarda el miscelaneo para el pasajero asignado
                    {
                        paxNum = Convert.ToInt32(pax.Groups["PaxPs"].Value.ToString().Substring(1, 1)) - 1;
                        var idCliente = GetIdCliente(GetRemarks(input));
                        Miscelaneo eMisc = new Miscelaneo();
                        eMisc.Id = id;
                        eMisc.id_Cliente = idCliente;
                        eMisc.id_Producto = Convert.ToInt32(pax.Groups["ProdId"].Value);
                        eMisc.id_SubProducto = Convert.ToInt32(pax.Groups["SubProdId"].Value);
                        eMisc.id_Proveedor = Convert.ToInt32(RM.GetCustomerIDbyMisc(Convert.ToInt32(pax.Groups["ProvID"].Value)));
                        eMisc.Observaciones = pax.Groups["Obs"].Value;
                        eMisc.NroVoucher = pax.Groups["Desc"].Value;
                        eMisc.tarifa = Convert.ToDecimal(pax.Groups["Tarifa"].Value);
                        eMisc.impuesto1 = Convert.ToDecimal(pax.Groups["Imp1"].Value);
                        eMisc.impuesto2 = 0;//,Convert.ToDecimal(pax.Groups["Imp2"].Value);
                        eMisc.impuesto3 = 0;// Convert.ToDecimal(pax.Groups["Imp3"].Value);
                        eMisc.forma_pago = Convert.ToInt32(pax.Groups["FPagoId"].Value);
                        eMisc.ruta = pax.Groups["ruta"].Value;
                        if (Convert.ToInt32(pax.Groups["FPagoId"].Value) == 1)
                            eMisc.tarjeta = GetTarjetaId(idCliente);
                        else
                            eMisc.tarjeta = null;
                        eMisc.PaxFirstName = eRecord.Passengers[paxNum].PassengerName.Split('/')[1];
                        eMisc.PaxLastName = eRecord.Passengers[paxNum].PassengerName.Split('/')[0];
                        eMisc.PaxNumber = Convert.ToInt32(paxNum) + 1;
                        eMisc.PaxType = eRecord.Passengers[paxNum].PassengerType;
                        eMisc.pnr = eRecord.RecordLocator;

                        id += 1;
                        lstMisc.Add(eMisc);
                    }
                    else if (paxNum == -1) //guarda el miscelaneo solamente para el primer pasajero
                    {
                        var idCliente = GetIdCliente(GetRemarks(input));
                        Miscelaneo eMisc = new Miscelaneo();
                        eMisc.Id = id;
                        eMisc.id_Cliente = idCliente;
                        eMisc.id_Producto = Convert.ToInt32(pax.Groups["ProdId"].Value);
                        eMisc.id_SubProducto = Convert.ToInt32(pax.Groups["SubProdId"].Value);
                        eMisc.id_Proveedor = Convert.ToInt32(RM.GetCustomerIDbyMisc(Convert.ToInt32(pax.Groups["ProvID"].Value)));
                        eMisc.Observaciones = pax.Groups["Obs"].Value;
                        eMisc.NroVoucher = pax.Groups["Desc"].Value;
                        eMisc.tarifa = Convert.ToDecimal(pax.Groups["Tarifa"].Value);
                        eMisc.impuesto1 = Convert.ToDecimal(pax.Groups["Imp1"].Value);
                        eMisc.impuesto2 = Convert.ToDecimal(pax.Groups["Imp2"].Value);
                        eMisc.impuesto3 = Convert.ToDecimal(pax.Groups["Imp3"].Value);
                        eMisc.forma_pago = Convert.ToInt32(pax.Groups["FPagoId"].Value);
                        if (Convert.ToInt32(pax.Groups["FPagoId"].Value) == 1)
                            eMisc.tarjeta = GetTarjetaId(idCliente);
                        else
                            eMisc.tarjeta = null;
                        eMisc.PaxFirstName = eRecord.Passengers[0].PassengerName.Split('/')[1];
                        eMisc.PaxLastName = eRecord.Passengers[0].PassengerName.Split('/')[0];
                        eMisc.PaxNumber = eRecord.Passengers[0].PassengerNumber;
                        eMisc.PaxType = eRecord.Passengers[0].PassengerType;
                        eMisc.pnr = eRecord.RecordLocator;

                        foreach (Passenger paxMi in eRecord.Passengers)
                        {
                            eMisc.PaxAdd += paxMi.PassengerName + ';';
                        }

                        id += 1;
                        lstMisc.Add(eMisc);
                    }
                };
            }
            return lstMisc;
        }

        private int GetIdCliente(List<Remark> list)
        {
            string docNum = "";
            int docTypeId = 0;

            foreach (var item in list)
            {
                if (item.RemarkText.StartsWith("RM*NUM/"))
                    docNum = item.RemarkText.Split('/')[1].Trim();
                else if (item.RemarkText.StartsWith("RM*TIPODOC/"))
                    docTypeId = GetTypeIdByName(item.RemarkText.Split('/')[1].Trim());
            }
            return GetIdClienteByDocument(docNum, docTypeId);
        }

        private int GetIdClienteByDocument(string docNum, int docTypeId)
        {
            return rm.GetIdClientebyDocument(docNum, docTypeId);
        }

        private int GetTypeIdByName(string name)
        {
            return rm.GetDocumentTypeIdByName(name);
        }

        private int GetTarjetaId(int idcliente)
        {
            return rm.GetTarjetaDummyIdMiscelaneos(idcliente);
        }

        private string GetRefound(string input)
        {
            string refound = string.Empty;
            //string pRFound = @"\n(?<refoundinfo>FE(?<refound>[A-Z0-9\/ ]+))";
            string pRFound = Regx.PRFound;
            Regex reg = new Regex(pRFound, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
                refound = match.Groups["refound"].Value;

            return refound;
        }

        private string ValidatePaxType(string input)
        {
            string paxType = "ADT";
            //string pPaxType = @"(?<paxType>(CHD|INF)(\s?(?<infLastName>(\w+(\s\w+)*)?)\/(?<infName>(\w+(\s\w+)*)?)\/?(?<infBirthday>\d{2}[A-Z]{3}\d{2})?)?)";
            string pPaxType = Regx.PPaxType;
            Regex reg = new Regex(pPaxType, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
                paxType = match.Groups["paxType"].Value;

            return paxType;
        }

        private string GetFrequentFlyer(string input)
        {
            string fFlyer = string.Empty;
            //string pFrequentFlyer = @"^FQV\s(?<aircde>\w{2,3}\s+?)(FQTV(?<prior>\d{1})-(?<fqtvnbr>\w+);?(?<paxAsso>P(?<paxnbr>\d{1}))?)";
            string pFrequentFlyer = Regx.PFrequentFlyer;
            Regex reg = new Regex(pFrequentFlyer, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
                fFlyer = match.Groups["fqtvnbr"].Value;

            return fFlyer;
        }

        //private string GetTourCode(string input)
        //{
        //    //string pTourCode = @"\n(?<tourcodeinfo>FT(?<tourcode>\w+))";
        //    string pTourCode = Regx.PTourCode;
        //    Regex reg = new Regex(pTourCode, RegexOptions.Multiline);
        //    string tourCode = string.Empty;
        //    Match match = reg.Match(input);

        //    if (match.Success)
        //        tourCode = match.Groups["tourcode"].Value;

        //    return tourCode;
        //}
        private string GetTourCode(string input)
        {
            //string pTourCode = @"\n(?<tourcodeinfo>FT(?<tourcode>\w+))";
            //string pTourCode = Regx.PTourCode;

            string pTourCode = @"^FT.F.(?<tourcode>[a-zA-Z0-9]*)";
            Regex reg = new Regex(pTourCode, RegexOptions.Multiline);
            string tourCode = string.Empty;
            Match match = reg.Match(input);

            if (match.Success)
                tourCode = match.Groups["tourcode"].Value;

            if (String.IsNullOrEmpty(tourCode))
            {

                pTourCode = @"^FT\s.(?<tourcode>[a-zA-Z0-9]*)";
                reg = new Regex(pTourCode, RegexOptions.Multiline);
                match = reg.Match(input);

                if (match.Success)
                    tourCode = match.Groups["tourcode"].Value;
            }

            return tourCode;
        }

        private string GetCommision(string input)
        {
            //string pComission = @"(?<comm>\nFM\*(?<ind>[A-Z]{1}\*)?(?<comamt>\d+([.,]\d{2})?)?)";
            string pComission = Regx.PComission;
            string commisionValue = "0";
            Regex reg = new Regex(pComission, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
                commisionValue = match.Groups["comamt"].Value;

            return commisionValue;
        }

        private List<Ticket> GetAncillaries(string input)
        {
            string pattern = @"^EMD(?:[^;]+;){5}[A-Za-z](?<id>[^;]+);(?:[^;]*;){4}(?<departureCity>[^;]*);(?<arrivalCity>[^;]*);(?:[^;]*;){16}(?<baseFareCurrency>[A-Za-z]+)\s+(?<baseFare>[0-9]+);(?:[^;]*;){2}(?<totalFareCurrency>[A-Za-z]+)\s+(?<totalFare>[0-9]+);;(?<data>[^;]*;){103}[A-Za-z](?<passengerId>[0-9])";
            Regex regex = new Regex(pattern, RegexOptions.Multiline);
            MatchCollection matches = regex.Matches(input);
            var ancillaries = new List<Ticket>();

            foreach (Match match in matches)
            {
                var ancillaryData = this.GetEmdTicketNumber(input, match.Groups["id"].Value);
                string departureCity = match.Groups["departureCity"].Value;
                string arrivalCity = match.Groups["arrivalCity"].Value;
                var itinerario = this.GetAncillaryItineraries(departureCity, arrivalCity, input);

                var ancillary = new Ticket
                {
                    Id = int.Parse(match.Groups["id"].Value),
                    Fares = new List<Fare>
                    {
                        new Fare
                        {
                            BaseFare = decimal.Parse(match.Groups["baseFare"].Value),
                            CurrencyTypeCode = match.Groups["baseFareCurrency"].Value,
                            Total = decimal.Parse(match.Groups["totalFare"].Value),
                            CurrencyCodeTotal = match.Groups["totalFare"].Value,
                            Taxes = this.GetEmdTaxes(match.Groups["data"].Captures)
                        }
                    },
                    PassengerId = int.Parse(match.Groups["passengerId"].Value),
                    TicketNumber = ancillaryData.TicketNumber,
                    NumericAirline = ancillaryData.IataCode,
                    Itinerarios = itinerario,
                    TktType = itinerario[0].IsInternacional ? "I" : "N",
                    Payment = GetEmdPayment(input, match.Groups["id"].Value, decimal.Parse(match.Groups["totalFare"].Value))
                };

                ancillaries.Add(ancillary);
            }

            return ancillaries;
        }

        private Payments GetEmdPayment(string input, string ticketId, decimal totalFare)
        {
            string pattern = @"^MFP(?<data>[^;]*);;;D(?<ticketId>[0-9])";
            Regex regex = new Regex(pattern, RegexOptions.Multiline);
            MatchCollection matches = regex.Matches(input);
            var payment = new Payments();

            foreach (Match match in matches)
            {
                if( match.Groups["ticketId"].Value == ticketId)
                {
                    string paymentType = match.Groups["data"].Value.Substring(0, 4);
                    int paymentTypeId = paymentType == "CASH" ? (int)fopType.CASH : (int)fopType.CC;
                    payment.PaymentTypeId = paymentTypeId;                    

                    if (paymentTypeId == (int)fopType.CC)
                    {
                        this.SetCreditCardInfo(payment, match.Groups["data"].Value);
                        this.SetFranchiseId(payment, paymentType.Substring(2));
                        payment.Franchise = paymentType.Substring(2);
                    }

                    payment.Value = totalFare;
                }
            }

            return payment;
        }

        private void SetFranchiseId(Payments payment, string franchise)
        {            
            switch (franchise)
            {
                case "CA":
                    payment.FranchiseId = 1;
                    break;
                case "VI":
                    payment.FranchiseId = 2;
                    break;
                case "AX":
                    payment.FranchiseId = 3;
                    break;
                case "DC":
                    payment.FranchiseId = 5;
                    break;
                case "BI":
                    payment.FranchiseId = 6;
                    break;
                case "TP":
                    payment.FranchiseId = 8;
                    break;
            }
        }

        private void SetCreditCardInfo(Payments payment, string creditCardData)
        {
            string pattern = @"^[A-Za-z]+(?<number>[^;]*)/(?<expirationDate>[0-9]+)/+[A-Za-z](?<approvalCode>[0-9]+)";
            Regex regex = new Regex(pattern);
            Match match = regex.Match(creditCardData);

            payment.CardNumber = match.Groups["number"].Value.Substring(0,16);
            payment.ExpirationDate = $"01/{match.Groups["expirationDate"].Value.Substring(0,2)}/{match.Groups["expirationDate"].Value.Substring(2)}";
            payment.ApprovalNumber = match.Groups["approvalCode"].Value;
        }

        private List<Tax> GetEmdTaxes(CaptureCollection captures)
        {
            var taxes = new List<Tax>();

            foreach (Capture capture in captures)
            {
                if (capture.Value.StartsWith("T"))
                {
                    string pattern = @"^T-\s(?<currencyCode>[A-Za-z0-9]+)\s+(?<amount>[0-9]+)(?<code>[A-Za-z]+)";
                    Match match = Regex.Match(capture.Value, pattern);

                    taxes.Add(new Tax
                    {
                        CurrencyCode = match.Groups["currencyCode"].Value,
                        TaxAmount = decimal.Parse(match.Groups["amount"].Value),
                        TaxCode = match.Groups["code"].Value
                    });
                }
            }

            return taxes;
        }

        private Ancillary GetEmdTicketNumber(string input, string emdId)
        {
            string pattern = @"^TMCD(?<iataCode>[0-9]+)-(?<ticketNumber>[0-9]+);;[A-Za-z](?<id>[0-9]+)";
            Regex regex = new Regex(pattern, RegexOptions.Multiline);
            MatchCollection matches = regex.Matches(input);
            Ancillary ancillary = new Ancillary();

            foreach (Match match in matches)
            {
                var ticketId = match.Groups["id"].Value;

                if (ticketId == emdId)
                {
                    ancillary.TicketNumber = match.Groups["ticketNumber"].Value;
                    ancillary.IataCode = match.Groups["iataCode"].Value;
                }
            }

            return ancillary;
        }

        private List<Itinerario> GetAncillaryItineraries( string departureCity, string arrivalCity, string input)
        {
            string patternA = @"^U-(?:[^;]*;)\d\d\d[A-Za-z](?<departureCity>[^;]+);(?:[^;]*;){1}(?<arrivalCity>[^;]+);(?:[^;]*;){1}(?<itinerary>[^;]+);(?:[^;]*;){16}(?<departureCountry>[^;]+);(?<arrivalCountry>[^;]+);";
            string patternB = @"^H-(?:[^;]*;)\d\d\d[A-Za-z](?<departureCity>[^;]+);(?:[^;]*;){1}(?<arrivalCity>[^;]+);(?:[^;]*;){1}(?<itinerary>[^;]*(?<!\bVOID\b));(?:[^;]*;){14}(?<departureCountry>[^;]+);(?<arrivalCountry>[^;]+);";
            string pattern = eRecord.AirSegments.Count > 0 ? patternB : patternA;
            Regex regex = new Regex(pattern, RegexOptions.Multiline);
            MatchCollection matches = regex.Matches(input);
            var itinerary = new Itinerario();

            foreach (Match match in matches)
            {
                string departureCityCode = match.Groups["departureCity"].Value;
                string arrivalCityCode = match.Groups["arrivalCity"].Value;
                var departureDate = DateUtils.GetDateFromCentralSystemDateDDMMMandTimeHHmm(match.Groups["itinerary"].Value.Substring(29).Trim(), match.Groups["itinerary"].Value.Substring(20, 4).Trim(), eRecord.DateCreation, 0);
               
                if (departureCityCode == departureCity && arrivalCityCode == arrivalCity)
                {
                    itinerary.Clases = this.GetServiceClassesFromEmd(match.Groups["itinerary"].Value);
                    itinerary.FechaPrimerVuelo = departureDate.ToShortDateString();
                    itinerary.HoraPrimerVuelo = departureDate.ToShortTimeString();
                    itinerary.Itinerary = $"{departureCity} {arrivalCity}";
                    itinerary.FlightNumbers = new List<string> { match.Groups["itinerary"].Value.Substring(3, 7).Trim() };
                    itinerary.IsInternacional = match.Groups["departureCountry"].Value != "CO" || match.Groups["arrivalCountry"].Value != "CO";                    
                }

                else if (string.IsNullOrEmpty(departureCity) || string.IsNullOrEmpty(arrivalCity))
                {
                    itinerary.Clases = this.GetServiceClassesFromEmd(match.Groups["itinerary"].Value);
                    itinerary.FechaPrimerVuelo = departureDate.ToShortDateString();
                    itinerary.HoraPrimerVuelo = departureDate.ToShortTimeString();
                    itinerary.Itinerary = $"{departureCityCode} {arrivalCityCode}";
                    itinerary.FlightNumbers = new List<string> { match.Groups["itinerary"].Value.Substring(3, 7).Trim() };
                    itinerary.IsInternacional = match.Groups["departureCountry"].Value != "CO" || match.Groups["arrivalCountry"].Value != "CO";

                    return new List<Itinerario> { itinerary };
                }                
            }

            return new List<Itinerario> { itinerary };
        }

        private string GetServiceClassesFromEmd(string serviceClasses)
        {
            var classesFormated = serviceClasses.Replace(" ", "");
            return $"{classesFormated[6]} {classesFormated[7]}";
        }

        private List<Ticket> GetTickets(string input)
        {
            List<AmadeusLATAM.MBO.AutomatedDocuments.Entities.Ticket> lstTickets = new List<Ticket>();
            Itinerario eItinerario = new Itinerario();
            //string pTicket = @"\nT-(?<tkttype>[A|T|E|K|U|P|\s|H|C|V|O])(?<tkt>(?<numair>\d{3})-(?<tktnbr>(\d{10}))(-?(?<digit>\d{2}))?(?<free>\/\w+)?)";
            string pTicket = Regx.PTicket;
            Regex reg = new Regex(pTicket, RegexOptions.Multiline);
            MatchCollection ticketMatch = reg.Matches(input);

            if (ticketMatch.Count > 0)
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
                            itinerario += ciudadOrigen + " " + ciudadDestino + " ";
                        else
                            itinerario += ciudadDestino + " ";

                        ciudadTemp = ciudadDestino;
                    });
                    if (eRecord.AirSegments.Count > 0)
                    {
                        eItinerario.Clases = clases;
                        eItinerario.FechaPrimerVuelo = eRecord.AirSegments[0].DepartureDate.ToShortDateString();
                        eItinerario.HoraPrimerVuelo = eRecord.AirSegments[0].DepartureTime.ToShortTimeString();
                        eItinerario.Itinerary = itinerario;
                        eItinerario.FechaUltimoVuelo = eRecord.AirSegments[i - 1].DepartureDate.ToShortDateString();
                        eItinerario.HoraUltimoVuelo = eRecord.AirSegments[i - 1].ArrivalTime.ToShortTimeString();
                    }
                    else if (eRecord.AirSegments.Count == 0)
                    {
                        eItinerario.Clases = string.Empty;
                        eItinerario.FechaPrimerVuelo = "1900/01/01";
                        eItinerario.HoraPrimerVuelo = "00:00:00";
                        eItinerario.Itinerary = string.Empty;
                        eItinerario.FechaUltimoVuelo = "1900/01/01";
                        eItinerario.HoraUltimoVuelo = "00:00:00";
                    }
                }

                foreach (Match item in ticketMatch)
                {
                    Ticket eTicket = new Ticket();
                    eTicket.Emmision = !isVoid;
                    eTicket.Fares = GetFaresAndTaxes(input);
                    eTicket.TicketNumber = item.Groups["tktnbr"].Value;
                    eTicket.ConjutiveTicketNumber = !string.IsNullOrEmpty(item.Groups["digit"].Value.Trim()) ? true : false;
                    eTicket.TktType = GetTicketType(input); //item.Groups["tkttype"].Value;
                    eTicket.NumericAirline = item.Groups["numair"].Value;

                    eTicket.Itinerarios = new List<Itinerario>();
                    eTicket.Itinerarios.Add(eItinerario);
                    lstTickets.Add(eTicket);
                }
            }
            return lstTickets;
        }

        private string GetTicketType(string input)
        {
            string tktType = "N";
            //string pItiInfo = @"(?<itiInfo>\nG-(?<intind>(X\/S|X|\s|S)+);(?<saleind>(SITI|SOTO|SOTI|SITO))?;(?<orgdest>(?<org>\w{3})(?<dest>\w{3}))?;(?<domiso>\w{2})?)";
            string pItiInfo = Regx.PItiInfo;
            Regex reg = new Regex(pItiInfo, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
            {
                switch (match.Groups["intind"].Value.Trim())
                {
                    case "X":
                    case "X/S":
                        tktType = "I";
                        break;
                    default:

                        if (CurrencyTypeCode != "COP" && CurrencyTypeCode != "")
                            tktType = "I";
                        break;
                }
            }
            return tktType;
        }

        private List<Payment> GetPayments(string input)
        {
            List<Payment> lstPayments = new List<Payment>();
            //string pFOPSimple = @"\nFP(?<fop>(?<fopcash>CASH)?(?<fopCC>\+?CC((?<frach>\w{2})(?<trjtnbr>\d{14,16})\/(?<exp>\d{4})\/(?<amtinfo>(?<crrtype>[A-Z]{3})(?<amt>\d+(\.\d+)?)\/)?(?<aprnbr>\w+))?)?)";
            string pFOPSimple = Regx.PFOPSimple;
            string pFOPSimpleNT = Regx.PFOPSimpleNT;
            Regex reg;
            if (eRecord.AirOptionNumber == "NT")
            {
                reg = new Regex(pFOPSimpleNT, RegexOptions.Multiline);
            }
            else
            {
                reg = new Regex(pFOPSimple, RegexOptions.Multiline);
            }

            Match match = reg.Match(input);


            if (match.Success)
            {
                if (!string.IsNullOrWhiteSpace(match.Groups["fop"].Value))
                {
                    int fopTypeId = 0;
                    if (!string.IsNullOrWhiteSpace(match.Groups["fopcash"].Value) && !string.IsNullOrWhiteSpace(match.Groups["fopCC"].Value))
                        fopTypeId = (int)fopType.COMBINADO;
                    if (!string.IsNullOrWhiteSpace(match.Groups["fopcash"].Value) && string.IsNullOrWhiteSpace(match.Groups["fopCC"].Value))
                        fopTypeId = (int)fopType.CASH;
                    if (string.IsNullOrWhiteSpace(match.Groups["fopcash"].Value) && !string.IsNullOrWhiteSpace(match.Groups["fopCC"].Value))
                        fopTypeId = (int)fopType.CC;

                    if (fopTypeId == 3)
                    {
                        string strdec = match.Groups["fop"].Value.ToString().Split('+')[1].Split('/')[2].Substring(3);
                        Payment ePayment = new Payment
                        {
                            ApprovalNumber = match.Groups["aprnbr"].Value,
                            CardNumber = match.Groups["trjtnbr"].Value,
                            ExpirationDate = match.Groups["exp"].Value,
                            Franchise = match.Groups["frach"].Value,
                            Payments = strdec,
                            PaymentTypeId = 1,
                        };

                        lstPayments.Add(ePayment);

                        Payment ePayment1 = new Payment
                        {
                            ApprovalNumber = match.Groups["aprnbr"].Value,
                            CardNumber = match.Groups["trjtnbr"].Value,
                            ExpirationDate = match.Groups["exp"].Value,
                            Franchise = match.Groups["frach"].Value,
                            Payments = "",
                            PaymentTypeId = 2
                        };

                        lstPayments.Add(ePayment1);
                    }
                    else
                    {
                        Payment ePayment = new Payment
                        {
                            ApprovalNumber = match.Groups["aprnbr"].Value,
                            CardNumber = match.Groups["trjtnbr"].Value,
                            ExpirationDate = match.Groups["exp"].Value,
                            Franchise = match.Groups["frach"].Value,
                            Payments = match.Groups["fop"].Value,
                            PaymentTypeId = fopTypeId
                        };

                        lstPayments.Add(ePayment);
                    }
                }
                else
                {
                    //string pFOPExchange = @"\n(?<fopEx>FPO\/\w*\+?\w*?\+\/((?<fopcashEx>(CASH))?((?<fopCCEx>\+?CC((?<frach>\w{2})(?<trjtnbr>\d{14,16})\/(?<exp>\d{4})\/(?<amtinfo>(?<crrtype>[A-Z]{3})(?<amt>\d+(\.\d+)?))\/?(?<aprnbr>\w+))))?))";
                    //string pFOPExchange = @"\n(?<fopEx>FPO\/\w*\+?\w*?((\+?\/?)((?<fopcashEx>(CASH))?((?<fopCCEx>\+?CC((?<frach>\w{2})(?<trjtnbr>\d{14,16})\/(?<exp>\d{4})\/(?<amtinfo>(?<crrtype>[A-Z]{3})(?<amt>\d+(\.\d+)?))\/?(?<aprnbr>\w+))))?)))";
                    //string pFOPExchange = @"\n(?<fopEx>FPO\/\w*\+?\w*?((\+?\/?)((?<fopcashEx>(CASH))?((?<fopCCEx>\+?CC((?<frach>\w{2})(?<trjtnbr>\d{14,16})\/(?<exp>\d{4})\/(?<amtinfo>(?<crrtype>[A-Z]{3})(?<amt>\d+(\.\d+)?))\/?(?<aprnbr>\w+))))?)))";
                    string pFOPExchange = Regx.PFOPExchange;
                    //string pFOPExchange = @"\n(?<fopEx>FPO\/\w*\+?\w*?\+\/(?<fop>(?<fopcashEx>CASH)?(?<fopCCEx>\+?CC((?<frach>\w{2})(?<trjtnbr>\d{14,16})\/(?<exp>\d{4})\/(?<amtinfo>(?<crrtype>[A-Z]{3})(?<amt>\d+(\.\d+)?)\/)?(?<aprnbr>\w+))?)?))"; 

                    Regex regEx = new Regex(pFOPExchange, RegexOptions.Multiline);
                    Match matchEx = regEx.Match(input);
                    if (matchEx.Success)
                    {
                        int fopTypeId = 0;
                        if (!string.IsNullOrWhiteSpace(matchEx.Groups["fopcashEx"].Value) && !string.IsNullOrWhiteSpace(matchEx.Groups["fopCCEx"].Value))
                            fopTypeId = (int)fopType.COMBINADO;
                        if (!string.IsNullOrWhiteSpace(matchEx.Groups["fopcashEx"].Value) && string.IsNullOrWhiteSpace(match.Groups["fopCCEx"].Value))
                            fopTypeId = (int)fopType.CASH;
                        if (!string.IsNullOrWhiteSpace(matchEx.Groups["fopCCEx"].Value) && string.IsNullOrWhiteSpace(match.Groups["fopcashEx"].Value))
                            fopTypeId = (int)fopType.CC;

                        Payment ePayment = new Payment
                        {
                            ApprovalNumber = matchEx.Groups["aprnbr"].Value,
                            CardNumber = matchEx.Groups["trjtnbr"].Value,
                            ExpirationDate = matchEx.Groups["exp"].Value,
                            Franchise = matchEx.Groups["frach"].Value,
                            Payments = matchEx.Value,
                            PaymentTypeId = fopTypeId
                        };

                        lstPayments.Add(ePayment);
                    }
                }
            }
            return lstPayments;
        }

        private string GetExchange(string input)
        {
            //string pExchange = @"\n(?<Exchinfo>FO(?<fopExch>[0-9\/]+[A-Z0-9-\/]+))";
            string pExchange = Regx.PExchange;
            string exchange = string.Empty;
            Regex reg = new Regex(pExchange, RegexOptions.Multiline);
            Match match = reg.Match(input);

            if (match.Success)
                exchange = match.Groups["fopExch"].Value;

            return exchange;
        }

        private List<Remark> GetRemarks(string input)
        {
            //string pRemarks = @"(?<rmk>(^R(M|IR))\s?\*?(?<rmkText>\w+.+)?\s)";
            string pRemarks = Regx.PRemarks;
            Regex reg = new Regex(pRemarks, RegexOptions.Multiline);
            List<Remark> lstRemarks = new List<Remark>();
            MatchCollection matches = reg.Matches(input);

            if (matches.Count > 0)
            {


                foreach (Match item in matches)
                {
                    Remark eRemark = new Remark();
                    String[] Value = item.Groups["rmk"].Value.Split(';');
                    eRemark.RemarkText = Value[0];
                    lstRemarks.Add(eRemark);
                }
            }
            else
            {
                string[] remakes = null;

                remakes = input.Split(new string[] { "RM*" }, StringSplitOptions.None);//.Where(x => !x.Contains("VENDEDOR")).ToArray();

                for (int i = 1; i < remakes.Length; i++)
                {
                    Remark eRemark = new Remark();
                    eRemark.RemarkText = "RM*" + remakes[i];
                    lstRemarks.Add(eRemark);
                }
            }
            try
            {
                rm = new RecordManagement();
                rm.BeginTrans();
                rm.InsertLogRemarksDocumentador("", input);
                rm.CommitTrans();
            }
            catch (Exception)
            {
                throw new Exception("Error al insertar Log de Remarks!");
            }

            return lstRemarks;
        }

        private List<Riz> GetRiz(string input, int paxNumber)
        {
            string pRiz = Regx.prizes;
            Regex reg = new Regex(pRiz, RegexOptions.Multiline);
            List<Riz> lstRiz = new List<Riz>();
            MatchCollection matches = reg.Matches(input);

            if (matches.Count > 0)
            {
                foreach (Match item in matches)
                {
                    Riz eRiz = new Riz();
                    eRiz.RizText = item.Groups["riz"].Value;
                    lstRiz.Add(eRiz);
                }
            }
            return lstRiz;
        }

        private string GetIdentificationNumber(string input, int paxNmber)
        {
            string identification = string.Empty;
            if (!input.Contains("FSR/"))
            {
                //string pFOID = @"(?<foicde>FOI\s(?<aircde>(\w{2}\s|\w{3}))\s(FOID-(?<id>\w+)))";
                string pFOID = Regx.PFOID;
                Regex reg = new Regex(pFOID, RegexOptions.Multiline);
                Match match = reg.Match(input);

                if (match.Success)
                    identification = match.Groups["id"].Value;

                return identification;
            }
            else
            {

                string pIdFSR = @"FSR/(?<docInfo>\w+)(;P(?<PsgrNmbr>\d{1}))*";
                Regex reg = new Regex(pIdFSR, RegexOptions.Multiline);
                Match match = reg.Match(input);

                if (match.Success)
                {
                    foreach (var match1 in reg.Matches(input))
                    {
                        if (match1.ToString().Contains(";P" + paxNmber.ToString()))
                            identification = match1.ToString().Remove(0, 4).Split(';')[0];
                    }
                }

                return identification;
            }
        }

        private List<Seat> GetSeats(string input, List<AirSegment> lstSegments)
        {
            List<Seat> lstSeats = new List<Seat>();
            //string pSeatAndPax = @"(?<seatline>^S-(?<psgnbr>\d{2})\/(?<seats>.*))";
            string pSeatAndPax = Regx.PSeatAndPax;
            Regex regSeatPax = new Regex(pSeatAndPax, RegexOptions.Multiline);
            MatchCollection matchSeats = regSeatPax.Matches(input);
            string[] arrSeats;

            if (matchSeats.Count > 0)
            {
                foreach (Match item in matchSeats)
                {
                    arrSeats = item.Groups["seats"].Value.Split(';').ToArray();
                    int control = 0;

                    foreach (string arr in arrSeats)
                    {
                        if (lstSegments.Count < control)
                        {
                            Seat eSeat = new Seat
                            {
                                PassengerId = int.Parse(item.Groups["psgnbr"].Value),
                                AirSegmentId = lstSegments[control].SegmentNumber,
                                SeatValue = arr.Replace('/', ' ').Trim()
                            };

                            lstSeats.Add(eSeat);
                            control += 1;
                            break;
                        }
                    }
                }
            }
            return lstSeats;
        }

        /// <summary>
        /// Metodo para obtener elementos de la reserva
        /// </summary>
        private void LoadRecord()
        {
            //string pSegmentFare = @"^N-(?<currtyp>[A-Z]{3})(?<fareseg>(?<base>\d+(\.\d+)?);?(?<othamt>\d+(\.\d+)?)?;?)";
            //string pTerminalRQ = @"(?<netId>(\w{2})(?<addrtkt>\d{8}))";
            //string pRecordLocatorCias = @"(?<cia>\w{2}\s?)(?<rlocCia>\w{6})";
            string pSegmentFare = Regx.PSegmentFare;
            string pTerminalRQ = Regx.PTerminalRQ;
            string pRecordLocatorCias = Regx.PRecordLocatorCias;
        }
    }
}
