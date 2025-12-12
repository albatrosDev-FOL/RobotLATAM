using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Payment
    {
        private int _Id;
        private DateTime _TransactionDate;
        private string _Status;
        private string _ReferenceNumber;
        private string _Method;
        private DateTime _ApprovalDateTime;
        private DateTime _DOB;
        private Double _Amount;
        private string _CurrencyCode;
        private string _FirstName;
        private string _LastName;
        private string _Phone;
        private string _Email;
        private string _DocumentNumber;
        private int _ConfigurationDocumentId;
        private Address _Address;

        public int Id { get => _Id; set => _Id = value; }
        public DateTime TransactionDate { get => _TransactionDate; set => _TransactionDate = value; }
        public string Status { get => _Status; set => _Status = value; }
        public string ReferenceNumber { get => _ReferenceNumber; set => _ReferenceNumber = value; }
        public string Method { get => _Method; set => _Method = value; }
        public DateTime ApprovalDateTime { get => _ApprovalDateTime; set => _ApprovalDateTime = value; }
        public DateTime DOB { get => _DOB; set => _DOB = value; }
        public double Amount { get => _Amount; set => _Amount = value; }
        public string CurrencyCode { get => _CurrencyCode; set => _CurrencyCode = value; }
        public string FirstName { get => _FirstName; set => _FirstName = value; }
        public string LastName { get => _LastName; set => _LastName = value; }
        public string Phone { get => _Phone; set => _Phone = value; }
        public string Email { get => _Email; set => _Email = value; }
        public string DocumentNumber { get => _DocumentNumber; set => _DocumentNumber = value; }
        public int ConfigurationDocumentId { get => _ConfigurationDocumentId; set => _ConfigurationDocumentId = value; }
        public Address Address { get => _Address; set => _Address = value; }
    }
}
