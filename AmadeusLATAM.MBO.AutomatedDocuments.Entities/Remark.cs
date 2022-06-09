using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Remark
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _remarkText;

        public string RemarkText
        {
            get { return _remarkText; }
            set { _remarkText = value; }
        }
    }
}
