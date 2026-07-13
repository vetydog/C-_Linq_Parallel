using System;
using System.Collections.Generic;
using System.Linq;

namespace C__Linq_Parallel
{
    class Car
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public int Year { get; set; }

        public Car(string name, string manufacturer, int year)
        {
            Name = name;
            Manufacturer = manufacturer;
            Year = year;
        }

        public void Print()
        {
            Console.WriteLine($"{Name} {Manufacturer} {Year}");
        }
    }


    internal class Program
    {
        static void PrintInt(IEnumerable<int> arr)
        {
            foreach (int i in arr)
                Console.Write(i + " ");

            Console.WriteLine();
        }


        static void PrintCar(IEnumerable<Car> cars)
        {
            foreach (Car c in cars)
                c.Print();

            Console.WriteLine();
        }


        static void Main(string[] args)
        {

            // Task 1

            int[] first =
            {
                1,2,3,4,5,6,7,8
            };

            int[] second =
            {
                5,6,7,8,9,10
            };


            IEnumerable<int> difference =
                from i in first
                where !second.Contains(i)
                select i;


            IEnumerable<int> intersection =
                from i in first
                where second.Contains(i)
                select i;


            IEnumerable<int> union =
                (from i in first select i)
                .Union(from i in second select i);


            IEnumerable<int> withoutRepeat =
                from i in first.Distinct()
                select i;


            Console.WriteLine("Difference:");
            PrintInt(difference);

            Console.WriteLine("Intersection:");
            PrintInt(intersection);

            Console.WriteLine("Union:");
            PrintInt(union);

            Console.WriteLine("Without repeat:");
            PrintInt(withoutRepeat);



            // Task 2


            Car[] cars1 =
            {
                new Car("X5","BMW",2020),
                new Car("A6","Audi",2019),
                new Car("Golf","Volkswagen",2018)
            };


            Car[] cars2 =
            {
                new Car("M5","BMW",2022),
                new Car("C-Class","Mercedes",2021),
                new Car("A4","Audi",2017)
            };


            IEnumerable<Car> carDifference =
                from c in cars1
                where !(from x in cars2
                        select x.Manufacturer)
                        .Contains(c.Manufacturer)
                select c;


            IEnumerable<Car> carIntersection =
                from c in cars1
                where (from x in cars2
                       select x.Manufacturer)
                       .Contains(c.Manufacturer)
                select c;


            IEnumerable<Car> carUnion =
                (from c in cars1 select c)
                .Union(from c in cars2 select c);



            Console.WriteLine("\nDifference:");
            PrintCar(carDifference);

            Console.WriteLine("Intersection:");
            PrintCar(carIntersection);

            Console.WriteLine("Union:");
            PrintCar(carUnion);



            // Task 3


            int[] numbers =
            {
                7,5,8,9,14,21,945,1000,7,5,8,10
            };


            int product =
                numbers.Aggregate((a, b) => a * b);


            int count =
                numbers.Count();


            int count9 =
                (from i in numbers
                 where i % 9 == 0
                 select i).Count();


            int count7 =
                (from i in numbers
                 where i % 7 == 0 && i > 945
                 select i).Count();


            int sum =
                numbers.Sum();


            int evenSum =
                (from i in numbers
                 where i % 2 == 0
                 select i).Sum();


            int min =
                numbers.Min();


            int max =
                numbers.Max();


            double average =
                numbers.Average();



            Console.WriteLine("\nProduct: " + product);
            Console.WriteLine("Count: " + count);
            Console.WriteLine("Count %9: " + count9);
            Console.WriteLine("Count %7 >945: " + count7);
            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Even sum: " + evenSum);
            Console.WriteLine("Min: " + min);
            Console.WriteLine("Max: " + max);
            Console.WriteLine("Average: " + average);



            // Task 4


            IEnumerable<int> maxThree =
                (from i in numbers
                 orderby i descending
                 select i)
                 .Take(3);


            IEnumerable<int> minThree =
                (from i in numbers
                 orderby i ascending
                 select i)
                 .Take(3);


            Console.WriteLine("\nMax three:");
            PrintInt(maxThree);


            Console.WriteLine("Min three:");
            PrintInt(minThree);



            // Task 5


            var statistic =
                from i in numbers
                group i by i into g
                select new
                {
                    Number = g.Key,
                    Count = g.Count()
                };


            Console.WriteLine("\nNumbers statistic:");

            foreach (var item in statistic)
            {
                Console.WriteLine($"{item.Number} - {item.Count}");
            }



            var evenStatistic =
                from i in numbers
                where i % 2 == 0
                group i by i into g
                select new
                {
                    Number = g.Key,
                    Count = g.Count()
                };


            Console.WriteLine("\nEven statistic:");

            foreach (var item in evenStatistic)
            {
                Console.WriteLine($"{item.Number} - {item.Count}");
            }



            var evenOdd =
                from i in numbers
                group i by (i % 2 == 0 ? "Even" : "Odd")
                into g
                select new
                {
                    Type = g.Key,
                    Count = g.Count()
                };


            Console.WriteLine("\nEven Odd:");

            foreach (var item in evenOdd)
            {
                Console.WriteLine($"{item.Type} - {item.Count}");
            }


            Console.ReadKey();
        }
    }
}