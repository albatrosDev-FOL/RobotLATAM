using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class TotalApprovedPayments
    {
        private string _CurrencyCode;
        private Double _Amount;

        public string CurrencyCode { get => _CurrencyCode; set => _CurrencyCode = value; }
        public double Amount { get => _Amount; set => _Amount = value; }
    }
}
