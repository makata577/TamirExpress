using System;
using System.Collections.Generic;
using System.Text;

namespace TamirExpressModel
{
    public class Users:BaseEntity
    {
        private string password;
        private string user;
        private string email;

        public string Password { get => password; set => password = value; }
        public string User { get => user; set => user = value; }
        public string Email { get => email; set => email = value; }
    }
}
