using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Passenger
    {
        private int _PassengerId;
        private string _PaxType;
        private string _FirstName;
        private string _LastName;
        private string _Phone;
        private string _Email;
        private string _DocumentNumber;
        private string _DocumentDescription;
        private int _ConfigurationDocumentId;
        private string _Nationality;
        private string _NationalityDescription;
        private int _Age;
        private string _DOB;
        private int _DocumentType;
        private string _FrequentFlyer;
        private string _FrequentFlyerAirline;


        public int PassengerId { get => _PassengerId; set => _PassengerId = value; }
        public string PaxType { get => _PaxType; set => _PaxType = value; }
        public string FirstName { get => _FirstName; set => _FirstName = value; }
        public string LastName { get => _LastName; set => _LastName = value; }
        public string Phone { get => _Phone; set => _Phone = value; }
        public string Email { get => _Email; set => _Email = value; }
        public string DocumentNumber { get => _DocumentNumber; set => _DocumentNumber = value; }
        public string DocumentDescription { get => _DocumentDescription; set => _DocumentDescription = value; }
        public int ConfigurationDocumentId { get => _ConfigurationDocumentId; set => _ConfigurationDocumentId = value; }
        public string Nationality { get => _Nationality; set => _Nationality = value; }
        public string NationalityDescription { get => _NationalityDescription; set => _NationalityDescription = value; }
        public int Age { get => _Age; set => _Age = value; }
        public string DOB { get => _DOB; set => _DOB = value; }
        public int DocumentType { get => _DocumentType; set => _DocumentType = value; }
        public string FrequentFlyer { get => _FrequentFlyer; set => _FrequentFlyer = value; }
        public string FrequentFlyerAirline { get => _FrequentFlyerAirline; set => _FrequentFlyerAirline = value; }
    }
}
