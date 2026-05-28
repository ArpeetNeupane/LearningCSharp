using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    class MathOperations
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

                if (successFirst && successSecond)
                {
                    loop = false;

                    double sum = firstNum + secondNum;
                    Console.WriteLine("The sum of two numbers is " + sum);
                    double difference = firstNum - secondNum;
                    Console.WriteLine("The difference of two numbers is " + difference);
                    double mult = firstNum * secondNum;
                    Console.WriteLine("The multiplication of two numbers is " + mult);
                    double quo = firstNum / secondNum;
                    Console.WriteLine("The quotient after division of two numbers is " + quo);
                    double rem = firstNum % secondNum;
                    Console.WriteLine("The remainder after division of two numbers is " + rem);
                }
                else
                {
                    Console.WriteLine("Bad Input. Try Again!");
                }
            }
        }
    }
}
