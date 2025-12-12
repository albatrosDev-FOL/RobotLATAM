using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross.BD
{
    public class Ticket
    {
        private int _FileDetailId;
        private int _SupplierId;
        private string _SerieNumber;
        private string _TicketNumber;
        private int _IsConjunted;
        private int _IsChecked;
        private int _IsElectronic;
        private int _SpecialStock;

        public int FileDetailId { get => _FileDetailId; set => _FileDetailId = value; }
        public int SupplierId { get => _SupplierId; set => _SupplierId = value; }
        public string SerieNumber { get => _SerieNumber; set => _SerieNumber = value; }
        public string TicketNumber { get => _TicketNumber; set => _TicketNumber = value; }
        public int IsConjunted { get => _IsConjunted; set => _IsConjunted = value; }
        public int IsChecked { get => _IsChecked; set => _IsChecked = value; }
        public int IsElectronic { get => _IsElectronic; set => _IsElectronic = value; }
        public int SpecialStock { get => _SpecialStock; set => _SpecialStock = value; }
    }
}
