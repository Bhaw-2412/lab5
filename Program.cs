using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment5
{
    internal class Division
    {
        static void Main(string[] args)
        {

            try {
                Console.Write("Enter the first number:");
                int num1 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter the second number: ");
                int num2 = Convert.ToInt32(Console.ReadLine());

                int result = num1 / num2;
                Console.WriteLine("Result = " + result);
            }

            catch(DivideByZeroException)
            {
                Console.WriteLine("Division by zero is not allowed.");
            }

            finally
            {
                Console.WriteLine("Execution Completed!");
            }

        }
    }
}
