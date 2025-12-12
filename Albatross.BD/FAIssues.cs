using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross.BD
{
    public class FAIssues
    {
        private int _FileID;
        private int _FAIssueXDocumentID;

        public int FileID { get => _FileID; set => _FileID = value; }
        public int FAIssueXDocumentID { get => _FAIssueXDocumentID; set => _FAIssueXDocumentID = value; }
    }
}
