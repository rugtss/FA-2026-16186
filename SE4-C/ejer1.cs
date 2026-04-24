using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE4_C
{
    internal class ejer1
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese edad: ");
            int edad = int.Parse(Console.ReadLine());

            if (edad < 18) Console.WriteLine("No atraco, pero puede ser");
            if (edad >= 18 && edad <= 64) Console.WriteLine("Si atraco");
            if (edad > 65) Console.WriteLine("Depende del clima");

        }
    }
}
