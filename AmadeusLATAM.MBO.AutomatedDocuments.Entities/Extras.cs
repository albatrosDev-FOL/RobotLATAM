using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Extras
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _Subproduct;
        public int Subproduct
        {
            get { return _Subproduct; }
            set { _Subproduct = value; }
        }

        private int _Product;
        public int Product
        {
            get { return _Product; }
            set { _Product = value; }
        }


        private int _SubproductMkp;
        public int SubproductMkp
        {
            get { return _SubproductMkp; }
            set { _SubproductMkp = value; }
        }

        private int _ProductMkp;
        public int ProductMkp
        {
            get { return _ProductMkp; }
            set { _ProductMkp = value; }
        }
        private int _Supplier;
        public int Supplier
        {
            get { return _Supplier; }
            set { _Supplier = value; }
        }

        private decimal _FareWithTaxes;
        public decimal FareWithTaxes
        {
            get { return _FareWithTaxes; }
            set { _FareWithTaxes = value; }
        }

        private decimal _FareWithTaxesMkp;
        public decimal FareWithTaxesMkp
        {
            get { return _FareWithTaxesMkp; }
            set { _FareWithTaxesMkp = value; }
        }

        private decimal _FareMkp;
        public decimal FareMkp
        {
            get { return _FareMkp; }
            set { _FareMkp = value; }
        }


        private string _IvaMkp;
        public string IvaMkp
        {
            get { return _IvaMkp; }
            set { _IvaMkp = value; }
        }

        private List<Fare> _Fare;
        public List<Fare> Fare
        {
            get { return _Fare; }
            set { _Fare = value; }
        }

        private string _AmadeusValidationValue;
        public string AmadeusValidationValue
        {
            get { return _AmadeusValidationValue; }
            set { _AmadeusValidationValue = value; }
        }

        private int _PaymentMethodId;
        public int PaymentMethodId
        {
            get { return _PaymentMethodId; }
            set { _PaymentMethodId = value; }
        }

        private decimal _PaymentValue;
        public decimal PaymentValue
        {
            get { return _PaymentValue; }
            set { _PaymentValue = value; }
        }

    
        private string _Localizador;
        public string Localizador
        {
            get { return _Localizador; }
            set { _Localizador = value; }
        }

    }
}
