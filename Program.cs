using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    internal class Program
    {
        static void voltcalc()
        {
            double price;
            Console.Write("what is your volt :");
            double num = double.Parse(Console.ReadLine());
            if (num <= 300)
            {
                price = num * 0.5;
                Console.WriteLine("you own $" + price);
            }
            else if (num <= 600)
            {
                price = num * 0.7;
                Console.WriteLine("you own $" + price * 0.7);
            }
            else price = num;
            Console.WriteLine("you own $" + price);
        }
        static void evennumbercalc()
        {
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());

            if (num > 0)
            {
                Console.WriteLine("your number is positive");
                if (num % 2 != 0)
                {
                    Console.WriteLine("Your number is odd");
                }
                else
                {
                    Console.WriteLine("Your number is even");
                }
            }
            else if (num < 0)
            {
                Console.WriteLine("your number is negative");
            }
            else
            {
                Console.WriteLine("youer number is zero");
            }
        }
        static void gradecalc()
        {

            Console.Write("what is your grade: ");
            int grade = int.Parse(Console.ReadLine());
            if (grade < 0 || grade > 100) 
            {
                Console.WriteLine("nigga you cant get above 100 or less then 0");
            }
            else if (grade >= 90)
            {
                Console.WriteLine("excellent you passed. with a score of " + grade);
            }
            else if (grade >= 80)
            {
                Console.WriteLine("very good. with a score of " + grade);
            }
            else if (grade >= 60 && grade < 80)
            {
                Console.WriteLine("you pass. with a score of " + grade);
            }
            else if(grade < 60)
            {
                Console.WriteLine("you are a black nigger and a faliure kill yourself nigga you bumass grade is: " + grade);
            }
        }
        static void Main(string[] args)
        {
            //gradecalc();
            // evennumbercalc();
            voltcalc();
        }
    }
}
