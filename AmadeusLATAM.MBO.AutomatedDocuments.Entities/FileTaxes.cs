using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class FileTaxes
    {
        int _FileDetailId;

        public int FileDetailId
        {
            get { return _FileDetailId; }
            set { _FileDetailId = value; }
        }
        string _TaxCode;

        public string TaxCode
        {
            get { return _TaxCode; }
            set { _TaxCode = value; }
        }
        string _Value;

        public string Value
        {
            get { return _Value; }
            set { _Value = value; }
        }
        decimal _ValueVE;

        public decimal ValueVE
        {
            get { return _ValueVE; }
            set { _ValueVE = value; }
        }


        decimal _Difference;

        public decimal Difference
        {
            get { return _Difference; }
            set { _Difference = value; }
        }
        decimal _Base;

        public decimal Base
        {
            get { return _Base; }
            set { _Base = value; }
        }

        decimal _Porcentaje;

        public decimal Porcentaje
        {
            get { return _Porcentaje; }
            set { _Porcentaje = value; }
        }
    }
}
