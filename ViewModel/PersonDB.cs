using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TamirExpressModel;

namespace ViewModel
{
    public class PersonDB : BaseDB
    {
        public PersonList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Person";
            PersonList perLst = new PersonList(base.Select());
            return perLst;
        }
        public override BaseEntity NewEntity()
        {
            return new Person();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Person c = entity as Person;
            c.PersonName = reader["PersonName"].ToString();
            c.Email = reader["Email"].ToString();
            base.CreateModel(entity);
            return entity;
        }
        static private PersonList list = new PersonList();
        public static Person SelectByID(int id)
        {
            PersonDB db = new PersonDB();
            list = db.SelectAll();
            Person g = list.Find(Person => Person.Id == id);
            return g;
        }
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Person p = entity as Person;
            if (p != null)
            {
                string sqlStr = $"DELETE FROM Person where id=@id";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Person p = entity as Person;
            if (p != null)
            {
                string sqlStr = $"Insert INTO Person (PersonName,Email) VALUES (@name,@mail)";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@name", p.PersonName));
                command.Parameters.Add(new OleDbParameter("@mail", p.Email));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Person p = entity as Person;
            if (p != null)
            {
                string sqlstr = $"UPDATE Person SET Email=@Email, PersonName=@PersonName WHERE ID=@ID";
                command.CommandText = sqlstr;
                command.Parameters.Add(new OleDbParameter("@Email", p.Email));
                command.Parameters.Add(new OleDbParameter("@PersonName", p.PersonName));
                command.Parameters.Add(new OleDbParameter("@ID", p.Id));
            }
        }
    }
}
