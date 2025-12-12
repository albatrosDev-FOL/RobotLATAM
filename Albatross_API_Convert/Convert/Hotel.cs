using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Hotel
    {
        public string HotelName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string CityCode { get; set; }
        public string CityName { get; set; }
        public string Country { get; set; }
        public string Thumbnail { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int Category { get; set; }
    }
}
