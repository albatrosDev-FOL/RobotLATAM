using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Price
    {

        private dynamic _taxes; // se usa dynamic porque puede ser double o objecto List<Tax>
        
        private double _Total;
        private double _Amount;
        private double _Fees;
        private double _Surcharges;
        private double _DiscountAmount;
        private double _CommissionAmount;
        private double _CommissionPercentage;
        private string _CurrencyCode;
        private double _PenaltyAmount;
        private double _FareResidualValue;
        private double _TaxResidualValue;
        private double _TotalResidualValue;
        private string _FareType;

        public dynamic Taxes { get => _taxes; set => _taxes = value; }
        public double Total { get => _Total; set => _Total = value; }
        public double Amount { get => _Amount; set => _Amount = value; }
        public double Fees { get => _Fees; set => _Fees = value; }
        public double Surcharges { get => _Surcharges; set => _Surcharges = value; }
        public double DiscountAmount { get => _DiscountAmount; set => _DiscountAmount = value; }
        public double CommissionAmount { get => _CommissionAmount; set => _CommissionAmount = value; }
        public double CommissionPercentage { get => _CommissionPercentage; set => _CommissionPercentage = value; }
        public string CurrencyCode { get => _CurrencyCode; set => _CurrencyCode = value; }
        public double PenaltyAmount { get => _PenaltyAmount; set => _PenaltyAmount = value; }
        public double FareResidualValue { get => _FareResidualValue; set => _FareResidualValue = value; }
        public double TaxResidualValue { get => _TaxResidualValue; set => _TaxResidualValue = value; }
        public double TotalResidualValue { get => _TotalResidualValue; set => _TotalResidualValue = value; }
        public string FareType { get => _FareType; set => _FareType = value; }
    }
}
