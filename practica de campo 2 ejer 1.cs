using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_campo_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingresar la Temperatura: ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            double fahrenheit = (celsius * 9 / 5) + 32;
            double kelvin = celsius + 273.15;

            Console.WriteLine($"{celsius} °C equivalen a:");
            Console.WriteLine($"{fahrenheit} °F");
            Console.WriteLine($"{kelvin} K");
        }
    }
}
