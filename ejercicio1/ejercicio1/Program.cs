using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("ingrese un numero: ");
            num = int.Parse(Console.ReadLine());
            while (num > 0)
            {
                //par
                if (num % 2 == 0)
                    Console.WriteLine("el numero es par " + num);
                else
                    Console.WriteLine("el numero es impar " + num);

                Console.WriteLine("\ningrese un numero: ");
                num = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("\nprograma finalizado");
            Console.ReadKey();
                

        }
    }
}
