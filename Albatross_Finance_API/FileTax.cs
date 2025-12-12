using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    public class FileTax
    {
        private int _Id;
        private string _TaxCode;
        private double _Value;
        private int _FileDetailsId;
        private int _Element;
        private string _TaxDesc;
        private double _Base;

        public int Id { get => _Id; set => _Id = value; }
        public string TaxCode { get => _TaxCode; set => _TaxCode = value; }
        public double Value { get => _Value; set => _Value = value; }
        public int FileDetailsId { get => _FileDetailsId; set => _FileDetailsId = value; }
        public int Element { get => _Element; set => _Element = value; }
        public string TaxDesc { get => _TaxDesc; set => _TaxDesc = value; }
        public double Base { get => _Base; set => _Base = value; }
    }
}
