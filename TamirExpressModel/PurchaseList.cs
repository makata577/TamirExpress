using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class PurchaseList:List<Purchase>
    {
        public PurchaseList() { }
        public PurchaseList(IEnumerable<Purchase> list) : base(list) { }
        public PurchaseList(IEnumerable<BaseEntity> list) : base(list.Cast<Purchase>().ToList()) { }
    }
}
