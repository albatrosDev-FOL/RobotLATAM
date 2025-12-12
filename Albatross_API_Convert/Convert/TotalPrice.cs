using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class TotalPrice
    {
        private object _Taxes;
        private double _TotalDuePayment;
        private double _Total;
        private double _Amount;
        private double _Fees;
        private double _Surcharges;
        private double _DiscountAmount;
        private double _CommissionAmount;
        private double _CommissionPercentage;
        private string _CurrencyCode;
        private double _PenaltyAmount;

        public object Taxes { get => _Taxes; set => _Taxes = value; }
        public double TotalDuePayment { get => _TotalDuePayment; set => _TotalDuePayment = value; }
        public double Total { get => _Total; set => _Total = value; }
        public double Amount { get => _Amount; set => _Amount = value; }
        public double Fees { get => _Fees; set => _Fees = value; }
        public double Surcharges { get => _Surcharges; set => _Surcharges = value; }
        public double DiscountAmount { get => _DiscountAmount; set => _DiscountAmount = value; }
        public double CommissionAmount { get => _CommissionAmount; set => _CommissionAmount = value; }
        public double CommissionPercentage { get => _CommissionPercentage; set => _CommissionPercentage = value; }
        public string CurrencyCode { get => _CurrencyCode; set => _CurrencyCode = value; }
        public double PenaltyAmount { get => _PenaltyAmount; set => _PenaltyAmount = value; }
    }
}
