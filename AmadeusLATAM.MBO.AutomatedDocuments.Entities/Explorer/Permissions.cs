using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class Permissions
    {
        public bool flights { get; set; }
        public bool cars { get; set; }
        public bool hotels { get; set; }
        public bool experiences { get; set; }
        public bool assistances { get; set; }
        public bool packages { get; set; }
        public bool chats { get; set; }
        public bool postsales { get; set; }

        public bool travelArranger { get; set; }
        public bool automaticEmission { get; set; }
        public string approvalType { get; set; }
        public bool consolidator { get; set; }
        public bool approver { get; set; }
        public bool uniqueApprover { get; set; }
        public bool useCorporativeCreditCard { get; set; }
        public string policy { get; set; }
        public string approvalFlow { get; set; }
        public string costCenter { get; set; }
        public bool canInviteUser { get; set; }
        public bool canConfigCompanyBalance { get; set; }
        public bool semiAutomaticTicketing { get; set; }
        public bool uniqueCostCenter { get; set; }
    }
}
