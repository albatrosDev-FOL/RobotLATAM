using AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements
{
    public class ExplorerRecordManagement
    {
        DataAccessBase connection = null;
        private int _CreatePSState;
        public int CreatePSState;// { get => _CreatePSState; set => _CreatePSState = value; }
        public ExplorerRecordManagement()
        {
            connection = new DataAccessBase();
        }
        public object InsertExplorerSaveToken(string tokenAutentication, string tokenLogin)
        {
            try
            {
                connection.CreateCommand("InsertExplorer_SaveToken", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@tokenID", 0, System.Data.DbType.Int64, System.Data.ParameterDirection.Output);
                connection.AssingParameter("@tokenAutentication", tokenAutentication, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@tokenLoginReceipts", tokenLogin, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@dateRangeInitial", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@dateRangeFin", DateTime.Now.AddHours(4), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@tokenState", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@saveDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);

                return connection.ExecuteCommandWithTransaction();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public object InsertExplorerSaveListJsonxXML(ExplorerListJsonxXML explorer)
        {
            try
            {
                connection.CreateCommand("InsertExplorer_SaveListJsonxXML", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@jsonID", 0, System.Data.DbType.Int64, System.Data.ParameterDirection.Output);
                connection.AssingParameter("@jsonIDTokenReceipts", explorer.JsonIDTokenReceipts, System.Data.DbType.Int64, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@jsonList", explorer.JsonList, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@XMLJsonList", explorer.XMLList, System.Data.DbType.Xml, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@dateRangeInitial", explorer.DateRangeInitial, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@dateRangeFin", explorer.DateRangeFin, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@saveDate", explorer.SaveDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@StatusProcess", explorer.StatusProcess, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@Records", explorer.Records, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);

                return connection.ExecuteCommandWithTransaction();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public object InsertExplorerSaveDetailJsonxXML(ExplorerDetailJsonxXML explorerDetail)
        {
            try
            {
                connection.CreateCommand("InsertExplorer_SaveDetailJsonxXML", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@JsonDetailID", explorerDetail.JsonDetailID, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@JsonID", explorerDetail.JsonID, System.Data.DbType.Int64, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@JsonDetail", explorerDetail.JsonDetail, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@XMLDetail", explorerDetail.XMLDetail, System.Data.DbType.Xml, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@SaveDate", explorerDetail.SaveDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@StatusProcess", explorerDetail.StatusProcess, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);


                return connection.ExecuteCommandWithTransaction();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetExplorerToken()
        {
            try
            {
                connection.CreateCommand("GET_ExplorerToken", 100000, System.Data.CommandType.StoredProcedure);
                return connection.ExecuteQueryWithCommand().Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetExplorerConfiguration(int condigurationId)
        {
            try
            {
                connection.CreateCommand("GetExplorerConfiguration", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@configurationId", condigurationId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                return connection.ExecuteQueryWithCommand().Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetExplorerConfigurationHeaders(int condigurationId)
        {
            try
            {
                connection.CreateCommand("GetExplorerConfigurationHeaders", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@explorerConfigurationID", condigurationId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                return connection.ExecuteQueryWithCommand().Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public object GetExplorerDateEjecution()
        {
            try
            {
                connection.CreateCommand("GetExplorerDateEjecution", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@fecha", null, System.Data.DbType.DateTime, System.Data.ParameterDirection.Output);
                return connection.ExecuteCommandWithTransaction();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region insertar datos de XML Detail en tablas
        public DataTable GetExplorerXmlDetail()
        {
            try
            {
                connection.CreateCommand("GetExplorerXmlDetail", 100000, System.Data.CommandType.StoredProcedure);
                return connection.ExecuteQueryWithCommand().Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool CustomerExists(string numDoc, string tipoDoc)
        {
            SqlConnection con;
            SqlCommand cmd;

            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("CustomerExists", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@NumDoc", numDoc);
                        cmd.Parameters.AddWithValue("@DocType", tipoDoc);
                        con.Open();
                        return Convert.ToBoolean(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public object GetExplorerTravelAgencyBranch()
        {
            try
            {
                connection.CreateCommand("GetExplorerTravelAgencyBranch", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@idBranch", null, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
                return connection.ExecuteCommandWithTransaction();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable sp_LoadCustomerParametersOnline()
        {
            try
            {
                connection.CreateCommand("sp_LoadCustomerParametersOnline", 100000, System.Data.CommandType.StoredProcedure);
                return connection.ExecuteQueryWithCommand().Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable sp_LoadParametersOnline()
        {
            try
            {
                connection.CreateCommand("sp_LoadParametersOnline", 100000, System.Data.CommandType.StoredProcedure);
                return connection.ExecuteQueryWithCommand().Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet InsertFileData(BookingDetail bookingDetail)
        {
            try
            {
                connection.CreateCommand("AD_InsertFile", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@CustomerId", bookingDetail.CustomerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@CreationDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@PNR", bookingDetail.id, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@AgencyBranchId", bookingDetail.agency.AgencyBranchID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@UserCode", bookingDetail.UserCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@FileStateId", 1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@CoinIATACode", bookingDetail.CoinIATACode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@DestinationId", bookingDetail.DestinationID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@EmpAgentId", 23, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@EmpSalesmanId", System.Convert.ToInt32(bookingDetail.EmpSalesmanID), System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@Observation", bookingDetail.Observation, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@SalesTypeId", bookingDetail.SalesTypeID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@DocStatus", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@ServiceOrder", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@OID", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
                return connection.ExecuteQueryWithCommand();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataSet ValidateCustomerData(string RM_DocNum, int RM_DocType)
        {
            try
            {
                connection.CreateCommand("AD_CustomerData", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@RM_DocNum", RM_DocNum, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@RM_DocType", RM_DocType, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                return connection.ExecuteQueryWithCommand();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateExplorerDetailStatusProcess(bool statusProcess, string bookingDetailId)
        {
            try
            {
                connection.CreateCommand("UpdateExplorerDetailStatusProcess", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@statusProcess", statusProcess, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@bookingDetailId", bookingDetailId, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.ExecuteQueryWithCommand();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int GetDocumentTypeIdByName(string name)
        {
            try
            {
                connection.CreateCommand("GetDocumentTypeIdByName", 100000, CommandType.StoredProcedure);
                connection.AssingParameter("@name", name, DbType.String, ParameterDirection.Input);
                return System.Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["ID"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public object InsertFileDetailData(BookingDetail bookingDetail, Passenger passenger)
        //{
        //    try
        //    {
        //        connection.CreateCommand("SP_INS_FILEDETAIL", 100000, System.Data.CommandType.StoredProcedure);
        //        connection.AssingParameter("@ID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
        //        connection.AssingParameter("@ProductId", bookingDetail.SubproductId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@FareWithTaxes", bookingDetail.items[0].totaAmount, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@FareWithOutTaxes", bookingDetail.items[0].baseAmount, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@AmadeusValidationValue", bookingDetail.AmadeusValidationValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@FileId", bookingDetail.FileId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@TMR", bookingDetail.TRM, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@PaxFirstName", passenger.firstName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@PaxLastName", passenger.lastName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@PaxType", passenger.type, System.Data.DbType.String, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@CEmyId", bookingDetail.CEmyId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@CReasonCodeId", bookingDetail.CReasoncodeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@CCostCenterId", bookingDetail.CCostCenterId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@ProductStateId", bookingDetail.ProductStateId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@DestinationID", bookingDetail.DestinationID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@SupplierId", bookingDetail.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@PriceRefID", bookingDetail.PriceRefID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@ReferenceValue", 0, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@ReferenceDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@PaymentModified", 0, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@ForeignFare", bookingDetail.ForeignFare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@TourCode", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
        //        connection.AssingParameter("@ReferenceFareDIAN", File.RM_ReferenceFareDIAN, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);

        //        return connection.ExecuteCommandWithTransaction();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public Decimal GetTRM(BookingDetail bookingDetail)
        {
            try
            {
                decimal TRMVal = 0;
                connection.CreateCommand("sp_GetSDailyTRM", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@intTravelAgencyBranchId", bookingDetail.agency.AgencyBranchID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@strCoinIATACode", "USD", System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@datFecha", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@decVal", TRMVal, System.Data.DbType.Decimal, System.Data.ParameterDirection.Output);
                TRMVal = Convert.ToDecimal(connection.ExecuteCommandWithTransaction());
                return TRMVal;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //public DataTable ValidateAgentData(FileCheck FileData)
        //{
        //    try
        //    {
        //        connection.CreateCommand("AD_AgentData", 100000, System.Data.CommandType.StoredProcedure);
        //        connection.AssingParameter("@DocumentNumber", FileData.AgentId, System.Data.DbType.String, System.Data.ParameterDirection.Input);
        //        return connection.ExecuteQueryWithCommand().Tables[0];
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        #endregion

    }
}
