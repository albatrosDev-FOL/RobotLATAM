using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class ExplorerConfiguration
    {
        public int ConfigurationID { get; set; }
        public string ExplorerServiceURL { get; set; }
        public string ExplorerUserLogin { get; set; }
        public string ExplorerPassLogin { get; set; }
        public string Description { get; set; }
    }
}
