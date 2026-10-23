using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using TamirExpressModel;

namespace ViewModel
{
    public class SellerDB : PersonDB
    {
        public SellerList SelectAll()
        {
            command.CommandText = $"SELECT Person.ID, Person.PersonName, Person.Email " +
                                  $"FROM (Person INNER JOIN " +
                                  $"Seller ON Person.ID = Seller.ID)";
            SellerList sList = new SellerList(base.Select());
            return sList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Seller s = entity as Seller;
            s.PersonName = reader["personName"].ToString();
            s.Email = reader["Email"].ToString();
            base.CreateModel(entity);
            return s;
        }
        public override BaseEntity NewEntity()
        {
            return new Seller();
        }
        static private SellerList list= new SellerList();
        public static Seller SelectById(int id)
        {
            SellerDB db=new SellerDB();
            list=db.SelectAll();
            Seller s = list.Find(seller => seller.Id == id);
            return s;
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
            Seller s = entity as Seller;
            if (s != null)
            {
                string sqlStr = $"Update Seller SET PersonName=@PersonName, Email=@Email Where ID=@ID";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@PersonName", s.PersonName));
                command.Parameters.Add(new OleDbParameter("@Email", s.Email));
                command.Parameters.Add(new OleDbParameter("@ID", s.Id));

            }
        }
        public override void Update(BaseEntity entity)
        {
            Seller b = entity as Seller;
            if (b != null)
            {
                updated.Add(new ChangeEntity(this.CreateUpdatedSQL, entity));
                updated.Add(new ChangeEntity(base.CreateUpdatedSQL, entity));
            }
        }
    }
}
