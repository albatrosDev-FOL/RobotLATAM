using System;
using System.Data;
using System.Data.SqlClient;

namespace Robot
{
    public class connect
    {
        private File _file;
        private FileDetail _fileDetail;
        private Ticket _ticket;
        private Itinerary _itinerary;
        private Taxes _Ttaxes;
        private Payment payment;
        private FAIssues fAIssues;
        private Log logFA;
        public File File { get => _file; set => _file = value; }
        public FileDetail FileDetail { get => _fileDetail; set => _fileDetail = value; }
        public Ticket Ticket { get => _ticket; set => _ticket = value; }
        public Itinerary Itinerary { get => _itinerary; set => _itinerary = value; }
        public Taxes Ttaxes { get => _Ttaxes; set => _Ttaxes = value; }
        public Payment Payment { get => payment; set => payment = value; }
        public FAIssues FAIssues { get => fAIssues; set => fAIssues = value; }
        public Log LogFA { get => logFA; set => logFA = value; }

        public int AD_InsertFile()
        {
            int fileid;
            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "AD_InsertFileNET";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@CustomerId", File.CustomerId);
            comando.Parameters.AddWithValue("@PNR", File.PNR);
            comando.Parameters.AddWithValue("@AgencyBranchId", File.AgencyBranchId);
            comando.Parameters.AddWithValue("@UserCode", File.UserCode);
            comando.Parameters.AddWithValue("@FileStateId", File.FileStateId);
            comando.Parameters.AddWithValue("@CoinIATACode", File.CoinIATACode);
            comando.Parameters.AddWithValue("@DestinationId", File.DestinationId);
            comando.Parameters.AddWithValue("@EmpAgentId", File.EmpAgentId);
            comando.Parameters.AddWithValue("@EmpSalesmanId", File.EmpSalesmanId);
            comando.Parameters.AddWithValue("@Observation", File.Observation);
            comando.Parameters.AddWithValue("@SalesTypeId", File.SalesTypeId);
            comando.Parameters.AddWithValue("@DocStatus", File.DocStatus);
            comando.Parameters.AddWithValue("@ServiceOrder", File.ServiceOrder);
            comando.Parameters.AddWithValue("@OID", File.OID);

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comando;
            DataSet ds = new DataSet();
            da.Fill(ds);
            comando.Parameters.Clear();
            conexion.Close();
            fileid = Convert.ToInt32(ds.Tables[0].Rows[0]["FileID"]);
            return fileid;

        }


        public void Generatebackup()
        {
            
            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            string backupQuery = $@"BACKUP DATABASE [Autenticacion]
                                    TO DISK = N'C:\D\BDs\Aut25062025.bak'
                                    WITH INIT, COMPRESSION, STATS = 10";
            comando.Connection = conexion;
            comando.CommandText = backupQuery;
            comando.CommandType = CommandType.Text;

            comando.ExecuteNonQuery();
        }


