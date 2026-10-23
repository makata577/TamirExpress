using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamirExpressModel
{
    public class ImagesForItem:BaseEntity
    {
        private Item itemId;
        private string itemPath;
        public Item ItemId { get => itemId; set => itemId = value; }
        public string ItemPath { get => itemPath; set => itemPath = value; }
    }
}
