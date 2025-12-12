using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class AgencyInformation
    {
        private string _Name;
        private string _Address;
        private string _Phone;

        public string Name { get => _Name; set => _Name = value; }
        public string Address { get => _Address; set => _Address = value; }
        public string Phone { get => _Phone; set => _Phone = value; }
    }
}
