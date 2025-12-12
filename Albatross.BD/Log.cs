using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross.BD
{
    public class Log
    {
        private string _Filename;
        private string _PNR;
        private string _GDSID;
        private DateTime _UploadDate;
        private int _StateID;
        private int _IsIMR;
        private string _ErrorDescription;
        private int _File_ID;
        private string _GDSSign;
        public string Filename { get => _Filename; set => _Filename = value; }
        public string PNR { get => _PNR; set => _PNR = value; }
        public string GDSID { get => _GDSID; set => _GDSID = value; }
        public DateTime UploadDate { get => _UploadDate; set => _UploadDate = value; }
        public int StateID { get => _StateID; set => _StateID = value; }
        public int IsIMR { get => _IsIMR; set => _IsIMR = value; }
        public string ErrorDescription { get => _ErrorDescription; set => _ErrorDescription = value; }
        public int File_ID { get => _File_ID; set => _File_ID = value; }
        public string GDSSign { get => _GDSSign; set => _GDSSign = value; }
    }
}
