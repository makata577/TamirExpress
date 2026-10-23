using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using TamirExpressModel;

namespace ViewModel
{
    public class BuyerDB : PersonDB
    {
        public BuyerList SelectAll()
        {
            command.CommandText = $"SELECT Person.ID, Person.PersonName, Person.Email " +
                                  $"FROM (Person INNER JOIN " +
                                  $"Buyer ON Person.ID = Buyer.ID)";
            BuyerList bList = new BuyerList(base.Select());
            return bList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Buyer b = entity as Buyer;
            b.PersonName = reader["personName"].ToString();
            b.Email = reader["Email"].ToString();
            base.CreateModel(entity);
            return b;
        }
        public override BaseEntity NewEntity()
        {
            return new Buyer();
        }
        static private BuyerList list = new BuyerList();
        public static Buyer SelectById(int id)
        {
            BuyerDB db = new BuyerDB();
            list = db.SelectAll();
            Buyer b = list.Find(buyer => buyer.Id == id);
            return b;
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
            Buyer b = entity as Buyer;
            if(b!= null)
            {
                string sqlStr = $"Update Seller SET PersonName=@PersonName, Email=@Email Where ID=@ID";
                command.CommandText = sqlStr ;
                command.Parameters.Add(new OleDbParameter("@PersonName", b.PersonName));
                command.Parameters.Add(new OleDbParameter("@Email", b.Email));
                command.Parameters.Add(new OleDbParameter("@ID", b.Id));

            }
        }
        public override void Update(BaseEntity entity)
        {
            Buyer b = entity as Buyer;
            if (b != null)
            {
                updated.Add(new ChangeEntity(this.CreateUpdatedSQL, entity));
                updated.Add(new ChangeEntity(base.CreateUpdatedSQL, entity));
            }
        }

    }
}

