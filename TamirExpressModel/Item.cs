using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class Item:BaseEntity
    {
        private string itemName;
        private Seller seller;
        private string price;
        private int stock;
        private int hand;
        private Category category;
        private string code;
        public string ItemName { get => itemName; set => itemName = value; }
        public Seller Seller { get => seller; set => seller = value; }
        public string Price { get => price; set => price = value; }
        public int Stock { get => stock; set => stock = value; }
        public int Hand { get => hand; set => hand = value; }
        public Category Category { get => category; set => category = value; }
        public string Code { get => code; set => code = value; }
    }
}
