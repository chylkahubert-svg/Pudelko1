using PudelkoLibrary;
using System;
using System.Collections.Generic;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Lista pudełek ===");

            var lista = new List<Pudelko>
            {
                new Pudelko(2.5, 9.321, 0.1, UnitOfMeasure.meter),
                new Pudelko(250, 932.1, 10, UnitOfMeasure.centimeter),
                new Pudelko(100, 100, 100, UnitOfMeasure.milimeter),
                new Pudelko(1.2, 3.4, UnitOfMeasure.meter),
                new Pudelko(5, UnitOfMeasure.centimeter)
            };

            foreach (var p in lista)
                Console.WriteLine(p);

            Console.WriteLine("\n=== Sortowanie ===");

            lista.Sort((p1, p2) =>
            {
                int cmp = p1.Objetosc.CompareTo(p2.Objetosc);
                if (cmp != 0) return cmp;

                cmp = p1.Pole.CompareTo(p2.Pole);
                if (cmp != 0) return cmp;

                double sum1 = p1.A + p1.B + p1.C;
                double sum2 = p2.A + p2.B + p2.C;

                return sum1.CompareTo(sum2);
            });

            foreach (var p in lista)
                Console.WriteLine(p);

            Console.WriteLine("\n=== Test operatora + ===");
            var pA = new Pudelko(1, 2, 3, UnitOfMeasure.meter);
            var pB = new Pudelko(0.5, 0.5, 4, UnitOfMeasure.meter);

            var pC = pA + pB;
            Console.WriteLine($"pA + pB = {pC}");

            Console.WriteLine("\n=== Test operatora == ===");
            var pD = new Pudelko(1, 2.1, 3.05, UnitOfMeasure.meter);
            var pE = new Pudelko(2100, 1000, 3050, UnitOfMeasure.milimeter);

            Console.WriteLine($"pD == pE ? {pD == pE}");

            Console.WriteLine("\n=== Test Kompresuj() ===");
            var cube = pA.Kompresuj();
            Console.WriteLine($"Sześcian o tej samej objętości: {cube}");

            Console.WriteLine("\n=== Koniec ===");
        }
    }
}