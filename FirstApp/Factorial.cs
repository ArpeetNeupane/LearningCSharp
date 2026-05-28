using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    internal class Factorial
    {
        public static void FactorialCalc()
        {
            bool loop = true;
            while (loop == true)
            {
                Console.WriteLine("Enter a number whose factorial you want to calculate: ");
                string inputNum = Console.ReadLine();
                int num;
                bool success = int.TryParse(inputNum, out num);

                if (success)
                {
                    loop = false;
                    int fact = 1;

                    for (int i = num; i >0; i--)
                    {
                        fact = fact * i;
                    }
                    Console.WriteLine($"Factorial of {num} is {fact}");
                }
                else
                {
                    Console.WriteLine("Bad Input. Try Again.");
                }
            }
        }
    }
}
