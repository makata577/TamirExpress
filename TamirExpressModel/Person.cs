using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class Person:BaseEntity
    {
        private string personName;
        private string email;
        public string PersonName { get => personName; set => personName = value; }
        public string Email { get => email; set => email = value; }
    }
}
