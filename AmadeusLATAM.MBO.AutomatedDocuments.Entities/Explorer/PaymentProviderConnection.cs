using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class PaymentProviderConnection
    {
        public string url { get; set; }
        public string userName { get; set; }
        public string password { get; set; }
        public string merchantId { get; set; }
        public string coverage { get; set; }
        public string provider { get; set; }
        public string environment { get; set; }
        public string airlines { get; set; }
        public List<string> installmentsConfig { get; set; }
        public bool orderPaymentRequired { get; set; }
    }
}
