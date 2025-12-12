using System;
using System.Collections.Generic;

namespace Albatross_API_Convert
{
    public class Reservations
    {
        private List<Sector> _Sectors;
        private Price _Price;
        private List<Ticket> _Tickets;
        private List<AirFareCondition> _AirFareConditions;
        private string _ValidatingCarrier;
        private List<Airline> _Airlines;
        private List<Airport> _Airports;
        private List<PassengerPrice> _PassengerPrices;
        private bool _HasPrivateFare;
        private DateTime _TTL;
        private bool _SeatMapAvailable;
        private bool _IsExchangeImplemented;
        private bool _SplitPaymentBySource;
        private bool _IsTicketLess;
        private bool _IsAncillaryEnabled;
        private int _AirOptionType;
        private DateTime _CancelAndVoidDateTime;
        private bool _NeedUpdate;
        private string _BookingSource;
        private string _Provider;
        private bool _IsUpselledMultiSource;
        private bool _AirFareOptimize;
        private string _OwnerUsername;
        private string _Status;
        private List<Passenger> _Passengers;
        private string _ReferenceCode;
        private string _ReservationType;
        private int _Id;
        private int _TravelItineraryId;
        private string _SupplierReferenceCode;
        private DateTime _CreatedDate;
        private DateTime _ConfirmedDate;

        private Roe _Roe;
        private BranchCode _BranchCode;
        private Supplier _Supplier;
        private List<CenterCost> _CenterCosts;

        /* HOTEL */
        private Hotel _Hotel;   
        private DateTime _Checkin;
        private DateTime _Checkout;
        private string _DestinationName;
        private List<Room> _Rooms;
        private dynamic _CancellationPolicies; // se usa tipo dynamic porque para hoteles es List<CancellationPolicyHotel> y para vehicles es string
        private string _CommentContract;
        private bool _IsPricePerRoom;
        private ThirdPartySupplier _ThirdPartySupplier;
        private bool _MicroStay;

        /* VEHICLE */
        private DateTime _PickupDateTime;
        private DateTime _DropOffDateTime;
        private Company _Company;
        private PickupLocation _PickupLocation;
        private DropOffLocation _DropOffLocation;
        private string _RateDescription;
        private List<RateInclusion> _RateInclusions;
        private string _ConfirmationNumber;
        private bool _IsPayNow;
        private bool _TaxesPayableAtDestination;
        private int _TotalPricePayNow;
        private Vehicle _Vehicle;
        private bool _IsPromo;

        /* TRAVEL EXTRA */
        private TravelExtra _TravelExtra;
        private ReservationInfo _ReservationInfo;
        private string _DestinationType;
        private string _DestinationCode;
        private int? _Quantity;

