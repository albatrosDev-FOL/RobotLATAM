using System;
using System.Configuration;
using System.Net.Mail;
using System.Net;
using System.Text.RegularExpressions;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Web;
using System.Net.Mime;
using Cobisi.EmailVerify;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Email
{
    public class SendEmail
    {
        private string emailAccount;
        private string pwdAccount;
        private int smtpport;
        private string smtpAddress;
        private string emailCC1 = "";
        private string emailCC2= "";
        private string emailBCC1= "";
        private string emailBCC2= "";
        private Utilities.Utilities util;

        public SendEmail()
        {
            try
            {
                emailAccount = ConfigurationManager.AppSettings["emailAccount"].ToString();
                pwdAccount = Utilities.Utilities.Desencriptar(ConfigurationManager.AppSettings["pwdAccount"].ToString());
                smtpport = int.Parse(ConfigurationManager.AppSettings["smtpPort"].ToString());
                smtpAddress = ConfigurationManager.AppSettings["smtpAddress"].ToString();
                emailCC1 = ConfigurationManager.AppSettings["emSeg1"].ToString();
                emailCC2 = ConfigurationManager.AppSettings["emSeg2"].ToString();
                emailBCC1 = ConfigurationManager.AppSettings["emSeg3"].ToString();
                emailBCC2 = ConfigurationManager.AppSettings["emSeg4"].ToString();
                util = new Utilities.Utilities();
            }
            catch(Exception ex)
            {
                
                throw new Exception("Error al inicializar parametros para la configuracion del correo. Favor revisar si ya se realizo la configuracion del correo. ");
            }
            
        }

        public void Send(int invoiceID)
        {
            String emailto;
            String InvoiceNumber;
           
            int travelagencybranchId;
            emailto = traerEmail(invoiceID);
            InvoiceNumber = traerInvoiceNumber(invoiceID);
            travelagencybranchId=traerTravelAgyBranchId(invoiceID);
            MailMessage email = new MailMessage();
            MailAddress from = new MailAddress(emailAccount);
            email.From = from;
           
            VerificationEngine engine = new VerificationEngine();

            VerificationResult result = engine.Run(emailto,VerificationLevel.Mailbox).Result;
            
            

            //try
            //{
            //    AdjuntarEnviarCorreo(email, travelagencybranchId, InvoiceNumber, invoiceID);
            //}
            //catch(SmtpFailedRecipientsException ex)
            //{
            //    TrazaDeCorreo(invoiceID, 2, ex.Message);
            //    throw new Exception("Correo no existe");
            //}
            try
            {

                if ( result.LastStatus==VerificationStatus.Success)
                {
                    // TODO: Show a message box with the great news
                

                
                    string Lista_correos = emailto + ";" + emailCC1 + ";" + emailCC2 + ";" + emailBCC1 + ";" + emailBCC2;
                    foreach (String correo in Lista_correos.Split(';'))
                    {
                        if (!correo.Equals(""))
                        
                        email.To.Add(new MailAddress(correo));
                       
                    }
                AdjuntarEnviarCorreo(email, travelagencybranchId, InvoiceNumber, invoiceID);
                TrazaDeCorreo(invoiceID, 1, "");
                }
                else
                {
                    TrazaDeCorreo(invoiceID, 2, "La cuenta: " + emailto+  " no existe.");
                    throw new Exception("Cuenta de Correo del cliente no existe. ");
                }
          






            }
            catch(Exception ex)
            {
                TrazaDeCorreo(invoiceID,3,ex.Message);
                throw new Exception("No se envio correo.");

            }
        }

      private void AdjuntarEnviarCorreo(MailMessage email, int travelagencybranchId, String InvoiceNumber, int invoiceID)
        {
            LinkedResource img = new LinkedResource(@Application.StartupPath + "\\Images\\logo.jpg", MediaTypeNames.Image.Jpeg);
            LinkedResource img2 = new LinkedResource(@Application.StartupPath + "\\Images\\alkosto.jpg", MediaTypeNames.Image.Jpeg);

            validaArchivoPDF(travelagencybranchId, InvoiceNumber);

            Attachment pdf = new Attachment(ConfigurationManager.AppSettings["pdfpath"].ToString() + "\\Factura_" + travelagencybranchId + "_" + InvoiceNumber + ".pdf");

            email.Subject = "Factura de Venta No." + invoiceID;
            email.Body = crearSubject(invoiceID).ToString();
            AlternateView htmlView = AlternateView.CreateAlternateViewFromString(email.Body, Encoding.UTF8, MediaTypeNames.Text.Html);
            img.ContentId = "imagen";
            img2.ContentId = "imagen2";
            htmlView.LinkedResources.Add(img);
            htmlView.LinkedResources.Add(img2);
            email.AlternateViews.Add(htmlView);

            email.Attachments.Add(pdf);


            SmtpClient smtp = new SmtpClient(smtpAddress, smtpport);
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential(emailAccount, pwdAccount);

            smtp.Send(email);
            smtp.Dispose();
            email.Dispose();

        }

        private void validaArchivoPDF(int travelagencybranchId,string InvoiceNumber)
        {
            if (!File.Exists(ConfigurationManager.AppSettings["pdfpath"].ToString() + "\\Factura_" + travelagencybranchId + "_" + InvoiceNumber + ".pdf"))
            {
                throw new Exception("No se encontro el archivo de nombre: " + ConfigurationManager.AppSettings["pdfpath"].ToString() + "\\Factura_" + travelagencybranchId + "_" + InvoiceNumber + ".pdf");
            }
        }

        private void TrazaDeCorreo(int invoiceID, int estado, string descrip)
        {
            util.SaveEmailTrace(invoiceID, estado, descrip);
        }

        private StringBuilder crearSubject(int invoiceID)
        {
            StringBuilder mailBody = new StringBuilder();
            string rutajpg = Application.StartupPath + "\\Images\\logo.jpg";//ConfigurationManager.AppSettings["rutalogo"].ToString();
            mailBody.AppendFormat("Apreciado Cliente,");
            mailBody.AppendFormat("<br />");
            mailBody.AppendFormat("<br />");
            mailBody.AppendFormat("<p>Adjunto le enviamos la factura de compra de su viaje. Para visualizarla ");
            mailBody.AppendFormat("debe utilizar un visor de archivos PDF.</p>");
            mailBody.AppendFormat("<br />");
            mailBody.AppendFormat("<br />");         
            mailBody.AppendFormat("<h3>IMPORTANTE:</h3>");
            mailBody.AppendFormat("<p>Este correo electronico fue generado automaticamente, ");
            mailBody.AppendFormat("si tiene alguna inquietud o reclamo estamos encantados en ayudarle, ");
            mailBody.AppendFormat("por favor revise sus viajes en ");
            mailBody.AppendFormat("<a href='http://www.viajesalkosto.com.co'>www.viajesalkosto.com.co</a> ");
            mailBody.AppendFormat("o llamanos a la linea de servicio al cliente: 01-8000-XXXX.</p>");
            mailBody.AppendFormat("<p>Atentamente,</p>");
            mailBody.AppendFormat("<p>Viajes Alkosto.</p>");
            mailBody.AppendFormat("<img src='cid:imagen' height='355' width='592'>");
            mailBody.AppendFormat("<br />");
            mailBody.AppendFormat("<center>");
            mailBody.AppendFormat("<img src='cid:imagen2' height='182' width='604'>");
            mailBody.AppendFormat("</center>");
            mailBody.AppendFormat("<font face='calibri' size='2'>");
            mailBody.AppendFormat("<p align='justify'><i>VIAJES ALKOSTO, ALKOSTO S.A. se compromete con el gobierno nacional con el turismo sostenible, apoyando, honrando y vinculándose a la aplicación de las leyes 17 de 1981 de flora y fauna y la ley 397 de 1997, ");
            mailBody.AppendFormat("ley general de la Cultura Colombiana, con respecto a los artículos 70, 71 y 72 y demás artículos concordantes de la Constitución Política y se dictan normas sobre patrimonio natural, cultural, fomentos y estímulos a la cultura y a través de acciones vinculadas en la Norma de Turismo Sostenible No NTS TS 003;…”Política: Teniendo en consideración los potenciales naturales del territorio nacional colombiano como  ríos, mares, llanuras, selva, montañas, la diversidad hídrica, de fauna y flora y en consideración al progresivo cambio climático y los excesos de contaminación actual, ALKOSTO S.A. (Nit. 890900943-1), a través de su Agencia de Viajes se declara, comprometida con el medio ambiente y en cumplimiento de las disposiciones de las POLITICAS EN MATERIA DE SOSTENIBILIDAD AMBIENTAL establecidas en la NTS-TS 003”…Viajes Alkosto  advierte al turista que la explotación y el abuso sexual de menores de edad en el país son sancionados penal y administrativamente, conforme con las leyes vigentes.  Ley 679 de 2001  art. 16 - 17 y  Ley 1336 de 2009, de lucha contra la explotación, la pornografía y el turismo sexual con niños, niñas y adolescentes*; igualmente se compromete con evitar la explotación laboral infantil; Este correo y cualquier archivo anexo pertenecen a COLOMBIANA DE COMERCIO S.A. - ALKOSTO S.A. Y/O CORBETA S.A. y son para uso exclusivo del destinatario intencional. ");
            mailBody.AppendFormat("</i></p>");
            mailBody.AppendFormat("<p align='justify'><i>Esta comunicación puede contener información confidencial o de acceso privilegiado. Si usted ha recibido este correo por error, equivocación u omisión favor notificar en forma inmediata al remitente y eliminar dicho mensaje con sus anexos. La utilización, copia, impresión, retención, divulgación, reenvío o cualquier acción tomada no autorizada sobre este mensaje y sus anexos queda estrictamente prohibida y puede ser sancionada legalmente. This e-mail and any attached files belong to COLOMBIANA DE COMERCIO S.A. - ALKOSTO S.A. Y/O CORBETA S.A. and they are for the sole use of the intended recipient(s). This communication may contain confidential or privileged information. If you are not the intended recipient, please contact the sender by reply this e-mail and destroy all copies of the original message. Any unauthorized review, use, disclosure, dissemination, forwarding, printing orcopying of this email or any action taken in reliance on this e-mail is strictly prohibited and may be unlawful. ");
            mailBody.AppendFormat("</i></p>");
            mailBody.AppendFormat("<p align='justify'><i>''Retracto y Desistimiento''.''De acuerdo a la Resolución 1375 de 2015, para el servicio de transporte aéreo, en aplicación del artículo 1878 del Código de Comercio, el pasajero podrá desistir del viaje antes de su iniciación, dando aviso al transportador o a la agencia de viajes con al menos veinticuatro(24) horas de antelación a la realización del vuelo.En estos casos el transportador o agencias de viajes podrá retener una suma de dinero de acuerdo a la regulación en la materia.'' ");
            mailBody.AppendFormat("</i></p>");
            mailBody.AppendFormat("</font>");


            return mailBody;
        }

        private String traerInvoiceNumber(int invoiceid)
        {
            return util.GetInvoiceNumber(invoiceid);
        }
        private int traerTravelAgyBranchId(int invoiceid)
        {
            return util.GetTravelAgyID(invoiceid);
        }
        private bool ComprobarFormatoEmail(string sEmailAComprobar)
        {
            String sFormato;
            sFormato = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
            if (Regex.IsMatch(sEmailAComprobar, sFormato))
            {
                if (Regex.Replace(sEmailAComprobar, sFormato, string.Empty).Length == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private string traerEmail(int invoiceID)
        {
            return util.GetMailFactura(invoiceID);
        }

        private void agrCopiaOculta(string copia, MailMessage mail)
        {
            if (!string.IsNullOrEmpty(copia))
            {
                mail.Bcc.Add(copia);
            }
        }

        private void agregarCopia(string copia,MailMessage mail)
        {
            if (!string.IsNullOrEmpty(copia))
            {
                mail.CC.Add(copia);
            }
        }


        
    }
}
