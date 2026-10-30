 using TamirExpressModel;
using ViewModel;

namespace Testi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CategoryDB cdb = new();
            CategoryList cList = cdb.SelectAll();
            PersonDB pdb = new();
            PersonList plist = pdb.SelectAll();
            SellerDB sdb = new();
            SellerList slist = sdb.SelectAll();
            BuyerDB bdb = new();
            BuyerList blist = bdb.SelectAll();
            PurchaseDB pudb = new();
            PurchaseList pulist = pudb.SelectAll();
            PurDetailsDB pddb = new();
            PurDetailsList pddlist = pddb.SelectAll();
            ItemDB idb = new();
            ItemList ilist = idb.SelectAll();



            //foreach (Category c in cList)
            //    Console.WriteLine(c.Categ);
            //Category mycateg = new Category() { Categ = "Furniture" };
            //cdb.Insert(mycateg);
            //int x = cdb.SaveChanges();
            //Console.WriteLine($"{x} rows inserted");
            //Category cattoup = cList[0];
            //cattoup.Categ += " Da Goat";
            //cdb.Update(cattoup);
            //int x = cdb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");



            //foreach (Person p in plist)
            //    Console.WriteLine(p.PersonName);
            //Person myper = new Person() {  PersonName= "Mk",Email="GoatedMK@gmail.com" };
            //pdb.Insert(myper);
            //int x = pdb.SaveChanges();
            //Console.WriteLine($"{x} rows inserted");
            //Person pertoup = plist[0];
            //pertoup.PersonName += " Da Goat";
            //pdb.Update(pertoup);
            //int x = pdb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");



            //foreach (Seller s in slist)
            // Console.WriteLine(s.PersonName);
            //Buyer mybuy = new Buyer() { Id = 21, PersonName = "Omer", Email = "Elazar@gmail.com" };
            //bdb.Insert(mybuy);
            //int x = bdb.SaveChanges();
            //Console.WriteLine($"{x} rows inserted");
            //Seller stoup = slist[0];
            //stoup.PersonName += "12";
            //sdb.Update(stoup);
            //int x = sdb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");


            //foreach (Buyer b in blist)
            //    Console.WriteLine(b.Email);
            //Seller mysel = new Seller() { Id = 21, PersonName = "Shayel", Email = "ShayelTwo@gmail.com" };
            //sdb.Insert(mysel);
            //int x = sdb.SaveChanges();
            //Console.WriteLine($"{x} rows inserted");
            //Buyer btoup = blist[0];
            //btoup.Email += "12";
            //bdb.Update(btoup);
            //int x = bdb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");



            //foreach (Purchase p in pulist)
            //    Console.WriteLine(p.Code);
            //Purchase mypur = new Purchase() { DateOfPurchase = new DateTime(2025, 2, 2), Code = "10", Buyer = blist[3] };
            //pudb.Insert(mypur);
            //int x = pudb.SaveChanges();
            //Console.WriteLine($"{x} rows inserted");
            //Purchase purtoup = pulist[0];
            //purtoup.Code += 12;
            //pudb.Update(purtoup);
            //int x = pudb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");



            //foreach (PurDetails p in pddlist)
            //    Console.WriteLine(p.PurchaseCode);
            //PurDetails mypurd = new PurDetails() { PurchaseCode = pulist[2], ItemCode = ilist[1], BuyerCode = blist[1], Quantity = 4 };
            //pddb.Insert(mypurd);
            //int x = pddb.SaveChanges();
            //Console.WriteLine($"{x} rows inserted");
            //PurDetails purdtoup = pddlist[0];
            //purdtoup.BuyerCode += 12;
            //pddb.Update(purdtoup);
            //int x = pddb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");


            //foreach (Item i in ilist)
            //    Console.WriteLine(i.ItemName);
            //Item myitem = new Item() { ItemName = "Phone", Seller = slist[8], Price = "50", Stock = 1, Hand = 1, Category = cList[11], Code = "21" };
            //idb.Insert(myitem);
            //int x = idb.SaveChanges();
            //Console.WriteLine($"{x} rows inserted");
            //Item itoup = ilist[0];
            //itoup.ItemName += "12";
            //idb.Update(itoup);
            //int x = idb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");
        }
    }
}
