using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class remarksPaxCC
    {
        string _tipoidentCC;
        string _identiCC;

        public string TipoidentCC { get => _tipoidentCC; set => _tipoidentCC = value; }
        public string IdentiCC { get => _identiCC; set => _identiCC = value; }
    }
}
