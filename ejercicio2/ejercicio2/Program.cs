using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2
{
    class Program
    {
        static void Main(string[] args)
        {
            //Realizar un programa que imprima en
            //pantalla la siguiente series numerica:
            //1,3,5,7,8
            int num = 1;
            while (num <= 8)
            {//3<=8
                Console.WriteLine(num + " ");//1 - 3 - 5 - 7
                num += 2;// num = num+2 -> 10 = 7 + 2
            }
            Console.Write("8");
            Console.ReadKey();

        
        }
    }
}
