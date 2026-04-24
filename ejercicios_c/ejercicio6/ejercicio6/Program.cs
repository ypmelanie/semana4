using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese promedio: ");
            float prom = float.Parse(Console.ReadLine());

            if (prom < 0 || prom > 20)
            {
                Console.WriteLine("Valor inválido");
            }
            else if (prom <= 5)
            {
                Console.WriteLine("Deficiente");
            }
            else if (prom <= 10)
            {
                Console.WriteLine("Regular");
            }
            else if (prom <= 14)
            {
                Console.WriteLine("Bueno");
            }
            else
            {
                Console.WriteLine("Excelente");
            }
        }
    }
}
