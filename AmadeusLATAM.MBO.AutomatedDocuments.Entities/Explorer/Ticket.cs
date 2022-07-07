using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class Ticket
    {
        public string number { get; set; }
        public string productCode { get; set; }
        public string status { get; set; }
        public ValidatingCarrier validatingCarrier { get; set; }
        public List<string> legs { get; set; }
    }
}
