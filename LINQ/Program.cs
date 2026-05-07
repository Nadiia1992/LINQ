using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;

namespace Lazy_Load {
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
    }

    class Program
    {
       static void Main()
        {
            try
            {
              List<Person> person = new List<Person>()
                 {
                 new Person() {Name = "Andrzej", Age = 24, City = "Kyiv"},
                 new Person() {Name = "Liza", Age = 18, City = "Odesa"},
                 new Person() {Name = "Oleg", Age = 15, City = "London"},
                 new Person() {Name = "Sergey", Age = 55, City = "Kyiv"},
                 new Person() {Name = "Sergey", Age = 32, City = "Lviv"}
                 };

                // Вибрати людей віком від 25 років.

                var ages = from p in person
                           where p.Age > 25
                           select p;

                Console.WriteLine("==== Person, who older 25 y.o: ====\n");
                foreach (var p in ages)
                {
                    Console.WriteLine($"{p.Name} - {p.Age} y.o, city: {p.City}");
                }


                // Вибрати людей, які мешкають не в Лондоні.

                var cities = from c in person
                           where c.City != "London"
                           select c;

                Console.WriteLine("\n==== Person, who doesn't live in London: ====\n");
                foreach (var c in cities)
                {
                    Console.WriteLine($"{c.Name} - {c.Age} y.o, city: {c.City}");
                }

                // Вибрати імена людей, котрі мешкають у Києві.

                var citi = from ci in person
                             where ci.City == "Kyiv"
                             select ci;

                Console.WriteLine("\n==== Person, who lives in Kyiv: ====\n");
                foreach (var ci in citi)
                {
                    Console.WriteLine($"{ci.Name} - {ci.Age} y.o, city: {ci.City}");
                }

                // Вибрати людей, старших 35 років, з іменем Sergey.

                var agee = from ag in person
                           where ag.Age >= 35 && ag.Name == "Sergey"
                           select ag;

                Console.WriteLine("\n==== Person, who older 35 y.o and is Sergey: ====\n");
                foreach (var ag in agee)
                {
                    Console.WriteLine($"{ag.Name} - {ag.Age} y.o, city: {ag.City}");
                }

                // Вибрати людей, які мешкають в Одесі.

                var cit = from ct in person
                           where ct.City == "Odesa"
                           select ct;

                Console.WriteLine("\n==== Person, who lives in Odesa: ====\n");
                foreach (var ct in cit)
                {
                    Console.WriteLine($"{ct.Name} - {ct.Age} y.o, city: {ct.City}");
                }

                Console.WriteLine("\n--------------------- With Method Syntax --------------------------\n");

                // Вибрати людей віком від 25 років.
                Console.WriteLine("==== Person, who older 25 y.o: ====\n");

                var selectedAge = person
                .Where(t => t.Age > 25)
                .OrderBy(t => t.Name);

                foreach (var t in selectedAge)
                    Console.WriteLine($"{t.Name} - {t.Age} y.o, city: {t.City}");

                // Вибрати людей, які мешкають не в Лондоні.

                var selectedNotLondon = person
                .Where(l => l.City != "London")
                .OrderBy(l => l.Name);
                

                Console.WriteLine("\n==== Person, who doesn't live in London: ====\n");

                foreach (var l in selectedNotLondon)
                    Console.WriteLine($"{l.Name} - {l.Age} y.o, city: {l.City}");


                // Вибрати імена людей, котрі мешкають у Києві.

                var selectedKyiv = person
                .Where(f => f.City == "Kyiv")
                .OrderBy(f => f.Name);
                

                Console.WriteLine("\n==== Person, who lives in Kyiv: ====\n");

                foreach (var f in selectedKyiv)
                    Console.WriteLine($"{f.Name} - {f.Age} y.o, city: {f.City}");

                // Вибрати людей, старших 35 років, з іменем Sergey.

                var selectedAgeN = person
                .Where(t => t.Age > 35 && t.Name == "Sergey")
                .OrderBy(t => t.Name);

                Console.WriteLine("\n==== Person, who older 35 y.o and name is Segrey: ====\n");

                foreach (var t in selectedAgeN)
                    Console.WriteLine($"{t.Name} - {t.Age} y.o, city: {t.City}");

                // Вибрати людей, які мешкають в Одесі.

                var selectedOdesa = person
                .Where(f => f.City == "Odesa")
                .OrderBy(f => f.Name);


                Console.WriteLine("\n==== Person, who lives in Odesa: ====\n");

                foreach (var f in selectedOdesa)
                    Console.WriteLine($"{f.Name} - {f.Age} y.o, city: {f.City}");


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    }
