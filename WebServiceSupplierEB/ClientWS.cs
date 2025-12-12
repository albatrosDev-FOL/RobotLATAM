using LogAuditoria;
using System;
using System.Data;
using System.IO;
using System.Net;
using System.Xml;
using System.Xml.Serialization;
using WebServiceSupplierEB.FEGenerarCufe;

namespace WebServiceSupplierEB
{
    public class ClientWS
    {

        private WS_FECARGARService resClient;
        private clsLog logSave;
        private WS_FECARGARResponse responseResolution;

        private FEGenerarCufe.WS_FEGENERARService resclientCUFE;
        private FEGenerarCufe.WS_FEGENERARResponse responseCUFE;
        private string errorDescriptionRes;
        private string _clearCufe;
        public WS_FECARGARResponse ResponseResolution
        {
            get
            {
                return responseResolution;
            }

            set
            {
                responseResolution = value;
            }
        }

        public string ErrorDescriptionRes
        {
            get
            {
                return errorDescriptionRes;
            }

            set
            {
                errorDescriptionRes = value;
            }
        }

        public WS_FEGENERARResponse ResponseCUFE
        {
            get
            {
                return responseCUFE;
            }

            set
            {
                responseCUFE = value;
            }
        }

        public string ClearCufe { get => _clearCufe; set => _clearCufe = value; }

        public ClientWS()
        {
            resClient = new WS_FECARGARService();
            resclientCUFE = new FEGenerarCufe.WS_FEGENERARService();
            resclientCUFE.Url = getUrlWS(2, true);
            

        }



        public bool CreateResolutionWS(string numRes,string prefix,string rani, string ranfi,string dateSince,string dateTo,string tecnicpass,int oiriginid)
        {
            string xmlRequest = "";
            string xmlResponse = "";
            try
            {
                
                
                
               
                bool state = false;
                resClient.Url = getUrlWS(oiriginid,true);
                WS_FECARGAR cargar = new WS_FECARGAR();

                msgDataType data = new msgDataType();
                
                ResponseResolution = new WS_FECARGARResponse();
                DateTime datereq = new DateTime();
                DateTime dateres = new DateTime();
                
                data.numeAprobacion = numRes;
                data.prefijo = prefix;
                data.claveContenido = tecnicpass;
                data.fechaAprobacion = dateSince;
                data.fechaLimite = dateTo;
                data.folioInicial = rani;
                data.folioFinal = ranfi;
                data.tipoComprobante = "1";
                data.Origen = "Integra";
                cargar.msgData = data;
                xmlRequest = convertToXml<WS_FECARGAR>(cargar);
                
                datereq = DateTime.Now;
               
                ResponseResolution = resClient.WS_FECARGAR(cargar);
                dateres = DateTime.Now;
                xmlResponse = convertToXml<WS_FECARGARResponse>(ResponseResolution);
                state = validateState(ResponseResolution);

                saveLogWS(oiriginid, xmlRequest, xmlResponse, datereq, dateres,state, numRes);
                return state;
            }
            catch (Exception ex)
            {
                saveLogWS(oiriginid, xmlRequest, xmlResponse, DateTime.Now, DateTime.Now, false , numRes);
                throw new Exception("Error Consumiendo Web Service de Resolución: " + ex.Message);
            }
        }

        public string getUrlWS(int oiriginid,bool ishttp)
        {
            clsLog log = new clsLog();
            string res = "";
            log.UdlFileName = "BackOffice.udl";
            res =log.getUrl(oiriginid, ishttp);
            return res;

        }

