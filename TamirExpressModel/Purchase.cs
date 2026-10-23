using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class Purchase:BaseEntity
    {
        private string code;
        private Buyer buyer;
        private DateTime dateOfPurchase;
        public string Code { get => code; set => code = value; }
        public Buyer Buyer { get => buyer; set => buyer = value; }
        public DateTime DateOfPurchase { get => dateOfPurchase; set => dateOfPurchase = value; }
    }
}
