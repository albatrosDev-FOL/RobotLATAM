using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class LookAndFeel
    {
        public Style style { get; set; }
        public Banner banner { get; set; }
        public Metadata metadata { get; set; }
        public string userStyling { get; set; }
        public string homePage { get; set; }
        public string termsPage { get; set; }
        public string retractionPage { get; set; }
    }
}
