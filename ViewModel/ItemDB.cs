using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using TamirExpressModel;

namespace ViewModel
{
    public class ItemDB : BaseDB
    {
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Item p = entity as Item;
            p.ItemName = reader["ItemName"].ToString();
            p.Seller = SellerDB.SelectById((int)reader["seller"]);
            p.Category = CategoryDB.SelectByID((int)reader["Category"]);
            p.Price = reader["price"].ToString();
            p.Stock = int.Parse(reader["stock"].ToString());
            p.Hand = int.Parse(reader["hand"].ToString());
            p.Code = reader["Code"].ToString();
            base.CreateModel(entity);
            return p;
        }
        public ItemList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Item";
            ItemList ilist = new ItemList(base.Select());
            return ilist;
        }
        public override BaseEntity NewEntity()
        {
            return new Item();
        }
        static private ItemList list = new ItemList();
        public static Item SelectByID(int id)
        {
            ItemDB db= new ItemDB();
            list = db.SelectAll();
            Item g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Item i = entity as Item;
            if (i != null)
            {
                string sqlStr = $"DELETE FROM Item where id=@id";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", i.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Item i = entity as Item;
            if (i != null)
            {
                string sqlStr = $"Insert INTO Item (ItemName,seller,price,stock,hand,Category,Code) VALUES (@ItemName,@seller,@price,@stock,@hand,@Category,@Code)";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@ItemName", i.ItemName));
                command.Parameters.Add(new OleDbParameter("@seller", i.Seller.Id));
                command.Parameters.Add(new OleDbParameter("@price", i.Price));
                command.Parameters.Add(new OleDbParameter("@stock", i.Stock));
                command.Parameters.Add(new OleDbParameter("@hand", i.Hand));
                command.Parameters.Add(new OleDbParameter("@Category", i.Category.Id));
                command.Parameters.Add(new OleDbParameter("@Code", i.Code));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Item i = entity as Item;
            if (i != null)
            {
                string sqlstr = $"UPDATE Item SET ItemName=@ItemName, seller=@seller, price=@price, stock=@stock, hand=@hand, Category=@Category, Code=@Code  WHERE ID=@ID";
                command.CommandText = sqlstr;
                command.Parameters.Add(new OleDbParameter("@ItemName", i.ItemName));
                command.Parameters.Add(new OleDbParameter("@seller", i.Seller.Id));
                command.Parameters.Add(new OleDbParameter("@price", i.Price));
                command.Parameters.Add(new OleDbParameter("@stock", i.Stock));
                command.Parameters.Add(new OleDbParameter("@hand", i.Hand));
                command.Parameters.Add(new OleDbParameter("@Category", i.Category.Id));
                command.Parameters.Add(new OleDbParameter("@Code", i.Code));
                command.Parameters.Add(new OleDbParameter("@ID", i.Id));
            }
        }
    }
}
