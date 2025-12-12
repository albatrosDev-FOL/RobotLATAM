using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class emisionRequest
    {
        string _FechaInicio;
        string _FechaFin;
        string _Prefijo;
        int _FolioInicial;
        int _FolioFinal;

        public string FechaInicio { get => _FechaInicio; set => _FechaInicio = value; }
        public string FechaFin { get => _FechaFin; set => _FechaFin = value; }
        public string Prefijo { get => _Prefijo; set => _Prefijo = value; }
        public int FolioInicial { get => _FolioInicial; set => _FolioInicial = value; }
        public int FolioFinal { get => _FolioFinal; set => _FolioFinal = value; }
    }
}
