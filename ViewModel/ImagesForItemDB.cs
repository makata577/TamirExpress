using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.OleDb;
using System.Threading.Tasks;
using TamirExpressModel;

namespace ViewModel
{
    public class ImagesForItemDB : BaseDB
    {
        public override BaseEntity NewEntity()
        {
            return new ImagesForItem();
        }
        public ImagesForItemList SelectAll()
        {
            command.CommandText = $"SELECT * FROM ImagesFoItem";
            ImagesForItemList ifiList = new ImagesForItemList(base.Select());
            return ifiList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ImagesForItem ifi = entity as ImagesForItem;
            ifi.ItemPath = reader["PicturePath"].ToString();
            ifi.ItemId = ItemDB.SelectByID((int)reader["ItemID"]);
            base.CreateModel(entity);
            return ifi;
        }
        static private ImagesForItemList list = new ImagesForItemList();
        public static ImagesForItem SelectById(int id)
        {
            ImagesForItemDB db = new ImagesForItemDB();
            list = db.SelectAll();
            ImagesForItem g = list.Find(IfI => IfI.Id == id);
            return g;
        }
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ImagesForItem i = entity as ImagesForItem;
            if (i != null)
            {
                string sqlStr = $"DELETE FROM ImagesForitem where id=@id";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", i.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ImagesForItem i = entity as ImagesForItem;
            if (i != null)
            {
                string sqlStr = $"Insert INTO ImagesForItem (ItemID,PicturePath) VALUES (@item,@picture)";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@item", i.ItemId));
                command.Parameters.Add(new OleDbParameter("@picture", i.ItemPath));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ImagesForItem i = entity as ImagesForItem;
            if (i != null)
            {
                string sqlstr = $"UPDATE ImagesForItem SET ItemID=@ItemID, PicturePath=@PicturePath WHERE ID=@ID";
                command.CommandText = sqlstr;
                command.Parameters.Add(new OleDbParameter("@ItemID", i.ItemId));
                command.Parameters.Add(new OleDbParameter("@PicturePath", i.ItemPath));
                command.Parameters.Add(new OleDbParameter("@ID", i.Id));
            }
        }
    }
}
