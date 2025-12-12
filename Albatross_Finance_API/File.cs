using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public class File
    {
        private int _Id;
        private DateTime _CreationDate;
        private string _PNR;
        private int _AgencyBranchId;
        private string _UserCode;
        private string _FileStateId;
        private string _CoinIATACode;
        private string _IATACode;
        private string _Observation;
        private int _EmpSalesmanId;
        private int _EmpAgentId;
        private int _SalesTypeId;
        private string _ServiceOrder;
        private int _DestinationID;
        private bool _BillComplete;
        private bool _Reference;
        private DateTime _InvoiceDate;
        private DateTime _ExpirationDate;
        private int _IDCompany;
        private double _TotalInvoice;
        private double _Trm;
        private string _DocumentNumber;
        private string _ComputerName;

        public int Id { get => _Id; set => _Id = value; }
        public DateTime CreationDate { get => _CreationDate; set => _CreationDate = value; }
        public string PNR { get => _PNR; set => _PNR = value; }
        public int AgencyBranchId { get => _AgencyBranchId; set => _AgencyBranchId = value; }
        public string UserCode { get => _UserCode; set => _UserCode = value; }
        public string FileStateId { get => _FileStateId; set => _FileStateId = value; }
        public string CoinIATACode { get => _CoinIATACode; set => _CoinIATACode = value; }
        public string IATACode { get => _IATACode; set => _IATACode = value; }
        public string Observation { get => _Observation; set => _Observation = value; }
        public int EmpSalesmanId { get => _EmpSalesmanId; set => _EmpSalesmanId = value; }
        public int EmpAgentId { get => _EmpAgentId; set => _EmpAgentId = value; }
        public int SalesTypeId { get => _SalesTypeId; set => _SalesTypeId = value; }
        public string ServiceOrder { get => _ServiceOrder; set => _ServiceOrder = value; }
        public int DestinationID { get => _DestinationID; set => _DestinationID = value; }
        public bool BillComplete { get => _BillComplete; set => _BillComplete = value; }
        public bool Reference { get => _Reference; set => _Reference = value; }
        public DateTime InvoiceDate { get => _InvoiceDate; set => _InvoiceDate = value; }
        public DateTime ExpirationDate { get => _ExpirationDate; set => _ExpirationDate = value; }
        public int IDCompany { get => _IDCompany; set => _IDCompany = value; }
        public double TotalInvoice { get => _TotalInvoice; set => _TotalInvoice = value; }
        public double Trm { get => _Trm; set => _Trm = value; }
        public string DocumentNumber { get => _DocumentNumber; set => _DocumentNumber = value; }
        public string ComputerName { get => _ComputerName; set => _ComputerName = value; }
    }
}
