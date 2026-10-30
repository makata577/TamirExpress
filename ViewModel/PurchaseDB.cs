using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using TamirExpressModel;
namespace ViewModel
{
    public class PurchaseDB : BaseDB
    {
        public PurchaseList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Purchase";
            PurchaseList pList = new PurchaseList(base.Select());
            return pList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Purchase p= entity as Purchase;
            p.Code = reader["Code"].ToString();
            p.Buyer = BuyerDB.SelectById((int)reader["Buyer"]);
            p.DateOfPurchase =DateTime.Parse(reader["DateOfPurchase"].ToString());
            base.CreateModel(entity);
            return p;
        }
        public override BaseEntity NewEntity()
        {
            return new Purchase();
        }
        static private PurchaseList list= new PurchaseList();
        public static Purchase SelectById(int id)
        {
            PurchaseDB db=new PurchaseDB();
            list=db.SelectAll();
            Purchase g=list.Find(Code=> Code.Id==id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Purchase p = entity as Purchase;
            if (p != null)
            {
                string sqlStr = $"DELETE FROM Purchase where id=@id";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Purchase p = entity as Purchase;
            if (p != null)
            {
                string sqlStr = $"Insert INTO Purchase (Code,Buyer,DateOfPurchase) VALUES (@code,@buyer,@date)";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@code", p.Code));
                command.Parameters.Add(new OleDbParameter("@buyer", p.Buyer.Id));
                command.Parameters.Add(new OleDbParameter("@date", p.DateOfPurchase));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Purchase p = entity as Purchase;
            if (p != null)
            {
                string sqlstr = $"UPDATE Purchase SET Code=@Code, DateOfPurchase=@DateOfPurchase, Buyer=@Buyer WHERE ID=@ID";
                command.CommandText = sqlstr;
                command.Parameters.Add(new OleDbParameter("@Code", p.Code));
                command.Parameters.Add(new OleDbParameter("@DateOfPurchase", p.DateOfPurchase));
                command.Parameters.Add(new OleDbParameter("@Buyer", p.Buyer.Id));
                command.Parameters.Add(new OleDbParameter("@ID", p.Id));
            }
        }
    }
}
