//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Deligates
//{

//    internal class program 
//    {
       
//        public delegate void Calculations();
//        static void add()
//        {
//            Console.WriteLine("Now,Single - Cast Deligate Is Point To Addition Method:");
//            Console.WriteLine("Enter first number:");
//            int a = int.Parse(Console.ReadLine());
//            Console.WriteLine("Enter second number:");
//            int b = int.Parse(Console.ReadLine());
//            int c = a + b;
//            Console.WriteLine("Addition of two numbers is: " + c);
//            Console.WriteLine("============================================");
//        }

//        // Subtraction Method
//        static void sub()
//        {
//            Console.WriteLine("Now,Single - Cast Deligate Is Point To Substration Method:");
//            Console.WriteLine("Enter first number:");
//            int a = int.Parse(Console.ReadLine());
//            Console.WriteLine("Enter second number:");
//            int b = int.Parse(Console.ReadLine());
//            int c = a - b;
//            Console.WriteLine("Subtraction of two numbers is: " + c);
//            Console.WriteLine("==============================================");
//        }

       
//        static void mul()
//        {
//            Console.WriteLine("Now,Single - Cast Deligate Is Point To Multiplication Method:");
//            Console.WriteLine("Enter first number:");
//            int a = int.Parse(Console.ReadLine());
//            Console.WriteLine("Enter second number:");
//            int b = int.Parse(Console.ReadLine());
//            int c = a * b;
//            Console.WriteLine("Multiplication of two numbers is: " + c);
//            Console.WriteLine("===============================================");
//        }

        
//        static void div()
//        {
//            Console.WriteLine("Now,Single - Cast Deligate Is Point To Division Method:");
//            Console.WriteLine("Enter first number:");
//            int a = int.Parse(Console.ReadLine());
//            Console.WriteLine("Enter second number:");
//            int b = int.Parse(Console.ReadLine());
//            int c = a / b;
//            Console.WriteLine("Division of two numbers is: " + c);
//            Console.WriteLine("===============================================");
//        }
//        static void Main(string[] args)
//        {
//            Calculations cd;
//            Console.WriteLine("Now,Single - Cast Deligate Is Point To Addition Method:");
//            cd = add;
//            cd();
//            Console.WriteLine("Now,Single - Cast Deligate Is Point To Substraction Method:");
//            cd = sub;
//            cd();

//            Console.WriteLine("Now,Single - Cast Deligate Is Point To Multiplication Method:");
//            cd = mul;
//            cd();

//            Console.WriteLine("Now,Single - Cast Deligate Is Point To Division Method:");
//            cd = div;
//            cd();
//            Console.ReadLine();
//        }
//    }
   
//}
