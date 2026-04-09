using System.ComponentModel.Design;

namespace Labb1_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (Models.EShopContext _context = new())
            {
                UI.Menu(_context);
            }
            //Queries.PrintList(Queries.GetProductListings(new Models.EShopContext(), "Electronics"));
            //Queries.PrintList(Queries.GetSupplicerProductBalance(new Models.EShopContext(), 10));
            //Queries.PrintList(Queries.GetMostSoldProducts(new Models.EShopContext(), 3));
            //Queries.GetOrderMonthValue(new Models.EShopContext());
            //Queries.PrintList(Queries.GetCategoryContents(new Models.EShopContext()));
            //Queries.PrintList(Queries.GetOrdersByMaxValue(new Models.EShopContext(), 10000));
            
        }
    }
}
