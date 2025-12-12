using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using System.Xml.Linq;

namespace AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements
{
    public class LogManagement
    {
        DataAccessBase connection = null;
        public LogManagement()
        {
            connection = new DataAccessBase();
        }

        /// <summary>
        /// Metodo encargado de almacenar el log de la aplicación
        /// </summary>
        /// <param name="record"></param>
        /// <param name="exception"></param>
        /// <param name="applicationId"></param>
        public void SaveLog(Record record, string exception, int applicationId)
        {
            try
            {
                connection.OpenConnection();
                connection.CreateCommand("pro_InsertLog", 100000, System.Data.CommandType.StoredProcedure);
                connection.AssingParameter("@RecordLocator", record.RecordLocator, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@BookingAgentSine", record.BookingAgentSine, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@OfficeIDBooking", record.OfficeIDBooking, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@FILENAME", record.FileName, System.Data.DbType.String, System.Data.ParameterDirection.Input);                
                connection.AssingParameter("@ERROR", exception, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                connection.AssingParameter("@ApplicationId", applicationId, System.Data.DbType.Int32, System.Data.ParameterDirection.Input);
                connection.ExecuteCommand();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                connection.CloseConnection();
            }
        }
        public void SaveLogEB(int originid, string request, string response, DateTime datereq, DateTime dateres, bool state, string Identification)
        {
            try
            {
                this.connection.OpenConnection();
                this.connection.CreateCommand("FE_SaveLogWS", 100000, System.Data.CommandType.StoredProcedure);
                this.connection.AssingParameter("@originid", (object)originid, System.Data.DbType.Int16, System.Data.ParameterDirection.Input);
                this.connection.AssingParameter("@request", (object)request, System.Data.DbType.Xml, System.Data.ParameterDirection.Input);
                this.connection.AssingParameter("@response", (object)response, System.Data.DbType.Xml, System.Data.ParameterDirection.Input);
                this.connection.AssingParameter("@daterequest", (object)datereq, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                this.connection.AssingParameter("@state", (object)state, System.Data.DbType.Boolean, System.Data.ParameterDirection.Input);
                this.connection.AssingParameter("@dateresponse", (object)dateres, System.Data.DbType.DateTime, System.Data.ParameterDirection.Input);
                this.connection.AssingParameter("@Identification", (object)Identification, System.Data.DbType.String, System.Data.ParameterDirection.Input);
                this.connection.ExecuteCommand();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                this.connection.CloseConnection();
            }
        }

    }
}
