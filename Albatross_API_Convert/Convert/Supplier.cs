using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Supplier
    {
        private string _ReferenceBackOffice;
        private string _Name;
        private string _DocumentNumber;

        public string ReferenceBackOffice { get => _ReferenceBackOffice; set => _ReferenceBackOffice = value; }
        public string Name { get => _Name; set => _Name = value; }
        public string DocumentNumber { get => _DocumentNumber; set => _DocumentNumber = value; }
    }
}
