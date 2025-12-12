using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Roe
    {
        private string from;
        private string to;
        private double amount;

        public string From { get => from; set => from = value; }
        public string To { get => to; set => to = value; }
        public double Amount { get => amount; set => amount = value; }
    }
}
