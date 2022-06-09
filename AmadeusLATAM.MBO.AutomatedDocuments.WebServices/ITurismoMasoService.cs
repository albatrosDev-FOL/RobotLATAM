using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.WebServices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ITurismoMasoService" in both code and config file together.
    [ServiceContract]
    public interface ITurismoMasoService
    {
        [OperationContract]
        string SaveAllBooking(string xmlRecord);

    }
}
