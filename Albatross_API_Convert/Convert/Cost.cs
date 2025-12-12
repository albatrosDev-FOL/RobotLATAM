using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Cost
    {
        private string _CurrencyCode;
        private double _Amount;
        private double _Commission;
        private double _OverCommission;
        private double _Surcharges;
        private double _Markup;
        private List<TaxesA> _Taxes;

        public string CurrencyCode { get => _CurrencyCode; set => _CurrencyCode = value; }
        public double Amount { get => _Amount; set => _Amount = value; }
        public double Commission { get => _Commission; set => _Commission = value; }
        public double OverCommission { get => _OverCommission; set => _OverCommission = value; }
        public double Surcharges { get => _Surcharges; set => _Surcharges = value; }
        public double Markup { get => _Markup; set => _Markup = value; }
        public List<TaxesA> Taxes { get => _Taxes; set => _Taxes = value; }
    }
}
