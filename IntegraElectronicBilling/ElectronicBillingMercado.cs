using IntegraTypes.Mercado;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using System.Data.SqlClient;
using Microsoft.VisualBasic;
using LogAuditoria;


namespace IntegraElectronicBilling
{
    public class ElectronicBillingMercado : ElectronicBilling
    {
        public string Usuario{ get; set; }
        public string Origen{ get; set; }
        public string Token{ get; set; }
        public string Canal { get; set; }
        public string UsuarioFE { get; set; }
        public string CodigoVerificacion { get; set; }
        public IntegraServices.Mercado.SvcElectronicBilling SvcEB { get; set; }
        public ElectronicBillingMercado(IntegraServices.Mercado.SvcElectronicBilling svcEB, int documentId, Boolean invoice, DataTable dtServiceEB)
        {
            try
            {
                this.SvcEB = svcEB;
                DataSet dsDataInvoice;

                DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                base.DocumentId = documentId;
                base.NameSpaceDoc = dtServiceEB.Rows[0]["Namespace"].ToString();
                base.Prefijo = dtServiceEB.Rows[0]["Prefix"].ToString();
                base.NameRoot = dtServiceEB.Rows[0]["Root"].ToString();
                base.NameSpaceRoot = Convert.ToBoolean(dtServiceEB.Rows[0]["Namespace_root"]);
                Usuario = dtServiceEB.Rows[0]["User_Cred"].ToString();
                Origen = dtServiceEB.Rows[0]["Origin"].ToString();
                Token = dtServiceEB.Rows[0]["Token"].ToString();
                CodigoVerificacion = dtServiceEB.Rows[0]["AuthenticationCode"].ToString();
                Canal = dtServiceEB.Rows[0]["Chanel"].ToString();
                UsuarioFE = dtServiceEB.Rows[0]["User_FE"].ToString();
                base.IdProveedor = Convert.ToInt32(dtServiceEB.Rows[0]["FE_SupplierID"]);


                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                ObjParameters = new Collection();
                if (invoice)
                {
                    odb.SPName = "FE_GetDataInvoiceMercado";
                    AddParameter("@IdInvoice", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);
                }
                else
                {
                    odb.SPName = "FE_GetDataNoteMercado";
                    AddParameter("@IdNote", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);
                }
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;

                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsDataInvoice = odb.Dataset;
                }
                else
                {
                    throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
                }

                DocumentType = Convert.ToInt32(dsDataInvoice.Tables[0].Rows[0]["TipoDocumento"].ToString());
                NumberDocument = dsDataInvoice.Tables[0].Rows[0]["NumeroDocumento"].ToString();
                NumberDocumentAssociated = dsDataInvoice.Tables[0].Rows[0]["NumeroDocumentoAsociado"].ToString();

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        #region Metodos EB
        /// <summary>
        /// Genera el CUFE de una factura de alkosto
        /// </summary>
        /// <returns></returns>
        public override string GenerateCUFEInvoice()
        {
            DataSet dsXML;
            DataSet dsDataInvoice;
            XmlDocument xmlInvoice=new XmlDocument();
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;
            Dictionary<string, object> dictionary;
            DateTime fechaInicio = DateTime.Now;
            string requestBody = "";
            //string cufe = "";
            LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
            Log.UdlFileName = "BackOffice.udl";
            IntegraUtil.ElectronicBillingXMLMercado objXMLMercado = new IntegraUtil.ElectronicBillingXMLMercado();

            try
            {

                DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                odb.SPName = "FE_loadInfoInvoiceXML";
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
                ObjParameters = new Collection();

                AddParameter("@idinvoice", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);

                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsXML = odb.Dataset;
                }
                else
                {
                    throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
                }
                xmlInvoice = objXMLMercado.ObtenerXML(NameRoot, Prefijo, NameSpaceDoc, dsXML, NameSpaceRoot);

                //IntegraServices.Mercado.SvcPtesa svcPtesa = new IntegraServices.Mercado.SvcPtesa(UrlService); //new IntegraServices.Mercado.SvcPtesa("http://serviciospruebas.ptesa.com:90/");

                IntegraTypes.Mercado.ElectronicBillingFirm objDocumentoFirma=new IntegraTypes.Mercado.ElectronicBillingFirm();

                ObtenerAccesoServicio(objDocumentoFirma.documento.acceso, objDocumentoFirma.documento.data);

                //objDocumentoFirma.documento.acceso = ObtenerAccesoServicio();

                //dictionary = new Dictionary<string, object>();
                //dictionary.Add("@IdInvoice", invoiceID);
                //dsDataInvoice = objDatabase.ConsultarSP("FE_GetDataInvoiceMercado", dictionary);

                fechaInicio = DateTime.Now;
                //objDocumentoFirma.documento.data.usuarioFE = "GBLUE";
                //objDocumentoFirma.documento.data.codigoVerificacion = "eaa0ff127f5629a31d1928e1e6c4a7f9";
                objDocumentoFirma.documento.data.tipoDocumento = DocumentType.ToString();//dsDataInvoice.Tables[0].Rows[0]["TipoDocumento"].ToString();
                objDocumentoFirma.documento.data.numeroDocumento = NumberDocument;//dsDataInvoice.Tables[0].Rows[0]["NumeroDocumento"].ToString();
                objDocumentoFirma.documento.data.numeroDocumentoAsociado = NumberDocumentAssociated;//dsDataInvoice.Tables[0].Rows[0]["NumeroDocumentoAsociado"].ToString();
                objDocumentoFirma.documento.data.mensajeBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlInvoice.InnerXml));
                requestBody = JsonConvert.SerializeObject(objDocumentoFirma);

