using Albatross_API_Convert;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class PassengerPrice
    {
        public int PassengerIndex { get; set; }

        public Cost Cost { get; set; }
        public Price Price { get; set; }
        public string TourCode { get; set; }
    }
}