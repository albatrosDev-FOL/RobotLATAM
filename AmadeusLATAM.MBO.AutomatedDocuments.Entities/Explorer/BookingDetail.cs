using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class BookingDetail
    {
        public string id { get; set; }
        public string date { get; set; }
        public string status { get; set; }
        public DTO.Agency agency { get; set; }
        public string logo { get; set; }
        public Company company { get; set; }
        public Customer customer { get; set; }
        public string email { get; set; }
        public string number { get; set; }
        public string resolution { get; set; }
        public Fees total { get; set; }
        public Fees fees { get; set; }
        public FormOfPayment formOfPayment { get; set; }
        public List<Passenger> passengers { get; set; }
        public List<Item> items { get; set; }
        public List<CostCenter> costCenters { get; set; }
        public List<string> tripReasons { get; set; }
        public List<UserDefinedDataField> userDefinedDataFields { get; set; }
        public string name { get; set; }
        public string notificationType { get; set; }
        public string styles { get; set; }
       
    }
}
