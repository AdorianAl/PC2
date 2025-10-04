using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el numero entero: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            if (numero % 2 == 0)
            {
                Console.WriteLine("El numero es PAR.");
            }
            else
            {
                Console.WriteLine("El numero es IMPAR.");
            }
        }
    }
}
