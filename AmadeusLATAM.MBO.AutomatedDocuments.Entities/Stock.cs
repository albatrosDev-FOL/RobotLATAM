using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Stock
    {
        public string SerieNumber { get; set; }
        public string TicketNumber { get; set; }
        public int UseSupplierId { get; set; }
        public int ProductStateId { get; set; }
        public int StockTypeId { get; set; }    
    }
}
