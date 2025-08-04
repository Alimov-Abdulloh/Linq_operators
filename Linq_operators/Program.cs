public class Program
{
    static void Main(string[] args)
    {
        //All
        // 1.
        //var numbers = new List<int> { 5, 10, 15, 20, 30, 45, 50, 100 };
        //var IsPositive = numbers.All(x => x > 0);
        //Console.WriteLine(IsPositive);
        // 2
        //var students = new List<int>{ 19, 21, 23, 20, 25, 22, 18 };
        //var IsOlder = students.All(X => X >=18 );
        //Console.WriteLine(IsOlder);
        // 3
        //var prices = new List<int> { 150, 200, 350, 500, 250, 600, 120 };
        //var IsHigh = prices.All(x => x > 100);
        //Console.WriteLine(IsHigh);
        //4
        //var names = new List<string> { "Ali", "Jamshid", "Bekzod", "Sardor", "Malika", "Diyor" };
        //var IsLonger = names.All(x => x.Length > 3);
        //Console.WriteLine(IsLonger);
        // 5'
        //var emails = new List<string> { "ali@gmail.com", "sardor@yahoo.com", "malika@mail.com", "jamshid@outlook.com" };
        //var check = emails.All(x => x.EndsWith("@"));
        //Console.WriteLine(check);

        //Any
        //1
        //var numbers = new List<int>{ 1, 3, 5, 7, 9, 11, 13, 14 };
        //var juftSon = numbers.Any(x => x % 2 == 0);
        //Console.WriteLine(juftSon);
        //2
        //var students = new List<int> { 20, 22, 19, 21, 17, 25, 23 };
        //var check = students.Any(x => x < 18);
        //Console.WriteLine(check);
        // 3
        //var prices = new List<int> { 450, 600, 1200, 300, 750, 900 };
        //var expensive = prices.Where(p => p > 1000);
        //var check = expensive.Any();
        //Console.WriteLine("Narxi 1000 dan katta mahsulotlar: " + string.Join(", ", expensive));
        //4
        //var names = new List <string>{ "Jamshid","Ali", "Bekzod", "Sardor","Zafar", "Malika"};
        //var sort = names.Where(x => x.StartsWith("Z"));
        //var check = sort.Any();
        //Console.WriteLine(check+"   "+string.Join(", ", sort));
        //5
        //var emails = new List<string> { "ali@yahoo.com", "sardor@gmail.com", "diyor@outlook.com", "malika@mail.com" };
        //var sort = emails.Where(x => x.Contains("gmail"));
        //var check = sort.Any();
        //Console.WriteLine(check+"   "+string.Join(", ", sort));

        // 3 Contains
        //1
        //var numbers = new List<int> { 5, 10, 15, 20, 25, 30, 35, 40 };
        //var checkList = numbers.Contains(25);
        //Console.WriteLine(checkList);
        //2
        //var names = new List<string> { "Jamshid", "Bekzod", "Ali", "Sardor","Malika","Diyor"};
        //var checkName = names.Contains("Ali");
        //Console.WriteLine(checkName);
        //3
        //var products = new List<string>{ "apple", "banana", "cherry", "grape", "melon", "orange"};
        //var checkProduct = products.Contains("apple");
        //Console.WriteLine(checkProduct);
        //4
        //var ids = new List<int>{ 101, 202, 303, 404, 505, 606, 707, 1000 };
        //var check = ids.Contains(1000);
        //Console.WriteLine(check);
        //5
        //var emails = new List<string>{ "ali@gmail.com", "bekzod@yahoo.com", "malika@mail.com", "jamshid@outlook.com" };
        //var checkEmail = emails.Contains("vali@gmail.com");
        //Console.WriteLine(checkEmail);

        //4 Avarage
        ////1
        //var grades = new List<int>{ 85, 90, 78, 88, 92, 80, 75, 95 };
        //var result = grades.Average();
        //Console.WriteLine(result);
        //2
        //var prices = new List<int>{ 250, 450, 600, 300, 700, 500 };
        //var result=prices.Average();
        //Console.WriteLine(result);
        //3
        //var salaries = new List<int> { 1500, 2000, 1800, 2200, 2500, 2100 };
        //var result=salaries.Average();
        //Console.WriteLine(result);
        //var ages = new List<int>{ 18, 20, 22, 25, 19, 24, 21, 23 };
        //var result=ages.Average();
        //Console.WriteLine(result);
        //4
        //var quantities = new List<int>{ 5, 10, 8, 12, 7, 15, 9 };
        //var result = quantities.Average();
        //Console.WriteLine(result);

        //5 Sum
        //1
        //var prices = new List<int>{ 120, 300, 450, 600, 700, 800, 250 };
        //var res = prices.Sum();
        //Console.WriteLine(res);
        //2
        //var quantities = new List<int>{ 5, 8, 12, 7, 10, 9, 6 };
        //var res = quantities.Sum();
        //Console.WriteLine(res);
        //3
        //var grades = new List<int>{ 78, 85, 92, 88, 74, 96, 81 };
        //var res = grades.Sum();
        //Console.WriteLine(res);
        //4
        //var salaries = new List<int> { 1200, 1500, 1800, 2000, 1700, 1600 };
        //var res=salaries.Sum();
        //Console.WriteLine(res);
        //5
        //var profits = new List<int>{ 350, 420, 500, 300, 450, 380, 600 };
        //var res = profits.Sum();
        //Console.WriteLine(res);

        //6 Count
        //1
        //var numbers = new List<int> { 2, 5, 8, 11, 14, 17, 20, 23 };
        //var justSonlar=numbers.Where(x=>x%2==0).ToList();
        //var result = justSonlar.Count();
        //Console.WriteLine(result + " ta juft son bor  " + string.Join(", ", justSonlar));
        //2
        //var ages = new List<int>{ 16, 19, 20, 18, 22, 24, 21 };
        //var older18 = ages.Where(x => x > 18);
        //var result = older18.Count();
        //Console.WriteLine(result + " ta bor  " + string.Join(", ", older18));
        //3
        //var prices = new List<int>{ 350, 700, 450, 800, 300, 950 };
        //var prices2 = prices.Where(x => x > 500);
        //var result = prices2.Count();
        //Console.WriteLine(result + " ta bor  " + string.Join(", ", prices2));
        //4
        //var names = new List<string> { "Ali", "Anvar", "Bekzod", "Aziza", "Malika", "Ahror" };
        //var countA = names.Where(x => x.StartsWith("A"));
        //var res = countA.Count();
        //Console.WriteLine(res + " ta bor  " + string.Join(", ", countA));
        //5
        //var emails = new List<string> { "ali@gmail.com", null, "sardor@yahoo.com", null, "malika@mail.com" };
        //var countNotNull = emails.Where( x => x != null);
        //var res=countNotNull.Count();
        //Console.WriteLine(res + " ta bor  " + string.Join(", ", countNotNull));

        //7 Max
        //1
        //var numbers = new List<int>{ 10, 45, 67, 32, 89, 23, 55 };
        //var maxNumber = numbers.Max();
        //Console.WriteLine(maxNumber);
        //2
        //var salaries = new List<int>{ 1200, 1500, 2500, 1800, 3000, 2100 };
        //var maxSaleries = salaries.Max();
        //Console.WriteLine(maxSaleries);
        //3
        //var grades = new List<int>{ 78, 92, 85, 95, 88, 99, 81 };
        //var maxGrades = grades.Max();
        //Console.WriteLine(maxGrades);
        //4
        //var profits = new List<int> { 450, 620, 580, 720, 810, 900 };
        //var maxProfits = profits.Max();
        //Console.WriteLine(maxProfits);
        //5
        //var names = new List<string> { "Ali", "Jamshid", "Bekzod", "Sardorbek", "Malika" };
        //var longName = names.Max(x=>x.Length);
        //string longestName = names.First(name => name.Length == longName);
        //Console.WriteLine(longestName);

        //8 Min
        //1
        //var numbers = new List<int> { 10, 45, 67, 5, 23, 55, 3 };
        //var minNumber = numbers.Min();
        //Console.WriteLine(minNumber);
        //2
        //var salaries = new List<int>{ 1200, 1500, 2500, 1800, 900, 2100 };
        //var minSalaries = salaries.Min();
        //Console.WriteLine(minSalaries);
        //3
        //var grades = new List<int> { 78, 92, 85, 65, 88, 99, 81 };
        //var minGrades = grades.Min();
        //Console.WriteLine(minGrades);
        //4
        //var profits = new List<int>{ 450, 320, 580, 220, 810, 400 };
        //var minProfit = profits.Min();
        //Console.WriteLine(minProfit);
        //5
        //var names = new List<string> { "Ali", "Jamshid", "Bekzod", "Anvar", "Malika" };
        //var smallName = names.Min(x => x.Length);
        //string smallestName = names.First(name => name.Length == smallName);
        //Console.WriteLine(smallestName);

        //9 Order
        //1
        //var names = new List<string> { "Zafar", "Ali", "Bekzod", "Sardor", "Malika", "Jamshid" };
        //var sorted = names.Order();
        //foreach (var name in sorted) Console.WriteLine(name);
        //2
        //var cities = new List<string> { "Tashkent", "Andijan", "Bukhara", "Samarkand", "Navoi" };
        //var sorted = cities.Order();
        //foreach (var c in sorted) Console.WriteLine(c);
        //3
        //var books = new List<string> { "C#", "ASP.NET", "Entity Framework", "LINQ", "Blazor" };
        //var sorted = books.Order();
        //foreach (var book in sorted) Console.WriteLine(book);
        //4
        //var cars = new List<string> { "Chevrolet", "BMW", "Audi", "Mercedes", "Toyota" };
        //var sorted = cars.Order();
        //foreach (var car in sorted) Console.WriteLine(car);
        //5
        //var movies = new List<string> { "Avatar", "Titanic", "Interstellar", "Batman", "Inception" };
        //var sorted = movies.Order();
        //foreach (var item in sorted) Console.WriteLine(item);

        //10 OrderBy
        //1
        //var numbers = new List<int>{ 45, 12, 78, 32, 56, 90, 23 };
        //var sort=numbers.OrderBy(x => x);
        //foreach(var number in sort) Console.WriteLine(number);
        //2
        //var grades = new List<int>{ 78, 92, 85, 65, 88, 99, 81 };
        //var sorted=grades.OrderBy(x => x);
        //foreach(var grade in sorted) Console.WriteLine(grade);
        //3
        //var salaries = new List <int>{ 1200, 1500, 2500, 1800, 900, 2100 };
        //var sort = salaries.OrderBy(x => x);
        //foreach( var item in sort) Console.WriteLine(item);
        //4
        //var prices = new List<int> { 350, 200, 500, 150, 600, 400 };
        //var sorted= prices.OrderBy(x => x);
        //foreach(var pr in sorted) Console.WriteLine(pr);
        //5
        //var ages = new List<int>{ 25, 18, 30, 22, 20, 28 };
        //var sorted=ages.OrderBy(x => x);
        //foreach(var age in sorted)Console.WriteLine(age);

        //11 OrderByDescending
        //1
        //var numbers = new List<int> { 45, 12, 78, 32, 56, 90, 23 };
        //var sortbyDesscending = numbers.OrderByDescending(x => x);
        //foreach (var number in sortbyDesscending) Console.WriteLine(number);
        //2
        //var grades = new List<int> { 78, 92, 85, 65, 88, 99, 81 };
        //var sortByDesscending = grades.OrderByDescending(x => x);
        //foreach (var sort in sortByDesscending)Console.WriteLine(sort);
        //3
        //var prices = new List<int> { 350, 200, 500, 150, 600, 400 };
        //var sortByDesscending = prices.OrderByDescending(x => x);
        //foreach (var item in sortByDesscending) Console.WriteLine(item); 
        //4
        //var salaries = new List<int> { 1200, 1500, 2500, 1800, 900, 2100 };
        //var sortByDesscending = salaries.OrderByDescending(x => x);
        //foreach (var item in sortByDesscending) Console.WriteLine(item); 
        //5
        // var ages = new List<int> { 25, 18, 30, 22, 20, 28 };
        //var sortByDesscending=ages.OrderByDescending(x => x);
        //foreach(var age in sortByDesscending) Console.WriteLine(age);

        //12 ThenBy
        //1
        //var users = new List<(string Name, int Age)> { ("Ali", 25), ("Bekzod", 22), ("Jamshid", 25), ("Sardor", 22), ("Malika", 23) };
        //var sort = users.OrderBy(x => x.Age).ThenBy(x=>x.Name);
        //foreach (var user in sort) Console.WriteLine($"{user.Age} | {user.Name}");
        //2
        //var products = new List<(string Category, int Price)> { ("Food", 200), ("Electronics", 1000), ("Food", 150), ("Clothes", 300), ("Electronics", 800) };
        //var sorted=products.OrderBy(p => p.Category).ThenBy(p => p.Price);
        //foreach(var item in sorted) Console.WriteLine($"{item.Category} | {item.Price}");
        //3
        //var students = new List<(string Subject, int Grade)> { ("Math", 90), ("Science", 85), ("Math", 70), ("Science", 95), ("Math", 80) };
        //var sorted = students.OrderBy(x=>x.Subject).ThenBy(x=>x.Grade);
        //foreach (var student in sorted) Console.WriteLine($"{student.Subject} | {student.Grade}");
        //4
        //var people = new List<(string City, string Name)> { ("Tashkent", "Ali"), ("Samarkand", "Bekzod"), ("Tashkent", "Malika"), ("Samarkand", "Sardor"), ("Tashkent", "Jamshid") };
        //var sorted = people.OrderBy(x=>x.City).ThenBy(x=>x.Name);
        //foreach (var person in sorted) Console.WriteLine($"{person.City} | { person.Name}");
        //5
        //var items = new List<(string Category, int Quantity)> { ("Food", 20), ("Clothes", 15), ("Food", 25), ("Electronics", 10), ("Clothes", 30) };
        //var sorted = items.OrderBy(x => x).ThenBy(x=>x.Quantity);
        //foreach(var item in sorted) Console.WriteLine($"{item.Category} | {item.Quantity}");

        //13 ThenByDescending
        ////1
        //var students = new List<(string Subject, int Grade)> { ("Math", 90), ("Science", 85), ("Math", 70), ("Science", 95), ("Math", 80) };
        //var sorted = students.OrderBy(x => x.Subject).ThenByDescending(x => x.Grade);
        //foreach (var student in sorted) Console.WriteLine($"{student.Subject} | {student.Grade}");
        //2
        //var people = new List<(string City, string Name)> { ("Tashkent", "Ali"), ("Samarkand", "Bekzod"), ("Tashkent", "Malika"), ("Samarkand", "Sardor"), ("Tashkent", "Jamshid") };
        //var sorted=people.OrderByDescending(p => p.City).ThenByDescending(p => p.Name);
        //foreach (var person in sorted) Console.WriteLine($"{person.City} | {person.Name}");
        //3
        //var products = new List<(string Category, int Price)> { ("Food", 200), ("Electronics", 1000), ("Food", 150), ("Clothes", 300), ("Electronics", 800) };
        //var sorted = products.OrderByDescending(p => p.Category).ThenByDescending(x=>x.Price);
        //foreach (var product in sorted) Console.WriteLine($"{product.Category} | {product.Price}");
        //4
        //var courses = new List<(string Course, int Students)> { ("C#", 50), ("Java", 45), ("C#", 30), ("Python", 60), ("Java", 55) };
        //var sorted = courses.OrderByDescending(x => x.Course).ThenByDescending(x => x.Students);
        //foreach (var course in sorted) Console.WriteLine(course);
        //5
        //var items = new List<(string Category, int Quantity)> { ("Food", 20), ("Clothes", 15), ("Food", 25), ("Electronics", 10), ("Clothes", 30) };
        //var sorted = items.OrderByDescending(i => i.Category).ThenByDescending(i => i.Quantity);
        //foreach (var item in sorted) Console.WriteLine($"{item.Category} - {item.Quantity}");

        //14 Concat 
        //1
        //var list1 = new List<int> { 1, 2, 3, 4 };
        //var list2 = new List<int> { 5, 6, 7, 8 };
        //var oneList=list1.Concat(list2);
        //foreach(int i in oneList) Console.WriteLine(i);
        //2
        //var list1 = new List<string> { "Ali", "Bekzod", "Jamshid" };
        //var list2 = new List<string> { "Sardor", "Malika", "Diyor" };
        //var oneList =list1.Concat(list2);
        //foreach (var item in oneList) Console.WriteLine(item);
        //3
        //var list1 = new List<string> { "Tashkent", "Samarkand" };
        //var list2 = new List<string> { "Bukhara", "Andijan" };
        //var oneList=list1.Concat(list2);
        //foreach(var item in oneList) Console.WriteLine(item);
        //4
        //var prices1 = new List<int> { 200, 400, 600 };
        //var prices2 = new List<int> { 100, 300, 500 };
        //var oneList = prices1.Concat(prices2);
        //foreach (var item in oneList) Console.WriteLine(item);
        //5
        //var grades1 = new List<int> { 80, 85, 90 };
        //var grades2 = new List<int> { 75, 95, 88 };
        //var oneList=grades1.Concat(grades2);
        //foreach(var grade in oneList) Console.WriteLine(grade);

        //15 Select
        //1
        //var names = new List<string> { "Ali", "Bekzod", "Jamshid", "Malika", "Sardor" };
        //var selected = names.Select(x => x.Length);
        //Console.WriteLine("Harflar soni: " + string.Join(", ", selected));
        //2
        //var numbers = new List<int> { 2, 4, 6, 8, 10, 12 };
        //var result = numbers.Select(x => x * x);
        //Console.WriteLine(string.Join(", ", result));
        //3
        //var prices = new List<decimal> { 200, 300, 400, 500, 600 };
        //var result=prices.Select(x => x +(x*15m));
        //Console.WriteLine(string.Join(", ", result));
        //4
        //var names = new List<string> { "Ali", "Bekzod", "Jamshid", "Malika" };
        //var change = names.Select(x => x.ToUpper());
        //Console.WriteLine(string.Join(", ", change));
        //5
        //var names = new List<string> { "Ali", "Bekzod", "Sardor" };
        //var addPrefics = names.Select(x => "User:" + x);
        //Console.WriteLine(string.Join(", ", addPrefics));

        //16. SelectMany
        //1
        //var books = new List<List<string>> {
        //  new List<string> { "Intro", "Chapter 1", "Chapter 2" },
        //  new List<string> { "Preface", "Chapter A", "Chapter B" }
        //};
        //var oneList = books.SelectMany(x => x);
        //foreach (var book in oneList) Console.WriteLine(book);
        //2
        //var users = new List<List<string>> {
        //   new List<string> { "99890...", "99891..." },
        //   new List<string> { "99893...", "99894..." }
        //};
        //var oneList=users.SelectMany(u=>u.ToList());
        //foreach(var one in oneList) Console.WriteLine(one);
        //3
        //var students = new List<List<string>> {
        //  new List<string> { "Math", "Science" },
        //  new List<string> { "English", "History" }
        //};
        //var oneList=students.SelectMany(x => x.ToList());
        //foreach(var x in oneList) Console.WriteLine(x);
        //4
        //var orders = new List<List<string>> {
        //  new List<string> { "Bread", "Milk" },
        //  new List<string> { "Sugar", "Tea" }
        //};
        //var oneList = orders.SelectMany(o => o);
        //foreach (var one in oneList) Console.WriteLine(one);
        //5
        //var cities = new List<List<string>> {
        //  new List<string> { "Street 1", "Street 2" },
        //   new List<string> { "Street A", "Street B" }
        //};
        //var oneList = cities.SelectMany(c => c);
        //foreach (var c in oneList) Console.WriteLine(c);

        //17 GroupBy
        //1
        //        var products = new List<(string Category, string Name)>
        //{
        //    ("Food", "Bread"),
        //    ("Food", "Milk"),
        //    ("Electronics", "Phone"),
        //    ("Electronics", "Laptop"),
        //    ("Clothes", "T-Shirt")
        //};
        //        products
        //            .GroupBy(p => p.Category)
        //            .ToList()
        //            .ForEach(g =>
        //            {
        //                Console.WriteLine($"Category: {g.Key}");
        //                g.ToList().ForEach(p => Console.WriteLine($" - {p.Name}"));
        //            });
        //2
        //var students = new List<(string Course, string Name)>
        //{
        //  ("C#", "Ali"),
        //  ("Java", "Bekzod"),
        //  ("C#", "Jamshid"),
        //  ("Python", "Sardor")
        //};
        //students.GroupBy(x => x.Course)
        //    .ToList()
        //    .ForEach(g =>
        //    {
        //        Console.WriteLine($"Course: {g.Key}");
        //        g.ToList().ForEach(g => Console.WriteLine($"- {g.Name}"));
        //    });
        //3
        //        var employees = new List<(string Department, string Name)>
        //{
        //    ("HR", "Malika"),
        //    ("IT", "Diyor"),
        //    ("HR", "Sardor"),
        //    ("Finance", "Jamshid")
        //};
        //        employees.GroupBy(x => x.Department)
        //            .ToList()
        //            .ForEach(g =>
        //            {
        //                Console.WriteLine($"Department: {g.Key}");
        //                g.ToList().ForEach(g => Console.WriteLine($"- {g.Name}"));
        //            });
        //4
        //        var books = new List<(string Author, string Title)>
        //{
        //    ("Author A", "Book 1"),
        //    ("Author B", "Book 2"),
        //    ("Author A", "Book 3")
        //};
        //        books.GroupBy(x => x.Author)
        //            .ToList().
        //            ForEach(g =>
        //            {
        //                Console.WriteLine($"Author: {g.Key}");
        //                g.ToList().ForEach(g => Console.WriteLine($"- {g.Title}"));
        //            });
        //5
        //        var cities = new List<(string Region, string City)>
        //{
        //    ("North", "City A"),
        //    ("South", "City B"),
        //    ("North", "City C"),
        //    ("West", "City D")
        //};
        //        cities.GroupBy(x => x.Region)
        //            .ToList()
        //            .ForEach(g =>
        //        {
        //            Console.WriteLine($"Region: {g.Key}");
        //            g.ToList().ForEach(g => Console.WriteLine($" - {g.City}"));
        //        });

        //18 ToLookup
        //1
        //var products = new List<(string Category, string Name)>
        //{
        //    ("Food", "Bread"),
        //    ("Food", "Milk"),
        //    ("Electronics", "Phone"),
        //    ("Clothes", "T-Shirt")
        //};

        //var lookup = products.ToLookup(p => p.Category);

        //foreach (var group in lookup)
        //{
        //    Console.WriteLine($"Category: {group.Key}");
        //    foreach (var product in group)
        //    {
        //        Console.WriteLine($"  - {product}");
        //    }
        //}
        //2
        //        var employees = new List<(string Department, string Name)>
        //{
        //    ("IT", "Ali"),
        //    ("HR", "Malika"),
        //    ("IT", "Diyor"),
        //    ("Finance", "Jamshid")
        //};
        //        var empl= employees.ToLookup(e => e.Department);
        //        foreach (var e in empl)
        //        {
        //            Console.WriteLine($"Department: {e.Key}");
        //            foreach(var empl2 in e) 
        //            {
        //                Console.WriteLine($" - {empl2}");
        //            }
        //        }
        //        //3
        //        var students = new List<(string Course, string Name)>
        //{
        //    ("C#", "Ali"),
        //    ("Java", "Bekzod"),
        //    ("C#", "Jamshid"),
        //    ("Python", "Sardor")
        //};

        //        var studentLookup = students.ToLookup(s => s.Course, s => s.Name);

        //        foreach (var group in studentLookup)
        //        {
        //            Console.WriteLine($"Course: {group.Key}");
        //            foreach (var student in group)
        //            {
        //                Console.WriteLine($" - {student}");
        //            }
        //        }
        //4
        //        var cities = new List<(string Region, string City)>
        //{
        //    ("North", "City A"),
        //    ("South", "City B"),
        //    ("North", "City C"),
        //    ("West", "City D")
        //};

        //        var cityLookup = cities.ToLookup(c => c.Region, c => c.City);

        //        foreach (var group in cityLookup)
        //        {
        //            Console.WriteLine($"Region: {group.Key}");
        //            foreach (var city in group)
        //            {
        //                Console.WriteLine($" - {city}");
        //            }
        //        }
        //        var cities = new List<(string Region, string City)>
        //{
        //    ("North", "City A"),
        //    ("South", "City B"),
        //    ("North", "City C"),
        //    ("West", "City D")
        //};

        //        var cityLookup = cities.ToLookup(c => c.Region, c => c.City);

        //        foreach (var group in cityLookup)
        //        {
        //            Console.WriteLine($"Region: {group.Key}");
        //            foreach (var city in group)
        //            {
        //                Console.WriteLine($" - {city}");
        //            }
        //        }
        //        //5
        //        var books = new List<(string Author, string Title)>
        //{
        //    ("Author A", "Book 1"),
        //    ("Author B", "Book 2"),
        //    ("Author A", "Book 3")
        //};

        //        var bookLookup = books.ToLookup(b => b.Author, b => b.Title);

        //        foreach (var group in bookLookup)
        //        {
        //            Console.WriteLine($"Author: {group.Key}");
        //            foreach (var title in group)
        //            {
        //                Console.WriteLine($" - {title}");
        //            }
        //        }

        //19 Join
        //1
        //var students = new List<(int Id, string Name)>
        //{
        //    (1, "Ali"),
        //    (2, "Bekzod"),
        //    (3, "Jamshid")
        //};

        //var courses = new List<(int StudentId, string Course)>
        //{
        //    (1, "C#"),
        //    (2, "Java"),
        //    (3, "Python")
        //};

        //var result = students.Join(
        //    courses,
        //    student => student.Id,
        //    course => course.StudentId,
        //    (student, course) => new
        //    {
        //        student.Name,
        //        course.Course
        //    });

        //foreach (var item in result)
        //{
        //    Console.WriteLine($"{item.Name} is learning {item.Course}");
        //}
        //2
        //        var employees = new List<(int Id, string Name)>
        //{
        //    (1, "Malika"),
        //    (2, "Diyor"),
        //    (3, "Sardor")
        //};

        //        var departments = new List<(int EmployeeId, string Department)>
        //{
        //    (1, "HR"),
        //    (2, "IT"),
        //    (3, "Finance")
        //};

        //        var employeeDepartments = employees.Join(
        //            departments,
        //            emp => emp.Id,
        //            dept => dept.EmployeeId,
        //            (emp, dept) => new
        //            {
        //                emp.Name,
        //                dept.Department
        //            });

        //        foreach (var item in employeeDepartments)
        //        {
        //            Console.WriteLine($"{item.Name} works in {item.Department} department");
        //        }
        //3
        //        var products = new List<(int Id, string Name)>
        //{
        //    (1, "Bread"),
        //    (2, "Milk"),
        //    (3, "Laptop")
        //};

        //        var prices = new List<(int ProductId, decimal Price)>
        //{
        //    (1, 200),
        //    (2, 300),
        //    (3, 1500)
        //};

        //        var productPrices = products.Join(
        //            prices,
        //            product => product.Id,
        //            price => price.ProductId,
        //            (product, price) => new
        //            {
        //                product.Name,
        //                price.Price
        //            });

        //        foreach (var item in productPrices)
        //        {
        //            Console.WriteLine($"{item.Name} costs ${item.Price}");
        //        }

        //4
        //        var cities = new List<(int Id, string Name)>
        //{
        //    (1, "Tashkent"),
        //    (2, "Samarkand"),
        //    (3, "Bukhara")
        //};

        //        var regions = new List<(int CityId, string Region)>
        //{
        //    (1, "Central"),
        //    (2, "East"),
        //    (3, "West")
        //};

        //        var cityRegions = cities.Join(
        //            regions,
        //            city => city.Id,
        //            region => region.CityId,
        //            (city, region) => new
        //            {
        //                city.Name,
        //                region.Region
        //            });

        //        foreach (var item in cityRegions)
        //        {
        //            Console.WriteLine($"{item.Name} is in the {item.Region} region");
        //        }

        //5
        //        var orders = new List<(int Id, string Product)>
        //{
        //    (1, "Bread"),
        //    (2, "Milk"),
        //    (3, "Laptop")
        //};

        //        var users = new List<(int OrderId, string User)>
        //{
        //    (1, "Ali"),
        //    (2, "Bekzod"),
        //    (3, "Jamshid")
        //};

        //        var orderUsers = orders.Join(
        //            users,
        //            order => order.Id,
        //            user => user.OrderId,
        //            (order, user) => new
        //            {
        //                user.User,
        //                order.Product
        //            });

        //        foreach (var item in orderUsers)
        //        {
        //            Console.WriteLine($"{item.User} ordered {item.Product}");
        //        }

        // 1.GroupJoin 
        // 1. 
        //var students = new List<(int Id, string Name)> { (1, "Ali"), (2, "Bekzod"), (3, "Malika") };
        //var courses = new List<(int StudentId, string Course)> { (1, "C#"), (1, "Java"), (2, "Python"), (3, "SQL") };

        //var studentCourses = students.GroupJoin(
        //    courses,
        //    student => student.Id,
        //    course => course.StudentId,
        //    (student, studentCourses) => new
        //    {
        //        student.Name,
        //        Courses = studentCourses.Select(c => c.Course).ToList()
        //    });

        //foreach (var item in studentCourses)
        //{
        //    Console.WriteLine($"{item.Name} enrolled in: {string.Join(", ", item.Courses)}");
        //}

        // 2.
        //var employees = new List<(int Id, string Name)> { (1, "Diyor"), (2, "Sardor") };
        //var departments = new List<(int EmployeeId, string Department)> { (1, "IT"), (1, "Security"), (2, "Finance") };

        //var employeeDepartments = employees.GroupJoin(
        //    departments,
        //    emp => emp.Id,
        //    dept => dept.EmployeeId,
        //    (emp, empDepts) => new
        //    {
        //        emp.Name,
        //        Departments = empDepts.Select(d => d.Department).ToList()
        //    });

        //foreach (var item in employeeDepartments)
        //{
        //    Console.WriteLine($"{item.Name} belongs to: {string.Join(", ", item.Departments)}");
        //}

        //// 3.
        //var authors = new List<(int Id, string Name)> { (1, "Author A"), (2, "Author B") };
        //var books = new List<(int AuthorId, string Title)> { (1, "Book 1"), (1, "Book 2"), (2, "Book 3") };

        //var authorBooks = authors.GroupJoin(
        //    books,
        //    a => a.Id,
        //    b => b.AuthorId,
        //    (a, aBooks) => new
        //    {
        //        a.Name,
        //        Books = aBooks.Select(b => b.Title).ToList()
        //    });

        //foreach (var item in authorBooks)
        //{
        //    Console.WriteLine($"{item.Name} wrote: {string.Join(", ", item.Books)}");
        //}

        //// 4.
        //var users = new List<(int Id, string Name)> { (1, "Ali"), (2, "Bekzod") };
        //var orders = new List<(int UserId, string Product)> { (1, "Phone"), (1, "Laptop"), (2, "Tablet") };

        //var userOrders = users.GroupJoin(
        //    orders,
        //    u => u.Id,
        //    o => o.UserId,
        //    (u, uOrders) => new
        //    {
        //        u.Name,
        //        Orders = uOrders.Select(o => o.Product).ToList()
        //    });

        //foreach (var item in userOrders)
        //{
        //    Console.WriteLine($"{item.Name} ordered: {string.Join(", ", item.Orders)}");
        //}

        //// 5.
        //var cities = new List<(int Id, string Name)> { (1, "Tashkent"), (2, "Samarkand") };
        //var streets = new List<(int CityId, string Street)> { (1, "Street A"), (1, "Street B"), (2, "Street C") };

        //var cityStreets = cities.GroupJoin(
        //    streets,
        //    c => c.Id,
        //    s => s.CityId,
        //    (c, cStreets) => new
        //    {
        //        c.Name,
        //        Streets = cStreets.Select(s => s.Street).ToList()
        //    });

        //foreach (var item in cityStreets)
        //{
        //    Console.WriteLine($"{item.Name} has streets: {string.Join(", ", item.Streets)}");
        //}

        //Distinct
        // 1.
        //var numbers = new List<int> { 1, 2, 3, 1, 2, 4, 5 };
        //var distinctNumbers = numbers.Distinct();
        //Console.WriteLine("Distinct numbers: " + string.Join(", ", distinctNumbers));

        //// 2.
        //var names = new List<string> { "Ali", "Bekzod", "Ali", "Jamshid", "Bekzod" };
        //var distinctNames = names.Distinct();
        //Console.WriteLine("Distinct names: " + string.Join(", ", distinctNames));

        //// 3.
        //var emails = new List<string> { "a@gmail.com", "b@yahoo.com", "a@gmail.com", "c@mail.com" };
        //var distinctEmails = emails.Distinct();
        //Console.WriteLine("Distinct emails: " + string.Join(", ", distinctEmails));

        //// 4.
        //var categories = new List<string> { "Food", "Electronics", "Food", "Clothes", "Electronics" };
        //var distinctCategories = categories.Distinct();
        //Console.WriteLine("Distinct categories: " + string.Join(", ", distinctCategories));

        //// 5.
        //var grades = new List<int> { 85, 90, 75, 85, 90, 100 };
        //var distinctGrades = grades.Distinct();
        //Console.WriteLine("Distinct grades: " + string.Join(", ", distinctGrades));

        //Except
        // 1.
        //var list1 = new List<int> { 1, 2, 3, 4, 5 };
        //var list2 = new List<int> { 3, 4, 5, 6, 7 };
        //var result1 = list1.Except(list2);
        //Console.WriteLine("Only in list1: " + string.Join(", ", result1));

        //// 2.
        //var groupA = new List<string> { "Ali", "Bekzod", "Jamshid" };
        //var groupB = new List<string> { "Jamshid", "Malika" };
        //var result2 = groupA.Except(groupB);
        //Console.WriteLine("Only in groupA: " + string.Join(", ", result2));

        //// 3.
        //var workemails = new List<string> { "a@work.com", "b@work.com", "c@work.com" };
        //var personalemails = new List<string> { "b@work.com", "c@work.com" };
        //var result3 = workemails.Except(personalemails);
        //Console.WriteLine("emails: " + string.Join(", ", result3));

        //// 4.
        //var citiesA = new List<string> { "Tashkent", "Samarkand", "Bukhara" };
        //var citiesB = new List<string> { "Samarkand", "Andijan" };
        //var result4 = citiesA.Except(citiesB);
        //Console.WriteLine("  citiesA: " + string.Join(", ", result4));

        //// 5.
        //var a = new List<int> { 10, 20, 30, 40, 50 };
        //var b = new List<int> { 30, 40 };
        //var result5 = a.Except(b);
        //Console.WriteLine("A - B: " + string.Join(", ", result5));

        // Intersect
        // 1.
        //var list1 = new List<int> { 1, 2, 3, 4, 5 };
        //var list2 = new List<int> { 4, 5, 6, 7 };
        //var commonNumbers = list1.Intersect(list2);
        //Console.WriteLine("Common numbers: " + string.Join(", ", commonNumbers));

        //// 2.
        //var groupA = new List<string> { "Ali", "Bekzod", "Malika" };
        //var groupB = new List<string> { "Malika", "Jamshid", "Ali" };
        //var commonNames = groupA.Intersect(groupB);
        //Console.WriteLine("Common names: " + string.Join(", ", commonNames));

        //// 3.
        //var workEmails = new List<string> { "a@gmail.com", "b@yahoo.com", "c@mail.com" };
        //var registeredEmails = new List<string> { "b@yahoo.com", "c@mail.com", "x@outlook.com" };
        //var commonEmails = workEmails.Intersect(registeredEmails);
        //Console.WriteLine("Common emails: " + string.Join(", ", commonEmails));

        //// 4.
        //var citiesA = new List<string> { "Tashkent", "Andijan", "Samarkand" };
        //var citiesB = new List<string> { "Samarkand", "Bukhara", "Tashkent" };
        //var commonCities = citiesA.Intersect(citiesB);
        //Console.WriteLine("Common cities: " + string.Join(", ", commonCities));

        //// 5.
        //var gradesA = new List<int> { 85, 90, 75, 100 };
        //var gradesB = new List<int> { 90, 70, 85, 60 };
        //var commonGrades = gradesA.Intersect(gradesB);
        //Console.WriteLine("Common grades: " + string.Join(", ", commonGrades));

        //Union
        // 1
        //var list1 = new List<int> { 1, 2, 3, 4 };
        //var list2 = new List<int> { 3, 4, 5, 6 };
        //var result = list1.Union(list2);
        //Console.WriteLine(string.Join(", ", result));

        //// 2
        //var names1 = new List<string> { "Ali", "Bekzod", "Jamshid" };
        //var names2 = new List<string> { "Malika", "Sardor", "Ali" };
        //var result2 = names1.Union(names2);
        //Console.WriteLine(string.Join(", ", result2));

        //// 3
        //var cities1 = new List<string> { "Tashkent", "Samarkand" };
        //var cities2 = new List<string> { "Bukhara", "Tashkent" };
        //var result3 = cities1.Union(cities2);
        //Console.WriteLine(string.Join(", ", result3));

        //// 4
        //var prices1 = new List<int> { 100, 200, 300 };
        //var prices2 = new List<int> { 300, 400, 500 };
        //var result4 = prices1.Union(prices2);
        //Console.WriteLine(string.Join(", ", result4));

        //// 5
        //var grades1 = new List<int> { 80, 85, 90 };
        //var grades2 = new List<int> { 90, 95, 100 };
        //var result5 = grades1.Union(grades2);
        //Console.WriteLine(string.Join(", ", result5));

        // 6. Take
        // 1
        //var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
        //var first3 = numbers.Take(3);
        //Console.WriteLine(string.Join(", ", first3));

        //// 2
        //var names = new List<string> { "Ali", "Bekzod", "Malika", "Sardor" };
        //var first2Names = names.Take(2);
        //Console.WriteLine(string.Join(", ", first2Names));

        //// 3
        //var cities = new List<string> { "Tashkent", "Samarkand", "Bukhara", "Andijan", "Navoi" };
        //var first4Cities = cities.Take(4);
        //Console.WriteLine(string.Join(", ", first4Cities));

        //// 4
        //var prices = new List<int> { 100, 200, 300, 400 };
        //var first2Prices = prices.Take(2);
        //Console.WriteLine(string.Join(", ", first2Prices));

        //// 5
        //var emails = new List<string> { "a@gmail.com", "b@gmail.com", "c@gmail.com", "d@gmail.com" };
        //var first3Emails = emails.Take(3);
        //Console.WriteLine(string.Join(", ", first3Emails));

        //// 7. TakeLast
        //// 1
        //var last3 = numbers.TakeLast(3);
        //Console.WriteLine(string.Join(", ", last3));

        //// 2
        //var last2Names = names.TakeLast(2);
        //Console.WriteLine(string.Join(", ", last2Names));

        //// 3
        //var last4Cities = cities.TakeLast(4);
        //Console.WriteLine(string.Join(", ", last4Cities));

        //// 4
        //var last2Prices = prices.TakeLast(2);
        //Console.WriteLine(string.Join(", ", last2Prices));

        //// 5
        //var last3Emails = emails.TakeLast(3);
        //Console.WriteLine(string.Join(", ", last3Emails));

        //// 8. TakeWhile
        //// 1
        //var numbers2 = new List<int> { 2, 4, 6, 8, 12, 14, 16 };
        //var result1 = numbers2.TakeWhile(x => x < 10);
        //Console.WriteLine(string.Join(", ", result1));

        //// 2
        //var names2 = new List<string> { "Ali", "Bekzod", "Sardor", "Malika", "Bobur" };
        //var result2 = names2.TakeWhile(x => x.Length < 6);
        //Console.WriteLine(string.Join(", ", result2));

        //// 3
        //var prices2 = new List<int> { 100, 200, 300, 400, 500 };
        //var result3 = prices2.TakeWhile(x => x < 300);
        //Console.WriteLine(string.Join(", ", result3));

        //// 4
        //var ages = new List<int> { 18, 20, 23, 26, 30 };
        //var result4 = ages.TakeWhile(x => x < 25);
        //Console.WriteLine(string.Join(", ", result4));

        //// 5
        //var grades = new List<int> { 75, 80, 85, 92, 95 };
        //var result5 = grades.TakeWhile(x => x < 90);
        //Console.WriteLine(string.Join(", ", result5));

        //// 9. Skip
        //// 1
        //var skip2 = numbers.Skip(2);
        //Console.WriteLine(string.Join(", ", skip2));

        //// 2
        //var skip3Names = names.Skip(3);
        //Console.WriteLine(string.Join(", ", skip3Names));

        //// 3
        //var skip2Cities = cities.Skip(2);
        //Console.WriteLine(string.Join(", ", skip2Cities));

        //// 4
        //var skip2Prices = prices.Skip(2);
        //Console.WriteLine(string.Join(", ", skip2Prices));

        //// 5
        //var skip1Emails = emails.Skip(1);
        //Console.WriteLine(string.Join(", ", skip1Emails));

        //// 10. SkipLast
        //// 1
        //var skipLast2 = numbers.SkipLast(2);
        //Console.WriteLine(string.Join(", ", skipLast2));

        //// 2
        //var skipLast1Name = names.SkipLast(1);
        //Console.WriteLine(string.Join(", ", skipLast1Name));

        //// 3
        //var skipLast3Cities = cities.SkipLast(3);
        //Console.WriteLine(string.Join(", ", skipLast3Cities));

        //// 4
        //var skipLast2Prices = prices.SkipLast(2);
        //Console.WriteLine(string.Join(", ", skipLast2Prices));

        //// 5
        //var skipLast2Emails = emails.SkipLast(2);
        //Console.WriteLine(string.Join(", ", skipLast2Emails));

        //// 11. SkipWhile
        //// 1
        //var numbers3 = new List<int> { 2, 4, 6, 12, 14, 16 };
        //var skipWhile1 = numbers3.SkipWhile(x => x < 10);
        //Console.WriteLine(string.Join(", ", skipWhile1));

        //// 2
        //var names3 = new List<string> { "Ali", "Bob", "Bekzod", "Sardor", "Malika" };
        //var skipWhile2 = names3.SkipWhile(x => x.Length < 4);
        //Console.WriteLine(string.Join(", ", skipWhile2));

        //// 3
        //var prices3 = new List<int> { 100, 150, 250, 300, 400 };
        //var skipWhile3 = prices3.SkipWhile(x => x < 200);
        //Console.WriteLine(string.Join(", ", skipWhile3));

        //// 4
        //var ages2 = new List<int> { 16, 18, 21, 23, 25 };
        //var skipWhile4 = ages2.SkipWhile(x => x < 20);
        //Console.WriteLine(string.Join(", ", skipWhile4));

        //// 5
        //var grades2 = new List<int> { 70, 75, 85, 90, 95 };
        //var skipWhile5 = grades2.SkipWhile(x => x < 80);
        //Console.WriteLine(string.Join(", ", skipWhile5));

        //// 12. SequenceEqual
        //// 1
        //var list1a = new List<int> { 1, 2, 3 };
        //var list2a = new List<int> { 1, 2, 3 };
        //Console.WriteLine(list1a.SequenceEqual(list2a));

        //// 2
        //var nameList1 = new List<string> { "Ali", "Bekzod" };
        //var nameList2 = new List<string> { "Ali", "Bekzod" };
        //Console.WriteLine(nameList1.SequenceEqual(nameList2));

        //// 3
        //var cityList1 = new List<string> { "Tashkent", "Bukhara" };
        //var cityList2 = new List<string> { "Tashkent", "Bukhara" };
        //Console.WriteLine(cityList1.SequenceEqual(cityList2));

        //// 4
        //var priceList1 = new List<int> { 100, 200 };
        //var priceList2 = new List<int> { 100, 200 };
        //Console.WriteLine(priceList1.SequenceEqual(priceList2));

        //// 5
        //var emailList1 = new List<string> { "a@gmail.com", "b@gmail.com" };
        //var emailList2 = new List<string> { "a@gmail.com", "b@gmail.com" };
        //Console.WriteLine(emailList1.SequenceEqual(emailList2));

        //// 13. Empty
        //var emptyInts = Enumerable.Empty<int>();
        //var emptyStrings = Enumerable.Empty<string>();
        //var emptyCities = Enumerable.Empty<string>();
        //var emptyPrices = Enumerable.Empty<int>();
        //var emptyEmails = Enumerable.Empty<string>();

        //// 14. Range
        //var range1 = Enumerable.Range(1, 10);
        //var range2 = Enumerable.Range(5, 11);
        //var range3 = Enumerable.Range(0, 21);
        //var range4 = Enumerable.Range(50, 11);
        //var range5 = Enumerable.Range(100, 6);
        //Console.WriteLine(string.Join(", ", range1));
        //Console.WriteLine(string.Join(", ", range2));
        //Console.WriteLine(string.Join(", ", range3));
        //Console.WriteLine(string.Join(", ", range4));
        //Console.WriteLine(string.Join(", ", range5));

        //// 15. Repeat
        //var repeat1 = Enumerable.Repeat(5, 10);
        //var repeat2 = Enumerable.Repeat("Hello", 3);
        //var repeat3 = Enumerable.Repeat(0, 7);
        //var repeat4 = Enumerable.Repeat("C#", 4);
        //var repeat5 = Enumerable.Repeat(true, 5);
        //Console.WriteLine(string.Join(", ", repeat1));
        //Console.WriteLine(string.Join(", ", repeat2));
        //Console.WriteLine(string.Join(", ", repeat3));
        //Console.WriteLine(string.Join(", ", repeat4));
        //Console.WriteLine(string.Join(", ", repeat5));

        // Multiple Join
        //1
        //var students = new List<(int Id, string Name)>
        //{
        //    (1, "Ali"), (2, "Bekzod"), (3, "Malika")
        //};

        //var courses = new List<(int Id, string Title, int TeacherId)>
        //{
        //    (1, "C#", 101), (2, "Java", 102), (3, "Python", 103)
        //};

        //var enrollments = new List<(int StudentId, int CourseId)>
        //{
        //    (1, 1), (2, 2), (3, 3), (1, 2)
        //};

        //var teachers = new List<(int Id, string Name)>
        //{
        //    (101, "Mr. Smith"), (102, "Ms. Adams"), (103, "Dr. Brown")
        //};

        //var multiJoin = from enrollment in enrollments
        //                join student in students on enrollment.StudentId equals student.Id
        //                join course in courses on enrollment.CourseId equals course.Id
        //                join teacher in teachers on course.TeacherId equals teacher.Id
        //                select new
        //                {
        //                    StudentName = student.Name,
        //                    CourseTitle = course.Title,
        //                    TeacherName = teacher.Name
        //                };

        //foreach (var item in multiJoin)
        //{
        //    Console.WriteLine($"Student: {item.StudentName} | Course: {item.CourseTitle} | Teacher: {item.TeacherName}");
        //}

        //2

        //var customers = new List<(int Id, string Name)>
        //{
        //    (1, "Jamshid"), (2, "Sardor")
        //};

        //var orders = new List<(int Id, int CustomerId)>
        //{
        //    (1, 1), (2, 2), (3, 1)
        //};

        //var orderDetails = new List<(int OrderId, int ProductId)>
        //{
        //    (1, 101), (2, 102), (3, 101), (3, 103)
        //};

        //var products = new List<(int Id, string ProductName)>
        //{
        //    (101, "Laptop"), (102, "Phone"), (103, "Headphones")
        //};
        // var multiJoin = from od in orderDetails
        //                 join o in orders on od.OrderId equals o.Id
        //                 join c in customers on o.CustomerId equals c.Id
        //                 join p in products on od.ProductId equals p.Id
        //                 select new
        //                 {
        //                     CustomerName = c.Name,
        //                     OrderId = o.Id,
        //                     ProductName = p.ProductName
        //                 };

        //foreach (var item in multiJoin)
        //{
        //    Console.WriteLine($"Customer: {item.CustomerName} | Order ID: {item.OrderId} | Product: {item.ProductName}");
        //}

        //3

        //        var employees = new List<(int Id, string Name, int DepartmentId)>
        //{
        //    (1, "Ali", 10), (2, "Malika", 20), (3, "Bekzod", 10)
        //};

        //        var departments = new List<(int Id, string DeptName, int OfficeId)>
        //{
        //    (10, "IT", 1001), (20, "HR", 1002)
        //};

        //        var offices = new List<(int Id, string OfficeName)>
        //{
        //    (1001, "Head Office"), (1002, "Branch Office")
        //};
        //        var multiJoin = from emp in employees
        //                      join dept in departments on emp.DepartmentId equals dept.Id
        //                      join off in offices on dept.OfficeId equals off.Id
        //                      select new
        //                      {
        //                          EmployeeName = emp.Name,
        //                          DepartmentName = dept.DeptName,
        //                          OfficeName = off.OfficeName
        //                      };

        //        foreach (var item in multiJoin)
        //        {
        //            Console.WriteLine($"Employee: {item.EmployeeName} | Department: {item.DepartmentName} | Office: {item.OfficeName}");
        //        }

        //4 

        //        var students = new List<(int Id, string Name)>
        //{
        //    (1, "Ali"), (2, "Bekzod")
        //};

        //        var grades = new List<(int StudentId, int SubjectId, int Score)>
        //{
        //    (1, 201, 85), (1, 202, 90), (2, 201, 78)
        //};

        //        var subjects = new List<(int Id, string Title)>
        //{
        //    (201, "Math"), (202, "Physics")
        //};

        //        var teachers = new List<(int Id, string Name, int SubjectId)>
        //{
        //    (301, "Mr. Khan", 201), (302, "Ms. Lee", 202)
        //};
        //        var multiJoin = from g in grades
        //                      join s in students on g.StudentId equals s.Id
        //                      join subj in subjects on g.SubjectId equals subj.Id
        //                      join t in teachers on subj.Id equals t.SubjectId
        //                      select new
        //                      {
        //                          StudentName = s.Name,
        //                          SubjectTitle = subj.Title,
        //                          Score = g.Score,
        //                          TeacherName = t.Name
        //                      };

        //        foreach (var item in multiJoin)
        //        {
        //            Console.WriteLine($"Student: {item.StudentName} | Subject: {item.SubjectTitle} | Score: {item.Score} | Teacher: {item.TeacherName}");
        //        }

        //5

        //        var books = new List<(int Id, string Title, int AuthorId)>
        //{
        //    (1, "C# in Depth", 11), (2, "Java Basics", 12), (3, "Python Advanced", 13)
        //};

        //        var authors = new List<(int Id, string Name)>
        //{
        //    (11, "Jon Skeet"), (12, "James Gosling"), (13, "Guido van Rossum")
        //};

        //        var publishers = new List<(int Id, string PublisherName)>
        //{
        //    (21, "O'Reilly"), (22, "Apress")
        //};

        //        var bookPublishers = new List<(int BookId, int PublisherId)>
        //{
        //    (1, 21), (2, 22), (3, 21)
        //};
        //        var multiJoin = from bp in bookPublishers
        //                      join b in books on bp.BookId equals b.Id
        //                      join a in authors on b.AuthorId equals a.Id
        //                      join p in publishers on bp.PublisherId equals p.Id
        //                      select new
        //                      {
        //                          BookTitle = b.Title,
        //                          AuthorName = a.Name,
        //                          PublisherName = p.PublisherName
        //                      };

        //        foreach (var item in multiJoin)
        //        {
        //            Console.WriteLine($"Book: {item.BookTitle} | Author: {item.AuthorName} | Publisher: {item.PublisherName}");
        //        }


    }
}