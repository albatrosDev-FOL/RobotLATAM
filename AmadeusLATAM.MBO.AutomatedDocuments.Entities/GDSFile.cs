using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class GDSFile
    {
        public int Id { get; set; }
        public string Filename { get; set; }
        public string PNR { get; set; }
        public int GDSID { get; set; }
        public string XmlData { get; set; }
        public DateTime UploadDate { get; set; }
        public int StateID { get; set; }
        public bool IsIMR { get; set; }
        public string ErrorDescription { get; set; }
        public int FileID { get; set; }
        public string GDSSign { get; set; }
    }
}
