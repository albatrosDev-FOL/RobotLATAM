using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer.DTO
{
    public class Agency
    {
        public string id { get; set; }
        public Billing billing { get; set; }
        public AgencyProfile profile { get; set; }
        public int AgencyBranchID { get; set; }
    }
}
