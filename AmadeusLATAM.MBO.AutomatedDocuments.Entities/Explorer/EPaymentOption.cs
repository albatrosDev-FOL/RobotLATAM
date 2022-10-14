using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class EPaymentOption
    {
        public bool debit { get; set; }
        public bool creditCard { get; set; }
        public bool balance { get; set; }
        public bool cash { get; set; }
    }
}
