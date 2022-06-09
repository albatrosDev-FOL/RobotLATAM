using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Record
    {
        public bool isOnline { get; set; }
        public bool isXmlAir { get; set; }
        public bool CreateCustomer { get; set; }

        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _numFiles;
        public int NumFiles
        {
            get { return _numFiles; }
            set { _numFiles = value; }
        }

        private int _numTotalFile;
        public int NumTotalFile
        {
            get { return _numTotalFile; }
            set { _numTotalFile = value; }
        }


        private bool _chequeado;

        public bool Chequeado
        {
            get { return _chequeado; }
            set { _chequeado = value; }
        }

        private string _pricingCode;

        public string PricingCode
        {
            get { return _pricingCode; }
            set { _pricingCode = value; }
        }

        private string _transmissionNumber;

        public string TransmissionNumber
        {
            get { return _transmissionNumber; }
            set { _transmissionNumber = value; }
        }

        private DateTime _dateCreation;

        public DateTime DateCreation
        {
            get { return _dateCreation; }
            set { _dateCreation = value; }
        }

        private DateTime _timeCreation;

        public DateTime TimeCreation
        {
            get { return _timeCreation; }
            set { _timeCreation = value; }
        }

        private string _recordLocator;

        public string RecordLocator
        {
            get { return _recordLocator; }
            set { _recordLocator = value; }
        }

        private string _airVersionNumber;

        public string AirVersionNumber
        {
            get { return _airVersionNumber; }
            set { _airVersionNumber = value; }
        }

        private string _airOptionNumber;

        public string AirOptionNumber
        {
            get { return _airOptionNumber; }
            set { _airOptionNumber = value; }
        }

        private string _officeIDTicketing;

        public string OfficeIDTicketing
        {
            get { return _officeIDTicketing; }
            set { _officeIDTicketing = value; }
        }

        private string iataNumberTicketing;

        public string IataNumberTicketing
        {
            get { return iataNumberTicketing; }
            set { iataNumberTicketing = value; }
        }

        private int _airlineID;

        public int AirlineID
        {
            get { return _airlineID; }
            set { _airlineID = value; }
        }

        private string _commandTTP;

        public string CommandTTP
        {
            get { return _commandTTP; }
            set { _commandTTP = value; }
        }

        private string _bookingAgentSine;

        public string BookingAgentSine
        {
            get { return _bookingAgentSine; }
            set { _bookingAgentSine = value; }
        }

        private DateTime _pNRCreationDate;

        public DateTime PNRCreationDate
        {
            get { return _pNRCreationDate; }
            set { _pNRCreationDate = value; }
        }

        private DateTime _pNRChangeDate;

        public DateTime PNRChangeDate
        {
            get { return _pNRChangeDate; }
            set { _pNRChangeDate = value; }
        }

        private string _typeAIR;

        public string TypeAIR
        {
            get { return _typeAIR; }
            set { _typeAIR = value; }
        }

        private string _codeCarrier;

        public string CodeCarrier
        {
            get { return _codeCarrier; }
            set { _codeCarrier = value; }
        }

        private string _codeUInit;

        public string CodeUInit
        {
            get { return _codeUInit; }
            set { _codeUInit = value; }
        }

        private string _codeClient;

        public string CodeClient
        {
            get { return _codeClient; }
            set { _codeClient = value; }
        }

        private string _emmisionAgentSine;

        public string EmmisionAgentSine
        {
            get { return _emmisionAgentSine; }
            set { _emmisionAgentSine = value; }
        }

        private string _fileName;

        public string FileName
        {
            get { return _fileName; }
            set { _fileName = value; }
        }

        private string _bookingTerminal;

        public string BookingTerminal
        {
            get { return _bookingTerminal; }
            set { _bookingTerminal = value; }
        }

        private DateTime _dateProcessFile;

        public DateTime DateProcessFile
        {
            get { return _dateProcessFile; }
            set { _dateProcessFile = value; }
        }

        private string _officeIDBooking;

        public string OfficeIDBooking
        {
            get { return _officeIDBooking; }
            set { _officeIDBooking = value; }
        }

        private List<Hotel> _Hotel;

        public List<Hotel> Hotel
        {
            get { return _Hotel; }
            set { _Hotel = value; }
        }

        private List<AirSegment> _airSegments;

        public List<AirSegment> AirSegments
        {
            get { return _airSegments; }
            set { _airSegments = value; }
        }

        private List<Passenger> _passengers;

        public List<Passenger> Passengers
        {
            get { return _passengers; }
            set { _passengers = value; }
        }

        private List<Passenger> _PassengersHotel;

        public List<Passenger> PassengersHotel
        {
            get { return _PassengersHotel; }
            set { _PassengersHotel = value; }
        }


        private List<Passenger> _PassengersExtras;

        public List<Passenger> PassengersExtras
        {
            get { return _PassengersExtras; }
            set { _PassengersExtras = value; }
        }

        private List<Seat> _seats;

        public List<Seat> Seats
        {
            get { return _seats; }
            set { _seats = value; }
        }

        private string _GDS;

        public string GDS
        {
            get { return _GDS; }
            set { _GDS = value; }
        }

        public int NumberAditionalDetailsIfConjunted { get; set; }
    }
}
