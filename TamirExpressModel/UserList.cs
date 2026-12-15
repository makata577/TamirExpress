using System;
using System.Collections.Generic;
using System.Text;

namespace TamirExpressModel
{
    public class UserList:List<Users>
    {
        public UserList() { }
        public UserList(IEnumerable<Users> list) : base(list) { }
        public UserList(IEnumerable<BaseEntity> list) : base(list.Cast<Users>().ToList()) { }
    }
}
