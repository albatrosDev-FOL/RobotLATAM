using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities.Explorer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Transactions;

namespace ExplorerReader_Finances
{
    public class ExplorerReader
    {

        #region Propiedades
        public int ExplorerConfigurationID { get; set; }
        public ExplorerListJsonxXML ExplorerListJsonXML { get; set; }
        public ExplorerDetailJsonxXML ExplorerDetail { get; set; }
        public ExplorerToken ExplorerToken { get; set; }
        public ExplorerConfiguration ExplorerConfigurations { get; set; }
        public ExplorerConfigurationHeaders ExplorerConfigurationHeader { get; set; }
        public long JSONID { get; set; }
        #endregion

        ExplorerServices exServ = new ExplorerServices();

        ExplorerRecordManagement explorerRecordManagement = new ExplorerRecordManagement();

        private AgencyAutentication AutenticarAgencia()
        {
            ExplorerConfigurationID = 1;

            try
            {
                DataTable header = explorerRecordManagement.GetExplorerConfigurationHeaders(ExplorerConfigurationID);
                ExplorerConfigurationHeader = new ExplorerConfigurationHeaders();
                ExplorerConfigurationHeader.ConfigurationHeadersID = Convert.ToInt32(header.Rows[0].ItemArray[0]);
                ExplorerConfigurationHeader.ConfigurationServiceID = Convert.ToInt32(header.Rows[0].ItemArray[1]);
                ExplorerConfigurationHeader.ExplorerHeaderKey = Convert.ToString(header.Rows[0].ItemArray[2]);
                ExplorerConfigurationHeader.ExplorerHeaderValue = Convert.ToString(header.Rows[0].ItemArray[3]);
                ExplorerConfigurationHeader.Description = Convert.ToString(header.Rows[0].ItemArray[4]);

                ExplorerConfigurations = ObtenerConfiguracion(ExplorerConfigurationID);

                Dictionary<string, string> headers = new Dictionary<string, string>();

                headers.Add(ExplorerConfigurationHeader.ExplorerHeaderKey, ExplorerConfigurationHeader.ExplorerHeaderValue);

                var agencyAutentication = exServ.InvocarPorGet<AgencyAutentication>(ExplorerConfigurations.ExplorerServiceURL, null, headers);

                return agencyAutentication;
            }
            catch (Exception e)
            {

                throw;
            }
        }

        private LoginAutentication LoginAgencia()
        {
    
            AgencyAutentication agencyAutentication = new AgencyAutentication();
            LoginAutentication agencyAutenticationLogin = new LoginAutentication();

            try
            {
                DataTable explorerToken = explorerRecordManagement.GetExplorerToken();

                ExplorerToken = new ExplorerToken();

                if (explorerToken.Rows.Count > 0)
                {
                    ExplorerToken.TokenId = Convert.ToInt64(explorerToken.Rows[0].ItemArray[0]);
                    ExplorerToken.TokenAutentication = Convert.ToString(explorerToken.Rows[0].ItemArray[1]);
                    ExplorerToken.TokenLoginReceipts = Convert.ToString(explorerToken.Rows[0].ItemArray[2]);
                    ExplorerToken.DateRangeInitial = Convert.ToDateTime(explorerToken.Rows[0].ItemArray[3]);
                    ExplorerToken.DateRangeFin = Convert.ToDateTime(explorerToken.Rows[0].ItemArray[4]);
                    ExplorerToken.TokenState = Convert.ToBoolean(explorerToken.Rows[0].ItemArray[5]);
                    ExplorerToken.SaveDate = Convert.ToDateTime(explorerToken.Rows[0].ItemArray[6]);
                }


                if (!ExplorerToken.TokenState)
                {
                    agencyAutentication = AutenticarAgencia();

                    ExplorerConfigurationID = 2;

                    ExplorerConfigurations = ObtenerConfiguracion(ExplorerConfigurationID);

                    Credentials credentials = new Credentials { userName = ExplorerConfigurations.ExplorerUserLogin, password = ExplorerConfigurations.ExplorerPassLogin };

                    exServ.token = agencyAutentication.token;

                    agencyAutenticationLogin = exServ.InvocarPorPost<LoginAutentication>(ExplorerConfigurations.ExplorerServiceURL, credentials, null);

                    explorerRecordManagement.InsertExplorerSaveToken(agencyAutentication.token, agencyAutenticationLogin.token);
                }
                else
                {
                    agencyAutenticationLogin.token = ExplorerToken.TokenLoginReceipts;
                }

                return agencyAutenticationLogin;

            }
            catch (Exception e)
            {

                throw;
            }
        }

