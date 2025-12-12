using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Ticket
    {
        private string _TicketNumber;
        private int _PassengerIndex;
        private double _StandardCommission;
        private double _OverCommission;

        public string TicketNumber { get => _TicketNumber; set => _TicketNumber = value; }
        public int PassengerIndex { get => _PassengerIndex; set => _PassengerIndex = value; }
        public double StandardCommission { get => _StandardCommission; set => _StandardCommission = value; }
        public double OverCommission { get => _OverCommission; set => _OverCommission = value; }
    }
}
