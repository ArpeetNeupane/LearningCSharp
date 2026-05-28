using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    class Votability
    {
        public static void Display()
        {
            bool loop = true;

            while (loop)
            {
                Console.WriteLine("How old are you?: ");
                string inputAge = Console.ReadLine();
                int age;
                bool success = int.TryParse(inputAge, out age);

                if (success)
                {
                    loop = false;

                    if (age < 1 || age > 144)
                    {
                        Console.WriteLine("How are you alive?");
                    }
                    else
                    {
                        if (age >= 18)
                        {
                            Console.WriteLine("You are eligible to vote.");
                        }
                        else
                        {
                            Console.WriteLine("You aren't eligible to vote.");
                        }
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
