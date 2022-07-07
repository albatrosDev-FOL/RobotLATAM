using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class CostCenter
    {
        public string id { get; set; }
        public Company company { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public double balance { get; set; }
        public long monthlyBudget { get; set; }
        public long percentage { get; set; }
    }
}
