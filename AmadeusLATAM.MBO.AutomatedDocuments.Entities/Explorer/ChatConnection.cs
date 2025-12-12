using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public partial class ChatConnection
    {
        public string url { get; set; }
        public string userName { get; set; }
        public string password { get; set; }
        public string provider { get; set; }
        public string channelId { get; set; }
    }
}
