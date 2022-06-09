using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class AuditLog
    {
        public int TransCode { get; set; }
        public string DocumentValue { get; set; }
        public int TransTypeCode { get; set; }
        public DateTime TransDate { get; set; }
        public string UserName { get; set; }
    }
}
