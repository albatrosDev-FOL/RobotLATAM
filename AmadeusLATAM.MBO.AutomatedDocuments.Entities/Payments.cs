using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Payments
    {
        private int _FileDetailId;

        public int FileDetailId
        {
            get { return _FileDetailId; }
            set { _FileDetailId = value; }
        }

        private string _payments;

        public string PaymentsLine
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

        private int? _cardId;

        public int? CardId
        {
            get { return _cardId; }
            set { _cardId = value; }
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

        private int _FranchiseId;

        public int FranchiseId
        {
            get { return _FranchiseId; }
            set { _FranchiseId = value; }
        }

        private string _expirationDate;

        public string ExpirationDate
        {
            get { return _expirationDate; }
            set { _expirationDate = value; }
        }

        decimal _Value;

        public decimal Value
        {
            get { return _Value; }
            set { _Value = value; }
        }

        string _franchise;

        public string Franchise
        {
            get { return _franchise; }
            set { _franchise = value; }
        }
    }
}
