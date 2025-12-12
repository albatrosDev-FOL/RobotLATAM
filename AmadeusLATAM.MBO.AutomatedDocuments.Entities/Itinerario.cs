using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Itinerario
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _itinerary;

        public string Itinerary
        {
            get { return _itinerary; }
            set { _itinerary = value; }
        }

        private string _clases;

        public string Clases
        {
            get { return _clases; }
            set { _clases = value; }
        }

        private string _fechaPrimerVuelo;

        public string FechaPrimerVuelo
        {
            get { return _fechaPrimerVuelo; }
            set { _fechaPrimerVuelo = value; }
        }

        private string _fechaUltimoVuelo;

        public string FechaUltimoVuelo
        {
            get { return _fechaUltimoVuelo; }
            set { _fechaUltimoVuelo = value; }
        }

        private string _horaPrimerVuelo;

        public string HoraPrimerVuelo
        {
            get { return _horaPrimerVuelo; }
            set { _horaPrimerVuelo = value; }
        }

        private string _horaUltimoVuelo;

        public string HoraUltimoVuelo
        {
            get { return _horaUltimoVuelo; }
            set { _horaUltimoVuelo = value; }
        }

        private List<string> _flightNumbers;

        public List<string> FlightNumbers
        {
            get { return _flightNumbers; }
            set { _flightNumbers = value; }
        }

        public bool IsInternacional { get; set; }
    }
}
