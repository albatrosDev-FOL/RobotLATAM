using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class RemarksFile
    {
        private string _remarkvalue;
        private string _remarkText;


        public string Remarkvalue { get => _remarkvalue; set => _remarkvalue = value; }
        public string RemarkText { get => _remarkText; set => _remarkText = value; }
    }
}
