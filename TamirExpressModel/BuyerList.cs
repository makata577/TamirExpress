using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class BuyerList:List<Buyer>
    {
        public BuyerList() { }
        public BuyerList(IEnumerable<Buyer> list) : base(list) { }
        public BuyerList(IEnumerable<BaseEntity> list) : base(list.Cast<Buyer>().ToList()) { }

    }
}
