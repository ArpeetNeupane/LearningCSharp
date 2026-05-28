using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    class Largest
    {
        public static void Display()
        {
            bool loop = true;

            while (loop)
            {
                Console.WriteLine("Input first number: ");
                string firstNumInput = Console.ReadLine();
                double firstNum;
                bool successFirst = double.TryParse(firstNumInput, out firstNum);

                Console.WriteLine("Input second number: ");
                string secondNumInput = Console.ReadLine();
                double secondNum;
                bool successSecond = double.TryParse(secondNumInput, out secondNum);

                Console.WriteLine("Input first number: ");
                string thirdNumInput = Console.ReadLine();
                double thirdNum;
                bool successThird = double.TryParse(thirdNumInput, out thirdNum);

                if (successFirst && successSecond && successThird)
                {
                    loop = false;
                    
                    if (firstNum > secondNum && firstNum > thirdNum)
                    {
                        Console.WriteLine($"{firstNum} is greatest.");
                    }
                    else if (secondNum > firstNum && secondNum > thirdNum)
                    {
                        Console.WriteLine($"{secondNum} is greatest.");
                    }
                    else
                    {
                        Console.WriteLine($"{thirdNum} is greatest.");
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
