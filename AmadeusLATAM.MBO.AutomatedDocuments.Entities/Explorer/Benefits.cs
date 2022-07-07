using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class Benefits
    {
        public string consolidatorId { get; set; }
        public bool enableMultiTicket { get; set; }
        public bool enableAutoLimit { get; set; }
        public bool enableSemiAutomaticTicketing { get; set; }
    }
}
