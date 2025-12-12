using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class CancellationPolicyHotel
    {
        public Amount Amount { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime DateFromUTC { get; set; }
        public DateTime DateToUTC { get; set; }
        public DateTime DateFromGmtAgency { get; set; }
        public DateTime DateToGmtAgency { get; set; }
        public int RoomIndex { get; set; }
    }
}
