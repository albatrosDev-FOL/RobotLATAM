using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class AirConnection
    {
        public bool turnOnFareRules { get; set; }
        public bool turOnFareFamilies { get; set; }
        public long resultsCount { get; set; }
        public string queueConfig { get; set; }
        public bool isActive { get; set; }
        public string provider { get; set; }
        public string userId { get; set; }
        public string password { get; set; }
        public string mainOfficeId { get; set; }
        public string virtualOfficeId { get; set; }
        public string alternativeOfficeId { get; set; }
        public string soapUrl { get; set; }
        public string restUrl { get; set; }
        public List<string> allowedAirlines { get; set; }
    }
}
