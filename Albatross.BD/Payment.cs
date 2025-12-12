using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross.BD
{
    public class Payment
    {
        private int _FileDetailId;
        private int _PaymentMethodId;
        private double _Value;
        private int _PaymentCardId;
        private string _VoucherNumber;
        private string _authorization;

        public int FileDetailId { get => _FileDetailId; set => _FileDetailId = value; }
        public int PaymentMethodId { get => _PaymentMethodId; set => _PaymentMethodId = value; }
        public double Value { get => _Value; set => _Value = value; }
        public int PaymentCardId { get => _PaymentCardId; set => _PaymentCardId = value; }
        public string VoucherNumber { get => _VoucherNumber; set => _VoucherNumber = value; }
        public string Authorization { get => _authorization; set => _authorization = value; }
    }
}
