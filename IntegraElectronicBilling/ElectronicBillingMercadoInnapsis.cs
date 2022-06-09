using IntegraTypes.Mercado;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace IntegraElectronicBilling
{
    public class ElectronicBillingMercadoInnapsis : ElectronicBillingMercado
    {
        public ElectronicBillingMercadoInnapsis(IntegraServices.Mercado.SvcElectronicBilling svcEB, int documentId, Boolean invoice, DataTable dtServiceEB) : base(svcEB, documentId, invoice, dtServiceEB)
        {

        }

        /// <summary>
        /// Valida la respuesta valida de una peticion al servicio
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public override string ValidarResponse(string response)
        {
            string respuesta = "";
            string cufe = "";
            try
            {

                //var json = JsonConvert.DeserializeObject<dynamic>(response);
                ////var cufe = json.respuesta.cufe;
                //cufe = json.CUFE;
                //if (cufe == "")
                //{
                //    respuesta = "Cufe no retornado";
                //}
                var json = JsonConvert.DeserializeObject<dynamic>(response);
                //var cufe = json.respuesta.cufe;
                string codigoRespuesta = json.CodigoRespuesta;
                string mensajeRespuesta = json.MensajeRespuesta;
                if (codigoRespuesta != "00")
                {
                    respuesta = codigoRespuesta + " " + mensajeRespuesta;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return respuesta;
        }
        /// <summary>
        /// Valida la respuesta retornada por 
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public override string ValidarResponseRG(string response)
        {
            string respuesta = "";
            try
            {

                var json = JsonConvert.DeserializeObject<dynamic>(response);
                //var cufe = json.respuesta.cufe;
                string codigoRespuesta = json.CodigoRespuesta;
                string mensajeRespuesta = json.MensajeRespuesta;
                if (codigoRespuesta != "00")
                {
                    respuesta = codigoRespuesta + " " + mensajeRespuesta;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return respuesta;
        }
        /// <summary>
        /// Valida el cufe generado
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public override string ObtenerCufe(string response)
        {
            string respuesta = "";
            try
            {
                var json = JsonConvert.DeserializeObject<dynamic>(response);
                respuesta = json.Cufe;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return respuesta;

        }

        //public override Response ConvertToRes(dynamic json)
        //{
        //    Response response = new Response();
        //    response.CodigoRespuesta = json.CodigoRespuesta;
        //    response.MensajeRespuesta = json.MensajeRespuesta;
        //    response.Estado = json.Estado;
        //    response.MotivoRechazo = json.MotivoRechazo;
            
        //    return response;
        //}
    }
}
