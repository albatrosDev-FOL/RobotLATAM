using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class AgencyProfile
    {
        public string tin { get; set; }
        public string name { get; set; }
        public string domainUrl { get; set; }
        public string culture { get; set; }
        public string currency { get; set; }
        public string email { get; set; }
        public string countryCode { get; set; }
        public string country { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string iataCode { get; set; }
        public string prefix { get; set; }
        public string address { get; set; }
        public string phoneNumber { get; set; }
        public string whatsappNumber { get; set; }
        public string businessName { get; set; }
        public bool semiAutomaticEmission { get; set; }
        public bool unusedTicketsEnabled { get; set; }
        public string termsPageId { get; set; }
        public string retractionPageId { get; set; }
        public string externalAppUrl { get; set; }
        public bool isPrivate { get; set; }
        public object zip { get; set; }
    }
}
