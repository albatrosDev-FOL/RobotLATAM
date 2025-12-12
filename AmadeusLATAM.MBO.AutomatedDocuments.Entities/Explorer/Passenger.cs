using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class Passenger
    {
        public long reference { get; set; }
        public string document { get; set; }
        public string documentType { get; set; }
        public string type { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public long age { get; set; }
        public PhoneNumber phoneNumber { get; set; }
        public string gender { get; set; }
        public List<LoyaltyProgram> loyaltyPrograms { get; set; }
        public List<Passport> passports { get; set; }
        public List<Explorer.Ticket> tickets { get; set; }
        public PolicyCompliance policyCompliance { get; set; }
    }
}
