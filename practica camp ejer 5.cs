using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_campo2ejer5
{
    internal class Program
    {   static void Main(string[] args)
        {
            Console.Write("Ingrese el monto de la compra: ");
            double subtotal = Convert.ToDouble(Console.ReadLine());

            double descuento = 0;
            double total = subtotal;

            if (subtotal > 200)
            {
                descuento = subtotal * 0.15;
                total = subtotal - descuento;
            }

            Console.WriteLine("n-------Compra total-------");
            Console.WriteLine("Subtotal: " + subtotal.ToString("0.00"));
            Console.WriteLine("Descuento: " + descuento.ToString("0.00"));
            Console.WriteLine("Total: " + total.ToString("0.00"));
        }

    }
}
