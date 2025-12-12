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
        //obtener un XML desde un Objeto y luego ese XML convertirlo a string y mandarlo a la bd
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

        //Obtener un objeto desde un XML en este caso sería obtener el objeto (T) de bookingDetail con sus valores en cada propiedad -- genericos
        public static T GetObjectFromXML<T>(string xmlDetail)
        {

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            StringReader stringReader = new StringReader(xmlDetail);
          

            T objeto = (T) serializer.Deserialize(stringReader);
      
            return objeto;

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