                string response = SvcEB.PostDocumentoFirma(requestBody);

                string mensajeRespuesta = ValidarResponse(response);

                //var json = JsonConvert.DeserializeObject<dynamic>(response);
                ////var cufe = json.respuesta.cufe;
                //string codigoRespuesta = json.respuesta.codigoRespuesta;
                //string mensajeRespuesta = json.respuesta.mensajeRespuesta;

                if (mensajeRespuesta == "")
                {
                    Log.SaveLogEB(2, xmlInvoice.InnerXml, "", fechaInicio, DateTime.Now, true, NumberDocument, true, "", "",requestBody ,response );
                    this.Cufe = ObtenerCufe(response);
                }else
                {
                    Log.SaveLogEB(2, xmlInvoice.InnerXml, "", fechaInicio, DateTime.Now, false, NumberDocument, false, "", "", requestBody, response);
                    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + mensajeRespuesta);
                }
                return this.Cufe;

                
                

                //WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                //return GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2);
            }
            catch (Exception ex)
            {
                Log.SaveLogEB(2, xmlInvoice.InnerXml, "", fechaInicio, DateTime.Now, false, NumberDocument, false, "", "", requestBody, ex.Message);
                throw ex;
            }

        }

        /// <summary>
        /// Genera el CUFE de una factura de alkosto
        /// </summary>
        /// <param name="InvoiceID"></param>
        /// <param name="numberInvoice"></param>
        /// <param name="idProveedor"></param>
        /// <param name="nameSpaceDoc"></param>
        /// <param name="nameRoot"></param>
        /// <param name="prefijo"></param>
        /// <param name="nameSpaceRoot"></param>
        /// <returns></returns>
        public override string GenerateCUFENote()
        {
            DataSet dsXML;
            DataSet dsDataInvoice;
            XmlDocument xmlInvoice= new XmlDocument();
            String nameSpaceUrlAlkosto = "";
            int nameSpaceRootAlkosto = 1;
            Dictionary<string, object> dictionary;
            DateTime fechaInicio= DateTime.Now;
            string requestBody = "";
            //string cufe = "";
            LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
            Log.UdlFileName = "BackOffice.udl";
            IntegraUtil.ElectronicBillingXMLMercado objXMLMercado = new IntegraUtil.ElectronicBillingXMLMercado();

            try
            {

                DB_Component_V2.DataBaseCompV2.clsDbOperation odb = new DB_Component_V2.DataBaseCompV2.clsDbOperation();
                odb.UDLFile = System.Environment.SystemDirectory + @"\DatabasesConnections\" + MstrUdlFileName;
                odb.SPName = "FE_loadInfoNoteXML";
                odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset;
                ObjParameters = new Collection();

                AddParameter("@idNote", DbType.Int32, DocumentId.ToString(), ParameterDirection.Input);

                if (odb.ExecuteSP(ref ObjParameters))
                {
                    dsXML = odb.Dataset;
                }
                else
                {
                    throw new System.Exception(odb.ErrorNumber.ToString() + " " + odb.ErrorDescription);
                }
                xmlInvoice = objXMLMercado.ObtenerXML(NameRoot, Prefijo, NameSpaceDoc, dsXML, NameSpaceRoot);

                //IntegraServices.Mercado.SvcPtesa svcPtesa = new IntegraServices.Mercado.SvcPtesa(UrlService); //new IntegraServices.Mercado.SvcPtesa("http://serviciospruebas.ptesa.com:90/");

                IntegraTypes.Mercado.ElectronicBillingFirm objDocumentoFirma = new IntegraTypes.Mercado.ElectronicBillingFirm();

                ObtenerAccesoServicio(objDocumentoFirma.documento.acceso, objDocumentoFirma.documento.data);

                //objDocumentoFirma.documento.acceso = ObtenerAccesoServicio();

                //dictionary = new Dictionary<string, object>();
                //dictionary.Add("@IdInvoice", invoiceID);
                //dsDataInvoice = objDatabase.ConsultarSP("FE_GetDataInvoiceMercado", dictionary);

                fechaInicio = DateTime.Now;
                //objDocumentoFirma.documento.data.usuarioFE = "GBLUE";
                //objDocumentoFirma.documento.data.codigoVerificacion = "eaa0ff127f5629a31d1928e1e6c4a7f9";
                objDocumentoFirma.documento.data.tipoDocumento = DocumentType.ToString();//dsDataInvoice.Tables[0].Rows[0]["TipoDocumento"].ToString();
                objDocumentoFirma.documento.data.numeroDocumento = NumberDocument;//dsDataInvoice.Tables[0].Rows[0]["NumeroDocumento"].ToString();
                objDocumentoFirma.documento.data.numeroDocumentoAsociado = NumberDocumentAssociated;//dsDataInvoice.Tables[0].Rows[0]["NumeroDocumentoAsociado"].ToString();
                objDocumentoFirma.documento.data.mensajeBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlInvoice.InnerXml));
                requestBody = JsonConvert.SerializeObject(objDocumentoFirma);
                string response = SvcEB.PostDocumentoFirma(requestBody);

                string mensajeRespuesta = ValidarResponse(response);

                //var json = JsonConvert.DeserializeObject<dynamic>(response);
                ////var cufe = json.respuesta.cufe;
                //string codigoRespuesta = json.respuesta.codigoRespuesta;
                //string mensajeRespuesta = json.respuesta.mensajeRespuesta;

                if (mensajeRespuesta == "")
                {
                    Log.SaveLogEB(7, xmlInvoice.InnerXml, "", fechaInicio, DateTime.Now, true, NumberDocument , true, "", "", requestBody, response);
                    this.Cufe = ObtenerCufe(response);
                }
                else
                {
                    Log.SaveLogEB(7, xmlInvoice.InnerXml, "", fechaInicio, DateTime.Now, false, NumberDocument, false, "", "", requestBody, response);
                    throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + mensajeRespuesta);
                }
                return this.Cufe;




                //WebServiceSupplierEB.ClientWS GetCufe = new WebServiceSupplierEB.ClientWS();
                //return GetCufe.CreateCUFEWS(numberInvoice, xmlInvoice, 2);
            }
            catch (Exception ex)
            {
                Log.SaveLogEB(7, xmlInvoice.InnerXml, "", fechaInicio, DateTime.Now, false, NumberDocument, false, "", "", requestBody, ex.Message);
                throw ex;
            }

        }
        /// <summary>
        /// Envio de representacion grafica del documento
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public override Boolean SendGraphicRepresentation(int type,byte[] archivo)
        {
            DateTime fechaInicio = DateTime.Now;
            LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
            string requestBody = "";
            try
            {
                
                ElectronicBillingRepresentation objDocumentoRepresentacion = new ElectronicBillingRepresentation();                
                Log.UdlFileName = "BackOffice.udl";

                ObtenerAccesoServicio(objDocumentoRepresentacion.cargarRG.acceso, objDocumentoRepresentacion.cargarRG.data);

                //objDocumentoRepresentacion.cargarRG.acceso = ObtenerAccesoServicio();
                fechaInicio = DateTime.Now;
                //objDocumentoRepresentacion.cargarRG.data.usuarioFE = "GBLUE";
                //objDocumentoRepresentacion.cargarRG.data.codigoVerificacion = "eaa0ff127f5629a31d1928e1e6c4a7f9";
                objDocumentoRepresentacion.cargarRG.data.tipoDocumento = DocumentType.ToString();// dsDataInvoice.Tables[0].Rows[0]["TipoDocumento"].ToString();
                objDocumentoRepresentacion.cargarRG.data.cufe = this.Cufe;
                objDocumentoRepresentacion.cargarRG.data.representacion.archivo = Convert.ToBase64String(archivo);

                requestBody = JsonConvert.SerializeObject(objDocumentoRepresentacion);
                string response = SvcEB.PostRepresentacionFirma(requestBody);

                //json = JsonConvert.DeserializeObject<dynamic>(response);
                string mensajeRespuesta = ValidarResponseRG(response);

                //var cufe = json.respuesta.cufe;
                //codigoRespuesta = json.respuesta.codigoRespuesta;
                //mensajeRespuesta = json.respuesta.mensajeRespuesta;

                if (mensajeRespuesta == "")
                {
                    Log.SaveLogEB(type, "", "", fechaInicio, DateTime.Now, true, NumberDocument, true, "", "", requestBody, response);
                    return true;
                }
                else
                {
                    Log.SaveLogEB(type, "", "", fechaInicio, DateTime.Now, false, NumberDocument, false, "", "", requestBody, response);
                    throw new Exception("Error Consumiendo el Microservicio de representacion grafica: " + mensajeRespuesta);                    
                }
            }catch(Exception ex)
            {
                Log.SaveLogEB(type, "", "", fechaInicio, DateTime.Now, false, NumberDocument, false, "", "", requestBody, ex.Message);
                throw ex;
            }
        }

        #endregion

        /// <summary>
        /// Obtiene los datos de acceso del servicio
        /// </summary>
        /// <param name="acceso"></param>
        /// <param name="data"></param>
        public virtual void ObtenerAccesoServicio(Access acceso, Data data)
        {
            try
            {
                acceso.usuario = Usuario;
                acceso.origen = Origen;
                acceso.token = Token;
                acceso.canal = Canal;
                data.usuarioFE = UsuarioFE;
                data.codigoVerificacion = CodigoVerificacion;
            }catch(Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// Valida la respuesta valida de una peticion al servicio
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public virtual string ValidarResponse(string response)
        {
            string respuesta = "";
            try
            {
                
                var json = JsonConvert.DeserializeObject<dynamic>(response);
                //var cufe = json.respuesta.cufe;
                string codigoRespuesta = json.respuesta.codigoRespuesta;
                string mensajeRespuesta = json.respuesta.mensajeRespuesta;
                if (codigoRespuesta != "00")
                {
                    respuesta = codigoRespuesta + " " + mensajeRespuesta;
                }
            }catch(Exception ex)
            {
                throw ex;
            }
            return respuesta;
        }
        /// <summary>
        /// Valida la respuesta valida de una peticion al servicio
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public virtual string ValidarResponseRG(string response)
        {
            string respuesta = "";
            try
            {

                var json = JsonConvert.DeserializeObject<dynamic>(response);
                //var cufe = json.respuesta.cufe;
                string codigoRespuesta = json.respuestaRG.codigoRespuesta;
                string mensajeRespuesta = json.respuestaRG.mensajeRespuesta;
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
        public virtual string ObtenerCufe(string response)
        {
            string respuesta = "";
            try
            {
                var json = JsonConvert.DeserializeObject<dynamic>(response);
                respuesta = json.respuesta.cufe;
            }catch(Exception ex)
            {
                throw ex;
            }
            return respuesta;
                
        }

        //public override Response ConsultStates()
        //{
        //    string requestBody = "";
        //    DateTime fechaInicio= DateTime.Now;
        //    LogAuditoria.clsLog Log = new LogAuditoria.clsLog();
        //    try
        //    {
        //        Response res = new Response();

        //        Log.UdlFileName = MstrUdlFileName;
        //        fechaInicio = DateTime.Now;
        //        ElectronicBillingState objDocumentoEstado = new IntegraTypes.Mercado.ElectronicBillingState();
        //        ObtenerAccesoServicio(objDocumentoEstado.consultar.acceso, objDocumentoEstado.consultar.data);
        //        objDocumentoEstado.consultar.data.cufe = Cufe;
        //        objDocumentoEstado.consultar.data.tipoDocumento = DocumentType.ToString();
        //        requestBody = JsonConvert.SerializeObject(objDocumentoEstado);
        //        string response = SvcEB.PostStates(requestBody);
        //        string mensajeRespuesta = ValidarResponse(response);



        //        if (mensajeRespuesta == "")
        //        {


        //            Log.SaveLogEB(9, "", "", fechaInicio, DateTime.Now, true, NumberDocument, true, "", "", requestBody, response);
        //            var json = JsonConvert.DeserializeObject<dynamic>(response);
        //            res = ConvertToRes(json);
        //        }
        //        else
        //        {
        //            Log.SaveLogEB(9, "", "", fechaInicio, DateTime.Now, false, NumberDocument, false, "", "", requestBody, response);
        //            res.Estado = "-1";
        //            //throw new Exception("Error Consumiendo el Microservicio de generacion CUFE: " + mensajeRespuesta);
        //        }

        //        return res;
        //    }
        //    catch (Exception ex) {
        //        Log.SaveLogEB(9, "", "", fechaInicio, DateTime.Now, false, NumberDocument, false, "", "", requestBody, ex.Message);
        //        throw ex;
        //    }

        //}

        public virtual Response ConvertToRes(dynamic json)
        {
            Response response = new Response();
            response.CodigoRespuesta = json.respuesta.codigoRespuesta;
            response.MensajeRespuesta = json.respuesta.mensajeRespuesta;
            response.Estado = json.respuesta.estado;
            response.MotivoRechazo = json.respuesta.motivoRechazo;
            response.NumeroDocumento= json.respuesta.numeroDocumento;
            return response;
        }
    }
}
