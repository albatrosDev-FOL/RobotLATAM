using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using IntegraTypes.Mercado;

namespace IntegraElectronicBilling
{
    public abstract class ElectronicBilling
    {
        public Collection ObjParameters;
        public string MstrUdlFileName = "BackOffice.udl";
        public string Cufe{ get; set; }
        public int DocumentType{ get; set; }
        public string NumberDocument{ get; set; }
        public string NumberDocumentAssociated { get; set; }
        public int DocumentId{ get; set; }
        public int IdProveedor { get; set; }
        public string NameSpaceDoc { get; set; }
        public string NameRoot { get; set; }
        public string Prefijo { get; set; }
        public Boolean NameSpaceRoot { get; set; }

        public abstract string GenerateCUFEInvoice();
        public abstract string GenerateCUFENote();

     //   public abstract Response ConsultStates();
        public abstract Boolean SendGraphicRepresentation(int type, byte[] archivo);

       

        public void AddParameter(String Name, DbType Type, String Value, System.Data.ParameterDirection Direction)
        {
            System.Data.SqlClient.SqlParameter oParam = new System.Data.SqlClient.SqlParameter
            {
                ParameterName = Name,
                DbType = Type,
                Value = Value,
                Direction = Direction
            };
            ObjParameters.Add(oParam);

        }

       
    }

    
    
    public enum SupplierType
    {
        Ptesa = 1,
        Innapsis = 2,
        Alkosto =3
    }
    public enum Origin
    {
        Factura = 2,
        Notas=7
    }
}
