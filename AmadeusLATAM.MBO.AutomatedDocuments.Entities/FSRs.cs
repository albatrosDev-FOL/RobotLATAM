using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class FSRs
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _fsrText;

        public string FsrText
        {
            get { return _fsrText; }
            set { _fsrText = value; }
        }
    }
}
