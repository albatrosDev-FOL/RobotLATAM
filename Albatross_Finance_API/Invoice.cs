using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public class Invoice
    {
        private Filedetails _Filedetails;
        private File _File;
        private CustomerA _Customer;
     
        public CustomerA Customer { get => _Customer; set => _Customer = value; }
        public Filedetails Filedetails { get => _Filedetails; set => _Filedetails = value; }
        public File File { get => _File; set => _File = value; }
    }
}
