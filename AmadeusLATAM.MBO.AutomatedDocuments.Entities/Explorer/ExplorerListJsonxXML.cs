using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class ExplorerListJsonxXML
    {
        public long JsonID { get; set; }
        public long JsonIDTokenReceipts { get; set; }
        public Booking BookingJsonList { get; set; }
        public string JsonList { get; set; }
        public string XMLList { get; set; }
        public DateTime DateRangeInitial { get; set; }
        public DateTime DateRangeFin { get; set; }
        public DateTime SaveDate { get; set; }
        public bool StatusProcess { get; set; }
        public int Records { get; set; }
    }
}
