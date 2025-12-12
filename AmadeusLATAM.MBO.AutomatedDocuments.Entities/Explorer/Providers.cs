using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class Providers
    {
        public List<string> air { get; set; }
        public List<string> car { get; set; }
        public List<string> hotel { get; set; }
        public List<string> assistance { get; set; }
        public List<string> activity { get; set; }
    }
}
