using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class registro
    {

        string _NitEmisor;
        DateTime _FechaEmision;
        string _Evento;
        string _TrackId;
        string _Cufe;
        int _TipoDoc;
        string _NumeroDocumento;
        string _UrlIntegracion;
        string _UrlUbl;
        string _UrlPdf;

        public string NitEmisor { get => _NitEmisor; set => _NitEmisor = value; }
        public DateTime FechaEmision { get => _FechaEmision; set => _FechaEmision = value; }
        public string Evento { get => _Evento; set => _Evento = value; }
        public string TrackId { get => _TrackId; set => _TrackId = value; }
        public string Cufe { get => _Cufe; set => _Cufe = value; }
        public int TipoDoc { get => _TipoDoc; set => _TipoDoc = value; }
        public string NumeroDocumento { get => _NumeroDocumento; set => _NumeroDocumento = value; }
        public string UrlIntegracion { get => _UrlIntegracion; set => _UrlIntegracion = value; }
        public string UrlUbl { get => _UrlUbl; set => _UrlUbl = value; }
        public string UrlPdf { get => _UrlPdf; set => _UrlPdf = value; }
    }

}
