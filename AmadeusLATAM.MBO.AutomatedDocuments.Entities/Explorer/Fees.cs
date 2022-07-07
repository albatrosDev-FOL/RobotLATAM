using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class Fees
    {
        public long amount { get; set; }
        public long taxes { get; set; }
        public string currency { get; set; }
        public string formattedAmount { get; set; }
    }
}