        public List<Sector> Sectors { get => _Sectors; set => _Sectors = value; }
        public Price Price { get => _Price; set => _Price = value; }
        public List<Ticket> Tickets { get => _Tickets; set => _Tickets = value; }
        public List<AirFareCondition> AirFareConditions { get => _AirFareConditions; set => _AirFareConditions = value; }
        public string ValidatingCarrier { get => _ValidatingCarrier; set => _ValidatingCarrier = value; }
        public List<Airline> Airlines { get => _Airlines; set => _Airlines = value; }
        public List<Airport> Airports { get => _Airports; set => _Airports = value; }
        public List<PassengerPrice> PassengerPrices { get => _PassengerPrices; set => _PassengerPrices = value; }
        public bool HasPrivateFare { get => _HasPrivateFare; set => _HasPrivateFare = value; }
        public DateTime TTL { get => _TTL; set => _TTL = value; }
        public bool SeatMapAvailable { get => _SeatMapAvailable; set => _SeatMapAvailable = value; }
        public bool IsExchangeImplemented { get => _IsExchangeImplemented; set => _IsExchangeImplemented = value; }
        public bool SplitPaymentBySource { get => _SplitPaymentBySource; set => _SplitPaymentBySource = value; }
        public bool IsTicketLess { get => _IsTicketLess; set => _IsTicketLess = value; }
        public bool IsAncillaryEnabled { get => _IsAncillaryEnabled; set => _IsAncillaryEnabled = value; }
        public int AirOptionType { get => _AirOptionType; set => _AirOptionType = value; }
        public DateTime CancelAndVoidDateTime { get => _CancelAndVoidDateTime; set => _CancelAndVoidDateTime = value; }
        public bool NeedUpdate { get => _NeedUpdate; set => _NeedUpdate = value; }
        public string BookingSource { get => _BookingSource; set => _BookingSource = value; }
        public string Provider { get => _Provider; set => _Provider = value; }
        public bool IsUpselledMultiSource { get => _IsUpselledMultiSource; set => _IsUpselledMultiSource = value; }
        public bool AirFareOptimize { get => _AirFareOptimize; set => _AirFareOptimize = value; }
        public string OwnerUsername { get => _OwnerUsername; set => _OwnerUsername = value; }
        public string Status { get => _Status; set => _Status = value; }
        public List<Passenger> Passengers { get => _Passengers; set => _Passengers = value; }
        public string ReferenceCode { get => _ReferenceCode; set => _ReferenceCode = value; }
        public string ReservationType { get => _ReservationType; set => _ReservationType = value; }
        public int Id { get => _Id; set => _Id = value; }
        public int TravelItineraryId { get => _TravelItineraryId; set => _TravelItineraryId = value; }
        public string SupplierReferenceCode { get => _SupplierReferenceCode; set => _SupplierReferenceCode = value; }
        public DateTime CreatedDate { get => _CreatedDate; set => _CreatedDate = value; }
        public DateTime ConfirmedDate { get => _ConfirmedDate; set => _ConfirmedDate = value; }
        public Roe Roe { get => _Roe; set => _Roe = value; }
        public BranchCode BranchCode { get => _BranchCode; set => _BranchCode = value; }
        public Supplier Supplier { get => _Supplier; set => _Supplier = value; }        
        public List<CenterCost> CenterCosts { get => _CenterCosts; set => _CenterCosts = value; }
        
        /* HOTEL */
        public Hotel Hotel { get => _Hotel; set => _Hotel = value; }
        public DateTime Checkin { get => _Checkin; set => _Checkin = value; }
        public DateTime Checkout { get => _Checkout; set => _Checkout = value; }
        public string DestinationName { get => _DestinationName; set => _DestinationName = value; }
        public List<Room> Rooms { get => _Rooms; set => _Rooms = value; }
        public dynamic CancellationPolicies { get => _CancellationPolicies; set => _CancellationPolicies = value; }
        public string CommentContract { get => _CommentContract; set => _CommentContract = value; }
        public bool IsPricePerRoom { get => _IsPricePerRoom; set => _IsPricePerRoom = value; }
        public ThirdPartySupplier ThirdPartySupplier { get => _ThirdPartySupplier; set => _ThirdPartySupplier = value; }
        public bool MicroStay { get => _MicroStay; set => _MicroStay = value; }

        /* VEHICLE */
        public DateTime PickupDateTime { get => _PickupDateTime; set => _PickupDateTime = value; }
        public DateTime DropOffDateTime { get => _DropOffDateTime; set => _DropOffDateTime = value; }
        public Company Company { get => _Company; set => _Company = value; }
        public PickupLocation PickupLocation { get => _PickupLocation; set => _PickupLocation = value; }
        public DropOffLocation DropOffLocation { get => _DropOffLocation; set => _DropOffLocation = value; }
        public string RateDescription { get => _RateDescription; set => _RateDescription = value; }
        public List<RateInclusion> RateInclusions { get => _RateInclusions; set => _RateInclusions = value; }
        public string ConfirmationNumber { get => _ConfirmationNumber; set => _ConfirmationNumber = value; }
        public bool IsPayNow { get => _IsPayNow; set => _IsPayNow = value; }
        public bool TaxesPayableAtDestination { get => _TaxesPayableAtDestination; set => _TaxesPayableAtDestination = value; }
        public int TotalPricePayNow { get => _TotalPricePayNow; set => _TotalPricePayNow = value; }
        public Vehicle Vehicle { get => _Vehicle; set => _Vehicle = value; }
        public bool IsPromo { get => _IsPromo; set => _IsPromo = value; }
        public TravelExtra TravelExtra { get => _TravelExtra; set => _TravelExtra = value; }
        public ReservationInfo ReservationInfo { get => _ReservationInfo; set => _ReservationInfo = value; }
        public string DestinationType { get => _DestinationType; set => _DestinationType = value; }
        public string DestinationCode { get => _DestinationCode; set => _DestinationCode = value; }
        public int? Quantity { get => _Quantity; set => _Quantity = value; }
    }
}