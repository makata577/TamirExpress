using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class PurDetails:BaseEntity
    {
        private int purchaseCode;
        private int buyerCode;
        private int quantity;
        private int itemCode;
        public int PurchaseCode { get => purchaseCode; set => purchaseCode = value; }
        public int BuyerCode { get => buyerCode; set => buyerCode = value; }
        public int Quantity { get => quantity; set => quantity = value; }
        public int ItemCode { get => itemCode; set => itemCode = value; }
    }
}
