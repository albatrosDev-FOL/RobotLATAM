using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class CheckoutFee
    {
        private double _Amount;
        private int _Status;
        private DateTime _CreationDate;

        public double Amount { get => _Amount; set => _Amount = value; }
        public int Status { get => _Status; set => _Status = value; }
        public DateTime CreationDate { get => _CreationDate; set => _CreationDate = value; }
    }
}
