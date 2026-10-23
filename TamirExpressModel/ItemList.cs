using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class ItemList:List<Item>
    {
        public ItemList() { }
        public ItemList(IEnumerable<Item> list) : base(list) { }
        public ItemList(IEnumerable<BaseEntity> list) : base(list.Cast<Item>().ToList()) { }
    }
}
