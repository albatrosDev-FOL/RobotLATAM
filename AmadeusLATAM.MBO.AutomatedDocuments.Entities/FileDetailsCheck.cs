using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class FileDetailsCheck
    {
        int _FileDetailId;
        string _PaxFirstName;
        string _PaxLastName;
        string _PaxType;
        decimal _FareWithTaxes;
        decimal _Fare;
        decimal _FullFare;
        decimal _LowFare;
        string _AmadeusValidationValue;
        int _SupplierId;
		int? _PriceRefID;
        int? _ModePayId;
        string _TourCode;
        decimal _ForeignFare;
        int _ProductStateId;
        int _SubProductId;
        int _ProductId;
        int _CReasoncodeId;
        int _CCostCenterId;
        bool _PaymentModified;
        string _TktType;
       // List<FileTaxes>_LFileTaxes;
        decimal _ReferenceValue;
        string _DocumentID;
        string _Direccion;
        string _Pasaporte;
        string _Telefono;
        string _tipoIdentiPax;
        string _identiPax;
        bool _isAir;
        decimal _AgyCommission;
        decimal _AgyCommissionVal;

        public bool isVenezuela { get; set; }

        public decimal TMR { get; set; }

        public decimal AgyCommission
        {
            get { return _AgyCommission; }
            set { _AgyCommission = value; }
        }

        public decimal AgyCommissionVal
        {
            get { return _AgyCommissionVal; }
            set { _AgyCommissionVal = value; }
        }


        public decimal ReferenceValue
        {
            get { return _ReferenceValue; }
            set { _ReferenceValue = value; }
        }


        public string TktType
        {
            get { return _TktType; }
            set { _TktType = value; }
        }


        ////////public List<FileTaxes> LFileTaxes
        ////////{
        ////////    get { return _LFileTaxes; }
        ////////    set { _LFileTaxes = value; }
        ////////}

        public int FileDetailId
        {
            get { return _FileDetailId; }
            set { _FileDetailId = value; }
        }

        public string PaxFirstName
        {
            get { return _PaxFirstName; }
            set { _PaxFirstName = value; }
        }

        public string PaxLastName
        {
            get { return _PaxLastName; }
            set { _PaxLastName = value; }
        }

        public bool IsAir
        {
            get { return _isAir; }
            set { _isAir = value; }
        }

        public string PaxType
        {
            get { return _PaxType; }
            set { _PaxType = value; }
        }

        public decimal FareWithTaxes
        {
            get { return _FareWithTaxes; }
            set { _FareWithTaxes = value; }
        }

        public decimal Fare
        {
            get { return _Fare; }
            set { _Fare = value; }
        }
        public decimal FullFare
        {
            get { return _FullFare; }
            set { _FullFare = value; }
        }

        public decimal LowFare
        {
            get { return _LowFare; }
            set { _LowFare = value; }
        }

        public string AmadeusValidationValue
        {
            get { return _AmadeusValidationValue; }
            set { _AmadeusValidationValue = value; }
        }

        public int SupplierId
        {
            get { return _SupplierId; }
            set { _SupplierId = value; }
        }
		public int? PriceRefID
		{
			get { return _PriceRefID; }
			set { _PriceRefID = value; }
		}

        public int? ModePayId
        {
            get { return _ModePayId; }
            set { _ModePayId = value; }
        }


        public string TourCode
        {
            get { return _TourCode; }
            set { _TourCode = value; }
        }

        public decimal ForeignFare
        {
            get { return _ForeignFare; }
            set { _ForeignFare = value; }
        }

        public int ProductStateId
        {
            get { return _ProductStateId; }
            set { _ProductStateId = value; }
        }

        public int SubProductId
        {
            get { return _SubProductId; }
            set { _SubProductId = value; }
        }

        public int ProductId
        {
            get { return _ProductId; }
            set { _ProductId = value; }
        }

        int _CEmyId;

        public int CEmyId
        {
            get { return _CEmyId; }
            set { _CEmyId = value; }
        }

        public int CReasoncodeId
        {
            get { return _CReasoncodeId; }
            set { _CReasoncodeId = value; }
        }

        public int CCostCenterId
        {
            get { return _CCostCenterId; }
            set { _CCostCenterId = value; }
        }

        public bool PaymentModified
        {
            get { return _PaymentModified; }
            set { _PaymentModified = value; }
        }

        public string DocumentID
        {
            get { return _DocumentID; }
            set { _DocumentID = value; }
        }
        public string Pasaporte
        {
            get { return _Pasaporte; }
            set { _Pasaporte = value; }
        }
        public string Direccion
        {
            get { return _Direccion; }
            set { _Direccion = value; }
        }
        public string Telefono
        {
            get { return _Telefono; }
            set { _Telefono = value; }
        }

        public string TipoIdentiPax { get => _tipoIdentiPax; set => _tipoIdentiPax = value; }
        public string IdentiPax { get => _identiPax; set => _identiPax = value; }
    }
}
