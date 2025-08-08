using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {   // Ask user to input numeric string
            Console.Write("Enter a numeric number: ");
            string inp = Console.ReadLine();

            // Convert the string to integer
            int num = int.Parse(inp);

            // Add the integer to 10
            int result = num + 10;

            // Print result after adding 10
            Console.WriteLine("Result after adding 10: " + result);
        }
    }
}
