using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Emision
    {
        bool _Succeeded;
        int _ReasonCode;
        string _Reason;
        List<registro> _Registros;

        public bool Succeeded { get => _Succeeded; set => _Succeeded = value; }
        public int ReasonCode { get => _ReasonCode; set => _ReasonCode = value; }
        public string Reason { get => _Reason; set => _Reason = value; }
        public List<registro> Registros { get => _Registros; set => _Registros = value; }
    }
}
