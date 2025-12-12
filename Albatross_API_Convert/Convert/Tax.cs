using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Tax
    {
        private string _Code;
        private double _Amount;

        public string Code { get => _Code; set => _Code = value; }
        public double Amount { get => _Amount; set => _Amount = value; }
    }
}
