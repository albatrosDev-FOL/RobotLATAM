using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public class Itinerary
    {
        private int _Id;
        private int _AirClassId;
        private DateTime _DepartureDate;
            private DateTime _ArrivalDate;
            private string _FlightNumber;
            private int _FiledetailId;
            private string _DepartureAirportIATACode;
            private string _ArrivalAirportIATACode;
            private Boolean _Refund;
            private int _Element;
            private string _AirClassDesc;

        public int Id { get => _Id; set => _Id = value; }
        public int AirClassId { get => _AirClassId; set => _AirClassId = value; }
        public DateTime DepartureDate { get => _DepartureDate; set => _DepartureDate = value; }
        public DateTime ArrivalDate { get => _ArrivalDate; set => _ArrivalDate = value; }
        public string FlightNumber { get => _FlightNumber; set => _FlightNumber = value; }
        public int FiledetailId { get => _FiledetailId; set => _FiledetailId = value; }
        public string DepartureAirportIATACode { get => _DepartureAirportIATACode; set => _DepartureAirportIATACode = value; }
        public string ArrivalAirportIATACode { get => _ArrivalAirportIATACode; set => _ArrivalAirportIATACode = value; }
        public bool Refund { get => _Refund; set => _Refund = value; }
        public int Element { get => _Element; set => _Element = value; }
        public string AirClassDesc { get => _AirClassDesc; set => _AirClassDesc = value; }
    }
}
