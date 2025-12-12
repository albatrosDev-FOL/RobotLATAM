using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class Billing
    {
        public string invoicingLabel { get; set; }
        public long current { get; set; }
        public string resolution { get; set; }
        public long start { get; set; }
        public string end { get; set; }
        public string prefix { get; set; }
        public long tax { get; set; }
        public long vat { get; set; }
    }
}
