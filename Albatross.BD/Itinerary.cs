using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross.BD
{
    public class Itinerary
    {
        private int _AirClassiD;
        private DateTime _DepartureDate;
        private DateTime _ArrivalDate;
        private string _FlightNumber;
        private int _DetailFileId;
        private string _DepartureAirportIataCode;
        private string _ArrivalAirportIataCode;
        private int _Refund;
        private string _AirClass;

        public int AirClassiD { get => _AirClassiD; set => _AirClassiD = value; }
        public DateTime DepartureDate { get => _DepartureDate; set => _DepartureDate = value; }
        public DateTime ArrivalDate { get => _ArrivalDate; set => _ArrivalDate = value; }
        public string FlightNumber { get => _FlightNumber; set => _FlightNumber = value; }
        public int DetailFileId { get => _DetailFileId; set => _DetailFileId = value; }
        public string DepartureAirportIataCode { get => _DepartureAirportIataCode; set => _DepartureAirportIataCode = value; }
        public string ArrivalAirportIataCode { get => _ArrivalAirportIataCode; set => _ArrivalAirportIataCode = value; }
        public int Refund { get => _Refund; set => _Refund = value; }
        public string AirClass { get => _AirClass; set => _AirClass = value; }
    }
}
