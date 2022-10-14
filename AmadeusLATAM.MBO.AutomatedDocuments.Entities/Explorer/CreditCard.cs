using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class CreditCard
    {
        public string franchise { get; set; }
        public long lastDigits { get; set; }
        public string documentType { get; set; }
        public long document { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public long expirationYear { get; set; }
        public long expirationMonth { get; set; }
        public bool isDefault { get; set; }
    }
}
