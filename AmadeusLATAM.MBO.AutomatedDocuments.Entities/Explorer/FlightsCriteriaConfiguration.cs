using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class FlightsCriteriaConfiguration
    {
        public List<Provider> providers { get; set; }
        public bool roundSearch { get; set; }
        public bool airlineSearch { get; set; }
        public bool nonStop { get; set; }
        public long domesticResultsCount { get; set; }
        public long internationalResultsCount { get; set; }
        public string defaultAirport { get; set; }
        public Adults infants { get; set; }
        public Adults children { get; set; }
        public Adults adults { get; set; }
        public List<string> allowedCabins { get; set; }
        public string domesticComponent { get; set; }
    }
}
