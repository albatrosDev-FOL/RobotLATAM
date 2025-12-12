using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class LoginAutentication
    {
        public string id { get; set; }
        public bool active { get; set; }
        public string documentType { get; set; }
        public long documentNumber { get; set; }
        public string token { get; set; }
        public string userName { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string birthDate { get; set; }
        public string email { get; set; }
        public string companyId { get; set; }
        public long employeeId { get; set; }
        public string gender { get; set; }
        public PhoneNumber phoneNumber { get; set; }
        public List<Menu> menu { get; set; }
        public string culture { get; set; }
        public string companyName { get; set; }
        public string agencyId { get; set; }
        public List<LoyaltyProgram> loyaltyPrograms { get; set; }
        public List<string> passports { get; set; }
        public UserConfig userConfig { get; set; }
        public Permissions permissions { get; set; }
        public List<string> approvers { get; set; }
    }
}