        public int SP_INS_FILEDETAIL()
        {

            int filedetailid = 0;
            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "SP_INS_FILEDETAIL";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID", 0);
            comando.Parameters["@ID"].Direction = ParameterDirection.Output;
            comando.Parameters.AddWithValue("@ProductId", _fileDetail.ProductId);
            comando.Parameters.AddWithValue("@FareWithTaxes", _fileDetail.FareWithTaxes);
            comando.Parameters.AddWithValue("@FareWithOutTaxes", _fileDetail.FareWithOutTaxes);
            comando.Parameters.AddWithValue("@AmadeusValidationValue", _fileDetail.AmadeusValidationValue);
            comando.Parameters.AddWithValue("@FileId", _fileDetail.FileId);
            comando.Parameters.AddWithValue("@TMR", _fileDetail.TMR);
            comando.Parameters.AddWithValue("@PaxFirstName", _fileDetail.PaxFirstName);
            comando.Parameters.AddWithValue("@PaxLastName", _fileDetail.PaxLastName);
            comando.Parameters.AddWithValue("@PaxType", _fileDetail.PaxType);
            comando.Parameters.AddWithValue("@CEmyId", 0);
            comando.Parameters.AddWithValue("@CReasonCodeId", _fileDetail.CReasonCodeId);
            comando.Parameters.AddWithValue("@CCostCenterId", _fileDetail.CCostCenterId);
            comando.Parameters.AddWithValue("@ProductStateId", _fileDetail.ProductStateId);
            comando.Parameters.AddWithValue("@DestinationID", _fileDetail.DestinationID);
            comando.Parameters.AddWithValue("@SupplierId", _fileDetail.SupplierId);
            comando.Parameters.AddWithValue("@PriceRefID", _fileDetail.PriceRefID);
            comando.Parameters.AddWithValue("@ReferenceValue", _fileDetail.ReferenceValue);
            comando.Parameters.AddWithValue("@ReferenceDate", _fileDetail.ReferenceDate);
            comando.Parameters.AddWithValue("@PaymentModified", _fileDetail.PaymentModified);
            comando.Parameters.AddWithValue("@ForeignFare", _fileDetail.ForeignFare);
            comando.Parameters.AddWithValue("@TourCode", _fileDetail.TourCode);
            comando.Parameters.AddWithValue("@ReferenceFareDIAN", _fileDetail.ReferenceFareDIAN);

            comando.ExecuteScalar();


            foreach (System.Data.SqlClient.SqlParameter oParameter in comando.Parameters)
            {
                if (oParameter.Direction == ParameterDirection.Output)
                    filedetailid = Convert.ToInt32(oParameter.Value);
            }

            comando.Parameters.Clear();
            conexion.Close();

            return filedetailid;

        }
        public void SP_INS_TICKET()
        {


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "SP_INS_TICKET";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@FileDetailId", Ticket.FileDetailId);
            comando.Parameters.AddWithValue("@SupplierId", Ticket.SupplierId);
            comando.Parameters.AddWithValue("@SerieNumber", Ticket.SerieNumber);
            comando.Parameters.AddWithValue("@TicketNumber", Ticket.TicketNumber);
            comando.Parameters.AddWithValue("@IsConjunted", Ticket.IsConjunted);
            comando.Parameters.AddWithValue("@IsChecked", Ticket.IsChecked);
            comando.Parameters.AddWithValue("@IsElectronic", Ticket.IsElectronic);
            comando.Parameters.AddWithValue("@SpecialStock", Ticket.SpecialStock);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.Close();
        }




        public void AD_InsertCheckedTicket(int FileDetailID, string TicketNumber)
        {


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "AD_InsertCheckedTicket";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@FileDetailID", FileDetailID);
            comando.Parameters.AddWithValue("@TicketNumber", TicketNumber);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.Close();
        }




        public void SP_INS_FILE_ITINERARY()
        {


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "SP_INS_FILE_ITINERARY_LAN";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@AirClassiD", Itinerary.AirClassiD);
            comando.Parameters.AddWithValue("@DepartureDate", Itinerary.DepartureDate);
            comando.Parameters.AddWithValue("@ArrivalDate", Itinerary.ArrivalDate);
            comando.Parameters.AddWithValue("@FlightNumber", Itinerary.FlightNumber);
            comando.Parameters.AddWithValue("@DetailFileId", Itinerary.DetailFileId);
            comando.Parameters.AddWithValue("@DepartureAirportIataCode", Itinerary.DepartureAirportIataCode);
            comando.Parameters.AddWithValue("@ArrivalAirportIataCode", Itinerary.ArrivalAirportIataCode);
            comando.Parameters.AddWithValue("@Refund", Itinerary.Refund);
            comando.Parameters.AddWithValue("@AirClass", Itinerary.AirClass);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.Close();
        }

        public void AD_InsetFIle_Taxes()
        {


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "AD_InsetFIle_Taxes";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@TAXCODE", Ttaxes.TAXCODE);
            comando.Parameters.AddWithValue("@FileDetailId", Ttaxes.FileDetailId);
            comando.Parameters.AddWithValue("@VALUE", Ttaxes.VALUE);
            comando.Parameters.AddWithValue("@base", Ttaxes.Base);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.Close();
        }

        public string SP_LOADTAXCODE(string code)
        {

            string codeZZ;
            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "SP_LOADTAXCODE";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@code", code);

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comando;
            DataSet ds = new DataSet();
            da.Fill(ds);
            comando.Parameters.Clear();
            conexion.Close();
            codeZZ = ds.Tables[0].Rows[0]["Codigo"].ToString();
            return codeZZ;
        }

