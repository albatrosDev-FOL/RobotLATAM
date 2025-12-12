using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public  class Filedetails
    {
        private int _Id;
        private int _ProductId;
        private double _FareWithTaxes;
        private double _Fare;
        private string _AmadeusValidationValue;
        private int _FileId;
        private double _TMR;
        private string _PaxFirstName;
        private string _PaxLastName;
        private string _PaxType;
        private int _CEmyId;
        private int _CReasonCodeId;
        private int _CCostCenterId;
        private int _SupplierId;
        private string _Facturar;
        private string _ReasonCodeDesc;
        private string _CostCenterDesc;
        private string _EmployeeIDDesc;
        private string _ReferenceValue;
        private DateTime _ReferenceDate;
        private string _PaymentModified;
        private string _SegmentAssociations;
        private double _ForeignFare;
        private string _TourCode;
        private string _SupplierName;
        private string _CommisionCodeId;
        private string _CommisionCode;
        private int _ServiceSupplierID;
        private string _ServiceSupplierName;
        private List<FileTax> _FileTaxes;
        private TicketDetail _TicketDetail;
        private List<Itinerary> _Itineraries;
        private List<Payment> _Payments;
        private string _SubProductName;
        private int _SubProductId;
        private int _ProductTypeId;

        public int Id { get => _Id; set => _Id = value; }
        public int ProductId { get => _ProductId; set => _ProductId = value; }
        public double FareWithTaxes { get => _FareWithTaxes; set => _FareWithTaxes = value; }
        public double Fare { get => _Fare; set => _Fare = value; }
        public string AmadeusValidationValue { get => _AmadeusValidationValue; set => _AmadeusValidationValue = value; }
        public int FileId { get => _FileId; set => _FileId = value; }
        public double TMR { get => _TMR; set => _TMR = value; }
        public string PaxFirstName { get => _PaxFirstName; set => _PaxFirstName = value; }
        public string PaxLastName { get => _PaxLastName; set => _PaxLastName = value; }
        public string PaxType { get => _PaxType; set => _PaxType = value; }
        public int CEmyId { get => _CEmyId; set => _CEmyId = value; }
        public int CReasonCodeId { get => _CReasonCodeId; set => _CReasonCodeId = value; }
        public int CCostCenterId { get => _CCostCenterId; set => _CCostCenterId = value; }
        public int SupplierId { get => _SupplierId; set => _SupplierId = value; }
        public string Facturar { get => _Facturar; set => _Facturar = value; }
        public string ReasonCodeDesc { get => _ReasonCodeDesc; set => _ReasonCodeDesc = value; }
        public string CostCenterDesc { get => _CostCenterDesc; set => _CostCenterDesc = value; }
        public string EmployeeIDDesc { get => _EmployeeIDDesc; set => _EmployeeIDDesc = value; }
        public string ReferenceValue { get => _ReferenceValue; set => _ReferenceValue = value; }
        public DateTime ReferenceDate { get => _ReferenceDate; set => _ReferenceDate = value; }
        public string PaymentModified { get => _PaymentModified; set => _PaymentModified = value; }
        public string SegmentAssociations { get => _SegmentAssociations; set => _SegmentAssociations = value; }
        public double ForeignFare { get => _ForeignFare; set => _ForeignFare = value; }
        public string TourCode { get => _TourCode; set => _TourCode = value; }
        public string SupplierName { get => _SupplierName; set => _SupplierName = value; }
        public string CommisionCodeId { get => _CommisionCodeId; set => _CommisionCodeId = value; }
        public string CommisionCode { get => _CommisionCode; set => _CommisionCode = value; }
        public int ServiceSupplierID { get => _ServiceSupplierID; set => _ServiceSupplierID = value; }
        public string ServiceSupplierName { get => _ServiceSupplierName; set => _ServiceSupplierName = value; }
        public List<FileTax> FileTaxes { get => _FileTaxes; set => _FileTaxes = value; }
        public TicketDetail TicketDetail { get => _TicketDetail; set => _TicketDetail = value; }
        public List<Itinerary> Itineraries { get => _Itineraries; set => _Itineraries = value; }
        public List<Payment> Payments { get => _Payments; set => _Payments = value; }
        public string SubProductName { get => _SubProductName; set => _SubProductName = value; }
        public int SubProductId { get => _SubProductId; set => _SubProductId = value; }
        public int ProductTypeId { get => _ProductTypeId; set => _ProductTypeId = value; }
    }
}
