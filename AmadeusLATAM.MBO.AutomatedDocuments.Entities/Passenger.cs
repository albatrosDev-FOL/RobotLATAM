using System.Collections.Generic;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Passenger
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _passengerNumber;

        public int PassengerNumber
        {
            get { return _passengerNumber; }
            set { _passengerNumber = value; }
        }

        private int _passengerOriginNumber;

        public int PassengerOriginNumber
        {
            get { return _passengerOriginNumber; }
            set { _passengerOriginNumber = value; }
        }

        private string _passengerName;

        public string PassengerName
        {
            get { return _passengerName; }
            set { _passengerName = value; }
        }

        private string _passengerType;

        public string PassengerType
        {
            get { return _passengerType; }
            set { _passengerType = value; }
        }

        private string _fareCommision;

        public string FareCommision
        {
            get { return _fareCommision; }
            set { _fareCommision = value; }
        }

        private string _tourCode;

        public string TourCode
        {
            get { return _tourCode; }
            set { _tourCode = value; }
        }

        private string _endoso;

        public string Endoso
        {
            get { return _endoso; }
            set { _endoso = value; }
        }

        private string _fareBasic;

        public string FareBasic
        {
            get { return _fareBasic; }
            set { _fareBasic = value; }
        }

        private string _exchange;

        public string Exchange
        {
            get { return _exchange; }
            set { _exchange = value; }
        }

        private string _documentNumber;

        public string DocumentNumber
        {
            get { return _documentNumber; }
            set { _documentNumber = value; }
        }

        private string _frecuentFlyer;

        public string FrecuentFlyer
        {
            get { return _frecuentFlyer; }
            set { _frecuentFlyer = value; }
        }

        private List<Payment> _payments;

        public List<Payment> Payments
        {
            get { return _payments; }
            set { _payments = value; }
        }

        private List<Remark> _remarks;

        public List<Remark> Remarks
        {
            get { return _remarks; }
            set { _remarks = value; }
        }


        private List<Riz> _riz;
        public List<Riz> Rizes
        {
            get { return _riz; }
            set { _riz = value; }
        }

        private List<Ticket> _tickets;

        public List<Ticket> Tickets
        {
            get { return _tickets; }
            set { _tickets = value; }
        }

        private List<Ticket> _ancillaries;

        public List<Ticket> Ancillaries
        {
            get { return _ancillaries; }
            set { _ancillaries = value; }
        }

        //Miscelaneos
        private List<Miscelaneo> _miscelaneos;

        public List<Miscelaneo> Miscelaneos
        {
            get { return _miscelaneos; }
            set { _miscelaneos = value; }
        }


        private List<Hotel> _Hotel;

        public List<Hotel> Hotel
        {
            get { return _Hotel; }
            set { _Hotel = value; }
        }

        private List<Extras> _Extras;

        public List<Extras> Extras
        {
            get { return _Extras; }
            set { _Extras = value; }
        }

        private List<FSRs> _fsr;

        public List<FSRs> Fsr
        {
            get { return _fsr; }
            set { _fsr = value; }
        }
            
    }
}