        public string SP_LOAD_AIRPORTS_FROM_LATAM(string IataCode)
        {

            string codeCountry;
            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "SP_LOAD_AIRPORTS_FROM_LATAM";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@IataCode", IataCode);

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comando;
            DataSet ds = new DataSet();
            da.Fill(ds);
            comando.Parameters.Clear();
            conexion.Close();
            codeCountry = ds.Tables[0].Rows[0]["CountryIATACode"].ToString();
            return codeCountry;
        }



        public void SP_INS_PAYMENT()
        {


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "SP_INS_PAYMENT";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@FileDetailId", Payment.FileDetailId);
            comando.Parameters.AddWithValue("@PaymentMethodId", Payment.PaymentMethodId);
            comando.Parameters.AddWithValue("@Value", Payment.Value);
            comando.Parameters.AddWithValue("@PaymentCardId", Payment.PaymentCardId);
            comando.Parameters.AddWithValue("@VoucherNumber", Payment.VoucherNumber);
            comando.Parameters.AddWithValue("@authorization", Payment.Authorization);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.Close();
        }

        public void Sp_InsertIssuesxDocument()
        {


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "Sp_InsertIssuesxDocument";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@FileID", FAIssues.FileID);
            comando.Parameters.AddWithValue("@FAIssueXDocumentID", FAIssues.FAIssueXDocumentID);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.Close();
        }

        public void AD_InsertDocumentTrace(int fileid)
        {


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "AD_InsertDocumentTrace";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@File_ID", fileid);
            comando.Parameters.AddWithValue("@DocStatus", 1);
            comando.Parameters.AddWithValue("@Reference_ID", 0);
            comando.Parameters.AddWithValue("@Aud_TransacType", 239);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.Close();
        }


        public void SP_SAVE_AUTOMATIC_DOCUMENT_LOG()
        {


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "SP_SAVE_AUTOMATIC_DOCUMENT_LOG";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Filename", LogFA.Filename);
            comando.Parameters.AddWithValue("@PNR", LogFA.PNR);
            comando.Parameters.AddWithValue("@GDSID", LogFA.GDSID);
            comando.Parameters.AddWithValue("@UploadDate", LogFA.UploadDate);
            comando.Parameters.AddWithValue("@StateID", LogFA.StateID);
            comando.Parameters.AddWithValue("@IsIMR", LogFA.IsIMR);
            comando.Parameters.AddWithValue("@ErrorDescription", LogFA.ErrorDescription);
            comando.Parameters.AddWithValue("@File_ID", LogFA.File_ID);
            comando.Parameters.AddWithValue("@GDSSign", LogFA.GDSSign);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.Close();
        }











        public int AD_LoadSupplierIataCode(string strIataCode, string srtAcronym)
        {
            int supplierID;


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "AD_LoadSupplierIataCode";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@strIataCode", strIataCode);
            comando.Parameters.AddWithValue("@srtAcronym", srtAcronym);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comando;
            DataSet ds = new DataSet();
            da.Fill(ds);
            comando.Parameters.Clear();
            conexion.Close();
            supplierID = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"]);
            return supplierID;
        }





        public double GetSDailyTRM(int intTravelAgencyBranchId, string strCoinIATACode)
        {
            double trm = 0;


            string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString();
            SqlConnection conexion = new SqlConnection();
            conexion.ConnectionString = ConnectionString;
            conexion.Open();

            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandText = "sp_GetSDailyTRMNET";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@intTravelAgencyBranchId", intTravelAgencyBranchId);
            comando.Parameters.AddWithValue("@strCoinIATACode", strCoinIATACode);
            comando.Parameters.AddWithValue("@decVal", 0);
            comando.Parameters["@decVal"].Direction = ParameterDirection.Output;



            comando.ExecuteScalar();


            foreach (System.Data.SqlClient.SqlParameter oParameter in comando.Parameters)
            {
                if (oParameter.Direction == ParameterDirection.Output)
                    trm = Convert.ToDouble(oParameter.Value);
            }

            comando.Parameters.Clear();
            conexion.Close();
            return trm;
        }





    }
}