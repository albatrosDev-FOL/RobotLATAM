using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class FlightSegment
    {
        public string PointDeparture { get; set; }
        public string PointArrival { get; set; }
        public string HourDeparture { get; set; }
        public string HourArrival { get; set; }
    }
}
