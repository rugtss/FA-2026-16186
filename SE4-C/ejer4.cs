using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE4_C
{
    internal class ejer4
    {
        static void Main(string[] args)
        {
            double area;
            Console.WriteLine("---Sistema de calculo de areas----\n");

            Console.WriteLine("Cuadrado");
            Console.WriteLine("Triangulo");
            Console.WriteLine("Rectangulo");
            Console.WriteLine("Calculo");

            Console.Write("Ingrese una opcion: ");
            int opc = int.Parse(Console.ReadLine());

            switch (opc)
            {
                case 1:
                    Console.Write("Ingresa el lado del cuadrado");
                    int l = int.Parse(Console.ReadLine());
                    Console.Write("\nArea del cuadrade: " + (l * l));
                    break;
                case 2:
                    Console.Write("Ingresa la base del triangulo");
                    int b = int.Parse(Console.ReadLine());
                    Console.Write("Ingresa laaltura del triangulo");
                    int h = int.Parse(Console.ReadLine());
                    Console.WriteLine("\nArea del triangulo: " + (h * b) / 2);
                    break;
                case 3:
                    Console.Write("\nIngresa la base del rectangulo: ");
                    int br = int.Parse(Console.ReadLine());
                    Console.Write("Ingresa la altura del rectangulo: ");
                    int hr = int.Parse(Console.ReadLine());
                    Console.WriteLine("\nArea del rectangulo" + (br * hr));
                    break;
                case 4:
                    Console.Write("\nIngresa la radio del circuito");
                    int r = int.Parse(Console.ReadLine());
                    Console.WriteLine("\nArea del circulo: " +(Math.PI * Math.Pow(r,2)));
                    break;
                default:
                    Console.WriteLine("\nOpcion incorrecta! matate");
                    break;
            }
        }
    }
}