        private Booking ObtenerReservas()
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            try
            {    
                DateTime fechaUltimaEjecucion = Convert.ToDateTime(explorerRecordManagement.GetExplorerDateEjecution());
                DateTime fechaInicio = fechaUltimaEjecucion.AddSeconds(1);
                DateTime fechaFin = DateTime.Now;

                parameters.Add("startDate", Utilities.FormatearFecha(fechaInicio));

                parameters.Add("endDate", Utilities.FormatearFecha(fechaFin));

                LoginAutentication loginAutentication = LoginAgencia();

                ExplorerConfigurationID = 3;

                ExplorerConfigurations = ObtenerConfiguracion(ExplorerConfigurationID);

                exServ.token = loginAutentication.token;

                var bookings = exServ.InvocarPorGet<Booking>(ExplorerConfigurations.ExplorerServiceURL, parameters, null);
                if (bookings.receipts != null)
                {
                    if (bookings.receipts.Count > 0)
                    {
                        GuardarJsonYXml(bookings, fechaInicio, fechaFin);
                    }

                }
                return bookings;

            }
            catch (Exception e)
            {
                throw;
            }

        }


        public List<BookingDetail> ObtenerDetalleReservas()
        {
            ExplorerListJsonXML = new ExplorerListJsonxXML();

            ExplorerDetail = new ExplorerDetailJsonxXML();

            List<BookingDetail> lstBookingDetail = new List<BookingDetail>();

            try
            {
                using (TransactionScope transaction = new TransactionScope())
                {
                    Booking booking = ObtenerReservas();

                    ExplorerConfigurationID = 4;

                    ExplorerConfigurations = ObtenerConfiguracion(ExplorerConfigurationID);


                    foreach (var item in booking.receipts)
                    {
                        var bookingDetail = exServ.InvocarPorGet<BookingDetail>(ExplorerConfigurations.ExplorerServiceURL + "/" + item.id);

                        lstBookingDetail.Add(bookingDetail);

                        GuardarDetalleJsonYXml(bookingDetail);
                    }

                    transaction.Complete();
                }
                return lstBookingDetail;
            }
            catch (Exception e)
            {

                throw;
            }
           
        }

        private void GuardarJsonYXml(Booking booking, DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                ExplorerListJsonXML.JsonIDTokenReceipts = ExplorerToken.TokenId;
                ExplorerListJsonXML.JsonList = JsonConvert.SerializeObject(booking);
                ExplorerListJsonXML.XMLList = Utilities.GetXMLFromObject(booking);
                ExplorerListJsonXML.DateRangeInitial = fechaInicio;
                ExplorerListJsonXML.DateRangeFin = fechaFin;
                ExplorerListJsonXML.SaveDate = DateTime.Now;
                ExplorerListJsonXML.StatusProcess = false;
                ExplorerListJsonXML.Records = booking.receipts.Count;

                JSONID = Convert.ToInt64(explorerRecordManagement.InsertExplorerSaveListJsonxXML(ExplorerListJsonXML));
            }
            catch (Exception e)
            {

                throw;
            }

          

        }

        private void GuardarDetalleJsonYXml(BookingDetail bookings)
        {
            try
            {
                ExplorerDetail.JsonDetailID = bookings.id;
                ExplorerDetail.JsonDetail = JsonConvert.SerializeObject(bookings);
                ExplorerDetail.XMLDetail = Utilities.GetXMLFromObject(bookings);
                ExplorerDetail.JsonID = JSONID;
                ExplorerDetail.SaveDate = DateTime.Now;
                ExplorerDetail.StatusProcess = false;

                explorerRecordManagement.InsertExplorerSaveDetailJsonxXML(ExplorerDetail);
            }
            catch (Exception e)
            {

                throw;
            }
        }

        private ExplorerConfiguration ObtenerConfiguracion(int explorerConfigurationID)
        {
            try
            {
                DataTable configuration = explorerRecordManagement.GetExplorerConfiguration(explorerConfigurationID);

                ExplorerConfigurations = new ExplorerConfiguration();
                ExplorerConfigurations.ConfigurationID = Convert.ToInt32(configuration.Rows[0].ItemArray[0]);
                ExplorerConfigurations.ExplorerServiceURL = Convert.ToString(configuration.Rows[0].ItemArray[1]);
                ExplorerConfigurations.ExplorerUserLogin = Convert.ToString(configuration.Rows[0].ItemArray[2]);
                ExplorerConfigurations.ExplorerPassLogin = Convert.ToString(configuration.Rows[0].ItemArray[3]);
                ExplorerConfigurations.Description = Convert.ToString(configuration.Rows[0].ItemArray[4]);

                return ExplorerConfigurations;
            }
            catch (Exception e)
            {

                throw;
            }
        }
    }
}
