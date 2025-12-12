using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public class TicketDetail
    {
        private int _Id;
          private int _FileDetailId;
          private int _SupplierId;
          private string _SerieNumber;
          private string _TicketNumber;
          private bool _IsConjunted;
          private bool _IsChecked;
          private bool _IsElectronic;
          private int _Element;
          private string _SecondTicket;
          private double _SecondValue;
          private string _StockSpecialId;
          private string _IataCode;
          private int _CouponNumber;

        public int Id { get => _Id; set => _Id = value; }
        public int FileDetailId { get => _FileDetailId; set => _FileDetailId = value; }
        public int SupplierId { get => _SupplierId; set => _SupplierId = value; }
        public string SerieNumber { get => _SerieNumber; set => _SerieNumber = value; }
        public string TicketNumber { get => _TicketNumber; set => _TicketNumber = value; }
        public bool IsConjunted { get => _IsConjunted; set => _IsConjunted = value; }
        public bool IsChecked { get => _IsChecked; set => _IsChecked = value; }
        public bool IsElectronic { get => _IsElectronic; set => _IsElectronic = value; }
        public int Element { get => _Element; set => _Element = value; }
        public string SecondTicket { get => _SecondTicket; set => _SecondTicket = value; }
        public double SecondValue { get => _SecondValue; set => _SecondValue = value; }
        public string StockSpecialId { get => _StockSpecialId; set => _StockSpecialId = value; }
        public string IataCode { get => _IataCode; set => _IataCode = value; }
        public int CouponNumber { get => _CouponNumber; set => _CouponNumber = value; }
    }
}
