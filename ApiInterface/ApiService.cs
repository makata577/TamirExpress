using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using TamirExpressModel;
using static System.Net.WebRequestMethods;

namespace ApiInterface
{
    public class ApiService : IApi
    {
        string uri;
        public HttpClient client;
        public ApiService()
        {
            uri = "http://localhost:5297";       
            client = new HttpClient();
        }
        public async Task<CategoryList> GetAllCategories()
        { return await client.GetFromJsonAsync<CategoryList>(uri + "/api/select/SelectAllCategories"); }
        public async Task<int> DeleteACategory(int id)
        { return (await client.DeleteAsync(uri + "/api/select/DeleteCategory/" + id)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> UpdateACategory(Category c)
        { return (await client.PutAsJsonAsync<Category>(uri + "/api/select/UpdateCategory",c)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> InsertACategory(Category c)
        { return (await client.PostAsJsonAsync<Category>(uri + "/api/select/InsertCategory", c)).IsSuccessStatusCode ? 1 : 0; }

        public async Task<PurchaseList> GetAllPurchases()
        { return await client.GetFromJsonAsync<PurchaseList>(uri + "/api/select/SelectAllPurchases"); }
        public async Task<int> DeleteAPurchase(int id)
        { return (await client.DeleteAsync(uri + "/api/select/DeletePurchase/" + id)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> UpdateAPurchase(Purchase p)
        { return (await client.PutAsJsonAsync<Purchase>(uri + "/api/select/UpdatePurchase", p)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> InsertAPurchase(Purchase p)
        { return (await client.PostAsJsonAsync<Purchase>(uri + "/api/select/InsertPurchase", p)).IsSuccessStatusCode ? 1 : 0; }

        public async Task<PersonList> GetAllPersons()
        { return await client.GetFromJsonAsync<PersonList>(uri + "/api/select/SelectAllPersons"); }
        public async Task<int> DeleteAPerson(int id)
        { return (await client.DeleteAsync(uri + "/api/select/DeletePerson/"+id)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> UpdateAPerson(Person p)
        { return (await client.PutAsJsonAsync<Person>(uri + "/api/select/UpdatePerson", p)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> InsertAPerson(Person p)
        { return (await client.PostAsJsonAsync<Person>(uri + "/api/select/InsertPerson", p)).IsSuccessStatusCode ? 1 : 0; }

        public async Task<PurDetailsList> GetAllPurDetails()
        { return await client.GetFromJsonAsync<PurDetailsList>(uri + "/api/select/SelectAllPurDetails"); }
        public async Task<int> DeleteAPurDetails(int id)
        { return (await client.DeleteAsync(uri + "/api/select/DeletePurDetails/")).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> UpdateAPurDetails(PurDetails p)
        { return (await client.PutAsJsonAsync<PurDetails>(uri + "/api/select/UpdatePurDetails", p)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> InsertAPurDetails(PurDetails p)
        { return (await client.PostAsJsonAsync<PurDetails>(uri + "/api/select/InsertPurDetails", p)).IsSuccessStatusCode ? 1 : 0; }

        public async Task<ItemList> GetAllItems()
        { return await client.GetFromJsonAsync<ItemList>(uri + "/api/select/SelectAllItems"); }
        public async Task<int> DeleteAItem(int id)
        { return (await client.DeleteAsync(uri + "/api/select/DeleteItem/" + id)).IsSuccessStatusCode ?  1 : 0;}
        public async Task<int> UpdateAItem(Item i)
        { return (await client.PutAsJsonAsync<Item>(uri + "/api/select/UpdateItem", i)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> InsertAItem(Item i)
        { return (await client.PostAsJsonAsync<Item>(uri + "/api/select/InsertItem", i)).IsSuccessStatusCode ? 1 : 0; }

        public async Task<BuyerList> GetAllBuyers()
        { return await client.GetFromJsonAsync<BuyerList>(uri + "/api/select/SelectAllBuyers"); }
        public async Task<int> DeleteABuyer(int id)
        { return (await client.DeleteAsync(uri + "/api/select/DeleteBuyer/" + id)).IsSuccessStatusCode ? 1 : 0;}
        public async Task<int> UpdateABuyer(Buyer b)
        { return (await client.PutAsJsonAsync<Buyer>(uri + "/api/select/UpdateBuyer", b)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> InsertABuyer(Buyer b)
        { return (await client.PostAsJsonAsync<Buyer>(uri + "/api/select/InsertBuyer", b)).IsSuccessStatusCode ? 1 : 0; }

        public async Task<SellerList> GetAllSellers()
        { return await client.GetFromJsonAsync<SellerList>(uri + "/api/select/SelectAllSellers"); }
        public async Task<int> DeleteASeller(int id)
        { return (await client.DeleteAsync(uri + "/api/select/DeleteSeller/" + id)).IsSuccessStatusCode ? 1 : 0;}
        public async Task<int> UpdateASeller(Seller s)
        { return (await client.PutAsJsonAsync<Seller>(uri + "/api/select/UpdateSeller", s)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> InsertASeller(Seller s)
        { return (await client.PostAsJsonAsync<Seller>(uri + "/api/select/InsertSeller", s)).IsSuccessStatusCode ? 1 : 0; }

        public async Task<ImagesForItemList> GetAllImageForItems()
        { return await client.GetFromJsonAsync<ImagesForItemList>(uri + "/api/select/SelectAllImageForItems"); }
        public async Task<int> InsertImageForItem(ImagesForItem i)
        { return (await client.PostAsJsonAsync<ImagesForItem>(uri + "/api/select/SelectAllImageForItems", i)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> UpdateAImageForItem(ImagesForItem i)
        { return (await client.PutAsJsonAsync<ImagesForItem>(uri + "/api/select/UpdateImageForItem", i)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> DeleteImageForItem(int id)
        { return (await client.DeleteAsync(uri + "/api/select/DeleteImageForItem/" + id)).IsSuccessStatusCode ? 1 : 0;}

        public async Task<int> Register(Users u) 
        { return (await client.PostAsJsonAsync<Users>(uri + "/api/select/Register", u)).IsSuccessStatusCode ? 1 : 0; }
        public async Task<int> Login(Users u) 
        { return (await client.PostAsJsonAsync<Users>(uri + "/api/select/Login", u)).IsSuccessStatusCode ? 1 : 0; }
    }
}
