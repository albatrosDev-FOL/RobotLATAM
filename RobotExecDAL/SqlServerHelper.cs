using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Data;
using System.Data.SqlClient;


namespace RobotExecDAL
{
    public class SqlServerHelper
    {
        /// <summary>
        /// Conexión a base de datos
        /// </summary>
        private SqlDatabase database;

        /// <summary>
        /// Constructor de clase
        /// </summary>
        /// <param name="cadenaConexion">Parametros de cadena usada para inicializar la conexión</param>
        public SqlServerHelper(string name)
        {
            string conn = ConfigurationManager.ConnectionStrings[name].ConnectionString;
            database = new SqlDatabase(conn);
        }

        #region Operaciones con sentencias SQL
        /// <summary>
        /// Ejecutar sentencia SQL de consulta
        /// </summary>
        /// <param name="sentenciaSql">Sentencia SQL</param>
        /// <param name="parametros">Parámetros de sentencia</param>
        /// <returns>DataSet con resultado de consulta</returns>
        public DataSet Consultar(string sentenciaSql, Dictionary<string, object> parametros)
        {
            DbCommand comando = PrepararComando(sentenciaSql, parametros);
            return database.ExecuteDataSet(comando);
        }

        /// <summary>
        /// Ejecutar sentencia SQL que no produce resultados
        /// </summary>
        /// <param name="sentenciaSql">Sentencia SQL</param>
        /// <param name="parametros">Parámetros de sentencia</param>
        public void Ejecutar(string sentenciaSql, Dictionary<string, object> parametros)
        {
            DbCommand comando = PrepararComando(sentenciaSql, parametros);
            database.ExecuteNonQuery(comando);
        }

        /// <summary>
        /// Ejecutar sentencia SQL de consulta que produce un único resultado
        /// </summary>
        /// <typeparam name="T">Tipo de dato esperado del resultado</typeparam>
        /// <param name="sentenciaSql">Sentencia SQL</param>
        /// <param name="parametros">Parámetros de sentencia</param>
        /// <returns>Resultado de consulta convertido al tipo especificado</returns>
        public T EjecutarRetorno<T>(string sentenciaSql, Dictionary<string, object> parametros)
        {
            DbCommand comando = PrepararComando(sentenciaSql, parametros);
            return (T)database.ExecuteScalar(comando);
        }

        #endregion

        #region Operaciones con SPs

        /// <summary>
        /// Ejecutar SP de consulta
        /// </summary>
        /// <param name="procedimientoAlmacenado">Nombre de SP</param>
        /// <param name="parametros">Parámetros de SP</param>
        /// <returns>DataSet con resultado de ejecución</returns>
        public DataSet ConsultarSP(string procedimientoAlmacenado, Dictionary<string, object> parametros)
        {
            
            DbCommand comando = PrepararComandoSP(procedimientoAlmacenado, parametros);
            return database.ExecuteDataSet(comando);
        }

        /// <summary>
        /// Ejecutar SP de consulta
        /// </summary>
        /// <param name="procedimientoAlmacenado">Nombre de SP</param>
        /// <returns>DataSet con resultado de ejecución</returns>
        public DataSet ConsultarSinParametrosSP(string procedimientoAlmacenado)
        {
            DbCommand comando = PrepararComandoSinParametrosSP(procedimientoAlmacenado);
            return database.ExecuteDataSet(comando);
        }

        /// <summary>
        /// Ejecutar SP que no retorna resultado
        /// </summary>
        /// <param name="procedimientoAlmacenado">Nombre de SP</param>
        /// <param name="parametros">Parámetros de SP</param>
        public void EjecutarSP(string procedimientoAlmacenado, Dictionary<string, object> parametros)
        {
            DbCommand comando = PrepararComandoSP(procedimientoAlmacenado, parametros);
            database.ExecuteNonQuery(comando);
        }

        /// <summary>
        /// Ejecutar SP que no retorna resultado
        /// </summary>
        /// <param name="procedimientoAlmacenado">Nombre de SP</param>
        /// <param name="parametros">Parámetros de SP</param>
        public IDataReader ConsultaAutocomplete(string procedimientoAlmacenado, Dictionary<string, object> parametros)
        {
            DbCommand comando = PrepararComandoSP(procedimientoAlmacenado, parametros);
            database.ExecuteReader(comando);

            return database.ExecuteReader(comando);
        }

