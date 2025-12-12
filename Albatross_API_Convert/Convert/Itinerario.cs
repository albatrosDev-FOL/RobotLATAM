using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Itinerario
    {
        private int _TravelItineraryId;
        private string _LastModification;
        private string _ReservationStatus;

        public int TravelItineraryId { get => _TravelItineraryId; set => _TravelItineraryId = value; }
        public string LastModification { get => _LastModification; set => _LastModification = value; }
        public string ReservationStatus { get => _ReservationStatus; set => _ReservationStatus = value; }
    }

}
