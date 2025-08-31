using Assignment01_LinQ;
using System.Collections.Generic;


namespace Assignment02_LinQ
{

  






  







    class AnagramComparer : IEqualityComparer<string>
        {
            public bool Equals(string x, string y)
            {
                return string.Concat(x.OrderBy(c => c)) == string.Concat(y.OrderBy(c => c));
                //el awl hrtbhom b ay shakl w  b3dha a3ml Concat 3shan alz2 el array of chars w b3dha  karen 
            }

            public int GetHashCode(string obj)
            {
                return string.Concat(obj.OrderBy(c => c)).GetHashCode();
            }
        }
    internal class Program
    {

        public static void swap<T>(ref T a1, ref T a2)
        {
            T temp = a1;
            a1 = a2;
            a2 = temp;
        }

        static void Main(string[] args)
        {



            //======================31/8/2025

            #region Quiz
            //1

            //var Result = ListGenerator.productsList.GroupBy(p => p.Category).Select(p => new
            //{
            //    pCat = p.Key,
            //    Min = p.Average(p => p.UnitPrice)
            //});

            //foreach (var result in Result)
            //{
            //    Console.WriteLine(result);
            //}


            //2

            //var vResult = ListGenerator.productsList.Where(p => p.Category == "Seafood").Take(5).Select(x => x.ProductName);



            //3
            //var Result = ListGenerator.CustomersList.Select(x => new { CustomerName = x.CustomerName, totalOrders=x.Orders.Sum(x=>x.Total)});



            //4

            //var Result = ListGenerator.productsList.Where(p => p.UnitsInStock == 0).Select(p => p.ProductName).OrderBy(x => x);

            //foreach (var result in Result)
            //{
            //    Console.WriteLine(result);
            //}


            //5

            //var Result = ListGenerator.CustomersList.Where(x => x.Orders.Count() > 10).Select(x => x.CustomerName);




            //6

            //var Result = ListGenerator.productsList.Where(x => x.Category == "Condiments").Select(x => x.ProductName);


            //7

            //var Result = ListGenerator.productsList.Where(p => p.ProductName.StartsWith('c')).Select(p=>p.ProductName);


            //8

            //var Result = ListGenerator.CustomersList.Where(c => c.Orders.Any(c => c.Total > 300)).Select(c=>c.CustomerName);

            #endregion





            //===================================assignment===============================

            #region LINQ - Element Operators
            //1

            //var Ressult = ListGenerator.productsList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine(Ressult != null ? Ressult.ToString() : "No product found with zero units in stock.");

            //2

            //var Ressult = ListGenerator.productsList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(Ressult != null ? Ressult.ToString() : "No product found with a unit price greater than 1000.");

            //3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Ressult = Arr.Skip(1).FirstOrDefault(n => n>5);
            //Console.WriteLine(Ressult != 0 ? Ressult.ToString() : "No number found greater than 5 after skipping the first element.");


            #endregion

            #region LINQ - Aggregate Operators
            //1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result = Arr.Count(c => c % 2 != 0);
            //Console.WriteLine($"Count of odd numbers: {Result}");

            //2
            //var Result = ListGenerator.CustomersList.Select(c => new { CustomerName = c.CustomerName, OrderCount = c.Orders.Count() });


            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Customer: {item.CustomerName}, Number of Orders: {item.OrderCount}");
            //}


            //3
            //var Result = ListGenerator.productsList.GroupBy(p => p.Category)
            //    .Select(g => new { ProductCat = g.Key, ProductCount = g.Count() });


            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product Cat: {item.ProductCat}, Number of Products: {item.ProductCount}");
            //}

            //4

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var Result = Arr.Sum();


            //5
            string filePath = @"S:\Road to full stack\BackEnd\Assignments\C#\Assignment02 LinQ\Assignment02 LinQ\dictionary_english.txt";
            List<string> words = new List<string>(File.ReadAllLines(filePath));
            //long totalCharacters = 0;
            //foreach (string word in words)
            //{
            //    totalCharacters += word.Length;
            //}
            //Console.WriteLine($"Total number of characters in all words: {totalCharacters}");
            //var Result = words.Sum(w => w.Length);
            //words.Min(w => w.Length);
            //Console.WriteLine(words.Where(w => !string.IsNullOrWhiteSpace(w)).Min(w => w.Length));
            //Console.WriteLine($"Minimum word length: {Result}");
            //Console.WriteLine(words.Where(w => !string.IsNullOrWhiteSpace(w)).Max(w => w.Length));
            //Console.WriteLine(words.Where(w => !string.IsNullOrWhiteSpace(w)).Average(w => w.Length));



            //9

            //var Result = ListGenerator.productsList.GroupBy(p => p.Category)
            //    .Select(p=> new {pCat= p.Key , productCount = p.Count(p => p.UnitsInStock > 0) });
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product Cat: {item.pCat}, Number of Products in stock: {item.productCount}");
            //}


            //10
            //var Result = ListGenerator.productsList.GroupBy(p => p.Category).Select(p => new
            //{
            //    pCat = p.Key,
            //    Min = p.Min(p => p.UnitPrice)
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product Cat: {item.pCat}, Minimum Price : {item.Min}");
            //}

            //11

            //var Result = from p in ListGenerator.productsList
            //             group p by p.Category into g
            //             let MinPrice = g.Min(p => p.UnitPrice)
            //             select new { g.Key, MinPrice };

            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product Cat: {item.Key}, Minimum Price : {item.MinPrice}");
            //}


            //12
            //var Rsult = ListGenerator.productsList.GroupBy(p => p.Category).Select(p => new { Cat = p.Key, AVG = p.Average(p => p.UnitPrice) });

            //var Result = from p in ListGenerator.productsList
            //             group p by p.Category into g
            //             let MaxPrice = g.Max(p => p.UnitPrice)
            //             select new { g.Key, MaxPrice };

            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product Cat: {item.Key}, Minimum Price : {item.MaxPrice}");
            //}

            //var Result = from p in ListGenerator.productsList
            //             group p by p.Category into g
            //             let Avg = g.Average(p => p.UnitPrice)
            //             select new { g.Key, Avg };

            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product Cat: {item.Key}, Minimum Price : {item.Avg}");
            //}








            #endregion

            #region LINQ - Set Operators

            //1

            //var Result = ListGenerator.productsList.Select(p => p.Category).Distinct().OrderBy(c => c);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}


            //2

            //var Result1 = ListGenerator.productsList.Select(p => p.ProductName[0]).Distinct().Union(ListGenerator.CustomersList
            //    .Select(c => c.CustomerName[0]).Distinct());

            //foreach (var item in Result1)
            //{
            //    Console.WriteLine($"{item}");
            //}

            //3


            //var Result1 = ListGenerator.productsList.Select(p => p.ProductName[0]).Distinct().Intersect(ListGenerator.CustomersList.Select(c => c.CustomerName[0]).Distinct());

            //foreach (var item in Result1)
            //{
            //    Console.WriteLine($"{item}");
            //}

            //4


            //var Result1 = ListGenerator.productsList.Select(p => p.ProductName[0]).Distinct().Except(ListGenerator.CustomersList.Select(c => c.CustomerName[0]).Distinct());

            //foreach (var item in Result1)
            //{
            //    Console.WriteLine($"{item}");
            //}

            //5

            //var Result1 = ListGenerator.productsList.Select(p => p.ProductName.Length >= 3? p.ProductName.Substring(p.ProductName.Length - 3): p.ProductName)
            //.Concat(ListGenerator.CustomersList
            //.Select(c => c.CustomerName.Length >= 3
            //? c.CustomerName.Substring(c.CustomerName.Length - 3)
            //: c.CustomerName));

            //foreach (var item in Result1)
            //{
            //    Console.WriteLine($"{item}");
            //}



            #endregion

            #region LINQ - Partitioning Operators
            //1

            //var Result = ListGenerator.CustomersList.Where(c => c.Region == "WA").SelectMany(C => C.Orders).Take(3);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}










            //2

            //var Result = ListGenerator.CustomersList.Where(c => c.Region == "WA").SelectMany(C => C.Orders).Skip(2);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}


            //============================================Rev================================================================
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            ////var Result = numbers.TakeWhile((v, p) => v > p);

            //var Result = numbers.SkipWhile(c => c % 3 != 0);

            //foreach (var n in Result)
            //{
            //    Console.WriteLine(n);
            //}

































            //3

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var Result = numbers.TakeWhile((v, i) => v >= i);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            //4

            //var Result = numbers.SkipWhile(p => p % 3 != 0);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            //5

            //var Result = numbers.SkipWhile((v, i) => v >= i);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region LINQ - Quantifiers

            //1

            //var Result = words.Any(w => w.Contains("ei"));
            //Console.WriteLine(Result);  

            //2

            //var Result = ListGenerator.productsList.GroupBy(p => p.Category).Select(g => new
            //{
            //    ProductCat = g.Key,
            //    AllProductsInStock = g.Any(p => p.UnitsInStock == 0)
            //});

            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product Cat: {item.ProductCat}, All Products In Stock: {item.AllProductsInStock}");
            //}

            //var Result = ListGenerator.productsList.GroupBy(p => p.Category).Select(g => new
            //{
            //    ProductCat = g.Key,
            //    AllProductsInStock = g.All(p => p.UnitsInStock > 0)
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product Cat: {item.ProductCat}, All Products In Stock: {item.AllProductsInStock}");
            //}

            #endregion

            #region LINQ – Grouping Operators

            //1
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var Result = numbers.GroupBy(n => n % 5)
            //                    .Select(g => new { Remainder = g.Key, Numbers = g.ToList() });

            //foreach (var group in Result)
            //{
            //    Console.WriteLine($"Numbers with a remainder of {group.Remainder} when divided by 5:");
            //    foreach (var number in group.Numbers)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}


            //var Result = words.GroupBy(w =>w[0]).Select(p => new { start = p.Key, Vals = p.ToList() });

            //foreach (var group in Result)
            //{
            //    Console.WriteLine($"\nWords that start with the letter '{group.start}':");
            //    foreach (var word in group.Vals)
            //    {
            //        Console.WriteLine(word);
            //    }
            //}

            //3


            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            //var Result = Arr.GroupBy(w => w, new AnagramComparer());

            //foreach (var group in Result)
            //{
            //    foreach (var word in group)
            //    {
            //        Console.WriteLine(word);
            //    }
            //    Console.WriteLine("....");
            //}



            #endregion

        }
    }
}
