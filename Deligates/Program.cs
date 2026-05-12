using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Deligates

{
    class Program
    {

        public delegate void Calculator(int a, int b);


        public static void Addition(int a, int b)
        {
            Console.WriteLine("Addition of two numbers is: " + (a + b));
        }


        public static void Subtraction(int a, int b)
        {
            Console.WriteLine("Subtraction of two numbers is: " + (a - b));
        }


        public static void Multiplication(int a, int b)
        {
            Console.WriteLine("Multiplication of two numbers is: " + (a * b));
        }


        public static void Division(int a, int b)
        {
            Console.WriteLine("Division of two numbers is: " + (a / b));
        }

        static void Main(string[] args)
        {
            string choice = "yes";

            while (choice.ToLower() == "yes")
            {
                Console.WriteLine("1.Addition");
                Console.WriteLine("2.Subtraction");
                Console.WriteLine("3.Multiplication");
                Console.WriteLine("4.Division");

                Console.Write("Enter your choice: ");
                int ch = int.Parse(Console.ReadLine());

                Calculator cal = null;

                switch (ch)
                {
                    case 1:
                        Console.WriteLine("Now, Single-cast delegate is point to Addition method:");
                        cal = Addition;
                        break;

                    case 2:
                        Console.WriteLine("Now, Single-cast delegate is point to Subtraction method:");
                        cal = Subtraction;
                        break;

                    case 3:
                        Console.WriteLine("Now, Single-cast delegate is point to Multiplication method:");
                        cal = Multiplication;
                        break;

                    case 4:
                        Console.WriteLine("Now, Single-cast delegate is point to Division method:");
                        cal = Division;
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }

                if (cal != null)
                {
                    Console.Write("Enter first number: ");
                    int num1 = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter second number: ");
                    int num2 = Convert.ToInt32(Console.ReadLine());


                    cal(num1, num2);
                }

                Console.Write("Do you want to continue(yes/no): ");
                choice = Console.ReadLine();
            }
        }
    }
}
