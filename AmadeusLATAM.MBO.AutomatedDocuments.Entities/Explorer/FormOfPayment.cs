using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class FormOfPayment
    {
        public CreditCard CreditCard { get; set; }
        public object Token { get; set; }
        public bool PayWithPoints { get; set; }
    }
}
