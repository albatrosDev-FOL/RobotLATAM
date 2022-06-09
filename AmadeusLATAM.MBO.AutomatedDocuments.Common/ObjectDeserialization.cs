using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Common
{
    /// <summary>
    /// This class Deserializes an xml document back into an object
    /// </summary>
    public static class ObjectDeserialization
    {
        /// <summary>
        /// Deserializes an xml document back into an object
        /// </summary>
        /// <param name="xml">The xml data to deserialize</param>
        /// <param name="type">The type of the object being deserialized</param>
        /// <returns>A deserialized object</returns>
        public static object DeserializeStringToOTA(System.Xml.XmlDocument xml, Type type)
        {
            System.Xml.Serialization.XmlSerializer s = new System.Xml.Serialization.XmlSerializer(type, "http://www.opentravel.org/OTA/2003/05");
            String xmlString = xml.OuterXml.ToString();
            byte[] buffer = ASCIIEncoding.UTF8.GetBytes(xmlString);
            System.IO.MemoryStream ms = new System.IO.MemoryStream(buffer);
            System.Xml.XmlReader reader = new System.Xml.XmlTextReader(ms);
            Exception caught = null;

            try
            {
                object o = s.Deserialize(reader);
                return o;
            }

            catch (Exception e)
            {
                caught = e;
            }
            finally
            {
                reader.Close();

                if (caught != null)
                    throw caught;
            }
            return null;
        }


        public static String SerializeObjectToStringOTA(object obj)
        {
            try
            {

                StringWriter strWriter = new StringWriter();
                System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(obj.GetType(), "http://www.opentravel.org/OTA/2003/05");
                x.Serialize(strWriter, obj);
                String resultXml = strWriter.ToString();
                strWriter.Close();
                return resultXml;
            }
            catch (Exception ex)
            {
                String mg = ex.Message;
                return String.Empty;
            }

        }



        /// <summary>
        /// This method Serialize a Objecto to specific xml object
        /// </summary>
        public static string SerializeObjectEretailToString(object obj)
        {
            try
            {
               
                StringWriter strWriter = new StringWriter();
                System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(obj.GetType());
                x.Serialize(strWriter, obj);
                string resultXml = strWriter.ToString();
                strWriter.Close();
                return resultXml;
            }
            catch(Exception ex)
            {
                string mg=ex.Message;
                return string.Empty;
            }
            
        }

        /// <summary>
        /// Deserializes an xml document back into an object
        /// </summary>
        /// <param name="xml">The xml data to deserialize</param>
        /// <param name="type">The type of the object being deserialized</param>
        /// <returns>A deserialized object</returns>
        public static object DeserializeStringToEretail(System.Xml.XmlDocument xml, Type type)
        {
            System.Xml.Serialization.XmlSerializer s = new System.Xml.Serialization.XmlSerializer(type);
            string xmlString = xml.OuterXml.ToString();
            byte[] buffer = ASCIIEncoding.UTF8.GetBytes(xmlString);
            System.IO.MemoryStream ms = new System.IO.MemoryStream(buffer);
            System.Xml.XmlReader reader = new System.Xml.XmlTextReader(ms);
            Exception caught = null;

            try
            {
                object o = s.Deserialize(reader);
                return o;
            }

            catch (Exception e)
            {
                caught = e;
            }
            finally
            {
                reader.Close();

                if (caught != null)
                    throw caught;
            }
            return null;
        }



        /// <summary>
        /// Deserializes an xml document back into an object
        /// </summary>
        /// <param name="xml">The xml data to deserialize</param>
        /// <param name="type">The type of the object being deserialized</param>
        /// <returns>A deserialized object</returns>
        public static object DeserializeStringToObject(System.Xml.XmlDocument xml, Type type)
        {
            System.Xml.Serialization.XmlSerializer s = new System.Xml.Serialization.XmlSerializer(type);
            string xmlString = xml.OuterXml.ToString();
            byte[] buffer = ASCIIEncoding.UTF8.GetBytes(xmlString);
            System.IO.MemoryStream ms = new System.IO.MemoryStream(buffer);
            System.Xml.XmlReader reader = new System.Xml.XmlTextReader(ms);
            Exception caught = null;

            try
            {
                object o = s.Deserialize(reader);
                return o;
            }

            catch (Exception e)
            {
                caught = e;
            }
            finally
            {
                reader.Close();

                if (caught != null)
                    throw caught;
            }
            return null;
        }



        public static string SerializeOTA<T>(T objectToSerialize)
        {

            System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(objectToSerialize.GetType(), "http://www.opentravel.org/OTA/2003/05");
            StringWriter writer = new StringWriter();
            x.Serialize(writer, objectToSerialize);
            return writer.ToString();
        }

        private static object Deserialize(System.Xml.XmlDocument xml, Type type)
        {

            System.Xml.Serialization.XmlSerializer s = new System.Xml.Serialization.XmlSerializer(type, "http://www.opentravel.org/OTA/2003/05");
            string xmlString = xml.OuterXml.ToString();
            byte[] buffer = ASCIIEncoding.UTF8.GetBytes(xmlString);
            System.IO.MemoryStream ms = new System.IO.MemoryStream(buffer);
            System.Xml.XmlReader reader = new System.Xml.XmlTextReader(ms);
            Exception caught = null;

            try
            {
                object o = s.Deserialize(reader);
                return o;
            }

            catch (Exception e)
            {
                caught = e;
            }
            finally
            {
                reader.Close();

                if (caught != null)
                    throw caught;
            }
            return null;
        }



        public static T DeserializeOTA<T>(System.Xml.XmlDocument xml, T objectToDes)
        {
            T result;
            /*Deserealizar */
            result = (T)Deserialize(xml, objectToDes.GetType());

            return result;
        }

        public static String SerializeObjectToString(object obj)
        {
            try
            {

                XmlWriterSettings writerSettings = new XmlWriterSettings();
                writerSettings.OmitXmlDeclaration = true;

                StringWriter strWriter = new StringWriter();
                XmlWriter xmlWriter = XmlWriter.Create(strWriter, writerSettings);
                //System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(obj.GetType(), "http://www.opentravel.org/OTA/2003/05");
                System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(obj.GetType());
                x.Serialize(xmlWriter, obj);
                String resultXml = strWriter.ToString();
                strWriter.Close();
                return resultXml;
            }
            catch (Exception ex)
            {
                String mg = ex.Message;
                return String.Empty;
            }

        }

    }
}
