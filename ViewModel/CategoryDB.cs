using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TamirExpressModel;

namespace ViewModel
{
    public class CategoryDB : BaseDB
    {
        public CategoryList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Categories";
            CategoryList catLst = new CategoryList(base.Select());
            return catLst;
        }
        public override BaseEntity NewEntity()
        {
            return new Category();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Category c = entity as Category;
            c.Categ = reader["type_name"].ToString();
            base.CreateModel(entity);
            return entity;
        }
        static private CategoryList list = new CategoryList();
        public static Category SelectByID(int id)
        {
            CategoryDB db = new CategoryDB();
            list = db.SelectAll();
            Category g = list.Find(Categ => Categ.Id == id);
            return g;
        }
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Category c=entity as Category;
            if(c!= null)
            {
                string sqlStr = $"DELETE FROM Categories where id=@id";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Category c = entity as Category;
            if (c != null)
            {
                string sqlStr = $"Insert INTO Categories (type_name) VALUES (@categ)";
                command.CommandText = sqlStr ;
                command.Parameters.Add(new OleDbParameter("@categ", c.Categ));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Category c= entity as Category;
            if(c!= null)
            {
                string sqlstr = $"UPDATE Categories SET type_name=@type_name WHERE ID=@ID";
                command.CommandText = sqlstr;
                command.Parameters.Add(new OleDbParameter("@type_name", c.Categ));
                command.Parameters.Add(new OleDbParameter("@ID", c.Id));
            }
        }

    }
}