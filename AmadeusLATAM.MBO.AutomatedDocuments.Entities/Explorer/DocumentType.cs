using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class DocumentType
    {
        public string Code { get; set; }
        public bool isAlphanumeric { get; set; }
        public bool corporate { get; set; }
    }
}
