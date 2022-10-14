using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class UserConfig
    {
        public string agencyAlias { get; set; }
        public string companyAlias { get; set; }
        public string type { get; set; }
        public string agencyId { get; set; }
        public string companyId { get; set; }
        public string roleType { get; set; }
        public List<string> assignedCompanies { get; set; }
    }
}
