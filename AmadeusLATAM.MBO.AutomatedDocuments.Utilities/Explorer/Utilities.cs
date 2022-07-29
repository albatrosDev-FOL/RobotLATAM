using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Utilities.Explorer
{
    public class Utilities
    {
        public static string GetXMLFromObject(object o)
        {

            XmlSerializer serializer = new XmlSerializer(o.GetType());
            StringBuilder sb = new StringBuilder();
            TextWriter tw = new StringWriter(sb);

            serializer.Serialize(tw, o);
            tw.Close();
            string xml = sb.ToString();

            return xml;

        }

        public static string FormatearFecha(DateTime fecha) 
        {
            string fechaFormato = string.Format("{0}-{1}-{2}T{3}:{4}:{5}.000",fecha.Year, FormatearNumero(fecha.Month), FormatearNumero(fecha.Day), FormatearNumero(fecha.Hour), FormatearNumero(fecha.Minute), FormatearNumero(fecha.Second));

            return fechaFormato;
        }

        public static string FormatearNumero(int numero)
        {
            return numero > 10 ? numero.ToString() : "0" + numero.ToString();
        }
    }
}
