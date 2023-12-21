using System.Collections.Generic;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Ticket
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _tktType;

        public string TktType
        {
            get { return _tktType; }
            set { _tktType = value; }
        }

        private string _numericAirline;

        public string NumericAirline
        {
            get { return _numericAirline; }
            set { _numericAirline = value; }
        }

        private string _ticketNumber;

        public string TicketNumber
        {
            get { return _ticketNumber; }
            set { _ticketNumber = value; }
        }


        private string _PassengerType;

        public string PassengerType
        {
            get { return _PassengerType; }
            set { _PassengerType = value; }
        }

        private bool _conjutiveTicketNumber;

        public bool ConjutiveTicketNumber
        {
            get { return _conjutiveTicketNumber; }
            set { _conjutiveTicketNumber = value; }
        }        
        
        private bool _emmision;

        public bool Emmision
        {
            get { return _emmision; }
            set { _emmision = value; }
        }

        private List<Fare> _fares;

        public List<Fare> Fares
        {
            get { return _fares; }
            set { _fares = value; }
        }

        private List<Itinerario> _itinerarios;

        public List<Itinerario> Itinerarios
        {
            get { return _itinerarios; }
            set { _itinerarios = value; }
        }

        private int _passengerId;

        public int PassengerId
        {
            get { return _passengerId; }
            set { _passengerId = value; }
        }

        private Payments _payment;

        public Payments Payment
        {
            get { return _payment; }
            set { _payment = value; }
        }

        private string _iataCode;

        public string IataCode
        {
            get { return _iataCode; }
            set { _iataCode = value; }
        }
    }
}
