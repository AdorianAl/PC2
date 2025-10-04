using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progama4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese la operación (+, -, *, /): ");
            char operacion = Convert.ToChar(Console.ReadLine());

            double resultado = 0;
            bool valido = true;

            switch (operacion)
            {
                case '+':
                    resultado = num1 + num2;
                    break;
                case '-':
                    resultado = num1 - num2;
                    break;
                case '*':
                    resultado = num1 * num2;
                    break;
                case '/':
                    if (num2 != 0)
                        resultado = num1 / num2;
                    else
                    {
                        Console.WriteLine("Error: División entre cero no permitida.");
                        valido = false;
                    }
                    break;
                default:
                    Console.WriteLine("Operación no válida.");
                    valido = false;
                    break;
            }

            if (valido)
                Console.WriteLine("El resultado es: " + resultado);
        }
    }
}
