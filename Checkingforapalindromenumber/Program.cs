using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Checkingforapalindromenumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            int original = num;
            int reverse = 0;

            while (num > 0)
            {
                int rem = num % 10;
                reverse = reverse * 10 + rem;
                num = num / 10;

            }
            if (original == reverse)
                Console.WriteLine("It is a Palindrome Number");
            else
                Console.WriteLine("It is not a Palindrome Number");
            Console.ReadLine();
        }
    }
}
