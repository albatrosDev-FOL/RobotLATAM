using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class AirSegment
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _segmentNumber;

        public int SegmentNumber
        {
            get { return _segmentNumber; }
            set { _segmentNumber = value; }
        }

        private string _stopOver;

        public string StopOver
        {
            get { return _stopOver; }
            set { _stopOver = value; }
        }

        private string _originAirportCode;

        public string OriginAirportCode
        {
            get { return _originAirportCode; }
            set { _originAirportCode = value; }
        }

        private string _originCityName;

        public string OriginCityName
        {
            get { return _originCityName; }
            set { _originCityName = value; }
        }

        private string _destinationAirportCode;

        public string DestinationAirportCode
        {
            get { return _destinationAirportCode; }
            set { _destinationAirportCode = value; }
        }

        private string _destinationCityName;

        public string DestinationCityName
        {
            get { return _destinationCityName; }
            set { _destinationCityName = value; }
        }

        private string _airlineCode;

        public string AirlineCode
        {
            get { return _airlineCode; }
            set { _airlineCode = value; }
        }

        private string _flightNumber;

        public string FlightNumber
        {
            get { return _flightNumber; }
            set { _flightNumber = value; }
        }

        private string _classService;

        public string ClassService
        {
            get { return _classService; }
            set { _classService = value; }
        }

        private DateTime _departureDate;

        public DateTime DepartureDate
        {
            get { return _departureDate; }
            set { _departureDate = value; }
        }

        private DateTime _departureTime;

        public DateTime DepartureTime
        {
            get { return _departureTime; }
            set { _departureTime = value; }
        }

        private DateTime _arrivalDate;

        public DateTime ArrivalDate
        {
            get { return _arrivalDate; }
            set { _arrivalDate = value; }
        }

        private DateTime _arrivalTime;

        public DateTime ArrivalTime
        {
            get { return _arrivalTime; }
            set { _arrivalTime = value; }
        }

        private string _numberOfStop;

        public string NumberOfStop
        {
            get { return _numberOfStop; }
            set { _numberOfStop = value; }
        }

        private string _flightDuration;

        public string FlightDuration
        {
            get { return _flightDuration; }
            set { _flightDuration = value; }
        }

        private string _recordAirline;

        public string RecordAirline
        {
            get { return _recordAirline; }
            set { _recordAirline = value; }
        }

        private int _sortRow;

        public int SortRow
        {
            get { return _sortRow; }
            set { _sortRow = value; }
        }

        private string _fareBasis;

        public string FareBasis
        {
            get { return _fareBasis; }
            set { _fareBasis = value; }
        }

        private string _status;

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        private decimal _ticketedPointMileage;

        public decimal TicketedPointMileage
        {
            get { return _ticketedPointMileage; }
            set { _ticketedPointMileage = value; }
        }

        private string _ticketDesignator;

        public string TicketDesignator
        {
            get { return _ticketDesignator; }
            set { _ticketDesignator = value; }
        }

        private string _mealCode;

        public string MealCode
        {
            get { return _mealCode; }
            set { _mealCode = value; }
        }

        private string _StopoverIndicator;

        public string StopoverIndicator
        {
            get { return _StopoverIndicator; }
            set { _StopoverIndicator = value; }
        }

        private string _equipment;

        public string Equipment
        {
            get { return _equipment; }
            set { _equipment = value; }
        }

        private string _seat;

        public string Seat
        {
            get { return _seat; }
            set { _seat = value; }
        }

        private string _checkInTerminal;

        public string CheckInTerminal
        {
            get { return _checkInTerminal; }
            set { _checkInTerminal = value; }
        }

        private string _departureYear;

        public string DepartureYear
        {
            get { return _departureYear; }
            set { _departureYear = value; }
        }
    }
}
