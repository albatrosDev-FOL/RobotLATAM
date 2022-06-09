using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class RemarksFileSave
    {
        private int _remarkid;
        private int _fileid;
        private string _remarkText;


        public string RemarkText { get => _remarkText; set => _remarkText = value; }
        public int Remarkid { get => _remarkid; set => _remarkid = value; }
        public int Fileid { get => _fileid; set => _fileid = value; }
    }
}
