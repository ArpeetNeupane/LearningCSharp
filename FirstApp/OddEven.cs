using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    class OddEven
    {
        public static void Display()
        {
            bool loop = true;

            while (loop)
            {
                Console.WriteLine("Enter a number: ");
                string inputNum = Console.ReadLine();
                double num;
                bool success = double.TryParse(inputNum, out num);

                if (success)
                {
                    loop = false;

                    if (num % 2 == 0)
                    {
                        Console.WriteLine("Even");
                    }
                    else
                    {
                        Console.WriteLine("Odd");
                    }
                }
                else
                {
                    Console.WriteLine("Bad Input. Try Again!");
                }
            }
        }
    }
}
