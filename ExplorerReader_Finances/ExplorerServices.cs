using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.Text;

namespace ExplorerReader_Finances
{
    public class ExplorerServices
    {
        public string token;

        public T InvocarPorGet<T>(string url, Dictionary<string, object> parametrosUrl = null, Dictionary<string, string> headers = null)
        {
            if (url == null)
                throw new ArgumentNullException("url");

            HttpWebRequest request = ConstruirParametrosUrl(url, parametrosUrl);

            AgregarEncabezados(headers, ref request);

            request.Method = "GET";

            return InvocarServicio<T>(request);
        }

        public T InvocarPorPost<T>(string url, object parametroBody, Dictionary<string, object> parametrosUrl = null, Dictionary<string, string> headers = null)
        {
            if (url == null)
                throw new ArgumentNullException("url");

            HttpWebRequest request = ConstruirParametrosUrl(url, parametrosUrl);
            request.Method = "POST";
            AgregarEncabezados(headers, ref request);
            ConstruirBody(parametroBody, ref request);

            return InvocarServicio<T>(request);
        }

        private HttpWebRequest ConstruirParametrosUrl(string url, Dictionary<string, object> parametros)
        {
            StringBuilder sb = new StringBuilder();
            if (parametros != null)
                foreach (var parametro in parametros)
                    sb.AppendFormat("{0}={1}&", parametro.Key, parametro.Value);

            var request = (HttpWebRequest)WebRequest.Create(string.Format("{0}?{1}", url, sb));
            return request;
        }

        private void AgregarEncabezados(Dictionary<string, string> headers, ref HttpWebRequest request)
        {
            if (headers != null)
                foreach (var header in headers)
                    request.Headers.Add(header.Key, header.Value);
        }

        private void ConstruirBody(object parametro, ref HttpWebRequest request)
        {
            string body = string.Empty;
            if (parametro != null)
            {
                var dataContractSerializer = new DataContractJsonSerializer(parametro.GetType());
                using (var memorystream = new MemoryStream())
                {
                    using (var streamreader = new StreamReader(memorystream))
                    {
                        dataContractSerializer.WriteObject(memorystream, parametro);
                        memorystream.Position = 0;
                        body = streamreader.ReadToEnd();
                    }
                }
            }
            try
            {
                using (var stramwriter = new StreamWriter(request.GetRequestStream()))
                {
                    stramwriter.Write(body);
                }
            }
            catch (WebException wex)
            {
                if (wex.Status == WebExceptionStatus.ConnectFailure)
                {
                }

            }
        }

        private T InvocarServicio<T>(HttpWebRequest request)
        {
            request.Accept = "application/json";
            request.Headers.Add(HttpRequestHeader.Authorization, token);

            if (!string.IsNullOrEmpty(token))
            {
                request.PreAuthenticate = true;
                request.Headers["Authorization"] = "Bearer " + token;
            }

            request.ContentType = @"application/json";

            System.Net.WebException exception = null;

            HttpWebResponse response = null;

            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls13;

            try
            {
                response = (HttpWebResponse)request.GetResponse();
            }
            catch (System.Net.WebException ex)
            {
                exception = ex;
                response = (HttpWebResponse)ex.Response;
            }

            if (response == null)
            {
                if (exception == null)
                    LanzarExcepcionPorDefecto("002404", "Página no encontrada", request.RequestUri.ToString());
                else
                    LanzarExcepcionPorDefecto("002404", exception.Message, request.RequestUri.ToString());
            }
            T resultado = default(T);

            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    //DESERIALIZAR EL JSON DE LA RESPUESTA A OBJETO
                    resultado = DeserializarResponse<T>(response);
                    break;
                case HttpStatusCode.Forbidden:
                case HttpStatusCode.Unauthorized:
                case HttpStatusCode.PartialContent:
                    var excepcion = DeserializarResponse<ExceptionInfo>(response);
                    excepcion.Url = request.RequestUri.ToString();
                    throw new FaultException<ExceptionInfo>(excepcion, excepcion.Descripcion);
                case HttpStatusCode.MethodNotAllowed:
                    LanzarExcepcionPorDefecto("002" + response.StatusCode, "Metodo no permitido, cambie a GET, POST, PUT o DELETE ", request.RequestUri.ToString());
                    break;
                case HttpStatusCode.InternalServerError:
                    var name = response.Headers["ELMAH_NAME"];
                    var id = response.Headers["ELMAH_ID"];
                    if (id == null && name == null)
                    {
                        LanzarExcepcionPorDefecto("002", response.ToString(), request.RequestUri.ToString());
                    }
                    var mensage = string.Format("RESP='Error interno del servicio' ID='{0}', SERVICE_ERROR={1}", id, name);
                    LanzarExcepcionPorDefecto("002", mensage, request.RequestUri.ToString());
                    break;
                default:
                    LanzarExcepcionPorDefecto("002" + response.StatusCode, response.StatusDescription, request.RequestUri.ToString());
                    break;

            }

            return resultado;
        }

        private static T DeserializarResponse<T>(HttpWebResponse response)
        {
            T resultado = default(T);
            var responsestream = response.GetResponseStream();
            var dataContractSerializer1 = new DataContractJsonSerializer(typeof(T));
            try
            {
                resultado = (T)dataContractSerializer1.ReadObject(responsestream);
            }
            catch (SerializationException ex)
            {
                var message = string.Format("No se puede deserializar al tipo {0}", typeof(T));
            }

            return resultado;
        }

        protected static void LanzarExcepcionPorDefecto(string codigo = "002", string mensaje = "Error interno del servicio", string url = null)
        {
            var message = string.Format("{0} '{1}'", mensaje, url);
            var ex = new FaultException<ExceptionInfo>(new ExceptionInfo(codigo, mensaje, url), message);
            throw ex;
        }
    }
}
