using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    internal class PaymentCard
    {
        private int _Id;
        private string _OwnerName;
        private int _IssuerBankId;
        private string _Number;
        private DateTime _IssueDate;
        private DateTime _ExpirationDate;
        private string _ClassName;
        private string _CodeClass;
        private int _ClassId;

        public int Id { get => _Id; set => _Id = value; }
        public string OwnerName { get => _OwnerName; set => _OwnerName = value; }
        public int IssuerBankId { get => _IssuerBankId; set => _IssuerBankId = value; }
        public string Number { get => _Number; set => _Number = value; }
        public DateTime IssueDate { get => _IssueDate; set => _IssueDate = value; }
        public DateTime ExpirationDate { get => _ExpirationDate; set => _ExpirationDate = value; }
        public string ClassName { get => _ClassName; set => _ClassName = value; }
        public string CodeClass { get => _CodeClass; set => _CodeClass = value; }
        public int ClassId { get => _ClassId; set => _ClassId = value; }
    }
}
