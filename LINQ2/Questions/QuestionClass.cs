using LINQ2.Models;
using LINQ2.DataSources;

namespace LINQ2.Questions
{
    public static class QuestionClass
    {
        #region Q1
        public static void Q1()
        {
            var result = Source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            foreach (var product in result)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            }
        }
        #endregion

        #region Q2
        public static void Q2()
        {
            int pageSize = 5;
            int pageNumber = 2;

            var result = Source.ProductList.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }

        #endregion

        #region Q3
        public static void Q3()
        {
            var result = Source.ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);

            foreach (var product in result)
            {
                Console.WriteLine(product);
            }
        }
        #endregion

        #region Q4
        public static void Q4()
        {
            var result = Source.ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);

            Console.WriteLine(result ? "ALL products in the Seafood category are in stock" : "Not all seafood products are in stock");
        }
        #endregion

        #region Q5
        public static void Q5()
        {
            int[] ids = { 3, 9, 13, 18 };
            bool result = ids.Contains(9);
            Console.WriteLine(result ? "ID 9 is in the list" : "ID 9 is not in the list");
        }
        #endregion

        #region Q6
        public static void Q6()
        {
            var result = Source.ProductList.GroupBy(p=> p.Category)
                                           .Select(g=> new
                                           {
                                              category = g.Key,
                                               count = g.Count(),
                                           });
            
            foreach (var item in result)
            {
                Console.WriteLine($"{item.category}: {item.count}");
            }
        }
        #endregion

        #region Q7
        public static void Q7()
        {
            var result = Source.ProductList.GroupBy(p => p.Category)
                                           .Select(g=> new
                                           {
                                               productCategory = g.Key,
                                               productName = g.Select(p => p.ProductName)
                                           });
            foreach (var item in result)
            {
                Console.WriteLine($"{item.productCategory}:");

                foreach (var name in item.productName)
                {
                    Console.WriteLine($"       {name}");
                }
            }
        }
        #endregion

        #region Q8
        public static void Q8()
        {
            var result = Source.ProductList.GroupBy(p => p.Category)
                                           .Select(g => new
                                           {
                                               category = g.Key,
                                               count = g.Count()
                                           }).Where(g => g.count > 3);
            
            foreach (var item in result)
            {
                Console.WriteLine($"{item.category}: {item.count}");
            }
        }
        #endregion

        #region Q9
        public static void Q9()
        {
            var result = from customer in Source.CustomerList 
                         group customer by customer.Country into g
                         select new
                         {
                             Country = g.Key,
                             Count = g.Count(),
                             TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                         };
            
            foreach (var item in result)
            {
                Console.WriteLine($"Country {item.Country}: Count {item.Count} - Total Order Value: {item.TotalOrderValue}");
            }
        }
        #endregion

        #region Q10
        public static void Q10()
        {
            var result = Source.ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine(result);
        }
        #endregion

        #region Q11
        public static void Q11()
        {
            var result = Source.ProductList.Max(p => p.UnitPrice);
            Console.WriteLine($"The highest unit price is: {result}");

            var result2 = Source.ProductList.Min(p => p.UnitPrice);
            Console.WriteLine($"The lowest unit price is: {result2}");
        }
        #endregion

        #region Q12
        public static void Q12()
        {
            var result = Source.ProductList.Select(p=> p.Category).Distinct();
            foreach (var category in result)
            {
                Console.WriteLine(category);
            }
        }
        #endregion

        #region Q13
        public static void Q13()
        {
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var result = setA.Except(setB);
            foreach(var item in result)
            {
                Console.WriteLine(item);
            }
        }
        #endregion

        #region Q14
        public static void Q14()
        {
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        #endregion

        #region Q15
        public static void Q15()
        {
            Dictionary<int, Product> productsDictionary = Source.ProductList.ToDictionary(p => p.ProductID);
            if (productsDictionary.TryGetValue(18, out Product product))
            {
                Console.WriteLine($"Product ID: {product.ProductID}, Name: {product.ProductName}");
            }
            else
            {
                Console.WriteLine("Product with ID 18 not found.");
            }
        }
        #endregion

        #region Q16
        public static void Q16()
        {
            var result = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 50);

            if (result != null)
            {
                Console.WriteLine($"{result.ProductName} - {result.UnitPrice}");
            }
            else
            {
                Console.WriteLine("No product found.");
            }
        }
        #endregion

        #region Q17
        public static void Q17()
        {
            var result = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            Console.WriteLine(result);
        }
        #endregion

        #region Q18
        public static void Q18()
        {
            var result = Enumerable.Range(1, 10)
                                   .Select(x=> $"7 * {x} = {7 * x}");

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        #endregion

        #region MyRegion
        public static void Q19()
        {
            var result = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        #endregion

        #region Q20
        public static void Q20()
        {
            var result = Source.ProductList.Take(3)
                               .Select(p=> p.ProductName)
                               .Concat(Source.CustomerList.Take(3).Select(c => c.CustomerName));
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        #endregion

        #region Q21
        public static void Q21()
        {
            var result = Source.ProductList
                               .Zip(Source.CustomerList,(p, c) => $"{p.ProductName} === sold to === {c.CustomerName}");

            foreach (var item in result)
                Console.WriteLine(item);
        }

        #endregion

    }
}

