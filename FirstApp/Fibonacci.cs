using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    internal class Fibonacci
    {
        public static void FibonacciCalc()
        {
            int n1 = 0;
            int n2 = 1;

            Console.WriteLine("The first 10 terms of the Fibonacci series are:");

            for (int i = 1; i <= 10; i++)
            {
                Console.Write(n1 + " ");

                int n3 = n1 + n2;
                n1 = n2;
                n2 = n3;
            }

            Console.WriteLine();
        }
    }
}
