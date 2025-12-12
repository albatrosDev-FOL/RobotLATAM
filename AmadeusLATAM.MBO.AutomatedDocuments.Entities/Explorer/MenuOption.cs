using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class MenuOption
    {
        public string id { get; set; }
        public Agency agency { get; set; }
        public long order { get; set; }
        public string name { get; set; }
        public string image { get; set; }
        public string imageUrl { get; set; }
        public string link { get; set; }
        public string parent { get; set; }
        public string slug { get; set; }
        public string position { get; set; }
        public string target { get; set; }
        public List<MenuOption> children { get; set; }
    }
}
