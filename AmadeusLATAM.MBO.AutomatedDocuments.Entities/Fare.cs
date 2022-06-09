using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Fare
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _currencyTypeCode;

        public string CurrencyTypeCode
        {
            get { return _currencyTypeCode; }
            set { _currencyTypeCode = value; }
        }

        private decimal _baseFare;

        public decimal BaseFare
        {
            get { return _baseFare; }
            set { _baseFare = value; }
        }


        private decimal _difference;

        public decimal Difference
        {
            get { return _difference; }
            set { _difference = value; }
        }



        private string _currencyCodeEquiv;

        public string CurrencyCodeEquiv
        {
            get { return _currencyCodeEquiv; }
            set { _currencyCodeEquiv = value; }
        }

        private decimal _equivalenteFare;

        public decimal EquivalenteFare
        {
            get { return _equivalenteFare; }
            set { _equivalenteFare = value; }
        }

        private string _currencyCodeTotal;

        public string CurrencyCodeTotal
        {
            get { return _currencyCodeTotal; }
            set { _currencyCodeTotal = value; }
        }

        private decimal _total;

        public decimal Total
        {
            get { return _total; }
            set { _total = value; }
        }

        private decimal _buyingRate1;

        public decimal BuyingRate1
        {
            get { return _buyingRate1; }
            set { _buyingRate1 = value; }
        }

        private decimal _buyingRate2;

        public decimal BuyingRate2
        {
            get { return _buyingRate2; }
            set { _buyingRate2 = value; }
        }

        private string _fareCalculation;

        public string FareCalculation
        {
            get { return _fareCalculation; }
            set { _fareCalculation = value; }
        }

        private decimal _baseFare1;

        public decimal BaseFare1
        {
            get { return _baseFare1; }
            set { _baseFare1 = value; }
        }

        private string _tax1;

        public string Tax1
        {
            get { return _tax1; }
            set { _tax1 = value; }
        }

        private Decimal _value1;

        public Decimal Value1
        {
            get { return _value1; }
            set { _value1 = value; }
        }

        private string _tax2;

        public string Tax2
        {
            get { return _tax2; }
            set { _tax2 = value; }
        }

        private Decimal _value2;

        public Decimal Value2
        {
            get { return _value2; }
            set { _value2 = value; }
        }

        private string _tax3;

        public string Tax3
        {
            get { return _tax3; }
            set { _tax3 = value; }
        }

        private Decimal _value3;

        public Decimal Value3
        {
            get { return _value3; }
            set { _value3 = value; }
        }

        private List<Tax> _taxes;

        public List<Tax> Taxes
        {
            get { return _taxes; }
            set { _taxes = value; }
        }

        private decimal _Mkp;

        public decimal Mkp
        {
            get { return _Mkp; }
            set { _Mkp = value; }
        }

        private decimal _IVAFEE;

        public decimal IVAFEE
        {
            get { return _IVAFEE; }
            set { _IVAFEE = value; }
        }

        private decimal _FEE;

        public decimal FEE
        {
            get { return _FEE; }
            set { _FEE = value; }
        }


        private decimal _IVATA;

        public decimal IVATA
        {
            get { return _IVATA; }
            set { _IVATA = value; }
        }

        private decimal _TA;

        public decimal TA
        {
            get { return _TA; }
            set { _TA = value; }
        }


        private decimal _IVAMKP;

        public decimal IVAMKP
        {
            get { return _IVAMKP; }
            set { _IVAMKP = value; }
        }

        private decimal _MKP;

        public decimal MKP
        {
            get { return _MKP; }
            set { _MKP = value; }
        }

        private decimal _Discount;
        public decimal Discount
        {
            get { return _Discount; }
            set { _Discount = value; }
        }

    }
}
