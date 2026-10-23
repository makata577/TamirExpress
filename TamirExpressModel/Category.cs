using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class Category:BaseEntity
    {
        private string category;
        public string Categ { get => category; set => category = value; }
    }
}
