using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class ImagesForItemList:List<ImagesForItem>
    {
        public ImagesForItemList() { }
        public ImagesForItemList(IEnumerable<ImagesForItem> list) : base(list) { }
        public ImagesForItemList(IEnumerable<BaseEntity> list) : base(list.Cast<ImagesForItem>().ToList()) { }
    }
}
