using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
	public class Customer
	{
		public string Nombres { get; set; }
		public string Apellidos { get; set; }
		public string NumDoc { get; set; }
		public string TipoDoc { get; set; }
		public string Tel { get; set; }
		public string Dir { get; set; }
		public string Cel { get; set; }
		public string Mail { get; set; }
		public string Mail2 { get; set; }
		public int ElectronicBilling { get; set; }
		public int VerificationDigit { get; set; }
		public string Cities { get; set; }
		public int? creditcardID { get; set; }
		public string Naturaleza { get; set; }
		public int TypeRefID { get; set; }
        public string Responsabilities { get; set; }
        public string Obligations { get; set; }
        public string ZipCode { get; set; }

        public string Contact { get; set; }
        public int StateID { get; set; }
    }
}
