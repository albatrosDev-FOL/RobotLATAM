using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public class SalesMan
    {
        private string _Name;
        private int _EmployeeID;
        private int _Id;
        private string _DocumentNumber;
        private string _Phone;
        private string _Address;
        private string _FirstName;
        private string _LastName;
        private int _EconomicActivity;
        private int _VerificationDigit;
        private int _ElectronicBilling;
        private string _CityIataCode;
        private string _CountryID;
        private int _DocumentTypeID;
        private string _FullName;

        public string Name { get => _Name; set => _Name = value; }
        public int EmployeeID { get => _EmployeeID; set => _EmployeeID = value; }
        public int Id { get => _Id; set => _Id = value; }
        public string DocumentNumber { get => _DocumentNumber; set => _DocumentNumber = value; }
        public string Phone { get => _Phone; set => _Phone = value; }
        public string Address { get => _Address; set => _Address = value; }
        public string FirstName { get => _FirstName; set => _FirstName = value; }
        public string LastName { get => _LastName; set => _LastName = value; }
        public int EconomicActivity { get => _EconomicActivity; set => _EconomicActivity = value; }
        public int VerificationDigit { get => _VerificationDigit; set => _VerificationDigit = value; }
        public int ElectronicBilling { get => _ElectronicBilling; set => _ElectronicBilling = value; }
        public string CityIataCode { get => _CityIataCode; set => _CityIataCode = value; }
        public string CountryID { get => _CountryID; set => _CountryID = value; }
        public int DocumentTypeID { get => _DocumentTypeID; set => _DocumentTypeID = value; }
        public string FullName { get => _FullName; set => _FullName = value; }
    }
}
