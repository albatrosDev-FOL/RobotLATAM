using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class ExplorerConfigurationHeaders
    {
        public int ConfigurationHeadersID { get; set; }
        public int ConfigurationServiceID { get; set; }
        public string ExplorerHeaderKey { get; set; }
        public string ExplorerHeaderValue { get; set; }
        public string Description { get; set; }
    }
}
