using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Address
    {
         private string _Street;
        private string _CityCode;
        private string _CountryCode;
        private string _PostalCode;
        private string _StateCode;

        public string Street { get => _Street; set => _Street = value; }
        public string CityCode { get => _CityCode; set => _CityCode = value; }
        public string CountryCode { get => _CountryCode; set => _CountryCode = value; }
        public string PostalCode { get => _PostalCode; set => _PostalCode = value; }
        public string StateCode { get => _StateCode; set => _StateCode = value; }
    }
}
