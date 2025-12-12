using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Itinerary
    {
        private int _Id;
        private string _Status;
        private string _PaymentStatus;
        private List<Reservations> _Reservations;
        private List<Payment> _Payments;
        private List<string> _Remarks;
        private DateTime _LastModification;
        private TotalPrice _TotalPrice;
        private Customer _Customer;
        private CreatedBy _CreatedBy;
        private AgencyOperator _AgencyOperator;
        private Agent _Agent;
        private TotalCost _TotalCost;
        private TotalApprovedPayments _TotalApprovedPayments;
        private CheckoutFee _CheckoutFee;
        private CheckoutFee _CheckoutDiscount;
        private AgencyInformation _AgencyInformation;
        private DateTime _CreatedDate;

        public int Id { get => _Id; set => _Id = value; }
        public string Status { get => _Status; set => _Status = value; }
        public string PaymentStatus { get => _PaymentStatus; set => _PaymentStatus = value; }
        public List<Reservations> Reservations { get => _Reservations; set => _Reservations = value; }
        public List<Payment> Payments { get => _Payments; set => _Payments = value; }
        public List<string> Remarks { get => _Remarks; set => _Remarks = value; }
        public DateTime LastModification { get => _LastModification; set => _LastModification = value; }
        public TotalPrice TotalPrice { get => _TotalPrice; set => _TotalPrice = value; }
        public Customer Customer { get => _Customer; set => _Customer = value; }
        public CreatedBy CreatedBy { get => _CreatedBy; set => _CreatedBy = value; }
        public AgencyOperator AgencyOperator { get => _AgencyOperator; set => _AgencyOperator = value; }
        public Agent Agent { get => _Agent; set => _Agent = value; }
        public TotalCost TotalCost { get => _TotalCost; set => _TotalCost = value; }
        public TotalApprovedPayments TotalApprovedPayments { get => _TotalApprovedPayments; set => _TotalApprovedPayments = value; }
        public CheckoutFee CheckoutFee { get => _CheckoutFee; set => _CheckoutFee = value; }
        public CheckoutFee CheckoutDiscount { get => _CheckoutDiscount; set => _CheckoutDiscount = value; }
        public AgencyInformation AgencyInformation { get => _AgencyInformation; set => _AgencyInformation = value; }
        public DateTime CreatedDate { get => _CreatedDate; set => _CreatedDate = value; }
    }
}
