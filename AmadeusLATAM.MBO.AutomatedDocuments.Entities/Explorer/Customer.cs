using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class Customer
    {
        public string name { get; set; }
        public string lastName { get; set; }
        public DocumentType documentType { get; set; }
        public string customerId { get; set; }
        public string address { get; set; }
        public string phoneNumber { get; set; }
    }
}
