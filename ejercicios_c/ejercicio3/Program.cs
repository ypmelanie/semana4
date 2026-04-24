using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("INGRESE EL PESO EN KG: ");
            Double PESO = Double.Parse(Console.ReadLine());

            Console.Write("INGRESE LA ESTATURA EN METROS: ");
            Double ESTATURA = Double.Parse(Console.ReadLine());

            Double IMC = PESO / Math.Pow(ESTATURA, 2);
            double imcRed = Math.Round(IMC, 2);
            Console.WriteLine($"IMC: {imcRed}");
            if (IMC < 18.5)
            {
                Console.WriteLine("bajo peso");
            }
            else if (IMC < 25)
            {
                Console.WriteLine("normal");
            }
            else if (IMC < 30)
            {
                Console.WriteLine("sobre peso");
            }
            else
            {
                Console.WriteLine("obesidad");
            }
        }
    }
}
