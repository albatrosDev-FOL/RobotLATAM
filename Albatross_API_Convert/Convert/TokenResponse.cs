using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class TokenResponse
    {

        private Token _Token;
        private Version _Version;

        public Token Token { get => _Token; set => _Token = value; }
        public Version Version { get => _Version; set => _Version = value; }
    }
}
