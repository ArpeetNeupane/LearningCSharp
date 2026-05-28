using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    internal class W2Q3
    {
        public static void Display()
        {
            byte byteValue = 1;
            short shortValue = 2;
            int intValue = 42;
            long longValue = 3;
            float floatValue = 4.673f;
            double doubleValue = 5.87535785433D;
            decimal decimalValue = 9.123456789234567m;
            char charValue = 'a';
            bool boolValue = true;
            string PI = "3.14";

            string stringValue = Convert.ToString(intValue);
            double convertedPI = Convert.ToDouble(PI);

            Console.WriteLine("byteValue = " + byteValue);
            Console.WriteLine("shortValue = " + shortValue);
            Console.WriteLine("intValue = " + intValue);
            Console.WriteLine("longValue = " + longValue);
            Console.WriteLine("floatValue = " + floatValue);
            Console.WriteLine("doubleValue = " + doubleValue);
            Console.WriteLine("decimalValue = " + decimalValue);
            Console.WriteLine("charValue = " + charValue);
            Console.WriteLine("boolValue = " + boolValue);
            Console.WriteLine("string PI = " + PI);
            Console.WriteLine("stringValue (converted from int) = " + stringValue);
            Console.WriteLine("convertedPI (string to double) = " + convertedPI);
        }
    }
}
