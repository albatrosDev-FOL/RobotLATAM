using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Customer
    {
        private int _ProfileId;
        private string _ReferenceBackOffice;
        private string _Name;
        private string _DocumentNumber;
        private string _DocumentTypeName;
        private string _Email;

        public int ProfileId { get => _ProfileId; set => _ProfileId = value; }
        public string ReferenceBackOffice { get => _ReferenceBackOffice; set => _ReferenceBackOffice = value; }
        public string Name { get => _Name; set => _Name = value; }
        public string DocumentNumber { get => _DocumentNumber; set => _DocumentNumber = value; }
        public string DocumentTypeName { get => _DocumentTypeName; set => _DocumentTypeName = value; }
        public string Email { get => _Email; set => _Email = value; }

    }
}
