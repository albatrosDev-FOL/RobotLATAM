using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class PolicyCompliance
    {
        public bool isCompliant { get; set; }
        public List<string> justification { get; set; }
        public string companyPolicy { get; set; }
    }
}
