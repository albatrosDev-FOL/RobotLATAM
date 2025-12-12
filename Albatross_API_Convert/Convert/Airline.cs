using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Airline
    {
        private string _Code;
        private string _Name;
        private string _LogoUrl;

        public string Code { get => _Code; set => _Code = value; }
        public string Name { get => _Name; set => _Name = value; }
        public string LogoUrl { get => _LogoUrl; set => _LogoUrl = value; }
    }
}
