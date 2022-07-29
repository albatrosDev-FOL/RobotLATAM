using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class CompanyProfile
    {
        public string name { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string country { get; set; }
        public string state { get; set; }
        public string tin { get; set; }
        public string preferredCurrency { get; set; }
        public string agentEmail { get; set; }
        public bool activeBusinessGroup { get; set; }
        public bool requiredReasonTrip { get; set; }
        public bool requiredCostCenter { get; set; }
        public string preferredAirline { get; set; }
        public bool ExcludeCountryTax { get; set; }
    }
}
