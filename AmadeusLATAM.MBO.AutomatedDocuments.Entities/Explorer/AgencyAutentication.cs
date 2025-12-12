using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class AgencyAutentication
    {
        public string id { get; set; }
        public string token { get; set; }
        public Profile profile { get; set; }
        public GoogleApi googleApi { get; set; }
        public LookAndFeel lookAndFeel { get; set; }
        public SocialNetworks socialNetworks { get; set; }
        public Benefits benefits { get; set; }
        public List<string> corporateDiscounts { get; set; }
        public EPaymentOption corporatePaymentOption { get; set; }
        public EPaymentOption leisurePaymentOption { get; set; }
        public bool emissionFeePermission { get; set; }
        public bool autoLimit { get; set; }
        public List<PaymentProvider> paymentProviders { get; set; }
        public List<string> creditCardFranchises { get; set; }
        public Permissions permissions { get; set; }
        public TaxConfig taxConfig { get; set; }
        public List<MenuOption> menuOptions { get; set; }
        public List<IdentityProviderConnection> identityProviderConnections { get; set; }
        public List<CalendarRestriction> calendarRestrictions { get; set; }
        public List<AirConnection> airConnections { get; set; }
        public List<PaymentProviderConnection> paymentProviderConnections { get; set; }
        public List<ChatConnection> chatConnections { get; set; }
        public List<Remark> remarks { get; set; }
        public List<CarConnection> carConnections { get; set; }
        public string acceptedBines { get; set; }
        public List<string> domains { get; set; }
        public ExternalUrls externalUrls { get; set; }
        public PaymentInformation paymentInformation { get; set; }
        public string feePaymentConfig { get; set; }
        public FlightsCriteriaConfiguration flightsCriteriaConfiguration { get; set; }
        public Billing billing { get; set; }
        public Providers providers { get; set; }
        public string mainCompanyId { get; set; }
        public List<CreditCard> creditCards { get; set; }
    }
}
