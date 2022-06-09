using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class ItineraryKIU
    {
        public int ID { get; set; }
        public int AirClassId { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime ArrivalDate { get; set; }
        public string FlightNumber { get; set; }
        public FileDetailsCheck FiledetailId { get; set; }
        public string DepartureAirportIATACode { get; set; }
        public string ArrivalAirportIATACode { get; set; }        
    }
}
