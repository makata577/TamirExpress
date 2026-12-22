using System;
using System.Collections.Generic;
using System.Text;
using TamirExpressModel;

namespace ApiInterface
{
    internal interface IApi
    {
        public Task<CategoryList> GetAllCategories();
        public Task<int> DeleteACategory(int id);
        public Task<int> UpdateACategory(Category c);
        public Task<int> InsertACategory(Category c);

        public Task<PurchaseList> GetAllPurchases();
        public Task<int> DeleteAPurchase(int id);
        public Task<int> UpdateAPurchase(Purchase p);
        public Task<int> InsertAPurchase(Purchase p);

        public Task<PersonList> GetAllPersons();
        public Task<int> DeleteAPerson(int id);
        public Task<int> UpdateAPerson(Person p);
        public Task<int> InsertAPerson(Person p);

        public Task<PurDetailsList> GetAllPurDetails();
        public Task<int> DeleteAPurDetails(int id);
        public Task<int> UpdateAPurDetails(PurDetails p);
        public Task<int> InsertAPurDetails(PurDetails p);

        public Task<ItemList> GetAllItems();
        public Task<int> DeleteAItem(int id);
        public Task<int> UpdateAItem(Item i);
        public Task<int> InsertAItem(Item i);

        public Task<BuyerList> GetAllBuyers();
        public Task<int> DeleteABuyer(int id);
        public Task<int> UpdateABuyer(Buyer b);
        public Task<int> InsertABuyer(Buyer b);

        public Task<SellerList> GetAllSellers();
        public Task<int> DeleteASeller(int id);
        public Task<int> UpdateASeller(Seller s);
        public Task<int> InsertASeller(Seller s);

        public Task<ImagesForItemList> GetAllImageForItems();
        public Task<int> DeleteImageForItem(int id);
        public Task<int> UpdateAImageForItem(ImagesForItem i);
        public Task<int> InsertImageForItem(ImagesForItem i);
        public Task<int> Register(Users u);
        public Task<int> Login(Users u);
    }
}
