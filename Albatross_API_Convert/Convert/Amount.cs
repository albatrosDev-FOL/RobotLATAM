using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Amount
    {
        private string _CurrencyCode;
        private decimal _Fare;
        private decimal _Taxes;

        public string CurrencyCode { get => _CurrencyCode; set => _CurrencyCode = value; }
        public decimal Fare { get => _Fare; set => _Fare = value; }
        public decimal Taxes { get => _Taxes; set => _Taxes = value; }
    }
}
