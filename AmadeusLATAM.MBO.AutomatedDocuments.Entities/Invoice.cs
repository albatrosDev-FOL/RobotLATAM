using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Invoice
    {
        public Invoice()
        {
            stock = new Stock();
            balance = new Balance();
        }

        public string PcName{ get; set; }
        public Int32 FileId { get; set; }
        public bool hasStock { get; set; }
        public string TipoDoc { get; set; }
        public string NumDoc { get; set; }
        public string OS { get; set; }
        public Stock stock { get; set; }
        public Balance balance { get; set; }
        public Int32 rmTv { get; set; }
        public Int32 NumArchivos { get; set; }
        public Int32 rmDt { get; set; }
    }
}
