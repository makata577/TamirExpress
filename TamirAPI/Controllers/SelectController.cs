using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TamirExpressModel;
using ViewModel;

namespace TamirAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SelectController : ControllerBase
    {
        [HttpGet]
        [ActionName("CategorySelector")]
        public CategoryList SelectAllCategories()
        {
            CategoryDB db = new CategoryDB();
            CategoryList cList = db.SelectAll();
            return cList;
        }
        [HttpGet]
        [ActionName("PurchaseSelector")]
        public PurchaseList SelectAllPurchases()
        {
            PurchaseDB db = new PurchaseDB();
            PurchaseList pList = db.SelectAll();
            return pList;
        }
        [HttpGet]
        [ActionName("PersonSelector")]
        public PersonList SelectAllPersons()
        {
            PersonDB db = new PersonDB();
            PersonList pList = db.SelectAll();
            return pList;
        }
        [HttpGet]
        [ActionName("PurDetailsSelector")]
        public PurDetailsList SelectAllPurDetails()
        {
            PurDetailsDB db = new PurDetailsDB();
            PurDetailsList pList = db.SelectAll();
            return pList;
        }
        [HttpGet]
        [ActionName("ItemSelector")]
        public ItemList SelectAllItems()
        {
            ItemDB db = new ItemDB();
            ItemList iList = db.SelectAll();
            return iList;
        }
        [HttpGet]
        [ActionName("BuyerSelector")]
        public BuyerList SelectAllBuyers()
        {
            BuyerDB db = new BuyerDB();
            BuyerList bList = db.SelectAll();
            return bList;
        }
        [HttpGet]
        [ActionName("SellerSelector")]
        public SellerList SelectAllSellers()
        {
            SellerDB db = new SellerDB();
            SellerList sList = db.SelectAll();
            return sList;
        }
        [HttpGet]
        [ActionName("ImageForItemSelector")]
        public ImagesForItemList SelectAllImageForItems()
        {
            ImagesForItemDB db = new ImagesForItemDB();
            ImagesForItemList iList = db.SelectAll();
            return iList;
        }
    }
}
