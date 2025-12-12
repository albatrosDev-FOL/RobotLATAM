using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross.BD
{
    public class File
    {
        private int _CustomerId;
        private string _CreationDate;
        private string _PNR;
        private int _AgencyBranchId;
        private string _UserCode;
        private int _FileStateId;
        private string _CoinIATACode;
        private int _DestinationId;
        private int _EmpAgentId;
        private int _EmpSalesmanId;
        private string _Observation;
        private int _SalesTypeId ;
        private int _DocStatus;
        private string _ServiceOrder;
        private string _OID;

        public int CustomerId { get => _CustomerId; set => _CustomerId = value; }
        public string CreationDate { get => _CreationDate; set => _CreationDate = value; }
        public string PNR { get => _PNR; set => _PNR = value; }
        public int AgencyBranchId { get => _AgencyBranchId; set => _AgencyBranchId = value; }
        public string UserCode { get => _UserCode; set => _UserCode = value; }
        public int FileStateId { get => _FileStateId; set => _FileStateId = value; }
        public string CoinIATACode { get => _CoinIATACode; set => _CoinIATACode = value; }
        public int DestinationId { get => _DestinationId; set => _DestinationId = value; }
        public int EmpAgentId { get => _EmpAgentId; set => _EmpAgentId = value; }
        public int EmpSalesmanId { get => _EmpSalesmanId; set => _EmpSalesmanId = value; }
        public string Observation { get => _Observation; set => _Observation = value; }
        public int SalesTypeId { get => _SalesTypeId; set => _SalesTypeId = value; }
        public int DocStatus { get => _DocStatus; set => _DocStatus = value; }
        public string ServiceOrder { get => _ServiceOrder; set => _ServiceOrder = value; }
        public string OID { get => _OID; set => _OID = value; }
    }
}
