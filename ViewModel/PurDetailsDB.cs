using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TamirExpressModel;

namespace ViewModel
{
    public class PurDetailsDB : BaseDB
    {
        public PurDetailsList SelectAll()
        {
            command.CommandText = $"SELECT * FROM PurDetails";
            PurDetailsList purdLst = new PurDetailsList(base.Select());
            return purdLst;
        }
        public override BaseEntity NewEntity()
        {
            return new PurDetails();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            PurDetails pd = entity as PurDetails;
            pd.PurchaseCode = int.Parse(reader["PurchaseCode"].ToString());
            pd.ItemCode = int.Parse(reader["ItemCode"].ToString());
            pd.BuyerCode = int.Parse(reader["BuyerCode"].ToString());
            base.CreateModel(entity);
            return pd;
        }
        static private PurDetailsList list = new PurDetailsList();
        public static PurDetails SelectByID(int id)
        {
            PurDetailsDB db = new PurDetailsDB();
            list = db.SelectAll();
            PurDetails g = list.Find(Pur => Pur.Id == id);
            return g;
        }
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            throw new NotImplementedException();
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            throw new NotImplementedException();
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            PurDetails p = entity as PurDetails;
            if (p != null)
            {
                string sqlstr = $"UPDATE PurDetails SET BuyerCode=@BuyerCode, Quantity=@Quantity, ItemCode=@ItemCode, PurchaseCode=@PurchaseCode WHERE ID=@ID";
                command.CommandText = sqlstr;
                command.Parameters.Add(new OleDbParameter("@BuyerCode", p.BuyerCode));
                command.Parameters.Add(new OleDbParameter("@Quantity", p.Quantity));
                command.Parameters.Add(new OleDbParameter("@ItemCode", p.ItemCode));
                command.Parameters.Add(new OleDbParameter("@PurchaseCode", p.PurchaseCode));
                command.Parameters.Add(new OleDbParameter("@ID", p.Id));
            }
        }

    }
}
