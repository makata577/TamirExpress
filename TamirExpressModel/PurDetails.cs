using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class PurDetails:BaseEntity
    {
        private Purchase purchaseCode;
        private Buyer buyerCode;
        private int quantity;
        private Item itemCode;

        public Purchase PurchaseCode { get => purchaseCode; set => purchaseCode = value; }
        public Buyer BuyerCode { get => buyerCode; set => buyerCode = value; }
        public int Quantity { get => quantity; set => quantity = value; }
        public Item ItemCode { get => itemCode; set => itemCode = value; }
    }
}
