using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using AmadeusLATAM.MBO.AutomatedDocuments.Common;

namespace AmadeusLATAM.MBO.AutomatedDocuments.BussinesLayer
{
    public class RecordBL
    {
        RecordManagement recordManagement = null;
        LogManagement logManagement = null;

        public RecordBL()
        {
            recordManagement = new RecordManagement();
            logManagement = new LogManagement();
        }

        /// <summary>
        /// Metodo encargado de transformar el xml a objeto record y guardar toda la información en presistencia.
        /// </summary>
        /// <param name="xmlRecord">xml con la información completa de la reserva</param>
        /// <returns>Retorna un booleano</returns>
        public bool SaveAllBooking(string xmlRecord)
        {
            try
            {
                Record record = new Record();
                XmlDocument xmlDocumentRecord = new XmlDocument();
                xmlDocumentRecord.LoadXml(xmlRecord);
                record = (Record)ObjectDeserialization.DeserializeStringToObject(xmlDocumentRecord, record.GetType());
                try
                {
                    return recordManagement.SaveAllBooking(record);
                }
                catch (Exception ex)
                {
                    logManagement.SaveLog(record, ex.ToString(), (int)ApplicationTypeEnum.LectorDeAirs);
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
