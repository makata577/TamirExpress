using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TamirExpressModel;


namespace UsersAccess
{
    public class UsersDB:BaseDB
    {
        public UserList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Users";
            UserList uLst = new UserList(base.Select());
            return uLst;
        }
        public override BaseEntity NewEntity()
        {
            return new Users();
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Users u = entity as Users;
            u.Password = reader["password"].ToString();
            u.User = reader["Username"].ToString();
            u.Email = reader["Email"].ToString();
            base.CreateModel(entity);
            return entity;
        }
        static private UserList list = new UserList();
        public static Users SelectByID(int id)
        {
            UsersDB db = new UsersDB();
            list = db.SelectAll();
            Users g = list.Find(user => user.Id == id);
            return g;
        }
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Users u = entity as Users;
            if (u != null)
            {
                string sqlStr = $"Insert INTO Users ([Email],[Username],[Password]) VALUES (@email,@user,@pass)";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@email", u.Email));
                command.Parameters.Add(new OleDbParameter("@user", u.User));
                command.Parameters.Add(new OleDbParameter("@pass", u.Password));
            }
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            throw new NotImplementedException();
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            throw new NotImplementedException();
        }
    }
}
