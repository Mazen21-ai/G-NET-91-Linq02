using LINQ.DataSources;
using LINQ.Models;

var products = Source.ProductList;
var customers = Source.CustomerList;

//1
var expensiveProducts = products.OrderByDescending(p => p.UnitPrice)
                            .Take(3);
foreach (var p in expensiveProducts)
    Console.WriteLine(p);

//2
int pageSize = 5;
int page = 2;
var pagedProducts = products.Skip((page - 1) * pageSize)
                            .Take(pageSize);
foreach (var p in pagedProducts)
    Console.WriteLine(p);

//3
var cheapProducts = products.OrderBy(p => p.UnitPrice)
                        .TakeWhile(p => p.UnitPrice < 25);
foreach (var p in cheapProducts)
    Console.WriteLine(p);

//4
bool allSeafoodInStock = products.Where(p => p.Category == "Seafood")
                             .All(p => p.UnitsInStock > 0);
Console.WriteLine(allSeafoodInStock);

//5
int[] ids = { 3, 9, 13, 18 };
bool containsNine = ids.Contains(9);
Console.WriteLine(containsNine);

//6
var productGroups = products.GroupBy(p => p.Category);
foreach (var group in productGroups)
{
    Console.WriteLine($"{group.Key}: {group.Count()}");
}

//7
var categoryNamesGroup = products.GroupBy(p => p.Category)
                             .Select(g => new
                             {
                                 Category = g.Key,
                                 ProductNames = g.Select(p => p.ProductName)
                             });
foreach (var group in categoryNamesGroup)
{
    Console.WriteLine($"{group.Category}: {string.Join(", ", group.ProductNames)}");
}

//8
var filteredCategories = products.GroupBy(p => p.Category)
                             .Where(g => g.Count() > 3)
                             .Select(g => g.Key);
foreach (var cat in filteredCategories)
    Console.WriteLine(cat);

//9
var customersByCountry = from c in customers
                         group c by c.Country into g
                         select new
                         {
                             Country = g.Key,
                             Count = g.Count(),
                             TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                         };
foreach (var item in customersByCountry)
    Console.WriteLine($"Country: {item.Country}, Count: {item.Count}, TotalOrderValue: {item.TotalOrderValue:C2}");

//10
int totalUnitsInStock = products.Sum(p => p.UnitsInStock);
Console.WriteLine(totalUnitsInStock);

//11
decimal cheapestPrice = products.Min(p => p.UnitPrice);
decimal mostExpensivePrice = products.Max(p => p.UnitPrice);
Console.WriteLine($"Cheapest: {cheapestPrice:C2}, Most Expensive: {mostExpensivePrice:C2}");

//12
var distinctCategories = products.Select(p => p.Category)
                             .Distinct();
foreach (var cat in distinctCategories)
    Console.WriteLine(cat);

//13
int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
int[] setB = { 3, 6, 9, 12, 15, 13 };
var setDifference = setA.Except(setB);
Console.WriteLine(string.Join(", ", setDifference));

//14
string[] list1 = { "Germany", "France", "UK", "Spain" };
string[] list2 = { "france", "SPAIN", "Italy" };
var countryDifference = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
Console.WriteLine(string.Join(", ", countryDifference));

//15
Dictionary<int, Product> productDict = products.ToDictionary(p => p.ProductID);
Console.WriteLine(productDict[18]);

//16
var firstExpensiveProduct = products.First(p => p.UnitPrice > 50);
Console.WriteLine(firstExpensiveProduct);

//17
var veryExpensiveProduct = products.FirstOrDefault(p => p.UnitPrice > 500);
Console.WriteLine(veryExpensiveProduct?.ToString() ?? "null");

//18
var multiplicationTable = Enumerable.Range(1, 12)
                                .Select(i => $"7 x {i} = {7 * i}");
foreach (var row in multiplicationTable)
    Console.WriteLine(row);

//19
var evenNumbers = Enumerable.Range(1, 30)
                        .Where(n => n % 2 == 0);
Console.WriteLine(string.Join(", ", evenNumbers));

//20
var concatenatedNames = products.Select(p => p.ProductName).Take(3)
                            .Concat(customers.Select(c => c.CustomerName).Take(3));
foreach (var name in concatenatedNames)
    Console.WriteLine(name);

//21
var zippedPairs = products.Zip(customers, (p, c) => $"{p.ProductName} - {c.CustomerName}");
foreach (var pair in zippedPairs)
    Console.WriteLine(pair);



