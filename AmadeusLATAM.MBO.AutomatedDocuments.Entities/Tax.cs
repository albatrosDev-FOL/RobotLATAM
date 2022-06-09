using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Tax
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string currencyCode;

        public string CurrencyCode
        {
            get { return currencyCode; }
            set { currencyCode = value; }
        }

        private decimal _taxAmount;

        public decimal TaxAmount
        {
            get { return _taxAmount; }
            set { _taxAmount = value; }
        }


        private decimal _difference;
        public decimal Difference
        {
            get { return _difference; }
            set { _difference = value; }
        }


        private string _taxCode;

        public string TaxCode
        {
            get { return _taxCode; }
            set { _taxCode = value; }
        }
    }
}
