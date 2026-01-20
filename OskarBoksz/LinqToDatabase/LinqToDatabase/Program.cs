using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace linqToDataBae
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------
            // Tablica studentów
            var students = new[]
            {
                new { Id = 1, Name = "Alice",   LastName = "Najman",   University = "GUT" },
                new { Id = 2, Name = "Bob",     LastName = "Kowalski", University = "UW"  },
                new { Id = 3, Name = "Charlie", LastName = "Nowak",    University = "PW"  },
                new { Id = 4, Name = "David",   LastName = "Wójcik",   University = "AGH" },
                new { Id = 5, Name = "Eve",     LastName = "Kamińska", University = "UJ"  },
            };

            // -------------------------------
            // Tablica uniwersytetów
            var univers = new[]
            {
                new { University = "GUT", City = "Gdańsk",    Country = "PL" },
                new { University = "UW",  City = "Warszawa",  Country = "PL" },
                new { University = "PW",  City = "Warszawa",  Country = "PL" },
                new { University = "AGH", City = "Kraków",    Country = "PL" },
                new { University = "UJ",  City = "Kraków",    Country = "PL" }
            };

            // -------------------------------
            // 1. Lista wszystkich studentów (imię i nazwisko)
            var namesOnly = from s in students
                            select new
                            {
                                s.Name,
                                s.LastName
                            };

            Console.WriteLine("=== Lista studentów (Imię i Nazwisko) ===");
            foreach (var student in namesOnly)
            {
                Console.WriteLine($"{student.Name} {student.LastName}");
            }

            Console.WriteLine(); // Pusta linia

            // -------------------------------
            // 2. Studenci wraz z nazwą uniwersytetu, miastem i krajem
            var studentsWithUniversity = from s in students
                                         join u in univers on s.University equals u.University
                                         select new
                                         {
                                             s.Name,
                                             s.LastName,
                                             s.University,
                                             u.City,
                                             u.Country
                                         };

            Console.WriteLine("=== Studenci z miastem i krajem uczelni ===");
            foreach (var s in studentsWithUniversity)
            {
                Console.WriteLine($"{s.Name} {s.LastName}, {s.University} - {s.City}, {s.Country}");
            }

            Console.WriteLine(); // Pusta linia

            // -------------------------------
            // 3. Studenci z uczelni w Polsce
            var studentsInPL = from s in students
                               join u in univers on s.University equals u.University
                               where u.Country == "PL"
                               select new
                               {
                                   s.Name,
                                   s.LastName,
                                   s.University,
                                   u.City,
                                   u.Country
                               };

            Console.WriteLine("=== Studenci z uczelni w Polsce ===");
            foreach (var s in studentsInPL)
            {
                Console.WriteLine($"{s.Name} {s.LastName}, {s.University} - {s.City}, {s.Country}");
            }

            Console.WriteLine(); // Pusta linia

            // -------------------------------
            // 4. Uniwersytety posortowane alfabetycznie
            var sortedUniversities = univers.OrderBy(u => u.University);

            Console.WriteLine("=== Uniwersytety posortowane alfabetycznie ===");
            foreach (var u in sortedUniversities)
            {
                Console.WriteLine($"{u.University} - {u.City}, {u.Country}");
            }


            // Grupowanie uniwersytetów po kraju
            var univGroupByCountry = univers.GroupBy(u => u.Country);

            Console.WriteLine("\n=== Uniwersytety pogrupowane po kraju ===");
            foreach (var group in univGroupByCountry)
            {
                Console.WriteLine($"Country: {group.Key}\t{group.Count()} universities");
                foreach (var u in group)
                {
                    Console.WriteLine($"\t{u.University} - {u.City}");
                }
            }
            var universAndStudents = students.Select(s => new
            {
                StudentName = s.Name + " " + s.LastName,
                s.University
            }
            ).GroupBy(s => s.University);

            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int sum = numbers.Aggregate((n1, n2) => n1 + n2);
            double avr = numbers.Average();
            int Min = numbers.Min();
            int Max = numbers.Max();

            int product = numbers.Aggregate((n1, n2) => n1 * n2);
            int minVal = numbers.Min();
            int maxVal = numbers.Max();

            Console.WriteLine();
            //quarry
            string[] groupingQuarry = {"apple", "banana", "apricot", "blueberry", "cherry", "avocado"};
            /*IEnumerable<IGrouping<char, string>> queryFoodGroups =
                from item in groupingQuarry
                group item by item[0];
            */
            var queryFoodGroups =
                from item in groupingQuarry
                group item by item[0];

            foreach (IGrouping<char, string> group in queryFoodGroups)
            {
                Console.WriteLine("Fruit: {0}\tCount: {1}", group.Key, group.Count());
                foreach (var elem in group)
                {
                    Console.WriteLine($"Elem: {elem}");
                }
            }
            List<int> numbers1 = new List<int>() { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            List<int> numbers2 = new List<int>() { 15, 14, 11, 13, 19, 18, 16, 17, 12, 10 };

            double average = numbers1.Average();
            IEnumerable<int> concatenationQuery = numbers1.Concat(numbers2);
            var res = concatenationQuery.ToList();
            var res2 = concatenationQuery.ToArray();


            Console.WriteLine("\nNaciśnij ENTER, aby zakończyć...");
            Console.ReadLine(); // żeby konsola nie zamknęła się od razu
        }
    }
}