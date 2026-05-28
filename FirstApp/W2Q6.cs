using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstApp
{
    internal class W2Q6
    {
        public static void Display()
        {
            List<string> favFruits = new List<string>() { "Papaya", "Mango", "Banana" };
            Dictionary<int, string> fruitsDict = new Dictionary<int, string>();

            favFruits.Add("Apple");
            favFruits.Remove("Banana");

            foreach (var item in favFruits)
            {
                Console.WriteLine(item);
                //fruitsDict.i
            }
        }
    }
}
