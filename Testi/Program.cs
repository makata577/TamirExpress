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
            //Category cattoup = cList[0];
            //cattoup.Categ += " Da Goat";
            //cdb.Update(cattoup);
            //int x = cdb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");
            //foreach (Person p in plist)
            //    Console.WriteLine(p.PersonName);
            //Person pertoup = plist[0];
            //pertoup.PersonName += " Da Goat";
            //pdb.Update(pertoup);
            //int x = pdb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");
            //foreach (Seller s in slist)
            //{ Console.WriteLine(s.PersonName); }
            //foreach (Buyer b in blist)
            //    Console.WriteLine(b.Email);
            //foreach (Purchase p in pulist)
            //    Console.WriteLine(p.Code);
            //Purchase purtoup = pulist[0];
            //purtoup.Code += 12;
            //pudb.Update(purtoup);
            //int x = pudb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");
            //foreach (PurDetails p in pddlist)
            //    Console.WriteLine(p.PurchaseCode);
            //PurDetails purdtoup = pddlist[0];
            //purdtoup.BuyerCode += 12;
            //pddb.Update(purdtoup);
            //int x = pddb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");
            //foreach (Item i in ilist)
            //    Console.WriteLine(i.ItemName);
            //Item itoup = ilist[0];
            //itoup.ItemName += "12";
            //idb.Update(itoup);
            //int x = idb.SaveChanges();
            //Console.WriteLine($"int {x} rows were updated");
        }
    }
}
