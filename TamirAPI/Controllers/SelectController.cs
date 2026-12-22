using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TamirExpressModel;
using ViewModel;
using UsersAccess;

namespace TamirAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SelectController : ControllerBase
    {
        [HttpPost]
        public IActionResult Register([FromBody] Users u)
        {
            UsersDB db = new UsersDB();
            UserList list = db.SelectAll();
            foreach (Users user in list)
                if (u.User == user.User)
                    return BadRequest(new { Message = "Username Already Exists", StatusCode = 400 });
            db.Insert(u);
            int x = db.SaveChanges();
            return Ok();
        }
        [HttpPost]
        public IActionResult Login([FromBody] Users u)
        {
            IActionResult ans= Unauthorized();
            UsersDB db = new UsersDB();
            UserList list = db.SelectAll();
            foreach (Users user in list)
                if (user.User == u.User && user.Password == u.Password && user.Email == user.Email) 
                    ans=Ok();
            return ans;
        }
        [HttpGet]
        public CategoryList SelectAllCategories()
        {
            CategoryDB db = new CategoryDB();
            CategoryList cList = db.SelectAll();
            return cList;
        }
        [HttpGet]
        public PurchaseList SelectAllPurchases()
        {
            PurchaseDB db = new PurchaseDB();
            PurchaseList pList = db.SelectAll();
            return pList;
        }
        [HttpGet]
        public PersonList SelectAllPersons()
        {
            PersonDB db = new PersonDB();
            PersonList pList = db.SelectAll();
            return pList;
        }
        [HttpGet]
        public PurDetailsList SelectAllPurDetails()
        {
            PurDetailsDB db = new PurDetailsDB();
            PurDetailsList pList = db.SelectAll();
            return pList;
        }
        [HttpGet]
        public ItemList SelectAllItems()
        {
            ItemDB db = new ItemDB();
            ItemList iList = db.SelectAll();
            return iList;
        }
        [HttpGet]
        public BuyerList SelectAllBuyers()
        {
            BuyerDB db = new BuyerDB();
            BuyerList bList = db.SelectAll();
            return bList;
        }
        [HttpGet]
        public SellerList SelectAllSellers()
        {
            SellerDB db = new SellerDB();
            SellerList sList = db.SelectAll();
            return sList;
        }
        [HttpGet]
        public ImagesForItemList SelectAllImageForItems()
        {
            ImagesForItemDB db = new ImagesForItemDB();
            ImagesForItemList iList = db.SelectAll();
            return iList;
        }
        [HttpPost]
        public int InsertCategory([FromBody] Category c)
        {
            CategoryDB db = new CategoryDB();
            db.Insert(c);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertPurchase([FromBody] Purchase p)
        {
            PurchaseDB db = new PurchaseDB();
            db.Insert(p);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertPerson([FromBody] Person p)
        {
            PersonDB db = new PersonDB();
            db.Insert(p);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertPurDetails([FromBody] PurDetails p)
        {
            PurDetailsDB db = new PurDetailsDB();
            db.Insert(p);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertItem([FromBody] Item i)
        {
            ItemDB db = new ItemDB();
            db.Insert(i);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertBuyer([FromBody] Buyer b)
        {
            BuyerDB db = new BuyerDB();
            db.Insert(b);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertSeller([FromBody] Seller s)
        {
            SellerDB db = new SellerDB();
            db.Insert(s);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertImageForItem([FromBody] ImagesForItem i)
        {
            ImagesForItemDB db = new ImagesForItemDB();
            db.Insert(i);
            int x = db.SaveChanges();
            return x;
        }
        [HttpDelete("{x}")]
        public int DeleteCategory(int x)
        {
            CategoryDB db = new CategoryDB();
            db.Delete(new Category { Id = x });
            int y = db.SaveChanges();
            return y;
        }
        [HttpDelete("{x}")]
        public int DeletePurchase(int x)
        {
            PurchaseDB db = new PurchaseDB();
            db.Delete(new Purchase { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeletePerson(int x)
        {
            PersonDB db = new PersonDB();
            db.Delete(new Person { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeletePurDetails(int x)
        {
            PurDetailsDB db = new PurDetailsDB();
            db.Delete(new PurDetails { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteItem(int x)
        {
            ItemDB db = new ItemDB();
            db.Delete(new Item { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteBuyer(int x)
        {
            BuyerDB db = new BuyerDB();
            db.Delete(new Buyer { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteSeller(int x)
        {
            SellerDB db = new SellerDB();
            db.Delete(new Seller { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteImageForItem(int x)
        {
            ImagesForItemDB db = new ImagesForItemDB();
            db.Delete(new ImagesForItem { Id = x });
            int y = db.SaveChanges();
            return y;
        }
        [HttpPut]
        public int UpdateCategory([FromBody] Category c)
        {
            CategoryDB db = new CategoryDB();
            db.Update(c);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPut]
        public int UpdatePurchase([FromBody] Purchase p)
        {
            PurchaseDB db = new PurchaseDB();
            db.Update(p);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdatePerson([FromBody] Person p)
        {
            PersonDB db = new PersonDB();
            db.Update(p);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdatePurDetails([FromBody] PurDetails p)
        {
            PurDetailsDB db = new PurDetailsDB();
            db.Update(p);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateItem([FromBody] Item i)
        {
            ItemDB db = new ItemDB();
            db.Update(i);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateBuyer([FromBody] Buyer b)
        {
            BuyerDB db = new BuyerDB();
            Buyer existingBuyer = db.SelectAll().FirstOrDefault(a=>a.Id==b.Id);
            if (existingBuyer == null)
                return 0;
            existingBuyer.PersonName = b.PersonName;
            existingBuyer.Email = b.Email;      
            db.Update(b);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateSeller([FromBody] Seller s)
        {
            SellerDB db = new SellerDB();
            Seller existingSeller = db.SelectAll().FirstOrDefault(a => a.Id == s.Id);
            if (existingSeller == null)
                return 0;
            existingSeller.PersonName = s.PersonName;
            existingSeller.Email = s.Email;
            db.Update(s);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPut]
        public int UpdateImageForItem([FromBody] ImagesForItem i)
        {
            ImagesForItemDB db = new ImagesForItemDB();
            db.Update(i);
            int x = db.SaveChanges();
            return x;
        }
    }
}
