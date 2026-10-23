using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class PurDetailsList:List<PurDetails>
    {
        public PurDetailsList() { }
        public PurDetailsList(IEnumerable<PurDetails> list) : base(list) { }
        public PurDetailsList(IEnumerable<BaseEntity> list) : base(list.Cast<PurDetails>().ToList()) { }
    }
}