        /// <summary>
        /// Ejecutar SP que no retorna resultado y que no necesita parametros
        /// </summary>
        /// <param name="procedimientoAlmacenado">Nombre de SP</param>
        /// <param name="parametros">Parámetros de SP</param>
        public void EjecutarSinParametrosSP(string procedimientoAlmacenado)
        {
            DbCommand comando = PrepararComandoSinParametrosSP(procedimientoAlmacenado);
            database.ExecuteNonQuery(comando);
        }

        /// <summary>Ejecutar SP que produce retorna un parametro de salidad</summary>
        /// <typeparam name="T">Tipo de dato esperado del resultado</typeparam>
        /// <param name="procedimientoAlmacenado">Nombre de SP</param>
        /// <param name="parametros">Parámetros de SP</param>
        /// <returns>Resultado de ejecución convertido al tipo especificado</returns>
        public object EjecutarSPRetornoParametro(string procedimientoAlmacenado, Dictionary<string, object> parametros, string nameParametroInputOutput)
        {
            DbCommand comando = PrepararComandoSP(procedimientoAlmacenado, parametros);

            database.ExecuteScalar(comando);
            return comando.Parameters[nameParametroInputOutput.Trim()].Value;
        }

        /// <summary>
        /// Ejecutar SP que produce un único resultado
        /// </summary>
        /// <typeparam name="T">Tipo de dato esperado del resultado</typeparam>
        /// <param name="procedimientoAlmacenado">Nombre de SP</param>
        /// <param name="parametros">Parámetros de SP</param>
        /// <returns>Resultado de ejecución convertido al tipo especificado</returns>
        public T EjecutarRetornoSP<T>(string procedimientoAlmacenado, Dictionary<string, object> parametros)
        {
            DbCommand comando = PrepararComandoSP(procedimientoAlmacenado, parametros);
            return (T)database.ExecuteScalar(comando);
        }


        #endregion

        #region Métodos privados

        /// <summary>
        /// Carga parámetros en comando
        /// </summary>
        /// <param name="sentenciaSQL">Sentencia SQL con parámetros</param>
        /// <param name="parametros">Parámetros de sentencia</param>
        /// <returns>Comando con parámetros cargados</returns>
        /// <remarks>También asigna timeout de comando</remarks>
        private DbCommand PrepararComando(string sentenciaSQL, Dictionary<string, object> parametros)
        {
            SqlCommand comando = (SqlCommand)database.GetSqlStringCommand(sentenciaSQL);
            comando.CommandTimeout = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CommandTimeout"].ToString()); ;

            if (parametros != null)
            {
                foreach (KeyValuePair<string, object> par in parametros)
                {
                    comando.Parameters.Add(new SqlParameter(par.Key, par.Value));
                }
            }

            return comando;
        }

        /// <summary>
        /// Carga parámetros de SP en comando
        /// </summary>
        /// <param name="procedimientoAlmacenado">Nombre de SP</param>
        /// <param name="parametros">Parámetros de sentencia</param>
        /// <returns>Comando con parámetros cargados</returns>
        /// <remarks>También asigna timeout de comando y detecta metadata de parámetros</remarks>
        private DbCommand PrepararComandoSP(string procedimientoAlmacenado, Dictionary<string, object> parametros)
        {
            DbCommand comando = database.GetStoredProcCommand(procedimientoAlmacenado);
           
            comando.CommandTimeout = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CommandTimeout"].ToString());
            database.DiscoverParameters(comando);

            if (parametros != null)
            {
                foreach (DbParameter par in comando.Parameters)
                {
                    // Asigna valor a parámetros de entrada o entrada/salida
                    if (par.Direction == ParameterDirection.Input || par.Direction == ParameterDirection.InputOutput)
                    {
                        string parameterName = par.ParameterName.Trim();
                        par.Value = parametros.ContainsKey(parameterName) ? parametros[parameterName] : null;
                    }
                }
            }

            return comando;
        }


        private DbCommand PrepararComandoSinParametrosSP(string procedimientoAlmacenado)
        {
            DbCommand comando = database.GetStoredProcCommand(procedimientoAlmacenado);
            comando.CommandTimeout = int.Parse(System.Configuration.ConfigurationManager.AppSettings["CommandTimeout"].ToString());
            database.DiscoverParameters(comando);
            return comando;
        }
        #endregion
    }
}
