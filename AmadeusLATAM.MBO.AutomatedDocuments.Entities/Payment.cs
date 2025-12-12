using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Payment
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _payments;

        public string Payments
        {
            get { return _payments; }
            set { _payments = value; }
        }

        private int _paymentTypeId;

        public int PaymentTypeId
        {
            get { return _paymentTypeId; }
            set { _paymentTypeId = value; }
        }

        private string _cardNumber;

        public string CardNumber
        {
            get { return _cardNumber; }
            set { _cardNumber = value; }
        }

        private string _approvalNumber;

        public string ApprovalNumber
        {
            get { return _approvalNumber; }
            set { _approvalNumber = value; }
        }

        private string _franchise;

        public string Franchise
        {
            get { return _franchise; }
            set { _franchise = value; }
        }

        private string _expirationDate;

        public string ExpirationDate
        {
            get { return _expirationDate; }
            set { _expirationDate = value; }
        }

    }
}
