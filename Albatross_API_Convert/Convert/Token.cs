using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Token
    {

        private string _TokenId;
        private string _Date;

        public string TokenId { get => _TokenId; set => _TokenId = value; }
        public string Date { get => _Date; set => _Date = value; }
    }
}
