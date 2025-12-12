using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using System.Data;


namespace AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements
{
	public class RecordManagement
	{
		DataAccessBase connection = null;
        private int _CreatePSState;
        public int CreatePSState;// { get => _CreatePSState; set => _CreatePSState = value; }
        public RecordManagement()
		{
			connection = new DataAccessBase();
		}
		#region SabreLoadInfo

		public DataSet Loadtaxes()
		{
			try
			{
				connection.CreateCommand("sp_ListTaxes", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strName", string.Empty, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@intTypeID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object LoadSupplierAcronym(string strAcronym)
		{
			try
			{
				int intSupplierID = 0;
				connection.CreateCommand("sp_GetSupplierAcronym", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strAcronym", strAcronym, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@intSupplierID", intSupplierID, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				return connection.ExecuteCommand(); ;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataSet LoadAgencyBranch(int AgencyBranch)
		{
			try
			{
				connection.CreateCommand("sp_LoadAgencyBranch", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intID", AgencyBranch, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object LoadPaymentMethod(int intCustomerID, string strCodTar, string strNumTar, string strPax)
		{
			try
			{
				int intPaymentID = 0;

				connection.CreateCommand("sp_GetPaymentMethod", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intCustomerID", intCustomerID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strCodTar", strCodTar, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strNumTar", strNumTar, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strPax", strPax, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@intPaymentID", intPaymentID, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				return connection.ExecuteCommand(); ;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public int LoadPaymentCardId(int intCustomerID, string strCodTar, string strNumTar, string strPax)
		{
			try
			{
				connection.CreateCommand("sp_GetPaymentCarId", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intCustomerID", intCustomerID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strCodTar", strCodTar, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strNumTar", strNumTar, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strPax", strPax, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0][0]);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public int LoadBranchByCode(string Code)
		{
			try
			{
				connection.CreateCommand("AD_ListBranchByCode", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@Code", Code, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<int>(0));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public DataTable LoadSupplier(int intID)
		{
			try
			{
				connection.CreateCommand("sp_LoadSupplier", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intID", intID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQuery().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object LoadAirClass(string strName)
		{
			try
			{
				int intClassID = 0;
				connection.CreateCommand("sp_GetAirClass", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strName", strName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@intClassID", intClassID, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				return connection.ExecuteCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		#endregion
		#region XMl Validation
		#region References

		public DataTable ValidateCustomerReasonCode(FileCheck FileData)
		{
			try
			{
				connection.CreateCommand("AD_ValidateCustomerReasonCode", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@CustomerID", FileData.CustomerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReasonCode", FileData.TR, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataTable ValidateCustomerCostCenter(FileCheck FileData)
		{
			try
			{
				connection.CreateCommand("AD_ValidateCustomerCostCenter", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@CustomerID", FileData.CustomerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CostCenterCode", FileData.CostCenter, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataSet ValidateDateOfClosing()
		{
			try
			{
				connection.CreateCommand("AD_LoadDateOfClosing", 100000, System.Data.CommandType.StoredProcedure);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataSet ValidateInvoiceDateOfClosing(int BranchId)
		{
			try
			{
				connection.CreateCommand("AD_LOADDOCUMENTCLOSINGDATE", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@TRAVELAGENCYBRANCHID", BranchId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataTable ValidateStock(FileDetailsCheck FileDetail_Data)
		{
			try
			{
				connection.CreateCommand("AD_ValidarTktFacturado", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@SUPPLIERID", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AmadeusValidationValue", FileDetail_Data.AmadeusValidationValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataTable ValidateTktBill(FileDetailsCheck FileDetail_Data)
		{
			try
			{
				connection.CreateCommand("sp_ValidarTktFacturadoBill", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@AmadeusValidationValue", FileDetail_Data.AmadeusValidationValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}

		public DataTable ValidateTktBillExp(string AmadeusValidationValue, int SupplierId)
		{
			try
			{
				connection.CreateCommand("sp_ValidarTktFacturadoBill", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@AmadeusValidationValue", AmadeusValidationValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}
		public DataTable GetSupplierName(Int32 id)
		{
			try
			{
				connection.CreateCommand("sp_LoadSupplier", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intID", id, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object ManejaStock(FileDetailsCheck FileDetail_Data)
		{
			try
			{
				connection.CreateCommand("AD_ManejaStock", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@SupplierID", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object ValidateStockFromReference(FileDetailsCheck FileDetail_Data, FileCheck FileData)
		{
			try
			{
				string Serie = FileDetail_Data.AmadeusValidationValue.Split(new string[] { "-" }, StringSplitOptions.RemoveEmptyEntries)[0];
				string TicketN = FileDetail_Data.AmadeusValidationValue.Split(new string[] { "-" }, StringSplitOptions.RemoveEmptyEntries)[1];
				bool IsNational = FileDetail_Data.TktType == "N" ? true : false;
				connection.CreateCommand("SP_LOAD_EXIST_TKTINSTOCK", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@SUPPLIERID", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SERIE", Serie, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@NUMBER", TicketN, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@STATE", 1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@NATIONAL", IsNational, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@travelagencybranch", FileData.AgencyBranchId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@VOUCHER", false, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@EXIST", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object InsertReferenceData(FileCheck File, int CustTPID)
		{
			try
			{
				connection.CreateCommand("sp_ins_Reference", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@Id", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@ReferenceNumber", 0, System.Data.DbType.String, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@CustomerThirdPartyId", CustTPID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReferenceDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ExpirationDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CoinIATACode", File.CoinIATACode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Observation", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@EmpSalesmanId", File.EmpSalesmanId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@EmpAgentId", File.EmpAgentId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TravelAgyBranchId", File.AgencyBranchId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DocStateId", 1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SalesTypeId", File.SalesTypeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Manual", 0, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public object InsertReferenceDetailData(int ReferenceID, int FileID)
		{
			try
			{
				//connection.CreateCommand("AD_INS_REFERENCEDETAIL", 100000, System.Data.CommandType.StoredProcedure); Deicy: encontre que  estaba mal escrito no existe en la BD
				connection.CreateCommand("SP_INS_REFERENCEDETAIL", 100000, System.Data.CommandType.StoredProcedure);
				//connection.AssingParameter("@FileId", FileID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input); Deicy: encontre que  estaba  mal escrito escrito no existe en la BD
				connection.AssingParameter("@FileDetailId", FileID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReferenceId", ReferenceID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataSet LoadFiledetailsfromData(int fileid)
		{
			try
			{
				connection.CreateCommand("sp_loadFiledetailsfromFileid", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@fileid", fileid, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public object UpdateStockReference(int ReferenceID)
		{
			try
			{
				connection.CreateCommand("SP_UPD_STOCK_FROMREFERENCE", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@REFERENCEID", ReferenceID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object InsertCommision(int ReferenceID)
		{
			try
			{
				connection.CreateCommand("sp_InsertaComiRef", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@InvoiceID", ReferenceID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@intNumDecimals", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object ValidateSalesType(int SalesTypeID)
		{
			try
			{
				connection.CreateCommand("AD_ValidateSalesType", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@SalesTypeID", SalesTypeID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Exist", false, System.Data.DbType.Boolean, System.Data.ParameterDirection.Output);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object ValidateDestination(int DestiantionID)
		{
			try
			{
				connection.CreateCommand("AD_ValidateDestination", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@DestinationID", DestiantionID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Exist", false, System.Data.DbType.Boolean, System.Data.ParameterDirection.Output);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		#endregion




		public DataTable ValidateCustomerEmployee(FileCheck FileData)
		{
			try
			{
				connection.CreateCommand("AD_ValidateCustomerEmployeeID", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@CustomerID", FileData.CustomerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CustomerEmployeeID", FileData.IdEmployees, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataSet ValidateAgencyData(string Oid, int AgencyBranchID)
		{
			try
			{
				connection.CreateCommand("AD_AgencyIDData", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@OID", Oid, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AgencyBranch_Id", AgencyBranchID, System.Data.DbType.String, System.Data.ParameterDirection.Input);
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


		public DataSet ValidateEmpAgentData(string AgentName, int GDS)
		{
			try
			{
				connection.CreateCommand("AD_EmpAgentData", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@AgentName", AgentName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@GDS", GDS, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataTable ValidateSalesManData(FileCheck FileData)
		{
			try
			{
				connection.CreateCommand("AD_SalesManData", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@DocumentNumber", FileData.EmpSalesmanId, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataTable ValidateAgentData(FileCheck FileData)
		{
			try
			{
				connection.CreateCommand("AD_AgentData", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@DocumentNumber", FileData.AgentId, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataSet InsertFileData(FileCheck FileData)
		{
			try
			{
				connection.CreateCommand("AD_InsertFile", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@CustomerId", FileData.CustomerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CreationDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PNR", FileData.PNR, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AgencyBranchId", FileData.AgencyBranchId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@UserCode", FileData.UserCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileStateId", FileData.FileStateId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CoinIATACode", FileData.CoinIATACode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DestinationId", FileData.DestinationId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@EmpAgentId", FileData.EmpAgentId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@EmpSalesmanId", System.Convert.ToInt32(FileData.EmpSalesmanId), System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Observation", FileData.Observation, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SalesTypeId", FileData.SalesTypeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DocStatus", FileData.DocStatus, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ServiceOrder", FileData.ServiceOrder, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@OID", FileData.OID, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertFADocumentTrace(int File_ID, int DocStatus, int Aud_TransacType, int ReferenceID)
		{
			try
			{
				connection.CreateCommand("AD_InsertDocumentTrace", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@File_ID ", File_ID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DocStatus ", DocStatus, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Reference_ID ", ReferenceID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Aud_TransacType ", Aud_TransacType, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertLogRemarksDocumentador(string raw, string AirFileText)
		{
			try
			{
				connection.CreateCommand("InsertLogRemarksDocumentador", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strRaw", raw, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AirFile", AirFileText, System.Data.DbType.String, System.Data.ParameterDirection.Input);

				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertLogRemarksDocumentador(string raw, string AirFileText, Int32 SabreFileId)
		{
			try
			{
				connection.CreateCommand("InsertLogRemarksDocumentador", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strRaw", raw, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileId", SabreFileId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AirFile", AirFileText, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object InsertFileDetailData(FileDetailsCheck FileData, FileCheck File)
		{
			try
			{
				connection.CreateCommand("SP_INS_FILEDETAIL", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@ID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@ProductId", FileData.ProductId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FareWithTaxes", FileData.FareWithTaxes, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FareWithOutTaxes", FileData.Fare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AmadeusValidationValue", FileData.AmadeusValidationValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileId", File.FileId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TMR", File.TMR, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxFirstName", FileData.PaxFirstName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxLastName", FileData.PaxLastName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxType", FileData.PaxType, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CEmyId", FileData.CEmyId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CReasonCodeId", FileData.CReasoncodeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CCostCenterId", FileData.CCostCenterId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ProductStateId", FileData.ProductStateId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DestinationID", File.DestinationId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileData.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PriceRefID", FileData.PriceRefID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@ReferenceValue", File.RM_ReferenceValue, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReferenceDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaymentModified", FileData.PaymentModified, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ForeignFare", FileData.ForeignFare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TourCode", FileData.TourCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@ReferenceFareDIAN", File.RM_ReferenceFareDIAN, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);

                //connection.AssingParameter("@TipoIDentPax", FileData.TipoIdentiPax, System.Data.DbType.String, System.Data.ParameterDirection.Input);

                //connection.AssingParameter("@NumIdentPAX ", FileData.IdentiPax, System.Data.DbType.String, System.Data.ParameterDirection.Input);


                return connection.ExecuteCommandWithTransaction();
            }
			catch (Exception ex)
			  {
				throw ex;
			}
		}

        public object GetCustomerIDbyMisc(int Thirdpartyid)
		{
			try
			{
				connection.CreateCommand("sp_getSupplierIDByMisc", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@ID", Thirdpartyid, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@out", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public Decimal GetTRM(FileCheck FileData, bool TodayTRM)
		{
			try
			{
				decimal TRMVal = 0;
				connection.CreateCommand("sp_GetSDailyTRM", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intTravelAgencyBranchId", FileData.AgencyBranchId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strCoinIATACode", "USD", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@datFecha", TodayTRM ? DateTime.Now : FileData.CreationDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@decVal", TRMVal, System.Data.DbType.Decimal, System.Data.ParameterDirection.Output);
				TRMVal = Convert.ToDecimal(connection.ExecuteCommandWithTransaction());
				return TRMVal;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


        public Decimal GetTRM_VE(FileCheck FileData, bool TodayTRM)
        {
            try
            {
              
				decimal TRMVal = 0;
				connection.CreateCommand("sp_GetSDailyTRM_VE", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intTravelAgencyBranchId", FileData.AgencyBranchId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strCoinIATACode", "USD", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@datFecha", TodayTRM ? DateTime.Now : FileData.CreationDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);

				TRMVal = Convert.ToDecimal(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<decimal>(0));
				return TRMVal;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public DataSet ValidateSupplierData(string IataCode, string Acronym)
		{
			try
			{
				connection.CreateCommand("AD_LoadSupplierIataCode", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strIataCode", IataCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@srtAcronym", Acronym, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public int LoadSupplierData(string Acronym)
		{
			try
			{
				int Supplier = 0;
				connection.CreateCommand("AD_LoadSupplierIataCode", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strIataCode", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@srtAcronym", Acronym, System.Data.DbType.String, System.Data.ParameterDirection.Input);

				Supplier = Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<int>(0));
				return Supplier;

			}
			catch (Exception ex)
			{
				return 0;
			}
		}

		public DataSet ValidateSupplierData(string IataCode)
		{
			try
			{
				connection.CreateCommand("GetSupplierIdByCode", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@code", IataCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public void InsertIssueXDoc(Int32 IssueId, int FileDetailID)
		{
			try
			{
				connection.CreateCommand("Sp_InsertIssuesxDocument", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileID ", FileDetailID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FAIssueXDocumentID ", IssueId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InserFIle_Taxes_byMisc(FileTaxes FTaxes)
		{
			try
			{
				connection.CreateCommand("AD_InserFIle_Taxes_byMisc", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@TAXCODE", FTaxes.TaxCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileDetailId", FTaxes.FileDetailId, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@VALUE", FTaxes.Value, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@base", FTaxes.Base, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertFileTaxesData(FileTaxes FTaxes)
		{
			try
			{
				connection.CreateCommand("AD_InsetFIle_Taxes", 100000000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@TAXCODE", FTaxes.TaxCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileDetailId", FTaxes.FileDetailId, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@VALUE", FTaxes.Value, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@base", FTaxes.Base, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
                 connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

        public void InsertFileDifferences(FileTaxes FTaxes)
        {
            try
            {
                connection.CreateCommand("sp_FileDetailDifference", 100000000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@FileDetailId", FTaxes.FileDetailId, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@Difference", FTaxes.Difference, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);

                connection.ExecuteCommandWithTransaction();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertFileTaxesData_VE(FileTaxes FTaxes)
		{
			try
			{
				connection.CreateCommand("AD_InsetFIle_Taxes_VE", 100000000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@TAXCODE", FTaxes.TaxCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileDetailId", FTaxes.FileDetailId, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@VALUE", FTaxes.ValueVE, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@base", FTaxes.Base, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertFileTaxesFee(FileTaxes FTaxes)
		{
			try
			{
				connection.CreateCommand("InsertFileTaxesFee", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@TaxId", Convert.ToInt32(FTaxes.TaxCode), System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Value", Convert.ToDecimal(FTaxes.Value), System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileDetailsId", FTaxes.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Base", FTaxes.Base, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Porcentaje", FTaxes.Porcentaje, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void SaveValidationLog(string Filename, string PNR, int GDSID, string XML, int StateID, bool IsIMR, String ErrorDescription, int FileID, string GDSSign)
		{
			try
			{
				if (String.IsNullOrEmpty(PNR))
					PNR = "";
				connection.CreateCommand("SP_SAVE_AUTOMATIC_DOCUMENT_LOG", 200000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@Filename", Filename, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PNR", PNR, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@GDSID", GDSID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				//    connection.AssingParameter("@XmlData", XML, System.Data.DbType.Xml, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@UploadDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@StateID", StateID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsIMR", IsIMR, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ErrorDescription", ErrorDescription, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@File_ID", FileID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@GDSSign", GDSSign, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertModifyRegionalConfigLog(string Old_NewConfig)
		{
			try
			{
				connection.CreateCommand("InsertLogChangeRegionalConfig", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strOld_NewConfig", Old_NewConfig, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@strDomainUser", Environment.UserDomainName + @"\" + Environment.UserName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


        public int ValidateCardData(string CreditCard, string CardClasses, int Customer, bool H_TC_Owner)
        {
            try
            {
                if (H_TC_Owner)
                {
                    Customer = GetCompanyCustomerId();
                    connection.CreateCommand("AD_ValidateCreditCard", 100000, System.Data.CommandType.StoredProcedure);
                    connection.AssingParameter("@pCreditCard", CreditCard, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                    connection.AssingParameter("@PaymentCardClasses", CardClasses, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                    connection.AssingParameter("@CustomerID", Customer, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                    connection.AssingParameter("@Result", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
                }
                else
                {
                    connection.CreateCommand("AD_ValidateCreditCard", 100000, System.Data.CommandType.StoredProcedure);
                    connection.AssingParameter("@pCreditCard", CreditCard, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                    connection.AssingParameter("@PaymentCardClasses", CardClasses, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                    connection.AssingParameter("@CustomerID", Customer, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                    connection.AssingParameter("@Result", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
                }

                return System.Convert.ToInt32(connection.ExecuteCommandWithTransaction());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        public void InsertPaymentData(Payments Pay)
		{
			try
			{
				connection.CreateCommand("SP_INS_PAYMENT", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", Pay.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaymentMethodId", Pay.PaymentTypeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Value", Pay.Value, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaymentCardId", Pay.CardId == null ? 0 : Pay.CardId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@VoucherNumber", "0", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@authorization", Pay.ApprovalNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertPaymentData_VE(Payments Pay)
		{
			try
			{
				connection.CreateCommand("SP_INS_PAYMENT", 200000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", Pay.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaymentMethodId", Pay.PaymentTypeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Value", Pay.Value, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaymentCardId", Pay.CardId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@VoucherNumber", "0", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@authorization", Pay.ApprovalNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				//connection.AssingParameter("@IsDebito ", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

        public int InsertPaymentCardData(Payments Pay, int CustomerID)
        {
            try
            {
                connection.CreateCommand("csp_bws_SaveCardsToUser", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@iCustomerID", CustomerID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@vOwnerName", "AutDocName", System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@IssuerBankID", 30, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@vNumber", Pay.CardNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@iCardTypeID", 2, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@iCardClassID", Pay.FranchiseId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@dIssueDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@dExpirationDate", Convert.ToDateTime(Pay.ExpirationDate), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                //        connection.AssingParameter("@vSecurityCode", string.Empty, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                return System.Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["ID"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// Metodo encargado de crear el registro de un remark
        /// </summary>
        /// <param name="remark">Entidad con la informaciópn del remark</param>
        /// <param name="passengerId">Identificador al que pertenece el remark</param>
        /// <returns></returns>
        public bool InsertRemarksFile(int remarkid, int fileid, string remarkvalue)
        {
            try
            {
                connection.CreateCommand("SP_InsertFileRemark", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@RemarkId", remarkid, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@FileId", fileid, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@RawValue", remarkvalue, System.Data.DbType.String, System.Data.ParameterDirection.Input);

                connection.ExecuteCommandWithTransaction();

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsertPaymentCardData_VE(Payments Pay)
		{
			try
			{
				connection.CreateCommand("csp_bws_SaveCardsToUser", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iCustomerID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@vOwnerName", "AutDocName", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				////para VE 48
				connection.AssingParameter("@IssuerBankID", 48, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@vNumber", Pay.CardNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@iCardTypeID", 2, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@iCardClassID", Pay.FranchiseId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@dIssueDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@dExpirationDate", Convert.ToDateTime(Pay.ExpirationDate), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				//        connection.AssingParameter("@vSecurityCode", string.Empty, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return System.Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["ID"]);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public void InsertItineraryData(AirSegment Itinerary, int FileDetailId)
		{
			try
			{
				connection.CreateCommand("SP_INS_FILE_ITINERARY", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@AirClassiD", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DepartureDate", Itinerary.DepartureDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ArrivalDate", Itinerary.ArrivalDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FlightNumber", Itinerary.FlightNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DetailFileId", FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DepartureAirportIataCode", Itinerary.OriginAirportCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ArrivalAirportIataCode", Itinerary.DestinationAirportCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Refund", 0, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AirClass", string.IsNullOrEmpty(Itinerary.ClassService) ? null : Itinerary.ClassService, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertItineraryData(int FileDetailId, string departureAirportIataCode, string arrivalAirportIataCode)
		{
			try
			{
				connection.CreateCommand("SP_INS_FILE_ITINERARY", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@AirClassiD", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DepartureDate", new DateTime(1900, 1, 1), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ArrivalDate", new DateTime(1900, 1, 1), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FlightNumber", string.Empty, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DetailFileId", FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DepartureAirportIataCode", departureAirportIataCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ArrivalAirportIataCode", arrivalAirportIataCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Refund", 0, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public void InsertThirdpartyPlans(int FileDetailId, string obs, string PNR, int supplierId, string AditionalPax)
		{
			try
			{
				connection.CreateCommand("SP_INS_ThirdpartyPlans", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FiledetailId", FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AdultsNumber", 0, DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ChildrenNumber", 0, DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Observations", obs, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Localizador", PNR, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Accomodation", string.Empty, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Feeding", string.Empty, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Nights", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Days", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@InitialDate", new DateTime(1900, 1, 1), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FinalDate", new DateTime(1900, 1, 1), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ServiceSupplier", supplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AditionalPax", String.IsNullOrEmpty(AditionalPax) ? "" : AditionalPax, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public void InsertThirdpartyPlansHotel(int FileDetailId, int supplierId, int AdultsNumber, int ChildrenNumber, string Accomodation, string Feeding, int Nights, int Days, DateTime initial, DateTime final, string Localizador)
		{
			try
			{
				connection.CreateCommand("SP_INS_ThirdpartyPlans", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FiledetailId", FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AdultsNumber", AdultsNumber, DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ChildrenNumber", ChildrenNumber, DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Observations", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Localizador", Localizador.Replace("000-", ""), System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Accomodation", Accomodation, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Feeding", Feeding, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Nights", Nights, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Days", Days, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@InitialDate", initial, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FinalDate", final, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ServiceSupplier", supplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AditionalPax", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public void InsertThirdpartyPlansExtras(int FileDetailId, int supplierId, string Localizador)
		{
			try
			{
				connection.CreateCommand("SP_INS_ThirdpartyPlans", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FiledetailId", FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AdultsNumber", 0, DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ChildrenNumber", 0, DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Observations", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Localizador", Localizador.Replace("000-", ""), System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Accomodation", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Feeding", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Nights", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Days", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@InitialDate", new DateTime(1900, 1, 1), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FinalDate", new DateTime(1900, 1, 1), System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ServiceSupplier", supplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AditionalPax", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public Int32 InsertTicketData(Ticket Tickets, FileDetailsCheck FileDetail_Data, bool IsChecked, List<string> ExchTKT, Fare fare)
		{
			int encontroValorRevisado = 0;
			try
			{
				string Serie = Tickets.TicketNumber.Substring(0, 4);
				string TicketN = Tickets.TicketNumber.Substring(4, 6);
				decimal totalrev = 0;
				if (IsChecked || Tickets.ConjutiveTicketNumber)
				{
					foreach (string itemTKT in ExchTKT)
					{
						if (InsertCheckedTicket(FileDetail_Data, itemTKT, totalrev) == -1)
							encontroValorRevisado = -1;
					}
				}

				connection.CreateCommand("SP_INS_TICKET", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", FileDetail_Data.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SerieNumber", Serie, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", TicketN, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsConjunted", Tickets.ConjutiveTicketNumber, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsChecked", IsChecked, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsElectronic", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SpecialStock", -1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
				return encontroValorRevisado;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public Int32 InsertTicketData_VE(Ticket Tickets, FileDetailsCheck FileDetail_Data, bool IsChecked, List<string> ExchTKT, Fare fare, List<FlightSegment> segments)
		{
			int encontroValorRevisado = 0;
			try
			{
				string Serie = string.Empty;
				string TicketN = string.Empty;

				if (Tickets.TicketNumber.Contains('-'))
				{
					Serie = Tickets.TicketNumber.Substring(0, 4);
					TicketN = Tickets.TicketNumber.Substring(5, 6);
				}
				else
				{
					Serie = Tickets.TicketNumber.Substring(0, 4);
					TicketN = Tickets.TicketNumber.Substring(4, 6);
				}

				decimal totalrev = 0;
				if (IsChecked || Tickets.ConjutiveTicketNumber)
				{
					if (ExchTKT.Count > 0)
					{
						foreach (string itemTKT in ExchTKT)
						{
							decimal taxesO = 0;
							if (fare.Taxes != null)
							{
								foreach (Tax decTax in fare.Taxes)
								{
									taxesO += decTax.TaxAmount;
								}
								decimal totalAmm = fare.Total - taxesO;
								if (totalAmm > 0)
									totalrev = fare.BaseFare - totalAmm;
								else
									totalrev = 0;
							}

							encontroValorRevisado = InsertCheckedTicket_VE(new CheckedTicket()
							{
								fileDetail = FileDetail_Data,
								TicketNumber = itemTKT,
								TicketValue = 0
							});
						}
					}
				}

				if (segments.Count == 0)
				{
					FlightSegment sgm = new FlightSegment();
					FlightSegment sgm1 = new FlightSegment();
					sgm.PointDeparture = "NA";
					sgm.PointArrival = "NA";
					sgm.HourDeparture = "00:00";
					sgm.HourArrival = "00:00";
					sgm1.PointDeparture = "NA";
					sgm1.PointArrival = "NA";
					sgm1.HourDeparture = "00:00";
					sgm1.HourArrival = "00:00";
					segments.Add(sgm);
					segments.Add(sgm1);
				}

				connection.CreateCommand("SP_INS_TICKET", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", FileDetail_Data.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SerieNumber", Serie, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", TicketN, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsConjunted", Tickets.ConjutiveTicketNumber, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsChecked", IsChecked, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsElectronic", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SpecialStock", -1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PointDeparture", segments[0].PointDeparture, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PointArrival", segments[segments.Count - 1].PointArrival, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@HourDeparture", segments[0].HourDeparture, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@HourArrival", segments[segments.Count - 1].HourArrival, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
				return encontroValorRevisado;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public Int32 InsertTicketData_VE(Ticket Tickets, FileDetailsCheck FileDetail_Data, List<FlightSegment> segments, FileDetailsCheck ConjFileDetail_Data, bool isChecked, bool isConjunted)
		{
			int encontroValorRevisado = 0;
			try
			{
				string Serie = string.Empty;
				string TicketN = string.Empty;

				if (Tickets.TicketNumber.Contains('-'))
				{
					Serie = Tickets.TicketNumber.Substring(0, 4);
					TicketN = Tickets.TicketNumber.Substring(5, 6);
				}
				else
				{
					Serie = Tickets.TicketNumber.Substring(0, 4);
					TicketN = Tickets.TicketNumber.Substring(4, 6);
				}

				if (isChecked)
					encontroValorRevisado = InsertCheckedTicket_VE(new CheckedTicket() { fileDetail = FileDetail_Data, TicketNumber = Tickets.TicketNumber });

				if (isConjunted)
					InsertConjuntedTicket_VE(new CheckedTicket() { fileDetail = FileDetail_Data, TicketNumber = Tickets.TicketNumber });

				connection.CreateCommand("SP_INS_TICKET", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", ConjFileDetail_Data.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", ConjFileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SerieNumber", Serie, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", TicketN, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsConjunted", isConjunted, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsChecked", isChecked, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsElectronic", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SpecialStock", -1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PointDeparture", segments[0].PointDeparture, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PointArrival", segments[segments.Count - 1].PointArrival, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@HourDeparture", segments[0].HourDeparture, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@HourArrival", segments[segments.Count - 1].HourArrival, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
				return encontroValorRevisado;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public void InsertTicketData(FileDetailsCheck FileDetail_Data)
		{
			try
			{
				int intIndexguion = 0;
				intIndexguion = FileDetail_Data.AmadeusValidationValue.IndexOf('-');
				string Serie;
				string TicketN;

				if (intIndexguion > 0)
				{
					Serie = FileDetail_Data.AmadeusValidationValue.Substring(0, 4);
					TicketN = FileDetail_Data.AmadeusValidationValue.Substring(intIndexguion + 1);
				}
				else
				{
					Serie = String.Empty;
					TicketN = String.Empty;
				}

				connection.CreateCommand("SP_INS_TICKET", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", FileDetail_Data.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SerieNumber", Serie, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", TicketN, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsConjunted", false, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsChecked", false, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsElectronic", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SpecialStock", -1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertTicketDataConjunted(FileDetailsCheck FileDetail_Data)
		{
			try
			{
				int intIndexguion = 0;
				intIndexguion = FileDetail_Data.AmadeusValidationValue.IndexOf('-');
				string Serie;
				string TicketN;

				if (intIndexguion > 0)
				{
					Serie = FileDetail_Data.AmadeusValidationValue.Substring(0, 4);
					TicketN = FileDetail_Data.AmadeusValidationValue.Substring(intIndexguion + 1);
				}
				else
				{
					Serie = String.Empty;
					TicketN = String.Empty;
				}

				connection.CreateCommand("SP_INS_TICKET", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", FileDetail_Data.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SerieNumber", Serie, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", TicketN, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsConjunted", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsChecked", false, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsElectronic", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SpecialStock", -1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertTicketDataConjunted_VE(FileDetailsCheck FileDetail_Data, List<FlightSegment> segments)
		{
			try
			{
				int intIndexguion = 0;
				intIndexguion = FileDetail_Data.AmadeusValidationValue.IndexOf('-');
				string Serie;
				string TicketN;

				if (intIndexguion > 0)
				{
					Serie = FileDetail_Data.AmadeusValidationValue.Substring(0, 4);
					TicketN = FileDetail_Data.AmadeusValidationValue.Substring(intIndexguion + 1);
				}
				else
				{
					Serie = String.Empty;
					TicketN = String.Empty;
				}

				connection.CreateCommand("SP_INS_TICKET", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", FileDetail_Data.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SerieNumber", Serie, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", TicketN, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsConjunted", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsChecked", false, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsElectronic", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SpecialStock", -1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PointDeparture", segments[0].PointDeparture, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PointArrival", segments[segments.Count - 1].PointArrival, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@HourDeparture", segments[0].HourDeparture, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@HourArrival", segments[segments.Count - 1].HourArrival, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public Int32 LoadProductType(int SubproductId)
		{
			try
			{
				connection.CreateCommand("AD_LoadProductType", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@subproductid", SubproductId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				if (connection.ExecuteQueryWithCommand().Tables.Count > 0)
					if (connection.ExecuteQueryWithCommand().Tables[0].Rows.Count > 0)
						return Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<Int32>("SubProductTypeID"));
					else
						return 0;
				else
					return 0;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public Int32 LoadProduct(int SubproductCode)
		{
			try
			{
				connection.CreateCommand("AD_LoadProduct", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@subproductid", SubproductCode, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				if (connection.ExecuteQueryWithCommand().Tables.Count > 0)
					if (connection.ExecuteQueryWithCommand().Tables[0].Rows.Count > 0)
						return Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<Int32>("ProductID"));
					else
						return 0;
				else
					return 0;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public Int32 LoadSubProduct(String SubproductCode)
		{
			try
			{
				connection.CreateCommand("AD_LoadSubProduct", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@SubProductCode", SubproductCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				if (connection.ExecuteQueryWithCommand().Tables.Count > 0)
					if (connection.ExecuteQueryWithCommand().Tables[0].Rows.Count > 0)
						return Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<Int32>("SubProductID"));
					else
						return 0;
				else
					return 0;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public string LoadCountry(string city)
		{
			try
			{
				connection.CreateCommand("sp_LoadCities", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@strIataCode", city, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				if (connection.ExecuteQueryWithCommand().Tables.Count > 0)
					if (connection.ExecuteQueryWithCommand().Tables[0].Rows.Count > 0)
						return Convert.ToString(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["CountryIATACode"]);
					else
						return "NO VALIDA";
				else
					return "NO VALIDA";
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public string LoadTax(int SubProduct)
		{
			try
			{
				connection.CreateCommand("AD_ListTaxes", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@SubProduct", SubProduct, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				if (connection.ExecuteQueryWithCommand().Tables.Count > 0)
					if (connection.ExecuteQueryWithCommand().Tables[0].Rows.Count > 0)
						return Convert.ToString(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["AmadeusCode"]);
					else
						return "NO VALIDA";
				else
					return "NO VALIDA";
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public Int32 LoadAirline(int SubproductId)
		{
			try
			{
				connection.CreateCommand("AD_LoadProductType", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@subproductid", SubproductId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				if (connection.ExecuteQueryWithCommand().Tables.Count > 0)
					if (connection.ExecuteQueryWithCommand().Tables[0].Rows.Count > 0)
						return Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<Int32>("SubProductTypeID"));
					else
						return 0;
				else
					return 0;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public Int32 InsertCheckedTicket(FileDetailsCheck FileDetail_Data, string TicketNumber, decimal valor)
		{
			try
			{
				connection.CreateCommand("AD_InsertCheckedTicket", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", FileDetail_Data.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", TicketNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				//connection.AssingParameter("@Valor", valor, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<Int32>("encontrado");
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public Int32 InsertCheckedTicket_VE(CheckedTicket model)
		{
			try
			{
				connection.CreateCommand("AD_InsertCheckedTicket_VE", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", model.fileDetail.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", model.TicketNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0].Rows[0].Field<Int32>("encontrado");
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}

		public void InsertConjuntedTicket_VE(CheckedTicket model)
		{
			try
			{
				connection.CreateCommand("AD_InsertConjuntedTicket_VE", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", model.fileDetail.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", model.TicketNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		#endregion
		#region Fee / TA
		public DataSet InsertTAFeeData(int FileDetailID)
		{
			try
			{
				connection.CreateCommand("sp_FileDetailFeeTA", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailID", FileDetailID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@inserta", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		#endregion
		#region Descuento FIL / Disconunt

		public DataSet InsertFeeDiscount(int FileDetailID, decimal descuento)
		{
			try
			{
				connection.CreateCommand("sp_FileDetailFeeDiscount", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@IDDESC", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@FileDetailID", FileDetailID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@descuento", descuento, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@inserta", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object InsertFeeDiscountReference(int FileDetailID, decimal descuento)
		{
			try
			{
				connection.CreateCommand("sp_FileDetailFeeDiscount", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@IDDESC", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@FileDetailID", FileDetailID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@descuento", descuento, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@inserta", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		#endregion
		#region SaveFile
		public DataSet LoadRemarks()
        {
            try
            {
                connection.CreateCommand("SP_loadRemarks", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@inactive", 1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                return connection.ExecuteQueryWithCommand();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool SaveAllBooking(Record record)
        {
            connection.CloseConnection();
            connection.OpenConnection();
            connection.BeginTransaction();
            try
            {
                int recordId = SaveRecord(record);
                foreach (AirSegment airSegment in record.AirSegments)
                {
                    int idAirSegment = SaveAirSegment(airSegment, recordId);
                    foreach (Seat seat in record.Seats)
                    {
                        if (seat.AirSegmentId == airSegment.SegmentNumber)
                            seat.AirSegmentId = idAirSegment;
                    }
                }

				foreach (Passenger passenger in record.Passengers)
				{
					int passengerId = SavePassenger(passenger, recordId);
					foreach (Seat seat in record.Seats)
					{
						if (seat.PassengerId == passenger.PassengerNumber)
							seat.PassengerId = passengerId;
					}
					foreach (Remark remark in passenger.Remarks)
					{
						SaveRemarks(remark, passengerId);
					}
					foreach (Payment payment in passenger.Payments)
					{
						SavePayment(payment, passengerId);
					}

					foreach (Ticket ticket in passenger.Tickets)
					{
						int ticketId = SaveTicket(ticket, passengerId);
						foreach (Itinerario itinerary in ticket.Itinerarios)
						{
							if (itinerary.Itinerary != null)
								SaveItinerary(itinerary, ticketId);
						}

						foreach (Fare fare in ticket.Fares)
						{
							int fareId = SaveFare(fare, ticketId);
							foreach (Tax tax in fare.Taxes)
							{
								SaveTax(tax, fareId);
							}
						}
					}
				}

				foreach (Seat seat in record.Seats)
				{
					if (seat.SeatValue.Trim().Length > 0)
						SaveSeat(seat);
				}

				connection.CommitTransaction();
				return true;
			}
			catch (Exception ex)
			{
				connection.RollbackTransaction();
				throw ex;
			}
			finally
			{
				connection.CloseConnection();
			}
		}

		/// <summary>
		/// Metodo de guardar la información correspondiete a las sillas de los pasajeros por cada segmento.
		/// </summary>
		/// <param name="seat"></param>
		/// <returns></returns>
		private bool SaveSeat(Seat seat)
		{
			try
			{
				connection.CreateCommand("pro_InsertSeat", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iSegmentId", seat.AirSegmentId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@iPassangerId", seat.PassengerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sSeat", seat.SeatValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);

				connection.ExecuteCommandWithTransaction();

				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Metodo encargado de guardar la información correspondiente a la cabecera de la reserva
		/// </summary>
		/// <param name="record">Entidad record</param>
		/// <returns>Id de la base de datos</returns>
		public int SaveRecord(Record record)
		{
			try
			{
				connection.CreateCommand("pro_InsertRecord", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@sTransmissionNumber", record.TransmissionNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sDateCreation", record.DateCreation, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTimeCreation", record.TimeCreation, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sRecordLocator", record.RecordLocator, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sAirVersionNumber", record.AirVersionNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sAirOptionNumber", record.AirOptionNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sOfficeIDTicketing", record.OfficeIDTicketing, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sIataNumberTicketing", record.IataNumberTicketing, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sAirlineID", record.AirlineID, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCommandTTP", record.CommandTTP, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sBookingAgentSine", record.BookingAgentSine, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sPNRCreationDate", record.PNRCreationDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sPNRChangeDate", record.PNRChangeDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTypeAIR", record.TypeAIR, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCodeCarrier", record.CodeCarrier, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCodeUnit", record.CodeUInit, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCodeClient", record.CodeClient, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@intID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@sOfficeIDBooking", record.OfficeIDBooking, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sEmmisionAgentSine", record.EmmisionAgentSine, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFileName", record.FileName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sBookingTerminal", record.BookingTerminal, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTicketingAgentSine", record.EmmisionAgentSine, System.Data.DbType.String, System.Data.ParameterDirection.Input);

				connection.ExecuteCommandWithTransaction();

				return Convert.ToInt32(connection.GetParameter("@intID").ToString());
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Metodo encargado de guardar la información de un segmento aéreo
		/// </summary>
		/// <param name="airSegment">Entidad con la información del segmento aéreo</param>
		/// <param name="recordId">Identificador de la base de datos del registro creado para record</param>
		/// <returns>Retorna true o una excepción</returns>
		public int SaveAirSegment(AirSegment airSegment, int recordId)
		{
			try
			{
				connection.CreateCommand("pro_InsertAirSegments", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@sRecordLocatorID", recordId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sSegmentNumber", airSegment.SegmentNumber, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sStopOver", airSegment.StopOver, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sOriginAirpotCode", airSegment.OriginAirportCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sOriginCityName", airSegment.OriginCityName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sDestinationAirpotCode", airSegment.DestinationAirportCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sDestinationCytyName", airSegment.DestinationCityName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sAirlineCode", airSegment.AirlineCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFligthNumber", airSegment.FlightNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sClassService", airSegment.ClassService, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sDepertureDate", airSegment.DepartureDate.ToShortDateString(), System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sDepertureTime", airSegment.DepartureTime.ToShortTimeString(), System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sArrivalDate", airSegment.ArrivalDate.ToShortDateString(), System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sArrivalTime", airSegment.ArrivalTime.ToShortTimeString(), System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sNumberOfStop", airSegment.NumberOfStop, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFligthDurationTime", airSegment.FlightDuration, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sRecordAerline", airSegment.RecordAirline, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sSortRow", airSegment.SortRow, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFareBasic", airSegment.FareBasis, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTicketDesignator", airSegment.TicketDesignator, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sMealCode", airSegment.MealCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sStopoverIndicator", airSegment.StopoverIndicator, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sEquipmentType", airSegment.Equipment, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCheckInTerminal", airSegment.CheckInTerminal, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sDepartureYear", airSegment.DepartureYear, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@dTicketedPointMileage", airSegment.TicketedPointMileage, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sStatus", airSegment.Status, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@iID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);

				connection.ExecuteCommandWithTransaction();

				return Convert.ToInt32(connection.GetParameter("@iID").ToString());
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Metodo encargado de guardar la información del pasajero.
		/// </summary>
		/// <param name="passenger">Entidad con la información del pasajero</param>
		/// <param name="recordId">Idientificador del registro del record</param>
		/// <returns>Identificador del pasajero creado</returns>
		public int SavePassenger(Passenger passenger, int recordId)
		{
			try
			{
				connection.CreateCommand("pro_InsertPassenger", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iRecordLocatorId", recordId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@iPassengerNumber", passenger.PassengerNumber, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sPassengerName", passenger.PassengerName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sPassengerType", passenger.PassengerType, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFareCommision", passenger.FareCommision, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTourCode", passenger.TourCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sEndoso", passenger.Endoso, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFareBasic", passenger.FareBasic, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sExchange", passenger.Exchange, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sDocumentNumber", passenger.DocumentNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFrequentFlyer", passenger.FrecuentFlyer, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@iID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);

				connection.ExecuteCommandWithTransaction();

				return Convert.ToInt32(connection.GetParameter("@iID").ToString());
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Metodo encargado de crear el registro de un pago
		/// </summary>
		/// <param name="payment">Entidad con la información del pago</param>
		/// <param name="passengerId">Identificador del pasajero que realizó el pago</param>
		/// <returns>Retorna true o una excepción</returns>
		public bool SavePayment(Payment payment, int passengerId)
		{
			try
			{
				connection.CreateCommand("pro_InsertPayments", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iPassangerId", passengerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sPayments", payment.Payments, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@iPaymentTypeId", payment.PaymentTypeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCardNumber", payment.CardNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sApprovalNumber", payment.ApprovalNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFranchise", payment.Franchise, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sExpirationDate", payment.ExpirationDate, System.Data.DbType.String, System.Data.ParameterDirection.Input);

				connection.ExecuteCommandWithTransaction();

				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Metodo encargado de crear el registro de un remark
		/// </summary>
		/// <param name="remark">Entidad con la informaciópn del remark</param>
		/// <param name="passengerId">Identificador al que pertenece el remark</param>
		/// <returns></returns>
		public bool SaveRemarks(Remark remark, int passengerId)
		{
			try
			{
				connection.CreateCommand("pro_InsertRemarks", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iPassengerId", passengerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sRemarkText", remark.RemarkText, System.Data.DbType.String, System.Data.ParameterDirection.Input);

				connection.ExecuteCommandWithTransaction();

				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Metodo encargado de guardar la información de un tiquete
		/// </summary>
		/// <param name="ticket">Entidad con la información del tiquete</param>
		/// <param name="passengerId">Identificador del pasajero al que pertenece</param>
		/// <returns>Identificador del tiquete creado en el sistema</returns>
		public int SaveTicket(Ticket ticket, int passengerId)
		{
			try
			{
				connection.CreateCommand("pro_InsertTicket", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iPassengerID", passengerId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTktType", ticket.TktType, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sNumericAirlineCode", ticket.NumericAirline, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTicketNumber", ticket.TicketNumber, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sConjutiveTicketNumber", ticket.ConjutiveTicketNumber, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sEmision", ticket.Emmision, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@intID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.ExecuteCommandWithTransaction();

				return Convert.ToInt32(connection.GetParameter("@intID").ToString());
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Metodo encargado de almacenar la información del itinerario
		/// </summary>
		/// <param name="itinerary">Entidad con la información del itinerario</param>
		/// <param name="ticketId">Identificador del tiquete al que pertenece el itinerario</param>
		/// <returns></returns>
		public bool SaveItinerary(Itinerario itinerary, int ticketId)
		{
			try
			{
				connection.CreateCommand("pro_InsertItinerary", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iTicketId", ticketId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sItinerary", itinerary.Itinerary, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sClases", itinerary.Clases, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFechaPrimerVuelo", itinerary.FechaPrimerVuelo, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFechaUltimoVuelo", itinerary.FechaUltimoVuelo, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sHoraPrimerVuelo", itinerary.HoraPrimerVuelo, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sHoraUltimoVuelo", itinerary.HoraUltimoVuelo, System.Data.DbType.String, System.Data.ParameterDirection.Input);

				connection.ExecuteCommandWithTransaction();

				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Metodo encargado de insertar la información de la tarifa
		/// </summary>
		/// <param name="fare">Entidad con la información de la tarifa</param>
		/// <param name="ticketId">Identificador del tiquete</param>
		/// <returns></returns>
		public int SaveFare(Fare fare, int ticketId)
		{
			try
			{
				connection.CreateCommand("pro_InsertFare", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iTicketID", ticketId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCurrencyTypeCode", fare.CurrencyTypeCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sBaseFare", fare.BaseFare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCurrencyCodeEquiv", fare.CurrencyCodeEquiv, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sEquivalenteFare", fare.EquivalenteFare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCurrencyCodeTotal", fare.CurrencyCodeTotal, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTotal", fare.Total, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sBuyingRate1", fare.BuyingRate1, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sBuyingRate2", fare.BuyingRate2, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sFareCalculation", fare.FareCalculation, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sBaseFare1", fare.BaseFare1, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTax1", fare.Tax1, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@dValue1", fare.Value1, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTax2", fare.Tax2, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@dValue2", fare.Value2, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTax3", fare.Tax3, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@dValue3", fare.Value3, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@iID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);

				connection.ExecuteCommandWithTransaction();

				return Convert.ToInt32(connection.GetParameter("@iID").ToString());
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		/// <summary>
		/// Permite guardar la información de los impuestos.
		/// </summary>
		/// <param name="tax"></param>
		/// <param name="FareId"></param>
		/// <returns></returns>
		public bool SaveTax(Tax tax, int FareId)
		{
			try
			{
				connection.CreateCommand("pro_InsertTaxes", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@iIdFare", FareId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sCurrencyTypeCode", tax.CurrencyCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTaxAmount", tax.TaxAmount, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@sTaxCode", tax.TaxCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);

				connection.ExecuteCommandWithTransaction();

				return true;
			}
			catch (Exception)
			{
				throw;
			}
		}

		#endregion
		#region Transactions

		public void BeginTrans()
		{
			connection.BeginTransaction();
		}

		public void CommitTrans()
		{
			connection.CommitTransaction();
		}

		public void RollbackTrans()
		{
			connection.RollbackTransaction();
		}
		#endregion
		#region Automated Documents Venezuela

		public object InsertReferenceData_VE(FileCheck File, int CustTPID)
		{
			try
			{
				connection.CreateCommand("sp_ins_Reference", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@Id", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@ReferenceNumber", 0, System.Data.DbType.String, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@CustomerThirdPartyId", CustTPID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReferenceDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ExpirationDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CoinIATACode", File.CoinIATACode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Observation", "", System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@EmpSalesmanId", File.EmpAgentId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@EmpAgentId", File.EmpSalesmanId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TravelAgyBranchId", File.AgencyBranchId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DocStateId", 1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SalesTypeId", File.SalesTypeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public object InsertFileDetailData_VE(FileDetailsCheck FileData, FileCheck File)
		{
			try
			{
				connection.CreateCommand("SP_INS_FILEDETAIL_VE", 180000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@ID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@ProductId", FileData.ProductId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FareWithTaxes", FileData.FareWithTaxes, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FareWithOutTaxes", FileData.Fare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AmadeusValidationValue", FileData.AmadeusValidationValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileId", File.FileId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TMR", File.TMR, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxFirstName", FileData.PaxFirstName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxLastName", FileData.PaxLastName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxType", FileData.PaxType, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CEmyId", FileData.CEmyId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CReasonCodeId", FileData.CReasoncodeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CCostCenterId", FileData.CCostCenterId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ProductStateId", FileData.ProductStateId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DestinationID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileData.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReferenceValue", File.RM_ReferenceValue, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReferenceDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaymentModified", FileData.PaymentModified, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ForeignFare", FileData.ForeignFare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TourCode", FileData.TourCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FullFare", FileData.FullFare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@LowFare", FileData.LowFare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SCostCenterId", DBNull.Value, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DocumentId", FileData.DocumentID, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Passport", FileData.Pasaporte, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Phone1", FileData.Telefono, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Address1", FileData.Direccion, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public object InsertFileDetailData_Misc(FileDetailsCheck FileData, FileCheck File)
		{
			try
			{
				connection.CreateCommand("SP_INS_FILEDETAIL", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@ID", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				connection.AssingParameter("@ProductId", FileData.ProductId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FareWithTaxes", FileData.FareWithTaxes, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FareWithOutTaxes", FileData.Fare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@AmadeusValidationValue", FileData.AmadeusValidationValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileId", File.FileId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TMR", FileData.TMR, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxFirstName", FileData.PaxFirstName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxLastName", FileData.PaxLastName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaxType", FileData.PaxType, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CEmyId", FileData.CEmyId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CReasonCodeId", FileData.CReasoncodeId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@CCostCenterId", FileData.CCostCenterId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ProductStateId", FileData.ProductStateId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@DestinationID", File.DestinationId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileData.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReferenceValue", File.RM_ReferenceValue, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ReferenceDate", DateTime.Now, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PaymentModified", FileData.PaymentModified, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ForeignFare", FileData.ForeignFare, System.Data.DbType.Decimal, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TourCode", FileData.TourCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertTicketData_VEKIU(Ticket Tickets, FileDetailsCheck FileDetail_Data, bool IsChecked, bool isConjunted, List<FlightSegment> segments)
		{
			try
			{
				string Serie = Tickets.TicketNumber.Substring(0, 4);
				string TicketN = Tickets.TicketNumber.Substring(4, 6);
				connection.CreateCommand("SP_INS_TICKET", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailId", FileDetail_Data.FileDetailId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SupplierId", FileDetail_Data.SupplierId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SerieNumber", Serie, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TicketNumber", TicketN, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsConjunted", isConjunted, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsChecked", IsChecked, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsElectronic", true, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SpecialStock", -1, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				//connection.AssingParameter("@PointDeparture", segments[0].PointDeparture, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				//connection.AssingParameter("@PointArrival", segments[segments.Count - 1].PointArrival, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				//connection.AssingParameter("@HourDeparture", segments[0].HourDeparture, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				//connection.AssingParameter("@HourArrival", segments[segments.Count - 1].HourArrival, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void InsertaItineraryKIU(ItineraryKIU model)
		{
			connection.CreateCommand("sp_InsSItinerary", 100000, CommandType.StoredProcedure);
			connection.AssingParameter("@AirClassiD", model.AirClassId, DbType.Int32, ParameterDirection.Input);
			connection.AssingParameter("@DepartureDate", model.DepartureDate, DbType.DateTime, ParameterDirection.Input);
			connection.AssingParameter("@ArrivalDate", model.ArrivalDate, DbType.DateTime, ParameterDirection.Input);
			connection.AssingParameter("@FlightNumber", model.FlightNumber, DbType.String, ParameterDirection.Input);
			connection.AssingParameter("@FileDetailId", model.FiledetailId.FileDetailId, DbType.Int32, ParameterDirection.Input);
			connection.AssingParameter("@DepartureAirportIataCode", model.DepartureAirportIATACode, DbType.String, ParameterDirection.Input);
			connection.AssingParameter("@ArrivalAirportIataCode", model.ArrivalAirportIATACode, DbType.String, ParameterDirection.Input);
			connection.AssingParameter("@Refund", false, DbType.Boolean, ParameterDirection.Input);
			connection.ExecuteCommandWithTransaction();
		}

		public int GetPaymentMethodId(string cod)
		{
			try
			{
				connection.CreateCommand("sp_GetPaymentMethodIdByCode", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@code", cod, DbType.String, ParameterDirection.Input);
				return System.Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["Id"]);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public int GetAgencyAsSupplier_ID()
		{
			try
			{
				connection.CreateCommand("GetAgencyAsSupplierId", 100000, CommandType.StoredProcedure);
				return System.Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["ID"]);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public int GetTarjetaDummyIdMiscelaneos(int idCliente)
		{
			try
			{
				connection.CreateCommand("sp_GetTarjetaDummyIdMiscelaneos", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@id_Cliente", idCliente, DbType.Int32, ParameterDirection.Input);
				return System.Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["Id"]);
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

		public int GetIdClientebyDocument(string docNum, int docTypeId)
		{
			try
			{
				connection.CreateCommand("GetIdClientebyDocument", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@docNum", docNum, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@docTypeId", docTypeId, DbType.Int32, ParameterDirection.Input);
				if (connection.ExecuteQuery().Tables[0].Rows.Count > 0)
					return System.Convert.ToInt32(connection.ExecuteQuery().Tables[0].Rows[0]["ID"]);
				else
					return 0;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public string GetAirportNameByCitycode(string cityCod)
		{
			try
			{
				connection.CreateCommand("GetAirportNameByCitycode", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@citycode", cityCod, DbType.String, ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["airportName"].ToString();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public string GetAirportNameByLocationcodeKIU(string locationCode)
		{
			try
			{
				connection.CreateCommand("GetAirportNameByLocationcodeKIU", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@locationCode", locationCode, DbType.String, ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["airportName"].ToString();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public string GetSupplierByAcronymKIU(string amadeusiatacode, string acronimo)
		{
			try
			{
				connection.CreateCommand("GetSupplierByAcronymKIU", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@acronym", acronimo, DbType.String, ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["ID"].ToString();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public int GetAirClassIdByName(string name)
		{
			try
			{
				connection.CreateCommand("GetAirClassIdByName", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@name", name, DbType.String, ParameterDirection.Input);
				return System.Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0]["ID"]);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void UpdateFileDetailsTaxes(FileDetailsCheck model)
		{
			try
			{
				connection.CreateCommand("UpdateFileDetailsTaxes", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@FiledetailsID", model.FileDetailId, DbType.Int32, ParameterDirection.Input);
				connection.AssingParameter("@FareWithTaxes", model.FareWithTaxes, DbType.Decimal, ParameterDirection.Input);
				connection.AssingParameter("@Fare", model.Fare, DbType.Decimal, ParameterDirection.Input);
				connection.AssingParameter("@ForeignFare", model.ForeignFare, DbType.Decimal, ParameterDirection.Input);
				connection.AssingParameter("@TMR", model.TMR, DbType.Decimal, ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void UpdateFileCustomerIdKIU(FileCheck model)
		{
			try
			{
				connection.CreateCommand("UpdateFileCustomerIdKIU", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@CustomerID", model.CustomerId, DbType.Int32, ParameterDirection.Input);
				connection.AssingParameter("@FileId", model.FileId, DbType.Decimal, ParameterDirection.Input);
			
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public int LoadCustomerIdFromFileId(int FileId)
		{
			try
			{
				connection.CreateCommand("sp_load_Customer_From_File", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileID", FileId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return Convert.ToInt32(connection.ExecuteQueryWithCommand().Tables[0].Rows[0][0]);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		#region Inserta Logs





		public Int32 GetCompanyID()
		{
			try
			{
				connection.CreateCommand(" Select Top 1  id from Companies", 100000, System.Data.CommandType.Text);
				return Convert.ToInt32(connection.ExecuteQuery().Tables[0].Rows[0]["id"]);

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void SaveAuditLog(AuditLog model)
		{
			try
			{
				connection.CreateCommand("InsertAuditLog", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@DocumentValue", model.DocumentValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TransTypeCode", model.TransTypeCode, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TransDate", model.TransDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@UserName", model.UserName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public void SaveAuditLogWT(AuditLog model)
		{
			try
			{
				connection.CreateCommand("InsertAuditLog", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@DocumentValue", model.DocumentValue, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TransTypeCode", model.TransTypeCode, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TransDate", model.TransDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@UserName", model.UserName, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void SaveFADocumentTrace(Int32 FileId, Int32 TipoDocumento)
		{
			try
			{
				connection.CreateCommand("InsertFADocumentTrace", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@DocumentID", FileId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TipoDocumentoID", TipoDocumento, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void SaveInsertFile__FAIssueXDocument(Int32 FileId, Int32 IssueId)
		{
			try
			{
				connection.CreateCommand("InsertFile__FAIssueXDocument", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileID", FileId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FAIssueXDocumentID", IssueId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void SaveInvoiceIDToPDF(Int32 Invoiceid)
		{
			try
			{
				connection.CreateCommand("AD_INS_InvoiceToPDF", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@InvoiceID", Invoiceid, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);

				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}


		public void SaveInsertGDSFile(GDSFile model)
		{
			try
			{
				connection.CreateCommand("InsertGDSFile", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@Filename", model.Filename, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@PNR", model.PNR, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@GDSID", model.GDSID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				//         connection.AssingParameter("@XmlData", model.XmlData, System.Data.DbType.Xml, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@UploadDate", model.UploadDate, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@StateID", model.StateID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@IsIMR", model.IsIMR, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ErrorDescription", model.ErrorDescription, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@FileID", model.FileID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@GDSSign", model.GDSSign, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.ExecuteCommandWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		#endregion
		#endregion
        public DataSet GetTarjetaByCustomerId(int _customerId, int? fileId, bool H_TC_Owner)
        {

            if (H_TC_Owner)
            {
                _customerId = GetCompanyCustomerId();
                connection.CreateCommand("GetTarjetaByCustomerIdTCOwner", 100000, CommandType.StoredProcedure);
                connection.AssingParameter("@CustomerId", _customerId, DbType.Int32, ParameterDirection.Input);
                connection.AssingParameter("@FileId", fileId, DbType.Int32, ParameterDirection.Input);
            }
            else
            {
                connection.CreateCommand("GetTarjetaByCustomerId", 100000, CommandType.StoredProcedure);
                connection.AssingParameter("@CustomerId", _customerId, DbType.Int32, ParameterDirection.Input);
                connection.AssingParameter("@FileId", fileId, DbType.Int32, ParameterDirection.Input);
            }
            return connection.ExecuteQueryWithCommand();
        }
        public int GetCompanyCustomerId()
        {
            int customerAgencyID = 0;
            connection.CreateCommand("AD_LoadAgencyAsCustomer", 100000, CommandType.StoredProcedure);
            DataSet dsDatos = new DataSet();
            dsDatos = connection.ExecuteQueryWithCommand();
            if (dsDatos != null)
                if (dsDatos.Tables.Count > 0)
                    if (dsDatos.Tables[0].Rows.Count > 0)
                        customerAgencyID = Convert.ToInt32(dsDatos.Tables[0].Rows[0]["ID"]);
            return customerAgencyID;
        }
        public DataSet GetCompanyData()
        {
            connection.CreateCommand("AD_CompanyData", 100000, CommandType.StoredProcedure);
            return connection.ExecuteQueryWithCommand();
        }
		public DataSet ValidateFeeByCustomer(int _branchId, int _customerId, bool _isNacOrInt)
		{
			connection.CreateCommand("ValidateFeeByCustomer", 100000, CommandType.StoredProcedure);
			connection.AssingParameter("@BranchId", _branchId, DbType.Int32, ParameterDirection.Input);
			connection.AssingParameter("@CustomerID", _customerId, DbType.Int32, ParameterDirection.Input);
			connection.AssingParameter("@isNacOrInt", _isNacOrInt, DbType.Boolean, ParameterDirection.Input);
			return connection.ExecuteQueryWithCommand();
		}
		public void InsertPaymentsFee(int _fileDetailId, decimal _valor)
		{
			connection.CreateCommand("InsertPaymentsFee", 100000, CommandType.StoredProcedure);
			connection.AssingParameter("@fileDetailID", _fileDetailId, DbType.Int32, ParameterDirection.Input);
			connection.AssingParameter("@valor", _valor, DbType.Decimal, ParameterDirection.Input);
			connection.ExecuteCommandWithTransaction();
		}
		public short CreateCustomerOnline(Customer cust)
		{
			try
			{
				connection.CreateCommand("CreateCustomerOnlineV2", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@Nombres", cust.Nombres, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Apellidos", cust.Apellidos, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@NumDoc", cust.NumDoc, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TipoDoc", cust.TipoDoc, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Tel", cust.Tel, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Dir", cust.Dir, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Cel", cust.Cel, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Mail", cust.Mail, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Cities", cust.Cities, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@ElectronicBilling", cust.ElectronicBilling, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@VerificationDigit", cust.VerificationDigit, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Mail2", cust.Mail2, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Naturaleza", cust.Naturaleza, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@TypeRefID", cust.TypeRefID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@Responsabilities", cust.Responsabilities, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@Obligations", cust.Obligations, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@ZipCode", cust.ZipCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@ContactName", cust.Contact, System.Data.DbType.String, System.Data.ParameterDirection.Input);


                _CreatePSState = cust.StateID;


                return Convert.ToInt16(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].ItemArray[0]);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
        public short LoadTA()
		{
			try
			{
				connection.CreateCommand("AD_LoadTA", 100000, System.Data.CommandType.StoredProcedure);

				return Convert.ToInt16(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].ItemArray[0]);
			}
			catch (Exception ex)
			{
				return 0;
			}
		}
        public DataSet OnlineAngencyConfig()
		{
			try
			{
				connection.CreateCommand("OnlineAngencyConfigOK", 100000, System.Data.CommandType.StoredProcedure);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public DataSet GetTaxCodeBySubproductID(int SubProdID)
		{
			try
			{
				connection.CreateCommand("sp_GetTax", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intSubProductId", SubProdID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public object FileDetailTA(int FileDetail)
		{
			try
			{
				connection.CreateCommand("sp_FileDetailTA", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailID", FileDetail, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@inserta", Convert.ToByte(1), System.Data.DbType.Byte, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandWithTransaction();

			}
			catch (Exception ex)
			{
				return "No se pudo insertar la tarifa administrativa";
			}
		}
		public DataSet LoadFileDetailTA(int FileDetail)
		{
			try
			{

				connection.CreateCommand("sp_LoadFileDetailTA", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@FileDetailID", FileDetail, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return connection.ExecuteCommandQueryWithTransaction();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public int ValidateSubproductTaxes(string AmadeusCode, int SubProductID)
		{
			try
			{
				connection.CreateCommand("AD_ValidateSubproductTaxes", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@AmadeusCode", AmadeusCode, System.Data.DbType.String, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@SubProductID", SubProductID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				connection.AssingParameter("@Result", 0, System.Data.DbType.Int32, System.Data.ParameterDirection.Output);
				return System.Convert.ToInt32(connection.ExecuteCommandWithTransaction());
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public string GetTaxCodeBySubproductIDMkpFee(int SubProdID)
		{
			try
			{
				connection.CreateCommand("sp_GetTax", 100000, System.Data.CommandType.StoredProcedure);
				connection.AssingParameter("@intSubProductId", SubProdID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
				return Convert.ToString(connection.ExecuteQueryWithCommand().Tables[0].Rows[0].ItemArray[2]);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
        public DataTable isOnlineOID(string _OID, string _sign)
		{
			try
			{
				connection.CreateCommand("isOnlineOID", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@OID", _OID, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@SIGN", _sign, DbType.String, ParameterDirection.Input);
				return connection.ExecuteQueryWithCommand().Tables[0];

			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public String GeneraFacturaOnline(Invoice model)
		{
			try
			{
				connection.CreateCommand("GeneraFacturaOnline", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@MachineName", model.PcName, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@FileId", model.FileId, DbType.Int32, ParameterDirection.Input);
				connection.AssingParameter("@insStock", model.hasStock, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@TipoDoc", model.TipoDoc, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@NumDoc", model.NumDoc, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@BalanceValue", model.balance.BalanceValue, DbType.Decimal, ParameterDirection.Input);
				connection.AssingParameter("@rmTv", model.rmTv, DbType.Int32, ParameterDirection.Input);
				if (model.hasStock)
				{
					connection.AssingParameter("@SerieNumber", model.stock.SerieNumber, DbType.String, ParameterDirection.Input);
					connection.AssingParameter("@TicketNumber", model.stock.TicketNumber, DbType.String, ParameterDirection.Input);
					connection.AssingParameter("@UseSupplierId", model.stock.UseSupplierId, DbType.Int32, ParameterDirection.Input);
					connection.AssingParameter("@ProductStateId", model.stock.ProductStateId, DbType.Int32, ParameterDirection.Input);
					connection.AssingParameter("@StockTypeId", model.stock.StockTypeId, DbType.Int32, ParameterDirection.Input);
				}
				connection.AssingParameter("@OS", model.OS, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@RESPONSE", string.Empty, DbType.String, ParameterDirection.Output, 1000);
				connection.ExecuteCommand();
				return connection.GetParameter("@RESPONSE").ToString();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public String GeneraFacturaOnlinePNR(Invoice model)
		{
			try
			{
				connection.CreateCommand("GeneraFacturaOnline_PNR", 100000, CommandType.StoredProcedure);
				connection.AssingParameter("@MachineName", model.PcName, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@FileId", model.FileId, DbType.Int32, ParameterDirection.Input);
				connection.AssingParameter("@insStock", model.hasStock, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@TipoDoc", model.TipoDoc, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@NumDoc", model.NumDoc, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@BalanceValue", model.balance.BalanceValue, DbType.Decimal, ParameterDirection.Input);
				connection.AssingParameter("@rmTv", model.rmTv, DbType.Int32, ParameterDirection.Input);
				connection.AssingParameter("@NumArchivos", model.NumArchivos, DbType.Int32, ParameterDirection.Input);
				if (model.hasStock)
				{
					connection.AssingParameter("@SerieNumber", model.stock.SerieNumber, DbType.String, ParameterDirection.Input);
					connection.AssingParameter("@TicketNumber", model.stock.TicketNumber, DbType.String, ParameterDirection.Input);
					connection.AssingParameter("@UseSupplierId", model.stock.UseSupplierId, DbType.Int32, ParameterDirection.Input);
					connection.AssingParameter("@ProductStateId", model.stock.ProductStateId, DbType.Int32, ParameterDirection.Input);
					connection.AssingParameter("@StockTypeId", model.stock.StockTypeId, DbType.Int32, ParameterDirection.Input);
				}
				connection.AssingParameter("@OS", model.OS, DbType.String, ParameterDirection.Input);
				connection.AssingParameter("@RESPONSE", string.Empty, DbType.String, ParameterDirection.Output, 1000);
				connection.ExecuteCommand();
				return connection.GetParameter("@RESPONSE").ToString();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public Decimal GetDecimalValue(string val)
		{
			decimal output = 0;
			return decimal.TryParse(val, out output) ? decimal.Parse(val) : 0;
		}
		public DataSet GetFeeData()
		{
			try
			{
				connection.CreateCommand("AD_ListFee_Markup", 100000, System.Data.CommandType.StoredProcedure);

				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}
		public DataSet GetExtras()
		{
			try
			{
				connection.CreateCommand("AD_ListExtras", 100000, System.Data.CommandType.StoredProcedure);

				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
        public DataSet GetDescuentos()
		{
			try
			{
				connection.CreateCommand("AD_ListDescuentos", 100000, System.Data.CommandType.StoredProcedure);

				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
        public DataSet GetResponsabilities(int Type)
        {
            try
            {
                connection.CreateCommand("AD_LoadRespAndObligations", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@Type", Type, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);

                return connection.ExecuteQueryWithCommand();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet GetHotNalInt()
		{
			try
			{
				connection.CreateCommand("AD_ListHotNal_Int", 100000, System.Data.CommandType.StoredProcedure);

				return connection.ExecuteQueryWithCommand();
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}
		public DataSet getInvoice(int minvoiceID)
		{
			connection.CreateCommand("AD_LIST_INVOICE", 100000, System.Data.CommandType.StoredProcedure);
			connection.AssingParameter("@InvoiceID", minvoiceID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
			return connection.ExecuteQueryWithCommand();
		}
		public DataSet GetParameters(int invoiceID)
		{
			connection.CreateCommand("AD_LoadParameterINVOICE", 100000, System.Data.CommandType.StoredProcedure);
			connection.AssingParameter("@InvoiceID", invoiceID, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
			return connection.ExecuteQueryWithCommand();
		}
		public DataSet GetDatosFactura(int invoiceid)
		{
			connection.CreateCommand("AD_LoadGetDatosFactura", 100000, System.Data.CommandType.StoredProcedure);
			connection.AssingParameter("@InvoiceID", invoiceid, DbType.Int32, System.Data.ParameterDirection.Input);
			return connection.ExecuteQueryWithCommand();

		}
		public void SaveEmailTrace(int invoiceID, int customerid, int estado, string description)
		{
			connection.CreateCommand("AD_InsertEmailTrace", 100000, CommandType.StoredProcedure);
			connection.AssingParameter("@customerid", customerid, DbType.Int32, ParameterDirection.Input);
			connection.AssingParameter("@invoiceid", invoiceID, DbType.Int32, ParameterDirection.Input);
			connection.AssingParameter("@stateid", estado, DbType.Int32, ParameterDirection.Input);
			connection.AssingParameter("@description", description, DbType.String, ParameterDirection.Input);

			connection.ExecuteCommandWithTransaction();

        }
        public DataSet getReports(int travelagencybranchId)
        {
            connection.CreateCommand("sp_ListInvoiceFormats", 100000, System.Data.CommandType.StoredProcedure);
            connection.AssingParameter("@travelagencybranchId", travelagencybranchId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
            return connection.ExecuteQueryWithCommand();
        }
        public DataSet GetSPFacturar(String invoiceIni, String invoiceFin, String travelAgencyBranchId, string sP, string prefix)
        {
            connection.CreateCommand(sP, 100000, System.Data.CommandType.StoredProcedure);
            connection.AssingParameter("@InitialInvoiceNumber", int.Parse(invoiceIni), System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
            connection.AssingParameter("@EndInvoiceNumber", int.Parse(invoiceFin), System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
            connection.AssingParameter("@travelagencybranchId", int.Parse(travelAgencyBranchId), System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
            return connection.ExecuteQueryWithCommand();

		}
		public DataSet getlistSucursales()
		{
			connection.CreateCommand("AD_ListSucursales", 100000, CommandType.StoredProcedure);
			return connection.ExecuteQueryWithCommand();


		}
		public DataSet getlistSucursalesExt(String branchid)
		{
			connection.CreateCommand("AD_ListSucursalesExt", 100000, CommandType.StoredProcedure);
			connection.AssingParameter("@branchid", int.Parse(branchid), System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
			return connection.ExecuteQueryWithCommand();
		}
		public DataSet getRelation(string code)
		{
			connection.CreateCommand("AD_LoadExternalBranch", 100000, CommandType.StoredProcedure);
			connection.AssingParameter("@codebranch", code, System.Data.DbType.String, System.Data.ParameterDirection.Input);
			return connection.ExecuteQueryWithCommand();
		}
		public void saveExternalBranch(string cod, string descrp, int branchid)
		{
			connection.CreateCommand("AD_InsertExternalBranch", 100000, CommandType.StoredProcedure);
			connection.AssingParameter("@code", cod, DbType.String, ParameterDirection.Input);
			connection.AssingParameter("@description", descrp, DbType.String, ParameterDirection.Input);
			connection.AssingParameter("@agencybranchid", branchid, DbType.Int32, ParameterDirection.Input);


			connection.ExecuteCommandWithTransaction();

		}

		#region CJaramillo  19/02/2019 - Se revisa si se debe o no generar facturacion electronica
		public DataSet ValidateEnabledElectronicBilling()
		{
			connection.CreateCommand("FE_GetEnabledElectronicBilling", 100000, CommandType.StoredProcedure);
			return connection.ExecuteQueryWithCommand();
		}
		#endregion

	}
}

