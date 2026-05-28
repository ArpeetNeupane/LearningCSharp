using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace FirstApp
{
    internal class W2Q4
    {
        public static void Display()
        {
            int[] myArray = { 21, 42, 73, 14, 3 };
            Array.Sort(myArray);
            Console.WriteLine("Sorted array: ");
            var output = string.Join(",", myArray);
            Console.WriteLine(output);

            Array.Reverse(myArray);
            Console.WriteLine("Reversed array: ");
            var secondOutput = string.Join(',', myArray);
            Console.WriteLine(secondOutput);
            Console.WriteLine($"The index of value 3 in a reversed array is {Array.IndexOf(myArray, 3)}");
        }
    }
}
