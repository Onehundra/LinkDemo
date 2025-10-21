
using LinkDemo;

internal class Program
{
    private static void Main(string[] args)
    {



        //WHERE

        //var adults = humans.Where(h => h.Age >= 18);


        //foreach (human h in adults)
        //{ console.writeline(h.name + h.age); }

        //OrderBy
        //var sortedByAge = humans.OrderBy(h => h.Age);

        //foreach(Human h in sortedByAge)
        //{
        //    Console.WriteLine($"{h.Name} {h.Age}");
        //}

        //OrderByDescending
        //var descendingSorted = humans.OrderByDescending(h => h.Age);

        //foreach(Human h in descendingSorted)
        //{
        //    Console.WriteLine($"{h.Name} {h.Age} ");
        //}

        //var names = humans.Select(h => h.Name);

        //foreach (var h in names)
        //{
        //    Console.WriteLine(h);
        //}

        //var cities = humans.Select(h => h.City).Distinct();

        //foreach (var city in cities)
        //{
        //    Console.WriteLine(city);
        //}


        //var numbGbg = humans.Count(h => h.City == "Göteborg");
        //Console.WriteLine(numbGbg);

        //var firstGbg = humans.First(h => h.City == "Göteborg");
        //Console.WriteLine(firstGbg.Name);

        //var hasChildren = humans.Any(h => h.Age >= 18);
        //var isEveryoneAdult = humans.All(h => h.Age >= 18);
        //Console.WriteLine(hasChildren);


        //var groupByCity = humans.GroupBy(h => h.City);

        //foreach (var group in groupByCity)
        //{
        //    Console.WriteLine(group.Key);
        //    foreach (var human in group)
        //    {
        //        Console.WriteLine($"{human.Name}, {human.Age} years old");
        //    }
        //}

        //var top3 = humans.OrderBy(h => h.Age).Take(3);

        //foreach (Human h in top3)
        //{
        //    Console.WriteLine(h.Name);
        //}

        //Console.WriteLine("SKIIIIIIP");

        //var skip2 = humans.OrderBy(h=> h.Age).Skip(2);
        //foreach(Human h in skip2)
        //{
        //    Console.WriteLine(h.Name);
        //}

        var result = humans
        .Where(h => h.City == "Göteborg" && h.Age >= 18)
        .OrderBy(h=> h.Name);

        foreach (var h in result)
        {
            Console.WriteLine($"{h.Name} {h.Age}");
        }
            

        







    }
}