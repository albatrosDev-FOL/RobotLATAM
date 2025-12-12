using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class PaymentProvider
    {
        public string provider { get; set; }
        public List<string> productTypes { get; set; }
    }
}
