namespace LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //1. Get all products from the "Seafood" category. Print each product's name and price
            //var result = Source.ProductList.Where(p => p.Category == "Seafood").Select(p => new { p.ProductName, p.UnitPrice });
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 2
            //2.Get a list of only the product names from ProductList.Print each name.
            //var result = Source.ProductList.Select(p => p.ProductName);
            //foreach (var item in result)
            //{
            //   Console.WriteLine(item);
            //}
            #endregion

            #region Question 3
            //3. Sort all products by UnitPrice (ascending). Print each product's name and price.
            //var result = Source.ProductList.OrderBy(p => p.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

        }
    }
}
