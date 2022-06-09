using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
	public class CheckedTicket
	{
        public FileDetailsCheck fileDetail { get; set; }
        public string TicketNumber { get; set; }
        public Decimal TicketValue { get; set; }
        public int CuponNumber { get; set; }
	}
}
