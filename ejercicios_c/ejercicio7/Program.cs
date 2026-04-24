using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Examen parcial: ");
            double parcial = double.Parse(Console.ReadLine());

            Console.Write("Examen final: ");
            double final = double.Parse(Console.ReadLine());

            Console.Write("Práctica 1: ");
            double p1 = double.Parse(Console.ReadLine());

            Console.Write("Práctica 2: ");
            double p2 = double.Parse(Console.ReadLine());

            Console.Write("Práctica 3: ");
            double p3 = double.Parse(Console.ReadLine());

            // Promedio de las 2 mejores prácticas
            double prom_prac = (p1 + p2 + p3 - Math.Min(p1, Math.Min(p2, p3))) / 2;

            // Promedio final
            double prom_final = (parcial + final + prom_prac) / 3;

            string clasificacion;

            if (prom_final >= 18) { clasificacion = "Excelente"; }
            else if (prom_final >= 14) { clasificacion = "Bueno"; }
            else if (prom_final >= 10) { clasificacion = "Regular"; }
            else
                clasificacion = "Deficiente";

            Console.WriteLine($"Promedio de prácticas: {prom_prac:F2}");
            Console.WriteLine($"Promedio final: {prom_final:F2}");
            Console.WriteLine($"Clasificación: {clasificacion}");
        }
    }
}
