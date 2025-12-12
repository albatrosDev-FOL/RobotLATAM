using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomCode { get; set; }
        public string Description { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public string BoardCode { get; set; }
        public string BoardDescription { get; set; }
        public string BoardTypeCode { get; set; }
        public int RefundableType { get; set; }
        public Price Price { get; set; }
        public string FareCode { get; set; }
    }
}
