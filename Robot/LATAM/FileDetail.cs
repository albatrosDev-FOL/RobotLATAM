using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Robot
{
    public class FileDetail

    {
        private int _ProductId;
        private double _FareWithTaxes;
        private double _FareWithOutTaxes;
        private string _AmadeusValidationValue;
        private int _FileId;
        private double _TMR;
        private string _PaxFirstName;
        private string _PaxLastName;
        private string _PaxType;
        private int _CEmyId;
        private int _CReasonCodeId;
        private int _CCostCenterId;
        private int _ProductStateId;
        private int _DestinationID;
        private int _SupplierId;
        private int _PriceRefID;
        private double _ReferenceValue;
        private string _ReferenceDate;
        private int _PaymentModified;
        private double _ForeignFare;
        private string _TourCode;
        private double _ReferenceFareDIAN;
        private Boolean _estaEnConjuncion;
        private Boolean _esElcomjugado;
        private List<Itinerary> _itinerary;

        public int ProductId { get => _ProductId; set => _ProductId = value; }
        public double FareWithTaxes { get => _FareWithTaxes; set => _FareWithTaxes = value; }
        public double FareWithOutTaxes { get => _FareWithOutTaxes; set => _FareWithOutTaxes = value; }
        public string AmadeusValidationValue { get => _AmadeusValidationValue; set => _AmadeusValidationValue = value; }
        public int FileId { get => _FileId; set => _FileId = value; }
        public double TMR { get => _TMR; set => _TMR = value; }
        public string PaxFirstName { get => _PaxFirstName; set => _PaxFirstName = value; }
        public string PaxLastName { get => _PaxLastName; set => _PaxLastName = value; }
        public string PaxType { get => _PaxType; set => _PaxType = value; }
        public int CEmyId { get => _CEmyId; set => _CEmyId = value; }
        public int CReasonCodeId { get => _CReasonCodeId; set => _CReasonCodeId = value; }
        public int CCostCenterId { get => _CCostCenterId; set => _CCostCenterId = value; }
        public int ProductStateId { get => _ProductStateId; set => _ProductStateId = value; }
        public int DestinationID { get => _DestinationID; set => _DestinationID = value; }
        public int SupplierId { get => _SupplierId; set => _SupplierId = value; }
        public int PriceRefID { get => _PriceRefID; set => _PriceRefID = value; }
        public double ReferenceValue { get => _ReferenceValue; set => _ReferenceValue = value; }
        public string ReferenceDate { get => _ReferenceDate; set => _ReferenceDate = value; }
        public int PaymentModified { get => _PaymentModified; set => _PaymentModified = value; }
        public double ForeignFare { get => _ForeignFare; set => _ForeignFare = value; }
        public string TourCode { get => _TourCode; set => _TourCode = value; }
        public double ReferenceFareDIAN { get => _ReferenceFareDIAN; set => _ReferenceFareDIAN = value; }
        public bool EstaEnConjuncion { get => _estaEnConjuncion; set => _estaEnConjuncion = value; }
        public bool EsElcomjugado { get => _esElcomjugado; set => _esElcomjugado = value; }
        public List<Itinerary> Itinerary { get => _itinerary; set => _itinerary = value; }
    }
}
