using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public  class ExplorerDetailJsonxXML
    {
        public string JsonDetailID { get; set; }
        public long JsonID { get; set; }
        public string JsonDetail { get; set; }
        public string XMLDetail { get; set; }
        public DateTime SaveDate { get; set; }
        public bool StatusProcess { get; set; }
    }
}