        public string CreateCUFEWS(string numFactura, string fechFactura, string valFactura, string codImpuesto1, string valImpuesto1, string codImpuesto2, string valImpuesto2, string codImpuesto3, string valImpuesto3, string valImpuesto, string tipAquiriente, string numAdquiriente, string claTecnica, int Tipo)
        {
            try
            {
                string xmlRequest = "";
                string xmlResponse = "";
                
                DateTime DateReq = DateTime.Now;
                FEGenerarCufe.WS_FEGENERAR cargar = new FEGenerarCufe.WS_FEGENERAR();
                FEGenerarCufe.msgDataType data = new FEGenerarCufe.msgDataType();
                ResponseCUFE = new FEGenerarCufe.WS_FEGENERARResponse();
                data.numFactura = numFactura;
                data.fechFactura = fechFactura;
                data.valFactura = valFactura;
                data.codImpuesto1 = codImpuesto1;
                data.valImpuesto1 = valImpuesto1;
                data.codImpuesto2 = codImpuesto2;
                data.valImpuesto2 = valImpuesto2;
                data.codImpuesto3 = codImpuesto3;
                data.valImpuesto3 = valImpuesto3;
                data.valImpuesto = valImpuesto;
                 data.tipAquiriente = tipAquiriente;
                data.numAdquiriente = numAdquiriente;
                 data.claTecnica = claTecnica;
                cargar.msgData = data;
                xmlRequest = convertToXml<WS_FEGENERAR>(cargar);

                ResponseCUFE = resclientCUFE.WS_FEGENERAR(cargar);
                xmlResponse = convertToXml<WS_FEGENERARResponse>(ResponseCUFE);
                DateTime DateRes = DateTime.Now;
                LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
               

                if (ResponseCUFE.msgDataRs != null && ResponseCUFE.msgDataRs.retornoCUFE != null)
                {
                    bool a;

                    Log.UdlFileName = "BackOffice.udl";
                    if (!data.numFactura.Equals("Dummy001"))
                    a= Log.SaveLogEB(Tipo, xmlRequest, xmlResponse, DateReq, DateRes, true, numFactura);
                    return ResponseCUFE.msgDataRs.retornoCUFE.valorCUFE;
                }
                else

                {
                    Log.UdlFileName = "BackOffice.udl";
                    Log.SaveLogEB(Tipo, xmlRequest, xmlResponse, DateReq, DateRes, false, numFactura);
                    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ResponseCUFE.msgDataRs.respuesta.mensaje);

                }
            }
            catch (Exception ex)
            {

                throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ex.Message);
            }
        }

        #region CJaramillo
        /// <summary>
        /// Peticion para comprobar la respuesta del servicio
        /// </summary>
        public void DummyWSPetition()
        {
            try
            {
                FEGenerarCufe.WS_FEGENERAR msgRequest = new FEGenerarCufe.WS_FEGENERAR();
                ResponseCUFE = resclientCUFE.WS_FEGENERAR(msgRequest);               
                
            }
            catch (Exception ex)
            {


                throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ex.Message);


            }
        }
        /// <summary>
        /// Realiza el consumo de la facturacion electronica teniendo en cuenta el XML de la factura
        /// </summary>
        /// <param name="dsXML"></param>
        /// <param name="Tipo"></param>
        /// <returns></returns>
        public string CreateCUFEWS(string numberInvoice,XmlDocument xmlInvoice, int Tipo,int timeOut, bool alkosto=false , int phase=1)
        {


            Boolean excepcionEnviada = false;
            LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
            string xmlRequest = "";
            string xmlResponse = "";
            DateTime DateReq = DateTime.Now;
            try
            {
                WS_FEGENERAR msgRequest = new FEGenerarCufe.WS_FEGENERAR();
                ResponseCUFE = new FEGenerarCufe.WS_FEGENERARResponse();

                
                //Obtenemos el objeto de acuerdo al XML
                msgRequest = (FEGenerarCufe.WS_FEGENERAR)convertXmlToObject(xmlInvoice.InnerXml, typeof(FEGenerarCufe.WS_FEGENERAR));
                //Obtenemos el XML resultado del objeto
                xmlRequest = convertToXml<WS_FEGENERAR>(msgRequest);
                //Asignamos time out de la operacion CJaramillo [EB]
                resclientCUFE.Timeout = timeOut*1000;
                //Consumimos el servicio 
                ResponseCUFE = resclientCUFE.WS_FEGENERAR(msgRequest);
                //Obtenemos el XML de repuesta
                xmlResponse = convertToXml<WS_FEGENERARResponse>(ResponseCUFE);
                DateTime DateRes = DateTime.Now;
                


                if (ResponseCUFE.msgDataRs != null && ResponseCUFE.msgDataRs.retornoCUFE != null)
                {
                    Log.UdlFileName = "BackOffice.udl";
                    if (!numberInvoice.Equals("0"))
                        Log.SaveLogEB(Tipo, xmlRequest, xmlResponse, DateReq, DateRes, true, numberInvoice,true, ResponseCUFE.msgDataRs.retornoXML.valorXML, ResponseCUFE.msgDataRs.retornoXML.valorFirmaXML );
                    if(alkosto && phase == 2)
                    {
                        _clearCufe = getClearCufe(ResponseCUFE.msgDataRs);
                    }
                    return ResponseCUFE.msgDataRs.retornoCUFE.valorCUFE;
                }
                else
                {
                    excepcionEnviada = true;
                    Log.UdlFileName = "BackOffice.udl";
                    if (!numberInvoice.Equals("0"))
                        Log.SaveLogEB(Tipo, xmlRequest, xmlResponse, DateReq, DateRes, false, numberInvoice,false ,"","");
                    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ResponseCUFE.msgDataRs.respuesta.mensaje);

                }
            }
            catch (Exception ex)
            {
                Log.UdlFileName = "BackOffice.udl";
                if (!excepcionEnviada)
                    Log.SaveLogEB(Tipo, xmlRequest, ex.Message , DateReq, DateTime.Now, false, numberInvoice, false, "", "");
                throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ex.Message);
            }
        }

        private string getClearCufe(FEGenerarCufe.msgDataRsType msgDataRs)
        {
            string clcufe = "";
            clcufe = ResponseCUFE.msgDataRs.retornoCUFE.cadena;
            return clcufe;
        }
        #endregion


        public string CreateCUFEDummyWSTest()
        {
            try
            {
                string xmlRequest = "";
                string xmlResponse = "";

                DateTime DateReq = DateTime.Now;
                FEGenerarCufe.WS_FEGENERAR cargar = new FEGenerarCufe.WS_FEGENERAR();
                FEGenerarCufe.msgDataType data = new FEGenerarCufe.msgDataType();
                ResponseCUFE = new FEGenerarCufe.WS_FEGENERARResponse();
                data.numFactura = "DBF100";
                data.fechFactura = "20180718111941";
                data.valFactura = "150.00";
                data.codImpuesto1 = "01";
                data.valImpuesto1 = "0.00";
                data.codImpuesto2 = "02";
                data.valImpuesto2 = "0.00";
                data.codImpuesto3 = "03";
                data.valImpuesto3 = "0.00";
                data.valImpuesto = "0.00";
                data.tipAquiriente = "13";
                data.numAdquiriente = "80213210";
                data.claTecnica = "NA";
                cargar.msgData = data;
                xmlRequest = convertToXml<WS_FEGENERAR>(cargar);
                ResponseCUFE = resclientCUFE.WS_FEGENERAR(cargar);
                xmlResponse = convertToXml<WS_FEGENERARResponse>(ResponseCUFE);
               
                


                if (ResponseCUFE.msgDataRs != null && ResponseCUFE.msgDataRs.retornoCUFE != null)
                {
                    return ResponseCUFE.msgDataRs.retornoCUFE.valorCUFE;
                }
                else

                {
                    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ResponseCUFE.msgDataRs.respuesta.mensaje);
                }
            }
            catch (Exception ex)
            {
                
               
                    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + ex.Message);
                   
                
            }
        }

        private void saveLogWS(int oiriginid, string xmlRequest, string xmlResponse, DateTime datereq, DateTime dateres, bool state, string numberResolution)
        {
            try
            {

           
            logSave = new clsLog();
            logSave.UdlFileName = "BackOffice.udl";
            logSave.SaveLogEB(oiriginid, xmlRequest, xmlResponse, datereq, dateres, state, numberResolution);
            }
            catch (Exception ex)
            {
                throw new Exception("Error guardando Log: " + ex.Message);
            }
        }

        private bool validateState(WS_FECARGARResponse responseResolution)
        {
            bool result = false;
            if (responseResolution.msgDataRs != null && responseResolution.msgDataRs.cargarResult !=null && responseResolution.msgDataRs.cargarResult.valor.Equals("true"))
            {
                result = true;
            }
            else if(responseResolution.msgDataRs != null && responseResolution.msgDataRs.error != null)
            {
                errorDescriptionRes=responseResolution.msgDataRs.error.descripcion;
                result = false;
            }
            return result;
        }


        private bool validateStateCUFE(WS_FEGENERARResponse responseCUFE)
        {
            bool result = false;
            if (responseCUFE.msgDataRs != null && responseCUFE.msgDataRs.retornoCUFE != null)
            {
                result = true;
            }
            return result;
        }


        private string convertToXml<T>(object request)
        {
            
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            StringWriter writer = new StringWriter();
            serializer.Serialize(writer, request);
            return writer.ToString();
        }
        /// <summary>
        /// Convierte un archivo XML a un objeto
        /// </summary>
        /// <param name="xml"></param>
        /// <param name="objectType"></param>
        /// <returns></returns>
        private Object convertXmlToObject(string xml, Type objectType)
        {
            StringReader strReader = null;
            XmlSerializer serializer = null;
            XmlTextReader xmlReader = null;
            Object obj = null;

      
            try
            {
                strReader = new StringReader(xml);
                serializer = new XmlSerializer(objectType );
                xmlReader = new XmlTextReader(strReader);
                obj = serializer.Deserialize(xmlReader);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (xmlReader != null)
                {
                    xmlReader.Close();
                }
                if (strReader != null)
                {
                    strReader.Close();
                }
            }
            return obj;
        }

        public void testConnection(string url,int origid)
        {
            DateTime datereq = new DateTime();
            datereq = DateTime.Now;
            try
            {
                
                HttpWebRequest rq = (HttpWebRequest)WebRequest.Create(url);
                using (HttpWebResponse response = (HttpWebResponse)rq.GetResponse())
                {
                    if (response.StatusCode != HttpStatusCode.OK)
                        throw new Exception("No se cuenta con acceso al microservicio. A la siguiente url: "+url);
                }
            }
            catch (Exception ex)
            {
                logSave = new clsLog();
                logSave.UdlFileName = "BackOffice.udl";
                logSave.SaveLogEB(origid, "", convertToXml<string>(ex.Message), datereq, DateTime.Now, false, "");
                throw new Exception("Error con la conexión al servicio: "+url,ex);
            }
        }

        



    }
}
