using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Sector
    {
        private int _SectorNumber;
        private List<Flight> _Flights;
        private string _TotalDuration;

        public int SectorNumber { get => _SectorNumber; set => _SectorNumber = value; }
        public List<Flight> Flights { get => _Flights; set => _Flights = value; }
        public string TotalDuration { get => _TotalDuration; set => _TotalDuration = value; }
    }
}
