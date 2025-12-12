using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_Finance_API
{
    internal class ReasonCode
    {
        private int _Id;
        private string _Code;
        private string _Name;
        private Boolean _Active;

        public int Id { get => _Id; set => _Id = value; }
        public string Code { get => _Code; set => _Code = value; }
        public string Name { get => _Name; set => _Name = value; }
        public bool Active { get => _Active; set => _Active = value; }
    }
}
