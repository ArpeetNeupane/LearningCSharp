using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    internal class ReverseNumber
    {
        public static void ReverseCalc()
        {
            bool loop = true;

            while (loop)
            {
                Console.WriteLine("Enter a number you want to reverse: ");
                string inputNum = Console.ReadLine();
                int num;
                bool success = int.TryParse(inputNum, out num);

                if (success)
                {
                    loop = false;

                    int original = num;
                    int reversed = 0;

                    while (num != 0)
                    {
                        int digit = num % 10;
                        reversed = reversed * 10 + digit;
                        num /= 10;
                    }

                    Console.WriteLine($"Reverse of {original} is {reversed}");
                }
                else
                {
                    Console.WriteLine("Bad Input. Try Again.");
                }
            }
        }
    }
}
