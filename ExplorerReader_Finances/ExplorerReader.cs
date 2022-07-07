using AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ExplorerReader_Finances
{
    public class ExplorerReader
    {
        private AgencyAutentication AutenticarAgencia()
        {
            ExplorerServices exServ = new ExplorerServices();

            Dictionary<string, string> headers = new Dictionary<string, string>();

            headers.Add("Origin", "https://colombia.booktofly.net");

            var agencyAutentication = exServ.InvocarPorGet<AgencyAutentication>("https://management-test.booktofly.net/api/agency", null, headers);

            return agencyAutentication;

        }

        private LoginAutentication LoginAgencia()
        {
            ExplorerServices exServ = new ExplorerServices();

            Dictionary<string, string> headers = new Dictionary<string, string>();

            var agencyAutentication = AutenticarAgencia();

            headers.Add("Bearer Token", agencyAutentication.token);

            Credentials credentials = new Credentials { userName = "juan.estrada@booktofly.com.co", password = "UkdjOP09*" };

            exServ.token = agencyAutentication.token;

            var agencyAutenticationLogin = exServ.InvocarPorPost<LoginAutentication>("https://auth-test.booktofly.net/api/auth/login", credentials, null);

            return agencyAutenticationLogin;

        }

        private Booking ObtenerReservas()
        {
            ExplorerServices exServ = new ExplorerServices();

            Dictionary<string, object> parameters = new Dictionary<string, object>();

            parameters.Add("startDate", "2022-06-29T05:00:00.000Z");

            parameters.Add("endDate", "2022-06-29T05:10:59.000Z");

            LoginAutentication loginAutentication = LoginAgencia();

            exServ.token = loginAutentication.token;

            var bookings = exServ.InvocarPorGet<Booking>("https://management-test.booktofly.net/api/receipts", parameters, null);

            return bookings;

        }

        public List<BookingDetail> ObtenerDetalleReservas()
        {
            ExplorerServices exServ = new ExplorerServices();

            List<BookingDetail> lstBookingDetail = new List<BookingDetail>();

            Dictionary<string, object> parameters = new Dictionary<string, object>();

            Booking booking = ObtenerReservas();

            LoginAutentication loginAutentication = LoginAgencia();

            exServ.token = loginAutentication.token;

            foreach (var item in booking.receipts)
            {
                var bookings = exServ.InvocarPorGet<BookingDetail>("https://management-test.booktofly.net/api/receipts/"+item.id);

                lstBookingDetail.Add(bookings);
            }
                       

            return lstBookingDetail;

        }
    }
}
