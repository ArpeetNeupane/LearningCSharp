using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    class MultTable
    {
        public static void Display()
        {
            bool loop = true;

            while (loop)
            {
                Console.WriteLine("Enter the number whose multiplication table you want: ");
                string inputNum = Console.ReadLine();
                int num;
                bool suceessNum = int.TryParse(inputNum, out num);

                Console.WriteLine("Enter the range for multiplication table: ");
                string inputRange = Console.ReadLine();
                int range;
                bool suceessRange = int.TryParse(inputRange, out range);

                if (suceessNum && suceessRange)
                {
                    loop = false;

                    for (int i = 1; i <= range; i++)
                    {
                        int mult = num * i;
                        Console.WriteLine($"{inputNum} * {i} = {mult}");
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
