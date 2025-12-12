using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross.BD
{
    public class Taxes
    {
        private string _TAXCODE;
        private int _FileDetailId;
        private double _VALUE;
        private double _base;

        public string TAXCODE { get => _TAXCODE; set => _TAXCODE = value; }
        public int FileDetailId { get => _FileDetailId; set => _FileDetailId = value; }
        public double VALUE { get => _VALUE; set => _VALUE = value; }
        public double Base { get => _base; set => _base = value; }
    }
}
