using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class Agency
    {
        public string id { get; set; }
        public Profile profile { get; set; }
        public Billing billing { get; set; }
    }
}
