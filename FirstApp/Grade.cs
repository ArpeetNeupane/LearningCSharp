using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    class Grade
    {
        public static void Display()
        {
            bool loop = true;

            while (loop)
            {
                Console.WriteLine("How much did you get on the test?: ");
                string inputMarks = Console.ReadLine();
                int marks;
                bool success = int.TryParse(inputMarks, out marks);

                if (success)
                {
                    loop = false;

                    if (marks <= 100)
                    {
                        if (marks >= 90)
                        {
                            Console.WriteLine("You got an A+!");
                        }
                        else if (marks >= 85)
                        {
                            Console.WriteLine("You got an A!");
                        }
                        else if (marks >= 80)
                        {
                            Console.WriteLine("You got an B+!");
                        }
                        else if (marks >= 75)
                        {
                            Console.WriteLine("You got an B!");
                        }
                        else if (marks >= 70)
                        {
                            Console.WriteLine("You got an C+!");
                        }
                        else if (marks >= 65)
                        {
                            Console.WriteLine("You got an C!");
                        }
                        else
                        {
                            Console.WriteLine("You failed!!!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("How did you get more marks than the total?");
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
