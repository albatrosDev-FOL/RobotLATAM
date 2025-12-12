using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public  class Payment
    {
        private int _Id;
        private int _FileDetailId;
        private int _PaymentMethodId;
        private string _Value;
        private int _CardId;
        private string _VoucherNumber;
        private int _Element;
        private string _PaymentMethodDesc;
        private string _Authorization;
        private string _CreditCardNumber;

        public int Id { get => _Id; set => _Id = value; }
        public int FileDetailId { get => _FileDetailId; set => _FileDetailId = value; }
        public int PaymentMethodId { get => _PaymentMethodId; set => _PaymentMethodId = value; }
        public string Value { get => _Value; set => _Value = value; }
        public int CardId { get => _CardId; set => _CardId = value; }
        public string VoucherNumber { get => _VoucherNumber; set => _VoucherNumber = value; }
        public int Element { get => _Element; set => _Element = value; }
        public string PaymentMethodDesc { get => _PaymentMethodDesc; set => _PaymentMethodDesc = value; }
        public string Authorization { get => _Authorization; set => _Authorization = value; }
        public string CreditCardNumber { get => _CreditCardNumber; set => _CreditCardNumber = value; }
    }
}
