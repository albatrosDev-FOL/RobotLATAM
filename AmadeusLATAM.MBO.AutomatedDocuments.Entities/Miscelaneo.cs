using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Miscelaneo
    {
        public int Id { get; set; }
        public int FILE_ID { get; set; }
        public int id_Cliente { get; set; }
        public int id_Producto { get; set; }
        public int id_SubProducto { get; set; }
        public int id_Proveedor { get; set; }
        public string Observaciones { get; set; }
        public string NroVoucher { get; set; }
        public decimal tarifa { get; set; }
        public decimal impuesto1 { get; set; }
        public decimal impuesto2 { get; set; }
        public decimal impuesto3 { get; set; }
        public int forma_pago { get; set; }
        public int? tarjeta { get; set; }
        public string PaxFirstName { get; set; }
        public string PaxLastName { get; set; }
        public int PaxNumber { get; set; }
        public string ruta { get; set; }
        public string PaxType { get; set; }
        public string pnr { get; set; }
        public string PaxAdd { get; set; }
    }
}
