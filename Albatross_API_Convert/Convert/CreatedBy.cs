using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class CreatedBy
    {
        private int _ProfileId;
        private string _FirstName;

        public int ProfileId { get => _ProfileId; set => _ProfileId = value; }
        public string FirstName { get => _FirstName; set => _FirstName = value; }
    }
}
