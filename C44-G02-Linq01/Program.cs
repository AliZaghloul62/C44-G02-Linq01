namespace C44_G02_Linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Demo

            #region Implicity Typed local variable [var-dynamic]
            #region var
            ////string Data = "Ali";
            //var Data = "Ali";
            // Data is Implicitly Typed Local Variable
            // Data is a variable that can hold any type of data, but it is determined at compile time.

            ////var x; //invalid
            ////var x = null; //invalid
            //Data = null;
            ////Data = 5; //you can't assign a value of different type to a variable declared with 'var' after its initialization.
            #endregion
            #region dynamic
            //dynamic Data = "Ali";
            //// Data is a variable that can hold any type of data, and it is determined at runtime.
            //// Data can be changed to any type after its initialization.

            //dynamic x; //valid
            //dynamic y = null; //valid


            //Data = 5;
            //Data = true;

            #endregion
            //var X = null;
            //dynamic X = null;
            //Console.WriteLine(X);
            #endregion

            #region Extension Methods
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //var oddnumbers = numbers.OddNumbers();
            //foreach (var item in oddnumbers)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #region Anonymous Type
            //Employee employee00 = new Employee()
            //{
            //    Id = 10,
            //    Name = "Rana",
            //    Salary = 1000
            //};
            //var employee01 = new
            //{
            //    Id = 10,
            //    Name = "Mai",
            //    Salary = 1000
            //};
            ////employee01.Salary = 5000; // Error: Cannot assign to 'Salary' because it is read-only
            //var employee02 = new
            //{
            //    Id = employee01.Id,
            //    Name = employee01.Name,
            //    Salary = 6000
            //};
            // var employee02 = employee01 with { Salary = 3000 };
            //Console.WriteLine(employee01.GetType().Name);
            //var employee02 = new
            //{
            //    Id = 20,
            //    Name = "Ali",
            //    Salary = 15000
            //};
            //Console.WriteLine(employee02.GetType().Name);
            //var employee03 = new
            //{
            //    id = 30,
            //    Name = "Ahmed",
            //    Salary = 6600
            //};
            //Console.WriteLine(employee03.GetType().Name);

            #endregion

            #region What Is LINQ
            // LINQ = Language Integrated Query
            #endregion

            #region LINQ Syntax 
            // List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            #region fluent syntax
            //1-call "Linq" operator as static method
            //var oddnumbers = Enumerable.Where(numbers, n => n % 2 != 0);
            //2-call "Linq" operator as extension method[Recommended]
            //var oddnumbers = numbers.Where(n => n % 2 != 0);
            //foreach (var item in oddnumbers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region query syntax
            //var oddnumbers = from n in numbers
            //                where n % 2 == 1
            //                select n;
            #endregion
            #endregion

            #region linq execution ways
            #region Deferred execution
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //var oddnumbers = numbers.Where(n => n % 2 == 1);
            //numbers.AddRange(new List<int>() { 11, 12, 13, 14, 15 });
            //foreach (var item in oddnumbers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region immediate execution
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //List<int> oddnumbers = numbers.Where(n => n % 2 == 1) .ToList();
            //numbers.AddRange(new List<int>() { 11, 12, 13, 14, 15 });
            //foreach (var item in oddnumbers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

            #region Data Steup
            //Console.WriteLine(ListGenerator.ProductsList[0]);
            #endregion

            #region filtration operators
            #region Get products out of stock
            ////fluent syntax
            //var result = ListGenerator.ProductsList
            //    .Where(p => p.UnitsInStock == 0);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            ////query syntax
            //var result = from p in ListGenerator.ProductsList
            //             where p.UnitsInStock == 0
            //             select p;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Get Elements in stock and in category of meat/poultry
            //fluemt syntax
            //var result = ListGenerator.ProductsList
            //    .Where(p => p.UnitsInStock > 0 && (p.Category == "Meat/poultry " );
            //--------------------------
            //query syntax
            //var result = from p in ListGenerator.ProductsList
            //                where p.UnitsInStock > 0 && (p.Category == "Meat/poultry")
            //                select p;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region indexed where
            //var result = ListGenerator.ProductsList.Where((P, I) => I < 10 && P.UnitsInStock == 0);
            //foreach (var item in result)
            //    {
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion
            #endregion

            #region Assignment
            #region 1- Find all products that are out of stock.
            //var outOfStockProducts = ListGenerator.ProductsList.Where(p => p.UnitsInStock == 0);
            //Console.WriteLine("Out of Stock Products:");
            //foreach (var product in outOfStockProducts)
            //{
            //    Console.WriteLine(product);
            //}
            #endregion

            #region 2- Find all products that are in stock and cost more than 3.00 per unit.
            //var inStockProductsWithPrice3 = ListGenerator.ProductsList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);
            //Console.WriteLine("In Stock Products with Cost 3 per Unit:");
            //foreach (var product in inStockProductsWithPrice3)
            //{
            //    Console.WriteLine(product);
            //}

            #endregion

            #region 3- Returns digits whose name is shorter than their value.
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var shorterDigits = Arr.Where((digit, index) => digit.Length < index);
            //Console.WriteLine("Digits whose name is shorter than their value:");
            //foreach (var digit in shorterDigits)
            //{
            //    Console.WriteLine(digit);
            //}

            #endregion
            #endregion

        }
    }
}