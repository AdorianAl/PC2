using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace Programa2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la primera nota: ");
            double nota1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la segunda nota: ");
            double nota2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la tercera nota: ");
            double nota3 = Convert.ToDouble(Console.ReadLine());

            double promedio = (nota1 + nota2 + nota3) / 3;

            Console.WriteLine($"\nPromedio: {promedio:F2}");

            if (promedio >= 13)
            {
                Console.WriteLine("Aprobado");
            }
            else
            {
                Console.WriteLine("Desaprobado");
            }

        }
    }
}
