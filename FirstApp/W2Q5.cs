using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    internal class W2Q5
    {
        public static void Display()
        {
            DateTime birthday = new DateTime(2001, 9, 11);
            DateTime currentTime = DateTime.Now;

            TimeSpan myAge = currentTime - birthday;
            double myAgeYears = myAge.TotalDays / 365;

            Console.WriteLine($"My birthdate is {birthday}, Current Date is {currentTime} and I am {myAgeYears} years old.");
            Console.WriteLine();

            DateTime addedTen = birthday.AddDays(10);

            Console.WriteLine($"After adding 10 days to birthday, the day becomes {addedTen}");
        }
    }
}
