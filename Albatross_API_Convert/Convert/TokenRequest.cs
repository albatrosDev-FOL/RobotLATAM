using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class TokenRequest
    {
        private string _UserName;
        private string _Password;
        private string _UserService;

        public string UserName { get => _UserName; set => _UserName = value; }
        public string Password { get => _Password; set => _Password = value; }
        public string UserService { get => _UserService; set => _UserService = value; }
    }
}
