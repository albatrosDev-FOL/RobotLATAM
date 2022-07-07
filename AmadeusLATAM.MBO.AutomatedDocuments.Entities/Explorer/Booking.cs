using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class Booking
    {
        public List<Receipt> receipts { get; set; }
        public Filter filter { get; set; }
    }
}
