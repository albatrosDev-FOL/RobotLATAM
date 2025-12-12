using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public class CustomerA
    {
        private string _IdCustomer;
        private string _ReasonCode;
        private string _CostCenter;
        private string _Employees;
        private string _SalesManID;
        private string _AgentID;
        private string _FirstVigency;
        private string _SecondVigency;
        private string _ConditionOfSale;
        private string _CreditCuota;
        private string _CustomerTypeID;
        private string _CustomerGroupID;
        private string _AddressOfCostCenter;
        private string _ValidateCup;
        private string _CreationDate;
        private string _ThirdVigency;
        private string _CreditDays;
        private string _ZoneID;
        private List<CostCenterA> _CostCenters;
        private List<IDEmployee> _IdEmployees;
        private List<ReasonCode> _ReasonCodes;
        private List<Branch> _Branches;
        private List<PaymentCard> _PaymentCards;
        private SalesMan _SalesMan;
        private SalesMan _Agent;
        private Boolean _Enabled;
        private Boolean _OrderOnWatch;
        private double _CreditAvailableQuota;
        private int _Id;
        private string _DocumentNumber;
        private string _Phone;
        private string _Address;
        private string _FirstName;
        private string _LastName;
        private int _EconomicActivity;
        private int _VerificationDigit;
        private Boolean _ElectronicBilling;
        private string _CityIataCode;
        private int _CountryID;
        private int _DocumentTypeID;
        private string _FullName;

        public string IdCustomer { get => _IdCustomer; set => _IdCustomer = value; }
        public string ReasonCode { get => _ReasonCode; set => _ReasonCode = value; }
        public string CostCenter { get => _CostCenter; set => _CostCenter = value; }
        public string Employees { get => _Employees; set => _Employees = value; }
        public string SalesManID { get => _SalesManID; set => _SalesManID = value; }
        public string AgentID { get => _AgentID; set => _AgentID = value; }
        public string FirstVigency { get => _FirstVigency; set => _FirstVigency = value; }
        public string SecondVigency { get => _SecondVigency; set => _SecondVigency = value; }
        public string ConditionOfSale { get => _ConditionOfSale; set => _ConditionOfSale = value; }
        public string CreditCuota { get => _CreditCuota; set => _CreditCuota = value; }
        public string CustomerTypeID { get => _CustomerTypeID; set => _CustomerTypeID = value; }
        public string CustomerGroupID { get => _CustomerGroupID; set => _CustomerGroupID = value; }
        public string AddressOfCostCenter { get => _AddressOfCostCenter; set => _AddressOfCostCenter = value; }
        public string ValidateCup { get => _ValidateCup; set => _ValidateCup = value; }
        public string CreationDate { get => _CreationDate; set => _CreationDate = value; }
        public string ThirdVigency { get => _ThirdVigency; set => _ThirdVigency = value; }
        public string CreditDays { get => _CreditDays; set => _CreditDays = value; }
        public string ZoneID { get => _ZoneID; set => _ZoneID = value; }
        public List<CostCenterA> CostCenters { get => _CostCenters; set => _CostCenters = value; }
        public List<IDEmployee> IdEmployees { get => _IdEmployees; set => _IdEmployees = value; }
        public SalesMan SalesMan { get => _SalesMan; set => _SalesMan = value; }
        public SalesMan Agent { get => _Agent; set => _Agent = value; }
        public bool Enabled { get => _Enabled; set => _Enabled = value; }
        public bool OrderOnWatch { get => _OrderOnWatch; set => _OrderOnWatch = value; }
        public double CreditAvailableQuota { get => _CreditAvailableQuota; set => _CreditAvailableQuota = value; }
        public int Id { get => _Id; set => _Id = value; }
        public string DocumentNumber { get => _DocumentNumber; set => _DocumentNumber = value; }
        public string Phone { get => _Phone; set => _Phone = value; }
        public string Address { get => _Address; set => _Address = value; }
        public string FirstName { get => _FirstName; set => _FirstName = value; }
        public string LastName { get => _LastName; set => _LastName = value; }
        public int EconomicActivity { get => _EconomicActivity; set => _EconomicActivity = value; }
        public int VerificationDigit { get => _VerificationDigit; set => _VerificationDigit = value; }
        public bool ElectronicBilling { get => _ElectronicBilling; set => _ElectronicBilling = value; }
        public string CityIataCode { get => _CityIataCode; set => _CityIataCode = value; }
        public int CountryID { get => _CountryID; set => _CountryID = value; }
        public int DocumentTypeID { get => _DocumentTypeID; set => _DocumentTypeID = value; }
        public string FullName { get => _FullName; set => _FullName = value; }
        internal List<ReasonCode> ReasonCodes { get => _ReasonCodes; set => _ReasonCodes = value; }
        internal List<Branch> Branches { get => _Branches; set => _Branches = value; }
        internal List<PaymentCard> PaymentCards { get => _PaymentCards; set => _PaymentCards = value; }
    }
}
