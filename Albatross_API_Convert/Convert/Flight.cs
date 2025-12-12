using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Flight
    {
        private string _DepartureAirport;
        private string _DepartureTerminalName;
        private string _DepartureTerminalType;
        private string _ArrivalAirport;
        private string _ArrivalTerminalType;
        private DateTime _DepartureDate;
        private DateTime _ArrivalDate;
        private DateTime _GMTDepartureDataTime;
        private DateTime _GMTArrivalDataTime;
        private string _AirlineCode;
        private string _AirlineName;
        private string _BaggageRestrictions;
        private bool _HandBaggage;
        private string _ClassOfService;
        private string _OpAirlineCode;
        private string _OpAirlineName;
        private string _Number;
        private string _Cabin;
        private string _CabinDescription;
        private string _FlightTimeInternal;
        private string _Equipment;
        private int _NumberOfStops;
        private string _TechnicalStopTime;
        private string _FareBasis;
        private string _FareFamilies;
        private string _FareFamiliesCodes;
        private string _AirlineConfirmationCode;
        private bool _IsFlown;

        public string DepartureAirport { get => _DepartureAirport; set => _DepartureAirport = value; }
        public string DepartureTerminalName { get => _DepartureTerminalName; set => _DepartureTerminalName = value; }
        public string DepartureTerminalType { get => _DepartureTerminalType; set => _DepartureTerminalType = value; }
        public string ArrivalAirport { get => _ArrivalAirport; set => _ArrivalAirport = value; }
        public string ArrivalTerminalType { get => _ArrivalTerminalType; set => _ArrivalTerminalType = value; }
        public DateTime DepartureDate { get => _DepartureDate; set => _DepartureDate = value; }
        public DateTime ArrivalDate { get => _ArrivalDate; set => _ArrivalDate = value; }
        public DateTime GMTDepartureDataTime { get => _GMTDepartureDataTime; set => _GMTDepartureDataTime = value; }
        public DateTime GMTArrivalDataTime { get => _GMTArrivalDataTime; set => _GMTArrivalDataTime = value; }
        //public string AirlineCode { get => _AirlineCode; set => _AirlineCode = value; }
        public string AirlineName { get => _AirlineName; set => _AirlineName = value; }
        public string BaggageRestrictions { get => _BaggageRestrictions; set => _BaggageRestrictions = value; }
        public bool HandBaggage { get => _HandBaggage; set => _HandBaggage = value; }
        public string ClassOfService { get => _ClassOfService; set => _ClassOfService = value; }
        public string OpAirlineCode { get => _OpAirlineCode; set => _OpAirlineCode = value; }
        public string OpAirlineName { get => _OpAirlineName; set => _OpAirlineName = value; }
        public string Number { get => _Number; set => _Number = value; }
        public string Cabin { get => _Cabin; set => _Cabin = value; }
        public string CabinDescription { get => _CabinDescription; set => _CabinDescription = value; }
        public string FlightTimeInternal { get => _FlightTimeInternal; set => _FlightTimeInternal = value; }
        public string Equipment { get => _Equipment; set => _Equipment = value; }
        public int NumberOfStops { get => _NumberOfStops; set => _NumberOfStops = value; }
        public string TechnicalStopTime { get => _TechnicalStopTime; set => _TechnicalStopTime = value; }
        public string FareBasis { get => _FareBasis; set => _FareBasis = value; }
        public string FareFamilies { get => _FareFamilies; set => _FareFamilies = value; }
        public string FareFamiliesCodes { get => _FareFamiliesCodes; set => _FareFamiliesCodes = value; }
        public string AirlineConfirmationCode { get => _AirlineConfirmationCode; set => _AirlineConfirmationCode = value; }
        public bool IsFlown { get => _IsFlown; set => _IsFlown = value; }
    }
}
