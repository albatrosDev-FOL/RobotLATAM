using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class Filter
    {
        public string startDate { get; set; }
        public string endDate { get; set; }
        public long pageIndex { get; set; }
        public long pageSize { get; set; }
        public long itemsCount { get; set; }
        public long totalPages { get; set; }
        public string searchTerm { get; set; }
        public string sort { get; set; }
        public string companyId { get; set; }
    }
}
