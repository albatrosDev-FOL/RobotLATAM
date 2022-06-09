using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using AmadeusLATAM.MBO.AutomatedDocuments.BussinesLayer;

namespace AmadeusLATAM.MBO.AutomatedDocuments.WebServices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "TurismoMasoService" in code, svc and config file together.
    public class TurismoMasoService : ITurismoMasoService
    {
        public string SaveAllBooking(string xmlRecord)
        {
            RecordBL recordBL = new RecordBL();
            return recordBL.SaveAllBooking(xmlRecord).ToString();
        }
    }
}
