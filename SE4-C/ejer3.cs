using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE4_C
{
    internal class ejer3
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---sistema de conversion monetario----\n");
            Console.Write("Ingrese el monto en soles: ");
            double mo = double.Parse(Console.ReadLine());
            Console.WriteLine("1. Convertir as dolares");
            Console.WriteLine("2. Convertir a euros\n");

            Console.Write("In Ingrese una opcion: ");
            int opc = int.Parse(Console.ReadLine());

            switch(opc)
            {
                case 1:
                    double dolares = mo / 3.75;
                    Console.WriteLine("\nDolares: " + dolares);
                    break;
                case 2:
                    double euros = mo / 4.05;
                    break;
                default: Console.WriteLine("Opcion incorrecta!");
                    break;
            }
        }
    }
}
