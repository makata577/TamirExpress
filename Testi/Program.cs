 using TamirExpressModel;
using ViewModel;
using UsersAccess;
namespace Testi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UsersDB db = new UsersDB();
            UserList ulist = db.SelectAll();
            //CategoryDB cdb = new();
            //CategoryList cList = cdb.SelectAll();
            //PersonDB pdb = new();
            //PersonList plist = pdb.SelectAll();
            //SellerDB sdb = new();
            //SellerList slist = sdb.SelectAll();
            //BuyerDB bdb = new();
            //BuyerList blist = bdb.SelectAll();
            //PurchaseDB pudb = new();
            //PurchaseList pulist = pudb.SelectAll();
            //PurDetailsDB pddb = new();
            //PurDetailsList pddlist = pddb.SelectAll();
            //ItemDB idb = new();
            //ItemList ilist = idb.SelectAll();


            //Console.WriteLine("Category");
            //foreach (Category category in cList)
            //    Console.WriteLine(category.Categ);
            //Category mycateg = new Category() { Categ = "Furniture" };
            //cdb.Insert(mycateg);
            //int a = cdb.SaveChanges();
            //Console.WriteLine($"{a} rows inserted");
            //Category cattoup = cList[0];
            //cattoup.Categ += " Da Goat";
            //cdb.Update(cattoup);
            //int b = cdb.SaveChanges();
            //Console.WriteLine($"int {b} rows were updated");
            //Category categoryToDelete = cList.Last();
            //cdb.Delete(categoryToDelete);
            //int c = cdb.SaveChanges();
            //Console.WriteLine($"{c} rows were deleted");
            //Console.WriteLine("----------------------");


            //Console.WriteLine("Person");
            //foreach (Person person in plist)
            //    Console.WriteLine(person.PersonName);
            //Person myper = new Person() { PersonName = "Mk", Email = "GoatedMK@gmail.com" };
            //pdb.Insert(myper);
            //int d = pdb.SaveChanges();
            //Console.WriteLine($"{d} rows inserted");
            //Person pertoup = plist[0];
            //pertoup.PersonName += " Da Goat";
            //pdb.Update(pertoup);
            //int e = pdb.SaveChanges();
            //Console.WriteLine($"int {e} rows were updated");
            //Person personToDelete = plist.Last();
            //pdb.Delete(personToDelete);
            //int f = pdb.SaveChanges();
            //Console.WriteLine($"{f} rows were deleted");
            //Console.WriteLine("----------------------");

            //Console.WriteLine("Seller");
            //foreach (Seller seller in slist)
            //    Console.WriteLine(seller.PersonName);
            //Seller mybuy = new Seller() { Id = 21, PersonName = "Omer", Email = "Elazar@gmail.com" };
            //sdb.Insert(mybuy);
            //int g = sdb.SaveChanges();
            //Console.WriteLine($"{g} rows inserted");
            //Seller stoup = slist[0];
            //stoup.PersonName += "12";
            //sdb.Update(stoup);
            //int h = sdb.SaveChanges();
            //Console.WriteLine($"int {h} rows were updated");
            //Seller sellerToDelete = slist.Last();
            //sdb.Delete(sellerToDelete);
            //int x = sdb.SaveChanges();
            //Console.WriteLine($"{x} rows were deleted");
            //Console.WriteLine("----------------------");

            //Console.WriteLine("Buyer");
            //foreach (Buyer buyer in blist)
            //    Console.WriteLine(buyer.Email);
            //Seller mysel = new Seller() { Id = 21, PersonName = "Shayel", Email = "ShayelTwo@gmail.com" };
            //sdb.Insert(mysel);
            //int i = sdb.SaveChanges();
            //Console.WriteLine($"{i} rows inserted");
            //Buyer btoup = blist[0];
            //btoup.Email += "12";
            //bdb.Update(btoup);
            //int j = bdb.SaveChanges();
            //Console.WriteLine($"int {j} rows were updated");
            //Buyer buyerToDelete = blist.Last();
            //bdb.Delete(buyerToDelete);
            //int k = bdb.SaveChanges();
            //Console.WriteLine($"{k} rows were deleted");
            //Console.WriteLine("----------------------");

            //Console.WriteLine("Purchase");
            //foreach (Purchase purchase in pulist)
            //    Console.WriteLine(purchase.Code);
            //Purchase mypur = new Purchase() { DateOfPurchase = new DateTime(2025, 2, 2), Code = "10", Buyer = blist[3] };
            //pudb.Insert(mypur);
            //int l = pudb.SaveChanges();
            //Console.WriteLine($"{l} rows inserted");
            //Purchase purtoup = pulist[0];
            //purtoup.Code += 12;
            //pudb.Update(purtoup);
            //int m = pudb.SaveChanges();
            //Console.WriteLine($"int {m} rows were updated");
            //Purchase purchaseToDelete = pulist.Last();
            //pudb.Delete(purchaseToDelete);
            //int n = pudb.SaveChanges();
            //Console.WriteLine($"{n} rows were deleted");
            //Console.WriteLine("----------------------");


            //Console.WriteLine("PurDetails");
            //foreach (PurDetails purchase in pddlist)
            //    Console.WriteLine(purchase.PurchaseCode);
            //PurDetails mypurd = new PurDetails() { PurchaseCode = pulist[2], ItemCode = ilist[1], BuyerCode = blist[1], Quantity = 4 };
            //pddb.Insert(mypurd);
            //int o = pddb.SaveChanges();
            //Console.WriteLine($"{o} rows inserted");
            //PurDetails purdtoup = pddlist[0];
            //purdtoup.BuyerCode.Id += 12;
            //pddb.Update(purdtoup);
            //int p = pddb.SaveChanges();
            //Console.WriteLine($"int {p} rows were updated");
            //PurDetails purDetailsToDelete = pddlist.Last();
            //pddb.Delete(purDetailsToDelete);
            //int q = pddb.SaveChanges();
            //Console.WriteLine($"{q} rows were deleted");
            //Console.WriteLine("----------------------");


            //Console.WriteLine("Item");
            //foreach (Item item in ilist)
            //    Console.WriteLine(item.ItemName);
            //Item myitem = new Item() { ItemName = "Phone", Seller = slist[0], Price = "50", Stock = 1, Hand = 1, Category = cList[11], Code = "21" };
            //idb.Insert(myitem);
            //int r = idb.SaveChanges();
            //Console.WriteLine($"{r} rows inserted");
            //Item itoup = ilist[0];
            //itoup.ItemName += "12";
            //idb.Update(itoup);
            //int s = idb.SaveChanges();
            //Console.WriteLine($"int {s} rows were updated");
            //Item itemToDelete = ilist.Last();
            //idb.Delete(itemToDelete);
            //int t = idb.SaveChanges();
            //Console.WriteLine($"{t} rows were Deleted");

            //foreach(Users u in ulist) { Console.WriteLine($"{u.User},{u.Password},{u.Email}"); }
            Users user = new Users() { Email = "Yanaimail@gmail.com", Password = "Sinzinsimzinsonesbegan",User="Yanai" };
            db.Insert(user);
            int r = db.SaveChanges();
            Console.WriteLine($"{r} rows inserted");
        }
    }
}
