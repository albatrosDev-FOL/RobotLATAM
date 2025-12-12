using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Airport
    {
        private string _Code;
        private string _Name;
        private string _RelatedCityName;
        private string _RelatedCityCode;

        public string Code { get => _Code; set => _Code = value; }
        public string Name { get => _Name; set => _Name = value; }
        public string RelatedCityName { get => _RelatedCityName; set => _RelatedCityName = value; }
        public string RelatedCityCode { get => _RelatedCityCode; set => _RelatedCityCode = value; }
    }
}
