using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class Item
    {
        public string code { get; set; }
        public string provider { get; set; }
        public long baseAmount { get; set; }
        public long fees { get; set; }
        public long feeTaxes { get; set; }
        public long taxes { get; set; }
        public long otherTaxes { get; set; }
        public long totaAmount { get; set; }
        public string currency { get; set; }
        public string airlineCode { get; set; }
        public List<string> description { get; set; }
       
    }
}
