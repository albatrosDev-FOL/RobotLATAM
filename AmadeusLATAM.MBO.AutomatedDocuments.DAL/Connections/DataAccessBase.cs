using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace AmadeusLATAM.MBO.AutomatedDocuments.DAL
{
    public class DataAccessBase
    {
        #region Atributos
        /// <summary>
        /// Objeto de conexión SQL Server
        /// </summary>
        private SqlConnection oConnection;
        
        /// <summary>
        /// Objeto de ejecución de comandos de SQL Server
        /// </summary>
        private SqlCommand oCommand;

        /// <summary>
        /// Objeto de ejecución de transacciones de SQL Server
        /// </summary>
        private SqlTransaction oTransaction;
        #endregion

        #region Methods
        /// <summary>
        /// Constructor de la clase de conexión
        /// </summary>
        public DataAccessBase()
        {
            this.oConnection = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ToString());
        }

        /// <summary>
        /// Abre conexión de base de datos
        /// </summary>
        public void OpenConnection()
        {
            this.oConnection.Open();
        }

        /// <summary>
        /// Cierra la conexión de base de datos
        /// </summary>
        public void CloseConnection()
        {
            this.oConnection.Close();
        }

        /// <summary>
        /// Crea un comando de SQL que será ejecutado en la base de datos
        /// </summary>
        /// <param name="str_comando"></param>
        /// <param name="int_timeOut"></param>
        public void CreateCommand(string str_command, int int_timeOut, CommandType enu_Type)
        {
            this.oCommand = new System.Data.SqlClient.SqlCommand(str_command, this.oConnection);
            this.oCommand.CommandTimeout = int_timeOut;
            this.oCommand.CommandType = enu_Type;
        }

        /// <summary>
        /// Asigna un parámetro 
        /// </summary>
        /// <param name="str_nombreParametro">Nombre del parámetro que recibe el comando</param>
        /// <param name="oValor">Valor que recibe el parámetro del comando</param>
        /// <param name="enu_tipo">Tipo de dato que recibe el parámetro</param>
        public void AssingParameter(string str_Parametername, object oValue, System.Data.DbType enu_tipo, ParameterDirection enu_direccion)
        {
            System.Data.SqlClient.SqlParameter oParameter = new System.Data.SqlClient.SqlParameter(str_Parametername, oValue);
            oParameter.DbType = enu_tipo;
            oParameter.Direction = enu_direccion;
            
            this.oCommand.Parameters.Add(oParameter);
        }

        /// <summary>
        /// Asigna un parámetro 
        /// </summary>
        /// <param name="str_nombreParametro">Nombre del parámetro que recibe el comando</param>
        /// <param name="oValor">Valor que recibe el parámetro del comando</param>
        /// <param name="enu_tipo">Tipo de dato que recibe el parámetro</param>
        public void AssingParameter(string str_Parametername, object oValue, System.Data.DbType enu_tipo, ParameterDirection enu_direccion, int size)
        {
            System.Data.SqlClient.SqlParameter oParameter = new System.Data.SqlClient.SqlParameter(str_Parametername, oValue);
            oParameter.DbType = enu_tipo;
            oParameter.Direction = enu_direccion;
            oParameter.Size = size;
            this.oCommand.Parameters.Add(oParameter);
        }

        /// <summary>
        /// Obtiene el valor de un parámetro 
        /// </summary>
        /// <param name="str_nombreParametro">Nombre del parámetro que recibe se desea obtener el valor.</param>
        public object GetParameter(string str_Parametername)
        {
            return this.oCommand.Parameters[str_Parametername].Value;
        }

        /// <summary>
        /// Ejecuta el comando especificado en los otros métodos
        /// </summary>
        public object ExecuteCommand()
        { 
            if (oCommand.Connection.State != ConnectionState.Open)
                oCommand.Connection.Open();
            
            object oResult = this.oCommand.ExecuteScalar();

            if (oCommand.Connection.State != ConnectionState.Open)
                oCommand.Connection.Open();

            foreach (System.Data.SqlClient.SqlParameter oParameter in this.oCommand.Parameters)
            {
                if (oParameter.Direction == ParameterDirection.Output)
                    return oParameter.Value;
            }
            return oResult;
        }
        
        /// <summary>
        /// Retorna un dataset con los resultados de la consulta solicitada por medio de los otros métodos
        /// </summary>
        /// <returns></returns>
        public DataSet ExecuteQuery()
        {
            DataSet ds_data = new DataSet();
            System.Data.SqlClient.SqlDataAdapter da_data = new System.Data.SqlClient.SqlDataAdapter(this.oCommand);            
            da_data.Fill(ds_data);
            return ds_data;
        }

        /// <summary>
        /// Retorna un dataset con los resultados de la consulta solicitada por medio de los otros métodos
        /// </summary>
        /// <returns></returns>
        public DataSet ExecuteQueryWithCommand()
        {
            oCommand.Transaction = oTransaction;
            DataSet ds_data = new DataSet();
            System.Data.SqlClient.SqlDataAdapter da_data = new System.Data.SqlClient.SqlDataAdapter(this.oCommand);
            da_data.Fill(ds_data);
            return ds_data;
        }

       /// <summary>
        /// Ejecuta el comando en una transacción
        /// </summary>
        public object ExecuteCommandWithTransaction()
        {
            if (oConnection.State != ConnectionState.Open)
                oConnection.Open();

            oCommand.Transaction = oTransaction;
            object oResult = new object();
            this.oCommand.ExecuteScalar();

            foreach (System.Data.SqlClient.SqlParameter oParameter in this.oCommand.Parameters)
            {
                if (oParameter.Direction == ParameterDirection.Output)
                    return oParameter.Value;
            }
            return oResult;
        }

        public DataSet ExecuteCommandQueryWithTransaction()
        {
            if (oConnection.State != ConnectionState.Open)
                oConnection.Open();

            oCommand.Transaction = oTransaction;
           
            DataSet oResult = new DataSet();
            SqlDataAdapter oAdapter = new SqlDataAdapter(oCommand);
            oAdapter.Fill(oResult);

            return oResult;
        }

        public void BeginTransaction()
        {
            if (oConnection.State != ConnectionState.Open)
                oConnection.Open();

            oTransaction = oConnection.BeginTransaction();
        }

        public IDbTransaction BeginTransactionTwo()
        {
            if (oConnection.State != ConnectionState.Open)
                oConnection.Open();

            return oConnection.BeginTransaction();
        }

        public void CommitTransaction()
        {
            if (oTransaction != null)
                oTransaction.Commit();

            if (oConnection != null && oConnection.State != ConnectionState.Closed)
                oConnection.Close();
        }

        public void RollbackTransaction()
        {
            if (oTransaction != null)
                oTransaction.Rollback();

            if (oConnection != null && oConnection.State != ConnectionState.Closed)
                oConnection.Close();
        }
        #endregion
    }
}