using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class ExplorerToken
    {
        public long TokenId { get; set; }
        public string TokenAutentication { get; set; }
        public string TokenLoginReceipts { get; set; }
        public DateTime DateRangeInitial { get; set; }
        public DateTime DateRangeFin { get; set; }
        public bool TokenState { get; set; }
        public DateTime SaveDate { get; set; }

    }
}
